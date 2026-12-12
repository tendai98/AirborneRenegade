#define _GNU_SOURCE
#include <dlfcn.h>
#include <sys/socket.h>
#include <netinet/in.h>
#include <arpa/inet.h>
#include <string.h>
#include <stdio.h>
#include <stdlib.h>
/* Redirect the cockpit LAN (192.168.1.1, 192.168.1.2, 192.168.4.1) to loopback.
   192.168.4.1:80 (throttle module) -> 127.0.0.1:18080. */
static void fix4(struct sockaddr_in *a){
  unsigned ip = ntohl(a->sin_addr.s_addr);
  if(ip==0xC0A80101 || ip==0xC0A80102 || ip==0xC0A80401){
    if(ip==0xC0A80401 && ntohs(a->sin_port)==80) a->sin_port=htons(18080);
    if(ip==0xC0A80101 && ntohs(a->sin_port)==7777 && getenv("SHIM_TEE")) a->sin_port=htons(17777);
    a->sin_addr.s_addr=htonl(0x7F000001);
  }
}
static void fix6(struct sockaddr_in6 *a){ /* v4-mapped */
  unsigned char *b=a->sin6_addr.s6_addr;
  static const unsigned char pre[12]={0,0,0,0,0,0,0,0,0,0,0xff,0xff};
  if(memcmp(b,pre,12)) return;
  unsigned ip=(b[12]<<24)|(b[13]<<16)|(b[14]<<8)|b[15];
  if(ip==0xC0A80101 || ip==0xC0A80102 || ip==0xC0A80401){
    if(ip==0xC0A80401 && ntohs(a->sin6_port)==80) a->sin6_port=htons(18080);
    b[12]=127;b[13]=0;b[14]=0;b[15]=1;
  }
}
static const struct sockaddr* fix(const struct sockaddr*a, socklen_t l, struct sockaddr_storage*s){
  if(!a||l>sizeof(*s)) return a; memcpy(s,a,l);
  if(s->ss_family==AF_INET) fix4((struct sockaddr_in*)s);
  else if(s->ss_family==AF_INET6) fix6((struct sockaddr_in6*)s);
  return (struct sockaddr*)s;
}
int connect(int fd,const struct sockaddr*a,socklen_t l){
  static int(*r)(int,const struct sockaddr*,socklen_t); if(!r) r=dlsym(RTLD_NEXT,"connect");
  struct sockaddr_storage s; return r(fd,fix(a,l,&s),l);
}
ssize_t sendto(int fd,const void*b,size_t n,int f,const struct sockaddr*a,socklen_t l){
  static ssize_t(*r)(int,const void*,size_t,int,const struct sockaddr*,socklen_t); if(!r) r=dlsym(RTLD_NEXT,"sendto");
  struct sockaddr_storage s; ssize_t k=r(fd,b,n,f,fix(a,l,&s),l);
  if(k<0 && getenv("SHIM_LOG")) fprintf(stderr,"[shim] sendto %zu bytes failed\n",n);
  return k;
}
ssize_t sendmsg(int fd,const struct msghdr*m,int f){
  static ssize_t(*r)(int,const struct msghdr*,int); if(!r) r=dlsym(RTLD_NEXT,"sendmsg");
  struct msghdr c=*m; struct sockaddr_storage s;
  if(m->msg_name) c.msg_name=(void*)fix(m->msg_name,m->msg_namelen,&s);
  return r(fd,&c,f);
}

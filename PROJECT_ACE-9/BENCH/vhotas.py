#!/usr/bin/env python3
"""Virtual HOTAS: keyboard -> sidestick (UDP 1400) + throttle box (HTTP 18080 /inputs).
Reads key state from X display :0 only while the ARL window has focus.
Field layout from BaseAirplaneInput.cs / Engine.cs / HOTAS.cs in PROJECT_ACE-2."""
import ctypes as C, socket, threading, http.server, time, sys, json, os
D=os.path.dirname(os.path.abspath(__file__))
X=C.CDLL('libX11.so.6'); X.XOpenDisplay.restype=C.c_void_p
X.XStringToKeysym.restype=C.c_ulong; X.XKeysymToKeycode.argtypes=[C.c_void_p,C.c_ulong]
X.XQueryKeymap.argtypes=[C.c_void_p,C.c_char_p]
X.XGetInputFocus.argtypes=[C.c_void_p,C.POINTER(C.c_ulong),C.POINTER(C.c_int)]
X.XFetchName.argtypes=[C.c_void_p,C.c_ulong,C.POINTER(C.c_char_p)]
X.XQueryTree.argtypes=[C.c_void_p,C.c_ulong,C.POINTER(C.c_ulong),C.POINTER(C.c_ulong),C.POINTER(C.POINTER(C.c_ulong)),C.POINTER(C.c_uint)]
X.XFree.argtypes=[C.c_void_p]
d=X.XOpenDisplay(b':0')
KC={k:X.XKeysymToKeycode(d,X.XStringToKeysym(k.encode())) for k in
    'w s a d Left Right Up Down e r space Return F1 F2 F3 F4 F5 F6 F7 F8'.split()}
def focused_game():
    w=C.c_ulong(); rv=C.c_int(); X.XGetInputFocus(d,C.byref(w),C.byref(rv)); w=w.value
    for _ in range(6):
        if w<=1: return False
        n=C.c_char_p()
        if X.XFetchName(d,w,C.byref(n)) and n.value:
            if n.value==b'ARL': return True
        root=C.c_ulong(); par=C.c_ulong(); ch=C.POINTER(C.c_ulong)(); nc=C.c_uint()
        if not X.XQueryTree(d,w,C.byref(root),C.byref(par),C.byref(ch),C.byref(nc)): return False
        if ch: X.XFree(ch)
        w=par.value
    return False
def pressed():
    b=C.create_string_buffer(32); X.XQueryKeymap(d,b); r=b.raw
    return {k for k,c in KC.items() if r[c//8]>>(c%8)&1}
S={'thr':1700.0,'epu':0,'eng':0,'gear':0,'abrk':0,'arm':0,'cmds':0,'tgp':1,'mode':'10','nws':0}
stick=['500','500','500','1','1','1','1','0','500','1','1','1','1','1','1','1','1','1']
thr=['1700','0','0','0','0','0','0','0','0','0','0','0','0']
INV=os.environ.get('VH_INVERT','')   # 'p' and/or 'r' to flip pitch/roll
def loop():
    prev=set(); lock_t=time.time()
    while True:
        k=pressed() if focused_game() else set()
        new=k-prev; prev=k
        if 'e' in new: S['epu']^=1
        if 'r' in new: S['eng']^=1
        if 'F1' in new: S['gear']^=1
        if 'F2' in new: S['abrk']^=1
        if 'F3' in new: S['arm']^=1
        if 'F4' in new: S['cmds']^=1
        if 'F5' in new: S['tgp']^=1
        if 'F6' in new: S['mode']='01' if S['mode']=='10' else '10'
        if 'F8' in new: S['nws']^=1
        if 'Up' in k: S['thr']=min(2500,S['thr']+8)
        if 'Down' in k: S['thr']=max(1700,S['thr']-8)
        st=['500','500','500','1','1',str(S['tgp']),S['mode'][0],S['mode'][1],'500','1','1','1','1','1','1','1','1','1']
        th=[str(int(S['thr'])),str(S['epu']),str(S['nws']),str(S['eng']),'1' if S['epu'] or S['eng'] else '0',
            str(S['cmds']),'0','0','0',str(S['abrk']),str(S['gear']),'0',str(S['arm'])]
        pv=(-1 if 'p' in INV else 1); rvv=(-1 if 'r' in INV else 1)
        if 'w' in k or 's' in k:          # pitch mode: stick[3] held, axis [1]
            st[3]='0'; st[1]=str(500+100*pv*(1 if 'w' in k else -1))
        elif 'a' in k or 'd' in k:        # roll mode: throttle[6]=1, axis [1]
            th[6]='1'; st[1]=str(500+100*rvv*(1 if 'a' in k else -1))
        if 'Left' in k or 'Right' in k:   # rudder: throttle[8]=1 + stick[15]/[16]
            th[8]='1'; st[15 if 'Left' in k else 16]='0'
        if 'space' in k: th[11]='1'       # wheel brakes
        if 'Return' in k: st[13]='0'      # gun trigger
        stick[:]=st; thr[:]=th
        time.sleep(0.03)
threading.Thread(target=loop,daemon=True).start()
def udp():
    s=socket.socket(socket.AF_INET,socket.SOCK_DGRAM); s.bind(('127.0.0.1',1400))
    while True:
        _,a=s.recvfrom(64); s.sendto(':'.join(stick).encode(),a)
threading.Thread(target=udp,daemon=True).start()
class H(http.server.BaseHTTPRequestHandler):
    def log_message(self,*a): pass
    def do_GET(self):
        b=':'.join(thr).encode(); self.send_response(200); self.send_header('Content-Length',str(len(b))); self.end_headers(); self.wfile.write(b)
def status():
    while True:
        open(os.path.join(D,'vhotas.state'),'w').write(json.dumps({'S':S,'stick':stick,'thr':thr})); time.sleep(0.5)
threading.Thread(target=status,daemon=True).start()
http.server.ThreadingHTTPServer(('127.0.0.1',18080),H).serve_forever()

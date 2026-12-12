#!/usr/bin/env python3
"""tpod.py (TPOD v3) with Pillow instead of OpenCV. Same ports and protocol:
UDP 1111 in (TGP-STATUS:<len>, PNG frame, TGP-TX), HTTP 2222 out (inverted grayscale PNG)."""
import io, socket, threading, http.server, socketserver, sys
from PIL import Image, ImageOps
s=socket.socket(socket.AF_INET,socket.SOCK_DGRAM); s.setsockopt(1,2,1); s.bind(('',1111))
mem={'in':b'','out':b'','n':0}; BUF=[65535]
def process():
    try:
        im=ImageOps.invert(Image.open(io.BytesIO(mem['in'])).convert('L'))
        b=io.BytesIO(); im.save(b,'PNG'); mem['out']=b.getvalue(); mem['n']+=1
        if mem['n']%50==1: print('[tpod] frames',mem['n'],im.size,file=sys.stderr,flush=True)
    except Exception as e: print('[tpod]',e,file=sys.stderr,flush=True)
    mem['in']=b''
def rx():
    while True:
        d,_=s.recvfrom(BUF[0])
        if b'TGP-TX' in d: process()
        elif b'TGP-STATUS' in d: BUF[0]=max(int(d.decode().split(':')[1]),1024)
        else: mem['in']=d
class H(http.server.BaseHTTPRequestHandler):
    def log_message(self,*a): pass
    def do_GET(self):
        self.send_response(200); self.send_header('Content-type','image/png'); self.end_headers(); self.wfile.write(mem['out'])
threading.Thread(target=rx,daemon=True).start()
socketserver.TCPServer.allow_reuse_address=True
with socketserver.ThreadingTCPServer(('',2222),H) as h: h.serve_forever()

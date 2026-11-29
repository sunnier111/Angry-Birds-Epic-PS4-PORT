from pathlib import Path
from ftplib import FTP, error_perm
from io import BytesIO
import hashlib, socket, time

root = Path(__file__).resolve().parents[1]
payload = (root/'Artifacts/ps4-remote-probe/probe.bin').read_bytes()
assert hashlib.sha256(payload).hexdigest() == 'c028a12cac9eb652069db44e40e837f9d8ecb80aafad2d524da0aaef1067bbe4'
path = '/data/epic-port-remote-probe.log'
with FTP() as ftp:
    ftp.connect('192.168.100.212', 2121, timeout=10); ftp.login()
    try:
        ftp.retrbinary('RETR ' + path, lambda _: None)
        raise RuntimeError('Existing report; refusing an ambiguous replay')
    except error_perm as error:
        assert str(error).startswith('550')
with socket.create_connection(('192.168.100.212', 9090), timeout=10) as connection:
    connection.sendall(payload)
    connection.shutdown(socket.SHUT_WR)
print('Sent one-shot read-only capability probe', flush=True)
for attempt in range(5):
    time.sleep(2)
    try:
        with FTP() as ftp:
            ftp.connect('192.168.100.212', 2121, timeout=10); ftp.login()
            output = BytesIO(); ftp.retrbinary('RETR '+path, output.write)
        data = output.getvalue()
        if b'complete=1' not in data: continue
        (root/'Reports/ps4-remote-capability-probe.log').write_bytes(data)
        print(data.decode('utf-8', 'replace'))
        break
    except error_perm as error:
        if not str(error).startswith('550'): raise
else:
    raise RuntimeError('No completed probe report; no capability inferred')

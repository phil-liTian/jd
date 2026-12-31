#!/usr/bin/env python3
# JoyCode OpenAI 兼容本地代理 (GLM 5.3 + Kimi)
#
# 让任意 OpenAI 协议客户端通过 JoyCode LLM 网关调用 glm-5.3 / kimi 模型。
# 对外: OpenAI /v1/chat/completions 协议
# 对内: JoyCode /api/saas/openai/v1/chat/completions (同为 OpenAI 协议, 透传)
#
# 用法:
#   python3 joycode-openai-proxy.py                    # 默认监听 8789
#   JOYCODE_PROXY_PORT=9000 python3 joycode-openai-proxy.py
#   python3 joycode-openai-proxy.py --probe            # 仅探测可用模型名后退出
#
# 客户端调用:
#   OPENAI_BASE_URL=http://localhost:8789/v1 \
#   OPENAI_API_KEY=dummy \
#   python your_client.py
#
# 鉴权: 监听 127.0.0.1, 仅本机可访问, 不校验 API Key。

import http.client
import json
import os
import subprocess
import sys
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import urlparse

# ---------- 配置 ----------
STATE_DB = str(Path.home() / 'Library/Application Support/JoyCode/User/globalStorage/state.vscdb')
PORT = int(os.environ.get('JOYCODE_PROXY_PORT', '8789'))
DEFAULT_BASE = 'http://joycode-api-saas.jd.com'
UPSTREAM_PATH = '/api/saas/openai/v1/chat/completions'

# 模型别名: 客户端用别名调用时, 代理改写成上游真实模型名转发
# JoyCode 上游只有 Claude 系列有 -hq 变体 (Claude-Opus-4.8-hq), GLM 没有。
# 但客户端可能习惯 -hq 命名, 所以在代理层做别名映射, 透明转发到 glm-5.3。
MODEL_ALIAS = {
    'glm-5.3-hq': 'glm-5.3',
    'GLM-5.3-hq': 'glm-5.3',
    'glm5.3': 'glm-5.3',
    'glm-5.3-qu': 'glm-5.3',
}

# 候选模型名 (启动时自动探测哪些可用, 把可用的列入 /v1/models)
# JoyCode 命名风格猜测 + 业内常见 Kimi 命名, 探测确认真实可用的
# 注意: -hq 变体不在这里探测, 它们走 MODEL_ALIAS 别名映射, 不会真发上游
CANDIDATE_MODELS = [
    # GLM 系列
    'glm-5.3', 'GLM-5.3',
    # Kimi 系列 (JoyCode 命名 + Moonshot 原生命名)
    'kimi-k2', 'Kimi-K2', 'kimi-k2-hq', 'Kimi-K2-hq',
    'kimi-k2-0905', 'Kimi-K2-0905-hq',
    'kimi-k1.5', 'Kimi-K1.5', 'Kimi-K1.5-hq',
    'kimi', 'Kimi', 'Kimi-hq',
    'moonshot-v1-kimi', 'moonshot-kimi',
    'Moonshot-Kimi', 'Moonshot-Kimi-K2-hq',
]


# ---------- 读取 JoyCode 登录信息 ----------
def read_login_info():
    r = subprocess.run(
        ['sqlite3', STATE_DB, "SELECT value FROM ItemTable WHERE key = 'JoyCoder.IDE'"],
        capture_output=True, text=True,
    )
    if r.returncode != 0:
        raise RuntimeError(f'读取 JoyCode state 失败: {r.stderr or r.returncode}')
    raw = (r.stdout or '').strip()
    if not raw:
        raise RuntimeError('JoyCode state 里没有 JoyCoder.IDE, 请先在 JoyCode app 登录')
    obj = json.loads(raw)
    u = obj.get('joyCoderUser') or {}
    if not u.get('ptKey'):
        raise RuntimeError('JoyCode 未登录, 请先在 JoyCode app 登录')
    return {
        'ptKey': u['ptKey'],
        'tenant': u.get('tenant') or 'JD',
        'orgFullName': u.get('orgFullName') or '',
        'userId': u.get('userId') or '',
        'loginType': u.get('loginType') or '',
        'masterBaseUrl': (u.get('masterBaseUrl') or DEFAULT_BASE).rstrip('/'),
        'erp': u.get('erp') or '',
        'realName': u.get('realName') or '',
    }


login = read_login_info()
login_fingerprint = login['ptKey']


def refresh_login():
    """ptKey 失效时重读, 指纹变化才覆盖。返回是否真的刷新了。"""
    global login, login_fingerprint
    try:
        fresh = read_login_info()
        if fresh['ptKey'] != login_fingerprint:
            print(f'[joycode-openai-proxy] ptKey 已刷新: {login_fingerprint[:8]}... → {fresh["ptKey"][:8]}...', file=sys.stderr)
            login = fresh
            login_fingerprint = fresh['ptKey']
            return True
    except Exception as e:
        print(f'[joycode-openai-proxy] 重读登录信息失败: {e}', file=sys.stderr)
    return False


print(f'[joycode-openai-proxy] 登录用户: {login["realName"]} ({login["erp"]})', file=sys.stderr)
print(f'[joycode-openai-proxy] tenant={login["tenant"]} base={login["masterBaseUrl"]}', file=sys.stderr)
print(f'[joycode-openai-proxy] ptKey 指纹: {login["ptKey"][:8]}...', file=sys.stderr)


# ---------- 探测可用模型 ----------
def probe_model(model_name):
    body = {
        'model': model_name,
        'messages': [{'role': 'user', 'content': 'hi'}],
        'max_tokens': 8,
        'stream': False,
        'tenant': login['tenant'],
        'orgFullName': login['orgFullName'],
        'userId': login['userId'],
    }
    headers = {
        'Content-Type': 'application/json; charset=UTF-8',
        'ptKey': login['ptKey'],
        'loginType': login['loginType'],
        'source-type': 'joycoder-plugin',
    }
    url = urlparse(login['masterBaseUrl'] + UPSTREAM_PATH)
    conn = http.client.HTTPConnection(url.hostname, url.port or 80, timeout=15)
    try:
        conn.request('POST', url.path, body=json.dumps(body), headers=headers)
        resp = conn.getresponse()
        data = resp.read().decode('utf-8', errors='replace')
        # JoyCode 上游对"模型不存在"返回 HTTP 200 + body 里 {"error":{"code":"6002",...}}
        # 必须看 body 判断真实可用性
        real_ok = resp.status == 200 and '"error"' not in data
        return resp.status, data[:200], real_ok
    except Exception as e:
        return -1, str(e), False
    finally:
        try:
            conn.close()
        except Exception:
            pass


def probe_all_models():
    print('[joycode-openai-proxy] 探测候选模型可用性...', file=sys.stderr)
    available = []
    for m in CANDIDATE_MODELS:
        status, snippet, real_ok = probe_model(m)
        flag = '✓' if real_ok else '✗'
        snippet_one_line = snippet.replace('\n', ' ')[:120]
        print(f'  {flag} {m}: {status} {snippet_one_line}', file=sys.stderr)
        if real_ok:
            available.append(m)
    return available


# ---------- 上游请求 ----------
def make_upstream_request(body_json, stream=False):
    """建立到上游的连接并发送请求, 返回 (conn, resp)。调用方负责关闭 conn。"""
    body_json = dict(body_json)
    # 注入 JoyCode 扩展字段
    body_json['tenant'] = login['tenant']
    body_json['orgFullName'] = login['orgFullName']
    body_json['userId'] = login['userId']

    headers = {
        'Content-Type': 'application/json; charset=UTF-8',
        'ptKey': login['ptKey'],
        'loginType': login['loginType'],
        'source-type': 'joycoder-plugin',
    }
    if stream:
        headers['Accept'] = 'text/event-stream'

    url = urlparse(login['masterBaseUrl'] + UPSTREAM_PATH)
    conn = http.client.HTTPConnection(url.hostname, url.port or 80, timeout=300 if stream else 60)
    conn.request('POST', url.path, body=json.dumps(body_json), headers=headers)
    resp = conn.getresponse()
    return conn, resp


def send_upstream_blocking(body_json):
    """非流式: 一次性读完响应。返回 (status, headers_dict, body_bytes)。"""
    conn, resp = make_upstream_request(body_json, stream=False)
    try:
        body = resp.read()
        return resp.status, dict(resp.getheaders()), body
    finally:
        conn.close()


# ---------- HTTP 服务器 ----------
class ProxyHandler(BaseHTTPRequestHandler):
    protocol_version = 'HTTP/1.1'

    def log_message(self, fmt, *args):
        print(f'[joycode-openai-proxy] {self.address_string()} - {fmt % args}', file=sys.stderr)

    def _send_json(self, status, obj):
        body = json.dumps(obj, ensure_ascii=False).encode('utf-8')
        self.send_response(status)
        self.send_header('Content-Type', 'application/json; charset=utf-8')
        self.send_header('Content-Length', str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        if self.path in ('/', '/health'):
            self._send_json(200, {
                'ok': True,
                'user': login['erp'],
                'tenant': login['tenant'],
                'available_models': AVAILABLE_MODELS,
            })
            return
        if self.path in ('/v1/models', '/models'):
            # 列出真实可用模型 + 别名 (别名指向 glm-5.3)
            models = list(AVAILABLE_MODELS)
            for alias in MODEL_ALIAS:
                if alias not in models:
                    models.append(alias)
            data = {
                'object': 'list',
                'data': [{'id': m, 'object': 'model', 'owned_by': 'joycode'} for m in models],
            }
            self._send_json(200, data)
            return
        self._send_json(404, {'error': {'message': f'Not Found: {self.path}'}})

    def do_POST(self):
        path = self.path.split('?')[0]
        if path not in ('/v1/chat/completions', '/chat/completions'):
            self._send_json(404, {'error': {'message': f'Not Found: {path}'}})
            return

        length = int(self.headers.get('Content-Length') or 0)
        raw = self.rfile.read(length) if length else b''
        try:
            body_json = json.loads(raw.decode('utf-8'))
        except Exception as e:
            self._send_json(400, {'error': {'message': f'Invalid JSON: {e}'}})
            return

        # 模型别名映射: 客户端用 glm-5.3-hq / GLM-5.3-hq / glm5.3 等别名时
        # 改写成上游真实模型名 glm-5.3 转发, 避免命中 "模型不存在" (code 6002)
        requested_model = body_json.get('model', '')
        if requested_model in MODEL_ALIAS:
            body_json['model'] = MODEL_ALIAS[requested_model]
            print(f'[joycode-openai-proxy] 模型别名: {requested_model} → {body_json["model"]}', file=sys.stderr)

        model = body_json.get('model', '')
        is_stream = body_json.get('stream') is True
        print(f'[joycode-openai-proxy] → {path} model={model} stream={is_stream} bytes={len(raw)}', file=sys.stderr)

        if is_stream:
            self._handle_stream(body_json)
        else:
            self._handle_blocking(body_json)

    def _handle_blocking(self, body_json):
        status, headers, body_bytes = self._try_upstream(body_json)
        # 401/406 → 刷新 ptKey 重试一次
        if status in (401, 406) and refresh_login():
            print(f'[joycode-openai-proxy] 上游 {status}, 已刷新 ptKey, 重试', file=sys.stderr)
            status, headers, body_bytes = self._try_upstream(body_json)

        ct = ''
        for k, v in headers.items():
            if k.lower() == 'content-type':
                ct = v
                break
        print(f'[joycode-openai-proxy] ← {status} ct={ct} bytes={len(body_bytes)}', file=sys.stderr)

        # 直接透传上游 body (OpenAI 协议格式)
        self.send_response(status)
        self.send_header('Content-Type', ct or 'application/json; charset=utf-8')
        self.send_header('Content-Length', str(len(body_bytes)))
        self.end_headers()
        self.wfile.write(body_bytes)

        if status in (401, 406):
            print(f'[joycode-openai-proxy] ⚠️  {status} - ptKey 仍无效, 请在 JoyCode app 重新登录', file=sys.stderr)

    def _try_upstream(self, body_json):
        try:
            return send_upstream_blocking(body_json)
        except Exception as e:
            print(f'[joycode-openai-proxy] 上游网络错误: {e}', file=sys.stderr)
            err = json.dumps({'error': {'type': 'upstream_error', 'message': str(e)}}, ensure_ascii=False).encode('utf-8')
            return 502, {}, err

    def _handle_stream(self, body_json):
        # 启动 chunked 响应 (流式必须用 chunked, 不能有 Content-Length)
        self.send_response(200)
        self.send_header('Content-Type', 'text/event-stream; charset=utf-8')
        self.send_header('Cache-Control', 'no-cache')
        self.send_header('Transfer-Encoding', 'chunked')
        self.end_headers()

        conn = None
        try:
            conn, resp = make_upstream_request(body_json, stream=True)

            if resp.status != 200:
                body = resp.read().decode('utf-8', errors='replace')
                print(f'[joycode-openai-proxy] 流式上游 {resp.status}: {body[:300]}', file=sys.stderr)
                # 401/406 → 刷新 ptKey 重试一次
                if resp.status in (401, 406) and refresh_login():
                    conn.close()
                    conn, resp = make_upstream_request(body_json, stream=True)
                    if resp.status != 200:
                        body = resp.read().decode('utf-8', errors='replace')
                        self._send_sse_error(f'上游 {resp.status}: {body[:300]}')
                        self._end_chunks()
                        return
                    # 重试成功, 落到下面的流式读取
                else:
                    self._send_sse_error(f'上游 {resp.status}: {body[:300]}')
                    self._end_chunks()
                    return

            # 逐行读取上游 SSE, 清洗双前缀后透传
            # JoyCode 上游 SSE 实测格式问题:
            #   1. 双前缀: "data: data: {...}" → 应为 "data: {...}"
            #   2. 行尾多余空格 → JSON.parse 失败, trim 掉
            #   3. 末尾可能没有 "data: [DONE]" → 补一个 (OpenAI 协议客户端依赖它结束)
            seen_done = False
            while True:
                raw_line = resp.readline()
                if not raw_line:
                    break
                line = raw_line.decode('utf-8', errors='replace').rstrip()
                # 去掉双前缀
                while line.startswith('data: data: '):
                    line = line[len('data: '):]
                if line == 'data: [DONE]':
                    seen_done = True
                chunk = (line + '\n').encode('utf-8')
                self._write_chunk(chunk)

            if not seen_done:
                self._write_chunk(b'data: [DONE]\n')
            self._end_chunks()
            print(f'[joycode-openai-proxy] 流式结束', file=sys.stderr)
        except (BrokenPipeError, ConnectionResetError):
            # 客户端提前断开
            pass
        except Exception as e:
            print(f'[joycode-openai-proxy] 流式错误: {e}', file=sys.stderr)
            try:
                self._send_sse_error(str(e))
                self._end_chunks()
            except Exception:
                pass
        finally:
            if conn:
                try:
                    conn.close()
                except Exception:
                    pass

    def _write_chunk(self, data: bytes):
        """写一个 HTTP chunked 编码的 chunk: <hex 长度>\\r\\n<data>\\r\\n"""
        self.wfile.write(f'{len(data):x}\r\n'.encode('ascii'))
        self.wfile.write(data + b'\r\n')
        self.wfile.flush()

    def _end_chunks(self):
        """结束 chunked 流: 0 长度 chunk + 空 trailer"""
        self.wfile.write(b'0\r\n\r\n')
        self.wfile.flush()

    def _send_sse_error(self, message):
        err = {'error': {'message': message, 'type': 'upstream_error'}}
        payload = b'data: ' + json.dumps(err, ensure_ascii=False).encode('utf-8') + b'\n\n'
        self._write_chunk(payload)


# ---------- main ----------
AVAILABLE_MODELS = []

if __name__ == '__main__':
    if '--probe' in sys.argv:
        AVAILABLE_MODELS = probe_all_models()
        print('---- 可用模型 ----', file=sys.stderr)
        for m in AVAILABLE_MODELS:
            print(f'  {m}', file=sys.stderr)
        sys.exit(0)

    # 启动时探测一次, 让 /v1/models 返回真实可用列表
    AVAILABLE_MODELS = probe_all_models()
    if not AVAILABLE_MODELS:
        print('[joycode-openai-proxy] ⚠️  候选列表里没探测到可用模型, 但代理仍会启动', file=sys.stderr)
        print('[joycode-openai-proxy]    模型名直接透传, 客户端可手动指定任意名字让上游判断', file=sys.stderr)

    server = ThreadingHTTPServer(('127.0.0.1', PORT), ProxyHandler)
    print(f'[joycode-openai-proxy] 监听 http://127.0.0.1:{PORT}', file=sys.stderr)
    print(f'[joycode-openai-proxy] 可用模型: {AVAILABLE_MODELS}', file=sys.stderr)
    print(f'[joycode-openai-proxy] 客户端调用示例:', file=sys.stderr)
    print(f'  OPENAI_BASE_URL=http://localhost:{PORT}/v1 \\', file=sys.stderr)
    print(f'  OPENAI_API_KEY=dummy \\', file=sys.stderr)
    print(f'  ... (你的 OpenAI 协议客户端)', file=sys.stderr)
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        print('\n[joycode-openai-proxy] 退出', file=sys.stderr)

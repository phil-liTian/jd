#!/usr/bin/env python3
"""
默认值写入脚本模板 - V2 configList2

注意: saveConfig 首次只写入结构,默认值需单独调用 saveValue。

使用前需修改以下占位符:
  - HOST: 配置中心域名
  - MALL_ID: 目标商场ID
  - KEY: 配置唯一标识 (与 init-config-template.py 保持一致)
  - COOKIE: 登录后的 Cookie
  - config_values: 默认值 (与 init-config-template.py 保持一致)

使用: python3 save-value-template.py
"""

import json
import urllib.request

# ============ 占位符 - 请根据项目修改 ============

HOST = 'mp.mallcoo.cn'
PATH = '/api/customv3/CustomPage/saveValue'
MALL_ID = 12345
KEY = 'yourConfigKey'
COOKIE = 'your_cookie_here'

# 默认值 (键名是 configItems 的 key,不带 Tab 名前缀)
config_values = {
    "logoList": [
        {"mallId": "12345", "logo": "https://i1.mallcoo.cn/xxx.png"}
    ],
    "bgImage": "https://i1.mallcoo.cn/yyy.png",
    "tabs": [
        {"label": "促销团购", "sourceType": "promotion"},
        {"label": "商圈活动", "sourceType": "activity"}
    ]
}

# ============ 以下代码无需修改 ============

payload = {
    "key": KEY,
    "configValuesJson": json.dumps(config_values, ensure_ascii=False),
    "MallID": MALL_ID
}

body = json.dumps(payload, ensure_ascii=False).encode('utf-8')
url = f"https://{HOST}{PATH}"

print(f"[save-value] POST {url}")
print(f"[save-value] MallID = {MALL_ID}, key = {KEY}")

req = urllib.request.Request(url, data=body, method='POST')
req.add_header('Content-Type', 'application/json;charset=UTF-8')
req.add_header('Cookie', COOKIE)
req.add_header('User-Agent', 'Mozilla/5.0')

try:
    with urllib.request.urlopen(req, timeout=30) as resp:
        print(f"[save-value] HTTP {resp.status}")
        result = resp.read().decode('utf-8')
        print("[save-value] response:")
        print(json.dumps(json.loads(result), indent=2, ensure_ascii=False))
except urllib.error.HTTPError as e:
    print(f"[save-value] HTTP Error {e.code}: {e.reason}")
    print(e.read().decode('utf-8'))
    exit(1)
except Exception as e:
    print(f"[save-value] Error: {e}")
    exit(1)
#!/usr/bin/env python3
"""
配置读取验证脚本 - V2 configList2

调用 getConfig 接口验证配置已成功写入,并打印结构/值摘要。

使用前需修改:
  - HOST / MALL_ID / KEY / COOKIE
  - EXPECT_KEYS: 期望的 configValuesJson 字段列表

使用: python3 verify-config.py
"""

import json
import sys
import urllib.request

# ============ 占位符 - 请根据项目修改 ============

HOST = 'mp.mallcoo.cn'
PATH = '/api/customv3/CustomPage/getConfig'
MALL_ID = 12345
KEY = 'yourConfigKey'
COOKIE = 'your_cookie_here'

# 期望的 configValuesJson 字段列表 (用于验收检查)
EXPECT_KEYS = [
    '公共配置_logoList',
    '公共配置_bgImage',
    '活动配置_tabs',
]

# ============ 以下代码无需修改 ============

payload = {"key": KEY, "MallID": MALL_ID}
body = json.dumps(payload, ensure_ascii=False).encode('utf-8')
url = f"https://{HOST}{PATH}"

print(f"[verify] POST {url}")
print(f"[verify] MallID = {MALL_ID}, key = {KEY}")

req = urllib.request.Request(url, data=body, method='POST')
req.add_header('Content-Type', 'application/json;charset=UTF-8')
req.add_header('Cookie', COOKIE)
req.add_header('User-Agent', 'Mozilla/5.0')

try:
    with urllib.request.urlopen(req, timeout=30) as resp:
        print(f"[verify] HTTP {resp.status}")
        result = json.loads(resp.read().decode('utf-8'))
except urllib.error.HTTPError as e:
    print(f"[verify] HTTP Error {e.code}: {e.reason}")
    sys.exit(1)
except Exception as e:
    print(f"[verify] Error: {e}")
    sys.exit(1)

cfg = result.get('d', {}).get('data')
if not cfg:
    print("[verify] 配置不存在或读取失败:")
    print(json.dumps(result, indent=2, ensure_ascii=False))
    sys.exit(1)

print(f"[verify] keyName        : {cfg.get('keyName')}")
print(f"[verify] keyDescription : {cfg.get('keyDescription')}")
print(f"[verify] mallId         : {cfg.get('mallId')}")

# 解析结构与值
items = json.loads(cfg.get('configItemsJson') or '{}')
values = json.loads(cfg.get('configValuesJson') or '{}')

print("\n--- configItemsJson ---")
print(f"  Tab 数量: {len(items.get('tabs', []))}")
for t in items.get('tabs', []):
    fields = ', '.join(f"{c['key']}({c['type']})" for c in t.get('configItems', []))
    print(f"  Tab {t['id']}-{t['name']}: [{fields}]")

print("\n--- configValuesJson 字段 ---")
for k, v in values.items():
    if isinstance(v, list):
        print(f"  {k}: Array({len(v)})")
    elif isinstance(v, str):
        print(f"  {k}: \"{v[:40]}{'...' if len(v) > 40 else ''}\"")
    else:
        print(f"  {k}: {type(v).__name__}")

# 验收检查
missing = [k for k in EXPECT_KEYS if k not in values]
print("\n--- 验收 ---")
if not missing:
    print(f"字段齐全: {', '.join(EXPECT_KEYS)}")
    sys.exit(0)
else:
    print(f"缺失字段: {', '.join(missing)}")
    sys.exit(2)
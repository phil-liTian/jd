#!/usr/bin/env python3
"""
配置初始化脚本模板 - V2 configList2

使用前需修改以下占位符:
  - HOST: 配置中心域名 ('mp.mallcoo.cn' 正式 或 'mp-t.mallcoo.cn' 测试)
  - MALL_ID: 目标商场ID (整数)
  - KEY: 配置唯一标识 (字母开头,仅含字母/数字/下划线)
  - COOKIE: 登录后的 Cookie 字符串
  - config_items: 配置结构定义 (按下方示例修改)
  - config_values: 默认值 (按下方示例修改)

使用: python3 init-config-template.py
"""

import json
import urllib.request

# ============ 占位符 - 请根据项目修改 ============

HOST = 'mp.mallcoo.cn'  # 正式环境; 测试环境用 'mp-t.mallcoo.cn'
PATH = '/api/customv3/CustomPage/saveConfig'
MALL_ID = 12345  # 目标商场ID
KEY = 'yourConfigKey'  # 配置唯一标识
COOKIE = 'your_cookie_here'  # 登录后的 Cookie

# 配置结构定义 (示例: 2个Tab, 包含 list/image/select 三种类型)
#
# 可选开关字段 (任意类型可加):
#   supportLink: True   # input/image 支持跳转链接
#   required:   True   # SaaS 后台保存时必填校验
#   hidden:     True   # 填值界面隐藏该项 (结构仍保留, 读取侧读到空值)
#   imageCheck: {"width":750,"height":320}  # image 限定宽高
#   multiple:   True   # category-* 多选, 值存为数组 ["父id|子id", ...]
#
# 分类选择类型 (仅 V2):
#   category-article / category-activity / category-promotion / category-tuan / category-gift
#   单选存 "父id|子id" 字符串; multiple:True 存 ["父id|子id", ...] 数组
config_items = {
    "tabs": [
        {
            "id": 1,
            "name": "公共配置",
            "configItems": [
                {
                    "id": 1,
                    "key": "logoList",
                    "name": "Logo列表",
                    "type": "list",
                    "description": "商场Logo配置",
                    "supportLink": False,
                    "children": [
                        {"id": 11, "key": "mallId", "name": "商场ID", "type": "input", "description": ""},
                        {"id": 12, "key": "logo", "name": "Logo", "type": "image", "description": ""}
                    ]
                },
                {
                    "id": 2,
                    "key": "bgImage",
                    "name": "背景图",
                    "type": "image",
                    "description": "会员卡背景图"
                }
            ]
        },
        {
            "id": 2,
            "name": "活动配置",
            "configItems": [
                {
                    "id": 3,
                    "key": "tabs",
                    "name": "Tab列表",
                    "type": "list",
                    "description": "动态Tab配置",
                    "supportLink": False,
                    "children": [
                        {"id": 31, "key": "label", "name": "Tab文案", "type": "input", "description": ""},
                        {
                            "id": 32,
                            "key": "sourceType",
                            "name": "取数来源",
                            "type": "select",
                            "description": "",
                            "supportLink": False,
                            "options": [
                                {"label": "团购", "value": "promotion"},
                                {"label": "优惠", "value": "coupon"},
                                {"label": "活动", "value": "activity"},
                                {"label": "积分换礼", "value": "gift"},
                                {"label": "社群种草", "value": "sns"}
                            ]
                        }
                    ]
                }
            ]
        }
    ],
    "permissions": ""
}

# 默认值 (示例: 键名是 configItems 的 key,不带 Tab 名前缀)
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
    "keyName": f"{KEY}配置",
    "keyDescription": "由 config-driven-component skill 生成",
    "configItemsJson": json.dumps(config_items, ensure_ascii=False),
    "configValuesJson": json.dumps(config_values, ensure_ascii=False),
    "permissionPoint": "",
    "MallID": MALL_ID
}

body = json.dumps(payload, ensure_ascii=False).encode('utf-8')
url = f"https://{HOST}{PATH}"

print(f"[init-config] POST {url}")
print(f"[init-config] MallID = {MALL_ID}, key = {KEY}")

req = urllib.request.Request(url, data=body, method='POST')
req.add_header('Content-Type', 'application/json;charset=UTF-8')
req.add_header('Cookie', COOKIE)
req.add_header('User-Agent', 'Mozilla/5.0')

try:
    with urllib.request.urlopen(req, timeout=30) as resp:
        print(f"[init-config] HTTP {resp.status}")
        result = resp.read().decode('utf-8')
        print("[init-config] response:")
        print(json.dumps(json.loads(result), indent=2, ensure_ascii=False))
except urllib.error.HTTPError as e:
    print(f"[init-config] HTTP Error {e.code}: {e.reason}")
    print(e.read().decode('utf-8'))
    exit(1)
except Exception as e:
    print(f"[init-config] Error: {e}")
    exit(1)
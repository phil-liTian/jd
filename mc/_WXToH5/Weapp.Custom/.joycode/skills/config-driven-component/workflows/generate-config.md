# 生成配置完整流程

全新接入配置驱动组件的端到端步骤。

---

## 第 1 步：规划配置结构

| 需求 | 类型 |
|------|------|
| 单张图片 / 背景图 | `image` |
| 文字 / 链接文案 | `input`（`supportLink: true` 可跳转） |
| 颜色值 | `color` |
| 图片列表 / 商品列表 | `list` |
| 多字段组合为单个对象 | `group` |
| 枚举选择（选项少） | `radio-group` |
| 枚举选择（选项多） | `select` |
| 跳转链接 | `link` 或 `input`（`supportLink: true`） |
| 文章/活动/优惠/团购/礼品分类 | `category-*`（加 `multiple: true` 可多选） |

key 用 camelCase（`bgImage`、`list`、`hintText`）。类型细节 → config-items-reference.md

> **可选开关字段：** `supportLink`（input/image 加跳转）、`multiple`（category-* 多选）、`required`（必填）、`hidden`（填值界面隐藏该项，仅保留结构）、`imageCheck`（image 限定宽高）。

---

## 第 2 步：编写 Python 初始化脚本

参考 `scripts/init-config-template.py`，或用多组件批量模式（推荐）。

### 单组件脚本

```python
#!/usr/bin/env python3
import json, urllib.request

HOST = 'mp.mallcoo.cn'          # 测试环境用 'mp-t.mallcoo.cn'
MALL_ID = 11916
COOKIE = 'your_cookie_here'
BASE_PATH = '/api/customv3/CustomPage'

config_items = {
    "tabs": [{
        "id": 1, "name": "公共配置",
        "configItems": [
            {"id": 1, "key": "bgImage", "name": "背景图", "type": "image",
             "supportLink": False, "required": True, "imageCheck": {"width": 750, "height": 320}},
            {"id": 2, "key": "list", "name": "列表", "type": "list", "supportLink": False,
             "children": [{"id": 21, "key": "photo", "name": "图片", "type": "image", "supportLink": True}]}
        ]
    }],
    "permissions": ""
}

config_values = {"bgImage": "", "list": []}  # 平铺 key，不加 Tab 名前缀

payload = {
    "key": "yourMallXxxConfig",          # {商场拼音}{组件功能}Config
    "keyName": "商场名-组件名配置",
    "configItemsJson": json.dumps(config_items, ensure_ascii=False),
    "configValuesJson": json.dumps(config_values, ensure_ascii=False),
    "MallID": MALL_ID
}

body = json.dumps(payload, ensure_ascii=False).encode('utf-8')
req = urllib.request.Request(f"https://{HOST}{BASE_PATH}/saveConfig", data=body, method='POST')
req.add_header('Content-Type', 'application/json;charset=UTF-8')
req.add_header('Cookie', COOKIE)
with urllib.request.urlopen(req, timeout=30) as resp:
    print(json.dumps(json.loads(resp.read()), ensure_ascii=False, indent=2))
```

### 多组件批量模式（推荐）

一个脚本注册多个 key，参考 `custom/南湾华发商都/temp/center/init-all.py`：

```python
configs = [
    ("nanwanSwiperPeekConfig", "南湾-轮播配置", swiper_config, swiper_values),
    ("nanwanTabSnsConfig", "南湾-Tab配置", tab_config, tab_values),
]
for key, name, items, values in configs:
    init_config(key, name, items, values)
```

脚本存放：`custom/{商场}/temp/center/init-all.py`

---

## 第 3 步：执行脚本

```bash
cd custom/{商场}/temp/center && python3 init-all.py
```

成功响应 `bizCode: 1`。如果失败检查：COOKIE 过期、MALL_ID 错误、KEY 已存在（重复 saveConfig 会覆盖）。

---

## 第 4 步：创建 apis/config.js

```javascript
import instance from './instance'

const CUSTOM_V3_BASE_URL = 'api/customv3'

export const getCustomConfig = (data, config = {}) =>
  instance(`${CUSTOM_V3_BASE_URL}/CustomPage/getConfig`, data, true, {
    mallIdKey: 'MallID',
    isSavePromise: true,     // 5s 内同一 key 共享请求
    apiName: `getConfig_${data.key}`,
    ...config,
  })

function getAppConfig(key) {
  return getCustomConfig({ key })
    .then(res => {
      const raw = res && res.d && res.d.data && res.d.data.configValuesJson
      try { return JSON.parse(raw) || {} } catch { return {} }
    })
    .catch(err => { console.warn(`[${key}] 读取失败`, err); return {} })
}

// 命名导出 — 一个 key 对应一个函数
export const getSwiperConfig = () => getAppConfig('nanwanSwiperPeekConfig')
export const getTabSnsConfig = () => getAppConfig('nanwanTabSnsConfig')
```

命名导出让调用方不需记忆 key 字符串，重命名时只改一处。

---

## 第 5 步：组件中读取配置

```javascript
import { getSwiperConfig } from '../../apis/config'

Component({
  data: { bgImage: '', list: [] },
  lifetimes: {
    attached() {
      getSwiperConfig().then(cfg => {
        this.setData({
          bgImage: cfg.bgImage || '',
          list: Array.isArray(cfg.list) ? cfg.list : [],
        })
      }).catch(err => console.warn('[component] 配置读取失败', err))
    },
  },
})
```

**关键规则：**
- 读取用 `lifetimes.attached()`，不用 `ready()` / `onLoad()`
- 失败用 `console.warn`，不用 `wx.showToast`
- 每个字段提供合理默认值

> 组件模板 → component-templates.md | 降级容错 → fallback-patterns.md

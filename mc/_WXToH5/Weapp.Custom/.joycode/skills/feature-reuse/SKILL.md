---
name: feature-reuse
description: 从已有商场项目复用功能（如停车、会员等）到新项目。遵循按需复制原则，避免重复引入定制通用文件夹中已有的文件。
---

# Feature Reuse

## 核心原则

- 先检查 `custom/定制通用文件夹/`，已有的文件**不复制**
- 只复制页面文件 + 项目特有依赖
- 复制后精简配置，删除未使用的路由

## 步骤

1. **分析功能依赖** — 读取源页面 `index.js` 识别所有 import

2. **检查定制通用文件夹**（避免重复引入已有文件）

   ```bash
   node bin/wxa.js status    # sharedComponents 字段列出共享层已有组件
   ls custom/定制通用文件夹/extra/apis/
   ls custom/定制通用文件夹/extra/extraUtils/
   ls custom/定制通用文件夹/extraComponents/
   ```

3. **按需复制**

   | 类型 | 操作 |
   |------|------|
   | 页面文件 `views/{feature}/*` | ✅ 复制 |
   | 页面组件 `views/{feature}/components/*` | ✅ 复制 |
   | 页面工具 `views/{feature}/utils/*` | ✅ 复制 |
   | extra 文件（api、组件等） | ⚠️ 先检查定制通用文件夹，只复制没有的 |

4. **配置路由** — 创建/更新 `config/route.js` 和 `config/{feature}.js`

5. **精简** — 删除未使用的路由和组件

## 示例：复用智能寻车

```bash
# 1. 检查定制通用文件夹
ls custom/定制通用文件夹/extra/extraUtils/getDataByTemplate2.js  # ✅ 已存在，不复制
ls custom/定制通用文件夹/extra/apis/park.js                      # ❌ 不存在，需复制

# 2. 复制
cp -r custom/星河集团/views/park/smartFindCar/* custom/新商场/views/park/smartFindCar/
cp -r Mall/views/park/components/ParkMenu       custom/新商场/views/park/components/
cp    Mall/views/park/utils/util.js             custom/新商场/views/park/utils/
cp    custom/星河集团/extra/apis/park.js        custom/新商场/extra/apis/
```

## 最终目录结构

```
custom/{商场}/
├── config/
│   ├── route.js         # 主路由（引入子路由）
│   ├── {feature}.js     # 功能子路由
│   └── ext.json
├── extra/
│   ├── _variables.scss
│   └── apis/{feature}.js  # 项目特有 API
└── views/{feature}/
    ├── {featurePage}/
    ├── components/
    └── utils/
```

## 检查清单

- [ ] 分析了源页面依赖（import 列表）
- [ ] 检查了定制通用文件夹
- [ ] 只复制了项目特有文件
- [ ] 主路由和功能子路由已配置
- [ ] 无重复文件，无空目录

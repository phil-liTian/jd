# Workflow: Feature Reuse

从其他商场复用功能，遵循按需复制原则。

## 核心原则

- 定制通用文件夹已有的文件**不复制**
- 只复制页面文件 + 项目特有依赖
- 复制后精简配置，删除未用路由

## 步骤

1. **分析功能依赖** — 读取源页面 `index.js` 识别 import 依赖

2. **检查定制通用文件夹**

   ```bash
   ls custom/定制通用文件夹/extra/apis/
   ls custom/定制通用文件夹/extra/components/
   ls custom/定制通用文件夹/extra/extraUtils/
   ls custom/定制通用文件夹/extraComponents/
   ```

3. **按需复制**
   - ✅ 页面文件：`views/{feature}/*`
   - ✅ 页面组件：`views/{feature}/components/*`
   - ✅ 页面工具：`views/{feature}/utils/*`
   - ⚠️ extra 文件：仅复制定制通用文件夹**没有**的

4. **配置路由** — 创建/更新 `config/route.js` 和 `config/{feature}.js`

5. **精简** — 删除未使用的路由和组件

## 示例：复用智能寻车

```bash
# 检查
ls custom/定制通用文件夹/extra/extraUtils/getDataByTemplate2.js  # ✅ 已存在，不复制
ls custom/定制通用文件夹/extra/apis/park.js                      # ❌ 不存在，需复制

# 复制
cp -r custom/星河集团/views/park/smartFindCar/* custom/新商场/views/park/smartFindCar/
cp -r Mall/views/park/components/ParkMenu       custom/新商场/views/park/components/
cp    Mall/views/park/utils/util.js             custom/新商场/views/park/utils/
cp    custom/星河集团/extra/apis/park.js        custom/新商场/extra/apis/
```

## 最终目录结构

```
custom/{商场}/
├── config/
│   ├── route.js       # 主路由
│   ├── parking.js     # 功能子路由
│   └── ext.json
├── extra/
│   ├── _variables.scss
│   └── apis/park.js   # 项目特有 API
└── views/park/
    ├── smartFindCar/
    ├── components/
    └── utils/util.js
```

## 检查清单

- [ ] 分析了源页面依赖
- [ ] 检查了定制通用文件夹
- [ ] 只复制了项目特有文件
- [ ] 主路由和功能路由已配置
- [ ] 无重复文件，无空目录

---
name: create-custom-component
description: 创建配置中心驱动的定制组件。适用于首页、个人中心、自定义页新增自定义组件，含文件创建、模板映射、MCP 注册、页面注册全流程。
---

# Create Custom Component

## 前置确认

- 组件名（camelCase）：如 `customSwiperPeek`
- 配置 key（templateMapping_c 中的 `key`）：格式 `{商场}-小程序-{页面}-{功能}`，如 `南湾华发商都-小程序-首页-轮播组件`
- 目标页面：首页 / 个人中心 / 自定义页

## 步骤

> 🛠 **工具优先**：骨架用 `node bin/wxa.js scaffold component <name> --page home --key "<配置key>"` 一键生成（四件套 + 模板 + 映射占位 + import 路径已固化），再按下方步骤 5-6 完成 MCP 注册与页面注册；本文步骤供手写/理解参考。

1. **读取 `.env.local`** 确认当前 `MALL` 值

2. **创建模板文件** `extra/templates/{name}.wxml`

   ```xml
   <template name="{name}CCode">
     <{name} isLogin="{{isLogin}}"/>
   </template>
   ```

   > `name` 必须带 `CCode` 后缀。`getData.js` 会执行 `value + "CCode"` 拼接，
   > 所以 templateMapping_c.js 的 `value` **不能带** CCode 后缀。

3. **创建组件四件套** `extra/components/{name}/index.{js,wxml,scss,json}`
   → 代码模板见本文档末尾 **代码模板** 章节

4. **配置模板映射** `extra/page/templateMapping_c.js`

   ```js
   module.exports = {
     templates: [{
       key: '南湾华发商都-小程序-首页-轮播组件',  // 中文格式，MCP 注册用
       value: 'customSwiperPeek',                  // 组件标签名，不带 CCode
       convert: function (data) { return data },
     }],
   }
   ```

5. **MCP 注册** 调用 `mp-mcp customComponent`

   ```json
   {
     "name": "南湾华发商都-小程序-首页-轮播组件",
     "template": "<customSwiperPeek isLogin=\"{{isLogin}}\"/>",
     "usedForType": 1,
     "mallName": "Mall测试商场",
     "html": "",
     "js": "",
     "css": ""
   }
   ```

   - `name` 必须与 templateMapping_c.js 的 `key` 完全一致
   - `usedForType`: `1` = 首页，`2` = 个人中心
   - `mallName`: 测试用 `Mall测试商场`（mallId 11916）

6. **注册到目标页面**（json + wxml 必须同步修改）

   | 文件 | 操作 |
   |------|------|
   | `{page}/index.json` | `usingComponents` 新增 `"/extra/components/{name}/index"` |
   | `{page}/index.wxml` | 顶部新增 `<import src="/extra/templates/{name}.wxml" />` |

   常用页面路径：
   - 首页：`views/home/index_c/`（或 `index/`，以 route.js 为准）
   - 个人中心：`views/user/center/`
   - 自定义页：`views/index/`

---

## 覆盖标准页面（如需）

仅当目标页面是标准版（`Mall/views/index/`），需要覆盖时：

1. 在 `custom/{商场}/views/index/` 创建四件套：`index.js / index.json / index.wxml / index.scss`
2. 在 `config/bin.js` 的 `act()` 中添加 `copy('views/index')`
3. wxml 中 template data **必须透传 isLogin**：

   ```xml
   <template is="{{item.template}}"
     data="{{data:item, idx:idx, urlJson:urlJson,
            countdown:countdown, IsGrayTheme:IsGrayTheme,
            pageKey:pageKey, isLogin:isLogin}}" />
   ```

---

## 代码模板

### index.js（配置中心驱动标准模式）

```js
import commonBehavior from '../commonBehavior'
import getDataByTemplate2 from '../../extraUtils/getDataByTemplate2'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      value: false,
      observer (value) {
        if (value) this.loadData()
      },
    },
  },
  data: { show: false, list: [] },
  methods: {
    loadData () {
      getDataByTemplate2('{configKey}', '{name}', ['photo', 'link'])
        .then(list => {
          if (!list || !list.length) return
          this.setData({ show: true, list })
        })
        .catch(err => console.warn('[{name}]', err))
    },
  },
})
```

### index.json

```json
{
  "component": true,
  "usingComponents": {
    "mc-image": "/extra/components/mc-image/index"
  }
}
```

---

## 常见错误

| 错误 | 后果 | 修复 |
|------|------|------|
| 跳过 MCP 注册 | 后台无法配置组件 | 创建本地文件后必须调用 customComponent |
| 跳过模板映射 | 组件无法渲染 | 配置 templateMapping_c.js 的 key/value |
| templateMapping value 带 CCode | 模板名拼接错误 | value 只写组件名，不加 CCode |
| json 路径用完整项目路径 | 构建后找不到 | 用 `/extra/components/{name}/index` |
| 覆盖页面漏 isLogin 透传 | 依赖 isLogin 的组件不加载 | template data 补 `isLogin:isLogin` |
| 覆盖页面未加 bin.js copy | 文件不进 dist | `act()` 中加 `copy('views/index')` |

## 自动校验（落盘后必跑）

```bash
node bin/wxa.js audit --path custom/{商场}/extra/components/{name}
```
覆盖上表大部分项：四件套齐全、`usingComponents` 绝对路径、无原生 `<image>`、无 `.wxss`、`templateMapping` value 不带 CCode、无行尾分号。**exit 0 才算完成。**

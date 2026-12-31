# 创建定制组件详细指南

## 示例场景

- 组件 value：`customUserEmployeeCard`
- 组件 key：`北京IFC-小程序-个人中心-员工卡组件`

## 创建步骤

### 1. 确定项目信息
- 当前项目 Mall 是 `.env.local` 中定义的 Mall
- 当前项目目录在 `custom/{MALL}`，引入时根目录为 `custom/{MALL}`
- 以下所有文件均保存在该目录下

### 2. 创建模板文件

在 `extra/templates/{组件value}.wxml` 创建模板文件，name 为 `{组件value}CCode`

```xml
<template name="{组件value}CCode">
  <!-- 模板内容 -->
</template>
```

### 3. 创建组件文件

在 `extra/components/{组件value}/index` 创建微信小程序组件，包括以下文件：
- `index.js`
- `index.wxml`
- `index.scss`
- `index.json`

组件中引入 `behavior('../commonBehavior.js')`，采用 ES6 import 模块引入。

**index.js 示例：**
```javascript
import behavior from '../commonBehavior.js'

Component({
  behavior: behavior,
  // 组件配置
})
```

将组件引入到 `extra/templates/{组件value}.wxml`

```xml
<template name="{组件value}CCode">
  <{组件value} />
</template>
```

### 4. 配置模板映射（重要）

根据项目实际情况，选择以下三种方式之一配置组件映射：

#### 方式1：extra/page/templateMapping_c.js（推荐）

适用于：项目中有 `extra/page/templateMapping_c.js` 文件

参考：`custom/万泰汇/extra/page/templateMapping_c.js`

```javascript
module.exports = {
  templates: [
    {
      key: '{组件key}',
      value: '{组件value}',
      convert: function (data) {
        return data
      },
    },
  ],
}
```

#### 方式2：extra/page/initPageData.js

适用于：项目中有 `extra/page/initPageData.js` 文件

参考：`custom/吾悦集团/extra/page/initPageData.js`

在 `templateMaping` 数组中添加组件映射：

```javascript
const templateMaping = [
  // ... 其他组件
  {
    key: '{组件key}',
    value: '{组件value}',
    convert: function (data) {
      return data
    },
  },
]
```

#### 方式3：页面同目录下的 index.js

适用于：特定页面定制组件，组件仅在某个页面使用

参考：`custom/新天地V2/views/home/index_c/index.js`

在页面 `index.js` 文件的 `templateMaping` 数组中添加：

```javascript
const templateMaping = [
  // ... 其他组件
  {
    key: '新天地-小程序-首页-滚屏消息组件',
    value: 'xtdscollinfo',
    convert: function (data) {
      return data
    },
  },
]
```

**如何判断使用哪种方式？**

1. 检查页面 `index.js` 文件，查看 `const initPageData = require('...')` 引入路径
2. 如果引入的是 `utils/page/initPageData.js`（标准工具类）：
   - 优先检查 `extra/page/templateMapping_c.js` 是否存在，存在则使用方式1
   - 否则检查 `extra/page/initPageData.js` 是否存在，存在则使用方式2
3. 如果页面 `index.js` 中直接定义了 `templateMaping` 数组，则使用方式3

### 5. 引入组件

根据组件使用位置,在对应页面的JSON中引入组件：

**首页组件：**

在 `views/home/index/index.json` 中引入组件：

```json
{
  "usingComponents": {
    "{组件value}": "/extra/components/{组件value}/index"
  }
}
```

在 `views/home/index/index.wxml` 中 `import extra/templates/{组件value}.wxml`：

```xml
<import src="/extra/templates/{组件value}.wxml" />
```

**个人中心组件：**

在 `views/user/center/index.json` 中引入组件：

```json
{
  "usingComponents": {
    "{组件value}": "/extra/components/{组件value}/index"
  }
}
```

在 `views/user/center/index.wxml` 中直接使用组件：

```xml
<!-- 直接使用组件,无需import模板 -->
<{组件value}></{组件value}>
```

**⚠️ 注意：组件路径统一使用 `/extra/components/` 开头，不要使用 `/custom/{project}/extra/components/`**

**⚠️ 注意：模板路径统一使用 `/extra/templates/` 开头，不要使用 `/custom/{project}/extra/templates/`**

### 6. 通过 mp-mcp 注册组件

**⚠️ 重要：必须调用 MCP 工具注册组件，否则无法在管理后台配置**

直接通过 mp-mcp `customComponent` 注册组件。

#### 组件名称命名规范（重要）

MCP注册时的 `name` 参数必须是**中文格式**，遵循规则：`{项目}-小程序-{页面位置}-{组件名}`

| 组成部分 | 说明 | 示例 |
|---------|------|------|
| 项目 | 商场/集团名称 | 荟聚集团、北京IFC |
| 页面位置 | 组件所在页面 | 首页、个人中心 |
| 组件名 | 组件功能描述 | tab组件、员工卡组件 |

**命名示例：**
- ✅ `荟聚集团-小程序-首页-tab组件`
- ✅ `北京IFC-小程序-个人中心-员工卡组件`
- ❌ `customSection` (英文驼峰，这是代码中的value，不是MCP name)
- ❌ `荟聚集团-小程序-首页-定制板块模块` (组件名应简洁直观)

**注意：** `name`(MCP注册名称) 和 `value`(代码中的组件名) 是两个不同的概念：
- `name` = 中文格式，如 `荟聚集团-小程序-首页-tab组件`，用于管理后台展示和识别
- `value` = 英文驼峰，如 `customSection`，用于代码中的template映射和组件引用

#### 修改已注册组件名称

如果MCP注册时组件名称有误，可通过管理后台API修改：

1. **查询组件记录** — 获取ID和MallID映射
   ```bash
   curl -s 'https://mp.mallcoo.cn/CustomPageItem/CustomPageItemListView' \
     -H 'Cookie: your_cookie_here' \
     --data-raw 'UsedForType=1&Name=错误名称关键词'
   ```

2. **修改组件名称** — 逐条调用DoSave接口
   ```bash
   curl -s 'https://mp.mallcoo.cn/CustomPageItem/DoSave' \
     -H 'Cookie: your_cookie_here' \
     -H 'Content-Type: application/x-www-form-urlencoded' \
     --data-raw 'UsedForType=1&ID=记录ID&Name=URL编码的新名称&Html=&Js=%3Cjs%3E%3C%2Fjs%3E&Css=&MallID=商场ID'
   ```

3. **修改后同步更新代码** — 更新 `templateMapping_c.js` 中的 key 值为新名称

#### 参数说明
- 无需读取本地文件
- `html`、`js`、`css`、`template` 入参为空字符串
- 环境为 `production`
- 商场名称为 `.env.local` 中定义的 Mall
- `usedForType`: 1=首页组件, 2=个人中心组件

#### MCP 工具调用示例

```javascript
{
  "name": "{组件value}",
  "template": "",
  "usedForType": 1, // 1: 首页, 2: 个人中心
  "html": "",
  "js": "",
  "css": "",
  "mallName": "{MALL名称}",
  "env": "production"
}
```

## 完整流程检查清单

创建组件时，确保完成以下所有步骤：

- [ ] 1. 读取 `.env.local` 确认项目名称
- [ ] 2. 创建模板文件 `extra/templates/{组件value}.wxml`
- [ ] 3. 创建组件文件 `extra/components/{组件value}/index.{js,wxml,scss,json}`
- [ ] 4. **配置模板映射** `extra/page/templateMapping_c.js` 或 `extra/page/initPageData.js`
- [ ] 5. **在页面 JSON 中引入组件** `views/{home|user}/index/index.json`
- [ ] 6. **在页面 WXML 中引用模板** `views/{home|user}/index/index.wxml`
- [ ] 7. **调用 MCP 注册组件** `mp-mcp customComponent`

## 注意事项

1. 组件命名遵循小驼峰命名法
2. 所有路径使用相对路径，以组件所在位置为基准
3. 使用 ES6 import 语法引入模块
4. MCP 工具调用时确保环境参数正确
5. 组件创建完成后需要验证路由和模板映射是否正确
6. **组件路径和模板路径统一使用 `/extra/` 开头，不要包含项目名称**
7. **必须完成所有步骤：创建文件 → 配置映射 → 引入组件 → MCP注册**

## 路径引用规范

### 组件引用（index.json）
```json
// ✅ 正确
"member-info": "/extra/components/memberInfo/index"

// ❌ 错误
"member-info": "/custom/龙凤PRSCO/extra/components/memberInfo/index"
```

### 模板引用（index.wxml）
```xml
<!-- ✅ 正确 -->
<import src="/extra/templates/memberInfo.wxml" />

<!-- ❌ 错误 -->
<import src="/custom/龙凤PRSCO/extra/templates/memberInfo.wxml" />
```

**原因**：构建系统会自动映射 extra 目录，使用完整项目路径会导致构建后路径错误，组件无法找到。
# 新增页面详细指南

## 功能说明

### 示例场景
- 当前项目 Mall：新天地（项目 ID: 13000，通过 shell-mcp 查询）
- 新增功能：预约车位
- 功能目录：`views/parkReservation/index`

## 创建步骤

### 1. 确定项目信息
- 当前项目 Mall 是 `.env.local` 中定义的 Mall
- 当前项目目录在 `custom/{MALL}`，引入时根目录为 `custom/{Mall}`
- 以下所有文件均保存在该目录下

### 2. 创建页面文件

新增小程序页面文件目录 `{功能目录}/index.js|wxml|scss|json`

#### 2.1 创建 wxml 模板

```xml
<mc-head backdelta="1" homeurl="123123" title="{功能}" />
<view class="page-container">
  <!-- 页面内容 -->
</view>
```

#### 2.2 创建 scss 模板

```scss
@import "../../../extra/variables";

.page-container {
  width: 100vw;
  min-height: 100vh;
  background-color: #fff;
}
```

#### 2.3 创建 json 模板

```json
{
  "usingComponents": {
    "mc-head": "/components/mc-head/mc-head",
    "mc-image": "/extra/components/mc-image/index"
  }
}
```

#### 2.4 创建 js 模板

```javascript
import master from '../../../utils/app/master'

Page(master.build({
  data: {
    // 页面数据
  },
  onLoad(options) {
    // 页面加载
  }
}))
```

### 3. 添加路由配置

在 `config/route.js` 新增路由，`path` + `subpackage` 为新增页面的路径：

```javascript
{
  /* {功能} */
  rule: '/a\\/custom\\/\\d*\\/parkReservation/index',
  path: '/index/index',
  auth: true,
  subpackage: 'views/parkReservation',
  isNew: true,
  meta: {
    mrk: '',
  },
},
```

**路由规则说明：**
- `rule`: 正则表达式，匹配 URL 路径
- `path`: 页面文件路径（相对于 subpackage）
- `auth`: 是否需要登录认证
- `subpackage`: 子包名称
- `isNew`: 是否为新页面
- `meta.mrk`: 埋点标识（下一步添加）

### 4. 添加埋点

#### 4.1 查询项目 ID

使用 shell-mcp 的 `query_projects` 工具查询项目 ID：

```javascript
{
  "keyword": "{MALL名称}"
}
```

#### 4.2 新增埋点

使用 shell-mcp 的 `add_track_mark` 工具添加页面埋点：

```javascript
{
  "marks": [
    {
      "name": "{功能}",
      "trackType": "page",
      "scope": "CUSTOMIZED",
      "firstModule": 26
    }
  ],
  "projects": [{项目ID}]
}
```

#### 4.3 查询埋点信息

使用 shell-mcp 的 `query_track_marks` 工具查询新增的埋点 mrk：

```javascript
{
  "keyword": "{功能}",
  "trackType": "Page",
  "scope": "CUSTOMIZED"
}
```

将返回的 `mrk` 值填入路由配置的 `meta.mrk` 字段。

### 5. 更新 app.json

如果使用了分包，需要在 `app.json` 中添加分包配置：

```json
{
  "subPackages": [
    {
      "root": "views/parkReservation",
      "name": "parkReservation",
      "pages": [
        "index/index"
      ]
    }
  ]
}
```

## 完整示例

### 创建预约车位页面

```bash
# 1. 创建目录
mkdir -p custom/新天地/views/parkReservation/index

# 2. 创建文件
touch custom/新天地/views/parkReservation/index/index.js
touch custom/新天地/views/parkReservation/index/index.wxml
touch custom/新天地/views/parkReservation/index/index.scss
touch custom/新天地/views/parkReservation/index/index.json
```

**index.wxml:**
```xml
<mc-head backdelta="1" homeurl="123123" title="预约车位" />
<view class="page-container">
  <!-- 预约车位内容 -->
</view>
```

**index.scss:**
```scss
@import "../../../extra/variables";

.page-container {
  width: 100vw;
  min-height: 100vh;
  background-color: #f5f5f5;
}
```

**index.json:**
```json
{
  "usingComponents": {
    "mc-head": "/components/mc-head/mc-head",
    "mc-image": "/extra/components/mc-image/index"
  }
}
```

**index.js:**
```javascript
import master from '../../../utils/app/master'

Page(master.build({
  data: {
    parkingSpaces: []
  },
  onLoad(options) {
    this.loadParkingSpaces()
  },
  loadParkingSpaces() {
    // 加载车位数据
  }
}))
```

**路由配置 (config/route.js):**
```javascript
{
  /* 预约车位 */
  rule: '/a\\/custom\\/\\d*\\/parkReservation/index',
  path: '/index/index',
  auth: true,
  subpackage: 'views/parkReservation',
  isNew: true,
  meta: {
    mrk: 'park_reservation_page', // 从埋点查询获得
  },
},
```

## 注意事项

1. **路径引用**
   - 所有路径使用相对路径
   - 样式文件注意 `@import` 的路径层级
   - 组件路径从根目录开始（使用 `/` 开头）

2. **命名规范**
   - 功能目录使用英文小驼峰命名
   - 页面标题使用中文
   - 埋点名称使用中文

3. **埋点配置**
   - 必须先查询项目 ID
   - 添加埋点后再查询 mrk 值
   - mrk 值填入路由配置的 `meta.mrk` 字段

4. **分包配置**
   - 大型页面建议使用分包
   - 单个包大小不超过 2MB
   - 总分包大小不超过 20MB

5. **测试验证**
   - 路由跳转是否正常
   - 页面样式是否正确
   - 埋点是否正常上报

## 常见问题

### Q: 页面跳转后白屏？
A: 检查路由配置是否正确，确认页面文件路径和 app.json 中配置是否一致。

### Q: 样式文件未生效？
A: 检查 `@import` 路径是否正确，确认 `extra/variables` 文件存在。

### Q: 埋点未上报？
A: 确认 mrk 值已正确填入路由配置，检查埋点配置是否完整。

### Q: 组件引入报错？
A: 检查组件路径是否正确，确认组件文件是否存在且配置正确。
# 配置项类型参考

15 种 configItem 类型完整说明（10 种基础类型 + 5 种分类选择类型）。

---

## 公共字段

| 字段 | 类型 | 说明 |
|------|------|------|
| `id` | number | 唯一标识，排序渲染用 |
| `key` | string | 字段键名，对应 configValuesJson 中的 key |
| `name` | string | 后台展示名称 |
| `type` | string | 配置项类型 |
| `description` | string | 后台提示文案（可空） |
| `supportLink` | boolean | 是否支持跳转链接（仅 input/image） |
| `required` | boolean | SaaS 后台保存时校验，读取侧忽略 |
| `imageCheck` | object\|null | 图片宽高限制（仅 image，SaaS 校验，读取侧忽略） |
| `multiple` | boolean | 是否多选（仅 category-*，V2）。开启后值存为数组 `["父id|子id", ...]` |
| `hidden` | boolean | 是否隐藏（填值界面不渲染、不参与必填校验，结构仍保留；读取侧读到空值） |
| `children` | array | 子项（仅 list / group） |
| `options` | array | 选项（仅 select / radio-group） |

> `required` / `imageCheck` 为 SaaS 后台字段，对本地化读取透明。

---

## 基础类型

### 1. input（文本输入）

```json
{"id": 1, "key": "title", "name": "标题", "type": "input", "supportLink": false}
```

- `supportLink: false` → `cfg.title` 是字符串
- `supportLink: true` → `cfg.title` 是 `{url, ...}` 对象

### 2. image（图片上传）

```json
{"id": 2, "key": "bgImage", "name": "背景图", "type": "image",
 "supportLink": false, "required": true, "imageCheck": {"width": 750, "height": 320}}
```

- `supportLink: false` → `cfg.bgImage` 是 URL 字符串
- `supportLink: true` → `cfg.bgImage` 是 `{url, link}` 对象
- `imageCheck`：限定精确宽高(px)，填 `0` 或缺省不限制。路径带后缀 `path?width=750&height=320`

### 3. color（颜色选择）

```json
{"id": 3, "key": "themeColor", "name": "主题色", "type": "color"}
```

- `cfg.themeColor` 是十六进制颜色字符串，如 `"#f7f7f7"`

### 4. input + supportLink（跳转链接）

```json
{"id": 4, "key": "link", "name": "跳转链接", "type": "input", "supportLink": true}
```

- `cfg.link` 是 `{Url, ...}` 对象，取值：`cfg.link && (typeof cfg.link === 'string' ? cfg.link : cfg.link.Url)`

### 5. link（链接选择器）

```json
{"id": 5, "key": "jumpLink", "name": "跳转链接", "type": "link"}
```

- 支持小程序内部页面和外部链接
- `cfg.jumpLink` 是**对象**（非字符串），形如 `{Url, ...}`，首字母大写
- **可能为 null**（未配置时），取值前判空：`cfg.jumpLink && cfg.jumpLink.Url`
- list 子项中同理：`it.link && it.link.Url`

### 6. list（列表）

```json
{"id": 6, "key": "list", "name": "图片列表", "type": "list", "supportLink": false,
 "children": [
   {"id": 61, "key": "photo", "name": "图片", "type": "image", "supportLink": true},
   {"id": 62, "key": "title", "name": "标题", "type": "input"}
 ]}
```

- `cfg.list` 是数组，每项结构由 `children` 定义，支持拖拽排序
- 读取时始终判断：`Array.isArray(cfg.list) ? cfg.list : []`

> **嵌套递归差异：** SaaS 后台支持 `children` 中再配 `list`（无限递归）；本地化读取侧能读到嵌套结构但需业务代码自行遍历，典型落地仅一层。

### 7. group（字段组合）

```json
{"id": 7, "key": "cardStyle", "name": "卡片样式", "type": "group", "supportLink": false,
 "children": [
   {"id": 71, "key": "bgColor", "name": "背景色", "type": "color"},
   {"id": 72, "key": "bgImage", "name": "背景图", "type": "image", "supportLink": false},
   {"id": 73, "key": "title", "name": "标题", "type": "input"}
 ]}
```

- `cfg.cardStyle` 是**单个对象**（不是数组），结构由 `children` 定义
- `configValuesJson` 存储：`{"cardStyle": {"bgColor": "#fff", "bgImage": "xxx", "title": "hello"}}`
- **与 list 的区别：** list 是数组（多项），group 是单个对象（一组字段组合）
- 后台 SaaS 内联渲染子项（不弹窗），与 list 共用"管理子项"按钮配置 `children`

**读取示例：**

```javascript
const cardStyle = cfg.cardStyle || {}
const bgColor = cardStyle.bgColor || '#f7f7f7'
const bgImage = cardStyle.bgImage || ''
const title = cardStyle.title || ''
```

> **嵌套递归差异：** 同 list，SaaS 后台支持 `children` 中再配 group/list（无限递归）；本地化读取侧需自行遍历，典型落地仅一层。

### 8. select（下拉选择）

```json
{"id": 8, "key": "sourceType", "name": "取数来源", "type": "select",
 "options": [
   {"value": "promotion", "name": "促销活动", "previewType": "none", "previewContent": ""},
   {"value": "coupon", "name": "优惠券", "previewType": "text", "previewContent": "展示优惠券数据"}
 ]}
```

- `options.previewType`：`none` / `image` / `text`
- 适合选项较多（4+ 个）

### 9. radio-group（单选按钮组）

```json
{"id": 9, "key": "displayMode", "name": "展示模式", "type": "radio-group",
 "options": [
   {"value": "grid", "name": "网格模式", "previewType": "none"},
   {"value": "list", "name": "列表模式", "previewType": "none"}
 ]}
```

- 结构与 select 相同，适合选项较少（2-4 个），选项平铺展示

### 10. richtext / datetime

```json
{"id": 10, "key": "content", "name": "活动说明", "type": "richtext"}
{"id": 11, "key": "startTime", "name": "开始时间", "type": "datetime"}
```

- `richtext`：返回 HTML 字符串，用 `<rich-text>` 渲染
- `datetime`：返回时间字符串，如 `"2024-06-01 10:00:00"`

---

## 分类选择类型（V2 专属）

5 种类型均用 `el-cascader` 级联选择器，从后台分类接口拉取树形/平铺选项。**单选存储为 `"父id|子id"` 字符串**（仅选父级时为 `"父id"`，清空为 `""`）；**`multiple: true` 时存储为 `["父id|子id", ...]` 字符串数组**。

> 仅 V2（configList2 / saveConfig+saveValue）支持，V1 不可用。

### 存储与读取格式（单选）

| 场景 | 值 |
|------|-----|
| 选到二级 | `"338|339"` |
| 仅一级 | `"338"` |
| 未配置/清空 | `""` |

```javascript
const raw = cfg.projectCategoryIds || ''   // 如 "338|339"
const [cid, scid] = String(raw).split('|')
// cid=338(一级)  scid=339(二级，可能 undefined)
getArticleList({ cid, scid, ... })
```

### 存储与读取格式（多选）

`multiple: true` 时值形态从字符串变为数组。后台结构定义需加 `"multiple": true`。

| 场景 | 值 |
|------|-----|
| 选多个 | `["338|339", "340|341"]` |
| 选一个 | `["338|339"]` |
| 未配置/清空 | `[]` |

```javascript
// 多选：遍历数组逐项拆分
const rawArr = Array.isArray(cfg.projectCategoryIds) ? cfg.projectCategoryIds : []
// ["338|339", "340|341"] -> [{cid:'338',scid:'339'}, {cid:'340',scid:'341'}]
const items = rawArr.map(s => {
  const [cid, scid] = String(s).split('|')
  return { cid, scid }
})
```

> **读取侧兼容写法：** 不确定单选还是多选时，统一归一为数组再处理：
> ```javascript
> const arr = Array.isArray(cfg.x)
>   ? cfg.x
>   : (cfg.x ? [cfg.x] : [])
> ```

### 类型列表

| 类型 | key 示例 | 接口函数 | 响应结构 | 树形/平铺 |
|------|----------|----------|----------|-----------|
| `category-article` | `articleCategoryIds` | `getArticleCategoryTree` | `res.data.children[]`（`id/text/children`） | 树形 |
| `category-activity` | `activityCategoryIds` | `getPromotionCategoryTree({usedForType:'Activity'})` | `res.data[0].children[]` | 树形 |
| `category-promotion` | `couponCategoryIds` | `getPromotionCategoryTree({usedForType:'Promotion'})` | `res.data[0].children[]` | 树形 |
| `category-tuan` | `tuanCategoryIds` | `getTuanCategorys` | `res.d[]`（`Id/Name`） | 平铺 |
| `category-gift` | `giftCategoryId` | `getGiftCategoryPageList` | `res.d[]`（`ID/Name`） | 平铺 |

> **后台侧注意：** form-urlencoded 接口须用 `beforeReq` 钩子在 MallID 注入后再 `qs.stringify`。`el-cascader` 保持 `emitPath: true`，用 `onCategoryChange` 将路径数组 join 为 `"父id|子id"`；回显时 split 为数组。`@visible-change` 打开时加载选项；`mounted` 检测到已有值须提前 `loadCategoryList()` 确保回显。**多选：`cascaderProps` 加 `multiple: true`（保留 `checkStrictly: true` 可独立勾选任意层级），建议加 `collapse-tags` 折叠标签；`onCategoryChange` 按多选模式将多条路径存为 `["父id|子id", ...]` 数组。**
>
> **本地化读取侧：** 按 `|` 拆分 ID 调用对应列表接口即可，无需感知后台级联逻辑。

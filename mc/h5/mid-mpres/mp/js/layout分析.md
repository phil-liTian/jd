# mp/js/layout.js 菜单高亮逻辑

> 文件：`mp/js/layout.js`
> 菜单数据结构（三级）：`MenuList[] → ChildMenuList[] → ChildMenuList[]`

---
## 一、高亮分层
| 层级 | 实现函数 | 高亮方式 |
| --- | --- | --- |
| 一级 | `initFirstMenu` | DOM 显隐：`$('#sideBar .sidelistall').eq(siteID).show()` |
| 二级 | `initSecAndThirdMenu` | 数据层：`secitem.active = true` → 模板渲染 `class="initcur"` |
| 三级 | `initSecAndThirdMenu` | 数据层：`thirditem.active = true` → 模板渲染 `class="cur"` |
| 系统层（无 mallID） | `initSysMenu` | 两级版本，写 `sysId/sysSiteId` 给模板 |

`menuHandle` 中调用顺序：先 `initSecAndThirdMenu`（标记 active）→ 模板渲染 → `initFirstMenu`（一级显隐）。

---

## 二、一级菜单高亮
```js
// initFirstMenu
for (i = 0..MenuList.length) {
  if (item.GroupID == groupID) {   // groupID 来自 URL ?groupID=
    siteID = i
    this.siteID = i
    break
  }
}
$('#sideBar .sidelistall').eq(siteID).show().siblings(...).hide()
```

- **匹配字段**：URL 参数 `groupID` ↔ 一级菜单 `item.GroupID`；
- **效果**：只显示命中的一级面板，其余隐藏；
- **按钮高亮**：模板里 `class="{{=item.GroupID==it.groupID?"cur":""}}"`。

> ⚠ `groupID` 不是集团 ID，是一级菜单高亮标识符；集团 ID 是 `mgroupID`。

---

## 三、二级/三级菜单高亮（核心）
### 3.1 URL 规范化

对当前页 `location.href` 和每个三级菜单 `ooo.Url` 都做相同处理：

```js
pageUrl = location.href.split('?')[0].split('//')[1]   // 1. 去协议 + 去 query
if (pageUrl 末尾是 '/')  去掉末尾 '/'                  // 2. 去末尾斜杠
arr = pageUrl.split('/')
lastvalue = arr[arr.length - 1]
if (/^\d+$/.test(lastvalue)) {                          // 3. 末段是纯数字 → 裁掉
  arr.splice(arr.length - 1)
  pageUrl = arr.join('/')
}
// 最终比较：oooUrl.toLocaleLowerCase() == pageUrl.toLocaleLowerCase()
```

**关键点**：
1. 比较的是 path 部分（去 query、去协议、去末尾斜杠）；
2. 大小写不敏感；
3. **末段纯数字会被裁掉**——这正是详情页/编辑页命中列表页菜单的关键。

### 3.2 详情页/编辑页如何命中列表页菜单

以商场员工列表页 `.../Employee/List` 为例：

| 页面 | URL path（规范化后） | 命中菜单 |
| --- | --- | --- |
| 列表页 | `.../employee/list` | `Employee/List` 三级菜单 ✓ |
| 编辑页（路由式） | `.../employee/edit/123` → 裁掉 `123` → `.../employee/edit` | 不命中 `List` ✗ |
| 编辑页（query 式） | `.../employee/edit?id=123` → 去 query → `.../employee/edit` | 不命中 `List` ✗ |
| 详情页（id 在末段） | `.../employee/detail/123` → 裁掉 `123` → `.../employee/detail` | 不命中 `List` ✗ |

**结论**：`initSecAndThirdMenu` 的"末段数字裁剪"只能让**同 path 的数字详情页**命中**同 path 菜单**，无法让 `edit/detail` 命中 `list`。要让编辑页高亮列表页菜单，常见做法是：

1. **统一 path**：编辑页用 `.../Employee/List/123` 形式，裁掉 `123` 后等于 `.../Employee/List`，命中列表菜单；
2. **URL 带 groupID**：编辑页 URL 显式带 `?groupID=xxx`，一级菜单照常高亮；二/三级仍需 path 匹配；
3. **后端菜单配置**：在权限菜单树里为编辑页单独配一个三级项，`Url` 填编辑页 path，让 path 直接对齐（最稳妥）；
4. **`isSpecChannel` 分支**：仅适用于同 path 多渠道场景，不解决 path 不同的问题。

### 3.3 命中后的回退逻辑
```js
if (oooUrl.toLocaleLowerCase() == pageUrl.toLocaleLowerCase()) {
  oo.active = true                                   // 父二级激活
  if (ooo.IsDisPlay) {
    ooo.active = true                                // 三级可见 → 激活
  } else {
    for (t = iii; t--; t >= 0) {                     // 三级不可见 → 向前找最近可见三级
      if (oomenus[t].IsDisPlay) { oomenus[t].active = true; break }
    }
  }
  return false                                       // 跳出双层 each
}
```

- **三级不可见时**：在该二级下**向前**找最近一个 `IsDisPlay=true` 的三级项顶替高亮，避免二级展开后无选中项；
- `IsDisPlay` 由后端权限控制，决定该三级项是否对当前用户可见；
- **模板只渲染 `IsDisPlay=true` 的项**（`{{?thirditem.IsDisPlay}}...{{?}}`），不可见项不会出现在 DOM 里，但仍参与 URL 匹配。

### 3.4 利用回退逻辑实现"编辑页高亮列表页菜单"（推荐做法）

把"编辑"作为"列表"的**下一个**三级菜单项，且 `IsDisPlay=false`：

```
二级：员工管理
  ├─ 三级：员工列表   Url=.../Employee/List   IsDisPlay=true   ← 渲染、可点击
  └─ 三级：员工编辑   Url=.../Employee/Edit   IsDisPlay=false  ← 不渲染，仅参与匹配
```

在编辑页 `.../Employee/Edit` 时：

1. 遍历到"员工编辑"项，path 全等命中；
2. `oo.active = true`（"员工管理"二级激活）；
3. `ooo.IsDisPlay === false` → 进入回退循环，**向前**找到 `IsDisPlay=true` 的"员工列表"项，设其 `active = true`；
4. 模板渲染时"员工编辑"项不输出（`IsDisPlay=false`），"员工列表"项输出且带 `cur` 类。

**效果**：编辑页面上，左侧菜单的"员工列表"高亮，"员工编辑"项不显示。

**约束**：
- 编辑项必须排在列表项**之后**（回退是向前找）；
- 编辑项 path 必须与列表项 path 不同（否则会先命中列表项自己）；
- 列表项 `IsDisPlay` 必须为 `true`（否则回退找不到可见项）。

### 3.5 特殊渠道匹配（isSpecChannel）

```js
if (isSpecChannel) {
  oooChanel = getParam('channel', ooo.Url.split('?')[1])
  if (ooo.IsDisPlay && oooChanel == pageChannel) {   // pageChannel = 当前 URL ?channel=
    oo.active = true; ooo.active = true
    return false
  }
}
```

当 URL 带 `isSpecChannel` 参数时，改用 `channel` 参数匹配——用于同一 path 下多渠道复用页面。

---

## 四、高亮 CSS 类映射
| 类名 | 含义 | 由谁加 |
| --- | --- | --- |
| `cur` | 一级激活 / 三级激活 | 模板：`item.GroupID==it.groupID` / `thirditem.active` |
| `initcur` | 二级初始展开项 | 模板：`secitem.active?"initcur":""` |
| `initcur-inactive` | `initcur` 折叠态 | `eventList` 二级点击 toggle |
| `active` | 二级展开态（非 initcur） | `eventList` 二级点击 toggle |

---

## 五、一级菜单 icon 显示逻辑
### 5.1 图标映射表 `Layout.icons`
```js
icons: {
  0:  'micon-home',        // 首页
  1:  'micon-operate',     // 运营
  3:  'micon-transaction', // 交易
  4:  'micon-configure',   // 配置
  5:  'micon-member',      // 会员
  6:  'micon-service',     // 服务
  7:  'micon-page',        // 页面
  8:  'micon-manage',      // 管理
  12: 'micon-marketing',   // 营销
  11: 'micon-log',         // 日志
  13: 'micon-qy',          // 企业
}
```

key 是一级菜单项的 `GroupID`，value 是 icon 字体类名（CSS 中定义的 `micon-*`）。

### 5.2 渲染位置
仅在**商场层一级菜单模板** `sideBarTpl` 中使用：

```js
'<span class="menu-imgicon"><i class="{{=it.icons[item.GroupID]}}"></i></span>' +
```

- `it.icons` 在 `menuHandle` 中由 `result.icons = that.icons` 注入；
- 一级菜单项的 `GroupID` 去映射表查类名，查到则渲染对应 icon；
- **二/三级菜单不显示 icon**；
- **系统层模板 `sideBarSysTpl` 不渲染 icon**（运营平台系统层一级是文字标题，二级用 `micon-jiantouyou` 箭头）。

### 5.3 缺失 key 的行为
映射表只覆盖 `GroupID` ∈ `{0,1,3,4,5,6,7,8,11,12,13}`。若后端返回的一级菜单 `GroupID` 不在此集合（如 2、9、10、14+），`it.icons[item.GroupID]` 返回 `undefined`，`<i class="undefined">` 不会命中任何字体图标，**该一级菜单项 icon 区域为空**，但不影响文字和高亮逻辑。

### 5.4 图标与高亮的关系

icon 类名由 `GroupID` 决定，**与是否高亮无关**：高亮（`cur`）只看 `item.GroupID == it.groupID`，icon 看的是 `it.icons[item.GroupID]` 是否存在。两者独立。

---

## 六、高亮匹配流程图
```
当前页 URL
   │
   ├──────────────────────────────┐
   │                              │
[一级] groupID == item.GroupID ?        ← initFirstMenu (DOM 显隐)
   │
[二级/三级] 遍历 ChildMenuList         ← initSecAndThirdMenu (数据层 active)
   │
   ├─ isSpecChannel? → channel 参数匹配
   │
   └─ 否 → URL 规范化后全等比较
            （去 query / 末尾斜杠 / 末段纯数字 / 小写）
            │
            ├─ 命中三级可见 → 三级 active + 父二级 active
            └─ 命中三级不可见 → 父二级 active + 向前找最近可见三级 active
```

---

## 七、绑定列表页高亮的实操建议
要让"编辑/详情页"自动高亮"列表页"菜单，按可行性从高到低：

1. **列表项后追加隐藏编辑项**（推荐）：菜单树里在"列表"之后配一个"编辑"三级项，`Url=编辑页 path`、`IsDisPlay=false`。命中编辑页时回退逻辑会把高亮顶替到前一个可见的列表项。详见 3.4。
2. **菜单树里给编辑页配独立可见三级项**，`Url` 直接填编辑页 path，path 对齐即命中（编辑页高亮"编辑"菜单本身，而非"列表"）。
3. **编辑页路由与列表页同 path 前缀 + 数字末段**，如 `Employee/List/123`，裁掉 `123` 后命中 `Employee/List`。
4. **编辑页 URL 显式带 `?groupID=xxx`**，保证一级高亮；二/三级仍受 path 匹配限制。
5. 同 path 多渠道场景用 `?isSpecChannel=1&channel=xxx` 走 channel 分支。

注意：方案 3 只对"末段是纯数字"的 URL 生效；`edit`/`detail` 这类字母末段不会被裁剪，需走方案 1/2。

---

## 八、相同 GroupID 多个一级菜单的高亮行为
### 8.1 问题背景
如截图所示，接口返回的菜单数据中，"商城"（ID: 7）和"企采"（ID: 14）的 `GroupID` 都是 `"3"`。
### 8.2 模板渲染逻辑

`sideBarTpl` 中一级菜单高亮判断（第 850 行）：

```js
'<li class="{{=item.GroupID==it.groupID?"cur":""}}" data-item="{{=item.isGo}}">'
```

条件是 `item.GroupID == it.groupID`，遍历所有一级菜单项时，**所有 GroupID 与 URL 参数 `groupID` 相等的菜单项都会加上 `cur` 类**，即同时高亮。

### 8.3 二级面板展示逻辑
`initFirstMenu` 方法中（第 521 行）：

```js
for (var i = 0; i < menus.length; i++) {
  if (item.GroupID == groupID) {
    siteID = i
    this.siteID = i
    break   // 找到第一个匹配即 break
  }
}
$('#sideBar .sidelistall').eq(siteID).show().siblings(...).hide()
```

`break` 保证只取**第一个**匹配的一级菜单索引，展开对应的二级面板。

### 8.4 结论
| 行为 | 结论 |
| --- | --- |
| 视觉高亮（`cur` 类） | **所有** GroupID 相同的一级菜单项都高亮 |
| 二级面板展开 | 只展开**第一个**匹配的一级菜单对应的二级面板 |

若需要精确控制哪个菜单高亮，应确保各一级菜单的 `GroupID` 在同一套菜单数据中唯一，或在页面 URL 中配合菜单项 ID 而非 GroupID 来定位高亮。

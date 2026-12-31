# 降级容错模式 + 验证清单

## 核心原则

1. **禁止用户可感知报错** — 配置读取失败不调用 `wx.showToast`
2. **仅打印日志** — 用 `console.warn` 记录
3. **先渲染默认数据** — 避免配置读取期间空白
4. **isSavePromise 共享请求** — 同一 key 5s 内只请求一次，多组件无需去重

---

## 模式 1：先渲染默认，再合并配置

```javascript
const defaultList = getApp().globalData.someList || []
this.setData({ list: defaultList })

getXxxConfig().then(cfg => {
  this.setData({ list: mergeWithDefault(defaultList, cfg) })
}).catch(err => console.warn('[component] 配置读取失败，保留默认', err))
```

## 模式 2：配置失败时回退默认值

```javascript
const DEFAULT_COLOR = '#f7f7f7'
getXxxConfig().then(cfg => {
  this.setData({ bgColor: cfg.bgColor || DEFAULT_COLOR })
}).catch(err => {
  console.warn('[component] 配置读取失败', err)
  this.setData({ bgColor: DEFAULT_COLOR })
})
```

## 模式 3：配置失败时静默（字段可选）

```javascript
getXxxConfig().then(cfg => {
  if (cfg.bgImage) this.setData({ bgImage: cfg.bgImage })
}).catch(err => console.warn('[component] 可选配置读取失败', err))
```

SCSS 兜底：

```scss
.member-card {
  background: linear-gradient(147deg, rgba(255,245,226,1) 0%, rgba(235,241,255,1) 100%);
}
.member-card--has-bg {
  background-size: cover; background-position: center; background-repeat: no-repeat;
}
```

## 模式 4：group 对象判空

```javascript
// group 数据为单个对象（非数组），先 || {} 兜底再逐字段取值
getXxxConfig().then(cfg => {
  const group = cfg.cardStyle || {}
  this.setData({
    bgColor: group.bgColor || '#f7f7f7',
    bgImage: group.bgImage || '',
    title: group.title || '默认标题',
  })
}).catch(err => console.warn('[component] group 配置读取失败', err))
```

嵌套 group：`const inner = (cfg.parent || {}).child || {}` 再逐字段取值。

---

## 验证清单

### 配置结构

- [ ] Python 脚本执行后响应 `bizCode: 1`
- [ ] 后台 `/a/custom/common/ConfigList2/index` 可见新 key
- [ ] 各字段类型显示正确（image/list/color/group 等）
- [ ] list 子项可添加、删除、拖拽排序
- [ ] group 子项内联渲染正确

### 小程序读取

- [ ] 组件 `attached` 时 Network 可见 `getConfig` 请求
- [ ] `configValuesJson` 解析后字段名与代码一致（平铺 key，不带 Tab 名前缀）
- [ ] 多组件用同一 key 时 Network 只有一次请求（`isSavePromise` 生效）

### 降级

- [ ] 拦截 getConfig 返回 500 后，组件显示默认值，无 Toast 报错
- [ ] 后台配置值为空时，组件正常渲染（字段默认值生效）
- [ ] WXML 字段绑定与 data 初始值一致（无 undefined 渲染警告）

### 变更生效

- [ ] 后台修改配置值，重新进入页面后读取到新值

# 天环广场 - 优惠活动列表页面标题配置使用指南

## 配置状态

✅ 配置已初始化成功

- **配置 Key**: `THPromotionConfig`
- **商场 ID**: 11916 (Mall测试商场), 11572 (天环广场)
- **后台地址 (11916)**: https://mp.mallcoo.cn/a/custom/common/ConfigEdit2/THPromotionConfig?MallID=11916
- **后台地址 (11572)**: https://mp.mallcoo.cn/a/custom/common/ConfigEdit2/THPromotionConfig?MallID=11572

---

## 配置字段说明

| 字段 | 类型 | 说明 | 默认值 |
|------|------|------|--------|
| `pagetitle` | input | 优惠/活动列表页面的标题文本 | 空(使用接口返回值或默认值) |

---

## 标题显示优先级

页面标题按照以下优先级显示:

1. **配置中心 `pagetitle`** (如果配置了值)
2. **接口返回 `Title`** (从 `GetListIndex` 接口获取)
3. **默认值**:
   - 活动列表 (type=1): "活动列表"
   - 优惠列表 (type=0): "优惠列表"

---

## 如何配置标题

### 方式一: 在后台可视化配置

1. 访问配置中心后台: https://mp.mallcoo.cn/a/custom/common/ConfigEdit2/THPromotionConfig?MallID=11572
2. 登录后台
3. 在"页面标题"字段填写你想要显示的标题
4. 点击保存

### 方式二: 使用脚本配置

```bash
cd /Users/liuyong84/Desktop/weapp/custom/天环广场/temp/scripts

# 编辑 save-promotion-value.py 文件
# 将 configValues 中的 pagetitle 改为你想要的标题
# 例如: "pagetitle": "精彩活动"

# 执行脚本
python3 save-promotion-value.py
```

---

## 测试验证

### 1. 后台验证

访问配置详情页查看配置值:
https://mp.mallcoo.cn/a/custom/common/ConfigDetail2/THPromotionConfig?mallID=11572

### 2. 小程序验证

1. 在微信开发者工具中打开项目
2. 导航到优惠列表页面或活动列表页面
3. 查看页面标题是否显示配置的值

### 3. 使用验证脚本

```bash
cd /Users/liuyong84/Desktop/weapp/custom/天环广场/temp/scripts
python3 verify-promotion-config.py
```

---

## 配置示例

### 示例 1: 配置固定标题

```json
{
  "pagetitle": "精彩活动"
}
```

效果: 无论访问优惠列表还是活动列表,都显示"精彩活动"

### 示例 2: 留空使用默认值

```json
{
  "pagetitle": ""
}
```

效果:
- 活动列表 (type=1) 显示: "活动列表"
- 优惠列表 (type=0) 显示: "优惠列表"

或显示接口返回的 `Title` 字段值(如果有)

---

## 降级容错

配置中心读取失败时,页面会自动降级到接口返回值或默认值,不会影响用户使用。

代码位置: `custom/天环广场/views/promotion/index/index.js`

```javascript
// 先从配置中心读取 pageTitle
getPromotionConfig().then(cfg => {
  const configTitle = cfg.pagetitle || ''
  that.setData({ _configPageTitle: configTitle })
}).catch(err => {
  console.warn('[promotion] 配置读取失败', err)
})

// 优先级: 配置中心 > 接口返回 > 默认值
const title = configTitle || result.Title || (that.data.type == 1 ? '活动列表' : '优惠列表')
```

---

## 相关文件

- **配置初始化脚本**: `custom/天环广场/temp/scripts/init-promotion-config.py`
- **配置写入脚本**: `custom/天环广场/temp/scripts/save-promotion-value.py`
- **配置验证脚本**: `custom/天环广场/temp/scripts/verify-promotion-config.py`
- **页面代码**: `custom/天环广场/views/promotion/index/index.js`
- **配置读取方法**: `custom/天环广场/extra/apis/commonConfig.js`
- **配置文档**: `custom/天环广场/配置中心.md`

---

## 注意事项

1. Cookie 有效期: 从浏览器复制的 Cookie 有时效性,过期后需重新获取
2. 配置即时生效: 配置保存后,小程序下次启动时即可生效
3. 字段命名: 配置字段 `pagetitle` 必须全小写,读取时使用 `cfg.pagetitle`
4. 优先级逻辑: 配置中心值优先级最高,会覆盖接口返回的标题

---

## 更新记录

- **2026-06-08**: 初始化配置,支持优惠活动列表页面标题配置

# 配置驱动组件联调检查清单模板

> 配置 Key: `yourConfigKey` | MallID: 12345 | 环境: 正式 (mp.mallcoo.cn)
> 后台地址: https://mp.mallcoo.cn/a/custom/common/ConfigDetail2/yourConfigKey?MallID=12345

## 自动化验证结果

| 检查项 | 结果 |
|--------|------|
| Python 脚本语法校验 | [ ] |
| 后台配置 getConfig 可读 | [ ] |
| configItemsJson 结构正确 | [ ] |
| configValuesJson 字段齐全 | [ ] |
| 小程序端 getCustomConfig 可调用 | [ ] |

## 微信开发者工具真机核对

### 1. switchMall - 商场 Logo (如适用)

- [ ] 首页顶部导航栏商场 Logo 正常显示
- [ ] 点击「切换」按钮,弹窗中各商场图标与配置后台一致
- [ ] 未在配置中维护 Logo 的商场显示默认图标
- [ ] 选择其他商场后小程序正确切换 mallId 并刷新

### 2. memberCard - 会员卡背景 (如适用)

- [ ] 个人中心会员卡背景图显示为配置后台所填 URL
- [ ] 未登录态卡片背景同样生效
- [ ] 清空背景图后刷新,卡片恢复默认样式(不破图)

### 3. activity - 动态 Tab (如适用)

- [ ] 首页活动板块 Tab 名称与配置一致
- [ ] 切换 Tab 后内容正确加载
- [ ] 滚动到底部触发「加载更多」
- [ ] 各取数源(promotion/coupon/activity/gift/sns)数据正常

### 4. 配置变更即时生效

- [ ] 在后台修改配置值 → 重新进入小程序首页,配置已生效
- [ ] 等待 5s 后再次进入,配置更新(考虑 isSavePromise 缓存)

### 5. 降级容错

- [ ] 在开发者工具 Network 面板拦截 getConfig 返回 500 → 组件正常展示默认数据
- [ ] 无 toast 弹窗,无白屏
- [ ] 控制台有 console.warn 日志

## 已知限制

1. `getCustomConfig` 的 `isSavePromise` 缓存为 5s,配置变更后需等 5s 或重新进入页面
2. 后台首次 `saveConfig` 不写默认值,需额外执行 `save-value-template.py`
3. configValuesJson 字段拼接规则: `Tab名称_fieldName`
4. MallID 必须显式传入,覆盖自动注入
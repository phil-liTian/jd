## 1. 配置结构定义

- [x] 1.1 在 init-home-config.py 中新增 nologinbg (image) 和 cardbglist (list) 配置项
- [x] 1.2 设置 cardbglist 的 children: cardlevel (input) + bg (image)
- [x] 1.3 更新 configValuesJson 默认值

## 2. 组件改造

- [x] 2.1 mc-home-user.js 引入 getAppConfig 和 CONFIG_KEY
- [x] 2.2 新增 _loadBgFromConfig() 方法读取配置中心
- [x] 2.3 新增 _applyCardBg() 方法按 CardLevel 匹配背景图
- [x] 2.4 getMallCard 回调中调用 _applyCardBg() 触发匹配
- [x] 2.5 移除旧方法 getRegiBg() 和 _getcardBg()
- [x] 2.6 mc-home-user.wxml 未登录区域 style 改为条件渲染（bgUrl 为空时不设 inline style）

## 3. 验证与上线

- [ ] 3.1 运行 init-home-config.py 将新配置结构写入后台
- [ ] 3.2 在配置后台上传未登录背景图和至少 2 个卡级背景图
- [ ] 3.3 验证未登录状态展示 nologinbg 配置的背景图
- [ ] 3.4 验证已登录状态按 CardLevel 展示对应背景图
- [ ] 3.5 验证无匹配时降级到列表第一项
- [ ] 3.6 验证配置接口异常时降级到 CSS 默认背景

## Why

天环广场 mc-home-user 组件的背景图逻辑分散在两个独立接口（`MallExtentionConfig/THregiBgUrl` 和 `customv3/TH/cardBackGround`），且已登录状态只有一张固定背景图，无法按 CRM 卡级区分。需要统一接入配置中心 `THHomeConfig`，让运营在后台可视化配置未登录背景图和按卡级配置不同的已登录背景图。

## What Changes

- 配置中心 `THHomeConfig` 新增 `nologinbg`（未登录背景图，image 类型）和 `cardbglist`（已登录卡级背景图，list 类型，children: cardlevel + bg）
- mc-home-user 组件移除 `getRegiBg()` 和 `_getcardBg()` 方法，改用 `_loadBgFromConfig()` 从配置中心统一读取
- 已登录状态通过 `MallCard/Get` 接口返回的 `CardLevel` 字段匹配 `cardbglist` 中对应等级的背景图
- 未登录状态直接读取 `nologinbg` 配置值
- init-home-config.py 脚本同步更新配置结构定义

## Capabilities

### New Capabilities
- `home-user-config-bg`: mc-home-user 组件背景图从配置中心读取，支持未登录背景图和按 CRM 卡级配置已登录背景图

### Modified Capabilities

## Impact

- `custom/天环广场/extra/components/mc-home-user/mc-home-user.js` — 主要改动文件，替换背景图获取逻辑
- `custom/天环广场/extra/components/mc-home-user/mc-home-user.wxml` — 未登录区域 style 条件渲染
- `custom/天环广场/temp/scripts/init-home-config.py` — 配置结构新增字段
- 依赖 `custom/天环广场/extra/apis/config.js` 的 `getAppConfig` 方法（已存在）
- 不影响 mc-home-logo 组件（仍独立读取 logo 字段）

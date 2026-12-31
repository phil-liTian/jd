## Context

天环广场首页用户信息卡片（mc-home-user）的背景图当前由两个分散接口提供：未登录通过 `MallExtentionConfig` 读取 `THregiBgUrl`，已登录通过 `customv3/TH/cardBackGround` 获取单一背景图。这导致运营无法灵活配置，且已登录场景无法按 CRM 等级区分背景。

项目已有配置中心基础设施：`THHomeConfig` key 已创建并用于 mc-home-logo 组件读取 Logo。本次改造在同一 key 下扩展字段，复用已有的 `getAppConfig` 封装。

## Goals / Non-Goals

**Goals:**
- 将未登录/已登录背景图统一到配置中心 `THHomeConfig` 管理
- 已登录状态支持按 CardLevel 配置不同背景图，等级数量不限
- 配置失败时降级不白屏

**Non-Goals:**
- 不改动 mc-home-logo 组件（Logo 配置已独立运行）
- 不改动 mc-mall-tab 组件
- 不新建配置 key（复用 THHomeConfig）
- 不做旧接口兼容（直接替换）

## Decisions

1. **复用 THHomeConfig key 而非新建**  
   理由：Logo 已在此 key 下，首页配置集中管理减少运营操作步骤和接口请求数。一次 getConfig 请求覆盖 Logo + 背景图。

2. **cardbglist 使用 list + input(cardlevel) 而非 select**  
   理由：运营需要自由增删卡级，CRM 等级数量不固定。select 需要预定义选项，不适合动态场景。

3. **CardLevel 匹配失败时降级到列表第一项**  
   理由：保证即使等级字段变动，也有背景图展示。优于回退到 CSS 默认（那样视觉落差大）。

4. **请求时序：配置与 MallCard 并行，CardLevel 到达后触发匹配**  
   理由：`_loadBgFromConfig` 和 `getMallCard` 并行请求，哪个先回来都能正确触发 `_applyCardBg()`。避免串行导致背景图渲染延迟。

## Risks / Trade-offs

- **配置中心请求延迟** → 未登录区域在 SCSS 中保留硬编码默认背景图兜底，配置加载后 inline style 覆盖
- **CardLevel 值不匹配配置** → 降级到 cardbglist[0]；如列表为空则不设 inline style，走 CSS 默认
- **旧接口数据丢失** → 运营需重新在配置中心上传背景图；上线前确认后台已填写配置值

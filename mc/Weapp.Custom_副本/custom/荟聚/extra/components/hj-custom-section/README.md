# hj-custom-section 荟聚首页定制板块切换组件

## 设计来源

- Figma 文件：China B2C Mini Program - Dev Document (Copy)
- fileKey：`TOgnZ335jes73Au2QC1JUs`
- 节点 ID：`1:1044`（SECTION「首页新卡片」）
- 中转文件：`custom/荟聚/temp/figma-hj-custom-section-1-1044.json`
- 设计宽度：375px，换算系数 **1px = 2rpx**

## 组件结构

- 顶部 Tab 栏（670rpx 居中，标题 + 下划线 + 基线）
- swiper 活动卡轮播（整图背景 + 渐变阴影 + 标题 + 日期行 + 标签）

## 配置中心 Key

`HjHomeCustomSection`，3 个固定 Tab（`name_1/2/3`、`bgImage_1/2/3`、`autoplay_1/2/3`、`interval_1/2/3`、`items_1/2/3`）。

### 卡片字段（items 子项）

| 字段 | 类型 | 说明 |
|------|------|------|
| `ImageUrl` | image | 卡片整图背景（按 480×480 拉取） |
| `JumpUrl` | link | 点击跳转链接 |
| `Title` | input | 主标题，最多 2 行，白色 20px 加粗 |
| `SubTitle` | input | 日期/地址文案，最多 1 行；不填则整行不显示 |
| `Tag` | input | 绿色标签文案；不填则不显示 |
| `DateIcon` | image | 日期/地址前的图标；不配置则不显示 |

## 设计规格

### Tab 栏

| 元素 | 规格 |
|------|------|
| Tab 栏宽度 | 670rpx，居中 |
| Tab 间距 | 96rpx |
| 标题 | 28rpx / 700 / 行高 48rpx |
| 激活态字色 | #333 |
| 未激活字色 | #b1ada8 |
| 激活下划线 | 112rpx × 4rpx / #ef9617 |
| 基线 | 4rpx / #eae3da |

### 活动卡

| 元素 | 规格 |
|------|------|
| 卡片 | 480 × 480rpx / radius 48rpx / 背景色 #F7F4EF |
| 布局 | 双卡并排，每2张为一组 swiper-item |
| 卡片间距 | 20rpx |
| 标题 | 28rpx / 700 / 行高 40rpx / #fff |
| 日期 | 20rpx / 400 / 行高 28rpx / #fff |
| 日期图标 | 20 × 20rpx |
| 标签 | 18rpx / 700 / 行高 26rpx / #056768，背景 #c0ddcc / radius 6rpx |
| 阴影 | 底部渐变 rgba(0,0,0,0)→0.55 |
| swiper 前后边距 | 40rpx |

## 使用示例

```json
{
  "usingComponents": {
    "hj-custom-section": "/custom/荟聚/extra/components/hj-custom-section/index"
  }
}
```

```html
<hj-custom-section></hj-custom-section>
```

数据由组件内部通过 `getCustomConfig({ key: 'HjHomeCustomSection' })` 拉取，无需外部传入。

## 配置 schema 同步

若新增/修改了配置字段（如 `Tag`、`DateIcon`），需用有效 Cookie 运行：

```bash
python3 custom/荟聚/temp/init-hj-custom-section-config.py
```

测试环境 `mp-t.mallcoo.cn` / 生产环境 `mp.mallcoo.cn`，MallID 10228。

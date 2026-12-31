# 湖北交投首页定制 — 上下文总结

> 更新时间：2026-09-17 · 分支：`feature/hbjt-home`

## 背景与目标

首页定制楼层（楼层 1/2/5/6/7/8）素材与跳转链接全部改为由配置中心 **jtHomeConfig** 下发，代码只保留兜底默认值，避免每次改版发版。

配置读取方式：`getDataByTemplate2('jtHomeConfig', '<模块名>', [<属性字段>])`。

## 代码改动（已提交 ff96649df，已推送）

新增 6 个楼层组件（`custom/湖北交投/extra/components/`）：

| 组件                | 楼层                   | 配置模块                                       |
| ------------------- | ---------------------- | ---------------------------------------------- |
| customHomeNav       | 1 顶部导航             | homeNav                                        |
| customHomeWeatherBg | 2 天气背景+banner+金刚 | homeWeatherBg / homeBanner / homeEntry         |
| customHomeTravel    | 5 高速出行             | homeTravel                                     |
| customHomeVideoZone | 6 视频号               | homeVideo                                      |
| customHomeScenic    | 7 交投文旅+景区购票    | homeCulture / homeTicket                       |
| customHomeGoods     | 8 商城好物瀑布流       | homeGoodsTab / homeGoodsBanner / homeGoodsList |

配套改动：

- `views/home/index/index.wxml`：楼层按模板接入
- `extra/templates/customHomeNav.wxml`、`customHomeWeatherBg.wxml`：装修模板
- `extra/apis/common.js`、`utils/app/master.js`：配置拉取与楼层装配

关键逻辑：

- **高速出行**：复用文章接口 `api/content/article/GetList`（拉 30 条），按配置的 `contentId`（`分类id` 或 `分类id|子分类id`）筛选；默认展示权重 top3，「换一批」从剩余随机取 3。
- **视频号**：finderUserName 内置 `sphwQ39Q32RjmF7`；元素配 `feedToken` 时点击直开视频号视频，否则走 `url` 兜底。
- 图片字段统一走 `setImages` 转 CDN 原图。

## 配置中心操作记录（已全部完成）

1. **页面组件注册**（`CustomPageItem/DoSaveList`，关联商场 50004/13022/50015/50016，UsedForType=1）：

   - 湖北交投-小程序-首页-天气背景 ✅
   - 湖北交投-小程序-首页-高速出行 ✅
   - 湖北交投-小程序-首页-视频号 ✅
   - 湖北交投-小程序-首页-文旅购票 ✅
   - 湖北交投-小程序-首页-商城好物 ✅
2. **jtHomeConfig 配置**：待按 `config-checklist.md` 逐模块添加元素（每个模块的元素名称即代码取值 key）。

## 待办

- [ ] 配置中心 jtHomeConfig 按 checklist 配置各模块素材
- [ ] 首页装修：按顺序拖入 6 个模板 + 标准图文模板（楼层 4）柔柔弱弱柔柔弱弱柔柔弱弱柔柔弱弱柔柔弱弱让人333333333333333
- [ ] 验证：真机预览各楼层展示与跳转、换一批逻辑、天气接口按定位城市返回

## 参考文档

- 配置字段清单：`custom/湖北交投/docs/home-jtHomeConfig-checklist.md`（本目录归档副本）
- 设计稿：`/Users/liuyong84/Desktop/weapp/temp/hbjt-design/design-spec.md`、`full_v5.jpg`
- 已有模块（保持不变）：`memberCenterCCode`、`customHomeWeather`、`navConfig`、`roadInfo`、`jtZone`、`contentFlow`、`feedTokens`、`JTZoneRight`

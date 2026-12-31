# 香港置地V2 办公楼栋接口

来源：`西岸中环前后端联调接口总文档.md` 的 C-11 / C-12。

接口前缀：当前环境的 `getApp().globalData.domain` + `api/customv3`。
复用签名请求 `common.invokeAPI`，成功需同时满足 `m === 1` 和 `d.bizCode === 1`，业务数据取 `d.data`。

## C-11 办公楼栋列表

`POST /zhongHuan/officeBuilding/getList`

| 参数 | 类型 | 说明 |
| --- | --- | --- |
| mallId | integer | 必填，当前商场 ID |

公开全量列表，无分页或办公项目筛选参数。仅返回当前商场未删除记录，按名称排序，同名按 ID 排序；无数据返回 `[]`。

`d.data` 是对象数组，记录字段包括 `officeBuildingId`（Java long 范围的正整数字符串）、`name`、`desc`、`listImage`、`logo`、`address`、`longitude`、`latitude`、`phone`、`tags`。图片字段已经转换成完整 URL。

列表页面使用 `name`、`desc`、`listImage`；查看详情通过 `office/officeBuildingDetail?officeBuildingId=原始ID` 跳转独立页面，C-12 请求保留字符串 ID，不转为数字。

## C-12 办公楼栋详情

`POST /zhongHuan/officeBuilding/getDetail`

| 参数 | 类型 | 说明 |
| --- | --- | --- |
| mallId | integer | 必填，当前商场 ID |
| id | string | 必填，C-11 返回的 officeBuildingId，Java long 范围的正整数字符串 |

`d.data` 为详情对象；不存在或已删除时返回业务失败。

展示字段：`officeBuildingId`、`name`、`logo`、`headerImages`、`carouselEnabled`、`hasVideo`、`videoUrl`、`address`、`longitude`、`latitude`、`phone`、`desc`、`listImage`、`tags`、`blockId`、`blockName`。

`contactSalesEnabled` 控制销售按钮，旧记录缺失时按 true 返回，关闭时 phone 仍返回。`spaces` 按数组顺序展示，字段为 `name`、`subtitle`、`listImage`；旧 `spaceContent` 仅兼容历史富文本。`facilities` 字段为 `name`、`subtitle`、`desc`、`listImage`、`content`。

## 调用位置

- 封装：`custom/香港置地V2/newPackage/office/index/index.api.js`
- 列表页：`custom/香港置地V2/newPackage/office/BuildingList/index.js`
- 办公简介页的楼栋详情：`custom/香港置地V2/newPackage/office/index/index.js`

- 办公楼栋详情页：`custom/香港置地V2/newPackage/office/BuildingDetail/index.js`

## 详情页展示边界

轮播、视频、销售按钮按 C-12 开关展示；电话和地图使用当前楼栋的 phone、longitude、latitude。空间和设施按保存顺序展示，设施支持简介与富文本，所有入口展示接口返回的完整设施列表。分享链接携带原始楼栋 ID。

设计稿 4671:84514 中的建筑认证、周边介绍与营业时间没有对应 C-12 字段；认证和周边保留版式与空态，不写死示例内容，营业时间不展示。固定标题和按钮使用 Figma 导出的 CDN 图片，业务照片与标识使用后台完整 URL。

新页面埋点待注册：当前会话无 shell-mcp 埋点工具，未填写虚构 mrk。

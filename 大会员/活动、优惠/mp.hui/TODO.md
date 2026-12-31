# 页面转换进度清单

## 活动相关页面
- ✅ Activity/ActivityEdit.cshtml - 活动编辑页面
- ❌ Activity/CycleSessionList.cshtml - 周期场次列表页面
- ✅ Activity/MerchantList.cshtml - 商户列表页面 【无数据】
- ✅ Activity/OrderList.cshtml - 订单列表页面 【报错】
- ✅  Activity/RefundOrderList.cshtml - 退款订单列表页面 【报错】
- ✅ Activity/SignList.cshtml - 报名列表页面 【报错】

## 活动周期相关页面
- ❌ ActivityCycle/SessionCycleList.cshtml - 活动周期场次列表页面

## 首页相关页面
- ❌ Home/Index.cshtml - 首页
- ❌ Home/Privacy.cshtml - 隐私政策页面

## 优惠配置相关页面
- ✅ PpreferentialConfig/CouponDeduction.cshtml - 优惠券抵扣配置页面 【无响应】
- ✅ PpreferentialConfig/Index.cshtml - 优惠配置首页 【提示：优惠配置服务不可用】

## 推广相关页面
- ❌ Promotion/ActivityInfo.cshtml - 活动信息页面
- ✅ Promotion/ActivityList - 活动列表 【查询无效】一级分类接口报错
- ✅ Promotion/MallPromList.cshtml - 商场推广列表页面 【查询有问题】
- ✅ Promotion/PromotionCategoryList.cshtml - 推广分类列表页面 【接口报错】
- ✅ Promotion/PromotionCopy.cshtml - 推广复制页面
- ✅ Promotion/PromotionEdit.cshtml - 推广编辑页面
- ✅ Promotion/PromotionSignFieldList.cshtml - 推广报名字段列表页面 【报错】
- ✅ Promotion/ReceiveList.cshtml - 领取列表页面 【接口报错】
- ❌ Promotion/SignFieldList.cshtml - 报名字段列表页面

## 共享页面
- ❌  Shared/_ActivityCategoryLayout.cshtml - 活动分类布局页面
- ✅ Shared/_Layout.cshtml - 主布局页面 【不需要对接】
- ❌  Shared/CardVoucherSelectedList.cshtml - 卡券选择列表页面
- ❌  Shared/CouponSelectedListActive.cshtml - 优惠券选择列表激活页面
- ❌  Shared/Error.cshtml - 错误页面

## 说明
- 所有xxxView.cshtml文件（如MerchantListView.cshtml等）为列表数据视图，在前后端分离架构中不需要单独转换，将通过mock接口获取数据
- 转换完成后请在对应页面打勾标记完成状态
- 页面转换遵循项目转换规则，仅做语法转换，不做逻辑优化



接口问题
【活动、优惠】-MallPromListView 列表分页不生效，关键字搜索无效
【一级分类】- ActivityCategoryList 报错
【领取记录】- ReceiveListView 报错 变量重复, 导出报错 - ExportReceiveList，变量重复
【分类保存】- DoPromotionCategoryEdit 报错 postData
【分类详情】- GetPromotionCategory 字段少很多
【报名字段列表】- PromotionSignFieldListView 报错
【活动优惠配置】- PpreferentialConfig 优惠配置服务不可用 需排查, 编辑接口无响应
【订单列表】 - OrderListView 报错
【退款订单列表】 - RefundOrderListView 报错 字段重复
【活动报名列表】 - SignListView 报错
【优惠编辑】GetPromotionCategoryList 分类列表报错, GetPromotionById 详情接口少很多字段
【活动详情】- Promotion/GetById 无返回内容
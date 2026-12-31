<!--
 * @Author: phil
 * @Date: 2026-03-29 19:37:25
-->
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
- ✅ Promotion/MallPromList.cshtml - 项目推广列表页面 【查询有问题】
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
【活动优惠配置】- PpreferentialConfig 优惠配置服务不可用 需排查, 编辑接口无响应 不需要了 🗑️
【活动、优惠】-MallPromListView 列表分页不生效，关键字搜索无效 ✅
【一级分类】- ActivityCategoryList ✅
【领取记录】- ReceiveListView 报错 变量重复, 导出报错 - ExportReceiveList  166470，字段缺失，导出报错
【分类保存】- DoPromotionCategoryEdit 报错 postData 接口报错
【分类详情】- GetPromotionCategory ✅ 
【报名字段列表】- PromotionSignFieldListView 没数据
【订单列表】 - OrderListView 没数据
【退款订单列表】 - RefundOrderListView 没数据
【活动报名列表】 - SignListView 报错
【优惠编辑】GetPromotionCategoryList，分类接口缺少一级分类和二级分类标识 ✅ 
【活动详情】- Promotion/GetById 缺少返回内容





0408
Promotion/PromotionSignFieldList.html?mallID=10008&groupID=1
接口：Promotion/PromotionSignFieldListView
返回字段需要跟其它接口保持一致 totalCount,pageSize,page 【已完成】
hui/Promotion/PromotionSignFieldGetData?id=33 - 【isChecked 保存不生效】
字段大小写需要保持一致
字段类型枚举没找到 【待解决】


Promotion/ReceiveList.html?promotionID=166445&mallID=10008&groupID=1 【已解决】
接口：Promotion/ReceiveListView?groupID=1
领取状态需要翻译出来 ReceiveStatusDesc
导出：api/hui/Promotion/ExportReceiveList?groupID=1 报错

Promotion/ActivityCategoryList.html?mallID=10008&groupID=1
接口: Promotion/DoPromotionCategoryEdit 报错，没有nextID的时候报错

Activity/OrderList?mallID=10365&groupID=1
接口：Activity/OrderListView?groupID=1 还是没数据
接口: Activity/OrderLogListView 报错

Activity/RefundOrderList?mallID=10365&groupID=1
接口：hui/Activity/RefundOrderListView 分页内容，缺少退款时间 RefundTime, 分页内容
接口：api/hui/Activity/RefundOrderLogListView 报错

hui/Activity/SignList?mallID=10365&groupID=1
接口：Activity/SignListView报错

Activity/OrderList.html?mallID=10365&groupID=1
接口：Activity/OrderLogListView 【报错】

Activity/ActivityEdit?ID=166488&mallID=10365&groupID=1
接口: Promotion/GetById 【报错】
入参 {"mallID":"10365","PromotionID":"166488"}



0409
Promotion/PromotionSignFieldList.html?mallID=10365&groupID=1
接口：Promotion/PromotionSignFieldListView 
ID保持大写
pageIndex, pageSize透传一下, Status状态翻译一下 加字段StatusDesc


Promotion/PromotionSignFieldList.html?mallID=10008&groupID=1
接口：hui/Promotion/PromotionSignFieldGetData?id=33 - 【isChecked 保存不生效】
接口：Promotion/PromotionSignFieldChangeStatus 修改不生效
字段类型枚举没找到 【待解决】

Promotion/ActivityCategoryList.html?mallID=10008&groupID=1 【修改报错】
接口: Promotion/DoPromotionCategoryEdit 报错，没有nextID的时候报错

Activity/OrderList?mallID=10365&groupID=1 【完成】
查看日志接口: Activity/OrderLogListView 报错

Activity/RefundOrderList?mallID=10365&groupID=1 【分页内容不对】
查看日志接口：接口：api/hui/Activity/RefundOrderLogListView 报错

hui/Activity/SignList?mallID=10365&groupID=1 【还是报错】
接口：Activity/SignListView报错

Activity/OrderList.html?mallID=10365&groupID=1 【完成】
日志接口：Activity/OrderLogListView报错


0410
Activity/SignList?mallID=10365&groupID=1&activityId=166487
接口: Activity/SignListView
返回数据缺失： CardTypeName， CardTypeId，SessionName等 需要检查一下

Activity/ActivityEdit.html?ID=166463&mallID=10008&groupID=1
接口：Promotion/GetById
返回参数 没有ID 看着少了很多参数 检查一下

缺少接口 查询分类配置 【已解决】

promotion/PromotionEdit.html?ID=166470&mallID=10008&groupID=1
接口：Promotion/GetPromotionById
出参缺失
接口：Promotion/DoMallPromEdit
报错提示 - 参数错误：项目ID不能为空


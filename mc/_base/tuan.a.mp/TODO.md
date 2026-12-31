<!--
 * @Author: phil
 * @Date: 2026-03-19 11:50:46
-->
# 页面转换任务清单

## 待处理页面（排除xxxView页面）

### Dev目录
- ❌ Dev/ReDeliveryCoupon.cshtml

### Enterprise目录
- ✅ Enterprise/Edit.cshtml 
- ✅ Enterprise/List.cshtml 接口异常, 需要企微服务发布

### Home目录 不需要处理
- ❌ Home/Error.cshtml
- ❌ Home/Index.cshtml

### Order目录
- ✅ Order/CouponsView.cshtml 【接口联调完成】
- ✅ Order/GroupOrderList.cshtml 【接口联调完成】
- ✅ Order/OrderList.cshtml 【接口联调完成】
- ✅ Order/RefundOrderList.cshtml 【接口联调完成】
- ✅ Order/TaskList.cshtml 【数据有问题】导出服务有问题

### ShareProfit目录
- ✅ ShareProfit/List.cshtml 接口报错 时间格式问题

### Tuan目录
- ❌ Tuan/ActivityEdit.cshtml 
- ❌ Tuan/ActivityList.cshtml 营销活动
- ❌ Tuan/CardVoucherView.cshtml
- ✅ Tuan/TuanEdit.cshtml 接口异常 接口用formData接收了
- ✅ Tuan/TuanList.cshtml 【接口联调完成】

### TuanPop目录
- ❌ TuanPop/PopList.cshtml 无样式

### TuanSetting目录
- ✅ TuanSetting/Index.cshtml 【接口联调完成】

## 已完成页面

### Shared目录
- ✅ Shared/_Layout.cshtml → layout.njk 不需联调

### Tuan目录
- ✅ Tuan/CategoryEdit.cshtml → CategoryEdit.njk 【接口联调完成】
- ✅ Tuan/CategoryList.cshtml → CategoryList.njk 【接口联调完成】
- ✅ Tuan/GlobalConfigEdit.cshtml → GlobalConfigEdit.njk 【接口联调完成】

### 根目录
- ✅ home.njk（首页）

## 排除的xxxView页面（无需处理）
- Enterprise/ListView.cshtml
- Enterprise/TuanListView.cshtml
- Order/OrderListView.cshtml
- Order/RefundOrderListView.cshtml
- Order/TaskListView.cshtml
- Tuan/ActivityGoodsListView.cshtml
- Tuan/ActivityListView.cshtml
- Tuan/CategoryListView.cshtml
- Tuan/TuanListView.cshtml
- TuanPop/PopListView.cshtml
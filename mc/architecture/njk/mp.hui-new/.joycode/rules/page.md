这是一个前端架构重构任务，目标是将现有的 ASP.NET MVC 订单列表页面从服务器端渲染模式转换为前后端分离模式。

本项目使用纯JavaScript字符串拼接方式生成HTML，禁止使用任何模板引擎（如EJS、doT、Handlebars等）。所有HTML生成必须通过JS字符串拼接实现。

禁止编辑参考目录内容 Mc.Invite.MP.WebSite/

列表、分页加工

Mc.Tuan.MP/Mc.Tuan.MP.WebSite/Views/Order/OrderList.cshtml
中依赖的 assets/scripts/order/orderList.js
$.ajax({
            type: "POST",
            data: postData,
            url: "/Order/OrderListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                getting = false;
            },
            error: function (res) {
                getting = false;
            }
        });
此api ajax返回的是dom+数据完整体。需要转换成独立的html模版和纯数据

转换策略：
html文件来自： Mc.Tuan.MP/Mc.Tuan.MP.WebSite/Views/Order/OrderListView.cshtml
新建orderListView.js 拼装模版字符串的 + mock数据，封装新方法getOrderListView
orderList.js  $('#divList').html(res); 这一行之前调用，res来自getOrderListView生成的html字符串 


分页规则：
@Html.Raw(ViewBag.pager)
使用 public/assets/scripts/mc_Pager.js （已在全局layout中引入，子页无需进入）


🔍 当前架构分析
1. 现有实现模式（混合模式）
OrderList.cshtml: 主页面，包含搜索表单和结果容器 #divList
OrderListView.cshtml: 部分视图，包含表格HTML结构和数据渲染逻辑
orderList.js: 前端JS，通过AJAX请求获取完整的HTML响应
OrderController.OrderListView(): 后端API，返回渲染后的HTML字符串
2. 关键技术点
// 当前AJAX调用（orderList.js）
$.ajax({
    type: "POST",
    data: postData,
    url: "/Order/OrderListView",
    success: function (res) {
        $('#divList').html(res); // 直接插入HTML+数据
    }
});

🎯 重构目标
转换策略（STEP3.md 指定）
模板分离: 从 OrderListView.cshtml 提取HTML模板结构
数据独立: 创建 orderListView.js 处理模板字符串拼装(不需要框架EJS、doT等，直接字符串拼接)
接口重构: 提供纯数据API，前端负责模板渲染
分页集成: 继续使用现有的 mc_Pager.js 分页组件
🔧 技术实现方案
1. 新建 orderListView.js
// 封装模板渲染逻辑
function getOrderListView(data) {
    // 模板字符串 + 数据拼装
    // 返回生成的HTML字符串
}

2. 修改 orderList.js
// 修改现有的AJAX成功回调
、、、 
$.ajax({
    type: "POST",
    data: postData,
    url: "/Order/OrderListView",
    success: function (res) {
        App.unblockUI(pageContent);

        if (res != null && res != "") {
            var html = OrderListView.getOrderListView(res);
            $('#divList').html(html);

            $("#pager").mcPager({
                pageIndex: pageIndex,
                pageSize: 10,
                className: "pagination",
                totalPageCount: 98,
                ajaxProviderFormat: "List.getList({0})"
            });

        } else {
            $('#divList').html("暂无数据");
        }
        getting = false;
    },
    error: function (res) {
        getting = false;
    }
    });
、、、

3. 分页处理
继续使用 @Html.Raw(ViewBag.pager) 生成的分页HTML
保持 mc_Pager.js 的现有分页逻辑不变
📊 数据模型分析
从 OrderListView.cshtml 分析，主要数据结构包括：

订单基本信息: ID、订单项、团购类型、团购ID、订单名称
用户信息: 用户名、用户ID、手机号（脱敏处理）
时间和状态: 下单时间、支付时间、支付状态、发券状态等
金额信息: 团购价、购买数量、小计、优惠、实付金额等
操作信息: 退款状态、拼单状态等
🎨 前端模板设计要点
1. 表格结构模板
需要处理动态列、条件渲染、数据脱敏等复杂逻辑

2. 状态显示
多种状态的条件判断和样式处理

3. 操作按钮
根据权限和状态动态显示操作按钮

🔍 验证要点
功能完整性: 确保所有现有功能正常运作
数据准确性: 验证数据渲染的正确性
分页功能: 确认分页组件正常工作
权限控制: 确保操作按钮的权限控制逻辑
脱敏处理: 验证手机号等敏感信息的脱敏显示
这个重构任务将显著提升系统的前后端分离程度，为后续的技术升级和功能扩展奠定基础。


核心分析结果：
当前架构问题
后端 API /Order/OrderListView 直接返回渲染后的 HTML+数据混合响应
前端通过 $('#divList').html(res) 直接插入整个响应
前后端高度耦合，不利于维护和扩展
重构策略
模板分离：从 OrderListView.cshtml 提取 HTML 模板结构
数据独立：创建 orderListView.js 处理模板字符串拼装
接口重构：提供纯数据 API，前端负责模板渲染
分页集成：继续使用现有的 mc_Pager.js 分页组件
关键文件分析
OrderList.cshtml：主页面，包含搜索表单和结果容器
OrderListView.cshtml：表格模板，包含复杂的数据渲染逻辑
orderList.js：现有 AJAX 请求和页面逻辑
mc_Pager.js：分页组件，需要保持兼容
技术实现路径
新建 orderListView.js 封装 getOrderListView 方法
修改 orderList.js 调用新的模板渲染方法
保持现有分页逻辑不变
处理数据脱敏、状态显示、权限控制等复杂逻辑
这个重构将显著提升系统的前后端分离程度，为后续技术升级奠定基础。

var Edit = function () {
    var mallID = Tools.GetParam('mallID');
    console.log('mallID', mallID)
    // 购买记录
    var showBuyList = function (userId) {
        $.ajax({
            type: "POST",
            data: "mallID=" + mallID + "&userId=" + userId,
            url: "/api/vip/MemberPlusOrder/someOneListView",
            success: function (res) {
                // 处理不同格式的响应数据
                if (typeof res === 'string') {
                    $('#divBuyList').html(res);
                    return;
                }
                const orderStatusMap = {
                    0: '待支付',
                    2:'订单完成',
                    3:'订单关闭(用户手动关闭)',
                    4:'订单关闭(系统自动关闭)',
                    5:'订单失效'
                }
                const BuyTheWayTypeMap = {
                    1:'线上购买',
                    2:'兑换码'
                }
                const OperateTypeMap = {
                    1:'初次购买',
                    2:'续费',
                    3:'冻结',
                    4:'解冻',
                    5:'过期',
                    6:'激活',
                    7:'即将过期',
                    8:'变更卡级',
                    9:'未生效',
                    10:'已失效'
                }
                // 如果返回的是JSON数据，使用Nunjucks模板渲染到tbody
                if (res.Code === 1) {
                    var template = $('#BuyListTemplate').html();
                    const {CardLevelList,OrderList} = res.Data;
                    if(OrderList?.length > 0 && CardLevelList?.length > 0){
                        OrderList.forEach(order=>{
                                let timePer = order.ValidDate.Year > 0 ? order.ValidDate.Year + "年" : "";
                                    timePer += order.ValidDate.Quarter > 0 ? order.ValidDate.Quarter + "个季度" : "";
                                    timePer += order.ValidDate.Month > 0 ? order.ValidDate.Month + "个月" : "";
                                    timePer += order.ValidDate.Day > 0 ? order.ValidDate.Day + "天" : "";
                                    order.TimePer = timePer;
                            CardLevelList.forEach(level=>{
                                if(level.ID === order.CardLevelID){
                                    order.CardLevelName = level.CardLevelName;
                                    order.OrderStatusDesc = orderStatusMap[order.OrderStatus]
                                    order.BuyWayDesc = BuyTheWayTypeMap[order.BuyTheWayType] //购买方式
                                    order.OperateTypeDesc = OperateTypeMap[order.OperateType] //订单类型
                                }
                            })
                        })
                    }
                    var strHtml = nunjucks.renderString(template, {data:res.Data.OrderList});
                    $('#tbBuyList').html(strHtml);
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var enableList = function (id) {
        $.ajax({
            type: "Get",
            data: "ID=" + id,
            url: "/api/vip/MemberPlus/EnableListView",
            success: function (res) {
                // 处理不同格式的响应数据
                if (typeof res === 'string') {
                    $('#divEnableList').html(res);
                    $('[data-toggle="tooltip"]').tooltip();
                    return;
                }
                
                // 如果返回的是JSON数据，使用Nunjucks模板渲染到tbody
                if (res.Code === 1) {
                    const descMap = {
                        1:'初次购买',
                        2:'续费',
                        3:'冻结',
                        4:'恢复',
                        5:'过期',
                        6:'激活',
                        7:'即将过期',
                        8:'变更卡级',
                        9:'未生效',
                        10:'已失效'
                    }
                    var template = $('#EnableListTemplate').html();
                    res.Data.list.forEach(item=>{item.OperateTypeDesc = descMap[item.Desc]})
                    var strHtml = nunjucks.renderString(template,{data: res.Data.list || []});
                    $('#tbEnableList').html(strHtml);
                    $('[data-toggle="tooltip"]').tooltip();
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    //退款记录
    var refundList = function (userID) {
        $.ajax({
            type: "GET",
            data: "userID=" + userID + "&mallID=" + mallID,
            url: "/api/vip/MemberPlus/RefundListView",
            success: function (res) {
                // 处理不同格式的响应数据
                if (typeof res === 'string') {
                    $('#divRefundList').html(res);
                    $('[data-toggle="tooltip"]').tooltip();
                    return;
                }
                
                // 如果返回的是JSON数据，使用Nunjucks模板渲染到tbody
                if (res.Code === 1) {
                    var template = $('#RefundListTemplate').html();
                    var strHtml = nunjucks.renderString(template, {data: res.Data.list || []});
                    $('#tbRefundList').html(strHtml);
                    $('[data-toggle="tooltip"]').tooltip();
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    };

    return {
        init: function (userId) {
            var id = $("#ID").val();
            showBuyList(userId);
            enableList(id);
            refundList(userId);
        },
    };

}();
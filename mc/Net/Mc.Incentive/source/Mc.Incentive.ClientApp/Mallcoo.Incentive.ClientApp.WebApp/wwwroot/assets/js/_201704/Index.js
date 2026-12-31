/// <reference path="../jquery-2.2.4.min.js" />
var Index = {
    //初始数据
    initData: {},
    //初始化
    init: function () {
        if (Index.initData.m != 1 || Index.initData.d == null) {
            //隐藏操作成功的DIV
            $("#div_Success").hide();
            //显示操作失败的DIV
            $("#div_Error").show();
            if (Index.initData.m == 6004) {
                $("#div_Error").find('i:eq(0)').addClass("tipover").removeClass("tipfail");
            }            
            //显示错误消息
            $("#p_ErrorMsg").text(Index.initData.e);
        } else {
            //显示操作成功的DIV
            $("#div_Success").show();
            //隐藏操作失败的DIV
            $("#div_Error").hide();

            //加载已经发放的券
            $(Index.initData.d.CouponList).each(function (index, item) {
                //获取模板
                var html = $($("#div_Template").html()).clone();
                html.find('em:eq(0)').text(Index.GetCouponTypeName(item.Type));
                html.find('span:eq(0)').text(item.Name);
                html.find('span:eq(1)').text(item.ValidTime);
                html.find('button:eq(0)').text(item.StateMsg);
                $("#div_DataList").append(html);
            });
        }
    },
    //获取券类型简称
    GetCouponTypeName: function (couponType) {
        switch (couponType) {
            case 1:
                return "代";
            case 2:
                return "折";
            case 3:
                return "兑";
            case 4:
                return "惠";
            case 5:
                return "停";
            case 6:
                return "团";
        }
    }
};
var type = 1;
var platNo = "";
var AddCMserviceItem = {
    addSave: function () {
        platNo = "";
        $(".weui-flex__item").each(function (index, item) {
            platNo+= item.innerText;
        })
        if ((type == 2 || type == 3) && platNo.length < 7) {
            alert("请填写完整的车牌号！");
            return;
        }
        if ((type==2 ||type==3) && $("#showdate").val() == "") {
            alert("请输入泊车时间！");
            return;
        }
        if (type == 1 && ($("#TradeID").html() == "" || $("#ShopID").html() == "")) {
            alert("请录入或选择消费信息");
            return;
        }
        $("#submitbtn").hide();
        var Data = {
            userID: Tools.GetParam("userID"),
            ServiceID: Tools.GetParam("serviceId"),
            ItemType: type, 
            MallID: Tools.GetParam("mallID"), 
            Remark: $("#remark").val(),
            itemConsume: {
                TradeID: $("#TradeID").html(),
                TradeNo: $("#TradeNo").html(),
                ShopID: $("#ShopID").html(),
                ShopName: $("#ShopName").html(),
                Amount: $("#Amount").html(),
                TradeTime: $("#TradeTime").html(),
                Bonus: $("#Bonus").html(),
            },
            itemPark: {
                PlateNo: platNo,
                ParkNo: $("#ParkNo").val(),
                ActionTime: $("#showdate").val()
            }
        };

        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/AddCMServiceItem",
            success: function (res) {
                $("#submitbtn").show();
                if (res.m == 1) {
                    window.location.href = $SiteDomain_Current + "/CM/CMService/EditService?mallID=" + Tools.GetParam("mallID") + "&ID=" + Tools.GetParam("serviceId");
                }

            },
            error: function (res) {
                $("#submitbtn").show();
            }
        });
    },
    getDetial: function () {
        var ParkData = {
            mallID: Tools.GetParam("mallID"),
            userID: Tools.GetParam("userID")
        };

        $.ajax({
            type: "POST",
            data: ParkData,
            url: "/CM/CMService/GetPlateNoByUID",
            success: function (res) {
                var html = "";
                if (res.m == 1 && res.result.length>0) {
                    for (i = 0; i < res.result.length; i++) {
                        html += '<span class="plateNos">' + res.result[i].PlateNo + '</span>';
                        if (i >= 6) {
                            break;
                        }
                    }
                    $(".phistory").html(html);
                }
            },
            error: function (res) {

            }
        });
        //录入消费数据后回调加xfid参数，根据xfid取消费信息
        if (!!Tools.GetParam("xfid")) {
            var Data = {
                mallID: Tools.GetParam("mallID"),
                tradeID: Tools.GetParam("xfid")
            };

            $.ajax({
                type: "POST",
                data: Data,
                url: "/CM/CMService/GetConsumeByTradeID",
                success: function (res) {
                    if (res.m == 1 && res.result != null && res.result.ID > 0) {
                        $("#consume_customer").show();
                        $("#delay").hide();
                        $("#add").html("更换消费信息");
                        $("#TradeID").html(res.result.TradeID);
                        $("#TradeNo").html(res.result.TradeNO);
                        $("#ShopID").html(res.result.ShopID);
                        $("#ShopName").html(res.result.ShopName);
                        $("#Amount").html(res.result.Amount)
                        $("#TradeTime").html(Tools.getFDate(res.result.CreateTime))
                        $("#Bonus").html(res.result.Bonus)
                    } else {
                        setTimeout(function () {
                            AddCMserviceItem.getComsumeByTradeID();
                        }, 3000);
                    }

                },
                error: function (res) {

                }
            });

        }
    },
    getComsumeByTradeID: function () {
        var Data = {
            mallID: Tools.GetParam("mallID"),
            tradeID: Tools.GetParam("xfid")
        };
        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/GetConsumeByTradeID",
            success: function (res) {
                if (res.m == 1 && res.result != null && res.result.ID > 0) {
                    $("#consume_customer").show();
                    $("#delay").hide();
                    $("#add").html("更换消费信息");
                    $("#TradeID").html(res.result.TradeID);
                    $("#TradeNo").html(res.result.TradeNO);
                    $("#ShopID").html(res.result.ShopID);
                    $("#ShopName").html(res.result.ShopName);
                    $("#Amount").html(res.result.Amount);
                    $("#TradeTime").html(Tools.getFDate(res.result.CreateTime));
                    $("#Bonus").html(res.result.Bonus);

                } else {
                    $("#delay").show();
                    $("#consume_customer").hide();
                }
            },
            error: function (res) {

            }
        });
    },
    getConsumeList: function () {
        var Data = {
            mallID: Tools.GetParam("mallID"),
            userID: Tools.GetParam("userID")
        };

        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/GetConsumeList",
            success: function (res) {//取消费列表
                if (res.m == 1 && res.result.Count > 0) {
                    AddCMserviceItem.showConsumeList(res);
                } else {
                    $(".cmlist").html("<p style='margin-top:50px; text-align:center'>暂无数据</p>");
                }    
            },
            error: function (res) {

            }
        });
    },
    showConsumeList: function (res) {
        var Data = {
            mallID: Tools.GetParam("mallID"),
            userID: Tools.GetParam("userID")
        };
        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/GetItemConsumeList",
            success: function (result) {//过滤已选择消费
                var html = "";
                if (result.Code == 1 && result.result.length > 0) {
                    var repeat = false;
                    for (var item of res.result.consumeHistoryList) {
                        repeat = false;
                        for (var item1 of result.result) {
                            if (item.TradeID == item1.TradeID) {
                                repeat = true;
                                continue;
                            }
                        }
                        if (!repeat) {
                            html += '<div class="cmitem dis_box"><div class="box_flex"><i class="mulcheck"></i><span class="tradeID" hidden="hidden">' + item.TradeID +
                                '</span><span class="tradeNo" hidden="hidden">' + item.TradeNO + '</span><span class="shopID" hidden="hidden">' + item.ShopID + '</span><div class="cmcon"><span class="font16 shopName">' + item.ShopName +
                                '</span><span class="tradeTime">' + Tools.getFDate(item.TradeTime) + '</span></div></div><div class="cmnum"><span class="font16 f-blue "> <span class="amount">' + item.Amount + '</span>元</span>' +
                                '<span > <span class="bonus">' + item.Bonus + '</span>积分</span></div></div>';
                        } else {
                            html += '<div class="cmitem dis_box disabled"><div class="box_flex"><i class="mulcheck"></i><span class="tradeID" hidden="hidden">' + item.TradeID +
                                '</span><span class="tradeNo" hidden="hidden">' + item.TradeNO + '</span><span class="shopID" hidden="hidden">' + item.ShopID + '</span><div class="cmcon"><span class="font16 shopName">' + item.ShopName +
                                '</span><span class="tradeTime">' + Tools.getFDate(item.TradeTime) + '</span></div></div> <div class="f_color333">（已关联）</div> <div class="cmnum"><span class="font16 f-blue "> <span class="amount">' + item.Amount + '</span>元</span>' +
                                '<span > <span class="bonus">' + item.Bonus + '</span>积分</span></div></div>';
                        }

                        $(".cmlist").html("");
                        $(".cmlist").html(html);
                        $(".cmlist .cmitem:not('.disabled')").click(function () {
                            $(this).toggleClass("cur");
                            if ($(this).hasClass("cur")) {
                                $(this).addClass("cur").siblings().removeClass("cur");
                            }
                        })
                    }
                }
                if (html == "") {
                    html = "<p style='margin-top:20px; text-align:center'>暂无消费记录</p>";
                    $(".cmlist").html(html);
                }
            },
            error: function (res) {

            }
        });
    },
    showType: function (type) {
        if (type == 1) {
            $("#consume").show();
            $("#park").hide();
        } else if (type == 2) {
            $("#parkTime").html("泊车时间");
            $(".parkTime").html("泊车时间");
            $("#consume").hide();
            $("#park").show();
        } else if (type == 3) {
            $("#parkTime").html("取车时间");
            $(".parkTime").html("取车时间");
            $("#consume").hide();
            $("#park").show();
        } else if (type == 4) {
            $("#consume").hide();
            $("#park").hide();
            $("#other").html("描述");
            $("#remark").attr('placeholder', "请输入描述内容");
        }
    },


}
$(function () {
    $('#submitbtn').click(function (e) {
        AddCMserviceItem.addSave();  
    })
    $(".issuetabs span").click(function () {
        $(this).addClass("cur").siblings().removeClass("cur");
        type = $(this).attr("id");
        AddCMserviceItem.showType(type);
    })

})

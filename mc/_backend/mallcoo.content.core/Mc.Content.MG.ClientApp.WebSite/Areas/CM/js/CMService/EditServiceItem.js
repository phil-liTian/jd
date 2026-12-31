var type = 1;
var platNo = "";
var EditCMserviceItem = {
    editSave: function () {
        platNo = "";
        $(".weui-flex__item").each(function (index, item) {
            platNo += item.innerText;
        })
        if ((type == 2 || type == 3) && platNo.length < 7) {
            alert("请填写完整的车牌号！");
            return;
        }
        if ((type == 2 || type == 3) && $("#showdate").val() == "") {
            alert("请输入泊车时间！");
            return;
        }
        $("#submitbtn").hide();
        var Data = {
            ID: Tools.GetParam("itemID"),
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
            url: "/CM/CMService/ModifyCMServiceItem",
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
                        $("#Amount").html(res.result.Amount);
                        $("#TradeTime").html(Tools.getFDate(res.result.CreateTime));
                        $("#Bonus").html(res.result.Bonus);
                    } else {
                        setTimeout(function () {
                            EditCMserviceItem.getComsumeByTradeID();
                        }, 3000);
                    }
                },
                error: function (res) {

                }
            });

        } else {
            var Data = {
                ID: Tools.GetParam("itemID")
            };

            $.ajax({
                type: "POST",
                data: Data,
                url: "/CM/CMService/GetCMServiceItem",
                success: function (res) {
                    if (res.m == 1) {
                        $("#" + res.result.ItemType).addClass("cur").siblings().removeClass("cur");
                        EditCMserviceItem.showType(res.result.ItemType);
                        type = res.result.ItemType;
                        $("#add").html("+新增消费信息");
                        if (res.result.ItemType == 1) {
                            $("#consume_customer").show();
                            $("#delay").hide();
                            $("#add").html("更换消费信息");
                            $("#TradeID").html(res.result.ItemConsume.TradeID);
                            $("#TradeNo").html(res.result.ItemConsume.TradeNo);
                            $("#ShopID").html(res.result.ItemConsume.ShopID);
                            $("#ShopName").html(res.result.ItemConsume.ShopName);
                            $("#Amount").html(res.result.ItemConsume.Amount);
                            $("#TradeTime").html(Tools.getFDate(res.result.ItemConsume.TradeTime));
                            $("#Bonus").html(res.result.ItemConsume.Bonus);
                            $("#remark").val(res.result.Remark);
                        } else if (res.result.ItemType == 2 || res.result.ItemType == 3) {
                            setCarParkPlateNo(res.result.ItemPark.PlateNo);
                            $("#showdate").val(Tools.getFDate(res.result.ItemPark.ActionTime));
                            $("#ParkNo").val(res.result.ItemPark.ParkNo);
                            $("#remark").val(res.result.Remark);
                        } else if (res.result.ItemType == 4) {
                            $("#remark").html(res.result.Remark);
                        }
                    }
                },
                error: function (res) {

                }
            });
        }
        

        var ParkData = {
            mallID: Tools.GetParam("mallID"),
            userID: Tools.GetParam("userID")
        };
        //取车牌号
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
    //选择一笔消费列表
    getConsumeList: function () {
        var Data = {
            mallID: Tools.GetParam("mallID"),
            userID: Tools.GetParam("userID")
        };

        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/GetConsumeList",
            success: function (res) {
                if (res.m == 1 && res.result.Count > 0) {
                    EditCMserviceItem.showConsumeList(res);
                } else {
                    $(".cmlist").html("<p style='margin-top:50px; text-align:center'>暂无数据</p>");
                }
            },
            error: function (res) {

            }
        });
    },
    //过滤已选择的消费数据
    showConsumeList: function (res) {
        var Data = {
            mallID: Tools.GetParam("mallID"),
            userID: Tools.GetParam("userID")
        };
        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/GetItemConsumeList",
            success: function (result) {
                var html = "";
                if (result.result != null) {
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
                                '</span><span class="tradeNo" hidden="hidden">' + item.TradeNo + '</span><span class="shopID" hidden="hidden">' + item.ShopID + '</span><div class="cmcon"><span class="font16 shopName">' + item.ShopName +
                                '</span><span class="tradeTime">' + Tools.getFDate(item.TradeTime) + '</span></div></div><div class="cmnum"><span class="font16 f-blue "> <span class="amount">' + item.Amount + '</span>元</span>' +
                                '<span > <span class="bonus">' + item.Bonus + '</span>积分</span></div></div>';
                        } else {
                            html += '<div class="cmitem dis_box disabled"><div class="box_flex"><i class="mulcheck"></i><span class="tradeID" hidden="hidden">' + item.TradeID +
                                '</span><span class="tradeNo" hidden="hidden">' + item.TradeNo + '</span><span class="shopID" hidden="hidden">' + item.ShopID + '</span><div class="cmcon"><span class="font16 shopName">' + item.ShopName +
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
        EditCMserviceItem.editSave(); 
    })
    $(".issuetabs span").click(function () {
        $(this).addClass("cur").siblings().removeClass("cur");
        type = $(this).attr("id");
        EditCMserviceItem.showType(type);
    })

})

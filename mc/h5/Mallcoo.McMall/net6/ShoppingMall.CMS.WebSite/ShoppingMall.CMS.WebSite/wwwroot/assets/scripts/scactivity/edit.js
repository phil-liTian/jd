
var Edit = function () {
    var isPosting = false; //是否正在提交，防js重复提交
    var _SCShopRateList = [];
    var _SCSkuRateList = [];
    var regNumDot = /^0{1}([.]\d{1,2})?$|^[1-9]\d*([.]{1}[0-9]{1,2})?$/;
    var clearActivityStartDate = function () {
        $("#ActivityStartTime").val("");
    }

    var clearActivityEndDate = function () {
        $("#ActivityEndTime").val("");
    }

    //批量设置比例
    var UpdateAllRate = function () {
        var allRateValue = $("#allRateValue").val();

        //优惠券、满减的批量设置
        $("#table_ShopRateTable tbody tr").each(function (i, tr) {
            $(tr).find('td:eq(2) input:eq(0)').val(allRateValue);
        });

        //秒杀的批量设置
        $("#table_SecKillSkuRateTable tbody tr").each(function (i, tr) {
            $(tr).find('td:eq(7) input:eq(0)').val(allRateValue);
        });

        //拼团的批量设置
        $("#table_GroupSkuRateTable tbody tr").each(function (i, tr) {
            $(tr).find('td:eq(7) input:eq(0)').val(allRateValue);
        });

        //既有商品也有商户设置
        if (!$("#moneyOff_SkuDiv").is(":hidden")) {
            $("#moneyOff_SkuDiv table tbody tr").each(function (i, tr) {
                $(tr).find('td:eq(6) input:eq(0)').val(allRateValue);
            });
        } else {
            $("#moneyOff_ShopDiv table tbody tr").each(function (i, tr) {
                $(tr).find('td:eq(2) input:eq(0)').val(allRateValue);
            });
        }


        $("#updateAllRate").modal("hide")
    }

    var getDateFormat = function (nTime) {
        var format = "";
        format += nTime.getFullYear() + "-";
        format += (nTime.getMonth() + 1) < 10 ? "0" + (nTime.getMonth() + 1) : (nTime.getMonth() + 1);
        format += "-";
        format += nTime.getDate() < 10 ? "0" + (nTime.getDate()) : (nTime.getDate());
        format += " ";
        format += nTime.getHours() < 10 ? "0" + (nTime.getHours()) : (nTime.getHours());
        format += ":";
        format += nTime.getMinutes() < 10 ? "0" + (nTime.getMinutes()) : (nTime.getMinutes());
        format += ":";
        format += nTime.getSeconds() < 10 ? "0" + (nTime.getSeconds()) : (nTime.getSeconds());

        return format;
    }

    var doEdit = function () {
        if (isPosting == true) {
            console.log("resubmit");
            return;
        }
        else {
            isPosting = true;
        }

        var postData = $("#form1").serializeObject();
        postData.SCRateType = $("input[name='radioSwitch']:checked").val();

        _SCShopRateList = [];
        _SCSkuRateList = [];
        var dataValid = true;
        var invalidMsg = "";
        if (postData.SCRateType == 2) {//按商户补差，优惠券
            $("#table_ShopRateTable tbody tr").each(function (i, tr) {

                var rate = parseFloat($(tr).find('td:eq(2) input:eq(0)').val());
                if (!regNumDot.test(rate)) {
                    dataValid = false;
                    invalidMsg = "只能输入两位小数的正实数!";
                    return false;
                }
                var _SCShopRate = {
                    ID: $(tr).find('td:eq(0)').text(),
                    Name: $(tr).find('td:eq(1)').text(),
                    Rate: rate,
                };

                //收集所有的商户比例配置
                _SCShopRateList.push(_SCShopRate);
            });
        }
        else if (postData.SCRateType == 4)//按商户和商品补差，满减与勋章
        {
            //商户补差配置
            $("#table_PubShopRateTable tbody tr").each(function (i, tr) {

                var rate = parseFloat($(tr).find('td:eq(2) input:eq(0)').val());
                if (!rate) return true;
                if (!regNumDot.test(rate)) {
                    dataValid = false;
                    invalidMsg = "只能输入两位小数的正实数!";
                    return false;
                }
                var _SCShopRate = {
                    ID: $(tr).find('td:eq(0)').text(),
                    Name: $(tr).find('td:eq(1)').text(),
                    Rate: rate,
                };

                //收集所有的商户比例配置
                _SCShopRateList.push(_SCShopRate);
            });

            $("#table_PubSkuRateTable tbody tr").each(function (i, tr) {

                var rate = parseFloat($(tr).find('td:eq(6) input:eq(0)').val());
                if (!rate) return true;
                if (!regNumDot.test(rate)) {
                    dataValid = false;
                    invalidMsg = "只能输入两位小数的正实数!";
                    return false;
                }
                var _SCSkuRate = {
                    ShopID: $(tr).find('td:eq(1)').text(),//商户ID
                    PropertyValueIds: $(tr).find('td:eq(4)').data("propertyvalueids"),//规格属性
                    Rate: rate,
                };

                //收集所有的商品规格比例配置
                _SCSkuRateList.push(_SCSkuRate);
            });
        }
        else if (postData.RefType == 2 && postData.SCRateType == 3) {//秒杀按sku补差
            $("#table_SecKillSkuRateTable tbody tr").each(function (i, tr) {

                var rate = parseFloat($(tr).find('td:eq(7) input:eq(0)').val());
                if (!regNumDot.test(rate)) {
                    dataValid = false;
                    invalidMsg = "只能输入两位小数的正实数!";
                    return false;
                }
                var _SCSkuRate = {
                    ShopID: $(tr).find('td:eq(1)').text(),//商户ID
                    PropertyValueIds: $(tr).find('td:eq(4)').data("propertyvalueids"),//规格属性
                    Rate: rate,
                };

                //收集所有的商品规格比例配置
                _SCSkuRateList.push(_SCSkuRate);
            });
        }
        else if (postData.RefType == 4 && postData.SCRateType == 3) {//拼团按sku补差
            $("#table_GroupSkuRateTable tbody tr").each(function (i, tr) {

                var rate = parseFloat($(tr).find('td:eq(7) input:eq(0)').val());
                if (!regNumDot.test(rate)) {
                    dataValid = false;
                    invalidMsg = "只能输入两位小数的正实数!";
                    return false;
                }
                var _SCSkuRate = {
                    ShopID: $(tr).find('td:eq(1)').text(),//商户ID
                    PropertyValueIds: $(tr).find('td:eq(4)').data("propertyvalueids"),//规格属性
                    Rate: rate,
                };

                //收集所有的商品规格比例配置
                _SCSkuRateList.push(_SCSkuRate);
            });
        }

        if (dataValid == false) {
            App.showTips(invalidMsg, 1500);
            isPosting = false;
            return;
        }

        postData.SCShopRateList = _SCShopRateList;
        postData.SCSkuRateList = _SCSkuRateList;

        var pageContent = $('#form1');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange("/SCActivity/DoEdit"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("保存成功！", 1500, function () {
                        window.location.href = "/SCActivity/Index?mallID=" + $('#MallID').val();
                    });
                }
                else {
                    App.showTips('保存失败！' + res.err);
                    isPosting = false;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
                isPosting = false;
            }
        });
    };

    //满减切换商户配置、商品配置
    var shopOrSkuChange = function (type) {
        if (type == 1) {
            $("#moneyOff_ShopDiv").css("display", "block");
            $("#moneyOff_SkuDiv").css("display", "none");
        }
        else {
            $("#moneyOff_ShopDiv").css("display", "none");
            $("#moneyOff_SkuDiv").css("display", "block");
        }

    };

    var InitShopItems = function () {

        var id = $("#ID").val();
        var refType = $("#RefType").val();
        var refID = $("#RefID").val();
        var mallID = $("#MallID").val();
        var SCRateType = $("input[name='radioSwitch']:checked").val();

        //按商场配置、或新增未选择时不展示
        if (SCRateType == 1 || refID <= 0) {
            $("#shopRateBodyView").hide();
            return;
        }

        $("#shopRateBodyView").show();
        var pageContent = $('#form1');
        App.blockUI(pageContent, false);

        var postData = {
            ID: id,
            MallID: mallID,
            RefType: refType,
            RefID: refID,
            DefaultRate: 100,
            SCRateType: SCRateType
        };
        var url = "/SCActivity/SCRateItems";

        $.ajax({
            type: "POST",
            data: postData,
            url: url,
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    SCRateType = $("input[name='radioSwitch']:checked").val();
                    if (SCRateType == 1 || refID <= 0) {//重复检查，防止用户快速刷新页面
                        $("#shopRateBodyView").hide();
                        return;
                    }
                    $('#divSCRateListTable').html(res);
                } else {
                    $('#divSCRateListTable').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    var handle = function () {
        InitShopItems();

        //设置上下限时间区间
        laydate.render({
            elem: '#ActivityStartTime',
            type: 'datetime',
            min: getDateFormat(new Date())
        });

        laydate.render({
            elem: '#ActivityEndTime',
            type: 'datetime',
            min: getDateFormat(new Date())
        });

        var Startdate =
            new Date('@Html.Raw(Model.ActivityStartTime.ToString(" yyyy-MM-dd HH:mm:ss"))');
        var Enddate =
            new Date('@Html.Raw(Model.ActivityEndTime.ToString(" yyyy-MM-dd HH:mm:ss"))');

        if (Startdate != 'Invalid Date')
            laydate.render({
                elem: '#ActivityStartTime',
                value: getDateFormat(Startdate)
            });

        if (Enddate != 'Invalid Date')
            laydate.render({
                elem: '#ActivityEndTime',
                value: getDateFormat(Enddate)
            });
    }

    return {
        init: function () {
            handle();

            //获取对应补差优惠项内容
            $('#RefType').on('change', function () {
                $('#RefID').attr("disabled", "disabled");
                $("input[name=radioSwitch]:eq(0)").click().trigger("click");//默认按商场补差

                var refType = $("#RefType").val();
                var mallID = $("#MallID").val();

                if (refType == 2 || refType == 4) {//秒杀、拼团，需要按商品sku来配置
                    $("#SCbyShopRadio").css("display", "none");
                    $("#SCbySkuRadio").css("display", "block");
                    $("#SCbyShopAndSkuRadio").css("display", "none");
                }
                else if (refType == 3 || refType == 5 || refType==7) {//满减按商户/Sku补差
                    $("#SCbyShopRadio").css("display", "none");
                    $("#SCbySkuRadio").css("display", "none");
                    $("#SCbyShopAndSkuRadio").css("display", "block");
                }
                else {//优惠券、积分抵现按商户补差
                    $("#SCbyShopRadio").css("display", "block");
                    $("#SCbySkuRadio").css("display", "none");
                    $("#SCbyShopAndSkuRadio").css("display", "none");
                }

                if (mallID > 0) {
                    $('#RefID').empty();
                    $('#RefID').html("<option value='0'>请选择</option>");
                    $.ajax({
                        type: "POST",
                        data: {
                            mallID: mallID,
                            refType: refType
                        },
                        url: urlChange("/SCActivity/GetSCRefList"),
                        success: function (res) {
                            if (res.msg) {
                                App.showTips(res.msg, 2500);
                            } else {
                                if (res != null && res.model != "") {
                                    for (var i = 0; i < res.model.length; i++) {
                                        $('#RefID').append("<option value=" +
                                            res.model[i].RefID +
                                            ">" +
                                            res.model[i].RefName +
                                            "</option>");
                                    }
                                    $("#RefID").removeAttr("disabled");
                                }
                            }
                        },
                        error: function (res) {
                            App.showTips("获取补差优惠项失败，请重试!");
                        }
                    });
                } else {
                    $('#RefID').attr("disabled", "disabled");
                }
            });

            //切换补差配置类型
            $('input[type=radio][name=radioSwitch]').change(function () {
                var SCRateTypeInt = this.value;

                InitShopItems();

                ////按商场统一补差
                //if (SCRateTypeInt == 1) {
                //    alert(1);
                //}
                ////按商户配置补差
                //else if (SCRateTypeInt == 2) {
                //    alert(2);
                //}
            });

            //切换活动
            $('#RefID').on('change', function () {
                InitShopItems();
            });

            //初始化温馨提示的关闭事件
            $(".closebtn").click(function () {
                $(".promptbar").hide();
            })

        },
        doEdit: doEdit,
        InitShopItems: InitShopItems,
        UpdateAllRate: UpdateAllRate,
        getDateFormat: getDateFormat,
        clearActivityStartDate: clearActivityStartDate,
        clearActivityEndDate: clearActivityEndDate,
        _SCShopRateList: _SCShopRateList,
        _SCSkuRateList: _SCSkuRateList,
        shopOrSkuChange: shopOrSkuChange,
    };
}();
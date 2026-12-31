var List = function () {
    //获取分页列表
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: Tools.GetParam("mallID") == null ? 0 : Tools.GetParam("mallID"),
            ruleID: $("#RuleID").val(),
            ruleNo: $("#RuleNo").val(),
            ruleName: $("#RuleName").val(),
            stockStatus: $("#StockStatus").val(),
            jsFunc: "getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 20
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/CardVoucherRule/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
            }
        });
    }
    //获取分页列表
    var getOptionList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var mallId = 0;
        if ($("#MallId").val()) {
            mallId = $("#MallId").val();
        }
        var postData = {
            mallID: mallId,
            ruleID: $("#RuleID").val(),
            ruleNo: $("#RuleNo").val(),
            ruleName: $("#RuleName").val(),
            stockStatus: $("#StockStatus").val(),
            jsFunc: "getOptionList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 10
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/CardVoucherRule/OptionListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
            }
        });
    }

    //券渠道导航
    var platformNavigation = function () {
        $.ajax({
            type: "Get",
            url: siteCouponMp + "/CVRuleTemp/SelCVRule/PlatformNavigation?platformType=3&mallID=" + Menu.mallID,
            success: function (res) {
                $("#div_platformNavigation").html(res);

            },
            error: function (res) {
                alert('加载数据失败!');
            }
        });
    }

    //绑定弹出
    var BindShow = function (id, ruleID, ruleNo, ruleName, mallId, mallName) {
        $('#txtID').val(id);
        $('#modalBind').modal("show");
        $('#txtRuleID').val(ruleID);
        $('#txtRuleNo').val(ruleNo);
        $('#txtRuleName').val(ruleName);
        if (mallId > 0) {
            $('#txtMallName').val('[' + mallId + ']' + mallName);
            $("#divShow").show();
            $("#divBind").hide();
            $("#divTip").hide();
            $("#divfooter").hide();
            $("#btnBindSave").attr('disabled', 'true');
        } else {
            $("#divShow").hide();
            $("#divBind").show();
            $("#divTip").show();
            $("#divfooter").show();
            $("#btnBindSave").attr('disabled', null);
            $("#selMallId").val("");
            selMallIdSelet2();
        };
    }

    var SecondConfirm = function () {
        var selectMall = $('#selMallId').select2('data');
        if (selectMall.length != 1) {
            alert("请选择一个商场保存");
            return false;
        }
        var ruleNo = $('#txtRuleNo').val();
        var mallId = selectMall[0].ID;
        var mallName = selectMall[0].Name;
        $("#confirm_dialog").modal('show');
        $("#confirm_body").html('请确认是否将微信代金券批次<lable style="color:red"> ' + ruleNo + ' </lable>' + '绑定至<lable style="color:red">' + mallName + '[' + mallId + ']</lable></br>'
            + '此处一旦确认，该微信券批次将永久绑定此商场，不可更改，谨慎操作！');
        $("#confirm_btn_ok").attr('disabled', 'disabled');
        $("#confirm_btn_ok").html('确定（5）');
        $("#confirm_btn_ok").removeClass('btn-primary');
        var okSecond = 5;
        var intervalId = setInterval(function () {
            okSecond -= 1;
            if (okSecond > 0) {
                $("#confirm_btn_ok").html('确定（' + okSecond + '）');
            } else {
                $("#confirm_btn_ok").html('确定');
                $("#confirm_btn_ok").removeAttr('disabled');
                $("#confirm_btn_ok").addClass('btn-primary');
                clearInterval(intervalId);
            }
        }, 1000);
    }

    var BindSave = function () {
        var selectMall = $('#selMallId').select2('data');
        if (selectMall.length != 1) {
            alert("请选择一个商场保存");
            return false;
        }
        $("#confirm_btn_ok").attr('disabled', 'disabled');
        $("#confirm_btn_ok").removeClass('btn-primary');
        var id = $("#txtID").val();
        var mallId = selectMall[0].ID;
        var mallName = selectMall[0].Name;
        $.ajax({
            type: "POST",
            data: { id, mallId, mallName },
            async: true,
            url: "/CardVoucherRule/BindMall",
            success: function (res) {
                if (res.success) {
                    getOptionList();
                    $('#modalBind').modal("hide");
                    $('#confirm_dialog').modal("hide");
                    if (res.message) {
                        alert("商场绑定成功,商户同步失败");
                    } else {
                        alert("商场绑定成功！");
                    }
                } else {
                    alert("商场绑定失败：" + res.message);
                }
            },
            error: function (res) {
                console.log(res);
                alert("调用异常");
            }
        });
    }

    var SyncData = function (mallId, stockId) {
        $.ajax({
            type: "POST",
            data: { mallId: mallId, stockId: stockId },
            async: true,
            url: "/CardVoucherRule/SyncData",
            success: function (res) {
                if (res.success) {
                    alert("同步成功！");
                } else {
                    alert("同步失败：" + res.message);
                }
            },
            error: function (res) {
                console.log(res);
                alert("同步异常");
            }
        });
    }
    var isSycAll = false;
    var SyncAll = function () {
        if (isSycAll) {
            App.showTips("正在同步中，请勿重复点击", 1500)
            return;
        }
        $("#btn_SyncAll").html("正在同步中...")
        isSycAll = true;
        $.ajax({
            type: "POST",
            async: true,
            url: "/CardVoucherRule/SyncAll",
            success: function (res) {
                if (res.success) {
                    alert("同步成功！");
                } else {
                    alert("同步失败：" + res.message);
                }
                $("#btn_SyncAll").html("同步所有数据")
                isSycAll = false;
            },
            error: function (res) {
                console.log(res);
                alert("同步异常");
                $("#btn_SyncAll").html("同步所有数据")
                isSycAll = false;
            }
        });
    }

    //筛选条件商场初始化
    var MallIdSelect2 = function () {
        $("#MallId").select2({
            placeholder: "输入商场查询",
            minimumInputLength: 1,
            //multiple: true,
            ajax: {
                type: "POST",
                url: "/Service/GetMallList",
                dataType: 'json',
                data: function (key) {
                    return {
                        name: key
                    };
                },
                results: function (data, page) {
                    return {
                        results: data.malls
                    };
                }
            },
            initSelection: function (element, callback) {
                var data = [];
                var vals = element.val().split(",");
                var texts = $('#selMallName').val().split(",");

                if (vals != null) {
                    $.each(vals, function (i, v) {
                        data.push({ ID: v, FullName: texts[i] });
                    });
                }

                callback(data);
            },
            id: function (obj) {
                return obj.ID;
            },
            formatResult: function (mall) {
                var markup = "<table class='movie-result'><tr>";
                markup += "<td valign='top'><h5 style='margin-left:5px;'>" + mall.FullName + "</h5>";
                markup += "</td></tr></table>"
                return markup;
            },
            formatSelection: function (mall) {
                return mall.FullName;
            },
            dropdownCssClass: "bigdrop",
            escapeMarkup: function (m) {
                return m;
            }
        });
    }

    var selMallIdSelet2 = function () {
        $("#selMallId").select2({
            placeholder: "输入商场查询",
            minimumInputLength: 1,
            multiple: true,
            ajax: {
                type: "POST",
                url: "/Service/GetMallList",
                dataType: 'json',
                data: function (key) {
                    return {
                        name: key
                    };
                },
                results: function (data, page) {
                    return {
                        results: data.malls
                    };
                }
            },
            initSelection: function (element, callback) {
                var data = [];
                var vals = element.val().split(",");
                var texts = $('#selMallName').val().split(",");

                if (vals != null) {
                    $.each(vals, function (i, v) {
                        data.push({ ID: v, Name: texts[i], FullName: '[' + v + ']' + texts[i] });
                    });
                }

                callback(data);
            },
            id: function (obj) {
                return obj.ID;
            },
            formatResult: function (mall) {
                var markup = "<table class='movie-result'><tr>";
                markup += "<td valign='top'><h5 style='margin-left:5px;'>" + mall.FullName + "</h5>";
                markup += "</td></tr></table>"
                return markup;
            },
            formatSelection: function (mall) {
                return mall.FullName;
            },
            dropdownCssClass: "bigdrop",
            escapeMarkup: function (m) {
                return m;
            }
        });
    }

    var handleEdit = function () {

        $("#btnSearch").click(function () {
            getList();
        });

        $("#btnSearchOption").click(function () {
            getOptionList();
        });

        $("#btnClear").click(function () {
            $("#MallId").val("");
            $("#s2id_MallId").find(".select2-chosen").text("");
            $("#RuleID").val("");
            $("#RuleNo").val("");
            $("#RuleName").val("");
            $("#StockStatus").val("")
        })

        $("#btnBindSave").click(function () {
            SecondConfirm();
        });
        $("#confirm_btn_ok").click(function () {
            BindSave();
        });
        $("#btn_SyncAll").click(function () {
            SyncAll();
        });

        //设置券码扫码打开环境
        $(document).delegate("#btn_LiteappSetting", "click", showLiteappSetting);

        //设置小程序扫码环境确认保存
        $(document).delegate("#btn_SaveLiteappSetting", "click", saveCommonCodeSet);
    }

    document.onkeypress = function () {
        if (event.keyCode === 13) {
            var isOption = document.URL.indexOf("OptionList") > 0;
            if (isOption) {
                getOptionList();
            } else {
                getList();
            }
            return false;
        }
        return true;
    };

    //券码导出
    var codeExport = function (ruleNo) {
        var couponCodeExportUrl = $("#couponCodeExportUrl").val();
        couponCodeExportUrl = couponCodeExportUrl + ruleNo;

        window.open(couponCodeExportUrl);
    };
    //设置小程序券码打开环境
    var showLiteappSetting = function () {
        openLiteAppSet(Tools.GetParam("mallID"));
    };
    //保存小程序券码环境设置
    var saveCommonCodeSet = function () {
        saveCodeSet(function (result) {
            if (result) {
                alert("保存成功");
                $('#divSetLiteApp').modal('hide');
            }
            else {
                alert("保存失败");
            }
        });
    };

    return {
        //1：商场，2：集团
        init: function (levelType) {
            if (levelType != 2) {
                //券渠道导航
                platformNavigation();
            }
            handleEdit();
            MallIdSelect2();
            window.getList = getList;
            window.getOptionList = getOptionList;
        },
        BindShow: BindShow,
        SyncData: SyncData,
        codeExport: codeExport
    };
}();


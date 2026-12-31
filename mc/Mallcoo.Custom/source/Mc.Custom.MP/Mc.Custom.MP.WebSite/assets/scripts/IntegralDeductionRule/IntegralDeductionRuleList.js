var List = function () {
    let globalPageIndex = 0;
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        globalPageIndex = pageIndex
        var rqData = "ruleId=" + $('#ruleId').val();
        rqData += "&status=" + $('#Status').val();
        rqData += "&ActivityName=" + $('#ActivityName').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=List.searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/IntegralDeductionRule/IntegralDeductionRuleListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
        return false;
    }
    let ChangeStatus = function (id, status) {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: { id: id, status: status },
            url: "/IntegralDeductionRule/ChangeStatus",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success) {
                    App.showTips('状态修改成功', 2000, function () {
                        searchData(globalPageIndex)
                    });
                } else {
                    var $msg = $("<div></div>");
                    if (res.dic != null) {
                        var $hr = function () {
                            return $("<hr />");
                        };
                        $.each(res.dic, function (o, index) {
                            if (index > 0) {
                                $msg.append($hr);
                            }
                            $msg.append("活动：" + o);
                            $msg.append("<br />")
                            $msg.append("会员卡级：" + this.Item1.join(','));

                            var shops = [];
                            $.each(this.Item2, function (s) {
                                shops.push(this.ShopName);
                            });
                            $msg.append("<br />")
                            $msg.append("商户：" + shops.join(','));
                        });
                    }
                    showErrModal($msg, res.err);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    }
    let Delete = function (id) {
        var needDel = confirm("确认要删除吗？")
        if (needDel) {
            $.ajax({
                type: "POST",
                data: { id: id },
                url: "/IntegralDeductionRule/Delete",
                success: function (res) {
                    if (res != null && res.success) {
                        App.showTips('删除成功', 2000, function () {
                            searchData(globalPageIndex)
                        });
                    } else {
                        App.showTips(res.msg, res.err);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }
    var showErrModal = function (msg, title) {
        if (title) {
            $('#modal_err_title').html(title);
        }
        $('#modal_err_body').html(msg);
        $('#modal_err').modal();
    }
    var handleForm = function () {
        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            clearBtn: true,
            language: 'cn'
        });

        $('#btnSearch').click(function () {
            searchData();
        });

        $("#Status").change(function () {
            if ($(this).children('option:selected').val() == "-2") {
                $(this).addClass("col-md-5");
                $("#VerifyErrCode").addClass("col-md-5").attr("style", "margin-left:10px");
                $("#VerifyErrCode").show();

            } else {
                $("#VerifyErrCode").hide();
                $("#VerifyErrCode").find("option").eq(0).attr("selected", true);
                $(this).removeClass("col-md-5");
            }
        });


        $(".GeneralTabGift").click(function () {
            location.href = "/IntegralDeductionRule/AddOrUpdate?mallid=" + $('#MallID').val()
        });
    }


    var PointDeductionListhandleForm = function () {
        $('#DeductionTime').daterangepicker({
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            }
        });
        $('#DeductionTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        $('#DeductionTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        $("#btnSearch").click(function () {
            searchDataPointDeductionList()
        })
        $(".Export").click(function () {
            var rqData = "ruleId=" + $('#ruleId').val();
            rqData += "&mallId=" + $('#MallID').val();
            rqData += "&CardId=" + $('#CardLevel').val();
            rqData += "&Mobile=" + $('#Mobile').val();
            rqData += "&CardNo=" + $('#CardNo').val();
            rqData += "&begin=" + $("#DeductionTime").val().split("~")[0].trim();
            rqData += "&end=" + $("#DeductionTime").val().split("~")[1]?.trim();
            window.open("/IntegralDeductionRule/DownLoad?" + rqData, "_blank")
        })
    }
    var searchDataPointDeductionList = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = "ruleId=" + $('#ruleId').val();
        rqData += "&mallId=" + $('#MallID').val();
        rqData += "&CardId=" + $('#CardLevel').val();
        rqData += "&Mobile=" + $('#Mobile').val();
        rqData += "&CardNo=" + $('#CardNo').val();
        rqData += "&begin=" + $("#DeductionTime").val().split("~")[0].trim();
        rqData += "&end=" + $("#DeductionTime").val().split("~")[1]?.trim();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=List.searchDataPointDeductionList";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/IntegralDeductionRule/PointDeductionListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#list').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
        return false;
    }
    return {
        init: function (tag) {
            switch (tag) {
                case "IntegralDeductionRuleList":
                    handleForm();
                    searchData();
                    break;
                case "PointDeductionList":
                    PointDeductionListhandleForm()
                    searchDataPointDeductionList()
                    break;
            }
        },
        searchData: searchData,
        ChangeStatus: ChangeStatus,
        Delete: Delete,
        searchDataPointDeductionList: searchDataPointDeductionList
    };
}();
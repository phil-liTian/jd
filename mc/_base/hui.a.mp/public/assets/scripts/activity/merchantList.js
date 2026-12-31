var MerchantList = function () {

    /*
     * 查询列表
     */
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            MallID: $("#MallID").val(),
            CategoryID: $("#CategoryID").val(),
            SubCategoryID: $("#SubCategoryID").val(),
            ShopName: $("#ShopName").val(),
            StartTime: $("#txtActivityTime").val() == "" ? "" : $("#txtActivityTime").val().split('~')[0] + " 00:00:00",
            EndTime: $("#txtActivityTime").val() == "" ? "" : $("#txtActivityTime").val().split('~')[1] + " 23:59:59",
            Name: $("#Name").val(),
            ActID: $("#ActID").val(),
            ExamineStatus: $("#ExamineStatus").val(),
            ActType: $("#ActType").val(),
            SessionType: parseInt($("#SessionType").val()),
            jsFunc: "MerchantList.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: 10
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: 'application/json;charset=UTF-8',
            url: "/api/hui/Activity/MerchantListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                console.log('res', res);
                
                App.unblockUI(pageContent);

                // 使用新的 renderTable 函数处理响应数据
                if (window.renderTable) {
                    window.renderTable(res, App.getQueryStringByName('groupID'));
                } else {
                    // 兼容旧格式，直接显示HTML
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
                fixedTableColumn();
            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }
    /**
     * 审核通过
     */
    var changePass = function (actid) {
        $("#divExamine").modal('show');
        $("#btnSure").one("click", function () {
            var rqData = {
                actID: actid,
                auditStatus: 1,
                remark: ""
            };
            $.ajax({
                type: "POST",
                data: rqData,
                // data: JSON.stringify(rqData),
                // contentType: 'application/json;charset=UTF-8',
                url: "/api/hui/Activity/ChangeMerchant",
                success: function (res) {
                    App.showTips(res.m === 1 ? "审核通过！" : res.e);
                    $("#divExamine").modal('hide');
                    getList();
                },
                error: function (res) {
                    $("#divExamine").modal('hide');
                    App.showTips('审核失败，请重试!');
                }
            });
        });
    };
    /**
     * 审核驳回
     */
    var changeRefund = function (actid) {
        $("#refundRemark").val('');
        $("#divShowRefund").modal('show');
        $("#btnSureRefund").one("click", function () {
            if ($("#refundRemark").val().replace(/\s/g, "") == "") {
                App.showTips('请输入驳回理由');
                return;
            } else {
                var rqData = {
                    actID: actid,
                    auditStatus: 2,
                    remark: $("#refundRemark").val().replace(/\s/g, "")
                };
                $.ajax({
                    type: "POST",
                    data: rqData,
                    // data: JSON.stringify(rqData),
                    // contentType: 'application/json;charset=UTF-8',
                    url: "/api/hui/Activity/ChangeMerchant",
                    success: function (res) {
                        App.showTips(res.m === 1 ? "审核驳回成功！" : res.e);
                        $("#divShowRefund").modal('hide');
                        getList();
                    },
                    error: function (res) {
                        $("#divShowRefund").modal('hide');
                        App.showTips('审核驳回失败，请重试!');
                    }
                });
            }
        });
    };
    /**
     * 展示驳回理由
     */
    var showRefundRemark = function (actid,remark) {
        $("#txtRefundRemark").val(decodeURIComponent(remark));
        $("#divShowRefundRemark").modal('show');
        // 驳回理由修改 
        $("#btnSureModify").one("click", function () {
            if ($("#txtRefundRemark").val().replace(/\s/g, "") == "") {
                App.showTips('请输入驳回理由');
                return;
            } else {
                var rqData = {
                    actID: actid,
                    remark: $("#txtRefundRemark").val().replace(/\s/g, "")
                };
                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/a/hui/Activity/ChangeRemarkt",
                    success: function (res) {
                        App.showTips(res.success ? "修改驳回理由成功！" : res.mess);
                        $("#divShowRefundRemark").modal('hide');
                        getList();
                    },
                    error: function (res) {
                        $("#divShowRefund").modal('hide');
                        App.showTips('修改驳回理由失败，请重试!');
                    }
                });
            }
        });
    };

    // 加载一级分类
    var loadCategories = function() {
        $.ajax({
            type: "GET",
            data: { mallID: Tools.GetParam("mallid") },
            url: "/api/hui/Promotion/ActivityCategoryList",
            success: function(res) {
                if (res && res.m === 1 && res.d) {
                    var optionStr = "<option value=''>请选择</option>";
                    $.each(res.d, function(i, item) {
                        optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                    });
                    $("#CategoryID").html(optionStr);
                }
            },
            error: function(res) {
                console.error("加载一级分类失败", res);
            }
        });
    };

    /**
     * 时间控件初始化
     * */
    var loadDateRange = function (obj) {

        $(obj).daterangepicker({
            "showDropdowns": true,
            "linkedCalendars": false,
            "autoUpdateInput": false,
            "locale": {
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            }
        });

        $(obj).on('apply.daterangepicker', function (ev, picker) {
            var v_startTime = picker.startDate._d.dateAdd('y', 1);
            if (v_startTime < picker.endDate._d) {
                App.showTips("抱歉，时间选择周期不能超过1年");
                return;
            } else {
                picker.startDate._d.dateAdd('y', -1);
                $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
            }
        });

        $(obj).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });


        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    };
    /*
     * 加载
     */
    var handForm = function () {

        loadDateRange($("#txtActivityTime"));

        // 初始化一级分类
        loadCategories();

        $("#CategoryID").change(function () {
            if ($("#CategoryID").val() != "") {
                $("#SubCategoryID").html("");
                var optionStr = "<option value=''>请选择</option>";
                var rqData = {
                    mallId: $("#MallID").val(),
                    categoryID: $("#CategoryID").val(),
                    usedForType: 1,
                };
                $.ajax({
                    type: "GET",
                    data: rqData,
                    url: "/api/hui/Promotion/GetPromotionCategoryBySubID",
                    success: function (res) {
                        if (res != null && res != "") {
                            $.each(res.d, function (i, item) {
                                optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                            });
                            $("#SubCategoryID").html(optionStr);
                        }
                    },
                    error: function (res) {

                    }
                });
            } else {
                $("#SubCategoryID").html("");
            }
        });
        $("#btnSearch").click(function () {
            getList(1);
        });
        getList(1);
    }

    return {
        init: function () {
            handForm();
        },
        getList: getList,
        changePass: changePass,
        changeRefund: changeRefund,
        showRefundRemark: showRefundRemark
    }
}();
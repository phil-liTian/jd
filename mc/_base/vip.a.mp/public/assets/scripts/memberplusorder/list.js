
// 渲染列表表格函数
function renderMemberPlusOrderTable(response) {
    // 处理不同格式的响应数据
    if (typeof response === 'string') {
        $('#divList').html(response);
        return;
    }

    // 如果返回的是JSON数据，使用Nunjucks模板渲染
    if (response.Code === 1) {
        var template = $('#MemberPlusOrderListTemplate').html();
        var strHtml = nunjucks.renderString(template, {data:response.Data.list,isRefundAudit:response.Data.IsRefundAudit});
        
        $('#tbMemberPlusOrderList').html(strHtml);  // 只渲染tbody内容

        // 处理权限控制
        $('#tbMemberPlusOrderList').find('[data-permission-cell]').each(function() {
            var $element = $(this);
            var permission = $element.data('permission');
            if (permission) {
                checkPermission([permission], $element[0]);
            }
        });

        // 初始化分页控件
        $("#pageContainer").mcPager({
            pageIndex: response.Data.pageIndex,
            pageSize: response.Data.pageSize,
            className: "pagination",
            totalPageCount: response.Data.totalCount,
            ajaxProviderFormat: "searchData({0})"
        });
        return;
    }

    $('#divList').html('<div class="tableinner"><table class="table"><tbody><tr><td>暂无数据</td></tr></tbody></table></div>');
}
var isRefundAudit = false
var List = function () {
    var handling = false; //当前是否有操作正在处理中

    //当前页码
    var nowPageIndex = 0;

    //需要作废的权益ID集合
    var invalidPrivilegeIDList = [];
    //已选择的券数量
    var selectCouponCount = 0;
    //已选择的积分
    var selectPoint = 0;

    var cardLevelSelect = {
        selectID: 0,
    }

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = getRqData(pageIndex);

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/vip/memberPlusOrder/listView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.Code === 1) {
                    isRefundAudit = res.Data.isRefundAudit; //是否需要显示审核状态列
                    // 使用新的渲染函数处理响应数据
                    if (typeof renderMemberPlusOrderTable === 'function') {
                        renderMemberPlusOrderTable(res);
                    } else {
                        // 兼容旧格式，直接显示HTML
                        $('#divList').html(res);
                    }
                    fixedTableColumn('', '', '1');
                } else {
                    $('#divList').html("暂无数据");
                }
                nowPageIndex = pageIndex;
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

        return false;
    }

    //获取查询条件
    var getRqData = function (pageIndex) {
        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&cardNo=" + $('#CardNo').val();
        rqData += "&mobile=" + $('#Mobile').val();
        rqData += "&userID=" + $('#UserID').val();
        rqData += "&keyword=" + $('#Keyword').val();
        rqData += "&startExpireTime=" + $('#StartExpireTime').val();
        rqData += "&endExpireTime=" + $('#EndExpireTime').val();
        rqData += "&startCreateTime=" + $('#StartCreateTime').val();
        rqData += "&endCreateTime=" + $('#EndCreateTime').val();
        rqData += "&orderStatus=" + $('#OrderStatus').val();
        rqData += "&buyTheWayType=" + $('#BuyTheWayType').val();
        rqData += "&memberPlusOperateType=" + $("#MemberPlusOperateType").val();
        rqData += "&refundState=" + $("#RefundState").val();
        rqData += "&auditState=" + ($("#AuditState").val() ?? 0);
        rqData += "&status=" + 1;
        rqData += "&orderNo=" + $("#OrderNo").val();
        rqData += "&skuID=" + $("#SkuID").val();
        rqData += "&cardLevelID=" + cardLevelSelect.selectID;
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        return rqData;
    }

    //excel导出订单
    var excelExport = function () {
        if (handling) {
            App.showTips("操作处理中，请稍等！");
            return false;
        }
        //获取搜索条件
        var rqData = getRqData(1);

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        handling = true;
        $.ajax({
            type: "POST",
            timeout: 2000,
            data: rqData,
            url: "/api/vip/MemberPlusOrder/Export",
            success: function (res) {

            },
            error: function (res) {
                App.showTips("操作失败");
            },
            complete: function (xhr, ts) {
                handling = false;
                App.unblockUI(pageContent);

                App.showTips("任务已创建，请稍后前往" + downLoadHtml + "进行下载");
            }
        });

        return false;
    }

    //为当前页面初始化自动补全事件
    function initAutoCompleteForPage() {
        //卡级名称
        autoComplete.initAutoComplete({
            input: $("#txt_CardLevelName"),
            url: "/api/vip/Api/Service/AutoCardLevelDDl?",
            contentType: 'application/json;charset=UTF-8',
            data: function (params) {
                var autoParams = {
                    MallID: $('#MallID').val(),
                    Keyword: params
                };
                return autoParams;
            },
            formatResult: function (repo) {
                return autoComplete.pubFormatResult(repo);
            },
            formatSelection: function (repo) {
                $("#txt_CardLevelName").val(repo.name);
                cardLevelSelect.selectID = repo.name == "" ? 0 : repo.id;
                return repo.name;
            }
        });
    };

    //处理表单
    var handleForm = function () {
        initDatePicker($("#ExpireTime"), { startTime: $("#StartExpireTime"), endTime: $("#EndExpireTime") });
        initDatePicker($("#CreateTime"), { startTime: $("#StartCreateTime"), endTime: $("#EndCreateTime") });

        $("#btnSearch").click(function () {
            searchData();
        });

        //Excel导出按钮点击事件
        $("#a_excelExport").click(excelExport);

        initAutoCompleteForPage();
    }

    var initDatePicker = function (d, options) {
        $(d).daterangepicker({
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
            "startDate": new Date(),// '2018-02-20 00:00:00',
            "endDate": new Date()//"2017-02-21 00:00:00"
        });
        $(d).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            if (options) {
                $(options.startTime).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
                $(options.endTime).val(picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
            }
        });
        $(d).on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
            if (options) {
                $(options.startTime).val('');
                $(options.endTime).val('');
            }
        });
    }

    var getLog = function (id) {
        var obj = $('#divLog .modal-body');
        obj.html("");
        console.log("orderID", obj.html());
        var rqData = "mallID=" + $('#MallID').val() + "&orderID=" + id;

        $.ajax({
            type: "GET",
            url: "/api/vip/MemberPlusOrder/LogView",
            data: rqData,
            success: function (res) {
                if (res != null && res != "") {
                    // 处理不同格式的响应数据
                    if (typeof res === 'string') {
                        obj.html(res);
                        return;
                    }

                    // 如果返回的是JSON数据，使用Nunjucks模板渲染
                    if (res.Code === 1) {
                        var template = $('#logViewTemplate').html();
                        console.log('log template', template);
                        
                        var strHtml = nunjucks.renderString(template, {list:res.Data});
                        obj.html(strHtml);
                        return;
                    }

                    obj.html('<div class="tableinner"><table class="table"><tbody><tr><td>暂无数据</td></tr></tbody></table></div>');
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //退款信息弹窗显示
    var refundShow = function (orderId, buyTheWayType) {
        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        var postData = {
            MallID: $('#MallID').val(),
            OrderID: orderId
        }
        $.ajax({
            type: "POST",
            url: "/api/vip/api/OrderRefund/refundShow",
            data: JSON.stringify(postData ),
            contentType: 'application/json;charset=UTF-8',
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.m != 1) {
                    App.showTips(res.e);
                    return;
                }

                //绑定数据，并弹窗展示
                console.log("refundShow", List);
                $("#div_refund").html(List.refundViewTemp(res.d));
                $("#div_refund").modal('show');
                //根据购买方式变更退款弹窗标题
                refund_ChangeTitle(buyTheWayType);
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    //提交退款申请
    var applyRefund = function (orderId, buyTheWayType) {
        //入参校验
        var refundPrice = $("#refundPrice").val();
        if (buyTheWayType == 1) {
            if (!refundPrice || refundPrice == "") {
                App.showTips("请输入退款金额");
                return;
            }
        }

        var pageContent = $('#div_refundContainer').closest('.portlet');
        App.blockUI(pageContent, false);

        var postData = {
            OrderID: orderId,
            MallID: $('#MallID').val(),
            RefundPrice: refundPrice == undefined ? 0 : refundPrice,
            RefundReason: $("#refundReason").val() == undefined ? 0 : $("#refundReason").val(),
            PrivilegeIDList: invalidPrivilegeIDList
        };
        $.ajax({
            type: "POST",
            url: "/api/vip/api/OrderRefund/ApplyRefund",
            contentType: 'application/json;charset=UTF-8',
            data: JSON.stringify(postData),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.m != 1) {
                    App.showTips(res.e);
                    return;
                }

                searchData(nowPageIndex);
                App.showTips("申请成功");
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    //查看退单
    var refund_ViewDetail = function (orderID) {
        var url = Menu.$SiteDomain_MP + "a/memberight/refunddetail?mallID=" + $('#MallID').val()+ "&refundNo=&orderID=" + orderID;
        window.open(url);
    }

    //根据购买方式变更退款弹窗标题
    var refund_ChangeTitle = function (buyTheWayType) {
        if (buyTheWayType == 1) {
            $("#div_refund .modal-title").html("付费会员退款");
        }
        else if (buyTheWayType == 2) {
            $("#div_refund .modal-title").html("付费会员权益作废");
        }
    };

    //权益作废-单选
    var onePrivilegeCheck = function (e, id, resourceType, quantity) {
        var checked = $(e).get(0).checked;
        if (checked) {
            invalidPrivilegeIDList.push(id);
            selectView(resourceType, quantity);
        }
        else {
            var index = $.inArray(id, invalidPrivilegeIDList);
            if (index >= 0) {
                invalidPrivilegeIDList.splice(index, 1);
                selectView(resourceType, -quantity);
            }
        }
    };

    //选择的权益数量概览
    var selectView = function (resourceType, quantity) {
        if (resourceType == 1) {
            selectCouponCount = selectCouponCount + quantity;
        } else {
            selectPoint = selectPoint + quantity;
        }

        $("#span_chosenCoupon").html(selectCouponCount);
        $("#span_chosenPoint").html(selectPoint);
    };

    //权益作废-全选
    var allPrivilegeCheck = function (e) {
        var allChecked = $(e).get(0).checked;

        //获取每一行数据中的每个选中框对象
        var inputPrivilegeList = $("#tablePrivilege tbody tr td input[name='inputPrivilege']");
        for (var i = 0; i < inputPrivilegeList.length; i++) {
            var oneChecked = $(inputPrivilegeList[i]).get(0).checked;
            if (oneChecked != allChecked) {
                $(inputPrivilegeList[i]).trigger("click");
            }
        }

    };

    return {
        init: function () {
            handleForm();
            searchData();
            
            // 初始化权限系统
            initPermissionSystem();

            window.searchData = searchData;
        },
        //付费会员退款/权益作废模板
        refundViewTemp: null,
        showLog: function (id) {
            getLog(id);
            $("#divLog").modal('show');
        },
        refundShow: refundShow,
        applyRefund: applyRefund,
        refund_ViewDetail: refund_ViewDetail,
        onePrivilegeCheck: onePrivilegeCheck,
        allPrivilegeCheck: allPrivilegeCheck
    };
}();
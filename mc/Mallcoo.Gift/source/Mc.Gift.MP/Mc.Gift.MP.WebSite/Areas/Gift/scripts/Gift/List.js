var GiftList = function () {

    var pageContent = $('#divList');
    var pageIndex = 1;

    var getList = function (pageindex) {
        pageIndex = pageindex || 1;
        var IsMPGift = $("#IsMPGift").val()
        var postData = {
            pageIndex: pageIndex,
            pageSize: 10,
            jsFunc: "GiftList.getList",
            keyword: $("#Keyword").val() || "",
            mallId: $("#MallID").val(),
            status: $("#Status").val() || null,
            payType: $("#PayType").val(),
            IsSupportExpress: $("#IsSupportExpress").val(),
            CateName:$("#CateName").val(),
            //StartTime: $("#StartTime").val(),
            //EndTime: $("#EndTime").val(),
            sortBy: sortBy,
            sortDirection: sortDirection,
            IsMPGift: IsMPGift,
            giftType: $("#GiftType").val()
        };

        var timeArea = $("#TimeArea").val();
        if (timeArea != null) {
            var timeAreas = timeArea.split('~');
            if (timeAreas.length == 2) {
                postData.StartTime = $.trim(timeAreas[0]);
                postData.EndTime = $.trim(timeAreas[1]);
            }
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Gift/Gift/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var UpdateStatus = function (status, ID,isOnline) {
        // 0冻结 1启用 -1 删除
        var message = status == 1 ? "确认要启用该礼品吗？" : (status == 0 ? "确认要冻结此礼品吗？" : "确认要删除此礼品吗？");
        if (isOnline != 'undefined' && isOnline)
        {
            message = "上架中的商品无法删除，请调整至下架状态或冻结";
            return false;
        }
        if (confirm(message)) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Gift/Gift/UpdateStatus",
                data: { MallID: $("#MallID").val(), ID: ID, status: status },
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips('操作成功');
                        getList(pageIndex);
                    }
                    else {
                        App.showTips(result.message || '操作失败，请重试！');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    var ChangeRank = function (ID, count, Name, type) {
        // 1、权重OrderRank 2、库存 StockCount 3、礼品兑换数量上限/人MaxChangeCount  4、礼品兑换数量上限/次SingleExchangeCount 5、礼品兑换数量上限/日OneDayMaxChangeCount  CurrentCountDiv
        $("#formCoupon div[id$='Div']").hide();
        $("#Name").html(Name);

        $("#ID").val(ID);
        $("#OperateType").val(type);
       
        if (type == 1) {
            $("#OrderRank").val(count);
            $("#OrderRank1Div").show();
            $("#OperateValue").val("OrderRank");
            $("#hxTitle").html("修改权重");
        }
        else if (type == 2) {
            $("#StockCount").val("");
            $("#CurrentCount").html(count);
            $("#CurrentCountDiv").show();

            $("#StockCountDiv").show();
            $("#OperateValue").val("StockCount");
            $("#hxTitle").html("修改库存");
        }
        else if (type == 3) {
            $("#MaxChangeCountDiv").show();
            $("#MaxChangeCount").val(count);
            $("#OperateValue").val("MaxChangeCount");
        }
        else if (type == 4) {
            $("#SingleExchangeCountDiv").show();
            $("#OperateValue").val("SingleExchangeCount");
            $("#SingleExchangeCount").val(count);
        }
        else if (type == 5) {
            $("#OneDayMaxChangeCountDiv").show();
            $("#OperateValue").val("OneDayMaxChangeCount");
            $("#OneDayMaxChangeCount").val(count);
        }
        $('#divShowCoupon').modal('show');
    }

    var ChangeBonus = function (ID,bonus,Name) {
        $("#GiftName").data("id",ID).html(Name);
        $("#CurrentBonus").html(bonus);
        $("#updateBonus").val("");
        $('#divUpdateBonus').modal('show');
    }

    var ChangeStatus = function (ID, status) {
        $("#btnDelete").hide();
        $("#btnNormal").hide();
        $("#btnFreezed").hide();
        if (status != -1) {
            $("#btnDelete").show();
        }
        if (status == 0 || status == -1) {
            $("#btnNormal").show();
        }
        else if (status == 1) {
            $("#btnFreezed").show();
        }
        $("#GID").val(ID);
        $('#divUpdateStatus').modal('show');
    }

    var ChangePayMoney = function (ID, money, Name) {
        $("#GiftMName").data("id", ID).html(Name);
        $("#CurrentMoney").html(money);
        $("#updateMoney").val("");
        $('#divUpdateMoney').modal('show');
    }


    var sortBy = "";
    var sortDirection = "";
    var SortBy = function (target, type) {
        sortDirection = target.className.replace(" sorting_disabled","");
        // 清除其余排序
       // $("#headTitle th[class^='sorting']").removeClass().addClass("sorting");
        // type 1:积分 2：库存 3：权重
        sortBy = type;
        if (sortDirection == "sorting" || sortDirection == "sorting_asc") {
            target.className = "sorting_desc";
            sortDirection = "desc";
        }
        else if (sortDirection == "sorting_desc") {
            target.className = "sorting_asc";
            sortDirection = "asc";
        }
        getList();
    }

    var form = $("#formCoupon");
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);



        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $("#Keyword").keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $("#btnUpdateConfirm").click(function () {
            var gid = $("#ID").val();
            var operateType = $("#OperateType").val();
            var operateVal = $("#OperateValue").val();
            var count = $("#" + operateVal).val();
            // 判断数值为正整数
            if (!/^-?\d+$/.test(count))
            {
                App.showTips('操作失败，请输入整数');
                return false;
            }

            if (operateType == 1 && parseInt(count) < 0) {
                App.showTips('操作失败，权重应该大于等于0');
                return false;
            }

            var message = "确认要修改该礼品信息吗？";
            if (confirm(message)) {
                App.blockUI(pageContent, false);
                $.ajax({
                    url: "/Gift/Gift/UpdateGiftStock",
                    data: { MallID: $("#MallID").val(), ID: gid, operateType: operateType, count: count },
                    type: "POST",
                    success: function (result) {
                        if (result && result.success) {
                            $('#divShowCoupon').modal('hide');
                            getList(pageIndex);
                        }
                        else {
                            App.showTips(result.message);
                        }
                        App.unblockUI(pageContent);
                    },
                    error: function () {
                        App.unblockUI(pageContent);
                        App.showTips('操作失败，请重试！');
                    }
                });
            }
        });

        $("#btnUpdateBonusConfirm").click(function () {
            var gid = $("#GiftName").data("id");
            var bonus = $("#updateBonus").val();
            // 判断数值为正整数
            if (!/^-?\d+$/.test(bonus)) {
                App.showTips('操作失败，请输入整数');
                return false;
            }

            var message = "确认要修改该礼品信息吗？";
            if (confirm(message)) {
                App.blockUI(pageContent, false);
                $.ajax({
                    url: "/Gift/Gift/UpdateGiftBonus",
                    data: { ID: gid, bonus: bonus },
                    type: "POST",
                    success: function (result) {
                        if (result && result.success) {
                            $('#divUpdateBonus').modal('hide');
                            getList(pageIndex);
                        }
                        else {
                            App.showTips(result.message);
                        }
                        App.unblockUI(pageContent);
                    },
                    error: function () {
                        App.unblockUI(pageContent);
                        App.showTips('操作失败，请重试！');
                    }
                });
            }
        });

        $('#TimeArea').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近7天': [moment().add(-7, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近30天': [moment().add(-30, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
            },
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
        });

        $('#TimeArea').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#TimeArea').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        $("#btnUpdateMoneyConfirm").click(function () {
            if ($("#updateMoneyForm").validate().form())
            {
            var gid = $("#GiftMName").data("id");
            var money = $("#updateMoney").val();
            // 判断数值为正数
            
            if ((parseFloat(money) || 0) <= 0 || (parseFloat(money) || 0) > 1000000) {
                App.showTips('操作失败，金额需大于0,且小于1000000!');
                return false;
            }

            var message = "确认要修改该礼品金额吗？";
            if (confirm(message)) {
                
                App.blockUI(pageContent, false);
                $.ajax({
                    url: "/Gift/Gift/UpdateGiftMoney",
                    data: { ID: gid, money: money },
                    type: "POST",
                    success: function (result) {
                        if (result && result.success) {
                            $('#divUpdateMoney').modal('hide');
                            getList(pageIndex);
                        }
                        else {
                            App.showTips(result.message);
                        }
                        App.unblockUI(pageContent);
                    },
                    error: function () {
                        App.unblockUI(pageContent);
                        App.showTips('操作失败，请重试！');
                    }
                });
            }
            }
        });
    }

    var openAddModal = function (tag,type) {
        if (($(tag).data("paytype") == "BonusPayment" && $(tag).data("express") == 0) || type == 0)// 直接打开新增页面
        {
            window.open("/Gift/Gift/Edit?groupid=" + Menu.groupID()+"&mallID=" + $("#MallID").val(), "_taget");
        }
        else {
            $("#messageTips").modal("show");
        }
    }

    var AddGiftInfo = function () {
        $("#messageTips").modal("hide");
        var payType = $("input[name='SelectPayType']:checked").val();
        // 快递方式
        var expressType = $("input[name='ExpressType']:checked").val();
        //location.href = "/Gift/Gift/Edit?groupid=6&mallID=" + $("#MallID").val() + "&payType=" + payType + "&expressType=" + expressType;
        window.open("/Gift/Gift/Edit?groupid=" + Menu.groupID()+"&mallID=" + $("#MallID").val() + "&payType=" + payType + "&expressType=" + expressType, "_taget");
    }

    var handleMoneyForm = function () {
        var moneyForm = $("#updateMoneyForm");
        var error = $('.alert-danger', moneyForm);
        var success = $('.alert-success', moneyForm);
        moneyForm.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-inline', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                updateMoney:
                {
                    required: true,
                    min: 0.01,
                    max: 1000000,
                    isValidatePrice: true
                },
            },

            messages: {
                PayMoney: {
                    min: "金额不能小于0.01",
                    max: "金额不能大于1000000",
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit              
                success.hide();
                error.show();
                App.scrollTo(error, -200);
            },

            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },

            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },

            errorPlacement: function (error, element) {
                error.appendTo(element.closest('.col-md-7'));
            },

            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },

            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        jQuery.validator.addMethod("isValidatePrice", function (value, element) {
            if (value == "" || value == null) {
                return true;
            }
            return App.isPrice(value);
        }, "最多保留两位小数");
    }

    var ExportList = function () {
        var keyword = $("#Keyword").val() || "";
        var mallId = $("#MallID").val();
        var status = $("#Status").val() || null;
        var payType = $("#PayType").val();
        var IsSupportExpress = $("#IsSupportExpress").val();
        var CateName = $("#CateName").val();
        var StartTime = null;
        var StartTime = null;
        var timeArea = $("#TimeArea").val();
        var IsMPGift = $("#IsMPGift").val();
        var giftType= $("#GiftType").val()
        if (timeArea != null) {
            var timeAreas = timeArea.split('~');
            if (timeAreas.length == 2) {
                StartTime = $.trim(timeAreas[0]);
                EndTime = $.trim(timeAreas[1]);
            }
        }
        location.href = "/Gift/Gift/ExportList?keyword=" + keyword + "&mallId=" + mallId + "&status=" + status + "&payType=" + payType + "&IsSupportExpress=" + IsSupportExpress + "&CateName=" + CateName + "&StartTime=" + StartTime + "&EndTime=" + EndTime + "&sortBy=" + sortBy + "&sortDirection=" + sortDirection + "&IsMPGift=" + IsMPGift + "&giftType=" + giftType;
    } 
    var selectAll = function (obj) {
        var checked = $(obj).prop("checked")
        if (checked) {
            $("input[name=selectGift]").prop("checked", true);
        } else {
            $("input[name=selectGift]").prop("checked", false);
        }
    }
    var select = function (obj) {
        var checked = $(obj).prop("checked")
        if (!checked) {
            $("input[name=giftNameAll]").prop("checked", false);
        } else {
            $("input[name=selectGift]").each(function () {
                if (!$(this).prop("checked")) {
                    checked = false
                }
            });
        }
        if (checked) {
            $("input[name=giftNameAll]").prop("checked", true);
        } else {
            $("input[name=giftNameAll]").prop("checked", false);
        }
    }
    var batchUpdateStatus = function (status) {
        if (status == 1) {
            message = '确认要启用当前选中礼品吗?'

        } else if (status == 0) {
            message = '确认要冻结当前选中礼品吗?'
        }

        if (!message) {
            ElMessage.error('参数异常')
            return
        }
        var gifts = [];
        $("input[name=selectGift]").each(function () {
            if ($(this).prop("checked")) {
                gifts.push({ ID: $(this).val(), Name: $(this).data("name")})
            }
        });
        if (gifts.length <= 0) {
            App.showTips('请选择批量操作的礼品！');
            return
        }

        if (confirm(message)) {
            App.blockUI(pageContent, false);
            $.ajax({
                type: "POST",
                data: { MallID: Menu.mallID, Gifts: JSON.stringify(gifts), status: status },
                url: "/Gift/Gift/BatchUpdateStatus",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('操作成功');
                        getList();
                    }
                    else {
                        App.showTips(res.message || "网络异常请稍后重试", 3000, function () {
                            getList();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    return {
        init: function () {
            handleForm();
            handleMoneyForm();
            getList();
        },
        UpdateStatus: UpdateStatus,
        getList: getList,
        ChangeRank: ChangeRank,
        ChangeStatus: ChangeStatus,
        SortBy: SortBy,
        ChangeBonus: ChangeBonus,
        openAddModal: openAddModal,
        AddGiftInfo: AddGiftInfo,
        ChangePayMoney: ChangePayMoney,
        ExportList: ExportList,
        selectAll: selectAll,
        select: select,
        batchUpdateStatus: batchUpdateStatus
    };
}();
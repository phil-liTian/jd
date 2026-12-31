var List = function () {
    var temporaryCardno = 0;
    var form = $('#formRank');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        if (App.getQueryStringByName('cardno') != "" && temporaryCardno == 0) {
            $("#CardNo").val(App.getQueryStringByName('cardno'));
            temporaryCardno = 1;
        }

        var rqData = "cardNo=" + $('#CardNo').val().trim();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&tradeStartTime=" + $('#TradeStartTime').val();
        rqData += "&tradeEndTime=" + $('#TradeEndTime').val();
        rqData += "&returnBonusStartTime=" + $('#ReturnBonusStartTime').val();
        rqData += "&returnBonusEndTime=" + $('#ReturnBonusEndTime').val();
        rqData += "&tradeSerialNo=" + $('#TradeSerialNo').val().trim();
        rqData += "&shopName=" + $('#ShopName').val().trim();
        rqData += "&mallid=" + $('#MallID').val();
        rqData += "&bonusNeedDifference=" + $('#IsBonusNeedDifference').val();
        rqData += "&bonusSyncState=" + $('#BonusSyncState').val();
        rqData += "&status=" + $('#Status').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Bonus/ReturnBonusHistoryListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    }

    //导出
    var showExport = function () {
        var rqData = "cardNo=" + $('#CardNo').val();
        rqData += "&mobile=" + encodeURIComponent(encodeURIComponent($('#Mobile').val().trim()));
        rqData += "&tradeStartTime=" + $('#TradeStartTime').val();
        rqData += "&tradeEndTime=" + $('#TradeEndTime').val();
        rqData += "&returnBonusStartTime=" + $('#ReturnBonusStartTime').val();
        rqData += "&returnBonusEndTime=" + $('#ReturnBonusEndTime').val();
        rqData += "&tradeSerialNo=" + $('#TradeSerialNo').val();
        rqData += "&shopName=" + $('#ShopName').val();
        rqData += "&mallid=" + $('#MallID').val();
        rqData += "&bonusNeedDifference=" + $('#IsBonusNeedDifference').val();
        rqData += "&bonusSyncState=" + $('#BonusSyncState').val();
        rqData += "&status=" + $('#Status').val();
        rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            //data: rqData,
            url: "/Bonus/ExportReturnBonusHistoryByCondition?" + rqData,
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }

    var differenceSave = function (CID,UserID,ReturnAmount, ComsumeBonus, RealBonus, BonusDifference) {
        $("#ReturnAmount").text(ReturnAmount+" 元");
        $("#ComsumeBonus").text(ComsumeBonus + " 积分");
        $("#RealBonus").text(RealBonus + " 积分");
        $("#BonusDifference").text(BonusDifference + " 积分");

        $("#divShowRank").modal('show');

        $("#btnPostRank").unbind().bind("click", function () {
            //var returnAmount = $("#ReturnAmount").val() == undefined || $("#ReturnAmount").val() == "" ? 0 : $("#ReturnAmount").val();
            var returnAmountDifference = $("#ReturnAmountDifference").val() == undefined || $("#ReturnAmountDifference").val() == "" ? 0 : $("#ReturnAmountDifference").val();
            if (form.validate().form()) {
                var pageContent = $('#form');
                App.blockUI(pageContent, false);

                var rqData = "mallID=" + $("#MallID").val();
                rqData += "&cid=" + CID;
                //rqData += "&uid=" + UserID;
                //rqData += "&returnAmount=" + returnAmount;
                rqData += "&returnAmountDifference=" + returnAmountDifference;

                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/Bonus/ReturnBonusDifference?groupID=" + App.getQueryStringByName('groupID'),
                    success: function (res) {
                        App.unblockUI(pageContent);

                        if (res != null && res != "") {
                            if (res.success) {
                                $('#modal_tip_body').html('处理成功！');
                                $('#modal_tip').modal('show');
                                setTimeout(function () {
                                    $('#modal_tip').modal('hide');
                                    window.location.reload();
                                }, 2000);
                            }
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);

                        $('#modal_tip_body').html('操作失败，请重试!');
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                            window.location.reload();
                        }, 3000);
                    }
                });
            }
        });
    }

    jQuery.validator.addMethod("IsIntGtZero", function (value, element) {
        value = parseFloat(value);
        return this.optional(element) || value > 0;
    }, "请输入合法数字");

    var handleForm = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {

            },

            messages: {

            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                .closest('.form-group').removeClass('has-error'); // set error class to the control group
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

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        $('#btnSearch').click(function () {
            searchData();
        });

        $('#exportexcel').click(function () {
            $("#divExportTipsForm").modal('show');
        });
        $('#btnExportOK').click(function () {
            showExport();
        });
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });
        $("#ReturnAmountDifference").rules("add", { required: true, IsIntGtZero: true, messages: { required: "请输入金额", IsIntGtZero: "金额必须大于0" } });
    }

    return {
        init: function () {
            handleForm();
            searchData();
            window.searchData = searchData;
            window.showExport = showExport;
            window.differenceSave = differenceSave;
        }
    };
}();
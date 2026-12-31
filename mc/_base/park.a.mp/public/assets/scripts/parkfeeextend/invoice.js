var Invoice = function () {
    var dateTime = function () {
        $('#get').daterangepicker({
            "autoUpdateInput": false,
            //"startDate": moment().subtract('days', 3).startOf('day'),
            //"endDate": moment(),
            "opens": 'left',
            "ranges": {
                '今日': [moment().startOf('day'), moment()],
                '昨日': [moment().subtract('days', 1).startOf('day'), moment().subtract('days', 1).endOf('day')],
                '最近7日': [moment().subtract('days', 6), moment()],
                '最近30日': [moment().subtract('days', 29), moment()]
            },
            "linkedCalendars": false,
            "autoApply": false,
            "locale": {
                "applyLabel": '确定',
                "cancelLabel": '取消',
                "customRangeLabel": "自定义",
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
        }, function (start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
        });
        $('#get').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#get').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        $('#apply').daterangepicker({
            "autoUpdateInput": false,
            //"startDate": moment().subtract('days', 3).startOf('day'),
            //"endDate": moment(),
            "opens": 'left',
            "ranges": {
                '今日': [moment().startOf('day'), moment()],
                '昨日': [moment().subtract('days', 1).startOf('day'), moment().subtract('days', 1).endOf('day')],
                '最近7日': [moment().subtract('days', 6), moment()],
                '最近30日': [moment().subtract('days', 29), moment()]
            },
            "linkedCalendars": false,
            "autoApply": false,
            "locale": {
                "applyLabel": '确定',
                "cancelLabel": '取消',
                "customRangeLabel": "自定义",
                "separator": "~",
                "format": "YYYY-MM-DD",
            },
        }, function (start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD') + ' 至 ' + end.format('YYYY-MM-DD'));
        });
        $('#apply').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#apply').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }

    var form = $('#formVerify');

    ////订单导出
    //var orderExport = function () {
    //    //查询的参数
    //    var params = "?mallId=" + $("#MallID").val() + "&startTime=" + $("#StartTime").val() + "&endTime=" + $("#EndTime").val()
    //                 + "&isGetInvoice=" + $("#IsGetInvoice").find("option:selected").val()
    //                 + "&keyword=" + $("#Keyword").val()
    //                 + "&PlateNo=" + $("#PlateNo").val();
    //    window.location.href = "/Park/InvoiceverifyOrderExport" + params;
    //}

    //优惠券列表
    var getInvoiceList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallID").val(),
            applyStartTime: $("#apply").val().split('~')[0],
            applyEndTime: $("#apply").val().split('~')[1],
            getStartTime: $("#get").val().split('~')[0],
            getEndTime: $("#get").val().split('~')[1],
            isGetInvoice: $("#IsGetInvoice").val(),
            keyword: $("#Keyword").val(),
            jsFunc: "Invoice.getInvoiceList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };


        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/InvoiceListView"),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res && res.e == 'success') {
                    const mockData = {
                        parkFeeInvoiceList: res.d.ParkFeeInvoiceList,
                        totalCount: res.d.TotalCount,
                    };

                    // 表格模板
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'list-template',
                        data: mockData,
                    });

                    // 表格分页
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: mockData.totalCount,
                        className: "pagination",
                        ajaxProviderFormat: "Invoice.getInvoiceList({0})"
                    });


                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn('', '', '1');
            },
            error: function (res) {
            }
        });
    }

    //普通验证
    var spDoVerify = function (vcode) {
        postData = {
            mallID: $("#mallID").val(),
            vcode: vcode
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/SPDoInvoiceVerify"),
            success: function (res) {
                if (res && res.e == 'success') {
                    if (res.e == 'success') {
                        showSuccessInfo(res);
                    } else {
                        App.showTips(res.e, 2500);
                    }

                    getInvoiceList();
                }
            },
            error: function (res) {
                App.showTips("发放失败，请重试!", 2500);
            }
        });
    }

    //验证
    var doVerify = function () {
        if (form.validate().form()) {

            postData = {
                mallID: $("#mallID").val(),
                vcode: $("#VCode").val()
            };

            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/DoInvoiceVerify"),
                success: function (res) {
                    if (res && res.e == 'success') {
                        if (res.e == 'success') {
                            showSuccessInfo(res);
                        } else {
                            App.showTips(res.err, 2500);
                        }
                    }
                },
                error: function (res) {
                    App.showTips("验证失败，请重试!", 2500);
                }
            });
        }
    }

    //验证成功后弹出
    var showSuccessInfo = function (res) {
        var invoice = res.d.Invoice;
        var msg = "<p>发放成功！</p>";

        msg += "<p>发票编号：" + invoice.VCode + "</p>";
        msg += "<p>发票金额：" + parseFloat(invoice.Price / 100).toFixed(2) + "元</p>";
        msg += "<p>会员卡号：" + invoice.ApplicantCardNo + "</p>";
        msg += "<p>会员手机号：" + invoice.ApplicantMobile + "</p>";
        //msg += "<p>申领时间：" + invoice.CreateTime + "</p>";

        $("#divMsg").html(msg);
        $('#divConfirm').modal('show');
    }

    var handleEdit = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                VCode: {
                    required: true,
                    digits: true
                }
            },
            messages: {
                VCode: {
                    required: "请输入验证码",
                    digits: "请输入数字"
                }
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

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });
        //$("#iorderExport").click(function () {
        //    orderExport();
        //});

        $('#btnRefresh').click(function () {
            getInvoiceList();
        });

        $('#btnExport').click(function () {
            var rqData = "mallID=" + $("#mallID").val();
            console.log('$("#StartTime-apply").val():', $("#StartTime-apply").val(), typeof $("#StartTime-apply").val())
            rqData += "&applyStartTime=" + ($("#StartTime-apply").val() || '');
            rqData += "&applyEndTime=" + ($("#EndTime-apply").val() || '');
            rqData += "&getStartTime=" + ($("#StartTime-get").val() || '');
            rqData += "&getEndTime=" + ($("#EndTime-get").val() || '');
            rqData += "&isGetInvoice=" + $("#IsGetInvoice").val();
            rqData += "&keyword=" + $.trim($("#Keyword").val());
            
            // location.href = mpGlobalUtils.createRequestPath("/ParkFeeExtend/InvoiceExport?" + rqData);

            // TODO: 导出数据
            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/ParkFeeExtend/InvoiceExport"),
                xhrFields: { responseType: 'blob' },
                success: function (res) {
                    // var blob = new Blob([res], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
                    var blob = res;
                    var link = document.createElement('a');
                    var url = URL.createObjectURL(blob);
                    link.href = url;
                    link.download = '发票.xlsx';
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                    URL.revokeObjectURL(url);
                },
                error: function (res) {}
            });
        });

        $('#btnSearch').click(function () {
            getInvoiceList();
        });

        //验证相关
        $('#VCode').focus();

        $('#divVerify').click(function () {
            $('#VCode').focus();
        });

        $('#VCode').keypress(function (e) {
            if (e.which == 13) {
                doVerify();
            }
        });

        $('#btnSave').click(function () {
            doVerify();
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
    }

    return {
        init: function () {
            handleEdit();
            getInvoiceList();
            dateTime();
        },
        showSuccessInfo: showSuccessInfo,
        getInvoiceList: getInvoiceList,
        spDoVerify: spDoVerify,
    };
}();
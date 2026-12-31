var List = function () {

    var pageContent = $('#divList');
    var formExchangeRule = $('#formExchangeRule');
    var fromExchangeLimit = $('#formExchangeLimit');
    //列表
    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            mallId: $("#mallID").val(),
            startTime: $("#startTime").val(),
            endTime: $("#endTime").val(),
            //sortBy: sortBy,
            //sortDirection: sortDirection
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: true,
            url: "/PointExchange/ExchangeRecordListView",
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
    //handle
    var handleForm = function () {

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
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

        $('#btnSaveExchangeRule').click(function () {
            saveExchangeRule();
        });

        var errorExchangeRule = $('.alert-danger', formExchangeRule);
        var successExchangeRule = $('.alert-success', formExchangeRule);
        formExchangeRule.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Description: {
                    maxlength: 500,
                },
            },

            messages: {
                Description: {
                    maxlength: "兑换规则超过500字",
                },
            },
            invalidHandler: function (event, validator) { //display error alert on form submit
                successExchangeRule.hide();
                errorExchangeRule.show();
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
                successExchangeRule.show();
                errorExchangeRule.hide();
            }
        });
    }

    var sortBy = "";
    var sortDirection = "";
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");

        if (preSortDirection.indexOf("desc") > 0) {
            $(elem).attr("class", "sorting_asc");
            sortDirection = "asc";
        } else {
            $(elem).attr("class", "sorting_desc");
            sortDirection = "desc";
        }
        sortBy = name;

        getList();
    }

    //导出
    var exportExchangeRecordData = function () {

        //var postData = form.serializeObject();
        ////var postData = {
        ////    mallID: $("#MallID").val(),
        ////    shopID: $("#ShopID").val(),
        ////    itemName: $("#ProductName").val(),
        ////    productLPrice: $("#ProductLPrice").val(),
        ////    productHPrice: $("#ProductHPrice").val(),
        ////    startTime: $("#StartTime").val(),
        ////    endTime: $("#EndTime").val(),
        ////    status: $("#Status").val(),
        ////    payType: $("#PayType").val(),
        ////    orderNo: $("#OrderNo").val(),
        ////    keyword: $("#Keyword").val(),
        ////};

        //$.ajax({
        //    type: "POST",
        //    data: postData,
        //    url: "/MP/Account/ExportAccountFinalData",
        //    success: function (res) {
        //        if (res != null && res != "") {
        //            App.showTips("已经开始下载，任务ID为：" + res.taskID + "，请去下载中心查看详情", 2500);
        //        } else {
        //            App.showTips("下载失败，请重试", 2500);
        //        }
        //    },
        //    error: function (res) {
        //    }
        //});

        //var rqData = "";
        //rqData += "&mallID=" + $("#MallID").val(),
        //rqData += "&shopID=" + $("#ShopID").val(),
        //rqData += "&productname=" + $("#ProductName").val(),
        //rqData += "&productLPrice=" + $("#ProductLPrice").val(),
        //rqData += "&productHPrice=" + $("#ProductHPrice").val(),
        //rqData += "&startTime=" + $("#StartTime").val(),
        //rqData += "&endTime=" + $("#EndTime").val(),
        //rqData += "&status=" + $("#Status").val(),
        //rqData += "&payType=" + $("#PayType").val(),
        //rqData += "&orderNo=" + $("#OrderNo").val(),
        //rqData += "&keyword=" + $('#Keyword').val(),
        //rqData += "&" + Math.random();
        //debugger;
        var rqData = "";
        var formJson = $('#formSearch').serializeObject();
        $.each(formJson, function (i, v) {
            rqData += i + "=" + v + "&";
        });
        rqData += Math.random();
        location.href = "/PointExchange/ExportExchangeRecordData?" + rqData;
    }
    //弹出规则设置
    var showExchangeRule = function () {
        $('#divExchangeRule').modal("show");
        $('#description').val("");
        searchExchangeRule();
    }
    var searchExchangeRule = function (mallID) {
        var getData = { mallID: $('#mallID').val() }
        $.ajax({
            type: "GET",
            data: getData,
            async: true,
            url: "/PointExchange/SearchExchangeRule",
            success: function (res) {
                if (res.data != null) {
                    $('#description').val(res.data.Description);
                }
                else { }
                formExchangeRule.validate().form();
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    //保存积分兑换规则
    var saveExchangeRule = function () {
        if (formExchangeRule.validate().form()) {
            var postData = {
                mallID: $('#mallID').val(),
                desc: $('#description').val(),
            };
            $.ajax({
                type: "POST",
                data: postData,
                async: true,
                url: "/PointExchange/SaveExchangeRule",
                success: function (res) {
                    if (res.success) {
                        $('#divExchangeRule').modal("hide");
                        App.showTips("保存成功", 1500, function () {
                        });
                    }
                    else {
                        App.showTips(res.err || '操作失败');
                    }
                },
                error: function (res) {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    //显示积分兑换限制
    var showExchangeLimit = function () {
        $('#divExchangeLimit').modal("show");
    }
    //保存积分兑换限制
    var saveExchangeLimit = function () {
        //formExchangeLimit;
        var $exchangelimit = $('#exchangelimit');
        exchangelimit.max = Number($exchangelimit.val());
        var _num = exchangelimit.max;
        if (_num < 1 || _num % 1 !== 0) {
            msg = '请输入正确的积分限制数！';
            App.showTips(msg, 1500);
            return false;
        }
        var postData = {
            mallID: $('#mallID').val(),
            configValue: JSON.stringify(exchangelimit),
        };
        $.ajax({
            type: "POST",
            data: postData,
            async: true,
            url: "/PointExchange/SaveExchangeLimit",
            success: function (res) {
                if (res.success) {
                    $('#divExchangeLimit').modal("hide");
                    App.showTips("保存成功", 1500, function () {
                    });
                }
                else {
                    App.showTips(res.err || '操作失败');
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }

    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        exportExchangeRecordData: exportExchangeRecordData,
        showExchangeRule: showExchangeRule,
        saveExchangeRule: saveExchangeRule,
        searchExchangeRule: searchExchangeRule,
        showExchangeLimit: showExchangeLimit,
        saveExchangeLimit: saveExchangeLimit,
    };
}();
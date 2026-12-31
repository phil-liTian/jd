var SalesDataV2List = function () {

    var pageContent = $('#divList');

    var sortBy = "";
    var getList = function (pageIndex) {


        var startTime = $("#StartTime").val();
        var endTime = $("#EndTime").val();
        if (!startTime || !endTime) {
            App.showTips('时间条件不能为空');
            return false;
        }
        var publishStartDate = new Date(startTime);
        var publishEndDate = new Date(endTime);
        var c = (publishEndDate - publishStartDate) / 1000 / 3600 / 24;
        if (c >7) {
            App.showTips('只能查看7天内数据');
            return false;
        }
    

        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "SalesDataV2List.getList",
            mallId: $("#MallID").val(),
            reportStatus: $("#ReportStatus").val(),
            startTime: startTime,
            endTime: endTime,
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesDataV2/ListView",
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

    var deleteSalesData = function (shopId,incomeDate) {
        if (confirm("将删除所选商户当天所有销售数据，是否继续？")) {
            App.blockUI(pageContent, false);
            $.ajax({
                url: "/Sales/SalesData/Delete",
                data: { mallId:$("#MallID").val(),shopId: shopId, incomeDate: incomeDate },
                type: "POST",
                success: function (result) {
                    App.unblockUI(pageContent);
                    if (result && result.success) {
                        App.showTips('删除成功,请联系商户重新上传');
                        getList();
                    }
                    else {
                        App.showTips('操作失败，请重试！');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        };
    };

    //导出
    var showExport = function () {

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&startTime=" + $('#StartTime').val();
        rqData += "&endTime=" + $('#EndTime').val();
        rqData += "&reportStatus=" + $('#ReportStatus').val();
        rqData += "&" + Math.random();

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            url: "/Sales/SalesDataV2/ExportSalesDataV2List?" + rqData,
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

    var handleForm = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });


        $("#ShopID").select2({
            placeholder: "请选择商户",
            minimumInputLength: 1,
            allowClear:true,
            ajax: {
                type: "POST",
                url: "/Service/GetShopList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        mallid: $("#MallID").val(),
                        name: term,
                        limit: 10,
                        isNormal: false
                    };
                },
                results: function (data, page) {
                    return {
                        results: data.shops
                    };
                }
            },
            id: function (obj) {
                return obj.ID;
            },
            formatResult: function (shop) {
                var folder, markup;
                folder = "mc";
                markup = "<table class='movie-result'><tr><td valign='top'><h5 style='margin-left:5px;'>"  + shop.Name + "</h5></td></tr></table>";
                return markup;
            },
            formatSelection: function (shop) {
                $('#ShopName').val(shop.Name);
                return shop.Name;
            },
            dropdownCssClass: "bigdrop",
            escapeMarkup: function (m) {
                return m;
            }
        });

        $('#reportTime').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '过去7天': [moment().add(-7, 'days').format('YYYY-MM-DD'),moment().format('YYYY-MM-DD')],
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
            "startDate": moment().subtract(7, "days").format("YYYY-MM-DD"),
            "endDate": moment().format('YYYY-MM-DD')
        }, function (start, end, label) {
            $("#StartTime").val(start.format('YYYY-MM-DD'));
            $("#EndTime").val(end.format('YYYY-MM-DD'));

        }

        );
        $("#reportTime").val(moment().subtract(7, "days").format("YYYY-MM-DD") + "~" + moment().format('YYYY-MM-DD'));

        $('#reportTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + ' ~ ' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#reportTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
            $("#StartTime").val("");
            $("#EndTime").val("");
        });

    }

    return {
        init: function () {
            getList();
            handleForm();
        },
        getList: getList,
        deleteSalesData: deleteSalesData,
        showExport: showExport
    };
}();
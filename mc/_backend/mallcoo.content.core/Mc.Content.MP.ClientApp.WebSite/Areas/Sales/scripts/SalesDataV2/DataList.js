var SalesDataV2DataList = function () {

    var pageContent = $('#divList');

    var sortBy = "";
    var getList = function (pageIndex) {


        var startTime = $("#StartTime").val();
        var endTime = $("#EndTime").val();
        var publishStartDate = new Date(startTime);
        var publishEndDate = new Date(endTime);
        if ($("#EndTime").val() > moment().format('YYYY-MM-DD') || $("#StartTime").val() > moment().format('YYYY-MM-DD'))
        {
            App.showTips('上报时间不得大于当前日期');
            return false;
        }
        //var c = publishStartDate.dateDiff('m', publishEndDate);
        //if (c >= 1) {
        //    App.showTips('只能查看1个月的销售数据；');
        //    return false;
        //}
        var publishStartDate = new Date(startTime);
        var publishEndDate = new Date(endTime);
        var c = (publishEndDate - publishStartDate) / 1000 / 3600 / 24;
        if (c > 31) {
            App.showTips('只能查看31天内数据');
            return false;
        }

        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "SalesDataV2DataList.getList",
            mallId: $("#MallID").val(),
            shopID: $("#ShopID").val(),
            shopGroupID: $("#ShopGroupID").val(),
            startTime: startTime,
            endTime: endTime,
        }

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Sales/SalesDataV2/DataListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                
                if ($('.nav-tabs li.active').find("a").data("id") == 1) {
                    $(".byDate").show();
                    $(".byStatus").hide();

                } else if ($('.nav-tabs li.active').find("a").data("id") == 2) {
                    $(".byDate").hide();
                    $(".byStatus").show();
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

    };


    //导出
    var showExport = function () {

        var rqData = "mallID=" + $('#MallID').val();
        rqData += "&startTime=" + $('#StartTime').val();
        rqData += "&endTime=" + $('#EndTime').val();
        rqData += "&shopID=" + $('#ShopID').val();
        rqData += "&shopGroupID=" + $('#ShopGroupID').val();
        rqData += "&type=" + $('.nav-tabs li.active').find("a").data("id");
        rqData += "&" + Math.random();

        var pageContent = $('#divList').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "GET",
            url: "/Sales/SalesDataV2/ExportSalesDataV2DataList?" + rqData,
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

        $('.nav-tabs a').click(function (e) {
            e.preventDefault();
            if ($(this).data("id") == 1) {
                $(".byDate").show();
                $(".byStatus").hide();

            } else if ($(this).data("id") == 2) {
                $(".byDate").hide();
                $(".byStatus").show();
            }
            $(this).tab('show');
        });

        $("#ShopID").select2({
            placeholder: "请选择商户",
            minimumInputLength: 1,
            allowClear: true,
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
                markup = "<table class='movie-result'><tr><td valign='top'><h5 style='margin-left:5px;'>" + shop.Name + "</h5></td></tr></table>";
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

    }

    return {
        init: function () {
            getList();
            handleForm();
        },
        getList: getList,
        showExport: showExport
    };
}();
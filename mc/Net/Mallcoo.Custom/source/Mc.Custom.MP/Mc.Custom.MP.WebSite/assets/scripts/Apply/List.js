var ApplyList = function () {
    //获取分页列表
    var getIconList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var aid = App.getQueryStringByName('activityid');
        var postData = {
            mallId: $("#mallID").val(),
            startTime: $("#ApplyTimeStart").val(),
            endTime: $("#ApplyTimeEnd").val(),
            userid: $("#userid").val(),
            activityid: aid,
            mobile: $("#mobile").val(),
            jsFunc: "ApplyList.getIconList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Apply/ListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                    handleFancybox();

                } else {
                    $('#divList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

            }
        });
    }

    var Initial = function () {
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
            getIconList();
        });

        $('#exportexcel').click(function () {
            showExport();
        })

      
    }

    //导出
    var showExport = function () {

        var rqData = "mallId=" + $('#mallID').val();
        rqData += "&startTime=" + $('#ApplyTimeStart').val();
        rqData += "&endTime=" + $('#ApplyTimeEnd').val();
        rqData += "&userid=" + $('#userid').val();
        rqData += "&mobile=" + $("#mobile").val();
        rqData += "&" + Math.random();

        location.href = "/Apply/ExportMallApplyByCondition?" + rqData;

        //var pageContent = $('#divList').closest('.portlet');
        //App.blockUI(pageContent, false);

        //$.ajax({
        //    type: "GET",
        //    //data: rqData,
        //    url: "/Mall/ExportMallQAByCondition?" + rqData,
        //    timeout: 2000,
        //    success: function (res) {
        //        App.unblockUI(pageContent);
        //        $("#divMsg").html(res.mess);
        //        $("#divTipsForm").modal('show');
        //    },
        //    complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
        //        if (status == 'timeout') {//超时,status还有success,error等值的情况
        //            App.unblockUI(pageContent);
        //            $("#divMsg").html("请等待一段时间后去下载中心下载");
        //            $("#divTipsForm").modal('show');
        //        }
        //    },
        //    error: function (res) {
        //        //alert("发生错误，导出失败！");
        //    }
        //});

    }


    // Handles Image Preview using jQuery Fancybox plugin
    var handleFancybox = function () {
        if (!jQuery.fancybox) {
            return;
        }

        if (jQuery(".fancybox-button").size() > 0) {
            jQuery(".fancybox-button").fancybox({
                groupAttr: 'data-rel',
                prevEffect: 'none',
                nextEffect: 'none',
                closeBtn: true,
                helpers: {
                    title: {
                        type: 'inside'
                    }
                }
            });
        }
    }


    return {
        init: function () {
            getIconList();
            Initial();
            handleFancybox(); // handle fancy box

        },
        getIconList: getIconList,
    };

}();
var List = function () {
    //获取分页列表
    var getPackageList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallId: $("#mallID").val(),
            status: $("#Status").val(),
            name: $("#Name").val(),
            jsFunc: "List.getPackageList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        var effectiveTime = $('#EffectiveTime').val()
        if (effectiveTime) {
            var times = effectiveTime.split("~")
            postData.begin = $.trim(times[0]) + " 00:00:00"
            postData.end = $.trim(times[1]) + " 23:59:59"
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/CouponPackage/ListView?groupID=" + App.getQueryStringByName('groupID'),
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
        $('#EffectiveTime').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().add(-1, 'days').format('YYYY-MM-DD')],
                '上周': [moment().add(-6, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '近30天': [moment().add(-30, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '当月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()],
            },
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD"
            },
        });

        $('#EffectiveTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD') + '~' + picker.endDate.format('YYYY-MM-DD'));
        });

        $('#EffectiveTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        $('#EffectiveTime').val('');

        $('#btnSearch').click(function () {
            getPackageList();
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

    var changeStatus = function (id, status) {
        var msg = status == 0 ? "确认需下线该礼包吗?" : "确认需删除该礼包吗?";
        if (status == 1 || confirm(msg)) {
            $.ajax({
                url: "/CouponPackage/ChangeStatus",
                type: "POST",
                data: { ID: id, Status: status,mallID:$('#mallID').val()},
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1000, function () {
                            getPackageList();
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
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
            getPackageList();
            Initial();
            handleFancybox(); // handle fancy box

        },
        getPackageList: getPackageList,
        ChangeStatus: changeStatus
    };

}();
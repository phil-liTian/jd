var RecordList = function () {
    var loading = false;

    /* 查询列表 */
    var getlist = function (pageIndex) {
        if (loading) {
            $("#divMsg3").html("数据加载中，请稍后再点击查询");
            $('#divMsgShow').modal('show');
            return;
        }

        var postData = getSearchData(pageIndex);
        if (postData == null) {
            return;
        }

        loading = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/catcoupon/CatCoupon/RecordListView",
            success: function (res) {
                loading = false;
                App.unblockUI(pageContent);
                if (res && res.Code == 1 && res.Data) {
                    var container = document.getElementById('divListView');
                    var template = document.getElementById('record-listview-template').innerHTML;
                    container.innerHTML = nunjucks.renderString(template, res.Data);

                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: (pageIndex == null) ? 1 : pageIndex,
                        pageSize: App.PageSize,
                        totalPageCount: res.Data.TotalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.getlist({0})"
                    });
                    $('.cvr-tooltip').tooltip();
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                loading = false;
                App.unblockUI(pageContent);
                //alert("获取列表失败");
            }
        });
    };

    //获取搜索条件
    var getSearchData = function (pageIndex) {
        var selDateTime = $("#txt_date").val();
        var dateArr = selDateTime.split('至');
        var postData = {
            mallId: Menu.mallID,
            cvrNo: $("#txt_cvrNo").val(),
            verType: $("#sel_verType").val(),
            verficationName: $("#txt_verficationName").val(),
            sendName: $("#txt_sendName").val(),
            phone: $("#txt_phone").val(),
            userCard: $("#txt_userCard").val(),
            sendType: $("#sel_sendType").val(),
            sendResult: $("#sel_sendResult").val(),
            jsFunc: "RecordList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize,

        }
        if (dateArr.length == 2) {
            postData.startTime = dateArr[0];
            postData.endTime = dateArr[1];
        }
        else {
            //1. 只有当输入会员卡号时才可以不填发券时间，否则发券时间必填
            if (postData.userCard == "") {
                $("#divMsg3").html("请选择发券时间");
                $('#divMsgShow').modal('show');
                return null;
            }
        }
        //2. 发券时间最大间隔不能超过1年
        if (postData.startTime && postData.endTime && postData.userCard == "") {
            const startTime = new Date(postData.startTime);
            const endTime = new Date(postData.endTime);
            // 用 setFullYear 判断是否超过一年
            startTime.setFullYear(startTime.getFullYear() + 1);
            if (endTime > startTime) {
                $("#divMsg3").html("发券时间最大间隔不能超过1年");
                $('#divMsgShow').modal('show');
                return null;
            }
        }

        return postData;
    };

    /*  初始  */
    var handForm = function () {
        var initStartDate = new Date().dateAdd("d", -6);
        var initEndDate = new Date().dateAdd("d", 1);
        $('#txt_date').daterangepicker({
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": " 至 ",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD"
            },
            "startDate": initStartDate,
            "endDate": initEndDate
        }, function (start, end, label) {
            $("#txt_date").val(start.format('YYYY/MM/DD HH:mm:ss') + ' 至 ' + start.format('YYYY/MM/DD HH:mm:ss'));
        }).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' 至 ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        /* 点击查询按钮 */
        $("#btnSearch").click(function () {
            getlist(1);
        });
        getlist(1);

        $("#btnOfflineExport").click(function () {
            recordListExport();
        });
    }

    /* 导出 */
    var recordListExport = function () {
        if (loading) {
            $("#divMsg3").html("数据加载中，请稍后再点击导出");
            $('#divMsgShow').modal('show');
            return;
        }

        var postData = getSearchData(1);
        if (postData == null) {
            return;
        }

        loading = true;
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: "/api/catcoupon/CatCoupon/RecordListExport",
            success: function (res) {
                loading = false;
                App.unblockUI(pageContent);
                if (res && res.Code == 1) {
                    $("#divMsg2").html(res.Message);
                    $('#divShow').modal('show');
                } else {
                    $("#divMsg2").html(res.Message);
                    $('#divShow').modal('show');
                }
            },
            error: function (a, b, c) {
                loading = false;
                App.unblockUI(pageContent);
            }
        });
    }

    return {
        init: function () {
            handForm();
        },
        getlist: getlist
    }
}();
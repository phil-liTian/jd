var List = function () {

    /* 查询列表 */
    var getlist = function (pageIndex) {
        pageIndex = pageIndex == null ? 1 : pageIndex;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var selDateTime = $("#txt_ChangeTime").val();
        var dateArr = selDateTime.split('~');
        var postData = {};
        postData.mallId = $("#mallID").val();
        postData.jsFunc = "List.getlist";
        postData.param = {};
        postData.param.Name = $("#txt_Name").val();
        postData.param.VCode = $("#txt_VCode").val();
        postData.param.ChangType = $("#sel_ChangeType").val();
        if (dateArr.length == 2) {
            postData.param.StartTime = dateArr[0];
            postData.param.EndTime = dateArr[1];
        }
        postData.param.PageIndex = pageIndex;
        postData.param.PageSize = App.PageSize;

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Cancellation/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                //alert("获取列表失败");
            }
        });
    }

    //初始化方法
    var handForm = function () {
        
        $('#txt_ChangeTime').daterangepicker({
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "separator": " ~ ",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD"
            },
            //dateLimit: {
            //    days: 29
            //}
        }).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $("#btnSearch").click(function () {
            getlist(1);
        });

        getlist(1);
    }

    return {
        init: function () {
            handForm();            
        },
        getlist: getlist
    }
}();
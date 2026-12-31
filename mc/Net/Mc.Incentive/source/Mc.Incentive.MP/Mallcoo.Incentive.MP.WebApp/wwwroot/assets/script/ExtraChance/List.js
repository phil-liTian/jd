var List = function () {
    /* 额外参与机会列表 */
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = getSearchData(pageIndex);
        var postUrl = "/ExtraChance/ListView";
        if (postData.GroupID > 0){
            postUrl = "/Group/ExtraChance/ListView";
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: postUrl,
            success: function (res) {
                App.unblockUI(pageContent);
                $('#divList').html(res);
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }

    //获取列表搜索条件
    var getSearchData = function (pageIndex) {
        var postData = {
            GroupID: $("#MGroupID").val(),
            MallID: $("#MallID").val(),
            IBRID: $("#txt_IBRID").val(),
            Channel: $("#ddl_Channel").val(),
            UserID: $("#txt_UserID").val(),
            Mobile: $("#txt_Mobile").val(),
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: App.PageSize
        }

        var selDateTime = $("#txt_EnableTime").val();
        var dateArr = selDateTime.split('~');
        if (dateArr.length == 2) {
            postData.CreateTimeStart = dateArr[0];
            postData.CreateTimeEnd = dateArr[1];
        }

        return postData;
    };



    /* 初始化 */
    var handForm = function () {
        /* 机会获得时间 */
        $('#txt_EnableTime').daterangepicker({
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
        }).on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });
        /* 搜索 */
        $("#btnSearch").click(function () {
            getList(1);
        });

        //用户额外参与机会 查看明细按钮
        $("#divList").delegate("a[name='a_showInfo']", "click", function () {
            var pageContent = $('#div_recordList');
            App.blockUI(pageContent, false);

            $('#div_recordList').html("");
            var eciID = $(this).data("id");
            var postUrl = "/ExtraChance/UseInfoView?eciID=" + eciID;
            if ($("#MGroupID").val()>0){
                postUrl = "/Group/ExtraChance/UseInfoView?eciID=" + eciID + "&mgroupID=" + $("#MGroupID").val();
            }
            $.ajax({
                type: "POST",
                data: null,
                url: postUrl,
                success: function (res) {
                    App.unblockUI(pageContent);
                    $('#div_recordList').html(res);
                    $("#div_recordListShow").modal("show");
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    $('#div_recordList').html("系统异常，请刷新页面或联系管理员！");
                    $("#div_recordListShow").model("show");
                }
            });
        });

        getList(1);
    }

    return {
        init: function () {
            handForm();
            List.getList = getList;
        }
    }
}();
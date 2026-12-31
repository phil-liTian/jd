var List = function () {
    //查询列表
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
                MallId: $("#hidmallID").val(),
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/ManualRefund/TaskListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                //alert("获取列表失败");
            }
        });

    }





    
    var uploadCompleted = function (file,res) {
        if (res) {
            var data = JSON.parse(res);
            if (data.Code != 1) {
                alert(data.Message);
            } else {
                getlist();
            }
        }
        
    }

    var handForm = function () {
        ///点击查询
        $("#refresh").click(function () {
            getlist();
        });
        $(document).ready(function () {
            var mallid = $("#hidmallID").val();
            $("#uploadFile").uploadifive({
                'swf': '/assets/scripts/Plugins/jquery-uploadify-v3.2.1/uploadify.swf',
                'uploadScript': '/manualrefund/uploadtask/' + mallid,
                'buttonText': '上传处理文件',
                'buttonClass': 'btn green',
                'onUploadComplete': uploadCompleted,
                'height': 35,
                'width': 120,
                'removeCompleted':true,
            });
            $("#uploadifive-uploadFile").css('line-height','28px');
        });
    }

    return {
        init: function () {
            handForm();
            getlist();
        },
        getlist: getlist
    }
}();
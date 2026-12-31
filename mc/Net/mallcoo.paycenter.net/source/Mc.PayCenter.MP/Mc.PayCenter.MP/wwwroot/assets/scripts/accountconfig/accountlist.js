var accountList = function () {
    //查询列表
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            model: {
                RuleId: $("#accountType").val(),
                MallId: $("#mallId").val(),
                AppId: $("#appId").val(),
                ProjectId: $("#projectId").val(),
            },
            jsFunc: "accountList.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/PayAccount/ListView",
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
    var handForm = function () {
        //$(document).delegate("a[name=del]", "click", function () {
        //    var id = $(this).data("id");
        //    $.ajax({
        //        type: "POST",
        //        url: "/PayAccount/Remove/" + id,
        //        success: function (res) {
        //            if (res.Code == 1) {
        //                getlist();
        //            } else {
        //                alert(res.Message);
        //            }
        //        },
        //        error: function (res) {
        //            //alert("获取列表失败");
        //        }
        //    });
        //});
        $("#btnModel").click(function () {
            //$("#myModal").modal('show');
            $('#myModal').modal({ backdrop: 'static' });
        });
        $(document).delegate("a[name=del]", "click", function () {
            if (window.confirm("确定删除吗？")) {
                var id = $(this).data("id");
                $.ajax({
                    url: '/PayAccount/Remove/' + id,
                    type: 'post',
                    success: function (res) {
                        if (res.Code != 1) {
                            $('#modal_tip_body').html(res.Message);
                            $('#modal_tip').modal('show');
                            setTimeout(function () {
                                $('#modal_tip').modal('hide');
                            }, 2000);
                        } else {
                            getlist();
                        }
                    }
                });
            }
        });
        $(document).delegate("select[name=versionSelect]", "change", function () {
            //debugger;
            var url = $(this).val();
            if (url)
                window.location = url;
        });
        $("#btnSearch").click(function () {
            getlist();
        });
    }

    return {
        init: function () {
            handForm();
            getlist();
        },
        getlist: getlist
    }
}()
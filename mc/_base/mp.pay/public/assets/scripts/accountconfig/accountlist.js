var accountList = function () {
    //查询列表
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            model:{
                RuleId: parseInt($("#accountType").val()),
                MallId: parseInt($("#mallId").val()),
                AppId: parseInt($("#appId").val()),
                ProjectId: $("#projectId").val(),
            },
            JsFunc: "accountList.getlist",
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/PayAccount/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    var list = res.d.List || [];
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: {
                            list: list,
                            accountTypeDic: window.accountTypeDic
                        },
                    });
                    $("#pager").mcPager({
                        pageIndex: pageIndex,
                        pageSize: res.d.PageSize || 10,
                        totalPageCount: res.d.Total,
                        className: "pagination",
                        ajaxProviderFormat: "accountList.getlist({0})"
                    });
                    // $('#divList').html(res);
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
        //        url: mpGlobalUtils.createRequestPath("/PayAccount/Remove/" + id),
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
        $(document).delegate("#btnModel", "click", function () {
            //$("#myModal").modal('show');
            $('#myModal').modal({ backdrop: 'static' });
        });
        $(document).delegate("a[name=del]", "click", function () {
            if (window.confirm("确定删除吗？")) {
                var id = $(this).data("id");
                $.ajax({
                    url: mpGlobalUtils.createRequestPath('/PayAccount/Remove?id=' + id),
                    type: 'post',
                    success: function (res) {
                        if (res.m != 0) {
                            $('#modal_tip_body').html(res.d);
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
            //;
            var url = $(this).val();
            if (url)
                window.location = mpGlobalUtils.createPageRoutePath(url);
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
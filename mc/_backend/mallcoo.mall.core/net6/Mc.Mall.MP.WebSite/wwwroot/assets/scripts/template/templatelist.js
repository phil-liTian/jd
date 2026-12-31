var TemplateList = function () {
    
	var searchTemplate = function (pageIndex) {
		pageIndex = (pageIndex == null) ? 1 : pageIndex;
        var formJson = {};
        formJson.title = $("#title").val();
        if (formJson.title == "undefined") {
            formJson.title = "";
        }
        formJson.pageIndex = pageIndex;
        formJson.pageSize = 7;
        var pageContent = $('.table-responsive');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: formJson,
            url: "/Template/ListView",
            success: function (res) {
            	App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.err, 2500);
            }
        });
    }

    //删除
    var delTemplate = function (id) {
        if (confirm("删除后将不能恢复,确删除该模板？")) {
            updateStatus(id);
        }
    }

    //执行删除操作
    var updateStatus = function (id) {
        var rqData = {
            id: id
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Template/UpdateStatus",
            success: function (res) {
                if (res == true) {
                    App.showTips("删除成功");
                    searchTemplate();
                }
                else {
                    App.showTips(res.Message);
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }


    return {
        init: function () {
        	searchTemplate();
            window.searchTemplate = searchTemplate;
            window.delTemplate = delTemplate;
        },
    };

}();
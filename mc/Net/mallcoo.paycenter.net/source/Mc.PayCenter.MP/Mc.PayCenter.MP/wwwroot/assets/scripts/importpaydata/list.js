var List = function () {
    //查询列表
    var getlist = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            jsFunc: "List.getlist",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        }

        $.ajax({
            type: "POST",
            data: postData,
            url: "/ImportPayData/ListView",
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
  
  
    //批量处理弹出框
    var batchProcess = function () {
        $('#myModal').modal({ backdrop: 'static' });
    }
    //请求后台批量处理退款单
    var postData = function (data) {
        $.ajax({
            type: "POST",
            data: data,
            url: "/ImportPayData/CreateTask",
            success: function (res) {
                if (res.Code === 1) {
                    $('#myModal').modal('toggle');
                    getlist();
                } else {
                    alert(res.Message);
                }
            },
            error: function (res) {
                alert("添加任务失败");
            }
        });
    }
    var createTask= function() {
        var data = {
            AppId: $("#appid").val(),
            PayTarget:$("#payTarget").val()
        };
        postData(data);
    }


    var handForm = function () {
        $("#batchProcess").click(function() {
            batchProcess();
        });
        $("#btnCreateTask").click(function () {
            //debugger;
            createTask();
        });
        $("#refresh").click(function() {
            getlist();
        });
        //$(document).delegate("#btnCreateTask", "click", function () {
        //    debugger;
        //    createTask();
        //});
    }

    return {
        init: function () {
            handForm();
            getlist();
        },
        getlist: getlist
    }
}();
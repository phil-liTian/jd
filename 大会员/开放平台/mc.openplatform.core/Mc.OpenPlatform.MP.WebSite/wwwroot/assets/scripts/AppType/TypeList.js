var List = function () {

    var getList = function (pageIndex) {
        var pageContent = $('#form_AppType');
        App.blockUI(pageContent, false);
        var postData = {
            Name: $("#txt_Name").val(),
            DeveloperInfoID: Tools.GetParam("DevID") == null ? 0 : Tools.GetParam("DevID"),
            Status: $("#sel_TypeState").val(),
            CreateTimeBegin: $("#txt_CreateTimeBegin").val(),
            CreateTimeEnd: $("#txt_CreateTimeEnd").val(),
            JsFunc: "List.getList",
            PageSize: App.PageSize,
            PageIndex: pageIndex == null ? 1 : pageIndex
        }
        $.ajax({
            type: "post",
            data: postData,
            url: "/API/AppType/GetList_Async/",
            success: function (res) {
                if (res.Code != 1) {
                    ShowError(res.Message);
                    App.unblockUI(pageContent);
                } else {
                    App.unblockUI(pageContent);
                    LoadData(res);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                //alert("获取列表失败");
            }
        });
    };


    //拼接列表显示数据
    var LoadData = function (res) {
        $("#tbody_Data").html("");
        if (res.Data.length == 0) {
            $("#tbody_Data").append("<tr><td colspan=\"999\" style=\"text-align: center;\">暂无数据</td></tr>");
        }
        //加载分页
        $("#div_Page").html(res.Page);

        $(res.Data).each(function (index, item) {
            var html = $($("#appType_Temp").text()).clone();
            html.find('td:eq(0)').html(item.ID);
            html.find('td:eq(1)').html(item.Name);
            html.find('td:eq(2)').html(item.CreateName);
            html.find('td:eq(3)').html(item.CreateTime);
            html.find('td:eq(4)').html(item.LastUpdator);
            html.find('td:eq(5)').html(item.LastUpdateTime);
            html.find('td:eq(6)').html(StatusArray[item.Status]);
            //编辑
            html.find('td:eq(7) a:eq(0)').click(function () {
                window.location.href = Menu.siteUrl+"AppType/Edit?DevID=" + (Tools.GetParam("DevID") == null ? 0 : Tools.GetParam("DevID")) + "&Id=" + item.ID;
            });
            //判断是冻结还是启用 0禁用
            if (item.Status == 0) {
                //需要启用                
                html.find('td:eq(7) a:eq(1)').click(function () {
                    ShowDeleteConfirm("应用类型一旦启用，与此应用相关的一切皆可使用，你确定要启用吗？", EnableStatus_Normal, item.ID);
                });
            } else {
                html.find('td:eq(7) a:eq(1)').click(function () {
                    ShowDeleteConfirm("应用类型一旦冻结，与此应用相关的一切皆不可使用，你确定要冻结吗？", EnableStatus_Freezed, item.ID);
                });
            }
            if (item.Status == 0) {
                html.find('td:eq(7) a:eq(1)').html("启用");
            }
            $("#tbody_Data").append(html);

           
        });

    }

    /*
        把状态改为冻结
    */
    var EnableStatus_Freezed = function (id) {
        var pageContent = $("#div_Page");
        App.blockUI(pageContent, false);
        var url = "/API/AppType/Modify_Status_Freezed/?Id=" + id + "&devId=" + Tools.GetParam("DevID");
        $.ajax({
            type: "Post",
            data: "",
            url: url,
            success: function (res) {
                if (res.Code == 1) {
                    getList();
                }
                App.unblockUI(pageContent);
                ShowError(res.Message);
                HideDeleteConfirm();
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                HideDeleteConfirm();
            }
        });
    }

    //更改状态
    var EnableStatus_Normal = function (id) {
        var pageContent = $("#div_Page");
        App.blockUI(pageContent, false);
        var url = "/API/AppType/Modify_Status_Normal/?Id=" + id + "&devId=" + Tools.GetParam("DevID");
        $.ajax({
            type: "Post",
            data: "",
            url: url,
            success: function (res) {
                if (res.Code == 1) {
                    getList();
                }
                App.unblockUI(pageContent);
                ShowError(res.Message);
                HideDeleteConfirm();
            },
            error: function (a, b, c) {
                App.unblockUI(pageContent);
                HideDeleteConfirm();
            }
        });
    }
    

    //初始化日期
    var handForm = function () {
        //初始日期
        $('.startDate-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        }).on("click", function (ev) {
            if ($("#txt_CreateTimeEnd").val() != "") {
                $(".startDate-picker").datepicker("setEndDate", $("#txt_CreateTimeEnd").val());
            } else {
                $(".startDate-picker").datepicker("setEndDate", "");
            }
        });

        $('.endDate-picker').datepicker({
            orientation: "right",
            autoclose: true,
            language: 'cn',
            clearBtn: true,
            format: 'yyyy-mm-dd'
        }).on("click", function (ev) {
            if ($("#txt_CreateTimeBegin").val() != "") {
                $(".endDate-picker").datepicker("setStartDate", $("#txt_CreateTimeBegin").val());
            } else {
                $(".endDate-picker").datepicker("setStartDate", "");
            }
        });
        //查询
        $("#btnSearch").click(function () {
            getList();
        });
    }

    return {
        Init: function () {
            handForm();
            getList(1);
        },
        getList: getList
    }
}();
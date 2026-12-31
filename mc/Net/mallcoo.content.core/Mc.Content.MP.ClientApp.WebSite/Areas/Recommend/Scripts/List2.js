var List = function () {

    var pageContent = $('#divList');
    var type = $recommendType;
    //列表视图
    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            mallID: $("#mallID").val(),
            type: type,
            moduleID: $("#moduleID").val(),
            subModuleID: $('#subModuleID').val(),
            keyword: $('#keyword').val(),
            status: $('#status').val(),
        };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/Recommend/Recommend/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };
    //初始化
    var handleForm = function () {
        //查询列表
        $("#btnSearch").click(function () {
            //if ($("#moduleID").val() == "") {
            //    App.showTips("请选择模块"); return;
            //}
            getList();
        });
        //获取二级模块
        $("#moduleID").change(function () {
            setSubModule($(this).val());
        });
        //加载tab1 
        $("#tab1").click(function () {
            type = 2;
            showTab(2);
        });
        //加载tab2
        $("#tab2").click(function () {
            type = 1;
            showTab(1);
        });
        //enter keypress
        $('#keyword').keypress(function (e) {
            if (e.which == 13) {
                //getList();
                return false;
            }
        });
    }
    //执行修改状态操作
    var changeStatus = function (id, status, refName) {
        refName = decodeURI(refName);
        if (confirm("确认要删除单独推荐位“" + refName + "”吗？")) {
            var rqData = {
                id: id,
                status: status
            };
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Recommend/Recommend/ChangeStatus",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.success) {
                            getList();
                        }
                        else {
                            App.showTips(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('状态修改失败，请重试!');
                }
            });
        }
    }
    //设置一级模块
    var setModule = function () {
        var modules = base.getModules();
        //$("#moduleID").html("<option value=''>全部</option>");
        $("#moduleID").html("");
        $.each(modules, function (index, item) {
            if (index == 0) {
                $("#moduleID").append("<option selected value='" + item.ID + "'>" + item.Name + "</option>");
                setSubModule(item.ID);
            }
            else {
                $("#moduleID").append("<option value='" + item.ID + "'>" + item.Name + "</option>");
            }
        });
    }
    //设置二级模块
    var setSubModule = function (moduleID) {
        //if (moduleID == "")
        //    $(".div-subModuleID").hide();
        //else
        //    $(".div-subModuleID").show();
        var sub_modules = base.getSubModules(moduleID);
        //$("#subModuleID").html("<option value=''>全部</option>");
        $("#subModuleID").html("");
        $.each(sub_modules, function (index, item) {
            //if (index == 0) {
            //    $("#subModuleID").append("<option selected value='" + item.ID + "'>" + item.Name + "</option>");
            //}
            //else {
            //    $("#subModuleID").append("<option value='" + item.ID + "'>" + item.Name + "</option>");
            //}
            $("#subModuleID").append("<option value='" + item.ID + "'>" + item.Name + "</option>");
        });
    };
    ////获取二级模块
    //var getSubModule = function () {
    //    $.ajax({
    //        url: "/Recommend/Recommend/GetSubModule",
    //        type: "GET",
    //        data: { moduleID: $("#moduleID").val() },
    //        success: function (res) {
    //            $("#subModuleID").html("<option value=''>全部</option>");
    //            if (res != null && res != "") {
    //                $.each(res, function (index, item) {
    //                    $("#subModuleID").append("<option value='" + item.ID + "'>" + item.Name + "</option>");
    //                });
    //            }
    //        },
    //        error: function () {
    //            App.showTips("获取二级模块失败");
    //        }
    //    });
    //}
    //加载tab
    var showTab = function () {
        setModule();
        if (type == 2) { //单独的
            $('#tab1').closest("li").addClass('active');
            $('#tab2').closest("li").removeClass('active');
            $("#tab_1").show();
            $('#tab_1 .actions').show();
            //$('#moduleID').val(1);
            //$('#subModuleID').val(11);
        } else {
            $('#tab1').closest("li").removeClass('active');
            $('#tab2').closest("li").addClass('active');
            $("#tab_1").hide();
            $('#tab_1 .actions').hide();
            clearParam();
        }
        getList();
    }
    //清空条件
    var clearParam = function () {
        $('#moduleID').val("");
        $('#subModuleID').val("");
        $('#keyword').val("");
        $('#status').val("");
    }
    //var sortBy = "";
    //var sortDirection = "";
    //var toggleSort = function (elem, name) {
    //    var preSortDirection = $(elem).attr("class");

    //    if (preSortDirection.indexOf("desc") > 0) {
    //        $(elem).attr("class", "sorting_asc");
    //        sortDirection = "asc";
    //    } else {
    //        $(elem).attr("class", "sorting_desc");
    //        sortDirection = "desc";
    //    }
    //    sortBy = name;

    //    getList();
    //}

    return {
        init: function () {
            handleForm();
            //setModule();
            showTab();
        },
        getList: getList,
        changeStatus: changeStatus,
        showTab: showTab,
        setSubModule: setSubModule,
    };
}();
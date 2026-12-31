var List = function () {
    var $recommendType = 2
    var type = $recommendType;
    //列表视图
    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            mallID: Menu.mallID,
            type: type,
            moduleID: $("#moduleID").val(),
            subModuleID: $('#subModuleID').val(),
            keyword: $('#keyword').val(),
            status: $('#status').val(),
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: 'application/json',
            async: false,
            url: "/api/content/recommend/listView",
            success: function (res) {
                if (res?.d?.data) {
                    const { totalCount, data: dataList } = res.d.data
                    var d_container = document.getElementById('divList');
                    var d_template = document.getElementById('b-template').innerHTML;
                    try {
                        if(dataList?.length) {
                            dataList.forEach(f => {
                                if(f.photo) {
                                    f.photo = Menu.GetImageUrl(f.photo, 100, 50)
                                }
                            })
                        }
                        
                        setTimeout(() => {
                            d_container.innerHTML = nunjucks.renderString(d_template, {
                                dataList,
                                hasEditPermission: checkPermission(['RecommendEdit'])
                            });
                            $("#pager").mcPager({
                                pageIndex: pageIndex,
                                pageSize: 10,
                                totalPageCount: totalCount || 0,
                                className: "pagination",
                                ajaxProviderFormat: "List.getList({0})"
                            });
                        }, 300)
                        
                    }catch {

                    }
                }
                fixedTableColumn();
            },
            error: function (res) {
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
        ////加载tab1 
        $('#tabs a').click(function (e) {
            e.preventDefault();
            setModule();
            $(this).tab('show');

            var tab = $(e.target).attr("href");
            if (tab == "#tab1") {
                type = 2;
             
            }
            else {
                type = 1;
                clearParam();
            }
            getList();
        });
        getList();
        //$("#tab1").click(function () {
        //    type = 2;
        //    showTab(2);
        //});
        ////加载tab2
        //$("#tab2").click(function () {
        //    type = 1;
        //    showTab(1);
        //});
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
                data: JSON.stringify(rqData),
                contentType: 'application/json',
                url: "/api/content/recommend/changeStatus",
                success: function (res) {
                    if (res?.d) {
                        if (res.d.data) {
                            getList();
                        }
                        else {
                            App.showTips(res.d.msg);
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
        var sub_modules = base.getSubModules(moduleID);

        $("#subModuleID").html("");
        $.each(sub_modules, function (index, item) {
            $("#subModuleID").append("<option value='" + item.ID + "'>" + item.Name + "</option>");
        });
    };
  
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
    var edit = function (id) {
        const url = type == 2 ? `/a/content/Recommend/Edit?mallID=${Menu.mallID}&groupID=7&type=${type}&id=${id}` : `/a/content/Recommend/CommonEdit?mallID=${Menu.mallID}&groupID=7&type=${type}&id=${id}`
        window.open(url)
    }
  
    return {
        init: function () {
            setModule();
            handleForm();
          //  showTab();
        },
        getList: getList,
        changeStatus: changeStatus,
      //  showTab: showTab,
        setSubModule: setSubModule,
        edit: edit
    };
}();
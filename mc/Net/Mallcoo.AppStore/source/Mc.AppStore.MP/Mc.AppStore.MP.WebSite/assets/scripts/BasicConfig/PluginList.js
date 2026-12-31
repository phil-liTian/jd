var PluginList = function () {
    var sortField = "";
    var sortDir = "";
    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "PluginList.getList",
            name: $("#Name").val() || "",
            status: "Normal",
            pluginTypeID: $("#PluginTypeID").val(),
            twoPluginTypeID:$("#TwoPluginTypeID").val(),
            sortBy: sortField,
            sortDir: sortDir
        };

        App.blockUI(pageContent.closest('.portlet'), false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/BasicConfig/PluginListView",
            success: function (res) {
                App.unblockUI(pageContent.closest('.portlet'));

                if (res != null && res != "") {
                    $("#divList").html(res);
                    // 排序样式
                    if (sortField !== "" && sortDir !== "") {
                        $("th[data-field='" + sortField + "']").removeClass("sorting").addClass("sorting_" + sortDir);
                    }
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent.closest('.portlet'));
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var handleForm = function () {

        $('#Name').keypress(function (e) {
            if (e.which == 13) {
                getList();
                return false;
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });

        $("#PluginTypeID").on("change", function () {
            twoPluginTypeData($(this).val());
        });

    }

    function selectPlugin(target, pluginID) {

        if ($(target).find("i").hasClass("icon-check"))
        {
            $(target).find("i").removeClass("icon-check").addClass("icon-check-empty");
        } else
        {
            $(target).find("i").removeClass("icon-check-empty").addClass("icon-check");
        }
    }




    var sortBy = function (target,field)
    {
        sortField = field;
        // 当前排序
        sortDir = $(target).hasClass("sorting_desc") ? "asc" : "desc";
        getList();
    }


    var twoPluginTypeData = function (id) {
        $("#TwoPluginTypeID").html("");
        $.ajax({
            type: "POST",
            data: { Id: id },
            async: false,
            url: "/PlugIn/TwoPluginTypeList",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.code == 1) {
                    var html = " <option value=''>全部</option>";
                    for (var i = 0; i < res.data.length; i++) {
                        html += " <option value= '" + res.data[i].ID + "'  >" + res.data[i].Name + "</option>";
                    }

                    $("#TwoPluginTypeID").append(html);
                }
                else {
                    App.showTips(res.msg);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('二级分类信息获取失败');
            }
        });

    }

    return {
        init: function () {
            getList();
            handleForm();
        },
        getList: getList,
        sortBy: sortBy,
        selectPlugin: selectPlugin
    };
}();
var MallList = function () {
    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;
        var rqData = "mgroupID=" + (Tools.GetParam("mgroupID") | "");
        rqData += "&subgroupId=" + $("#subgid").val();
        rqData += "&mid=" + $("#mallId").val();
        rqData += "&city=" + $("#City").val();
        rqData += "&online=" + $("#OnLine").val();
        rqData += "&status=" + $("#Status").val();
        rqData += "&malltype=" + $("#MallType").val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=searchData";
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MallGroup/MallListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $("#divList").html(res);
                    fixedTableColumn();
                } else {
                    $('#divList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

        return false;
    }

    var showJSTree = function () {
        var postData = {
            mgroupId: (Tools.GetParam("mgroupID") | "")
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallGroup/GetGroupJsTree",
            success: function (res) {
                if (res != null && res != "") {
                    $("#groupNametxt1").html(res.groupName);
                    $("#groupNametxt2").html(res.groupName);
                    tree_create(res.data);
                    if (res.success == false) {
                        $('#modal_tip_body').html(res.err);
                        $('#modal_tip').modal('show');
                    }
                }
                else {
                    tree_create(null);
                }
            },
            error: function (res) {

                $('#modal_tip_body').html('搜索失败，请重试!' + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };
    //创建树
    var tree_create = function (data) {

        $("#tree_category").jstree({
            "core": {
                "themes": {
                    "responsive": false,
                    "icons": false
                },
                "check_callback": true,
                'data': data
            },
            "types": {
                "default": {
                    "icon": false
                },
                "file": {
                    "icon": "fa fa-file icon-state-warning icon-lg"
                }
            },
            "state": { "key": "demo2" },
            "plugins": ["dnd", "state", "types"],
        });

        var ref = $('#tree_category').jstree(true);
        ref.select_node('-1');

        //选中事件处理
        $("#tree_category").bind("select_node.jstree", function (e, data) {
            var name = data.node.text;
            $("#groupNametxt2").html(name);
            if (data.node.icon == "root") {
                $("#subgid").val("");
            } else {
                var subgid = data.node.original.subgid;
                $("#subgid").val(subgid);
            }
            clearSearch();
            searchData();
        });
    }

    var clearSearch = function () {
        $("#mallId").val(""); $("#mallId").select2();
        $("#City").val(""); $("#City").select2();
        $("#OnLine").val("");
        $("#Status").val("");
        $("#MallType").val("")
    }

    var handleForm = function () {
        $('#keyword').keypress(function (e) {
            if (e.which == 13) {
                searchData();
                return false;
            }
        });

        $('#btnSearch').click(function () {
            searchData();
        });
    }
    return {
        init: function () {
            handleForm();
            searchData();
            showJSTree();
            window.searchData = searchData;
        }
    };
}();
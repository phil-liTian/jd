var List = function () {
    var form = $('#formInfo');

    var deleteMenu = function (roleID) {
        if (confirm("确定要删除该菜单")) {
            var rqData = "roleid=" + roleID;

            var pageContent = $('.portlet');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Menu/DelMenu",
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        $('#modal_tip_body').html(res.success ? "操作成功！" : res.err);
                        $('#modal_tip').modal('show');
                        setTimeout(function () {
                            $('#modal_tip').modal('hide');
                            window.location.reload();
                        }, 2000);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    $('#modal_tip_body').html('操作失败，请重试!');
                    $('#modal_tip').modal('show');
                    setTimeout(function () {
                        $('#modal_tip').modal('hide');
                    }, 2000);
                }
            });
        }
        return false;
    }

    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;



        var rqData = {
            keyword:"",
            jsFunc: "searchData",
            pageIndex: pageIndex,
            pageSize: 10
        }

        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Menu/ListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                //fixedTableColumn('', '', '1');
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



    var handleForm = function () {

   

        searchData();
    }

    return {
        init: function () {
            handleForm();
            //searchData();//加载数据

            window.searchData = searchData;
            window.deleteMenu = deleteMenu;
        }
    };
}();
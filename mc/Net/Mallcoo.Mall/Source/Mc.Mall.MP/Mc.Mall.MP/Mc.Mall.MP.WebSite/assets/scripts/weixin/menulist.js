var List = function () {

    //获取分页列表
    var getMenuList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: $("#MallID").val(),
            name: $("#Name").val(),
            pubStatus: $("#PubStatus").val(),
            pubStartTime: ($("#PubStartTime").val() == "" ? "" : ($("#PubStartTime").val() + " 00:00:00")),
            pubEndTime: ($("#PubEndTime").val() == "" ? "" : ($("#PubEndTime").val() + " 23:59:59")),
            jsFunc: "List.getMenuList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Weixin/MenuListView?mallID="+$("#MallID").val()+"&groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();
            },
            error: function (res) {
            }
        });
    }

    //执行修改状态操作
    var changeStatus = function (id, status) {

        var rqData = {
            id: id,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Weixin/ChangeStatus",
            success: function (res) {
                getMenuList();
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

        $("#btnConfirm").unbind("click");
    }

    //保存到微信接口
    var saveMenuData = function ()
    {
        var checked = [];
        var val = "";
        $("input[id^='rdMenuStatusOnline']").each(function (i) {
            if ($(this).attr("checked"))
            {
                checked.push(i);
            }
            val = val + $(this).attr("va") + "|" + ($(this).attr("checked")?"1":"0") + ",";
        });
        if (checked.length>2) {
            App.showTips('最多选择2个上线!');
            return;
        }
        //if (checked.length <1) {
        //    App.showTips('最少选择1个上线!');
        //    return;
        //}
        val = val.substr(0, val.length - 1);
        //var codeString = JSON.stringify(checked);
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var mid = $("#MallID").val();
        var rqData = {
            mid: mid,
            val: val
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Weixin/SaveMenuData",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                    window.location.reload();
                });
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败!');
            }
        });
    }

    var handleECard = function () {

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });

        $('#Name').keypress(function (e) {
            if (e.which == 13) {
                getMenuList();
            }
        });

        $("#btnSearch").click(function () {
            getMenuList();
        });

        $("#btnSaveMenu").click(function () {
            saveMenuData();
        });

        //$("#btnSearchAct").click(function () {
        //    getUserECardList();
        //});

        //$(".date-reset").click(function () {
        //    setTimeout(function () {
        //        $(".datepicker-dropdown").css("display", "none");
        //    }, 1);
        //    $(this).parent().parent().find("input").val("");
        //});
    }

    var delMenu = function (menuID, mallID) {
        $("#confirmDelete").modal('show');
        $('#deleteMenu').unbind().bind('click', function () {
            var postData = {
                menuID: menuID,
                mallID: mallID
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Weixin/DoMenuDel",
                success: function (res) {
                    App.showTips(res.success ? "删除成功！" : res.err, 1500, function () {
                        window.location.reload();
                    });
                },
                error: function (res) {
                    App.showTips('删除失败!');
                }
            });
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            handleECard();
            getMenuList();
            window.changeStatus = changeStatus;
            window.delMenu = delMenu;
        },
        
        getMenuList: getMenuList,
        saveMenuData:saveMenuData
        //,showModal: showModal
    };

}();
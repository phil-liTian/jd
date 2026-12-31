var List = function () {

    //获取分页列表
    var getList = function (pageIndex) {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $("#mallId").val(),
            jsFunc: "List.getList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/NoPwd/ListView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.m === 1) {
                    var data = {
                        list: res.d.List || [],
                        totalCount: res.d.TotalCount,
                        hasEditPermission: window.checkPermission && window.checkPermission(['MallParkEdit'])
                    }
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'divList',
                        templateId: 'b-template',
                        data: data,
                    });
                    // 初始化分页组件
                    $("#pager").mcPager({
                        pageIndex: pageIndex == null ? 1 : pageIndex,
                        pageSize: App.pageSize,
                        totalPageCount: data.totalCount,
                        className: "pagination",
                        ajaxProviderFormat: "List.getList({0})"
                    });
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
    var changeStatus = function (id) {
        $("#bindid").val(id);
        $("#delModal").modal();
    }



    var del = function () {
        var rqData = {
            id: $("#bindid").val(),
            isDel: true
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/NoPwd/ChangeParkStatus"),
            success: function (res) {
                getList();
                $('#delModal').modal('hide');
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });
    }


    // 新增、编辑
    var postData = function () {
        //if (form.validate().form()) {
        var pageContent = $('.form');
        var mallID = $("#mallId").val();
        if (mallID == "" || mallID == "0") {
            App.showTips('请选择项目!');
            return;
        }
        var mallName = $(".select2-chosen").text().split('|').length > 1 ? $(".select2-chosen").text().split('|')[1] : "";
        var model = {}, arr = [];
        var flag = true;
        var trList = $("#listOrder tbody tr");
        if (trList.length > 0) {
            // 获取数据
            for (var i = 0; i < trList.length; i++) {
                item = {};
                item.pos = i + 1;//排序
                item.Name = $.trim(trList.eq(i).find('[data-name="Name"]').text());//显示名称
                item.ID = $.trim(trList.eq(i).find('[data-name="ID"]').text());//显示
                arr.push(item);
            }
        }

        if (!flag) { return false; }

        App.blockUI(pageContent, false);
        model = {
            MallID: mallID,
            mallName: mallName,
            ID: "",
            AuthOrders: arr,
            type: 0
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(model),
            contentType: "application/json",
            url: mpGlobalUtils.createRequestPath("/NoPwd/DoMallCooEdit"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                        //window.location.reload();
                        location.href = mpGlobalUtils.createPageRoutePath("/NoPwd/Index" + location.search);
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });
        //}
    }

    //开始进行排序操作区域
    //置顶
    var ShiftTop = function (obj) {
        //获取第一行序号
        var firstValue = $(obj).parents("tbody").find("tr").eq(0).find('[data-name="RankSort"]').html();
        $(obj).parents("tbody").find("tr").each(function () {//循环所有行
            //如果当前行号大于循环行号 循环行号加1
            if (parseInt($(obj).parents("tr").find('[data-name="RankSort"]').html()) > parseInt($(this).find('[data-name="RankSort"]').html())) {
                $(this).find('[data-name="RankSort"]').html(parseInt($(this).find('[data-name="RankSort"]').html()) + 1);
            }
        })
        $(obj).parents("tr").find('[data-name="RankSort"]').html(firstValue);
        $(obj).parents("tbody").prepend($(obj).parents("tr"));
    }

    //上移
    var ShiftUp = function (obj) {
        var prevValue = $(obj).parents("tr").prev().find('[data-name="RankSort"]').html();
        var currValue = $(obj).parents("tr").find('[data-name="RankSort"]').html();

        $(obj).parents("tr").find('[data-name="RankSort"]').html(prevValue);
        $(obj).parents("tr").prev().find('[data-name="RankSort"]').html(currValue);
        $(obj).parents("tr").prev().before($(obj).parents("tr"));
    }

    //下移
    var ShiftDown = function (obj) {
        var nextValue = $(obj).parents("tr").next().find('[data-name="RankSort"]').html();
        var currValue = $(obj).parents("tr").find('[data-name="RankSort"]').html();
        $(obj).parents("tr").find('[data-name="RankSort"]').html(nextValue);
        $(obj).parents("tr").next().find('[data-name="RankSort"]').html(currValue);
        $(obj).parents("tr").next().after($(obj).parents("tr"));
    }

    //置底
    var ShiftBotton = function (obj) {
        var lenCount = $("#tblAwards tbody tr").length;
        //获取第最后行序号
        var lastValue = $(obj).parents("tbody").find("tr").eq(lenCount - 1).find('[data-name="RankSort"]').html();
        //循环所有行并将序号减一处理
        $(obj).parents("tbody").find("tr").each(function () {
            if (parseInt($(obj).parents("tr").find('[data-name="RankSort"]').html()) < parseInt($(this).find('[data-name="RankSort"]').html())) {
                $(this).find('[data-name="RankSort"]').html(parseInt($(this).find('[data-name="RankSort"]').html()) - 1);
            }
        })
        $(obj).parents("tr").find('[data-name="RankSort"]').html(lastValue);
        //把最后一行的序号给置底行
        $(obj).parents("tbody").append($(obj).parents("tr"));
    }
    //结束进行排序操作区域

    var edit = function (id) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            id: id
        };
        $("#editid").val(0)
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/NoPwd/ChannelView"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res && res.e == 'success') {
                    // $('#editForm_div').html(res);
                    const mockData = {
                        list: res.d
                    }

                    // 表格模板
                    mpGlobalUtils.renderNjkTemplate({
                        containerId: 'editForm_div',
                        templateId: 'c-template',
                        data: mockData,
                    });

                    $("#editid").val(id)
                    $('#editModal').modal();
                } else {
                    App.showTips('请刷新重试!');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('请刷新重试!');
            }
        });
    }

    var editMall = function () {
        var pageContent = $('.form');
        App.blockUI(pageContent, false);
        var model = {}, arr = [];
        var trList = $("#listOrder tbody tr");
        if (trList.length > 0) {
            // 获取数据
            for (var i = 0; i < trList.length; i++) {
                item = {};
                item.pos = i + 1;//排序
                item.Name = $.trim(trList.eq(i).find('[data-name="Name"]').text());//显示名称
                item.ID = $.trim(trList.eq(i).find('[data-name="ID"]').text());//显示
                arr.push(item);
            }
        }
        model = {
            ID: $("#editid").val(),
            AuthOrders: arr,
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(model) ,
            contentType: "application/json;charset=UTF-8",
            url: mpGlobalUtils.createRequestPath("/NoPwd/DoMallCooEdit"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res) {
                    App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                        $('#editModal').modal('hide');
                        getList();
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });
    }

    var handle = function () {
        

        $("#btnSearch").click(function () {
            getList();
        });

        $("#divList").on("click", "#selectAll", function () {
            $("input[name='IdsCheckbox']").each(function () {
                $(this).prop("checked", true);
            });
        });

        $("#btn_submit").click(function () {
            del();
        });

        $("#btn_delate").click(function () {
            $("#bindid").val(0);
            $('#delModal').modal('hide');
        });

        $("#btn_confirm").click(function () {
            editMall();
        });

        $("#btn_cancel").click(function () {
            $("#editid").val(0);
            $('#editModal').modal('hide');
        });
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
            getList();
        },
        getList: getList,
        changeStatus: changeStatus,
        edit: edit,
        ShiftTop: ShiftTop,
        ShiftBotton: ShiftBotton,
        ShiftUp: ShiftUp,
        ShiftDown: ShiftDown,
    };

}();
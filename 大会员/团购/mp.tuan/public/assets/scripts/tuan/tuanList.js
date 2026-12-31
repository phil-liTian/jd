var List = function () {
    var _currentPageIndex = 0;
    var form = $('#formSetStock');
    var selectStock = 0;
    var getting = false;
    //获取分页列表
    var getTuanList = function (pageIndex) {
        if (getting)
            return;
        getting = true;
        _currentPageIndex = pageIndex;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: Tools.GetParam("mallID"),
            beginTime: $("#beginTime").val(),
            endTime: $("#endTime").val(),
            showBeginTime: $("#showBeginTime").val(),
            showEndTime: $("#showEndTime").val(),
            keyword: $("#keyword").val(),
            id: $("#id").val(),
            category: $("#category").val(),
            type: $("#type").val(),
            enableShareProfit: $("#enableShareProfit").val(),
            jsFunc: "List.getTuanList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/tuan/Tuan/TuanListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    // 使用新的渲染函数处理响应数据
                    if (typeof renderTuanTable === 'function') {
                        renderTuanTable(res);
                    } else {
                        // 兼容旧格式，直接显示HTML
                        $('#divList').html(res);
                    }
                    fixedTableColumn('', '', 3);
                } else {
                    $('#divList').html("暂无数据");
                }
                getting = false;
            },
            error: function (res) {
                getting = false;
            }
        });
    }

    var tuanExport = function () {
        if (getting)
            return;
        getting = true;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = {
            mallID: Tools.GetParam("mallID"),
            beginTime: $("#beginTime").val(),
            endTime: $("#endTime").val(),
            showBeginTime: $("#showBeginTime").val(),
            showEndTime: $("#showEndTime").val(),
            keyword: $("#keyword").val(),
            id: $("#id").val(),
            category: $("#category").val(),
            type: $("#type").val(),
            enableShareProfit: $("#enableShareProfit").val()
        };

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json",
            url: "/api/tuan/Tuan/TuanExport",
            success: function (res) {
                App.unblockUI(pageContent);

                var msg;
                if (res.m !== 1) {
                    msg = res.e;
                } else {
                    msg = '任务创建成功，请稍后至下载列表页查看';
                }
                getting = false;
                App.showTips(msg);
            },
            error: function (res) {
                getting = false;
            }
        });
    }

    //判断当前是否有人已发起拼团
    var isHasSpellingGroups = function (id, mallId) {

        var deleteData = {
            mallID: mallId,
            tuanId: id
        };
        $.ajax({
            type: "POST",
            data: deleteData,
            url: "/api/tuan/Tuan/IsHasSpellingGroups",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.m === 1) {
                        if (res.IsHas) {
                            App.showTips('有用户正在参与，暂无法删除。');
                        }
                        else {
                            changeStatus(id,-1);
                        }
                    }
                    else {
                        ShowError(res.err);
                    }
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });     
    };



    //执行修改状态操作
    var changeStatus = function (id, status,mallId) {

        var rqData = {
            id: id,
            status: status,
            mallID: Tools.GetParam("mallid")
        };

        var isNeedWarn = false;

        var text = "";
        if (status == 0) {
            text = "确定要禁用该商品？";
            isNeedWarn = true;
        }
        else if (status == -1) {        
            text = "确定要删除该商品？删除后剩余券库存将稍后返还。";
            isNeedWarn = true;
        }
        if (isNeedWarn) {
            if (confirm(text)) {
                $.ajax({
                    type: "POST",
                    data: rqData,
                    url: "/api/tuan/Tuan/ChangeStatus",
                    success: function (res) {
                        if (res != null && res != "") {
                            if (res.m === 1) {
                                getTuanList(_currentPageIndex);
                            }
                            else {
                                ShowError(res.e || "状态修改失败，请重试!");
                            }
                        }
                    },
                    error: function (res) {
                        App.showTips('状态修改失败，请重试!');
                    }
                });
            }
        }
        else {
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/tuan/Tuan/ChangeStatus",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.m === 1) {
                            getTuanList(_currentPageIndex);
                        }
                        else {
                            ShowError(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('状态修改失败，请重试!');
                }
            });
        }
        //$("#btnConfirm").unbind("click");
    }

    //修改上下架状态
    var changeShelfStatus = function (id, status) {
        var ids = new Array();
        ids.push(id);
        batchChangeShelfStatus(ids, status);
    }
    //批量修改上下架状态
    var batchChangeShelfStatus = function (ids, status) {

        if (ids == null) {
            ids = new Array();
            var cb_ids = $("input[name='IdCheckbox']:checked");
            if (cb_ids.length == 0) {
                App.showTips("请选择团购信息");
                return false;
            }
            console.log('cb_ids', cb_ids);
            
            cb_ids.each(function (i) {
                ids.push($(this).val());
            })
        }
        if (confirm("您确定要" + (status == 1 ? "上架" : "下架") + "选中的团购吗？")) {
            var rqData = {
                ids: ids,
                status: status
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/tuan/Tuan/ChangeShelfStatus",
                success: function (res) {
                    if (res != null && res != "") {
                        if (res.m === 1) {
                            getTuanList(_currentPageIndex);
                        }
                        else {
                            ShowError(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.showTips('状态修改失败，请重试!');
                }
            });
        }
        //$("#btnConfirm").unbind("click");
    }

    //查询团购分类
    var initCategory = function () {
        var optionStr = "";
        var mallID = $('#mallID').val();
        var rqData = {
            mallID: mallID,
        };
        $.ajax({
            type: "GET",
            data: rqData,
            url: "/api/tuan/Tuan/GetCategorys",
            success: function (res) {
                if (res != null && res != "") {
                    console.log('GetCategorys', res);
                    
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.d, function (i, item) {

                        optionStr += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                    });
                    $("#category").html(optionStr);
                    getTuanList();
                }
            },
            error: function (res) {
                App.showTips("获取分类失败，请重试!");
            }
        });
    }
    //弹出修改库存窗口
    var setStock = function (id, version, stock) {
        $('#stock').val("");
        $('#tid').val(id);
        $('#initVersion').val(version);
        $('#divSetStock').modal('show');
        selectStock = stock;
        getCouponView(id);
    }
    //请求卡券页面
    var getCouponView = function (id) {

        var pageContent = $('#divShowCardVoucher');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            //crossDomain: true,
            //data: postData,
            url: "/api/tuan/Tuan/GetCardVoucher?id=" + id,
            success: function (res) {
                $("#divShowCardVoucher").html(res);
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    //设置库存
    var doSetStock = function () {

        if (form.validate().form()) {

            var op = $("input[name='r_setStock']:checked").val();
            var stock = $('#stock').val();
            if (op == 0 && stock > selectStock) {
                ShowError("库存不足减少" + stock);
                return;
            }
            var postData = {
                id: $('#tid').val(),
                stock: op == 1 ? stock : -stock,
                initVersion: $('#initVersion').val(),
            };
            $.ajax({
                type: "POST",
                data: JSON.stringify(postData),
                contentType: "application/json;charset=UTF-8",
                url: "/api/tuan/Tuan/DoSetStock",
                success: function (res) {
                    if (res != null && res != "") {
                        $('#divSetStock').modal('hide');
                        if (res.m === 1) {
                            App.showTips("保存成功", 1500, function () {
                                getTuanList();
                            });
                        }
                        else {
                            //App.showTips(res.err, 5000, function () {
                            //    getTuanList();
                            //});
                            ShowError(res.e);
                            getTuanList();
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('保存失败，请重试!');
                }
            });
        }
    }

    var handle = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Stock: {
                    required: true,
                    digits: true,
                    min: 1,
                },
            },

            messages: {
                Stock: {
                    required: "团购库存不能为空",
                    digits: "团购库存为整数",
                    min: "团购库存不能小于0",
                },
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                .closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

        $('#keyword').keypress(function (e) {
            if (e.which == 13) {
                getTuanList();
            }
        });

        $("#btnSearch").click(function () {
            getTuanList();
        });
        //导出
        $("#btnExport").click(function () {
            tuanExport();
        });

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });

        $(".date-reset").click(function () {
            setTimeout(function () {
                $(".datepicker-dropdown").css("display", "none");
            }, 1);
            $(this).parent().parent().find("input").val("");
        });
        $("#divList").on("click", "#selectAll", function () {
            $("input[name='IdCheckbox']").each(function () {
                $(this).prop("checked", $(this).prop("checked") == false);
            });
        });

    }

    //将入模态框弹出的事件处理
    var stockRemoveEvent = function () {
        $("#divSetStock").on('hidden.bs.modal', function () {
            $("#divShowCardVoucher").html("");
        });
    }
    //弹出修改排序权重窗口
    var setWeight = function (id, version, weight, name) {
        name = decodeURIComponent(name);
        $("#orderTuanName").text(name);
        $('#orderWeight').val(weight);
        $('#tuanOrderId').val(id);
        $('#tuaninitVersion').val(version);
        $('#divSetWeight').modal('show');
    }

    //设置权重
    var doSetWeight = function () {
        var weight = $('#orderWeight').val();
        var postData = {
                id: $('#tuanOrderId').val(),
                weight: weight,
                initVersion: $('#tuaninitVersion').val(),
            };
        $.ajax({
                type: "POST",
                data: postData,
                url: "/api/tuan/Tuan/DoSetWeight",
                success: function (res) {
                    if (res != null && res != "") {
                        $('#divSetWeight').modal('hide');
                        if (res.m === 1) {
                            App.showTips("保存成功", 1500, function () {
                                getTuanList();
                            });
                        }
                        else {
                            ShowError(res.d.msg);
                            getTuanList();
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('保存失败，请重试!');
                }
            });
    }

    var goToPage = function (pageNum) {
        getTuanList(pageNum);
    }

    return {
        //main function to initiate the module
        init: function () {
            handle();
            initCategory();
            stockRemoveEvent();
        },
        changeStatus: changeStatus,
        getTuanList: getTuanList,
        changeShelfStatus: changeShelfStatus,
        batchChangeShelfStatus: batchChangeShelfStatus,
        setStock: setStock,
        doSetStock: doSetStock,
        getCouponView: getCouponView,
        setWeight: setWeight,
        doSetWeight: doSetWeight,
        isHasSpellingGroups: isHasSpellingGroups,
        goToPage
    };
}();
var list = function () {
    var init = function () {
        $("#upload_device_xls").change(function () {
            list.uploadExcelFile();
        })
        //生成单个链接
        $(document).on("click", "#divList td .copyQrUrl", function (event) {
            var qrcoreurl = $(this).data("qrcoreurl");
            var linkurl = $(this).data("linkurl");
            if (linkurl == null || qrcoreurl == "" || !linkurl) {
                return;
            }
            var p = $(this).offset();
            $("#link-qrcode").attr("src", qrcoreurl);
            $("#link-input").val(linkurl);
            $("#promotion").show().css({
                left: p.left - 328,
                top: p.top - 111
            });
            event.stopPropagation();
        });
        $(document).on("click", function (e) {
            var target = $(e.target);
            if (target.closest("#promotion").length == 0) {//点击id为sibader之外的地方触发
                $("#promotion").hide();
            }
        })
        //复制
        $(document).on("click", "#linkBtn", function (event) {
            const input = $(this).siblings("input");
            input.removeAttr("disabled");
            input.select();
            if (document.execCommand('copy')) {
            }
            input.attr("disabled", "disabled");
        });
        getList();
        //选择全部
        $("#selectAll").live("click", function () {
            var checked = !!$("#selectAll").attr("checked");
            $("#divList #selectItem").each(function (i, item) {
                if (checked) {
                    $(item).attr("checked", "checked");
                } else {
                    $(item).removeAttr("checked");
                }
            });
        });
        //选择单个
        $("#selectItem").live("click", function () {
            var checkLength = 0;
            $("#divList #selectItem").each(function () {
                var checked = !!$(this).attr("checked");
                if (checked) {
                    checkLength++;
                }
            })
            if (checkLength >= 10) {
                $("#selectAll").attr("checked", "checked")
            } else {
                $("#selectAll").removeAttr("checked");
            }
        })
    }
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var postData = $("#formSearch").serializeObject()

        postData.mallId = Menu.mallID;
        postData.jsFunc = "list.getList";
        postData.pageIndex = (pageIndex == null) ? 1 : pageIndex;
        postData.pageSize = App.PageSize;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/YuYuan/DeviceListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                //fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
            }
        });
    }
    //导入
    var confirmImport = function () {
        document.getElementById("upload_device_xls").click();
    }
    //导出确认
    var confirmExport = function (type) {
        $("#divconfirmExport").modal("show")
    }
    //导出
    var exportDeviceQR = function (type) {
        var postData = $("#formSearch").serializeObject()
        postData.mallid = Menu.mallID
        postData.type = type
        var postStr = parseParam(postData);
        var rqData = `${postStr}&${Math.random()}`;
        var a = document.createElement("a");
        a.href = "/YuYuan/ExportDeviceQR?" + rqData; //下载路径指向这个文件对象
        document.body.appendChild(a);
        a.click();    //指定页面自动下载文件
    }
    //导出
    var parseParam = function (param, key) {
        var paramStr = "";
        if (param instanceof String || param instanceof Number || param instanceof Boolean) {
            paramStr += "&" + key + "=" + encodeURIComponent(param);
        } else {
            $.each(param, function (i) {
                var k = key == null ? i : key + (param instanceof Array ? "[" + i + "]" : "." + i);
                paramStr += '&' + parseParam(this, k);
            });
        }
        return paramStr.substr(1);
    };
    var uploadExcelFile = function () {
        if ($('#upload_device_xls').prop('files')[0] === undefined) {
            App.showTips("请选择excel");
            return;
        }
        var data = new FormData();
        data.append('file', $('#upload_device_xls').prop('files')[0]);
        data.append('mallid', Menu.mallID);
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        btnLoading()
        $.ajax({
            type: 'POST',
            url: "/YuYuan/ImportDevice",
            data: data,
            cache: false,
            processData: false,
            contentType: false,
            success: function (res) {
                if (res.success) {
                    App.showTips("导入完成");
                } else if (res.message) {
                    App.showTips(res.message);
                } else if (res.errData) {
                    App.showTips(`Excel数据共${res.sumCount}条，导入失败${res.failCount}条，导入成功${res.successCount}条,错误信息存放在下载的表格中`);
                    createDownload(res)
                    return
                } else {
                    App.showTips("未知的错误");
                }
                getList();
            },
            error: function (res) {
                App.showTips("导入出错");
            },
            complete: function () {
                $("#upload_device_xls").val("")
                btnReset()
                App.unblockUI(pageContent);
            }
        });
    }
    //按钮loading
    var btnLoading = function () {
        $('#btnimport').attr('disabled', 'disabled');
        $('#btnimport').button('loading');
    }
    ///按钮Reset
    var btnReset = function (id) {
        $('#btnimport').removeAttr('disabled');
        $('#btnimport').button('reset');
    }
    //下载文件
    function createDownload(res) {
        var a = document.createElement("a");
        a.href = window.URL.createObjectURL(createFile(res.errData)); //下载路径指向这个文件对象
        a.download = res.fileName;
        document.body.appendChild(a);
        a.click();    //指定页面自动下载文件
    }
    function createFile(str) {
        var bytes = window.atob(str),
            n = bytes.length,
            u8arr = new Uint8Array(n);
        while (n--) {
            u8arr[n] = bytes.charCodeAt(n);
        }
        return new Blob([u8arr], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
    }
    //删除设备
    var delDevice = function (id) {
        if (confirm("确定删除该设备吗?")) {
            $.ajax({
                url: "/YuYuan/DeleteDevice",
                type: "POST",
                data: { id: id, mallid: Menu.mallID },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            getList();
                        });
                    }
                    else {
                        App.showTips(res.err || '操作失败');
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    //批量
    var batchDelete = function () {
        var ids = [];
        $("#divList #selectItem").each(function () {
            var checked = !!$(this).attr("checked");
            if (checked) {
                ids.push($(this).data("id"))
            }
        })
        if (ids.length <= 0) {
            App.showTips('请选择审核的单据');
            return
        }
        if (confirm("确定删除这些选中设备吗?")) {
            $.ajax({
                url: "/YuYuan/BatchDeleteDevice",
                type: "POST",
                data: { ids: ids, mallid: Menu.mallID },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            getList();
                        });
                    }
                    else {
                        App.showTips(res.err || '操作失败', 1500, function () {
                            getList();
                        });
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    return {
        getList: getList,
        init: init,
        confirmImport: confirmImport,
        uploadExcelFile: uploadExcelFile,
        confirmExport: confirmExport,
        exportDeviceQR: exportDeviceQR,
        delDevice: delDevice,
        batchDelete: batchDelete
    }
}();
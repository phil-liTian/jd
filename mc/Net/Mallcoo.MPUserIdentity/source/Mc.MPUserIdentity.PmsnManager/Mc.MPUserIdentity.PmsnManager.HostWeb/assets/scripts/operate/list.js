var AddMarketList = function () {
    var form = $('#formInfo');

    //搜索数据
    var searchData = function (pageIndex,btn,del) {
        pageIndex = pageIndex || 1;
        btn = btn || false;
        del = del || false;
        var rqData = {
            keywords: $("#keywords").val(),
            pageIndex: pageIndex,
            pageSize: 10,
            btn: btn,
            del: del,
            jsFunc: "searchData"
        };
        var Data = {
            name: $("#keywords").val(),
        };
        var pageContent = $('#list');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: Data,
            url: "/Operate/CheckUserByName",
            success: function (res) {
                    $.ajax({
                        type: "POST",
                        data: rqData,
                        url: "/Operate/ListView",
                        success: function (res) {
                            App.unblockUI(pageContent);
                            if (res != null && res != "") {
                                $('#list').html(res);
                            }
                        },
                        error: function (res) {
                            App.unblockUI(pageContent);
                            App.showTips('操作失败，请重试！');
                        }
                });
                if (!res.success) {
                    App.unblockUI(pageContent);
                    App.showTips(res.msg);
                }
                
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
        return false;
    }

    /* 校验用户 */
    var checkUserByName = function (id) {
        var Data = {
            name: $("#keywords").val(),
        };
        $.ajax({
            type: "POST",
            data: Data,
            url: "/Operate/CheckUserByName",
            success: function (res) {
                if (!res.success) {
                    alert(res.msg);
                } else {
                    //searchData(1,true);
                    if (id == 1) {//新增校验
                        $("#div_AddMallTemp").modal('show');
                    } else if (id == 2) {//批量导入校验
                        $("#div_UploadMallTemp").modal('show');
                    }
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
        
    };
    /* 弹出导入框 */
    var showDialog = function () {
        if (!!$("#keywords").val()) {
            checkUserByName(2);
        } else {
            App.showTips('请输入运营用户的账号！');
        }
    };

    /* 新增弹窗框 */
    var showAddMall = function () {
        if (!!$("#keywords").val()) {
            deleteddlMallData()
            checkUserByName(1);

        } else {
            App.showTips('请输入运营用户的账号！');
        }
    };

    /* 导入数据 */
    var importData = function () {
        uploadFile({
            fileID: "fileUploadMallTemp", btnText: "批量导入",
            formData: "",
            uploadUrl: "/Operate/ImportMallTemp",
            onComplete: function (file, data) {
                if (data != null) {
                    var res = JSON.parse(data);
                    if (res.success) {
                        App.showTips("数据导入成功");
                        $("#div_UploadMallTemp").modal('hide');
                    }
                    else {
                        alert("导入失败：\n" + res.mess);
                    }
                }
                //导入之后刷新列表数据
                searchData();
            }
        });
    };

    /* 保存 */
    var saveMalls = function () {
        if (!$("#keywords").val())  {
            App.showTips('请输入运营用户的账号！');
            return;
        }
        var Data = {
            name: $("#keywords").val(),
        };
        
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: Data,
            url: "/Operate/SaveMalls",
            success: function (res) {
                searchData(1, true, false);
                App.unblockUI(pageContent);
                App.showTips(res.msg);
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试！');
            }
        });
    };

    /* 删除单条数据 */
    var deleteMall = function (id) {
        var Data = {
            id: id,
        };
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: Data,
            url: "/Operate/DeleteMall",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    searchData(1,false,true);
                } else {
                    App.showTips(res.msg);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('删除失败，请重试！');
            }
        });
    };

    //删除新增商场弹出框数据
    var deleteddlMallData = function () {
        $('#ddl_Mall').select2('data', null);
    };


    /* 清除 */
    var clear = function () {
        $("#keywords").val("");
        searchData();
    };

    /* 新增商场 */
    var addMalls = function () {
        if (!$("#ddl_Mall").val()) {
            App.showTips('请选择商场');
        }
        var Data = {
            malls: $("#ddl_Mall").val().toString(),
        };
        var pageContent = $('#list');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: Data,
            url: "/Operate/AddMalls",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    $("#div_AddMallTemp").modal('hide');
                    deleteddlMallData();
                    searchData(1,false, true);
                } else {
                    alert(res.msg);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('新增商场失败，请重试！');
            }
        });
    };

    /* 加载upload*/
    var uploadFile = function (options) {
        if (App.getBrowserVersion() < 10) {
            alert("你的浏览器版本太低");
        }
        else {
            if (options.uploadUrl == "") {
                alert("上传处理地址不能为空")
            }
            var _uploadify = $('#' + options.fileID).uploadifive({
                'fileTypeExts': ' *.xls; *.xlsx' || options.fileTypeExts,
                'auto': true,
                'multi': false || options.multi,
                'buttonText': '上传' || options.btnText,
                'buttonClass': 'button-size' || options.btnClass,//自定义样式
                'width': 56 || options.btnW,
                'height': 25 || options.btnH,
                'queueID': '' || options.queueID,
                'removeCompleted': true,
                'formData': null || options.formData,// { 'folder': folder, 'UpLoadFileType': fileType },
                'uploadScript': '' || options.uploadUrl,
                'onSelect': function () {
                },
                'onError': function () {
                    if (arguments[3] != null) {
                        window.alert('上传错误请重试，代码：' + arguments[3].info);
                    }
                },
                'onUploadComplete': options.onComplete
            });
        }
    }


    var handleForm = function () {

        $('#keywords').keypress(function (e) {
            if (e.which == 13) {
                searchData(1,true);
            }
        });
        $('#btnSearch').click(function () {
            searchData(1,true);
        });
        importData();
        searchData();
    }

    return {
        init: function () {
            handleForm();
            window.searchData = searchData;
        }, 
        searchData: searchData,
        showDialog: showDialog,
        importData: importData,
        deleteMall: deleteMall,
        showAddMall: showAddMall,
        saveMalls: saveMalls,
        addMalls: addMalls,
        clear: clear,
        deleteddlMallData: deleteddlMallData
    };
}();
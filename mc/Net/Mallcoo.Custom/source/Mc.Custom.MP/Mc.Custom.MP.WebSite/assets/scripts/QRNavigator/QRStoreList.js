var List = function () {
    var pageContent = $('#divList');

    var ChangeStatus = function (id, status) {
        var msg = status == 1 ? "确定启用吗?" : (status == 0 ? "确定冻结吗?" : "确定删除吗?");
        if (confirm(msg)) {
            $.ajax({
                url: "/QRNavigator/UpdateQRNavStatus",
                type: "POST",
                data: { id: id, status: status },
                success: function (res) {
                    if (res.success) {
                        App.showTips('操作成功', 1500, function () {
                            location.reload();
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            bizID: $("#BizID").val() || "",
            floorID: $("#floorID").val() || "",
            mallID: mallId,
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/QRNavigator/ListView",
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



    var form = $("#formList");
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        $('#Keyword').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });

        $("#btnSearch").click(function () {
            getList();
        });
    }

    function hideSysFuncModal() {
        $('#sysfuncModal').modal('hide');
    }
    function showSysFuncModal() {
        $('#sysfuncModal').modal('show');
    }

    function exportZip(zipURL) {
        var url = zipURL;
        url += "&bizid=" + $("#BizID").val() + "&floorid=" + $("#floorID").val();
        location.href = url;
    }

    var getQR = function (floorId,bizType,bizId,floorName,doorNo) {
        var mhost = "https://m-t.mallcoo.cn/";
        if (location.host.indexOf('mp-t') == -1) {
            mhost = "https://m.mallcoo.cn/";
        }
        var url = mhost + "a/custom/" + mallId + "/WY/QRNavigator?biztype=" + bizType + '&bizid=' + bizId + '&floorid=' + floorId + '&floorname=' + floorName + '&doorno=' + encodeURIComponent(doorNo);
        var qrdata = encodeURIComponent(url);
        $('#qr_modal_content').html('<img src="QrCode?qr=' + qrdata + '">');
        $('#qrNavUrlString').val(url);
        $('#qrModal').modal('show');
    }

    var copyAddress = function (id) {
        var Url2 = document.getElementById(id);
        Url2.select(); // 选择对象
        document.execCommand("Copy"); // 执行浏览器复制命令
        App.showTips("复制成功");
    }

    //获取街区下的楼层
    var getBlockFloor = function () {

        var rqData = "mallID=" + $("#mallID").val();

        var mhost = "https://m-t.mallcoo.cn/";
        if (location.host.indexOf('mp-t') == -1) {
            mhost = "https://m.mallcoo.cn/";
        }
        $.ajax({
            type: "POST",
            data: rqData,
            url: mhost + "api/home/shop/GetBlockAndFloor",
            success: function (res) {
                if (res.d != null) {
                    if (res.d.AllBFloorList.length > 0) {
                        $("#floorID").html("");
                        var floorList = "<option value='' selected>请选择</option>";

                        $.each(res.d.AllBFloorList, function (key, item) {
                            floorList += "<option value='" + item.ID + "'>" + item.Name + "</option>";
                        });
                        $("#floorID").append(floorList);

                        uploadifive(res.d.AllBFloorList);

                    } else {
                        App.showTips("楼层信息获取失败，请重试!");
                    }

                } else {
                    App.showTips("楼层信息获取失败，请重试!");
                }
            },
            error: function (res) {
                App.showTips("楼层信息获取失败，请重试!");
            }
        });
    }

    return {
        init: function () {
            handleForm();
            getList();
            getBlockFloor();
        },
        getList: getList,
        hideSysFuncModal: hideSysFuncModal,
        showSysFuncModal: showSysFuncModal,
        getQR: getQR,
        exportZip: exportZip,
        getBlockFloor: getBlockFloor,
        copyAddress: copyAddress,
        ChangeStatus: ChangeStatus
    };
}();

function uploadifive(fdata) {
    fdata = JSON.stringify(fdata);
    var formData = {
        mallID: mallId,
        infolist: fdata
    }

    $('#modal_file').uploadifive({
        'auto': true,
        'multi': false,
        'buttonText': "选择Excel文件并导入",
        'buttonClass': 'button-size',//自定义样式
        'width': 135,
        'height': 38,
        'removeCompleted': true,
        'formData': formData,
        'uploadScript': '/QRNavigator/Import',//?mallID=' + mallID,// '@Url.Action("Import", "QRNavigator",new { ViewBag.MallID })',
        'onSelect': function () {
        },
        'onError': function () {
            if (arguments[3] != null) {
                window.alert('上传错误请重试，代码：' + arguments[3].info);
            }
        },
        'onUploadComplete': function (file, data) {
            if (data != null) {
                data = JSON.parse(data);
                if (data.IsSuccess) {
                    if (data.err) {
                        App.showTips("导入成功</br>" + data.err, 5000);
                        //var html = "";
                        //$(data.data).each(function () {
                        //    html += this + "<br />";
                        //})
                        //$('#modal_err').html(html);
                    }
                    else {
                        App.showTips("导入成功", 3000, List.hideSysFuncModal());
                    }
                    List.getList();
                }
                else {
                    App.showTips("导入失败-" + data.err, 5000);
                }
            }
        }
    });
}
var List = function () {

    var ChangeStatus = function (id, status) {
        var msg = status == 1 ? "确定启用吗?" : (status == 0 ? "确定冻结吗?" : "确定删除吗?");
        if (confirm(msg)) {
            $.ajax({
                url: "/YDYun/UpdateClockInPointStatus",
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

    var falg = true;

    var copyAddress = function (id) {
        var Url2 = document.getElementById(id);
        Url2.select(); // 选择对象
        document.execCommand("Copy"); // 执行浏览器复制命令
        App.showTips("复制成功");
    }

    var qrcode1 = new QRCode('imgClockInPointQueryString', {
        text: '',
        width: 150,
        height: 150,
        typeNumber: -1,
        colorDark: '#000000',
        colorLight: '#ffffff',
        correctLevel: QRCode.CorrectLevel.H
    });

    // 显示二维码
    var Myjstree_showQr = function (aid) {
        debugger;

        if (falg == true) {

        }

        $("#categoryList", "#CopyOverviewModal").show().addClass("col-md-offset-3");
        //分类地址
        var url = $("#hidClockInPointQueryString").val().replace("vmid", $("#mallID").val()).replace("vpid", aid);
        qrcode1.makeCode(url);
        $("#clockInPointQueryString").val(url);
        $("#CopyOverviewModal").modal("show");

        falg = false;

    }


    return {
        init: function () {

        },
        ChangeStatus: ChangeStatus,
        Myjstree_showQr: Myjstree_showQr,
        copyAddress: copyAddress
    };
}();
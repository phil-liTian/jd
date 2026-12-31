var ActivityApplyList = function () {

    var falg = true;
  
    var copyAddress = function (id) {
        var Url2 = document.getElementById(id);
        Url2.select(); // 选择对象
        document.execCommand("Copy"); // 执行浏览器复制命令
        App.showTips("复制成功");
    }

    var qrcode1 = new QRCode('imgArticleCategoryQueryString', {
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
        var url = $("#hidArticleCategoryQueryString").val().replace("vmid", $("#mallID").val()).replace("vpid", aid);
        qrcode1.makeCode(url);
        $("#articleCategoryQueryString").val(url);
        $("#CopyOverviewModal").modal("show");

        falg = false;

    }

    var Initial = function () {

    }

    return {
        init: function () {
            Initial();
        },
        Myjstree_showQr: Myjstree_showQr,
        copyAddress: copyAddress,

    };

}();
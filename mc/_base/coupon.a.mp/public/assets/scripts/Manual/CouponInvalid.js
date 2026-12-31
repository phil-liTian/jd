//手动批量作废券数据js
var couponInvalid = function () {
    function init() {
        //去下载商户列表 点击事件
        $(document).delegate("#a_downloadTemplateExcel", "click", function () {
            var shopListUrl = Menu.siteMP + "Shop/List/?mallID=" + Menu.mallID + "&groupID=8";
            window.open(shopListUrl);
        });
    }

    //初始化H5的上传控件
    function initUploadifyH5() {
        var pageContent = $("#div_upload");
        $("#file_excel").uploadifive({
            "auto": true,
            'multi': false,
            'buttonText': "上传需作废券数据",
            'width': 110,
            'height': 35,
            'removeCompleted': true,
            'uploadScript': "/Manual/CouponInvalidUpload",
            'itemTemplate': '<div class="uploadifive-queue-item" style="display:none">\
                        <a class="close" href="#">X</a>\
                        <div><span class="filename"></span><span class="fileinfo"></span></div>\
                        <div class="progress">\
                            <div class="progress-bar"></div>\
                        </div>\
                    </div>',
            'onUpload': function () {
                $('#file_excel').data('uploadifive').settings.formData = { 'mallID': Menu.mallID };
            },
            'onProgress': function () {
                App.blockUI(pageContent, false);
            },
            'onUploadComplete': function (file, data) {
                uploadComplete(data);
            }
        });
    };

    //上传完成的处理
    function uploadComplete(res) {
        var pageContent = $("#div_upload");
        App.unblockUI(pageContent);
        var res = $.parseJSON(res);

        //展示提示
        ShowError(res.Message);
        return false;
        var data = res.Data;
    };

    return {
        init: function () {
            initUploadifyH5();
            init();
        },
    };
}();
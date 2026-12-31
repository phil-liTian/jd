//券模板编辑 - 导入核销商户
(function () {

    function cve_importShop() {
        this.init = init;
    }

    window.cve_importShop = new cve_importShop;

    //初始化
    function init() {
        initUploadifyH5();
        initUploadifyFlash();

        //导入核销商户 按钮点击事件
        $(document).delegate("#btn_ImportVerifShop", "click", function () {
            $("#div_ImportShop").modal('show');
        });

        //去下载商户列表 点击事件
        $(document).delegate("#a_downloadShopList", "click", function () {
            var shopListUrl = Menu.siteMP + "Shop/List/?mallID=" + Menu.mallID + "&groupID=4";
            window.open(shopListUrl);
        });
    }

    //初始化H5的上传控件
    function initUploadifyH5() {
        var pageContent = $("#loddingDiv");
        $("#file_excel").uploadifive({
            "auto": true,
            'multi': false,
            'buttonText': "上传核销商户ID",
            'width': 110,
            'height': 35,
            //'queueID': "file_picture_queueID",
            'removeCompleted': true,
            'uploadScript': "/Import/ImportVerifyShop?mallID=" + Menu.mallID,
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

    //初始化Flash文件上传控件
    function initUploadifyFlash() {
        var pageContent = $("#loddingDiv");
        //初始化文件上传控件
        $("#file_excel").uploadify({
            "auto": true,
            "multi": false,
            "width": 110,
            "height": 35,
            //"queueID": "file_picture_queueID",
            "swf": "/assets/plugins/uploadify/uploadify.swf",
            "uploader": "/Import/ImportVerifyShop?mallID=" + Menu.mallID,
            "buttonText": "上传核销商户ID",
            "fileTypeDesc": "Excel Files",
            "successTimeout": "2000",
            "onSelect": function (file) {
                //$("#file_picture_queueID").hide();
            },
            "onUploadStart": function () {
                App.blockUI(pageContent, false);
                //更新动态参数
                $("#file_excel").uploadify('settings', 'formData', { 'mallID': Menu.mallID });
            },
            "onUploadProgress": function () {
                App.blockUI(pageContent, false);
            },
            "onUploadSuccess": function (file, data, response) {
                uploadComplete(data);
            },
            "formData": { 'mallID': Menu.mallID },
        });
    };

    //上传完成的处理
    function uploadComplete(res) {
        var pageContent = $("#loddingDiv");
        App.unblockUI(pageContent);
        var res = $.parseJSON(res);

        //每次上传完成时，都将错误信息先清除掉，如果还有会重新展示的
        $("#div_failList").html("");
        $("#tab_faillist").hide();

        //上传文件及数据验证
        if (res.Code != 1) {
            ShowError(res.Message);
            return false;
        }
        var data = res.Data;

        $("#divFail").show();

        //导入数量说明
        var _str = "Excel数据共" + data.SumCount + "条，导入失败" + data.FailCount + "条，导入成功" + data.SuccessCount + "条";
        $("#cardvoucherlimitmsg p").html(_str);

        //成功结果处理（有成功结果时）seller_shopIdList
        if (data.Succ_VerifyShopList != null && data.Succ_VerifyShopList.length > 0) {
            seller_mallIdList = [];
            seller_shopIdList = [];
            seller_mallShopList = [];

            for (var i = 0; i < data.Succ_VerifyShopList.length; i++) {
                var shopInfo = data.Succ_VerifyShopList[i];

                //重新处理适用商场
                if ($.inArray(shopInfo.MallID, seller_mallIdList) == -1) {
                    seller_mallIdList.push(shopInfo.MallID);
                }

                //重新处理适用商户
                seller_shopIdList.push(shopInfo.ShopID);
            }
            seller_mallShopList = shopShow.getChoseResult(CVE.getJoinMallList(), CVE.getJoinShopList());

            $(".has-Mall-Business-Select-Num").html(seller_mallIdList.length);
            $(".has-Business-Select-Num").html(seller_shopIdList.length);
        }

        //没有错误的结果数据时，不用对导入结果细化任何处理
        if (data.Fail_VerifyShopList == null || data.Fail_VerifyShopList.length == 0) { return false; }
        //有错误数据时，展示给用户看
        $("#tab_faillist").show();
        var _trStr = "";
        data.Fail_VerifyShopList.forEach(function (s) {
            var shopID = s.ShopID;
            if (shopID < 0) { shopID = "空" }
            _trStr += '<tr><td style="text-align:center;">' + shopID + '</td><td style="text-align:center;">' + s.Message + '</td></tr>';
        });
        $("#div_failList").html(_trStr);
    };
})();
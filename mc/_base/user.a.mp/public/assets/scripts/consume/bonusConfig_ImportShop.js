//拍照积分规则设置 - 导入商户
(function () {

    function bc_importShop() {
        this.init = init;
    }

    window.bc_importShop = new bc_importShop;

    //初始化
    function init() {
        initUploadifyH5();
        initUploadifyFlash();

        //导入商户 按钮点击事件
        $(document).delegate("#btn_ImportShop", "click", function () {
            curHandleKey = "NotPosTicketBonusShopList";
            curHandleShopCountKey = "spNotPosTicketBonusShopListCount";
            $("#div_ImportShop").modal('show');
        });

        //去下载商户列表 点击事件
        $(document).delegate("#a_downloadShopList", "click", function () {
            var shopListUrl = SiteDomain_MallMp + "a/mp/Shop/List?mallID=" + Menu.mallID + "&groupID=" + App.getQueryStringByName('groupID');
            window.open(shopListUrl);
        });
    }

    //初始化H5的上传控件
    function initUploadifyH5() {
        var pageContent = $("#loddingDiv");
        $("#file_excel").uploadifive({
            "auto": true,
            'multi': false,
            'buttonText': "上传不参与积分商户ID",
            'width': 150,
            'height': 35,
            //'queueID': "file_picture_queueID",
            'removeCompleted': true,
            'uploadScript': mpGlobalUtils.createRequestPath("/Service/ImportPosTicketShop?mallID=" + Menu.mallID),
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
            "width": 150,
            "height": 35,
            //"queueID": "file_picture_queueID",
            "swf": "/assets/plugins/uploadify/uploadify.swf",
            "uploader": mpGlobalUtils.createRequestPath("/Service/ImportPosTicketShop?mallID=" + Menu.mallID),
            "buttonText": "上传不参与积分商户ID",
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
        $("#shoplimitmsg p").html(_str);

        //成功结果处理（有成功结果时）seller_shopIdList
        if (data.Succ_PosTicketShopList != null && data.Succ_PosTicketShopList.length > 0) {
            //清空之前选择或导入的商户
            var importShopIdList = [];
            data.Succ_PosTicketShopList.forEach(function (s) {
                importShopIdList.push(s.ShopID);
            });
            //$(".has-Business-Select-Num").html(seller_shopIdList.length);
            $("#" + curHandleShopCountKey).html(importShopIdList.length);
            shopModuleListObj[curHandleKey] = importShopIdList;
        }

        //没有错误的结果数据时，不用对导入结果细化任何处理
        if (data.Fail_PosTicketShopList == null || data.Fail_PosTicketShopList.length == 0) { return false; }
        //有错误数据时，展示给用户看
        $("#tab_faillist").show();
        var _trStr = "";
        data.Fail_PosTicketShopList.forEach(function (s) {
            var shopID = s.ShopID;
            if (shopID < 0) { shopID = "空" }
            _trStr += '<tr><td style="text-align:center;">' + shopID + '</td><td style="text-align:center;">' + s.Message + '</td></tr>';
        });
        $("#div_failList").html(_trStr);
    };
})();
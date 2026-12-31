var Edit = function () {
    var form = $('#formShop');



    // 新增、编辑
    var postData = function (isSubmit) {

        if (!validateForm()) {
            return;
        }

        var pageContent = $('.form');
        App.blockUI(pageContent, false);

        // 表单数据
        var formData = form.serializeObject();
        formData.AccountId = $("#accountId").val();
        formData.ID = $("#Id").val();
        formData.MallId = $("#mallID").val();

        formData.AccountType = $("#accountType").val();
        formData.PlatformAccountId = $("#platformAccountId").val();

        //店铺信息
        formData.ShopShortName = $('#shopShortName').val();
        formData.StoreName = $('#storeName').val();
        formData.ShopId = $('#shopID').val();
        formData.StoreUrl = $('#storeUrl').val();

        formData.OrganizationType = $('#orgType').val();
        //营业执照/登记信息
        formData.BusinessLicensePicture = $('#businessLicensePicture').val();
        formData.BusinessLicenseCopy = $('#businessLicenseCopy').val();
        formData.BusinessLicenseNumber = $('#businessLicenseNumber').val();
        formData.MerchantName = $('#merchantName').val();
        formData.LegalPerson = $('#legalPerson').val();
        formData.CompanyAddress = $('#companyAddress').val();
        formData.BusinessBeginTime = $('#businessBeginTime').val() != "" ? $('#businessBeginTime').val() : "0001-01-01";
        formData.BusinessEndTime = $('#businessEndTime').val() != "" ? $('#businessEndTime').val() : "0001-01-01";
        formData.BusinessTimeType = $('input:radio[name ="businessTime"]:checked').val();
        //登记证书
        if (formData.OrganizationType == "35" || formData.OrganizationType == "40" || formData.OrganizationType == "50") {
            formData.BusinessCertType = $('#businessCertType').val();
        }
        else {
            formData.BusinessCertType = 0;
        }


        formData.IDDocType = $('#idDocType').val();
        //经营者法人信息
        formData.IDCardPicture = $('#idCardPicture').val();
        formData.IDCardCopy = $('#idCardCopy').val();
        formData.IDCardNationalPicture = $('#idCardNationalPicture').val();
        formData.IDCardNational = $('#idCardNational').val();
        formData.IDCardName = $('#idCardName').val();
        formData.IDCardNumber = $('#idCardNumber').val();
        formData.IDCardTimeType = $('input:radio[name ="idCardTime"]:checked').val();
        formData.IDCardBeginTime = $('#idCardBeginTime').val() != "" ? $('#idCardBeginTime').val() : "0001-01-01";
        formData.IDCardEndTime = $('#idCardEndTime').val() != "" ? $('#idCardEndTime').val() : "0001-01-01";
        formData.IdCardAddress = $('#idCardAddress').val();
        //法人其他证件类型
        formData.IDDocName = $('#idDocName').val();
        formData.IDDocNumber = $('#idDocNumber').val();
        formData.IDDocCopyPicture = $('#idDocCopyPicture').val();
        formData.IDDocCopy = $('#idDocCopy').val();
        formData.IDDocCopyBackPicture = $('#idDocCopyBackPicture').val();
        formData.IDDocCopyBack = $('#idDocCopyBack').val();
        formData.DocPeriodEnd = $('#docPeriodEnd').val() != "" ? $('#docPeriodEnd').val() : "0001-01-01";
        formData.DocPeriodBegin = $('#docPeriodBegin').val() != "" ? $('#docPeriodBegin').val() : "0001-01-01";
        formData.DocPeriodType = $('input:radio[name ="DocPeriodType"]:checked').val();
        formData.IdDocAddress = $('#idDocAddress').val();


        //超级管理员信息
        formData.ContactType = $('#contactType').val();
        formData.ContactName = $('#contactName').val();
        formData.ContactIdCardNumber = $('#contactIdCardNumber').val();
        formData.MobilePhone = $('#mobilePhone').val();
        formData.ContactEmail = $('#contactEmail').val();

        if (formData.ContactType == "2") {
            formData.IDDocType = $('#idDocType').val();
            formData.ContactIdTimeType = $('input:radio[name ="ContactIdTimeType"]:checked').val();
        }
        else {
            formData.IDDocType = "0";
        }
        formData.ContactIdDocPeriodBegin = $('#contactIdDocPeriodBegin').val() != "" ? $('#contactIdDocPeriodBegin').val() : "0001-01-01";
        formData.ContactIdDocPeriodEnd = $('#contactIdDocPeriodEnd').val() != "" ? $('#contactIdDocPeriodEnd').val() : "0001-01-01";
       
        formData.ContactIdDocCopyPicture = $('#contactIdDocCopyPicture').val();
        formData.ContactIdDocCopy = $('#contactIdDocCopy').val();

        formData.ContactAuthLetterPicture = $('#contactAuthLetterPicture').val();
        formData.ContactAuthLetter = $('#contactAuthLetter').val();


        //结算信息
        formData.NeedAccountInfo = "true";

        formData.BankAccountType = $('#bankAccountType').val();
        formData.AccountBank = $('#accountBank').val();
        formData.AccountName = $('#accountName').val();
        formData.AccountNumber = $('#accountNumber').val();
        formData.BankAddressCode = $('#bankAddressCode').val();
        

        if (formData.AccountBank == "18") {
            var bankInfoType = $('input:radio[name ="bankInfoType"]:checked').val();
            formData.BankInfoType = bankInfoType;
            if (bankInfoType == 1) {
                formData.BankBranchId = $('#bankBranchId').val();
            }
            else {
                formData.BankName = $('#bankName').val();
            }
        }

        //特殊资质
        var length = $('#qualificationsPhotoList .yz-uploadimg-item').find("img").length;
        if (length > 0) {
            formData.Qualifications = [];
            $("#qualificationsPhotoList .yz-uploadimg-item img").each(function () {
                var qualificationsdata = {};
                qualificationsdata.PictureUrl = $(this).attr("Mc_Url");
                qualificationsdata.PictureMediaId = $(this).attr("Mc_Media");
                formData.Qualifications.push(qualificationsdata);
            })
        }

        //补充说明
        formData.BusinessAdditionDesc = $('#businessAdditionDesc').val();
        //补充材料

        var addtionLength = $("#PhotoList .yz-uploadimg-item").find("img").length;
        if (addtionLength > 0) {
            formData.BusinessAdditionPics = [];
            $("#PhotoList .yz-uploadimg-item img").each(function () {
                var picturedata = {};
                picturedata.PictureUrl = $(this).attr("Mc_Url");
                picturedata.PictureMediaId = $(this).attr("Mc_Media");
                formData.BusinessAdditionPics.push(picturedata);
            })
        }
        var postData = {
            formData: JSON.stringify(formData),
            initVersion: $('#initVersion').val(),
            isSubmit: isSubmit
        };

        $.ajax({
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify(postData),
            url: mpGlobalUtils.createRequestPath("/PayAccount/DoEditShop"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.d.success) {
                        App.showTips(res.d.err, 1500, function () {
                            location.href = mpGlobalUtils.createPageRoutePath("/PayAccount/ShopList");
                        });
                    }
                    else {
                        //if (formData.ID == 0) {
                        //    App.showTips(res.err, 3000, function () {
                        //        location.href = "/tuan/tuanList" + location.search;
                        //    });
                        //}
                        //else
                        ShowError(res.err);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
            }
        });
    }

    //检查是否已经绑定uploadfive
    var checkUploadBind = function (item) {
        return item.parent(".uploadifive-button").length > 0
    }


    //上传多张图片，获取MediaId
    var UploadMultipleImagesMediaId = function (url, id, filepath) {
        var postData = {
            imgUrl: url,
            mallId: $("#mallID").val(),
            accountId: $("#accountId").val()
        };
        $.ajax({
            type: "POST",
            contentType: 'application/json',
            data: JSON.stringify(postData),
            url: mpGlobalUtils.createRequestPath("/PayAccount/GetImgWxMediaId"),
            success: function (res) {
                if (res != null && res != "") {
                    if (res.m == 1) {
                        $("#" + id).append('<div class="yz-uploadimg-item"><span class= "yz-file-clear"></span ><img alt="" src="' + App.ImgBaseURL + App.img_folder + "/"
                            + App.getNewImage(App.img_folder + "/" + filepath, 290, 1) +
                            '" Mc_Url="' + App.img_folder + "/" + filepath +
                            '" Mc_Media="' + res.d.MediaId +
                            '"  width="150" height="64"></div>');
                    }
                }
                else {
                    ShowError(res.e);
                }
            },
            error: function (res) {
                ShowError(res.e);
            }
        });
    }

    //上传单张图片获取MediaId
    var getwxMediaId = function (url, id) {
        var postData = {
            imgUrl: url,
            mallId: $("#mallID").val(),
            accountId: $("#accountId").val()
        };
        $.ajax({
            type: "POST",
            contentType: 'application/json',
            data: JSON.stringify(postData),
            url: mpGlobalUtils.createRequestPath("/PayAccount/GetImgWxMediaId"),
            success: function (res) {
                if (res != null && res != "") {
                    if (res.m == 1) {
                        $("#" + id).val(res.d.MediaId);
                    }
                }
                else {
                    ShowError(res.e);
                }
            },
            error: function (res) {
                ShowError(res.e);
            }
        });
    }

    var uploadFileInit = function () {
        //上传营业执照图片
        App.uploadifive("businessLicenseUploadify", "上传", 56, 25, "divQueueForUploadifyBusinessLicensePicture", App.img_folder, App.UpLoadType.File, function (file, data) {
            var sdata = $.parseJSON(data);

            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "bmp" || fileType == "jpg")) //png、bmp、jpg
                    {
                        window.alert("请选择JPG、BMP、PNG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传小于2M的图片");
                        return false;
                    }

                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        var url = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1);
                        $("#imgBusinessLicense").attr("src", url);
                        $("#businessLicensePicture").val(App.img_folder + "/" + resJSON.filePath);
                        $('#businessLicensePicture').attr("photowidth", pw).attr("photoheight", ph);
                        var mediaId = getwxMediaId(App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType, "businessLicenseCopy");
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //上传身份证正面
        App.uploadifive("idCardPictureUploadify", "上传", 56, 25, "divQueueForUploadifyidCardPicture", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "bmp" || fileType == "jpg")) //png、bmp、jpg
                    {
                        window.alert("请选择JPG、BMP、PNG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传小于2M的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#imgIdCardPicture").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#idCardPicture").val(App.img_folder + "/" + resJSON.filePath);
                        $('#idCardPicture').attr("photowidth", pw).attr("photoheight", ph);
                        getwxMediaId(App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType, "idCardCopy");
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //上传身份证徽面
        App.uploadifive("idCardNationalUploadify", "上传", 56, 25, "divQueueForUploadifyIdCardNational", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "bmp" || fileType == "jpg")) //png、bmp、jpg
                    {
                        window.alert("请选择JPG、BMP、PNG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传小于2M的图片");
                        return false;
                    }

                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {

                        $("#imgIDCardNationalPicture").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#idCardNationalPicture").val(App.img_folder + "/" + resJSON.filePath);
                        $('#idCardNationalPicture').attr("photowidth", pw).attr("photoheight", ph);

                        getwxMediaId(App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType, "idCardNational");
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //上传证件照
        App.uploadifive("idDocCopyPictureUploadify", "上传", 56, 25, "divQueueForUploadifyIdDocCopy", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "bmp" || fileType == "jpg")) //png、bmp、jpg
                    {
                        window.alert("请选择JPG、BMP、PNG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传小于2M的图片");
                        return false;
                    }

                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#imgIdDocCopyPicture").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#idDocCopyPicture").val(App.img_folder + "/" + resJSON.filePath);
                        $('#idDocCopyPicture').attr("photowidth", pw).attr("photoheight", ph);
                        getwxMediaId(App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType, "idDocCopy");
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //上传证件照反面
        App.uploadifive("idDocCopyBackPictureUploadify", "上传", 56, 25, "divQueueForUploadifyIdDocCopyBack", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "bmp" || fileType == "jpg")) //png、bmp、jpg
                    {
                        window.alert("请选择JPG、BMP、PNG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传小于2M的图片");
                        return false;
                    }

                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#imgIdDocCopyBackPicture").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#idDocCopyBackPicture").val(App.img_folder + "/" + resJSON.filePath);
                        $('#idDocCopyBackPicture').attr("photowidth", pw).attr("photoheight", ph);
                        getwxMediaId(App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType, "idDocCopyBack");
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //超管证件照正面
        App.uploadifive("contactIdDocCopyPictureUploadify", "上传", 56, 25, "divQueueForUploadifyContactIdDocCopy", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "bmp" || fileType == "jpg")) //png、bmp、jpg
                    {
                        window.alert("请选择JPG、BMP、PNG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传小于2M的图片");
                        return false;
                    }

                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#imgContactIdDocCopyPicture").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#contactIdDocCopyPicture").val(App.img_folder + "/" + resJSON.filePath);
                        $('#contactIdDocCopyPicture').attr("photowidth", pw).attr("photoheight", ph);
                        getwxMediaId(App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType, "contactIdDocCopy");
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });


        //超管证件照反面
        App.uploadifive("contactIdDocCopyBackUploadify", "上传", 56, 25, "divQueueForUploadifyContactIdDocCopyBack", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "bmp" || fileType == "jpg")) //png、bmp、jpg
                    {
                        window.alert("请选择JPG、BMP、PNG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传小于2M的图片");
                        return false;
                    }

                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#imgContactIdDocCopyBackPicture").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#contactIdDocCopyBackPicture").val(App.img_folder + "/" + resJSON.filePath);
                        $('#contactIdDocCopyBackPicture').attr("photowidth", pw).attr("photoheight", ph);
                        getwxMediaId(App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType, "contactIdDocCopyBack");
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });


        //授权函照片
        App.uploadifive("contactAuthLetterUploadify", "上传", 56, 25, "divQueueForUploadifyContactAuthLetter", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "bmp" || fileType == "jpg")) //png、bmp、jpg
                    {
                        window.alert("请选择JPG、BMP、PNG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传小于2M的图片");
                        return false;
                    }

                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        $("#imgContactAuthLetterPicture").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#contactAuthLetterPicture").val(App.img_folder + "/" + resJSON.filePath);
                        $('#contactAuthLetterPicture').attr("photowidth", pw).attr("photoheight", ph);
                        getwxMediaId(App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType, "contactAuthLetter");
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

    }
    //上传补充材料
    var businessAdditionUploadify = function () {
        App.uploadifive("businessAdditionPicsUploadify", "上传", 56, 25, "divQueueForUploadifyBusinessAdditionPics", App.img_folder, App.UpLoadType.File, function () {

            var length = $('#PhotoList .yz-uploadimg-item').find("img").length;
            if (length >= 5) {
                window.alert("最多上传5张!");
                return false;
            }

            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "bmp" || fileType == "jpg")) //png、bmp、jpg
                    {
                        window.alert("请选择JPG、BMP、PNG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传小于2M的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {

                        //$("#PhotoList").append('<div class="yz-uploadimg-item"><span class= "yz-file-clear"></span ><img alt="" src="' + App.ImgBaseURL + App.img_folder + "/"
                        //    + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 290, 1) +
                        //    '" Mc_Url="' + App.img_folder + "/" + resJSON.filePath +
                        //    '" Mc_Media="' + 123 +
                        //    '"  width="150" height="64"></div>');
                        UploadMultipleImagesMediaId(App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType, "PhotoList", resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }
    //上传特殊资质
    var qualificationsUploadify = function () {
        App.uploadifive("qualificationsUploadify", "上传", 56, 25, "divQueueForUploadifyQualifications", App.img_folder, App.UpLoadType.File, function () {

            var length = $('#qualificationsPhotoList .yz-uploadimg-item').find("img").length;
            if (length >= 5) {
                window.alert("最多上传5张!");
                return false;
            }

            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {

                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "bmp" || fileType == "jpg")) //png、bmp、jpg
                    {
                        window.alert("请选择JPG、BMP、PNG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传小于2M的图片");
                        return false;
                    }
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        UploadMultipleImagesMediaId(App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType, "qualificationsPhotoList", resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }

    //展示图片
    var showPhoto = function (obj) {
        if ($(obj).find("img") != null && $(obj).find("img").length > 0) {
            var srcStr = $(obj).find("img")[0].src;
            if (srcStr != "" && srcStr.indexOf("mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg") == -1) {
                window.open(srcStr);
            }
        }
    }




    var pageInit = function () {

        //主体信息加载
        orgInfoLoad();
        //经营者/法人证件类型
        idDocLoad();
        //结算信息加载
        AccountInfoLoad();
        //超管信息加载
        ContactLeaderInfoLoad();
    }


    //证件类型加载
    var idDocLoad = function () {
        var type = $('#idDocType').val();
        if (type != "1") {
            $(".IdCard").hide();
            $(".idDoc").show();
            //证件有效期
            var docPeriodType = $('input:radio[name ="DocPeriodType"]:checked').val();
            if (docPeriodType == '2') {
                $('#docPeriodEndDiv').hide();
            }
            else {
                $('#docPeriodEndDiv').show();
            }
        }
        else {
            //经营者/法人证件类型
            $(".IdCard").show();
            $(".idDoc").hide();

            //证件有效期
            var idCardTimeType = $('input:radio[name ="idCardTime"]:checked').val();
            if (idCardTimeType == '2') {
                $('#idCardEndTimeDiv').hide();
            }
            else {
                $('#idCardEndTimeDiv').show();
            }
        }
    }


    //营业执照相关信息加载
    var BusinessLicenseLoad = function () {
        var type = $('#orgType').val();
        if (type == "40" || type == "50" || type == "35") {
            //主体为“政府机关/事业单位/社会组织”时，请上传登记证书类型。
            $("#businessCertTypeDiv").show();
            $("#companyAddressDiv").find(".required").show();
            $(".businessTimerow").find(".required").show();
        }
        else {
            $("#companyAddressDiv").find(".required").hide();
            $(".businessTimerow").find(".required").hide();
            $("#businessCertTypeDiv").hide();
        }
    }




    var orgInfoLoad = function () {

        var type = $('#orgType').val();
        //小微商户或者个人买家
        if (type == "10" || type == "15") {
            //营业执照隐藏
            $("#businessLicenseField").hide();
            //小微商户证件类型只有身份证
            $('#idDocType').empty();
            $("#idDocType").prepend("<option value='1' selected> 中国大陆居民-身份证</option >");
            //显示身份证信息
            $(".IdCard").show();
            $(".idDoc").hide();

            // 小微商户超级管理员类型类型只有法人/经营者
            $('#contactType').empty();
            $("#contactType").prepend("<option value='1' selected> 法人/经营者</option>");
            //结算信息 账户类型
            $("#bankAccountType").empty();
            $("#bankAccountType").prepend("<option value='2' selected>对私账户</option>");
        }
        else {
            //结算信息 账户类型,个人工商户
            if (type == "20") {
                $("#bankAccountType").empty();
                var hidBankAccountType = $("#hiddenBankAccountType").val();
                if (hidBankAccountType == "2") {
                    $("#bankAccountType").prepend("<option value='1'>对公账户</option>");
                    $("#bankAccountType").prepend("<option value='2' selected >对私账户</option>");
                }
                else {
                    $("#bankAccountType").prepend("<option value='1' selected>对公账户</option>");
                    $("#bankAccountType").prepend("<option value='2' >对私账户</option>");
                }
            }
            else {
                $("#bankAccountType").empty();
                $("#bankAccountType").prepend("<option value='1' selected>对公账户</option>");
            }

            //营业执照相关信息加载
            BusinessLicenseLoad();

            if (type == "40") {
                //政府机关证件类型只有身份证
                $('#idDocType').empty();
                $("#idDocType").prepend("<option value='1' selected> 中国大陆居民-身份证</option >");

                //政府机关证件类型只有统一社会信用代码证书
                $('#businessCertType').empty();
                $("#businessCertType").prepend("<option value='1' selected>统一社会信用代码证书</option >");
            }
            else {

                var size = $("#idDocType option").size();
                if (size == 1) {
                    $("#idDocType").append("<option value='2'> 其他国家或地区居民-护照</option >");
                    $("#idDocType").append("<option value='4'> 中国香港居民–来往内地通行证</option >");
                    $("#idDocType").append("<option value='8'> 中国澳门居民–来往内地通行证</option >");
                    $("#idDocType").append("<option value='16'> 中国台湾居民–来往大陆通行证</option >");
                    $("#idDocType").append("<option value='32'> 外国人居留证</option >");
                    $("#idDocType").append("<option value='64'> 港澳居民证</option >");
                    $("#idDocType").append("<option value='128'>台湾居民证</option >");
                }


                if (type == "35") {
                    //政府机关证件类型只有统一社会信用代码证书
                    $('#businessCertType').empty();
                    $("#businessCertType").prepend("<option value='10' selected>事业单位法人证书</option >");
                }

                else if (type == "50") {
                    //政府机关证件类型只有统一社会信用代码证书
                    $('#businessCertType').empty();
                    $("#businessCertType").prepend("<option value='1' selected>统一社会信用代码证书</option >");
                    $("#businessCertType").prepend("<option value='2' selected>社会团体法人登记证书</option >");
                    $("#businessCertType").prepend("<option value='3' selected>民办非企业单位登记证书</option >");
                    $("#businessCertType").prepend("<option value='4' selected>基金会法人登记证书</option >");
                    $("#businessCertType").prepend("<option value='5' selected>宗教活动场所登记证</option >");
                    $("#businessCertType").prepend("<option value='6' selected>政府部门下发的其他有效证明文件</option >");
                    $("#businessCertType").prepend("<option value='7' selected>执业许可证/执业证</option >");
                    $("#businessCertType").prepend("<option value='8' selected>基层群众性自治组织特别法人统一社会信用代码证</option >");
                    $("#businessCertType").prepend("<option value='9' selected>农村集体经济组织登记证</option >");
                }
            }
            var contactTypeSize = $("#contactType option").size();
            if (contactTypeSize == 1) {
                $("#contactType").append("<option value='2'>负责人</option>");
            }
            $("#businessLicenseField").show();
        }

    }





    //超管类型信息加载
    var ContactLeaderInfoLoad = function () {
        var contactType = $('#contactType').val();
        if (contactType == "2") {
            //经办人相关信息展示
            $('.ContactLeader').show();
            $('#contactIdCardNumberSpan').text("超级管理员证件号码");

            //证件有效期
            var contactIdTimeType = $('input:radio[name ="ContactIdTimeType"]:checked').val();
            if (contactIdTimeType == '2') {
                $('#contactIdDocPeriodEndDiv').hide();
            }
            else {
                $('#contactIdDocPeriodEndDiv').show();
            }
        }
        else {
            $('.ContactLeader').hide();
            $('#contactIdCardNumberSpan').text("超级管理员身份证号码");
        }
    }


    //结算信息加载
    var AccountInfoLoad = function () {
        var accountBank = $('#accountBank').val();
        //开户银行全称（含支行）和开户银行联行号
        if (accountBank != "18") {
            $('.otherBankInfo').hide();
        }
    }

    //验证
    var validateForm = function () {

        if (!$('#formShop').validate().form()) {
            return false;
        }
        //主体类型变更
        var orgType = $("#orgType").val();
        //不是小微商户和个人卖家
        if (orgType != "10" && orgType != "15") {
            var businessLicensePic = $("#businessLicensePicture").val();
            if (businessLicensePic == "" || businessLicensePic == null) {
                ShowError("请上传营业执照/登记证书扫描件");
                return false;
            }
        }

        //证件类型变更
        var idType = $("#idDocType").val();
        if (idType == "1") {

            var idCardPic = $('#idCardPicture').val();
            if (idCardPic == "" || idCardPic == null) {
                ShowError("请上传身份证人像面照片");
                return false;
            }
            var nationalPic = $('#idCardNationalPicture').val();
            if (nationalPic == "" || nationalPic == null) {
                ShowError("请上传身份证国徽面照片");
                return false;
            }
        }
        else {

            var iddocCopyPic = $('#idDocCopyPicture').val();
            if (iddocCopyPic == "" || iddocCopyPic == null) {
                ShowError("请上传证件照片");
                return false;
            }
        }
        var accountBank = $("#accountBank").val();
        if (accountBank == "" || accountBank == "0" || accountBank == 0) {
            ShowError("请选择开户银行");
            return false;
        }
        return true;
    }


    //初始化数据
    var handleEdit = function () {
        pageInit();
        uploadFileInit();
        //补充材料
        businessAdditionUploadify();
        //特殊资质
        qualificationsUploadify();

        //证件注册号
        jQuery.validator.addMethod("checkBLNumber", function (value, element) {

            var orgType = $("#orgType").val();
            if (orgType != "10"){
                var businessNumber = $("#businessLicenseNumber").val();
                var reg = /(^\d{15}$)|(^\d{17}[A-Z]$)/;
                if (businessNumber == "" || businessNumber == null) {
                    return false;
                }
                else if (reg.test(businessNumber)) {
                    return true;
                }
                else {
                    return false;
                }
            }
            return true;
        }, "请填写正确的证件注册号");


        //注册商户名称
        jQuery.validator.addMethod("checkMerchantName", function (value, element) {

            var orgType = $("#orgType").val();
            if (orgType != "10" && orgType != "15") {
                var merchantName = $("#merchantName").val();
                if (merchantName == "" || merchantName == null || merchantName.length<2) {
                    return false;
                }
                if ((orgType == "20" || orgType == "40" || orgType == "50") && merchantName.substr(merchantName.length - 2, 2) == "公司") {
                    return false;
                }
            }
            return true;
        }, "请填写正确的注册商户名称");

        //经营者/法定代表人姓名
        jQuery.validator.addMethod("checkLegalPerson", function (value, element) {

            var orgType = $("#orgType").val();
            if (orgType != "10" && orgType != "15") {
                var legalPerson = $("#legalPerson").val();
                if (legalPerson == "" || legalPerson == null) {
                    return false;
                }
            }
            return true;
        }, "请填写经营者/法定代表人姓名");

        //经营者  注册地址
        jQuery.validator.addMethod("checkCompanyAddress", function (value, element) {

            var orgType = $("#orgType").val();
            if (orgType == "40" || orgType == "50") {
                var companyAddress = $("#companyAddress").val();
                if (companyAddress == "" || companyAddress == null) {
                    return false;
                }
            }
            return true;
        }, "请填写营业执照/登记证书信息注册地址");



        //经营者  营业期限
        jQuery.validator.addMethod("checkBusinessTime", function (value, element) {

            var orgType = $("#orgType").val();
            if (orgType == "40" || orgType == "50") {
                var businessbeginTime = $("#businessBeginTime").val();
                var businessEndTime = $("#businessEndTime").val();
                var businessTimeType = $('input:radio[name ="businessTime"]:checked').val();
                if (businessTimeType == "1") {
                    //营业期限有效期限
                    if (businessbeginTime == "" || businessbeginTime == null) {
                        return false;
                    }
                    if (businessEndTime == "" || businessEndTime == null) {
                        return false;
                    }
                    if (businessEndTime <= businessbeginTime) {
                        return false;
                    }
                }
            }
            return true;
        }, "请填写正确的营业执照/登记证书信息证件有效期");
        


        //经营者/法人其他类型证件信息   证件号码
        jQuery.validator.addMethod("checkIdDocNumber", function (value, element) {

            var idDocType = $("#idDocType").val();
            if (idDocType != "1") {
                var idDocNumber = $("#idDocNumber").val();
                var reg = /^[a-zA-Z0-9-]+$/;
                if (idDocNumber == "" || idDocNumber == null || idDocNumber.length < 7 || idDocNumber.length>11) {
                    return false;
                }
                else if (reg.test(idDocNumber)) {
                    return true;
                }
            }
            return true;
        }, "请填写正确的证件号码");


        //经营者/法人其他类型证件信息   证件姓名
        jQuery.validator.addMethod("checkIDDocName", function (value, element) {

            var idDocType = $("#idDocType").val();
            if (idDocType != "1") {
                var idDocName = $("#idDocName").val();
                if (idDocName == "" || idDocName == null || idDocName.length < 2 || idDocName.length > 128) {
                    return false;
                }
            }
            return true;
        }, "请填写正确的证件姓名");

        //经营者  营业期限
        jQuery.validator.addMethod("CheckDocPeriodEnd", function (value, element) {

            var idDocType = $("#idDocType").val();
            if (idDocType != "1") {
                var docPeriodEndTime = $("#docPeriodEnd").val();
                var docPeriodType = $('input:radio[name ="DocPeriodEnd"]:checked').val();
                if (docPeriodType == "1") {
                    //营业期限有效期限
                    if (docPeriodEndTime == "" || docPeriodEndTime == null) {
                        return false;
                    }
                }
            }
            return true;
        }, "请填写正确的证件结束日期");


        jQuery.validator.addMethod("checkNameLength", function (value, element) {
            var maxLength = 48;
            var length = 0;
            for (var ii = 0; ii < value.length; ii++) {
                var word = value.substring(ii, 1);
                if (/[^\x00-\xff]/g.test(word)) {
                    length += 3;
                } else {
                    length++;
                }
            }
            if (length > maxLength) {
                return false;
            }
            return true;
        }, "商户简称超过长度");



        jQuery.validator.addMethod("checkIDCardEndTime", function (value, element) {
            var timeType = $('input:radio[name ="idCardTime"]:checked').val();
            if (timeType == 1) {

                var bt = $("#idCardBeginTime").val();
                var et = value;
                var isSuccess = bt < et;
                if (isSuccess) {
                    return isSuccess;
                }
                return false;
            }
            return false;
        }, "身份证结束日期不能早于开始日期");

        jQuery.validator.addMethod("checkIDDocNumber", function (value, element) {
            var type = $('#idDocType').val();
            var idDocName = $('#idDocNumber').val();
            if (type != 1) {
                if (idDocName == "" || (idDocName.length != 7 && idDocName != 9)) {
                    return false;
                }
                return true;
            }
        }, "请按规则填写证件号码");


        //经营者法人验证
        jQuery.validator.addMethod("checkLegalpersonIdCard", function (value, element) {
            //法人的条件
            var idType = $("#idDocType").val();
            if (idType == "1") {
                var contactIdCardNumber = $('#idCardNumber').val();
                var reg = /(^\d{15}$)|(^\d{18}$)|(^\d{17}(\d|X|x)$)/;
                if (contactIdCardNumber == "" || contactIdCardNumber == null) {
                    return false;
                }
                else if (reg.test(contactIdCardNumber)) {
                    return true;
                }
            }
            else {
                return true;
            }
            return false;
        }, "请填写正确的身份证号码");

        //经营者法人验证  身份证姓名
        jQuery.validator.addMethod("checkidCardName", function (value, element) {
            //法人的条件
            var idType = $("#idDocType").val();
            if (idType == "1") {
                var idCardName = $('#idCardName').val();
                if (idCardName == "" || idCardName == null) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else {
                return true;
            }
            return true;
        }, "请填写身份证姓名");


        //经营者法人验证  请上传身份证人像面照片
        jQuery.validator.addMethod("checkIdCardPicture", function (value, element) {
            //法人的条件
            var idType = $("#idCardName").val();
            if (idType == "1") {
                var idCardPic = $('#idCardPicture').val();
                if (idCardPic == "" || idCardPic == null) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else {
                return true;
            }
            return false;
        }, "请上传身份证人像面照片");


        //经营者法人验证  请上传身份证国徽面照片
        jQuery.validator.addMethod("checknationalPicture", function (value, element) {
            //法人的条件
            var idType = $("#idCardName").val();
            if (idType == "1") {
                var nationalPic = $('#idCardNationalPicture').val();
                if (nationalPic == "" || nationalPic == null) {
                    return false;
                }
                else {
                    return true;
                }
            }
            else {
                return true;
            }
            return false;
        }, "请上传身份证国徽面照片");






        jQuery.validator.addMethod("checkContactIdCardNumber", function (value, element) {
            var contactIdCardNumber = $('#contactIdCardNumber').val();
            var reg = /(^\d{15}$)|(^\d{18}$)|(^\d{17}(\d|X|x)$)/;
            if (contactIdCardNumber == "" || contactIdCardNumber == null) {
                return false;
            }
            else if (reg.test(contactIdCardNumber)) {
                return true;
            }
            return false;
        }, "请按规则填写超级管理员身份证号码");

        jQuery.validator.addMethod("checkMobilePhone", function (value, element) {
            var mobilePhone = $('#mobilePhone').val();
            var myreg = /^[1][3,4,5,7,8][0-9]{9}$/;
            if (mobilePhone == "" || mobilePhone == null) {
                return false;
            }
            else if (myreg.test(mobilePhone)) {
                return true;
            }
            return false;
        }, "请按规则填写超级管理员手机号码");

        jQuery.validator.addMethod("checkAccountName", function (value, element) {
            var needAccountInfo = $("#needAccountInfo").is(":checked");
            if (needAccountInfo && value == "") {
                return false;
            }
            return true;
        }, "开户名称不能为空");

        jQuery.validator.addMethod("checkAccountNumber", function (value, element) {
            var needAccountInfo = $("#needAccountInfo").is(":checked");
            if (needAccountInfo && value == "") {
                return false;
            }
            return true;
        }, "银行帐号不能为空");

        //主体类型变更
        $('#orgType').change(function () {
            orgInfoLoad();
        });

        //超管类型
        $('#contactType').change(function () {
            ContactLeaderInfoLoad();
        });


        //经营者/法人证件类型
        $('#idDocType').change(function () {
            idDocLoad();
        });
        //银行类型
        $('#accountBank').change(function () {
            var accountBank = $('#accountBank').val();
            //开户银行全称（含支行）和开户银行联行号
            if (accountBank == "18") {
                $('#bankInfoDiv').show();
                $('#bankBranchIdDiv').show();
            }
            else {
                $('.otherBankInfo').hide();
            }
        });
        //开户银行全称（含支行）和开户银行联行号二选一。 
        $('input[name="bankInfoType"]').change(function () {
            if (this.value == '1') {
                $('#bankBranchIdDiv').show();
                $('#bankNameDiv').hide();
            }
            else if (this.value == '2') {
                $('#bankBranchIdDiv').hide();
                $('#bankNameDiv').show();
            }
        });


        //超管证件有效期时间类型 
        $('input[name="ContactIdTimeType"]').change(function () {
            if (this.value == '2') {
                $('#contactIdDocPeriodEndDiv').hide();
            }
            else{
                $('#contactIdDocPeriodEndDiv').show();
            }
        });


        //经营者/法人其他证件有效期时间类型 
        $('input[name="DocPeriodEnd"]').change(function () {
            //长期
            if (this.value == '2') {
                $('#docPeriodEndDiv').hide();
            }
            else{
                $('#docPeriodEndDiv').show();
            }
        });

        //经营者/法人身份证有效期时间类型
        $('input[name="idCardTime"]').change(function () {
            if (this.value == '2') {
                $('#idCardEndTimeDiv').hide();
            }
            else{
                $('#idCardEndTimeDiv').show();
            }
        });

        //营业执照有效期时间类型
        $('input[name="businessTime"]').change(function () {
            if (this.value == '2') {
                $('#businessEndTimeDiv').hide();
            }
            else {
                $('#businessEndTimeDiv').show();
            }
        });


        //保存至草稿
        $("#btnSave").click(function () {
            postData(false);
        });


        //提交并审核
        $("#btnSubmit").click(function () {
            postData(true);
        });

        //营业执照删除
        $(document).delegate("#btnRemoveBusinessLicense", 'click', function () {
            $("#imgBusinessLicense").attr("src", $("#imgBusinessLicense").attr("defaultSrc"));
            $("#businessLicensePicture").val('');
            $("#businessLicenseCopy").val('');
        });

        //身份证删除
        $(document).delegate("#btnRemoveIDCardPicture", 'click', function () {
            $("#imgIdCardPicture").attr("src", $("#imgIdCardPicture").attr("defaultSrc"));
            $("#idCardPicture").val('');
            $("#idCardCopy").val('');
        });


        //身份证国徽面照片删除
        $(document).delegate("#btnRemoveNationalPicture", 'click', function () {
            $("#imgIDCardNationalPicture").attr("src", $("#imgIDCardNationalPicture").attr("defaultSrc"));
            $("#idCardNationalPicture").val('');
            $("#idCardNational").val('');
        });
        //经营者/法人 证件照片删除
        $(document).delegate("#btnRemoveIdDocCopyPicture", 'click', function () {
            $("#imgIdDocCopyPicture").attr("src", $("#imgIdDocCopyPicture").attr("defaultSrc"));
            $("#idDocCopyPicture").val('');
            $("#idDocCopy").val('');
        });

        //经营者/法人 证件照反面删除
        $(document).delegate("#btnRemoveIdDocCopyBackPicture", 'click', function () {
            $("#imgIdDocCopyBackPicture").attr("src", $("#imgIdDocCopyBackPicture").attr("defaultSrc"));
            $("#idDocCopyBackPicture").val('');
            $("#idDocCopyBack").val('');
        });
        //超管证件照正面照片删除
        $(document).delegate("#btnRemoveContactIdDocCopyPicture", 'click', function () {
            $("#imgContactIdDocCopyPicture").attr("src", $("#imgContactIdDocCopyPicture").attr("defaultSrc"));
            $("#contactIdDocCopyPicture").val('');
            $("#contactIdDocCopy").val('');
        });

        //超管证件照反面删除
        $(document).delegate("#btnRemoveContactIdDocCopyBack", 'click', function () {
            $("#imgContactIdDocCopyBackPicture").attr("src", $("#imgContactIdDocCopyBackPicture").attr("defaultSrc"));
            $("#contactIdDocCopyBackPicture").val('');
            $("#contactIdDocCopyBack").val('');
        });

        //授权函照片删除
        $(document).delegate("#btnRemoveContactAuthLetterPicture", 'click', function () {
            $("#imgContactAuthLetterPicture").attr("src", $("#imgContactAuthLetterPicture").attr("defaultSrc"));
            $("#contactAuthLetterPicture").val('');
            $("#contactAuthLetter").val('');
        });




        //补充材料和特殊资质删除
        //多图片删除
        $(document).on('click', '.multipleImages .yz-file-clear', function () {
            $(this).parent(".yz-uploadimg-item").remove();
        });

        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn',
            clearBtn: true,
        });
        //保存
    }

    //初始化省市区控件的内容，此方法并不是通用的组件控件
    //传入的参数支持传入三级regionId
    var currentRegion = [];
    var initRegionComponent = function () {
        var regionId = $("#bankAddressCode").val();

        $("#bankProvince").off().on("change", function () {
            var region1 = $(this).val();
            initComponent("bankCity", region1, currentRegion[1].ID);
        })

        $("#bankCity").off().on("change", function () {
            var region2 = $(this).val();
            initComponent("bankRegion", region2, currentRegion[2].ID);
        })

        $("#bankRegion").off().on("change", function () {
            $("#bankAddressCode").val($(this).val());
        })

        getRegions(regionId, function (data) {
            currentRegion = data;
            initComponent("bankProvince", 0, data[0].ID);
        });

    }

    //获取上级级的数据
    var getRegions = function (regionId, callback) {
        $.ajax({
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({ regionId: regionId }),
            url: mpGlobalUtils.createRequestPath("/service/GetRegions"),
            success: function (res) {
                callback(res.d);
            },
            error: function () {

            }
        });
    }

    //获取下级的数据
    var initComponent = function (componentName, regionId, regionIdSelect) {
        $.ajax({
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({ regionId: regionId }),
            url: mpGlobalUtils.createRequestPath("/service/GetChildRegion"),
            success: function (res) {
                var content = [];
                var hasRegion = false;
                res.d.forEach(function (item) {
                    if (item.ID == regionIdSelect) { hasRegion = true; }
                    content.push({
                        id: item.ID,
                        text: item.Name,
                    });
                });
                $('#' + componentName).select2('destroy').empty()
                $('#' + componentName).select2({ data: content });
                if (hasRegion) {
                    $('#' + componentName).val(regionIdSelect).trigger("change");
                } else {
                    $('#' + componentName).val(content[0].id).trigger("change");
                }

            },
            error: function () {

            }
        });
    }

    return {
        init: function () {
            $('.make-switch').bootstrapSwitch('setActive', true);//启用
            handleEdit();
            initRegionComponent();
        },
        showPhoto: showPhoto,
    };
}();
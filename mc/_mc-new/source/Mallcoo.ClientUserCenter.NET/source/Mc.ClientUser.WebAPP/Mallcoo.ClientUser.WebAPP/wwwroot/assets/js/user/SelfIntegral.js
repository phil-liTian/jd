var SelfIntegral = {
    getMallCard: function () {
        invokeAPI($SiteDomain_API + 'user/GetMallCardInfo', { MallID: _mid }, {
            successCallback: function (res) {
                var cardnoArr = res.d.CardNo.split("");
                var cardnoformat = "";
                for (var i = 0; i < cardnoArr.length; i++) {
                    if ((i + 1) % 4 != 0) {
                        cardnoformat += cardnoArr[i];
                    } else {
                        cardnoformat += (cardnoArr[i] + " ");
                    }
                }
                //cardnoformat = cardnoformat.substring(0, 14); //TODO不知何意。
                $("#span_cardNo").html(cardnoformat);
                $("#span_bonus").html(res.d.Bonus);
                if (res.d.CardPhoto && res.d.CardPhoto.length > 0) {
                    $('#cardPhoto').attr('src', util.formatImgUrl(res.d.CardPhoto, 710, 420));
                } else {
                    $('#cardPhoto').attr('src', $SiteDomain_Res + 'mobile/css/1.0.0/images/card.png');
                }
            },
            errorCallback: function (res) {
                //如果没有会员卡的话，就跳转到开卡页面
                if (res.m == 403) {
                    SelfIntegral.gotoOBC(res.e);
                }
                else {
                    ui_ctrl.showError(errMsg(res.e));
                }
            }
        });
    },
    getConsumeConfig: function () {
        invokeAPI($SiteDomain_API + 'user/GetConsumeConfig', { MallID: _mid }, {
            successCallback: function (res) {
                if (!util.isNullOrEmpty(res.d)) {
                    if (!util.isNullOrEmpty(res.d.ConsumeDesc)) {
                        $("#consumeDesc").html(res.d.ConsumeDesc);
                    }

                    if (!util.isNullOrEmpty(res.d.ConsumeCenterDesc)) {
                        var desc = res.d.ConsumeCenterDesc;
                        var subDesc = desc.substring(desc.indexOf('{') + 1, desc.lastIndexOf('}'));
                        if (util.isNullOrEmpty(res.d.ConsumeCenterDescURL) || desc.indexOf('{') == -1 || desc.lastIndexOf('}') == -1 || subDesc == "" || subDesc.replace(/{/g, "").replace(/}/g, "") == "") {
                            desc = desc.replace(/{/g, "").replace(/}/g, "");
                            var strDesc = "<p class='padtb10 font14'><span style='word-break:break-all;'>" + desc + "</span></p>";
                            $("#divDiyDesc").html(strDesc);
                            $("#divDiyDesc").show();
                        } else {
                            var strDesc = "<span class='f-bluetip' id='descUrl'>" + subDesc.replace(/{/g, "").replace(/}/g, "") + "</span>";
                            desc = desc.replace(subDesc, strDesc).replace(/{/g, "").replace(/}/g, "");
                            strDesc = "<p class='padtb10 font14'><span style='word-break:break-all;'>" + desc + "</span></p>";

                            $("#divDiyDesc").html(strDesc);
                            $("#divDiyDesc").show();
                            //跳转到配置超链接地址
                            $(document).tapDelegate("#descUrl", function () {
                                window.location.href = res.d.ConsumeCenterDescURL;
                            });
                        }

                    } else {
                        $("#pDiyDesc").show();
                    }
                }
            }

        });
    },
    gotoOBC: function (message) {
        var url = $domain + $mid + "/OBC?callbackUrl=" + encodeURIComponent(location.href);
        ui_ctrl.mcDialog(message, "去开卡", function () {
            app.gotoPage(url);
        })
    },
    GetscanType: function (type) {
        //控制拍照积分按钮和扫码积分按钮的显示和隐藏
        switch (type) {
            case 1:
                $(".upload_ipt").show();
                $("#applyRecord").show();
                $("#scanQRCode").hide();
                break;
            case 2:
                $(".upload_ipt").hide();
                $("#scanQRCode").show();
                break;
            default:
                $(".upload_ipt").show();
                $("#applyRecord").show();
                $("#scanQRCode").show();
                break;
        }
    },
    init: function () {

        //需要兼容之前的  如果不传参数  就直接从后台取数
        if (scanType <= 0) {
            invokeAPI($SiteDomain_API + "User/GetSelfIntegralGuide", { MallID: $mid }, {
                successCallback: function (res) {
                    if (res.m == 1) {
                        if (res.d.IsScanBonus && res.d.IsPhotoBonus) {
                            scanType = 3;
                        }
                        else if (res.d.IsScanBonus) {
                            scanType = 2;
                        }
                        else if (res.d.IsPhotoBonus) {
                            scanType = 1;
                        }
                    }
                    else {
                        scanType = 3;
                    }
                    SelfIntegral.GetscanType(scanType);
                }
            });
        }
        else {
            SelfIntegral.GetscanType(scanType);
        }

        //页面元素赋值
        SelfIntegral.getMallCard();

        //扫码积分配置
        SelfIntegral.getConsumeConfig();

        //我的积分跳转到积分详情
        $(document).tapDelegate("#myBonus", function () {
            var url = $domain + $mid + "/Point/List";
            app.gotoPage(url);
        });

        //跳转到拍照申请记录
        $(document).tapDelegate("#applyRecord", function () {
            var url = domain + $mid + "/ApplyRecord";
            app.gotoPage(url);
        });

        //跳转到拍照申请记录
        $(document).tapDelegate("#selfintegralGuide", function () {
            var url = domain + $mid + "/SelfintegralGuide";
            app.gotoPage(url);
        });

        //扫码积分
        $(document).tapDelegate("#scanQRCode", function () {
            if ($IsFromApp) {
                appNative.device.qrScan('ui_ctrl.scanQRCodeSuccess');
            }
            else {//调用微信自带的扫码功能
                mp.scanQRCode(1);
            }
        });

        //初始化图片上传
        var _type = getUrlParam('_type');
        var _html = '<div class="appCre"><div class="mask"style="display: block"></div><div class="appCre-pop"><div class="appCre-chose"><ul><li class="Cre">拍照</li><li class="Album">相册</li></ul></div><button class="appCre-exit">取消</button></div></div>';

        if (_type == 1 || _type == 2) {
            $('html').on('click', '.appCre .Cre', function () {
                $('.appCre').remove();
                MallcooJavaScriptInterface.opendCamera('opendCamera', '0');
                zloading = $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
            });
            $('html').on('click', '.appCre .Album', function () {
                $('.appCre').remove();
                MallcooJavaScriptInterface.openAlbum('openAlbum', '0');
                zloading = $.Zebra_Dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
            });
            $('html').on('click', '.appCre .appCre-exit', function () {
                $('.appCre').remove();
            });

            $('#files').bind("click", function () {
                var _this = this;
                $('body').append(_html);
                window.openAlbum = function (dataURL) {
                    if (!dataURL) { zloading.close(); return }
                    uploadImage(dataURL)
                }
                window.opendCamera = function (dataURL) {
                    if (!dataURL) { zloading.close(); return }
                    uploadImage(dataURL)
                }
                return false;
            });
        }else {
            $('#files').makeThumb({
                min: 1500,
                success: function (dataURL) {
                    uploadImage(dataURL)
                }
            })
        }
    }
}
var zloading;

function IsUploadUserInfo(res1) {
    var imageUrl = res1.filePath;
    var bonusImgList = [];
    bonusImgList.push(imageUrl);
    invokeAPI($SiteDomain_API + 'user/IsUploadUserInfo', { MallID: _mid }, {
        successCallback: function (res2) {
            if (res2.m == 1) {
                if (res2.d) {// 跳转到用户资料页面
                    app.gotoPage($domain + $mid + "/UserInfoSubmit?scanType=" + scanType + "&PosTicketPhoto=" + imageUrl);
                }
                else {// 直接返回成功
                    invokeAPI($SiteDomain_API + 'user/RegisterPosTicket', { MallID: _mid, PosTicketPhotoList: bonusImgList }, {
                        successCallback: function (res) {
                            if (res.m == 1) {
                                app.gotoPage($domain + $mid + "/SelfIntegralOK?scanType=" + scanType);
                            }
                        },
                        errorCallback: function (res) {
                            //如果没有会员卡的话，就跳转到开卡页面
                            if (res.m == 403) {
                                SelfIntegral.gotoOBC(res.e);
                            }
                            else {
                                ui_ctrl.showError(errMsg(res.e));
                            }
                        },
                        showLoadingFun: function () { }
                    });
                }

            }
        }, errorCallback: function (res) { }, showLoadingFun: function () { }
    })

}

function uploadImage(base64data) {
    zloading && zloading.close();
    File.UploadBase64("1.jpg", File.Img_folder, base64data, {
        successCallback: function (res) {
            IsUploadUserInfo(res);
        },
        hideLoadingFun: function () {
            document.getElementById('files').value = null;
            lib.hideLoading && lib.hideLoading();
        }
    });
}

//拍照积分
function getUrlParam(name) {
    var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
    var r = window.location.search.substr(1).match(reg);
    if (r != null) return unescape(r[2]); return null;
}

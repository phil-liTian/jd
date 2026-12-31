;
/*********************** 账户设置 *************************/

var userInfoUrl = $SiteDomain + $mid + '/info';//账户设置
var cardNo = '';
var isChangeAccount = false;//是否允许更换账号
//更新会员资料
var updateCardUrl = $SiteDomain + $mid + '/CardInfo';
var isGraphicVcode = false; //是否显示图形验证码
var graphicVCode = '';//图形验证码

app.onReady(function () {
    //if ($IsFromMp) {
    //    $('#updatePwd').hide();
    //}
    userInfo.getUserInfo();
});

//更新会员资料
$('#updateCard').tapDelegate(function () {
    app.gotoPage(updateCardUrl);
    //if (cardNo) {

    //} else {
    //    ui_ctrl.mcDialog('未开通会员卡，是否去开通？', '确定', function () { app.gotoPage(obcUrl) }, '取消')
    //}
})

var strUID, strAvatar, strUserName, strNickName, strGender, strMobile, strPwd;

var userInfo = {
    mobile: "",
    getUserInfo: function () {
        var requestData = { MallID: _mid };
        invokeAPI($SiteDomain_API + "user/GetUserAndMallcardSetting", requestData, {
            successCallback: function (res) {
                //console.log(res)
                if (res.m == 1) {
                    $('#infoDiv').show();
                    cardNo = res.d.CardNo;
                    strUID = res.d.ID;
                    strAvatar = res.d.Avatar;
                    //var strAvatar46 = user_global.getAvatar(strAvatar); //util.formatImgUrl(strAvatar, 300, 300, 1);
                    var strAvatar150 = user_global.getAvatar('imgAvatar', strAvatar);// util.formatImgUrl(strAvatar, 150 * 2, 150 * 2, 1);
                    strUserName = res.d.Name;
                    strNickName = res.d.NickName;
                    strGender = res.d.Gender;
                    strMobile = res.d.Mobile;
                    isThirdCRM = res.d.IsThirdCRM;

                    if (strMobile) {
                        $('#bindMobile').hide();
                        if (res.d.IsAllowChangeMobile) {
                            $('#changeMobile').show();
                        }
                    } else {
                        $('#changeMobile').hide();
                    }

                    console.log(!res.d.IsWXCreatUser && res.d.IsChangeAccount);
                    //不是默认生成用户 且 是否允许更换账号
                    if (!res.d.IsWXCreatUser && res.d.IsChangeAccount) {
                        isChangeAccount = true;
                        $('#changeAccount').show();
                    }

                    //if (!util.isNullOrEmpty(strAvatar150)) {
                    //    var bg_mg = "background-image:url(" + strAvatar150 + ")!important";
                    //    $('#imgAvatar').attr('style', bg_mg);
                    //}
                    //else {
                    //    $('#imgAvatar').addClass('pic-defalut')
                    //}

                    //$('#imgAvatar').attr('src', strAvatar150);
                    $('#result').attr('src', strAvatar150);//编辑头像
                    $('#userName').text(strUserName);
                    $('#txtName').val(strUserName);//设置姓名
                    $('#nickName').text(strNickName);
                    $('#txtNickName').val(strNickName);//设置昵称
                    $('#spanGender').attr('data-gender', strGender);
                    $('#hdGender').val(strGender);//设置性别
                    userInfo.getGender();
                    userInfo.showGender();
                    if (!util.isNullOrEmpty(strMobile)) {
                        //userInfo.mobile = strMobile; //用户手机号从cookie中读取
                        var userinfocookie = util.getCookie('_userInfo');
                        if (userinfocookie) {
                            var userinfoarr = userinfocookie.split('=');
                            if (userinfoarr.length >=2) {
                                userInfo.mobile = userinfoarr[1];
                            }
                        }
                        var arrMobile = strMobile.split('-');
                        var showMobile = '';
                        if (arrMobile.length > 1) {
                            showMobile = '+';
                            for (var i in arrMobile) {
                                if (arrMobile.length - 1 != i) {
                                    showMobile += arrMobile[i] + ' ';
                                } else {
                                    showMobile += arrMobile[i].substring(0, 3) + "****" + arrMobile[i].substring(7);
                                }
                            }
                        } else {
                            showMobile = '+86 ' + strMobile.substring(0, 3) + "****" + strMobile.substring(7);
                        }
                        $('#mobile').val(showMobile);
                        $('#changMobile_mobile').html(showMobile);
                        $('#mobile').attr("readonly", "readonly");
                    } else {
                        $('#passwardrest').hide();
                    }
                    if (!res.d.IsHasPwd) {//是否需要修改密码
                        $('#updatePwd').hide();
                    }
                }
            }
        });
    },
    getGender: function () {
        /* 性别 begin */
        var gender = $("#spanGender").data('gender');
        if (gender == "1") {
            $("#spanGender").html("男");
        }
        else if (gender == "2") {
            $("#spanGender").html("女");
        }
        else {
            $("#spanGender").html("不明");
        }
        /* 性别 end */
    },
    showGender: function () {
        var g = $("#hdGender").val();
        if (g == "2") {
            $("#spanGirl").removeClass("icon-sinradio").addClass("icon-sinradiocur");
            $("#spanBoy").removeClass("icon-sinradiocur").addClass("icon-sinradio");
        }
        else if (g == "1") {
            $("#spanBoy").removeClass("icon-sinradio").addClass("icon-sinradiocur");
            $("#spanGirl").removeClass("icon-sinradiocur").addClass("icon-sinradio");
        }
    }
}

//退出登录
$('#loginout').live('click', function () {
    app.redirectUrl(loginOutUrl);
    //location.href = loginOutUrl;
})

//切换账号
$('#changeAccount').tapDelegate(function () {
    if (isChangeAccount) {
        app.gotoPage($SiteDomain + $mid + '/changeaccount?redirectUrl=' + encodeURIComponent(location.href));
    } else {
        ui_ctrl.mcDialog('暂不支持切换账号')
    }
})

//ID: strUID, Avatar: strAvatar, Name: strUserName, NickName: strNickName, Gender: strGender, Mobile: strMobile
/*********************** 头像 *************************/
function clip() {
    this.size = 150; // 裁切宽高
    this.init();
    this.posX = 0;
    this.posY = 0;
    this.lastPosX = 0;
    this.lastPosY = 0;
    this.scale = 1;
    this.last_scale = 1;
    this.min = 1;
    this.r_w = 1 / 2; //视口中心点到左端与总宽度比率
    this.r_h = 1 / 2;
}
function getUrlParam(name) {
    var reg = new RegExp("(^|&)" + name + "=([^&]*)(&|$)");
    var r = window.location.search.substr(1).match(reg);
    if (r != null) return unescape(r[2]); return null;
}
var _type = getUrlParam('_type');
var _html = '<div class="appCre"><div class="mask"style="display: block"></div><div class="appCre-pop"><div class="appCre-chose"><ul><li class="Cre">拍照</li><li class="Album">相册</li></ul></div><button class="appCre-exit">取消</button></div></div>';
clip.prototype = {
    init: function () {
        var _this = this;
        var $file = $('#files2');
        if ($IsFromApp) {
            $('body').on('click', '.appCre .Cre', function () {
                $('.appCre').remove();
                MallcooJavaScriptInterface.opendCamera('opendCamera', '1');
                zloading = _this.dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
            });
            $('body').on('click', '.appCre .Album', function () {
                $('.appCre').remove();
                MallcooJavaScriptInterface.openAlbum('openAlbum', '1');
                zloading = _this.dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
            });
            $('body').on('click', '.appCre .appCre-exit', function () {
                $('.appCre').remove();
            });
            window.opendCamera = function (dataURL) {
                //console.log(dataURL);
                if (!dataURL) { zloading.close(); return }
                var b64 = dataURL.substring(dataURL.indexOf(",") + 1);
                File.UploadBase64("11.jpg", File.Img_folder, b64, {
                    successCallback: function (res) {
                        invokeAPI($SiteDomain_API + "user/UpdateUser", { ID: strUID, Avatar: $DynamicImgFolder + "/" + res.filePath, MallID: _mid }, {
                            successCallback: function () {
                                app.appPageRefresh(userInfoUrl);
                                //app.gotoPage(userInfoUrl);
                            }
                        })
                    },
                    errorCallback: function (res) {
                        $mcDialog(res.err);
                    }
                })
                zloading.close();
            }
            window.openAlbum = function (dataURL) {
                if (!dataURL) { zloading.close(); return }
                var b64 = dataURL.substring(dataURL.indexOf(",") + 1);
                File.UploadBase64("11.jpg", File.Img_folder, b64, {
                    successCallback: function (res) {
                        invokeAPI($SiteDomain_API + "user/UpdateUser", { ID: strUID, Avatar: $DynamicImgFolder + "/" + res.filePath, MallID: _mid }, {
                            successCallback: function () {
                                app.appPageRefresh(userInfoUrl);
                                //app.gotoPage(userInfoUrl);
                            }
                        })
                    },
                    errorCallback: function (res) {
                        $mcDialog(res.err);
                    }
                })
                zloading.close();
            }
            $file.click(function () {
                $('body').append(_html);
                return false;
            });
        } else {
            $file.makeThumb({
                width: 1000,
                height: 1000,
                //mark: {padding: 5, src: 'mark.png', width: 30, height: 30},
                success: function (dataURL, tSize, file, sSize, fEvt) {
                    var thumb = new Image();
                    thumb.src = dataURL;
                    // 可以得到图片名, 高度等信息, 用来做一些判断, 比如图片大小是否符合要求等..
                    var zloading = _this.dialog('', { buttons: false, show_close_button: false, modal: false, custom_class: 'ZebraDialog_loading' });
                    $('#uploadFrame').show();
                    var img = new Image(), scale;
                    img.src = dataURL;
                    img.alt = file.name;
                    img.id = 'clip_img';

                    img.addEventListener('load', setupCanvases, false);
                    function setupCanvases() {
                        zloading.close();
                        var size = _this.size,
                            w1 = _this.w1 = parseInt(img.width),
                            h1 = _this.h1 = parseInt(img.height),
                            w = _this.w = parseInt($('#frame').width()),
                            h = _this.h = parseInt($('#frame').height());
                        _this.gap_w = (w - size) / 2;
                        _this.gap_h = (h - size) / 2;
                        document.getElementById('preview').appendChild(img);
                        var _min_scale_w = size / w1,
                            _min_scale_h = size / h1;
                        if (w1 / h1 < 1) {
                            // 宽度小于高度, 以高度为放缩基点
                            // 满足最小宽度的情况下，尽可能放缩高度
                            scale = h / h1;
                            // 如果以高度放缩 造成宽度小于裁切框,重新调整比例 满足不小于裁切框
                            // 高度不足size时,以宽
                            if (h1 < size) {
                                scale = _min_scale_w;
                            }
                            if (scale * w1 < size) {
                                scale = _min_scale_w;
                            }
                            _this.scale = scale;
                            // 满足最小不能小于 size,所以只能缩小最小的边，与scale的模式 相反
                            _this.min = _min_scale_w;
                            _this.posX = _this.lastPosX = (w - w1 * scale) / 2;
                        } else {
                            // 高度小于宽度
                            scale = w / w1;
                            if (w1 < size) {
                                scale = _min_scale_h;
                            }
                            if (scale * h1 < size) {
                                scale = _min_scale_h;
                            }
                            _this.scale = scale;
                            _this.min = _min_scale_h;
                            _this.posY = _this.lastPosY = (h - h1 * scale) / 2;
                        }
                        _this.show('transformend');
                        _this.multitouch();
                        $('#files2').val('');
                    }
                    var title = file.name;
                }
            });
        }
        //保存
        $('#clip').bind('click', function () {
            _this.draw();
            _this.reset();
        })
        //取消
        $('#cancel').click(function () {
            _this.reset();
        })
        function bind(object, fun, args) {
            var args = Array.prototype.slice.call(arguments).slice(2);
            return function () {
                return fun.call(object, this);
            }
        }
    },
    loadImage: function (url, callback) {
        var img = new Image(); //创建一个Image对象，实现图片的预下载
        img.onload = function () {
            img.onload = null;
            callback(img);
        }
        //appNative.pageRefresh(userInfoUrl);
        img.src = url;
    },
    draw: function () {
        var img = document.querySelector('#clip_img'),
            size = this.size,
            scale = this.scale;
        if (!img) { return false }
        var w = this.w, h = this.h, w1 = this.w1, h1 = this.h1,
            pos = this.getViewPortPos(),
            x1 = pos.x,
            y1 = pos.y,
            Zsize = size / scale;
        var canvas;
        if (!canvas) {
            canvas = document.createElement('canvas');
            canvas.width = size;
            canvas.height = size;
        }
        ctx = canvas.getContext('2d');
        ctx.clearRect(0, 0, size, size);
        ctx.drawImage(img, x1, y1, Zsize, Zsize, 0, 0, size, size);
        var imgData = canvas.toDataURL();

        document.querySelector('#result').src = imgData
        var b64 = imgData.substring(imgData.indexOf(",") + 1);
        File.UploadBase64("11.jpg", File.Img_folder, b64, {
            successCallback: function (res) {
                invokeAPI($SiteDomain_API + "user/UpdateUser", { ID: strUID, Avatar: $DynamicImgFolder + "/" + res.filePath, MallID: _mid }, {
                    successCallback: function () {
                        app.appPageRefresh(userInfoUrl);
                        //app.gotoPage(userInfoUrl);
                    }
                })
            },
            errorCallback: function (res) {
                $mcDialog(res.err);
            }
        })



        //$.post("/" + _mid + "/service/UploadBase64", { data: b64 },
        //           function (data, textStatus) {
        //               if (data.success) {
        //                   console.log(data)
        //                   invokeAPI("user/UpdateUser", { ID: strUID, Avatar: $DynamicImgFolder + "/" + data.filePath, MallID: _mid }, {
        //                       successCallback: function () {
        //                           location.href = userInfoUrl; //'/' + _mid + '/user/userinfo';
        //                       }
        //                   })
        //               }
        //               else {
        //                   $mcDialog(data.message);
        //               }
        //           }, "json");
    },
    multitouch: function () {
        var _this = this;

        var hammertime = Hammer(document.getElementById('frame'), {
            transform_always_block: true,
            drag_block_horizontal: true,
            drag_block_vertical: true,
            drag_min_distance: 0
        });
        hammertime.on('touch drag dragend transform transformend', function (ev) {
            manageMultitouch(ev);
        });

        function manageMultitouch(ev) {
            switch (ev.type) {
                case 'drag':
                    _this.posX = ev.gesture.deltaX + _this.lastPosX;
                    _this.posY = ev.gesture.deltaY + _this.lastPosY;
                    break;

                case 'transform':
                    _this.scale = Math.max(_this.min, Math.min(_this.last_scale * ev.gesture.scale, 100));
                    //以容器为中心点,放大后左半边的位移等于(中心点坐标-放大后左边大小)
                    var getPos = _this.getPosTransform();
                    _this.posX = getPos.x;
                    _this.posY = getPos.y;
                    break;
            }
            _this.show(ev.type);
        }
    },
    show: function (type) {
        var matrix = 'matrix(' + this.scale + ',0,0,' + this.scale + ',' + this.posX + ',' + this.posY + ')';
        document.querySelector('#preview').style.webkitTransform = matrix;
        if (type == "dragend" || type == "transformend") {
            this.lastPosX = this.posX;
            this.lastPosY = this.posY;
            this.last_scale = this.scale;

            // r_w,r_h 以视口中心点为基点,计算左侧占比
            var r = this.getPosRatio(this.scale);
            this.r_w = r.r_w;
            this.r_h = r.r_h;
            this.autoFill();
        }
    },
    autoFill: function () {
        var gap_w = this.gap_w,
            gap_h = this.gap_h,
            flag = false,
            x_w = gap_w - (this.w1 * this.last_scale - this.size),
            x_h = gap_h - (this.h1 * this.last_scale - this.size);
        if (this.posX > gap_w) {
            this.posX = gap_w;
            flag = true;
        }
        if (this.posX < x_w) {
            this.posX = x_w;
            flag = true;
        }

        if (this.posY > gap_h) {
            this.posY = gap_h;
            flag = true;
        }
        if (this.posY < x_h) {
            this.posY = x_h;
            flag = true;
        }

        if (flag) {
            this.show('transformend')
        }
    },
    // 裁切框左上角x,y
    getViewPortPos: function () {
        // 视口中心点的左侧占比*总长度 等于 视口中心x,y
        return {
            x: this.w1 * this.r_w - this.size / 2 / this.scale,
            y: this.h1 * this.r_h - this.size / 2 / this.scale
        }
    },
    // img位移x,y
    getPosTransform: function () {
        var w1 = this.w1,
            h1 = this.h1,
            w = this.w,
            h = this.h,
            scale = this.scale;
        return {
            x: (w / 2 - w1 * this.r_w * scale),
            y: (h / 2 - h1 * this.r_h * scale)
        }
    },
    // 获取位移比率,以容器中心点为基点,放大后左半边的占比(中心点+左位移 除以 总大小)
    getPosRatio: function () {
        var w1 = this.w1,
            h1 = this.h1,
            w = this.w,
            h = this.h,
            scale = this.scale;
        return {
            r_w: (w / 2 - this.posX) / (w1 * scale),
            r_h: (h / 2 - this.posY) / (h1 * scale)
        }
    },
    // 重置
    reset: function () {
        this.posX = 0;
        this.posY = 0;
        this.lastPosX = 0;
        this.lastPosY = 0;
        $('#uploadFrame').hide();
        $('#preview').empty();
        $('#preview').css({ '-webkit-transform': 'none' });
    },
    // 消息提示
    dialog: function (str, json) {
        return new $.Zebra_Dialog(str, json);
    }
}

/*********************** 昵称 *************************/
$('#saveNickName').live('click', function () {
    var nName = $('#txtNickName').val();
    if (util.isNullOrEmpty(nName)) {
        lib.showError("请输入昵称");
        return false;
    }
    var postData = { ID: strUID, NickName: nName, MallID: _mid };
    invokeAPI($SiteDomain_API + "user/UpdateUser", postData, {
        successCallback: function (res) {
            app.gotoPage(userInfoUrl);
            //app.backPage();
            //history.go(-1);
            //location.href = userInfoUrl;
        }
    });
});

/*********************** 密码 *************************/
$('#savePwd').live('click', function () {
    var oPwd = $('#txtOld').val();
    var nPwd = $('#txtNew').val();
    if (util.isNullOrEmpty(oPwd) || util.isNullOrEmpty(nPwd)) {
        lib.showError("请输入密码");
        return false;
    }
    //if (nPwd.length < 6 || nPwd.length > 18) {
    //    lib.showError("请输入6到18位的密码");
    //    return false;
    //}请输入 6-20 位数字、字母或者数字与字母组合的密码。
    if (!util.isPwd(nPwd)) {
        ui_ctrl.showTip("请输入 6-20 位字数字与母组合的密码。");
        return false;
    }
    var postData = { MallID: $mid, Pwd: nPwd, OldPwd: oPwd, NotGraphicVCode: true };
    invokeAPI($SiteDomain_API + "user/UpdateUserPwd", postData, {
        successCallback: function (res) {
            app.gotoPage(userInfoUrl);
            //app.backPage();
            //history.go(-1);
            //location.href = userInfoUrl;
        }
    });
})

/*********************** 根据手机号 修改密码 *************************/
util.setLocalData('GraphicVcodeKeyword_' + $mid, '');
function fillPasswordRest() {
    url = $SiteDomain_Home_API + "MallConfig/GetByMallID";
    data = { MallID: _mid }
    invokeAPI(url, data, {
        successCallback: function (res) {
            isGraphicVcode = res.d.IsRegVerifiCode;
            //显示图形验证码
            if (isGraphicVcode) {
                $('#graphicVcodeBox').show();
                getGraphicVcode();
            }
        }
    });
}

//获取图形验证码
$(document).tapDelegate('#graphicVcodePic', function () {
    getGraphicVcode();
})

//var rMobile = '';
/* 获取手机验证码 */
$('#get_code').click(function () {
    getCode();
    //checkGraphicVcode();
    //if (!isGraphicVcode) {
    //    getCode();
    //}
})
//获取图形验证码
function getGraphicVcode() {
    url = $SiteDomain_API + "GraphicVcode/Get";
    data = { MallID: _mid, Width: 60, Height: 30, Scene: 2, Type: 2 }
    invokeAPI(url, data, {
        successCallback: function (res) {
            util.setLocalData('GraphicVcodeKeyword_' + $mid, res.d.Keyword);
            $('#icode').attr('src', res.d.Image);
        }
    });
}

//验证图形验证码
function checkGraphicVcode() {
    //显示图形验证码
    if (isGraphicVcode) {
        graphicVCode = $('#codeinput').val();
        if (util.isNullOrEmpty(graphicVCode)) {
            lib.showError("请输入验证字符");
            $("#codeinput").parent().addClass("errorbor");
            return false;
        } else {
            $("#codeinput").parent().removeClass("errorbor");
        }
        //flagGraphicVcode = true;
        var url = $SiteDomain_API + "GraphicVcode/CheckWeb";
        var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
        data = { MallID: _mid, Scene: 2, Type: 2, Keyword: keyword, VCode: graphicVCode }
        invokeAPI(url, data, {
            successCallback: function (res) {
                $("#codeinput").parent().removeClass("errorbor");
                getCode();
            },
            errorCallback: function (res) {
                ui_ctrl.showTip("图形验证码错误或已过期，请刷新后重新输入");
                $("#codeinput").parent().addClass("errorbor");
            }
        });
    }
}

//获取手机验证码
function getCode() {
    if (isGraphicVcode) {
        graphicVCode = $('#codeinput').val();
        if (util.isNullOrEmpty(graphicVCode)) {
            lib.showError("请输入验证字符");
            $("#codeinput").parent().addClass("errorbor");
            return false;
        } else {
            $("#codeinput").parent().removeClass("errorbor");
        }
    }
    var url = $SiteDomain_API + "user/getcode";
    var keyword = util.getLocalData('GraphicVcodeKeyword_' + $mid);
    var postData = { Mobile: userInfo.mobile, MallID: $mid, SMSType: 4, Scene: 2, GraphicType: 2, Keyword: keyword, GraphicVCode: graphicVCode };
    invokeAPI(url, postData, {
        successCallback: function (res) {
            global.countdown("get_code");
            lib.showError("验证码发送成功")
        }, errorCallback: function (err) {
            if (err.m == 332) {//验证字符错误，请刷新后重新输入
                ui_ctrl.showTip("图形验证码错误或已过期，请刷新后重新输入");
                $("#codeinput").parent().addClass("errorbor");
                return false;
            } else if (err.m == 1801) {
                $('#codeinput').val('');
                $('#code').val('');
                getGraphicVcode();
            }
            ui_ctrl.showTip(err.e);
            return false;
        }
        //showLoadingFun: function () {
        //    lib.showLoadingEvent();
        //}, hideLoadingFun: function () {
        //    lib.hideLoadingEvent();
        //}
    });
}

$('#btnRest').click(function () {
    // rMobile = $('#mobile').val();
    //if (util.isNullOrEmpty(rMobile) || !util.isMobile(rMobile)) {
    //    lib.showError("请输入正确的手机号");
    //    $("#mobile").parent().addClass("errorbor");
    //    return false;
    //}

    if (isGraphicVcode) {
        //图形验证码
        graphicVCode = $('#codeinput').val();
        if (util.isNullOrEmpty(graphicVCode)) {
            lib.showError("请输入验证字符");
            $("#codeinput").parent().addClass("errorbor");
            return false;
        } else {
            $("#codeinput").parent().removeClass("errorbor");
        }
    }

    var code = $('#code').val();
    if (util.isNullOrEmpty(code)) {
        lib.showError("请输入正确的验证码");
        $("#code").parent().addClass("errorbor");
        return false;
    } else {
        $("#code").parent().removeClass("errorbor");
    }
    var pwd = $('#pass').val();
    if (util.isNullOrEmpty(pwd)) {
        lib.showError("请输入您的密码");
        $("#pass").parent().addClass("errorbor");
        return false;
    } else {
        $("#pass").parent().removeClass("errorbor");
    }
    //if (pwd.length < 6 || pwd.length > 18) {
    //    lib.showError("请输入6到18位的密码");
    //    return false;
    //}请输入 6-20 位数字、字母或者数字与字母组合的密码。
    if (!util.isPwd(pwd)) {
        ui_ctrl.showTip("请输入 6-20 位数字与字母组合的密码。");
        return false;
    }
    var postData = { MallID: $mid, Pwd: pwd, Mobile: userInfo.mobile, VCode: code, SMSType: 4, Keyword: util.getLocalData('GraphicVcodeKeyword_' + $mid), Scene: 2, GraphicType: 2, GraphicVCode: graphicVCode };
    invokeAPI($SiteDomain_API + "user/UpdateUserPwd", postData, {
        successCallback: function (res) {
            app.gotoPage(userInfoUrl);
            //history.go(-1);
            //location.href = userInfoUrl;
        },
        errorCallback: function (res) {
            ui_ctrl.showTip(res.e);
            if (res.m == 2203 || res.m == 1801) {
                $('#codeinput').val('');
                $('#code').val('');
                getGraphicVcode();
            }
        }
        //showLoadingFun: function () {
        //    lib.showLoadingEvent();
        //}, hideLoadingFun: function () {
        //    lib.hideLoadingEvent();
        //}
    });
})
//输入验证码不能是汉字和空格、特殊符号
function check_zh(obj) {
    obj.value = obj.value.replace(/[\u4E00-\u9FA5]|[\uFE30-\uFFA0]/g, '')  //汉字
    obj.value = obj.value.replace(/^ +| +$/g, ''); //空格
    obj.value = obj.value.replace(/[^u4e00-u9fa5w]/g,'') //特殊符号
} 

//验证符
var flag = true;
$('#codeinput').on('compositionstart', function () {
    flag = false;
})
$('#codeinput').on('compositionend', function () {
    flag = true;
})
$('#codeinput').on('input', function () {
    setTimeout(function () {
        if (flag) {
            var val = $('#codeinput').val();
            $('#codeinput').val(val.match(/^[A-Za-z0-9]+$/g))
        }
    }, 0)
})

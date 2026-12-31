;
/****************** 单页程序（处理hash，浏览历史api） ********************/
var global_rootUrl = 'a/user';
var Hash = {
    onChange: function () {
        log('hashchange, ignore:' + ignoreHashChange);
        if (ignoreHashChange)
            ignoreHashChange = false;
        else {
            pageParams = null;

            var pageID = Params.get(pageIDParam);
            if (pageID == null)
                pageID = startPageID;

            log('calling setup');
            Page.setup(pageID, true);
        }
    },
    setParams: function (paramsObj, mergeWithExistingParams) {
        mergeWithExistingParams = mergeWithExistingParams === true;
        var hash = this.getWindowHash();
        var params = hash == '' ? [] : hash.split("&");
        var newParams = paramsObj;
        var paramsOrder = [];

        var paramsArr = [];

        if (mergeWithExistingParams) {
            for (var paramIndex = 0, paramCount = params.length; paramIndex < paramCount; paramIndex++) {
                var param = params[paramIndex];
                var eqIndex = param.indexOf("=");
                var hasValue = eqIndex != -1;
                if (hasValue) {
                    var paramValue = param.substring(eqIndex + 1);
                    var paramName = param.substring(0, eqIndex);
                }
                else {
                    var paramName = param;
                    var paramValue = null;
                }

                //need to keep the same hash order, so we'll just store the order for now
                paramsOrder.push(paramName);

                if (newParams[paramName] == null) {
                    newParams[paramName] = paramValue;
                }
            }

            //use the order we discovered to add the params to the hash
            for (var paramIndex = 0, paramCount = paramsOrder.length; paramIndex < paramCount; paramIndex++) {
                var paramName = paramsOrder[paramIndex];
                if (newParams[paramName] != '')
                    paramsArr.push(paramName + '=' + newParams[paramName]);
                else
                    paramsArr.push(paramName);

                delete newParams[paramName];
            }
            for (var paramName in newParams) {
                if (newParams[paramName] != '')
                    paramsArr.push(paramName + '=' + newParams[paramName]);
                else
                    paramsArr.push(paramName);
            }
        }
        else {
            for (var paramName in newParams) {
                if (newParams[paramName] != '')
                    paramsArr.push(paramName + '=' + newParams[paramName]);
                else
                    paramsArr.push(paramName);
            }
        }

        var updatedHash = paramsArr.join("&");
        if (window.location.hash != ('#' + updatedHash))
            ignoreHashChange = true;

        window.location.hash = updatedHash;
    },
    getWindowHash: function () {
        return window.location.hash.substring(1); //remove # prefix
    },
    clear: function () {
        window.location.hash = '';
    }
};
var Params = {
    clearAll: function () {
        Hash.clear();
        pageParams = null;
    },
    getAll: function (hash) {
        var params = hash.split("&");
        var pageParams = {};
        for (var paramIndex = 0, paramCount = params.length; paramIndex < paramCount; paramIndex++) {
            var param = params[paramIndex];
            if (param != "") {
                var paramNameEnd = param.indexOf("=");
                if (paramNameEnd == -1)
                    paramNameEnd = param.length;

                var paramName = param.substring(0, paramNameEnd);
                paramName = decodeURIComponent(paramName);

                var paramValue = param.substring(paramNameEnd + 1);
                paramValue = decodeURIComponent(paramValue);

                pageParams[paramName] = paramValue;
            }
        }

        return pageParams;
    },
    get: function (hash, paramName) {
        var pageParams = this.getAll(hash);
        return pageParams[paramName];
    },
    set: function (paramsObj, mergeWithExistingParams) {
        Hash.setParams(paramsObj, mergeWithExistingParams);
    }
};

function bbSPA() {
};
var bbSPAProto = bbSPA.prototype;
bbSPAProto._getDefaultHash = function () {
    return window.location.hash;
};
bbSPAProto._parseHash = function (hash) {
    return hash.split("#")[1];
};
bbSPAProto._fnPopStateHandler = function (d, target) {
    var that = this;
    var query = this._getDefaultHash();
    if (!query) {
        //var d = '#p=checkmobile';
        this._addToHistory(d, true);
        that._showContent(d);
    }
    else {
        that._showContent(query);
    }
};
bbSPAProto._showContent = function (action, flag) {
    var that = this;
    this._loadContent(action, function (data) {
        that._renderContent(data);
        if (flag != false && action.substring(1) != Hash.getWindowHash()) {
            that._addToHistory(action, false);
        }
    });
};
bbSPAProto._loadContent = function (url, callback) {
    url = url.substring(1);
    var p = Params.get(url, 'p');
    var para = Params.getAll(url);
    //var domain = location.origin.toLocaleLowerCase();
    //if (!domain.indexOf('user')) {
    //    domain = domain + global_rootUrl;
    //}
    var domain = user_global.getDomain();
    var url = domain + _mid + '/' + p;
    //switch (p) {
    //    case 'checkmobile':
    //        var url = '/' + _mid + '/' + p;
    //        break;
    //    default:
    //        break;
    //}
    return $.ajax({
        url: url,
        type: "get",
        data: para,
        success: function (res) {
            callback(res)
        },
        error: function () {
            throw new Error("load content error !");
        }
    });
};
bbSPAProto._renderContent = function (text) {
    $('#loadPage').html(text)
};
bbSPAProto._addToHistory = function (hash, noState) {
    var stateObj = {
        hash: hash
    };
    if (noState) {
        window.history.replaceState(stateObj, "", hash);
    }
    else {
        window.history.pushState(stateObj, "", hash);
    }
};
bbSPAProto._isSupportH5History = function () {
    return !!("pushState" in window.history);
};
bbSPAProto.init = function () {
    var that = this;
    if (!this._isSupportH5History()) {
        throw new Error("Not Support H5 History API !");
    }
    $(document).bind('click', function (e) {
        var tar = e.target,
        $tar = $(tar),
        $a = $tar.closest('[data-type=a]'),
        $back = $tar.closest('[data-type=back]');
        if ($a.length) {
            var rh = $a.data('replace-ahref');
            var href = $a.data("ahref");
            var flag = $a.data('push') || true;
            if (!!rh) {
                window.history.replaceState(null, '', rh);
            }
            if (href != undefined && href != "") {
                that._showContent(href, flag);
            }
            return false;
        }
        // 回退
        if ($back.length) {
            history.go(-1);
        }
    })
    window.addEventListener('load', function () {
        setTimeout(function () {
            window.addEventListener('popstate', function () {
                spa._fnPopStateHandler();
            });
        }, 0);
    });
};

var user_global = {
    getAvatar: function ($docName, avatar) {
        var bg_mg = '';
        if (!util.isNullOrEmpty(avatar)) {
            if (avatar.indexOf('http://') == 0) {
                bg_mg = avatar.replace("http:", "");
                $('#' + $docName).attr('style', 'background-image:url(' + bg_mg + ')');
                return;
            } else if (avatar.indexOf('https://') == 0) {
                bg_mg = avatar;
                $('#' + $docName).attr('style', 'background-image:url(' + bg_mg + ')');
                return;
            } else {
                if (avatar.indexOf('mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png') > -1) {
                    $('#' + $docName).addClass('pic-default');
                    return;
                }
                bg_mg = "background-image:url(" + util.formatImgUrl(avatar, 300, 300) + ")!important";
                $('#' + $docName).attr('style', bg_mg);
                return;
            }
        } else {
            bg_mg = util.formatImgUrl('mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png');
            $('#' + $docName).addClass('pic-default');
            $('#' + $docName).attr('style', bg_mg);
        }
    },
    //获取当前域名（http://user.m.mallcoo.cn  or http://m.mallcoo.cn/a/user）
    getDomain: function () {
        var domain = location.origin.toLocaleLowerCase();
        if (domain.indexOf('user') < 0) {
            domain = domain + '/' + global_rootUrl;
        }
        return domain + '/';
    },
    setUserInfoCookie: function (key, value) {
        var arrInfo = util.queryStringToObj(util.getCookie($Cookie_UserInfo));
        if (key && value) {
            if (arrInfo) {
                arrInfo[key] = value;
                util.setCookie($Cookie_UserInfo, util.objToQueryString(arrInfo), $CookieExpiresDays, "/", $CookieCommonDomain);
            }
            else {
                util.setCookie($Cookie_UserInfo, key + '=' + value, $CookieExpiresDays, "/", $CookieCommonDomain);
            }
        }
    },
    //获取cookie中userinfo的值
    getUserInfoCookie: function (key) {
        var arrInfo = util.queryStringToObj(util.getCookie($Cookie_UserInfo));
        if (key && arrInfo) {
            if (arrInfo[key]) {
                return arrInfo[key];
            }
        }
    },
    //应用平台类型（微信、支付宝、Web、Android、IOS）
    getSNSType: function () {
        var snsType = 0;
        if ($IsFromMp) {//微信
            snsType = 3;
        } else if ($IsFromALi) {//支付宝
            snsType = 6;
        }
        return snsType;
    },
    //动态加载JS文件
    include: function (script_filename, fun) {
        var head = document.getElementsByTagName('head')[0];
        var jsFile = document.createElement("script");
        jsFile.type = "text/javascript";
        jsFile.src = script_filename;

        if (typeof fun === 'function') {
            jsFile.onload = fun;
        }

        head.appendChild(jsFile);
    },
    //动态加载车牌号的键盘js文件
    include_plate: function () {
        user_global.include($SiteDomain + 'assets/js/user/plate.js');
    },
    //动态加载开卡、绑卡字段的值
    includeCardValueList: function (openCardList, mobile) {
        var jsonSetting = (new Function('return ' + util.getCookie('_BindCardFieldsValueList_' + $mid + '_' + mobile)))();
        if (!util.isNullOrEmpty(jsonSetting)) {
            $('#CardSettingFiled input').each(function () {
                //展示val值 -- 文本、下拉框、地址
                for (var key in jsonSetting) {
                    if ($(this).attr('id') == key || $(this).attr('id') == 'txt' + key) {
                        //下拉框
                        if ($(this).parent('.seleinput').data('type') == 'DropDownList') {
                            if (key.indexOf('Gender') >= 0) {//（性别）
                                $(this).attr('data-val', jsonSetting[key]);
                                if (jsonSetting[key] == 1) {
                                    $(this).val('男');
                                } else if (jsonSetting[key] == 2) {
                                    $(this).val('女');
                                }
                            } else {//非性别的下拉框
                                $(this).attr('data-val', jsonSetting[key]);
                            }
                        } else if ($(this).hasClass('region_N')) {//地址
                            //if (!util.isNullOrEmpty(strSetting1)) { }
                            var jsonAddress = JSON.parse(jsonSetting[key]);
                            $(this).attr('data-codes', jsonAddress.ProvinceID + ',' + jsonAddress.CityID + ',' + jsonAddress.DistrictsID);
                            $(this).val(jsonAddress.Province + ' ' + jsonAddress.City + ' ' + jsonAddress.Districts);
                        } else if ($(this).parent().hasClass('photobox')) {//图片
                            //if ($(this).attr('id') == key) { }
                            $(this).attr('data-url', jsonSetting[key]);
                            $(this).closest('div .filephoto').find('.fileupload').show();
                            var img = util.formatImgUrl(jsonSetting[key], 200, 200);
                            $(this).closest('div .filephoto').find('.fileupload').find('.img').html('<img src="' + img + '"/>');
                        } else {//文本框
                            $(this).val(jsonSetting[key]);
                        }
                    }
                }

                //将值存入openCardList中
                for (i = 0; i < openCardList.length; i++) {
                    if ($(this).attr('id') == openCardList[i].Name || $(this).attr('id') == 'txt' + openCardList[i].Name) {
                        switch (openCardList[i].Type) {
                            case 1://文本
                            case 2:
                            case 3:
                            case 6://日期
                            case 9://数字
                            case 11://密码
                                openCardList[i].Value = $(this).val();
                                return;
                            case 12://省市区
                                openCardList[i].Value = jsonSetting[key];
                                return;
                            case 10://图片
                                return;
                            case 7://单选
                                return;
                        }
                    }
                }
            })

            //车牌号
            $('#CardSettingFiled div.plate-input').each(function () {
                for (var key in jsonSetting) {
                    if ($(this).attr('id') == key) {
                        $(this).children('div').each(function (i) {
                            var val = jsonSetting[key];
                            if (val.length == 7) {
                            } else { $(this).addClass('unlock') }
                            $(this).html(val[i])
                        })
                    }
                }
            })

            //多选 || 
            for (i = 0; i < openCardList.length; i++) {
                if (openCardList[i].Type == 5) {
                    for (var key in jsonSetting) {
                        if (key.indexOf(openCardList[i].Name) >= 0) {
                            openCardList[i].Value = jsonSetting[key] + ',';
                        }
                    }
                }
            }
        }
        //optSelect(openCardList);
    },
    /*
    *数组元素的长度，是否大于指定长度，如果有一个大于指定长度，返回true
    *arr:原数组
    *num:指定长度
    */
    arrCountLength: function (arr, num) {
        arr.forEach(function (i) {
            if (i.length > num) {
                return true;
            }
        })
        return false;
    },

    //选择国际区号
    getInternationalMobileCode: function () {
        url = $SiteDomain_Home_API + "MallConfig/GetByMallID";
        data = { MallID: _mid }
        invokeAPI(url, data, {
            successCallback: function (res) {
                if (!!res.d.IsInternationalMobileNumber) {
                    $('#internationalMobileCodeBox').css('display', 'inline');
                    $('#internationalMobileCodeBox_sms').css('display', 'inline');

                    var mobileCode = [];
                    var mobileFullName = [];
                    var internationalMobileCodeList = res.d.InternationalMobileCodeList;
                    internationalMobileCodeList.forEach(function (item) {
                        mobileCode.push(item.Code);
                        mobileFullName.push(item.Code + '(' + item.Name + ')')
                    })
                    //for(var item of internationalMobileCodeList) {
                    //    mobileCode.push(item.Code);
                    //    mobileFullName.push(item.Code + '(' + item.Name + ')')
                    //}
                    //console.log(mobileFullName)
                    $("#internationalMobileCode").picker({
                        title: "选择国际区号",
                        cols: [
                          {
                              textAlign: 'center',
                              displayValues: mobileFullName,
                              values: mobileCode//res.d.InternationalMobileCodeList
                          }
                        ],
                        onChange:function(v) {
                            //$("#internationalMobileCode").val(v.value[0].substr(v.value[0].indexOf('|') + 1));
                            $("#internationalMobileCodeSpan").text(v.value);
                            $('#internationalMobileCode').attr({ "value": v.value });
                            console.log(v)
                        },
                        onClose: function () {
                            $(".areactext2 .areacode").removeClass("rotate");
                        }
                    });
                    $("#internationalMobileCode_sms").picker({
                        title: "选择国际区号",
                        cols: [
                          {
                              textAlign: 'center',
                              displayValues: mobileFullName,
                              values: mobileCode//res.d.InternationalMobileCodeList
                          }
                        ],
                        onChange:function(v) {
                            //$("#internationalMobileCode").val(v.value[0].substr(v.value[0].indexOf('|') + 1));
                            $("#internationalMobileCodeSpan_sms").text(v.value);
                            $('#internationalMobileCode_sms').attr({ "value": v.value });
                            console.log(v)
                        },
                        onClose: function () {
                            $(".areactext2 .areacode").removeClass("rotate");
                        }
                    });
                } else {
                    $('#internationalMobileCodeBox,#internationalMobileCodeBox_sms').parent().addClass('noarea');
                }
            }
        });
    },
    //获取带国际区号的手机号
    getInternationalMobile: function (mobile) {
        var internationalMobileCode = $('#internationalMobileCode').val();
        if (!!internationalMobileCode) {
            if (internationalMobileCode == '86') {
                internationalMobileCode = '';
            } else {
                internationalMobileCode = internationalMobileCode + '-';
            }
        }
        return internationalMobileCode + mobile;
    },
    //显示带国际区号的手机号:+244 18900000000
    showInternationalMobile: function (mobile) {
        var arrMobile = mobile.split('-');
        var strMobile = '';
        if (arrMobile.length > 1) {
            strMobile = '+';
            arrMobile.forEach(function (item) {
                strMobile += item + ' ';
            })
            //for(var item of arrMobile) {
            //    strMobile += item + ' ';
            //}
        } else if (arrMobile.length == 1) {
            strMobile = '+86 ' + mobile;
        }
        return strMobile.trim();
    },
    //获取显示带国际区号的手机号:+244 18900000000——》244-18900000000
    getShowInternationalMobile: function (mobile) {
        var arrMobile = mobile.replace('+', '').split(' ');
        var strMobile = '';
        if (arrMobile.length > 1) {
            for(var i=0;i<arrMobile.length;i++){
                if(arrMobile[i]=='86'){
                    continue;
                }
                strMobile += arrMobile[i] + '-';
            }
            //for(var item of arrMobile) {
                
            //}
            strMobile = strMobile.substring(0, strMobile.lastIndexOf('-'));
        } else if (arrMobile.length == 1) {
            strMobile = mobile;
        }
        return strMobile.trim();
    },
    //Secret验证方式上传
    //fileName：         文件名（带扩展名）
    //folder：           根目录
    //data：             base64数据
    //option：           配置
    //IsWaterMark：      是否打水印
    //WaterMarkType：    水印类型
    UploadBase64BySecret: function (fileName, folder, data, option, IsWaterMark, WaterMarkType) {
        debugger;
        //secret写入cookie
        util.setCookie("secret", "ec051478-0f40-41fb-8377-6c013baba427");
        fileName = fileName || "";
        folder = folder || "";
        IsWaterMark = IsWaterMark || "";
        WaterMarkType = WaterMarkType || "";
        option = option || {};
        var _option = {
            successCallback: option.successCallback,
            errorCallback: option.errorCallback,
            showLoadingFun: option.showLoadingFun,
            hideLoadingFun: option.hideLoadingFun
        };
        if (typeof (_option.showLoadingFun) == "function") {
            _option.showLoadingFun();
        } else {
            lib.showLoading();
        }
        $.ajax({
            type: "post",
            url: File.UploadBaseURL + "/UpLoad/UpLoadBase64",
            dataType: "text",
            data: "fileName=" + fileName + "&baseFolder=&folder=" + folder + "&IsWaterMark=" + IsWaterMark + "&WaterMarkType=" + WaterMarkType + "&data=" + encodeURIComponent(data) +"&AuthType=3",
            beforeSend: function (xhr) {
                xhr.setRequestHeader('SSOCookie', document.cookie)
            },
            success: function (res) {
                if (res != null) {
                    res = JSON.parse(res);
                }
                else {
                    lib.showError("上传文件错误，请重试");
                    return false;
                }
                if (typeof (_option.successCallback) == "function") {

                    if (util.isNullOrEmpty(res.err)) {
                        res.mapPath = util.formatImgUrl(folder + "/" + res.filePath, undefined, undefined, null, null, null, res.fileType);
                        _option.successCallback(res);
                    }
                    else {
                        lib.showError(res.err);
                    }
                }
            },
            error: function (err) {
                if (typeof (_option.errorCallback) == "function") {
                    _option.errorCallback(err);
                }
                else {
                    lib.showError("上传文件错误，请重试");
                }
            },
            complete: function (res) {
                if (typeof (_option.hideLoadingFun) == "function") {
                    _option.hideLoadingFun();
                } else {
                    lib.hideLoading && lib.hideLoading();
                }
            }
        });
    }
}

$(document).tapDelegate('#internationalMobileCode,#internationalMobileCode_sms', function () {
    $(".areactext2 .areacode").addClass("rotate");
})

function domainFormat(url, env) {
    env = env || $env;
    var ph = domainEnv(env);
    return url.replace(/{env}/ig, ph).replace(/{MallID}/ig, $mid);
}

function domainEnv(env) {
    switch (env) {
        case "0":
            return "-t"
        case "1":
            return "-p"
        case "2":
            return ""
    }
}
;
var shopUrl = $SiteDomain_API + 'user/GetShopList';
var RegisterPosTicket = $SiteDomain_API + 'user/RegisterPosTicket'
var isRetun = false;
var mallConfigUrl = $SiteDomain_API + 'user/GetMallBonusConfig';
var bonusDataList = [];
var bonusImgList = [];
var issubmit = false;
var isExistPhoto = false;
//强单号商户判断
var isStrongSerialNumberShop = false;
///交易流水号是否必填
var serialNoIsRequired = false;

var UserInfoSubmit = function (imgUrl, _scanType) {
    if (!util.isNullOrEmpty(imgUrl)) {
        isExistPhoto = true;
    }
    this.imgUrl = imgUrl;
    this.scanType = _scanType;
    this.initialize();
}

//初始化用户积分资料
var maxnum = 1;
var InitBonusData = function () {
    invokeAPI(mallConfigUrl, { MallID: _mid }, {
        successCallback: function (res) {
            if (res.m == 1 && res != null && res.d != null) {
                $("#IsUserInfo").val(res.d.IsUserInfo);
                if (res.d.IsManyPhoto) {
                    maxnum = res.d.PhotoNumber;
                    $("#divUploadImg .max").text(maxnum);
                    $("#divUploadImg").show();
                } else {
                    $("#divUploadImg .max").text(1);
                    if (!isExistPhoto) {
                        $("#divUploadImg").show();
                    }
                }

                if (!util.isNullOrEmpty(res.d.PosTicketBonusBottomDesc)) {
                    $("#bottomDesc").text(res.d.PosTicketBonusBottomDesc);
                }
                if (res.d.PosTicketBonusDataList != null && res.d.PosTicketBonusDataList.length > 0) {
                    bonusDataList = res.d.PosTicketBonusDataList;
                    for (var i = 0; i < res.d.PosTicketBonusDataList.length; i++) {
                        var data = res.d.PosTicketBonusDataList[i];
                        if (!data.IsShow) {
                            continue;
                        }

                        switch (data.Name) {
                            case "消费商户":
                                var li = $("#shopName").closest("li");
                                li.show();
                                li.find("label").text(data.ShowName);
                                $("#shopName").attr("placeholder", data.IsRequired ? "必填" : "选填");
                                break;
                            case "消费金额":
                                var li = $("#Amount").closest("li");
                                li.show();
                                li.find("label").text(data.ShowName);
                                $("#Amount").attr("placeholder", data.IsRequired ? "必填" : "选填");
                                break;
                            case "消费时间":
                                var li = $("#txtTimeYMD").closest("li");
                                li.show();
                                li.find("label").text(data.ShowName);
                                $("#txtTimeYMD").attr("placeholder", data.IsRequired ? "必填" : "选填");
                                break;
                            case "POS机号":
                                var li = $("#DeviceID").closest("li");
                                li.show();
                                li.find("label").text(data.ShowName);
                                $("#DeviceID").attr("placeholder", data.IsRequired ? "必填" : "选填");
                                break;
                            case "交易单号":
                                var li = $("#SerialNo").closest("li");
                                li.show();
                                li.find("label").text(data.ShowName);
                                serialNoIsRequired = data.IsRequired;
                                $("#SerialNo").attr("placeholder", data.IsRequired ? "必填" : "选填");
                                break;
                            case "支付方式":
                                var li = $("#txtPayType").closest("li");
                                li.show();
                                li.find("label").text(data.ShowName);
                                $("#txtPayType").attr("placeholder", data.IsRequired ? "必填" : "选填");
                                break;
                            case "附加1":
                                var li = $("#Additional1").closest("li");
                                li.show();
                                li.find("label").text(data.ShowName);
                                $("#Additional1").attr("placeholder", data.IsRequired ? "必填" : "选填");
                                break;
                            case "附加2":
                                var li = $("#Additional2").closest("li");
                                li.show();
                                li.find("label").text(data.ShowName);
                                $("#Additional2").attr("placeholder", data.IsRequired ? "必填" : "选填");
                                break;

                        };
                    }
                }
                if (res.d.IsUserInfo) {
                    $("#divBonusData").show();
                }

                $("#btnSave").show();
            }
        },
        errorCallback: function (res) {
            ui_ctrl.showError(errMsg(res.e));
        }
    });
};
//数据验证
var BonusDataValidate = function () {
    bonusImgList = [];
    $.each($("div .filephoto"), function (i, value) {
        if ($(value).attr("data-url") != "" && $(value).attr("data-url") != undefined) {
            bonusImgList.push($(value).attr("data-url"));
        }
    });

    if (bonusImgList == null || bonusImgList == "" || bonusImgList.length == 0) {
        lib.showError("请上传小票图片");
        return false;
    }

    if (bonusImgList.length < maxnum) {
        lib.showError("至少上传" + maxnum + "张图片");
        return false;
    }

    if ($("#IsUserInfo").val() == "false") {
        return true;
    }

    if (bonusDataList != null && bonusDataList.length > 0) {
        for (var i = 0; i < bonusDataList.length; i++) {
            var data = bonusDataList[i];
            //数据不显示
            if (!data.IsShow) {
                continue;
            }

            //不为交易单号&&不必填
            if (data.Name != "交易单号" && !data.IsRequired) {
                continue;
            }

            //为交易单号&&不是强单号商户&&不必填
            if (data.Name == "交易单号" && !isStrongSerialNumberShop && !data.IsRequired) {
                continue;
            }

            var showName = "";
            switch (data.Name) {
                case "消费商户":
                    showName = $("#shopName").closest("li").find("label").text();
                    if ($("#shopName").val() == "" || $("#shopId").val() == "" || $("#shopId").val() == null) {
                        lib.showError(showName + "不能为空");
                        return false;
                    }
                    break;
                case "消费金额":
                    var amount = $("#Amount").val();
                    showName = $("#Amount").closest("li").find("label").text();
                    if (amount == "") {
                        lib.showError(showName + "不能为空");
                        return false;
                    }
                    else {
                        var fix_amountTest = /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/;
                        if (fix_amountTest.test(amount) == false) {
                            lib.showError("请输入有效的" + showName);
                            return false;
                        }
                        else if (amount <= 0) {
                            lib.showError(showName + "必须大于0");
                            return false;
                        }
                    }
                    break;
                case "消费时间":
                    showName = $("#txtTimeYMD").closest("li").find("label").text();
                    if ($("#txtTimeYMD").val() == "") {
                        lib.showError(showName + "不能为空");
                        return false;
                    }
                    var tYmd = $("#txtTimeYMD").val();
                    if (tYmd != "" && tYmd.length < 12) {
                        lib.showError(showName + "时分秒必填");
                        return false;
                    }
                    break;
                case "POS机号":
                    showName = $("#DeviceID").closest("li").find("label").text();
                    if ($("#DeviceID").val() == "") {
                        lib.showError(showName + "不能为空");
                        return false;
                    }
                    break;
                case "交易单号":
                    showName = $("#SerialNo").closest("li").find("label").text();
                    if ($("#SerialNo").val() == "") {
                        lib.showError(showName + "不能为空");
                        return false;
                    }
                    break;
                case "支付方式":
                    showName = $("#txtPayType").closest("li").find("label").text();
                    if ($("#PayType").val() == "") {
                        lib.showError(showName + "不能为空");
                        return false;
                    }
                    break;
                case "附加1":
                    showName = $("#Additional1").closest("li").find("label").text();
                    if ($("#Additional1").val() == "") {
                        lib.showError(showName + "不能为空");
                        return false;
                    }
                    break;
                case "附加2":
                    showName = $("#Additional2").closest("li").find("label").text();
                    if ($("#Additional2").val() == "") {
                        lib.showError(showName + "不能为空");
                        return false;
                    }
                    break;

            };
        }
    }

    return true;
}

//textarea输入自动调整高度
$(".consubar textarea").focus(function () {
    $(this).each(function () {
        this.setAttribute('style', 'height:' + (this.scrollHeight) + 'px;overflow-y:hidden;');
    }).on('input', function () {
        this.style.height = 'auto';
        this.style.height = (this.scrollHeight) + 'px';
    });
});

//下拉框
function dropDownList() {
    $("[data-type=DropDownList]").each(function () {
        var that = $(this);
        var selectOpt = $(this).find('select').mobiscroll().select({
            mode: "scroller",
            display: "bottom",
            lang: "zh",
            placeholder: "省份",
            inputClass: "con-inpu",
            showInput: false,
            onSelect: function (value, obj) {
                that.find('input').attr('data-aa', obj._value);
                that.children('input').attr({ "data-val": obj._tempValue, "value": obj._value });
            }
        });
        $(this).click(function () {
            selectOpt.mobiscroll('show');
        });
    })

    //加载所有下拉框的值
    $('.enterbar .seleinput').each(function () {
        var _this = $(this),
            _sel = _this.children('select '),
            _inp = _this.children('input'),
            //_val = parseInt(_inp.attr("value")),
            _val = _inp.attr("value"),
            _txt = '';
        _sel.val(_val);
        _sel.find('option').each(function () {
            var _that = $(this);
            //_thatVal = parseInt(_that.attr("value"));
            _thatVal = _that.attr("value");
            if (_val == _thatVal) {
                _txt = _that.text().trim()
            }
        });
        if (!_txt) {

        } else {
            if (!_inp.attr('data-val')) {
                _inp.attr('data-val', -1);
            }
            _inp.attr("value", _txt);
        }
    });
}

/////////////////////////////////// 上传图片 10 start///////////////////////////////////

//初始化图片上传
var zloading;
fileUploadEdit($('#divUploadImg [name="filePhotoBox"]'))

function loadImage(url, callback) {
    var img = new Image(); //创建一个Image对象，实现图片的预下载
    img.onload = function () {
        img.onload = null;
        typeof callback === 'function' && callback(img);
    }
    img.src = url;
}

function handleFilePath(filePath) {
    base64Temp.push({
        src: $DynamicImagePath + $DynamicImgFolder + "/" + filePath.replace(/\//g, ''),
        w: 0,
        h: 0
    })

    if (!util.isNullOrEmpty(filePath)) {
        ShowImg(filePath); // 显示图片
    }

    var lgh = $(".filephoto").length;
    if (maxnum == lgh - 1) {
        $('#divUploadImg').hide();
    }
    $('#divUploadImg .num').text(lgh)
    zloading && zloading.close()
}

function fileUploadEdit($obj) {
    var _type = util.getQueryString('_type');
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
        $($obj).bind('click', function (e) {
            var _this = this;
            $('body').append(_html);
            window.openAlbum = function (dataURL) {
                if (!dataURL) { zloading.close(); return }

                loadImage(dataURL, function () {
                    img.html('<img src="' + dataURL + '" alt="" /><i class="result_del"><i class="result_x"></i></i>');
                });

                var params = {
                    dataURL: dataURL,
                    el: _this
                }
                obj_img(params)
            }
            window.opendCamera = function (dataURL) {
                if (!dataURL) { zloading.close(); return }
                var params = {
                    dataURL: dataURL,
                    el: _this
                }
                obj_img(params)
            }
            return false;
        });
    } else {
        $($obj).makeThumb({
            width: 1000,
            height: 1000,
            success: function (dataURL) {
                var params = {
                    dataURL: dataURL,
                    el: this
                }
                obj_img(params)
            }
        })
    }
}

// 大图预览base64
var base64Temp = []

function obj_img(params) {
    zloading = $.Zebra_Dialog('', {
        buttons: false,
        show_close_button: false,
        modal: false,
        custom_class: 'ZebraDialog_loading',
    })
    // base64 服务器转化 返回url
    File.UploadBase64(null, File.Img_folder, params.dataURL, {
        successCallback: function (res) {
            handleFilePath(res.filePath)
        },
        errorCallback: function (res) {
            zloading && zloading.close();
        },
        showLoadingFun: function () { },
        hideLoading: function () { }
    });
}

$(document).delegate('.result_del', 'click', function () {
    var lgh = $(".filephoto").length;
    // 不等于总数时,显示上传按钮
    if (maxnum == 1 || lgh == maxnum + 1) {
        $("#divUploadImg").show();
    }
    // 编辑图片数组
    var idx = $(this).closest('.rechose').index()
    base64Temp.splice(idx, 1)

    $(this).parents(".filephoto").remove();
    $("#divUploadImg .num").text(lgh - 1);
});

//图片放大预览
$(document).delegate('.filebox img', 'click', function () {
    var pswpElement = document.querySelectorAll('.pswp')[0];
    var options = {
        maxSpreadZoom: 2,
        index: $(this).closest('.rechose').index()
    };
    var gallery = new PhotoSwipe(pswpElement, PhotoSwipeUI_Default, base64Temp, options);
    gallery.listen('afterChange', function () {
        var i = gallery.getCurrentIndex()
        if (base64Temp[i].w == 0 && base64Temp[i].h == 0) {
            loadImage(base64Temp[i].src, function (img) {
                base64Temp[i].w = img.width;
                base64Temp[i].h = img.height;
                gallery.invalidateCurrItems();
                gallery.updateSize(true);
            })
        }
    });
    gallery.init();
});

/////////////////////////////////// 上传图片 10 end ///////////////////////////////////
UserInfoSubmit.prototype = {
    initialize: function () {
        var obj = { img: this.imgUrl, scanType: this.scanType };
        var vm = new UserInfo(obj);
        $(document).tapDelegate("#btnSave", function () {
            vm.UserInfoSubmitData(vm)
        });

        handleFilePath(obj.img)

        //初始化时间控件
        vm.loadTimeYMD($("#txtTimeYMD"), function () { vm.LoadTimeHI($("#txtTimeHM")).mobiscroll('show'); });
        $("#txtTimeYMD").attr("readonly", "readonly");
        var o = ["#Amount", "#SerialNo", "#DeviceID"];
        vm.BlurEvent(o);

        //商户名称模糊查询
        $("#shopskip").click(function () {
            isRetun = true;
            $("#jfwrap_d").hide();
            $("#hispanel_d").show();
            $("#txtKeyword1").on("input  propertychange", function () {
                $(".sear_recording").show();
                suggestJS();
            })
        });

        //搜索下拉
        $("#hispanel_d .ipt_sear").keyup(function () {
            if (event.keyCode == 13) {
                searchJS2();
            }
            suggestJS();
        })

        $("#btnReturn").click(function () {
            $("#jfwrap_d").show();
            $("#hispanel_d").hide();
        })
    }
}

function searchJS() { }
function suggestJS(suggestStr) {
    var v = '';
    if (typeof (suggestStr) != "undefined" && !util.isNullOrEmpty(suggestStr)) {
        v = decodeURI(suggestStr.trim());
    }
    else {
        v = decodeURI($("#txtKeyword1").val().trim())
    }
    if (v != "") {
        $(".sear_recording").show();
        $(".sear_recorded").hide();
    }
    else {
        $(".sear_recording").hide();
        $(".sear_recorded").show();
    }

    pageIndex = 1;
    var postData = {
        MallID: $mid,
        Key: v,
        pageIndex: pageIndex,
        pageSize: 10
    };
    if (v != "") {
        invokeAPI(shopUrl, { MallID: _mid, ShopName: v }, {
            successCallback: function (res) {
                var str = '';
                $(".shopwrap").hide();
                $("#hispanel_d").show();
                if (res.m == 1 && res != null && res.d != null && res.d.length > 0) {
                    for (var i = 0; i < res.d.length; i++) {
                        var isBonusShop = res.d[i].IsBonusShop;
                        var address = (!util.isNullOrEmpty(res.d[i].BlockName) ? res.d[i].BlockName : '') + (!util.isNullOrEmpty(res.d[i].FloorName) ? res.d[i].FloorName + ' ' : '') + ' ' + (!util.isNullOrEmpty(res.d[i].DoorNo) ? res.d[i].DoorNo : '');
                        var id = res.d[i].ID;
                        var name = res.d[i].Name;
                        var subCategory = res.d[i].SubCommercialTypeName;
                        //是否强单号商户
                        var isStrongNoShop = res.d[i].IsStrongSerialNumberShop;
                        if (isBonusShop) {
                            str += '<li data-isbonusshop="' + isBonusShop + '" data-isStrongSerialNumberShop="' + isStrongNoShop + '" data-id="' + id + '" data-name="' + name + '" data-subcategory="' + subCategory + '" data-address="'
                                + address + '"><span class="shopname" shopId=' + id + '>'
                                + name + '</span><em class="type">'
                                + subCategory + '</em><span class="addr fr">'
                                + address + '</span></li>';
                        } else {
                            str += '<li data-isbonusshop="' + isBonusShop + '" data-isStrongSerialNumberShop="' + isStrongNoShop + '" data-id="' + id + '" data-name="' + name + '" data-subcategory="' + subCategory + '" data-address="'
                                + address + '"><span class="shopname" style="color:#999;" shopId=' + id + '>'
                                + name + '</span><em class="type" style="color:#999;">'
                                + subCategory + '</em><span class="addr fr">该商户不参与拍照积分</span></li>';
                        }
                        //str += '<li data-id="' + id + '" data-name="' + name + '" data-subcategory="' + subCategory + '" data-address="'
                        //    + address + '"><span class="shopname" shopId=' + id + '>'
                        //    + name + '</span><em class="type">'
                        //    + subCategory + '</em><span class="addr fr">'
                        //    + address + '</span></li>';
                    }
                }
                else {
                    str += "<div class=\"nodata\">暂无数据</div>";
                }

                $('#thelistSearch').html(str);

                $("#thelistSearch li[data-isbonusshop='true']").on("click", function () {
                    var a = $(this).find(".shopname").html(); //获取点击的选项的商户名称
                    $("#shopskip").find("input").val(a); //赋值
                    $("#shopId").val($(this).find(".shopname").attr("shopId"));
                    //强单号赋值
                    var isStrongNoShop = $(this).attr("data-isStrongSerialNumberShop");
                    if (!util.isNullOrEmpty(isStrongNoShop) && (isStrongNoShop == "true" || isStrongNoShop == "false")) {
                        isStrongSerialNumberShop = JSON.parse(isStrongNoShop);
                    }
                    //为强单号商户或者交易流水号为必填
                    $("#SerialNo").attr("placeholder", isStrongSerialNumberShop || serialNoIsRequired ? "必填" : "选填");

                    if ($IsFromApp) {
                        isRetun = false;
                        appBackJS();
                        appNative.onHiddenKeyBoard();

                    }
                    else {
                        $("#hispanel_d").hide();
                        $("#jfwrap_d").show();
                    }
                })

            }
        });
    }
};
function mygobac() {
    app.backPage();
}
function appFocusJS() {
    if ($IsFromApp) {
        $(".shopwrap").hide();
        $(".hispanel").show();
    }
}

function ShowImg(src) {
    var all_src = util.formatImgUrl($DynamicImgFolder + "/" + src, 70, 70, 0);
    var g_src = $DynamicImagePath + $DynamicImgFolder + "/" + src.replace(/\//g, '');
    var s = '<div class="filephoto bar rechose" data-url="' + src + '" g-url="' + g_src + '">' +
        '<div class="photobox"></div>' +
        '<div class="imgbox">' +
        '<div class="item">' +
        '<div class="img">' +
        '<img src="' + all_src + '"/><i class="result_del"></i>' +
        '</div>' +
        '</div>' +
        '</div>' +
        '</div>';
    $('#divUploadImg').before(s);
}

function appBackJS() {
    isRetun = false;
    $("#jfwrap_d").show();
    $("#hispanel_d").hide();
}

function appFocusJS() { }
function suggestJS_2() { }

function searchJS2(searchStr) {
    try {
        if (typeof (searchStr) != "undefined" && !util.isNullOrEmpty(searchStr)) {
            searchStr = decodeURI(searchStr);
        }
        else {
            searchStr = encodeURI($("#txtKeyword1").val())
        }
    }
    catch (ex) {
        alert(ex);
    }
}

var UserInfo = function (d) {
    this.info = d;
    this.isBlur = true;
    this.scanType = d.scanType;
    var oDate = new Date(); //实例一个时间对象；
    this.Year = oDate.getFullYear();   //获取系统的年
    this.Month = oDate.getMonth() + 1;   //获取系统月份，由于月份是从0开始计算，所以要加1
    this.Day = oDate.getDate(); // 获取系统日，
    this.Hours = oDate.getHours(); //获取系统时，
    this.Minutes = oDate.getMinutes(); //分
    this.Seconds = oDate.getSeconds(); //秒
    this.infoData = {
        MallID: _mid,
        PosTicketPhoto: this.info.img,
        ShopID: "",
        UID: "",
        ShopName: "",
        Amount: "",
        TradeTimeStr: "",
        DeviceID: "",
        SerialNo: "",
        PosTicketPhotoList: []
    }
}

UserInfo.prototype = {
    GetsuggestJS2: function (suggestStr) {
        var v = '';
        if (typeof (suggestStr) != "undefined" && !util.isNullOrEmpty(suggestStr)) {
            v = decodeURI(suggestStr.trim());
        }
        else {
            v = decodeURI($("#txtKeyword1").val().trim())
        }
        if (v != "") {
            $(".sear_recording").show();
            $(".sear_recorded").hide();
        }
        else {
            $(".sear_recording").hide();
            $(".sear_recorded").show();
        }

        pageIndex = 1;
        var postData = {
            MallID: $mid,
            Key: v,
            pageIndex: pageIndex,
            pageSize: 10
        };
        if (v != "") {
            invokeAPI(shopUrl, { MallID: _mid, ShopName: v }, {
                successCallback: function (res) {
                    var str = '';
                    $(".shopwrap").hide();
                    $("#hispanel_d").show();
                    if (res.m == 1 && res != null && res.d != null && res.d.length > 0) {
                        for (var i = 0; i < res.d.length; i++) {
                            var address = (!util.isNullOrEmpty(res.d[i].BlockName) ? res.d[i].BlockName : '') + (!util.isNullOrEmpty(res.d[i].FloorName) ? res.d[i].FloorName + ' ' : '') + ' ' + (!util.isNullOrEmpty(res.d[i].DoorNo) ? res.d[i].DoorNo : '');
                            var id = res.d[i].ID;
                            var name = res.d[i].Name;
                            var subCategory = res.d[i].SubCommercialTypeName;
                            str += '<li  data-id="' + id + '" data-name="' + name + '" data-subcategory="' + subCategory + '" data-address="'
                                + address + '"><span class="shopname" shopId=' + id + '>'
                                + name + '</span><em class="type">'
                                + subCategory + '</em><span class="addr fr">'
                                + address + '</span></li>';
                        }
                    }
                    else {
                        str += "<div class=\"nodata\">暂无数据</div>";
                    }

                    $('#thelistSearch').html(str);

                    $("#thelistSearch li").on("click", function () {
                        var a = $(this).find(".shopname").html(); //获取点击的选项的商户名称
                        $("#hispanel_d").hide();
                        $("#jfwrap_d").show();
                        $("#shopskip").find("input").val(a); //赋值
                        $("#shopId").val($(this).find(".shopname").attr("shopId"));

                    })

                }
            });
        }
    },
    //搜索按钮funciton
    searchJS3: function (searchStr) {
        try {
            if (typeof (searchStr) != "undefined" && !util.isNullOrEmpty(searchStr)) {
                searchStr = decodeURI(searchStr);
            }
            else {
                searchStr = encodeURI($("#txtKeyword1").val())
            }
            //app.redirectUrl($SiteDomain + $mid + "/shop/list?key=" + searchStr);
        }
        catch (ex) {
            alert(ex);
        }
    },

    BlurEvent: function (data) {
        for (var i = 0; i < data.length; i++) {
            $(data[i]).blur(function () {
                $("#isBlur").val("true"); // this.isBlur = true;
            });
            $(data[i]).focus(function () {
                $("#isBlur").val("false"); //this.isBlur = false;
            })
        }

    },


    initialize: function () {

    },
    DropDownListShow: function (obj) {
        var that = this;
        var selectOpt = $(obj).find('select').mobiscroll().select({
            mode: "scroller",
            display: "bottom",
            lang: "zh",
            placeholder: "商户",
            inputClass: "con-inpu",
            showInput: false,
            onSelect: function (value, obj) {
                that.infoData.ShopID = $(this).val();
                that.infoData.ShopName = value;
                $("#txtshopSelect").val(value);
            }
        });

        $(obj).click(function () {
            if ($("#isBlur").val() == "true") {
                selectOpt.mobiscroll('show');
            }
            else {
                $("#btnSave").focus();
            }

        });
    },
    loadTimeYMD: function (obj, option) {
        var _this = this;
        $(obj).mobiscroll().date({
            mode: 'mixed',           // Specify scroller mode like: mode: 'mixed' or omit setting to use default
            display: 'bottom', // Specify display mode like: display: 'bottom' or omit setting to use default
            lang: 'zh',        // Specify language like: lang: 'pl' or omit setting to use default
            'dateFormat': "yy-mm-dd",
            defaultValue: new Date(),// new Date(this.Year, this.Month, this.Day),
            maxDate: new Date("2050-01-01"),
            setText: "下一步",
            showNow: true,
            isUnit: true,
            startYear: this.Year - 1, //开始年份
            onBeforeShow: function (inst) {//展示前的事件
                //if (!_this.isBlur)
                //{
                //    return false;
                //}

            },
            onIsBlur: function () {

            },
            onSelect: function (valueText, inst) {
                option();
            }
        });
    },
    LoadTimeHI: function (obj) {
        var that = this;
        var d = $(obj).mobiscroll().time({
            mode: 'mixed',
            display: 'bottom',
            lang: 'zh',
            timeFormat: 'HH:ii:ss',
            timeWheels: 'HH:ii:ss',
            setText: "确定",
            isUnit: true,
            showInput: false, //onBlur
            onSelect: function (valueText, inst) {
                var s = $("#txtTimeYMD");
                var d = s.val() + " " + valueText;
                s.val(d);
                that.infoData.TradeTimeStr = d;
            }
        });
        return d;
    },
    LoadShop: function () {
        invokeAPI(shopUrl, { MallID: _mid, ShopName: "" }, {
            successCallback: function (res) {
                if (res.m == 1) {
                    // 商户
                    var tempMC = doT.template($('#shopTM').html(), undefined);
                    var html = tempMC(res.d);
                    $("#shopSelect").prepend(html);
                }
            },
            errorCallback: function (res) {
                ui_ctrl.showError(errMsg(res.e));
            }
        });
    },

    UserInfoSubmitData: function (that) {
        if (issubmit) {
            return;
        }

        if (!BonusDataValidate()) {
            return false;
        }
        issubmit = true;
        that.infoData.Amount = $("#Amount").val();
        that.infoData.DeviceID = $("#DeviceID").val();
        that.infoData.SerialNo = $("#SerialNo").val();
        that.infoData.ShopID = $("#shopId").val();
        that.infoData.ShopName = $("#shopName").val();
        that.infoData.TradeTimeStr = $("#txtTimeYMD").val();
        that.infoData.Additional1 = $("#Additional1").val();
        that.infoData.Additional2 = $("#Additional2").val();
        that.infoData.PayType = $("#PayType").val();
        that.infoData.PosTicketPhotoList = bonusImgList;

        invokeAPI(RegisterPosTicket, that.infoData, {
            successCallback: function (res) {
                if (res.m == 1) {
                    app.gotoPage($domain + $mid + "/SelfIntegralOK?scanType=" + that.scanType);
                } else {
                    lib.showError(res.e);
                }
                setTimeout(function () {
                    issubmit = false;
                }, 10000)
            },
            errorCallback: function (res) {
                if (res.m == -1) {
                    lib.showError(res.e);
                }
                //如果没有会员卡的话，就跳转到开卡页面
                else if (res.m == 403) {
                    SelfIntegral.gotoOBC(res.e);
                }
                else {
                    ui_ctrl.showError(errMsg(res.e));
                }
                setTimeout(function () {
                    issubmit = false;
                }, 10000)
            },
            showLoadingFun: function () { }
        });

    },
    Validate: function (d) {
        var tYmd = $("#txtTimeYMD").val();
        if (d.ShopName == "" || d.ShopID == "" || d.ShopID == null) {
            lib.showError("商户名称不能为空");
            return false;
        }
        if (tYmd != "" && tYmd.length < 12) {
            lib.showError("消费时间时分秒必填");
            return false;
        }

        if (d.TradeTimeStr == "") {
            lib.showError("消费时间不能为空");
            return false;
        }
        if (d.Amount == "") {
            lib.showError("消费金额不能为空");
            return false;
        }
        else {
            var fix_amountTest = /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/;
            if (fix_amountTest.test(d.Amount) == false) {
                lib.showError("请输入有效的消费金额");
                return false;
            }
            else if (d.Amount <= 0) {
                lib.showError("消费金额必须大于0");
                return false;
            }
        }


        return true;
    }
}
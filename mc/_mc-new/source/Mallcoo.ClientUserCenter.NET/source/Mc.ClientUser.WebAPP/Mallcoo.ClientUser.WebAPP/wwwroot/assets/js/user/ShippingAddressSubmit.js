
var RegisterShippingAddress = $SiteDomain_API + 'user/RegisterShippingAddress'
var shippingAdressURL = $SiteDomain_API + 'user/GetShippingAddress';

//初始化
var InitData = function () {
    invokeAPI(shippingAdressURL, { ID: $("#ID").val(), UID: _st_uid }, {
        successCallback: function (res) {
            if (res.m == 1 && res != null && res.d != null) {
                if (res.d.ID > 0) {
                    var provincialAreasNew = res.d.ProvincialAreasNew;
                    var codes = '';
                    if (provincialAreasNew) {
                        const json = JSON.parse(provincialAreasNew)
                        const districtsID = json.DistrictsID ? json.DistrictsID : ''
                        codes = json.ProvinceID + ',' + json.CityID + ',' + districtsID
                    }
                    $("#ShippingName").val(res.d.ShippingName);
                    $("#Mobile").val(res.d.Mobile);
                    $("#Post").val(res.d.Post);
                    $("#txtProvincialAreas").val(res.d.ProvincialAreas);
                    $("#txtProvincialAreas").attr('data-codes', codes);
                    $("#Address").val(res.d.Address);
                    if (res.d.IsDefaultAddress) {
                        $("#divIsDefault").addClass("cur");
                    } else {
                        $("#divIsDefault").show();
                    }

                    $("#divPage").show();
                }
            }
        },
        errorCallback: function (res) {
            ui_ctrl.showError(errMsg(res.e));
        }
    });
};
//数据验证
var DataValidate = function () {

    if (util.isNullOrEmpty($("#ShippingName").val())) {
        lib.showError("收件人姓名不能为空");
        return false;
    } else if ($("#ShippingName").val().length > 10) {
        lib.showError("收件人姓名不能超过10个字");
        return false;
    }
    if (util.isNullOrEmpty($("#Mobile").val())) {
        lib.showError("联系电话不能为空");
        return false;
    }
    if (!util.isNullOrEmpty($("#Mobile").val()) && !util.isMobile($("#Mobile").val())) {
        lib.showError("请输入正确的手机号码");
        return false;
    }

    if (!util.isNullOrEmpty($("#Post").val()) && !util.isNum($("#Post").val())) {
        lib.showError("请输入正确的邮政编码");
        return false;
    }

    if (!util.isNullOrEmpty($("#Post").val()) && $("#Post").val().length > 6) {
        lib.showError("邮政编码不能超过6位数");
        return false;
    }

    if (util.isNullOrEmpty($("#txtProvincialAreas").val())) {
        lib.showError("省市区不能为空");
        return false;
    }
    if (util.isNullOrEmpty($("#Address").val())) {
        lib.showError("详细地址不能为空");
        return false;
    } else if ($("#Address").val().length > 60) {
        lib.showError("详细地址不能超过60个字");
        return false;
    }

    return true;
}

$("#btnSave").click(function () {
    if (DataValidate()) {
        var areas = $("#txtProvincialAreas").val();
        var codes = document.getElementById('txtProvincialAreas').getAttribute('data-codes');
        var provincialAreasNew = ''
        if (codes) {
            if (codes.split(",").length < 3) {
                provincialAreasNew = '{"ProvinceID":' + codes.split(",")[0] + ',"CityID":' + codes.split(",")[1] + ',"Province":"' + areas.split(" ")[0] + '","City":"' + areas.split(" ")[1] + '"}'
            } else {
                provincialAreasNew = '{"ProvinceID":' + codes.split(",")[0] + ',"CityID":' + codes.split(",")[1] + ',"DistrictsID":' + codes.split(",")[2]
                    + ',"Province":"' + areas.split(" ")[0] + '","City":"' + areas.split(" ")[1] + '","Districts":"' + areas.split(" ")[2] + '"}'
            }
        }
        var infoData = {
            ID: $("#ID").val(),
            UID: _st_uid,
            ShippingName: $("#ShippingName").val().trim(),
            Mobile: $("#Mobile").val(),
            Post: $("#Post").val().trim(),
            ProvincialAreas: areas,
            ProvincialAreasNew: provincialAreasNew,
            Address: $("#Address").val().trim(),
            IsDefaultAddress: $("#divIsDefault").hasClass("cur") ? true : false
        };

        invokeAPI(RegisterShippingAddress, infoData, {
            successCallback: function (res) {
                issubmit = false;
                if (res.m == 1) {
                    if (!util.isNullOrEmpty($("#ID").val())) {
                        var address = util.getCookie("_SelShippingAddress");
                        var addressobj = JSON.parse(address);
                        if (!util.isNullOrEmpty(address) && addressobj != null && addressobj.ID == $("#ID").val()) {
                            util.delCookie("_SelShippingAddress", "", $CookieCommonDomain);
                        }
                    }

                    app.backPage();
                } else {
                    lib.showError(res.e);
                }
            },
            errorCallback: function (res) {
                lib.showError(res.e);
            },
            showLoadingFun: function () { }
        });
    }
});


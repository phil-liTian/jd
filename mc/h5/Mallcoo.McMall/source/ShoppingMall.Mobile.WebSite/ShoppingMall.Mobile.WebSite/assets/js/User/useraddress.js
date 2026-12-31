//新增/编辑 收货地址页面
(function ($) {
    //alert mobiscroll
    function resizeFunc() {
        var nowH = document.documentElement.clientHeight;//获取当前的页面可见高度
        //if(nowH == h){
        if (nowH >= (h - 5) && nowH <= (h + 5)) {
            switch (nowAlert) {
                case "province":
                    setTimeout(function () {
                        province.mobiscroll('show');
                    }, 100);
                    nowAlert = "";
                    break;
                case "city":
                    setTimeout(function () {
                        city.mobiscroll('show');
                    }, 100);
                    nowAlert = "";
                    break;
                case "county":
                    setTimeout(function () {
                        county.mobiscroll('show');
                    }, 100);
                    nowAlert = "";
                    break;
                case "town":
                    setTimeout(function () {
                        town.mobiscroll('show');
                    }, 100);
                    nowAlert = "";
                    break;
            }
            return false;
        }
    }

    //提交地址信息
    function postAddress(data) {
        var back = function () {
            app.gotoPage(userAddressListUrl);
        };
        if (addrId > 0) {
            data = {
                postData: JSON.stringify(data)
            };
            invokeAPIAsync("UserInfo/UpdateById", data, true, "post", function (res) {
                dialog("修改成功", back);
            });
        }
        else {
            invokeAPIAsync("UserInfo/AddUserAddress", data, true, "post", function (res) {
                dialog("保存成功", back);
            });
        }
    }

    //初始化省显示
    function initProv(pid) {
        initProvData(function () {
            var htmlStr = '';
            var provList = regionData["_provs"];

            for (var i in provList) {
                htmlStr += '<li data-val="' + i + '">' + provList[i] + '</li>';
            }
            $("#province").html(htmlStr);

            province = $("#province").mobiscroll().list({
                mode: "scroller",
                display: "bottom",
                lang: "zh",
                placeholder: "省份",
                inputClass: "con-inpu",
                showInput: false,
                onSelect: function (id) {
                    var prov = $("#txtProvince").attr("data-val");
                    $("#txtProvince").attr("data-val", id);
                    $("#txtProvince").html(regionData["_provs"][id]);

                    if (id != prov) {
                        initCity(id);
                    }
                }
            });

            if (pid) {
                $("#txtProvince").attr("data-val", pid);
                $("#txtProvince").html(provList[pid]);
                province.mobiscroll("setVal", pid);
            }
        });
    }
    //初始化市显示
    function initCity(pid, cityId) {
        $("#txtCity").attr("data-val", "");
        $("#txtCity").html("市区");
        if (pid) {
            initCityData(pid, function () {
                var htmlStr = '';
                var citys = regionData[pid + "_citys"];
                for (var i in citys) {
                    htmlStr += '<li data-val="' + i + '">' + citys[i] + '</li>';
                }
                $("#city").html(htmlStr);

                city = $("#city").mobiscroll().list({
                    mode: "scroller",
                    display: "bottom",
                    lang: "zh",
                    placeholder: "省份",
                    inputClass: "con-inpu",
                    showInput: false,
                    onSelect: function (id) {
                        var cityVal = $("#txtCity").attr("data-val");

                        var provId = $("#txtProvince").attr("data-val");
                        $("#txtCity").attr("data-val", id);
                        $("#txtCity").html(regionData[provId + "_citys"][id]);
                        if (provId != id) {
                            initCounty(id);
                        }
                    }
                });
                if (cityId) {

                    $("#txtCity").attr("data-val", cityId);
                    $("#txtCity").html(citys[cityId]);

                    city.mobiscroll("setVal", cityId);
                }
                initCounty();
            });
        }
        else {
            $("#city").empty();
            city = null;
        }
    }
    //初始化区显示
    function initCounty(cityId, countyId) {
        $("#txtdistrict").attr("data-val", "");
        $("#txtdistrict").html("地区");
        if (cityId) {
            initCountyData(cityId, function () {
                var htmlStr = '';
                var countys = regionData[cityId + "_countys"];
                for (var i in countys) {
                    htmlStr += '<li data-val="' + i + '">' + countys[i] + '</li>';
                }
                $("#county").html(htmlStr);

                county = $("#county").mobiscroll().list({
                    mode: "scroller",
                    display: "bottom",
                    lang: "zh",
                    placeholder: "省份",
                    inputClass: "con-inpu",
                    showInput: false,
                    onSelect: function (id) {

                        var cityId = $("#txtCity").attr("data-val");
                        $("#txtdistrict").attr("data-val", id);
                        $("#txtdistrict").html(regionData[cityId + "_countys"][id]);
                        if (cityId != id) {
                            initTown(id);
                        }
                    }
                });
                if (countyId) {
                    county.mobiscroll("setVal", countyId);

                    $("#txtdistrict").attr("data-val", countyId);
                    $("#txtdistrict").html(countys[countyId]);
                }
                initTown();
            });
        }
        else {
            $("#county").empty();
            county = null;
        }
    }
    //初始化乡镇、街道显示
    function initTown(countyId, townId) {
        $("#txttown").attr("data-val", "");
        $("#txttown").html("乡镇、街道");
        $("#txttown").css({ "color": "#333" });
        if (countyId) {
            initTownData(countyId, function () {
                var htmlStr = '';
                var towns = regionData[countyId + "_towns"];

                if (JSON.stringify(regionData[countyId + "_towns"]) == "{}") {
                    $("#town").html(htmlStr);
                    town = null;
                    $("#txttown").html("暂无");
                    return;
                }

                for (var i in towns) {
                    htmlStr += '<li data-val="' + i + '">' + towns[i] + '</li>';
                }
                $("#town").html(htmlStr);

                town = $("#town").mobiscroll().list({
                    mode: "scroller",
                    display: "bottom",
                    lang: "zh",
                    placeholder: "省份",
                    inputClass: "con-inpu",
                    showInput: false,
                    onSelect: function (id) {

                        var countyId = $("#txtdistrict").attr("data-val");
                        $("#txttown").attr("data-val", id);
                        $("#txttown").css({ "color": "#333" });
                        $("#txttown").html(regionData[countyId + "_towns"][id]);
                    }
                });
                if (townId) {
                    town.mobiscroll("setVal", townId);

                    $("#txttown").attr("data-val", townId);
                    $("#txttown").html(towns[townId]);
                }
            });
        }
        else {
            $("#town").empty();
            town = null;
        }
    }

    //初始化省份数据
    function initProvData(callback) {
        if (!regionData["_provs"]) {
            invokeAPIAsync("/user/GetRegionList", { getProvince: true }, false, "post", function (res) {
                var provList = res.d;
                var provs = regionData["_provs"] = {};

                for (var i = 0; i < provList.length; i++) {
                    provs[provList[i].ID] = provList[i].Name;
                }
                callback();
            });
        }
        else {
            callback();
        }
    }
    //初始化市区数据
    function initCityData(provId, callback) {
        if (!regionData[provId + "_citys"]) {
            invokeAPIAsync("/user/GetRegionList", { provinceId: provId }, false, "post", function (res) {
                var cityList = res.d;
                var citys = regionData[provId + "_citys"] = {};
                for (var i = 0; i < cityList.length; i++) {
                    citys[cityList[i].ID] = cityList[i].Name;
                }
                callback();
            });
        }
        else {
            callback();
        }
    }
    //初始化地区数据
    function initCountyData(cityId, callback) {
        if (!regionData[cityId + "_countys"]) {
            invokeAPIAsync("/user/GetRegionList", { cityId: cityId }, false, "post", function (res) {
                var countyList = res.d;
                var countys = regionData[cityId + "_countys"] = {};
                for (var i = 0; i < countyList.length; i++) {
                    countys[countyList[i].ID] = countyList[i].Name;
                }
                callback();
            });
        }
        else {
            callback();
        }
    }
    //初始化乡镇、街道数据
    function initTownData(countyId, callback) {
        if (!regionData[countyId + "_towns"]) {
            invokeAPIAsync("/user/GetRegionList", { countyId: countyId }, false, "post", function (res) {
                var townList = res.d;
                var towns = regionData[countyId + "_towns"] = {};
                for (var i = 0; i < townList.length; i++) {
                    towns[townList[i].ID] = townList[i].Name;
                }
                callback();
            });
        }
        else {
            callback();
        }
    }

    //数据校验
    function checkData(data) {
        if (util.isNullOrEmpty(data.userName)) {
            dialog("请填写收货人");
            return false;
        }
        if (!util.isMobile(data.mobile)) {
            dialog("请填写手机号");
            return false;
        }
        //省份
        if (!util.isNum(data.provinceId)) {
            dialog("请选择省份");
            return false;
        }
        //市区
        if (!util.isNum(data.cityId)) {
            dialog("请选择市区");
            return false;
        }
        //地区
        if (!util.isNum(data.districtId)) {
            dialog("请选择地区");
            return false;
        }
        //乡镇、街道
        if (JSON.stringify(regionData[data.districtId + "_towns"]) != "{}" && !util.isNum(data.townId)) {
            dialog("请选择乡镇、街道");
            $("#txttown").css({ "color": "red" });
            return false;
        }
        if (util.isNullOrEmpty(data.address)) {
            dialog("请填写地址");
            return false;
        }
        if (util.isNullOrEmpty(data.zipcode)) {
            dialog("请填写邮编");
            return false;
        }

        return true;
    }

    function userAddress() {
        this.init = function () {
            //修改
            if (addrId != 0) {
                $(".wrap .tit").html("编辑收货地址");
                invokeAPIAsync("/UserInfo/GetByUidAndId", {
                    addrId: addrId
                }, true, null
                    , function (res) {
                        if (res.m == 1) {
                            var addr = res.d.addr;
                            var provId = addr.ProvinceID;
                            var cityId = addr.CityID;
                            var countyId = addr.DistrictID;
                            var townId = addr.TownID;

                            var townList = res.d.towns;
                            var towns = regionData[countyId + "_towns"] = {};
                            for (var i = 0; i < townList.length; i++) {
                                towns[townList[i].id] = townList[i].name;
                            }

                            var countyList = res.d.districts;
                            var countys = regionData[cityId + "_countys"] = {};
                            for (var i = 0; i < countyList.length; i++) {
                                countys[countyList[i].id] = countyList[i].name;
                            }

                            var cityList = res.d.citys;
                            var citys = regionData[provId + "_citys"] = {};
                            for (var i = 0; i < cityList.length; i++) {
                                citys[cityList[i].id] = cityList[i].name;
                            }

                            var provList = res.d.provs;
                            var provs = regionData["_provs"] = {};

                            for (var i = 0; i < provList.length; i++) {
                                provs[provList[i].id] = provList[i].name;
                            }

                            initProv(provId);
                            initCity(provId, cityId);
                            initCounty(cityId, countyId);
                            initTown(countyId, townId);

                            if (JSON.stringify(regionData[countyId + "_towns"]) != "{}" && townId==0) {
                                $("#txttown").css({ "color": "red" });
                            }

                            $("#txtMobile").val(addr.Mobile);
                            $("#txtUserName").val(addr.UserName);
                            $("#txtAddress").val(addr.Address);
                            $("#txtZipCode").val(addr.ZipCode);

                            if (addr.IsFrequent) {
                                $("#ckbIsF").addClass("cofcoic-radio");
                            }
                            else {
                                $("#ckbIsF").removeClass("cofcoic-radio");
                            }
                        }
                        else {
                            dialog(res.data.e, function () {
                                app.gotoPage(userAddressListUrl);
                            });
                        }
                    });
            }
            else {
                $(".wrap .tit").html("新增收货地址");
                initProv();
            }
        }
        this.event = function () {
            //防止在app里面，弹出键盘时影响下拉弹窗的位置
            $(window).resize(function () {
                setTimeout(resizeFunc(), 50);
            })

            //保存
            $("#btnSave").tapLive(function () {
                var data = {
                    id: addrId,
                    userName: $("#txtUserName").val().trim(),
                    mobile: $("#txtMobile").val().trim(),
                    zipcode: $("#txtZipCode").val().trim(),
                    provinceId: $("#txtProvince").attr("data-val") || 0,
                    cityId: $("#txtCity").attr("data-val") || 0,
                    districtId: $("#txtdistrict").attr("data-val") || 0,
                    townId: $("#txttown").attr("data-val") || 0,
                    address: $("#txtAddress").val().trim(),
                    isFrequent: $("#ckbIsF").hasClass("cofcoic-radio")
                };
                //数据校验
                var checkResult = checkData(data);
                if (!checkResult) {
                    return false;
                }

                postAddress(data);

            });

            //默认按钮
            $("#ckbIsFCon").tapLive(function () {
                $("#ckbIsF").hasClass("cofcoic-radio") ? $("#ckbIsF").removeClass("cofcoic-radio") : $("#ckbIsF").addClass("cofcoic-radio");
            });

            //省点击
            $("#txtProvinceRow").tapLive(function () {
                if (province) {
                    //在Android或IOS的app中，则用窗体高度变动的方法显示滚动框，否则直接显示（防止在手机键盘出现的情况下弹出滚动框会出问题）
                    if (_type == 1) {
                        nowAlert = "province";
                        resizeFunc();
                    }
                    else if (_type == 2) {
                        setTimeout(function () {
                            province.mobiscroll('show');
                            var time1 = setInterval(function () {
                                province.mobiscroll('position');
                            }, 200);
                            setTimeout(function () {
                                clearInterval(time1);
                            }, 3000)
                        }, 100);
                    }
                    else {
                        setTimeout(function () {
                            province.mobiscroll('show');
                        }, 100);
                    }
                }
            });
            //市点击
            $("#txtCityRow").tapLive(function () {
                if (city) {
                    if (_type == 1) {
                        nowAlert = "city";
                        resizeFunc();
                    }
                    else if (_type == 2) {
                        setTimeout(function () {
                            city.mobiscroll('show');
                            var time2 = setInterval(function () {
                                city.mobiscroll('position');
                            }, 200);
                            setTimeout(function () {
                                clearInterval(time2);
                            }, 3000)
                        }, 100);
                    }
                    else {
                        setTimeout(function () {
                            city.mobiscroll('show');
                        }, 100);
                    }
                }
            });
            //区点击
            $("#txtCountyRow").tapLive(function () {
                if (county) {
                    if (_type == 1) {
                        nowAlert = "county";
                        resizeFunc();
                    }
                    else if (_type == 2) {
                        setTimeout(function () {
                            county.mobiscroll('show');
                            var time3 = setInterval(function () {
                                county.mobiscroll('position');
                            }, 200);
                            setTimeout(function () {
                                clearInterval(time3);
                            }, 3000)
                        }, 100);
                    }
                    else {
                        setTimeout(function () {
                            county.mobiscroll('show');
                        }, 100);
                    }
                }
            });
            //乡镇、街道点击
            $("#txtTownRow").tapLive(function () {
                if (town) {
                    if (_type == 1) {
                        nowAlert = "town";
                        resizeFunc();
                    }
                    else if (_type == 2) {
                        setTimeout(function () {
                            town.mobiscroll('show');
                            var time4 = setInterval(function () {
                                town.mobiscroll('position');
                            }, 200);
                            setTimeout(function () {
                                clearInterval(time4);
                            }, 3000)
                        }, 100);
                    }
                    else {
                        setTimeout(function () {
                            town.mobiscroll('show');
                        }, 100);
                    }
                }
            });
        }
    }

    window.userAddress = new userAddress;
})(Zepto || jQuery);
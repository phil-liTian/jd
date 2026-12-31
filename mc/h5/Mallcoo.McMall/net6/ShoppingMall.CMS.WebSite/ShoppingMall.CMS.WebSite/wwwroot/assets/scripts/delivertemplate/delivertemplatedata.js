var deliver = function () {
    var addressList = [];
    //加载城市数据
    var LoadData = function (id, suff) {

        var optionStr = "";
        var parentId = $("#ProvinceAddress" + suff).val();
        var cityId = $("#CityAddress" + suff).val();
        if (cityId != null && cityId != "") {
            parentId = cityId;
        }
        var postData = {
            parentId: parentId
        };

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: urlChange("/Region/GetByParentId"),
            success: function (res) {
                if (res != null && res != "") {
                    if (res.total > 0) {
                        optionStr += "<option value=''>请选择</option>";
                    }
                    for (var i = 0; i < res.regionList.length; i++) {
                        if (res.regionList[i].ID == id) {
                            optionStr += "<option value='" + res.regionList[i].ID + "' selected>" + res.regionList[i].Name + "</option>";
                        }
                        else {
                            optionStr += "<option value='" + res.regionList[i].ID + "' >" + res.regionList[i].Name + "</option>";
                        }
                    }
                    if (optionStr != "") {
                        if (cityId != null && cityId != "") {
                            $("#divAreaAddress" + suff).css("display", "block");
                            $("#AreaAddress" + suff).html(optionStr);
                        }
                        else {
                            $("#divCityAddress" + suff).css("display", "block");
                            $("#CityAddress" + suff).html(optionStr);
                        }
                    }
                } else {
                }
            },
            error: function (res) {
            }
        });

    }


    //获取分页列表
    var getdelivery = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        var data = $("#formInfo").ToMVCData();
        data.PageIndex = pageIndex;
        var url = "/DeliverTemplate/ListData";
        if (isPcl == 1) {
            url = "/DeliverTemplate/ListDataPCL";
        }
        if (isGroup) {
            url = "/PCL/DeliverTemplate/ListDataGroup";
        }
        $.ajax({
            type: "POST",
            data: data,
            url: urlChange(url),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.AlertMessage) {
                    App.showTips(res.AlertMessage, 2500);
                }
                else {
                    if (res != null && res != "") {
                        $('#divList').html(res);
                    } else {
                        $('#divList').html("暂无数据");
                    }
                }
            },
            error: function (res) {
            }
        });
    }

    //注册事件
    var handleFreightTemplate = function () {
        //选择省份
        $("#ProvinceAddress").change(function () {
            $("#divCityAddress").css("display", "none");
            $("#divAreaAddress").css("display", "none");
            $("#CityAddress").empty();
            $("#AreaAddress").empty();
            LoadData(null, "");
        });
        //选择城市
        $("#CityAddress").change(function () {
            $("#divAreaAddress").css("display", "none");
            $("#AreaAddress").empty();
            LoadData(null, "");
        });



        //查询
        $("#btnSearch").click(function () {
            getdelivery(1);
        });

        $('#KeyWords').keypress(function (e) {
            if (e.which == 13) {
                getdelivery(1);
            }
        });

        $("#ProvinceAddress_1").change(function () {
            $("#divCityAddress_1").css("display", "none");
            $("#divAreaAddress_1").css("display", "none");
            $("#CityAddress_1").empty();
            $("#AreaAddress_1").empty();
            LoadData(null, "_1");
        });
        //选择城市
        $("#CityAddress_1").change(function () {
            $("#divAreaAddress_1").css("display", "none");
            $("#AreaAddress_1").empty();
            LoadData(null, "_1");
        });

    }

    var setPickUp = function () {
        getList();
        formReset();
        $(".updBtn,.canBtn").hide();
        $('#settingDiv').modal({ backdrop: 'static' });
        $("#settingDiv").modal("show");
    }
    var formReset = function () {
        $("#hidID").val("");
        $("#ProvinceAddress_1").val("");
        $("#CityAddress_1").val("");
        $("#AreaAddress_1").val("");
        $("#Address_1").val("");
        $("#divCityAddress_1").css("display", "none");
        $("#divAreaAddress_1").css("display", "none");
    }

    var addAddress = function () {
        var provinceAddressID = $("#ProvinceAddress_1").val();
        var provinceAddressTxt = $("#ProvinceAddress_1").find("option:selected").text();
        var cityAddressID = $("#CityAddress_1").val();
        var cityAddressTxt = $("#CityAddress_1").find("option:selected").text();
        var areaAddressID = $("#AreaAddress_1").val();
        var areaAddressTxt = $("#AreaAddress_1").find("option:selected").text();
        var longitude = $("#Longitude_1").val();
        var latitude = $("#Latitude_1").val();
        var address = $("#Address_1").val();
        if (provinceAddressID == "") {
            App.showTips("请选择省");
            return;
        } else if (cityAddressID == "") {
            App.showTips("请选择市");
            return;
        } else if (areaAddressID == "") {
            App.showTips("请选择区");
            return;
        } else if (address.trim() == "") {
            App.showTips("请填写自提点的具体地址");
            return;
        } else if (address.trim().length < 5 || address.trim().length > 40) {
            App.showTips("请填写自提点的具体地址，5-40字以内");
            return;
        } else if (addressList.length >= 50) {
            App.showTips("最多可添加3条自提点地址");
            return;
        }
        if (longitude == 0 || latitude == 0) {
            App.showTips("请填写经纬度");
            return;
        }
        var data = {
            ID: 0,
            pID: provinceAddressID,
            pTxt: provinceAddressTxt,
            cID: cityAddressID,
            cTxt: cityAddressTxt,
            aID: areaAddressID,
            aTxt: areaAddressTxt,
            address: address,
            shopID: $("#ShopID").val(),
            mallID: $("#MallID").val(),
            groupID: groupId,
            longitude: longitude,
            latitude: latitude

        };

        save(data)
    }

    var editAddress = function (i) {
        var item = {};
        $(addressList).each(function (index, e) {
            if (index == i) {
                item = e;
            }
        })
        $("#hidID").val(item.ID);
        $("#ProvinceAddress_1").val(item.pID);
        $("#ProvinceAddress_1").trigger("change");
        $("#CityAddress_1").val(item.cID);
        $("#CityAddress_1").trigger("change");
        $("#AreaAddress_1").val(item.aID);
        $("#Address_1").val(item.address);
        $("#Longitude_1").val(item.longitude);
        $("#Latitude_1").val(item.latitude);
        $(".addBtn").hide();
        $(".updBtn,.canBtn").show();
    }
    var isDelProcessing = false;
    var delAddress = function (i) {
        var item = {};
        $(addressList).each(function (index, e) {
            if (index == i) {
                item = e;
            }
        })
        if (isDelProcessing) { return; }
        var data = {
            mallId: $("#MallID").val(),
            PickUpConfigID: item.ID,
            groupID: groupId
        }
        var url = "/DeliverTemplate/PickUpConfigIsBind";
        if (isGroup) {
            url = "/PCL/DeliverTemplate/PickUpConfigIsBindForGroup"
        }
        $.ajax({
            type: "post",
            url: url,
            traditional: true,
            data: data,
            dataType: "JSON",
            success: function (res) {
                var tip_msg = "确定删除提货点？";
                if (res.Data) {
                    tip_msg = "当前提货点已关联了商品，是否确定删除？";
                }
                delConfig(data, tip_msg);
            },
            error: function () {
                isDelProcessing = false;
                App.showTips("调用接口失败");
            }
        })
    }
    //删除自提配置
    var delConfig = function (data, tip_msg) {
        var url = "/DeliverTemplate/DelPickUpConfig";
        if (isGroup) {
            url = "/PCL/DeliverTemplate/DelPickUpConfigForGroup"
        }
        App.showConfirm({
            msg: tip_msg, yesBtnShow: true, yesBtnCallback: function () {
                $.ajax({
                    type: "post",
                    url: url,
                    traditional: true,
                    data: data,
                    dataType: "JSON",
                    success: function (res) {
                        isDelProcessing = false;
                        if (res.Code == 1) {
                            App.showTips("删除成功", 2000);
                            getList();
                            return;
                        }
                        App.showTips("删除失败:" + res.Message, 2000);
                    },
                    error: function () {
                        isDelProcessing = false;
                        App.showTips("调用接口失败");
                    }
                })

            }, cancelBtnShow: true, cancelBtnCallback: function () {
                isDelProcessing = false;
            }
        })
    }

    var updateAddress = function () {
        var Id = $("#hidID").val();
        var provinceAddressID = $("#ProvinceAddress_1").val();
        var cityAddressID = $("#CityAddress_1").val();
        var areaAddressID = $("#AreaAddress_1").val();
        var address = $("#Address_1").val();
        var longitude = $("#Longitude_1").val();
        var latitude = $("#Latitude_1").val();
        if (provinceAddressID == "") {
            App.showTips("请选择省");
            return;
        } else if (cityAddressID == "") {
            App.showTips("请选择市");
            return;
        } else if (areaAddressID == "") {
            App.showTips("请选择区");
            return;
        } else if (address.trim() == "") {
            App.showTips("请填写自提点的具体地址");
            return;
        } else if (address.trim().length < 5 || address.trim().length > 40) {
            App.showTips("请填写自提点的具体地址，限5-40字以内");
            return;
        }
        if (longitude == 0 || latitude == 0) {
            App.showTips("请填写经纬度");
            return;
        }
        var data = {
            ID: Id,
            pID: provinceAddressID,
            cID: cityAddressID,
            aID: areaAddressID,
            address: address,
            shopID: $("#ShopID").val(),
            mallID: $("#MallID").val(),
            groupID: groupId,
            longitude: longitude,
            latitude: latitude
        };
        $(".updBtn,.canBtn").hide();
        if (addressList.length >= 50) {
            $(".addBtn").hide();
        } else {
            $(".addBtn").show();
        }
        save(data);
    }

    var bindList = function () {
        var str = "";
        $(addressList).each(function (index, e) {
            str += '<div class="col-md-12 list_item"> <div>地址' + (index + 1) + '： ' + e.pTxt + e.cTxt + e.aTxt + e.address + '(' + e.longitude + ',' + e.latitude + ') </div> <div> <a href="javascript:void(0);" onclick="deliver.editAddress(' + index + ')">编辑</a> <a href="javascript:void(0);" onclick="deliver.delAddress(' + index + ')">删除</a> </div> </div>';
        });
        $(".list_address").html(str);
    }

    var cancel = function () {
        $(".updBtn,.canBtn").hide();
        if (addressList.length >= 50) {
            $(".addBtn").hide();
        } else {
            $(".addBtn").show();
        }
        formReset();
    }

    var save = function (param) {
        var url = "/DeliverTemplate/SaveStorPickUpConfig";
        if (isGroup) {
            url = "/PCL/DeliverTemplate/SaveStorPickUpConfigForGroup"
        }
        $.ajax({
            type: "post",
            url: url,
            traditional: true,
            data: param,
            dataType: "JSON",
            success: function (res) {
                formReset();
                getList();
            },
            error: function () {
                App.showTips("调用接口失败");
            }
        })
    }

    var getList = function () {
        var shopID = $("#ShopID").val();
        var mallID = $("#MallID").val();
        var url = "/DeliverTemplate/GetStorPickUpConfig";
        if (isGroup) {
            url = "/PCL/DeliverTemplate/GetStorPickUpConfigForGroup"
        }
        $.ajax({
            type: "Get",
            url: url,
            data: { shopID, mallID, mgroupId:groupId },
            traditional: true,
            dataType: "JSON",
            success: function (res) {
                if (res.Code == 1) {
                    addressList = [];
                    $(res.Data).each(function (index, e) {
                        addressList.push({
                            ID: e.ID,
                            pID: e.PID,
                            pTxt: e.PText,
                            cID: e.CID,
                            cTxt: e.CText,
                            aID: e.AID,
                            aTxt: e.AText,
                            address: e.Address,
                            shopID: $("#ShopID").val(),
                            mallID: $("#MallID").val(),
                            longitude: e.Longitude,
                            latitude: e.Latitude,

                        });
                    })
                    bindList();
                    if (addressList.length >= 50) {
                        $(".addBtn").hide();
                    }

                } else {
                    App.showTips(res.Message);
                }

            },
            error: function () {
                App.showTips("调用接口失败");
            }
        })
    }

    var setPickUpPreTime = function () {
        $('#setPickUpDialog').modal({ backdrop: 'static' });
        $("#setPickUpDialog").modal("show");
        getPickUpTime();
    }

    var getPickUpTime = function () {
        var shopID = $("#ShopID").val();
        var mallID = $("#MallID").val();
        var url = "/DeliverTemplate/GetShopPickUpTimeConfig";
        if (isGroup) {
            url = "/PCL/DeliverTemplate/GetShopPickUpTimeConfigForGroup";
        }
        $.ajax({
            type: "POST",
            url: url,
            data: { shopID, mallID, groupId },
            dataType: "JSON",
            success: function (res) {
                if (res.Code == 1) {
                    $("#earliest_time").val(res.Data.EarliestTime || "");
                    $("#latest_time").val(res.Data.LatestTime || "");
                    $("#longest_period").find('option[value=' + res.Data.LongestPeriod + ']').attr("selected", true);
                    $("#shortest_interval").find('option[value=' + res.Data.ShortestInterval + ']').attr("selected", true);
                } else {
                    App.showTips(res.Message);
                }

            },
            error: function () {
                App.showTips("调用接口失败");
            }
        })
    }
    //初始化 inputmask
    var initInputmask = function () {
        $(".inputmask").each(function (index, item) {
            Inputmask("hh:mm").mask($(item));
        });
    }
    var savePickUpPreTimeComfig = function () {
        var data = {
            shopID: $("#ShopID").val(),
            mallID: $("#MallID").val(),
            groupId: groupId,
            EarliestTime: $("#earliest_time").val(),
            LatestTime: $("#latest_time").val(),
            LongestPeriod: $("#longest_period option:selected").val(),
            ShortestInterval: $("#shortest_interval option:selected").val(),
        }
        var url = "/DeliverTemplate/SaveShopPickUpTimeConfig";
        if (isGroup) {
            url = "/PCL/DeliverTemplate/SaveShopPickUpTimeConfigForGroup";
        }
        $.ajax({
            type: "POST",
            url: url,
            data: data,
            dataType: "JSON",
            success: function (res) {
                if (res.Code == 1) {
                    App.showTips("保存成功");
                    $("#setPickUpDialog").modal("hide");
                } else {
                    App.showTips(res.Message);
                }

            },
            error: function () {
                App.showTips("调用接口失败");
            }
        })
    }


    return {
        //main function to initiate the module
        init: function () {
            handleFreightTemplate();
            getdelivery(1);
            initInputmask();
        },
        getdelivery: getdelivery,
        setPickUp: setPickUp,
        addAddress: addAddress,
        updateAddress: updateAddress,
        editAddress: editAddress,
        cancel: cancel,
        setPickUpPreTime: setPickUpPreTime,
        savePickUpPreTimeComfig: savePickUpPreTimeComfig,
        delAddress: delAddress
    };

}();
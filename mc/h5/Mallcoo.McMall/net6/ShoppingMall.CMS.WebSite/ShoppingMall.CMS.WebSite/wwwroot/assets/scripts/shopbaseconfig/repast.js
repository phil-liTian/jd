(function () {
    function init() {

        initInputmask();
    }
    var flag = false;
    //保存
    function save() {

        if (flag) {
            return;
        }

    
        var data = $("#form1").ToMVCData();
        var shopPickUpConfigs = [];
        var isTrue = true;
        $("input[name='DeliverType']:checked").each(function () {
            var val = $(this).val();
            var isOk = getPickUpConfig(val, shopPickUpConfigs)
            if (!isOk) { isTrue = false; return; }
        })
        if (!isTrue) {
            return;
        }
        if (shopPickUpConfigs.length == 0) {
            App.showTips("请选择配送方式", 2500);
            return;
        }
        data.shopPickUpConfigs = shopPickUpConfigs;
        data.ShowTakeOutProduct = data.ShowTakeOutProduct == "on" ? true : false;
        flag = true;
        $('#btnSave').attr("disabled", "disabled");
        $.ajax({
            type: "POST",
            data: data,
            url: "/ShopBaseConfig/SaveRepastConfig",
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips(res.Message, 2500);
                } else {
                    App.showTips("保存成功", 2500);
                }
             
            },
            error: function (res) {
                App.showTips("保存失败", 2500);
              
            },
            complete: function (res) {
                flag = false;
                $('#btnSave').attr("disabled", false);
            }
        });
    }

    var getPickUpConfig = function (type, shopPickUpConfigs) {
        if (type == 1) {
            var storePickUpConfigID = $("#storePickUpConfigIDforTS").val();
            if (!storePickUpConfigID) {
                App.showTips("请选择堂食地址", 2500);
                return false;
            }
            var config = {
                timeType: 8,
                pickUpConfigIDList: [storePickUpConfigID]
            }
            shopPickUpConfigs.push(config);
            return true;
        }
        if (type == 2) {
            if (selectPickUpIDList.length == 0) {
                App.showTips("及时配送，请选择自提点", 2500);
                return false;
            }
            var type = $("#DeliveryType_2 .timeType").val();
            var time = $("#DeliveryType_2 #time").val();
            if (!time) {
                App.showTips("请填写超过预约时段小时/天配置", 2500);
                return false;
            }
            var config = {
                timeType: type==2?5:4,
                pickUpConfigIDList: selectPickUpIDList,
                time:time,
                overDueType: $("#DeliveryType_2 #overDueType").val(),
            }
            shopPickUpConfigs.push(config);
            return true;
        }
        if (type == 3) {
            var storePickUpConfigID = $("#storePickUpConfigID").val();
            if (!storePickUpConfigID) {
                App.showTips("请选择到店提货地址", 2500);
                return false;
            }
            var type = $("#DeliveryType_3 .timeType").val();
            var time = $("#DeliveryType_3 #time").val();
            if (!time) {
                App.showTips("请填写超过预约时段小时/天配置", 2500);
                return false;
            }
            var config = {
                timeType: type == 2 ? 7 : 6,
                pickUpConfigIDList: [storePickUpConfigID],
                time: time,
                overDueType: $("#DeliveryType_3 #overDueType").val(),
            }
            shopPickUpConfigs.push(config);
            return true;
        }
        return true;
    }

    //初始化 inputmask
    var initInputmask = function () {

        $("#takeOut_div").children("div:last").find("input").each(function (index, item) {
            Inputmask("hh:mm").mask($(item));
        });
    }


    var deliveryTypeChecked = function (obj, type) {
        var isChecked = $(obj).is(':checked');
        if (type == 1) {
            if (isChecked) {
                $("#DeliveryType_1").show();
            } else {
                $("#DeliveryType_1").hide();
            }
        } else if (type == 2) {
            if (isChecked) {
                $("#DeliveryType_2").show();
            } else {
                $("#DeliveryType_2").hide();
            }
        } else if (type == 3) {
            pickUpTypeChange();
            if (isChecked) {
                $("#DeliveryType_3").show();
            } else {
                $("#DeliveryType_3").hide();
            }
        }
    }

    var pickUpTypeChange = function () {
        var val = parseInt($("input[type='radio'][name='PickUpType']:checked").val());
        if (val == 1) {
            $("#DeliveryType_3_1").show();
            $("#DeliveryType_3_2").hide();

        } else if (val == 2) {
            $("#DeliveryType_3_1").hide();
            $("#DeliveryType_3_2").show();
        }
    }

    var pickUp_modal = function () {
        for (var i = 0; i < selectPickUpIDList.length; i++) {
            var id = selectPickUpIDList[i];
            $("input[name='pickupId'][value=" + id + "]").attr("checked", "checked");
        }
        $(':checkbox[name="pickupId"]').uniform();
        $("#select_pickup_modal").modal("show")
    }

    var refreshPickUp = function (id) {
        $.ajax({
            type: "Post",
            xhrFields: { withCredentials: true },
            url: urlChange("/ShopProduct/GetShopPickUp?shopID=" + $("#ShopID").val()),
            success: function (res) {
                if (res.Code != 1) {
                    App.showTips('获取自提点配置失败!');
                    return;
                }
                var selectId = $("#" + id).val();
                var data = res.Data;
                pickUpList = data;
                var isChecked = $("input[type='checkbox'][name='DeliverType'][value=2]").is(':checked');
                if (isChecked) {
                    $("#pickUp_address_list").html("");
                    for (var i = 0; i < data.length; i++) {
                        initSelectPK(i + 1, data[i]);
                    }
                    $(':checkbox[name="pickupId"]').uniform();
                    App.showTips("自提点刷新成功", 800);
                   
                }
                if (id == "storePickUpConfigIDForJS") {
                    return;
                }
                var str = "<option>请选择</option>";

                for (var i = 0; i < data.length; i++) {
                    if (selectId == data[i].ID) {
                        str += "<option value=" + data[i].ID + " selected >" + data[i].PText + data[i].CText + data[i].AText + data[i].Address + "</option>";
                    } else {
                        str += "<option value=" + data[i].ID + "  >" + data[i].PText + data[i].CText + data[i].AText + data[i].Address + "</option>";
                    }

                }
                $("#" + id).html(str);
                App.showTips("自提点刷新成功", 800)
            },
            error: function (res) {
                App.showTips('加载数据失败!');
            }
        });
    }

    var initSelectPK = function (index, item) {
        var _html = $($("#template_selectPickUp").text()).clone();
        _html.find("input[name='pickupId']").val(item.ID);
        var address = "地址" + index + ":" + item.PText + item.CText + item.AText + item.Address;
        _html.find(".addressDiv").html(address);
        $("#pickUp_address_list").append(_html);
    }

    var selectPickUpIDList = _selectPickUpIDList ||[];
    var selectConfirmPickUp = function () {
        var len = $('input[name="pickupId"]:checked').length
        if (len == 0) {
            App.showTips("请选择自提点")
            return;
        }
        selectPickUpIDList = [];
        $('input[name="pickupId"]:checked').each(function () {
            selectPickUpIDList.push(parseInt($(this).val()));
        })
        initPickUpSelecData();
        $("#select_pickup_modal").modal("hide")

    }

    var pickUpListJson = $("#pickUpListHide").val();
    var pickUpList = JSON.parse(pickUpListJson) || [];

    var initPickUpSelecData = function () {
        $("#storePickUpConfigIDForJS").empty();
        for (var i = 0; i < pickUpList.length; i++) {
            var item = pickUpList[i];
            if (selectPickUpIDList.indexOf(item.ID) == -1) { continue; }
            var optionText = '<option value="' + item.ID + '">' + item.PText + item.CText + item.AText + item.Address + '</option>';
            $("#storePickUpConfigIDForJS").append(optionText);
        }
    }
    initPickUpSelecData();
    var config = {
        save: save,
        deliveryTypeChecked: deliveryTypeChecked,
        pickUpTypeChange: pickUpTypeChange,
        pickUp_modal: pickUp_modal,
        refreshPickUp: refreshPickUp,
        selectConfirmPickUp: selectConfirmPickUp,
        init: init,
    }
    window.config = config;
})();
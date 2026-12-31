var ReturnUtil = function () {

    var approveCheck = function (returnOrderID, mallID, shopID, approveType, isPclOrder) {
        $("#returnMallID").val(mallID);
        $("#returnShopID").val(shopID);
        $("#returnOrderID").val(returnOrderID);
        $("#approveType").val(approveType);//1 公共商品库审核 2|商场层审核 3|商户层审核

        var shopAddressIndexUrl = "/ShopAddress/Edit/0?shopID=" + shopID;
        if (isGroup) {
            shopAddressIndexUrl = "/PCL/ShopAddress/GroupEdit/0?mgroupId=" + groupId;
        }
        $("#shopAddressAddUrl").attr("href", shopAddressIndexUrl);
        if (isPclOrder == 1) {
            $("#shopAddressAddUrl").attr("href", "#").html("");//公共商品库的订单不支持地址库管理
            $("#returnMallID").val(0);
        }

    }

    //加载城市数据
    //deepth，1|省，2|市区 3|区
    var loadRegionData = function (id, depth) {

        var optionStr = "";
        var parentId = 0;

        if (depth == 1) {
            parentId = 0;
        }
        else if (depth == 2) {
            parentId = $("#ProvinceAddress").val();
        }
        else if (depth == 3) {
            parentId = $("#CityAddress").val();
        }
        else if (depth == 4) {
            parentId = $("#DistrictAddress").val();
        }
        var postData = {
            parentId: parentId,
            depth: depth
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
                        if (depth == 1) {
                            $("#ProvinceAddress").html(optionStr);
                        }
                        else if (depth == 2) {
                            $("#divCityAddress").css("display", "block");
                            $("#CityAddress").html(optionStr);
                        }
                        else if (depth == 3) {
                            $("#divDistrictAddress").css("display", "block");
                            $("#DistrictAddress").html(optionStr);
                        }
                        else if (depth == 4) {
                            $("#divTownAddress").css("display", "block");
                            $("#TownAddress").html(optionStr);
                        }
                    }
                } else {
                }
            },
            error: function (res) {
            }
        });

    }

    //加载历史商户地址数据
    var loadShopAddressData = function (mallID, shopID) {

        var postData = {
            mallID: mallID,
            shopID: shopID,
            groupId: groupId
        };
        var optionStr = "";
        $("#shopAddressID").html("");
        var url = "/ShopAddress/GetShopAddressList";
        if (isGroup) {
            url = "/PCL/ShopAddress/GetShopAddressListForGroup?mgroupId=" + groupId;
        }
        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: urlChange(url),
            success: function (res) {
                if (res != null && res != "") {
                    if (res.total > 0) {
                        optionStr += "<option value='0'>请选择</option>";
                    }
                    for (var i = 0; i < res.shopAddressList.length; i++) {
                        var name = "【" + res.shopAddressList[i].Contact + " 收】" + res.shopAddressList[i].Province + res.shopAddressList[i].City + res.shopAddressList[i].District + res.shopAddressList[i].Town + res.shopAddressList[i].Address + "  ";
                        if (res.shopAddressList[i].Mobile == null || res.shopAddressList[i].Mobile == "") {
                            name += res.shopAddressList[i].Phone;
                        }
                        else {
                            name += res.shopAddressList[i].Mobile;
                        }

                        optionStr += "<option value='" + res.shopAddressList[i].ID + "' >" + name + "</option>";
                    }
                    $("#shopAddressID").html(optionStr);
                } else {
                }
            },
            error: function (res) {
            }
        });
    }

    //切换地址类型
    var changeAddressType = function (type) {
        if (type == 2) {
            $("#newShopAddressDiv").css("display", "block");//显示输入地址区域
            $("#shopAddressID").attr("disabled", "disabled");//禁用地址选择区域
        }
        else {
            $("#newShopAddressDiv").css("display", "none");//隐藏输入地址区域
            $("#shopAddressID").removeAttr("disabled");//启用地址选择区域
        }
    }

    //确认审核
    var confirmApprove = function () {
        var returnAddressType = $(":radio[name='returnAddressType']:checked").val();//1|用老地址，2| 用新地址

        var shopAddressID = 0;//选择的商户地址
        var approveType = $("#approveType").val();//1|公共商品库审核 2|商场层审核 3|商户层审核
        var returnOrderID = $("#returnOrderID").val();//退款单ID

        if (returnAddressType == 1) {

            shopAddressID = $("#shopAddressID").val();

            if (shopAddressID <= 0) {
                App.showTips("请选择已有地址");
                return false;
            }
        }
        else if (returnAddressType == 2) {//使用新增的地址

            if (validShopAddress() == false) {
                return false;
            }
        }

        var baseUrl = (approveType == 1 || approveType == 3) ? "/ReturnOrder/Approve" : "/MallReturnOrder/Approve";
        if (isGroup) {
            baseUrl ="/PCL/ReturnOrder/ApproveForGroup"
        }
        approve(returnOrderID, shopAddressID, baseUrl, returnAddressType);

    }

    //审核通过
    var approve = function (id, shopAddressID, baseUrl, returnAddressType) {
        App.showConfirm({
            msg: "确认要审核通过吗？", yesBtnShow: true, yesBtnCallback: function () {

                if (returnAddressType == 1) {
                    approveAjax(id, shopAddressID, false, baseUrl);
                }
                else if (returnAddressType == 2) {
                    saveAddressAndApproveAjax(baseUrl);
                }
            }, cancelBtnShow: true
        });

    }

    //审核通过ajax
    var approveAjax = function (id, shopAddressID, isForce, baseUrl) {
        var mallId = $("#MallID").val();
        var mid = $("#returnMallID").val();
        if (!mid) {
            mid = mallId;
        }
        $.ajax({
            type: "POST",
            url: baseUrl + "?id=" + id + "&isForce=" + isForce + "&shopAddressID=" + shopAddressID + "&mallId=" + mid + "&mgroupId=" + groupId,
            success: function (res) {
                if (res.AlertMessage) {
                    App.showConfirm({
                        msg: res.AlertMessage, yesBtnShow: true, yesBtnText: "退款审核通过", yesBtnCallback: function () {
                            approveAjax(id, shopAddressID, true, baseUrl);
                        }, cancelBtnShow: true, cancelBtnText: "关闭"
                    });
                }
                else {
                    App.showTips("审核成功", 2500, function () {
                        window.location.reload();//重载当前页面
                    });
                }
            },
            error: function (res) {
            }
        });
    };

    //保存新建的商户地址 并审核通过
    var saveAddressAndApproveAjax = function (baseUrl) {
        var shopAddress = $("#formReturnApprove").serializeObject();
        shopAddress.MallID = $("#returnMallID").val();
        shopAddress.ShopID = $("#returnShopID").val();

        var contactType = $("#contactType").val();
        if (contactType == 1) {
            shopAddress.Mobile = $("#contactNumber").val();
        }
        else if (contactType == 2) {
            shopAddress.Phone = $("#contactNumber").val();
        }
      
        var saveUrl = "/ShopAddress/Save";
        if (isGroup) {
            saveUrl = "/PCL/ShopAddress/SaveForGroup?mgroupId=" + groupId;
            shopAddress.groupId = groupId;
        }
        var postData = {
            model: shopAddress
        };
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange(saveUrl),
            success: function (res) {
                if (res.success) {
                    //return res.id;
                    approveAjax($("#returnOrderID").val(), res.id, false, baseUrl);
                }
                else {
                    App.showTips('新建地址保存失败！' + res.err, 5000);
                    return -1;
                }
            },
            error: function (res) {
                App.showTips('新建地址保存失败，请重试！');
                return -1;
            }
        });
    }

    //加载数据
    var handleOrder = function () {

        //填充弹窗数据1. 地址库地址  2.地址的省份信息
        $('#approveReturnModal').on('shown.bs.modal', function () {

            $(":radio[name='returnAddressType'][value='1']").prop("checked", "checked");//默认使用已有地址

            loadShopAddressData($("#returnMallID").val(), $("#returnShopID").val());//加载已有商户地址信息

            loadRegionData(null, 1);//加载省市区信息
        });

        //选择省份
        $("#ProvinceAddress").change(function () {
            $('#regionNotice').html("&nbsp;");
            $("#divCityAddress").css("display", "none");
            $("#divDistrictAddress").css("display", "none");
            $("#divTownAddress").css("display", "none");
            $("#CityAddress").empty();
            $("#DistrictAddress").empty();
            $("#TownAddress").empty();
            loadRegionData(null, 2);
        });

        //选择城市
        $("#CityAddress").change(function () {
            $('#regionNotice').html("&nbsp;");
            $("#divDistrictAddress").css("display", "none");
            $("#DistrictAddress").empty();

            $("#divTownAddress").css("display", "none");
            $("#TownAddress").empty();
            loadRegionData(null, 3);
        });

        //选择区
        $("#DistrictAddress").change(function () {
            $('#regionNotice').html("&nbsp;");
            $("#divTownAddress").css("display", "none");
            $("#TownAddress").empty();
            loadRegionData(null, 4);
        });

        //联系人校验
        $("#contact").focus(function () {
            $(this).next().show().html(" *请输入联系人姓名");

        }).blur(function () {
            $(this).next().show().html("&nbsp;");
        });;

        //联系方式校验
        $("#contactNumber").focus(function () {
            if ($("#contactType").val() == 1) {
                $(this).next().show().html(" *请输入联系电话");
            }
            else {
                $(this).next().show().html(" *区号、座机号、分机号之前请用“-”隔开");
            }

        }).blur(function () {
            verifyContactNumber();
        });

        //联系详细地址校验
        $("#address").focus(function () {
            $(this).next().show().html(" *请输入详细地址");
        }).blur(function () {
            $(this).next().show().html("&nbsp;");
        });

    }

    var validShopAddress = function () {

        // 判断名称
        if ($.trim($('#contact').val()).length == 0) {
            $('#contact').next().html(" *联系人不能为空");
            $('#contact').focus();
            return false;
        }

        //验证联系方式
        var verifyCNumber = verifyContactNumber();
        if (verifyCNumber == false) {
            return false;
        }

        //验证地址信息
        if ($.trim($('#ProvinceAddress').val()).length == 0 || $.trim($('#CityAddress').val()).length == 0 || $.trim($('#DistrictAddress').val()).length == 0) {
            $('#regionNotice').html(" *至少选择省份、城市、区信息");
            return false;
        }

        //详细地址验证
        if ($.trim($('#address').val()).length == 0) {
            $('#address').next().html(" *详细地址不可为空");
            $('#address').focus();
            return false;
        }

        return true;

    }

    var verifyContactNumber = function () {
        var e = $("#contactNumber");
        var valid = false;
        if ($("#contactType").val() == 1) {//手机号校验

            var patrn = /^1[34578]\d{9}$/;
            if (e.val() != "") {
                if (!patrn.exec(e.val()))
                    e.next().html(" *联系电话格式不正确");
                else {
                    e.next().html("&nbsp;");
                    valid = true;
                }

            }
            else {
                e.next().html(" *联系电话不能为空");
            }
        }
        else {//座机号校验
            //var patrn = /^((0\d{2,3})-)(\d{7,8})(-(\d{3,}))?$/;
            var patrn = /^((0\d{1,4})-)(\d{4,8})(-(\d{3,10}))?$/;

            if (e.val() != "") {
                if (!patrn.exec(e.val()))
                    e.next().html(" *联系电话格式不正确");
                else {
                    e.next().html("&nbsp;");
                    valid = true;
                }

            }
            else {
                e.next().html(" *联系电话不能为空");
            }
        }
        return valid;
    }

    return {
        init: function () {
            handleOrder();
        },
        approveCheck: approveCheck,
        loadRegionData: loadRegionData,
        loadShopAddressData: loadShopAddressData,
        changeAddressType: changeAddressType,
        confirmApprove: confirmApprove
    };

}();
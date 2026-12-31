
var Edit = function () {
    var isPosting = false; //是否正在提交，防js重复提交

    var doEdit = function () {
        if (validShopAddress() == false) {
            return;
        }

        if (isPosting == true) {
            console.log("resubmit");
            return;
        }
        else {
            isPosting = true;
        }

        var shopAddress = $("#form1").serializeObject();

        var phone = $("#Phone_1").val() + "-" + $("#Phone_2").val();
        if ($("#Phone_3").val() != "") {
            phone += "-" + $("#Phone_3").val()
        }

        shopAddress.Phone = phone;

       
        var saveUrl = "/ShopAddress/Save";
        var indexUrl = "/ShopAddress/Index?shopID=" + $('#ShopID').val();
        if (isGroup) {
            saveUrl = "/PCL/ShopAddress/SaveForGroup?mgroupId=" + groupId;
            indexUrl = "/PCL/ShopAddress/GroupIndex?mgroupId=" + groupId;
            shopAddress.groupId = groupId;
        }
        var postData = {
            model: shopAddress
        };
        var pageContent = $('#form1');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: urlChange(saveUrl),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("保存成功！", 1500, function () {
                        window.location.href = indexUrl;
                    });
                }
                else {
                    App.showTips('保存失败！' + res.err,5000);
                    isPosting = false;
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
                isPosting = false;
            }
        });
    };

    var validShopAddress = function () {

        // 判断名称
        if ($.trim($('#Contact').val()).length == 0) {
            $('#Contact').next().html(" *联系人不能为空");
            $('#Contact').focus();
            return false;
        }

        //验证手机号
        var verifyMobileRes = verifyMobile();
        if (verifyMobileRes == false) {
            return false;
        }

         //验证座机号
        var phone = $("#Phone_1").val();
        if ($("#Phone_2").val() != "") {
            phone += "-" + $("#Phone_2").val()
        }
        if ($("#Phone_3").val() != "") {
            phone += "-" + $("#Phone_3").val()
        }
        var verifyPhoneRes = verifyPhone(phone);
        if (verifyPhoneRes == false) {
            return false;
        }

        //手机号和座机号，至少填写一个
        if (phone == "" && $("#Mobile").val() == "") {
            $("#Phone_3").next().html(" *手机号和座机号，至少填写一个");
            return false;
        }

        //验证地址信息
        if ($.trim($('#ProvinceAddress').val()).length == 0 || $.trim($('#CityAddress').val()).length == 0 || $.trim($('#DistrictAddress').val()).length == 0) {
            $('#regionNotice').html(" *至少选择省份、城市、区信息");
            return false;
        }

        //详细地址验证
        if ($.trim($('#Address').val()).length == 0) {
            $('#Address').next().html(" *详细地址不可为空");
            $('#Address').focus();
            return false;
        }

        return true;

    }

    var verifyMobile = function () {
        var res = true;
        //var patrn = /^1[34578]\d{9}$/;
        var _phone = $("#Mobile").val();
        //手机号只校验11位
        if (_phone != "") {
            if (_phone.length < 11 || _phone.length>11) {
                res = false;
                $("#Mobile").next().html(" *手机号格式不正确");
            }
            else {
                $("#Mobile").next().html("&nbsp;");
            }
        }
        else {
            $("#Mobile").next().html("&nbsp;");
        }
        return res;
    }

    var verifyPhone = function (phone) {
        var res = true;
      
        //var patrn = /^((0\d{2,3})-)(\d{7,8})(-(\d{3,}))?$/;
        var patrn = /^((0\d{1,4})-)(\d{4,8})(-(\d{3,10}))?$/;
        if (phone) {
            if (!patrn.exec(phone)) {
                $("#Phone_3").next().html(" *座机格式不正确");
                res = false;
            }
            else {
                $("#Phone_3").next().html("&nbsp;");
               
            }
        }
        else {
            $("#Phone_3").next().html("&nbsp;");
        }
        return res;
    }
    
    //加载城市数据
    //deepth，1|省，2|市区 3|区
    var LoadData = function (id, depth) {
        $('#regionNotice').html("&nbsp;");
        var optionStr = "";
        var parentId = $("#ProvinceAddress" ).val();
        if (depth == 2) {
            parentId = $("#CityAddress").val();
        }
        else if (depth == 3) {
            parentId = $("#DistrictAddress").val();
        }
        else {
            parentId = $("#ProvinceAddress").val();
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
                        if (depth == 2) {
                            $("#divDistrictAddress").css("display", "block");
                            $("#DistrictAddress").html(optionStr);
                        }
                        else if (depth == 3) {
                            $("#divTownAddress").css("display", "block");
                            $("#TownAddress").html(optionStr);
                        }
                        else {
                            $("#divCityAddress").css("display", "block");
                            $("#CityAddress").html(optionStr);
                        }
                    }
                } else {
                }
            },
            error: function (res) {
            }
        });

    }

    var handle = function () {
        
        $("#ProvinceAddress").change(function () {
            $("#divCityAddress").css("display", "none");
            $("#divDistrictAddress").css("display", "none");
            $("#divTownAddress").css("display", "none");
            $("#CityAddress").empty();
            $("#DistrictAddress").empty();
            $("#TownAddress").empty();
            LoadData(null, 1);
        });
        //选择城市
        $("#CityAddress").change(function () {
            $("#divDistrictAddress").css("display", "none");
            $("#DistrictAddress").empty();

            $("#divTownAddress").css("display", "none");
            $("#TownAddress").empty();
            LoadData(null, 2);
        });

        //选择区
        $("#DistrictAddress").change(function () {
            $("#divTownAddress").css("display", "none");
            $("#TownAddress").empty();
            LoadData(null, 3);
        });

        //联系人校验
        $("#Contact").focus(function () {
            $(this).next().show().html(" *请输入联系人姓名");

        }).blur(function () {
            $(this).next().show().html("&nbsp;");
        });;

        //手机号校验
        $("#Mobile").focus(function () {
            $(this).next().show().html(" *请输入手机号");

        }).blur(function () {
            verifyMobile();
            //$(this).next().show().html("&nbsp;");
        });

        //座机号校验
        //$("#Phone").focus(function () {
        //    $(this).next().show().html(" *请输入座机号");

        //}).blur(function () {
        //    $(this).next().show().html(" &nbsp;");
        //    verifyPhone();
        //});

        //联系详细地址校验
        $("#Address").focus(function () {
            $(this).next().show().html(" *请输入详细地址");
        }).blur(function () {
            $(this).next().show().html("&nbsp;");
        });

    }

    return {
        init: function () {
            handle();
            //bindChangeEvent();

            var id = $("#ID").val();
            if (id > 0) {
                $("#ProvinceAddress").val($("#ProvinceAddress").val());
                $("#ProvinceAddress").trigger("change");
                $("#CityAddress").val($("#CityAddressID").val());
                $("#CityAddress").trigger("change");
                $("#DistrictAddress").val($("#DistrictAddressID").val());
                $("#DistrictAddress").trigger("change");
                $("#TownAddress").val($("#TownAddressID").val());
            }
        },
     
        doEdit: doEdit,
        LoadData: LoadData,
    };
}();
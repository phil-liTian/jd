var ItemEdit = function () {
    var $MallJieQu = []; // 街区
    var $MallLouCeng = []; // 楼层
    var $MallShops = []; //商户
    var locationSize = 50;//
    var commonFacilities = [  // 公共设施
        //{ 'key': '', 'value': '请选择' }//,
        //{ 'key': 'elevator', 'value': '直梯' },
        //{ 'key': 'stair', 'value': '楼梯' },
        //{ 'key': 'escalator', 'value': '自动扶梯' },
        //{ 'key': 'toilet', 'value': '洗手间' },
        //{ 'key': 'service', 'value': '服务台' },
        //{ 'key': 'a-toilet', 'value': '残障人士洗手间' },
        //{ 'key': 'motherbaby', 'value': '母婴室' },
        //{ 'key': 'cashier', 'value': '收银台' },
        //{ 'key': 'vip', 'value': '会员处' },
        //{ 'key': 'tailoring', 'value': '剪裁处' },
        //{ 'key': 'atm', 'value': '自动取款机' },
        //{ 'key': 'husband-nursery', 'value': '老公寄存处' },
        //{ 'key': 'taxi', 'value': '出租车等候' }
    ];
    var initPhoto = function () {
        App.uploadifive("IconUploadify", "上传", 56, 25, "divQueueForUploadifyIcon", App.img_folder, App.UpLoadType.File, function () {//icon
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != ph) {
                            window.alert("请上传长宽比为1:1的图片");
                            return false;
                        }

                        $("#hidTitleImage").val(App.img_folder + "/" + resJSON.filePath);
                        $("#titleImage").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 120, 1));
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("BigUploadify", "上传", 56, 25, "divQueueForUploadifyBig", App.img_folder, App.UpLoadType.File, function () {//big
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 640 || ph != 300) {
                            window.alert("请上传640像素*300像素的图片");
                            return false;
                        }
                        $("#hidDetailImage").val(App.img_folder + "/" + resJSON.filePath);
                        $("#detailImage").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("LastUploadify", "上传", 56, 25, "divQueueForUploadifyLast", App.img_folder, App.UpLoadType.File, function () {//last
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != 640 || ph != 300) {
                            window.alert("请上传640像素*300像素的图片");
                            return false;
                        }
                        $("#hidRelatedServiceContent").val(App.img_folder + "/" + resJSON.filePath);
                        $("#relatedServiceType2").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        $('#btnRemoveIcon').click(function () {
            $("#titleImage").attr("src", $("#titleImage").attr("defaultSrc"));
            $("#hidTitleImage").val("");
        });
        $('#btnRemoveBig').click(function () {
            $("#detailImage").attr("src", $("#detailImage").attr("defaultSrc"));
            $("#hidDetailImage").val("");
        });
        $('#btnRemoveLast').click(function () {
            $("#relatedServiceType2").attr("src", $("#relatedServiceType2").attr("defaultSrc"));
            $("#hidRelatedServiceContent").val("");
        });
        $('#checkIcon').click(function () {
            $('#divSetTitleImage').modal('show');
        });
        //图标选择
        $('.pop_setImg li').click(function () {
            $('.pop_setImg li').removeClass('active');
            $(this).addClass('active');
        });
        // 确认选择图标
        $('#btnChoose').click(function () {
            $("#hidTitleImage").val($('.pop_setImg li.active img').attr('imgname'));
            $('#titleImage').attr("src", $('.pop_setImg li.active img').attr('src'));
            $('#divSetTitleImage').modal('hide');
        });
        //相关服务切换
        $('input[name="relatedServiceType"]').click(function () {            
            if ($(this).val() == '1') {
                $("#relatedServiceType2").attr("src", $("#relatedServiceType2").attr("defaultSrc"));
                $("#hidRelatedServiceContent").val("");        
                $('.last-container > div').hide().eq(0).show();
            }
            if ($(this).val() == '2') {               
                $("#relatedServiceType1").val("");
                $('.last-container > div').hide().eq(1).show();
            }
        });
        // 服务专线 添加
        var baseCallTem = '<div class="call-content">' +
            //'<input type="text" class="form-control callTitle" placeholder="客服中心：02186232334转3" />' +
            '<input type="text" class="form-control callNum" placeholder="请输入服务专线号码" />' +
            '<i class="icon-remove call-remove" style="display:none;"></i>' +
            '</div>';
        $('.callButton').click(function () {//添加客服专线
            if ($('.call-container > div').length == 4) { $(this).hide(); }
            $('.call-container').append(baseCallTem);
            if ($('.call-container > div').length == 1) { $('.call-remove').hide(); } else {
                $('.call-remove').show();
            }
        });
        $('.call-container').on('click', '.call-remove', function () {//删除客服专线
            $(this).parent().remove();
            $('.callButton').show();
            if ($('.call-container > div').length == 1) { $('.call-remove').hide(); }
        });
        //位置
        var isShowJieQu = $("#hidIsUseBlockMap").val() == "1" ? true : false;
        var baseMapTem = '<div class="map-content">' +
            '<input type="text" class="form-control mapTitle locationClass" placeholder="请输入位置描述" /> ' +
            '<label for="">';

        if (isShowJieQu) {
            var jiequ = '街区：' +
                '<select name="" id="selJieQu" class="jiequ selLocationC" style="width:100px;">';
            jiequ += getJieQuList("add");
            jiequ += '</select></label><label for="">';
            baseMapTem += jiequ;
            baseMapTem += '楼层：<select name="" id="selLouCeng" class="louceng selLocationC" style="width:100px;"><option value="">请选择</option></select></label>';

        } else {
            var louceng = '楼层：' +
                '<select name="" id="selLouCeng" class="louceng selLocationC" style="width:100px;">';
            louceng += getLouCengList("add",0);
            louceng += '</select></label>';
            baseMapTem += louceng;
        }


        var locationType = '<label><select name="" id="selCommon" class="common selLocationC" style="width:100px;">';
        locationType += getCommonList("");
        locationType += '</select></label>';
        baseMapTem += locationType;

        var shopCommon = '<label><select name="" id="selShopCommon" class="shopcommon selLocationC" style="width:150px;">';
        shopCommon += '<option value="">请选择</option>';
        shopCommon += '</select></label><i class="icon-remove map-remove" style="display:none;"></i></div>';
        baseMapTem += shopCommon;

        $('.selLocationC').select2();
        //添加位置
        $('.mapButton').click(function () {
            if ($('.map-container > div').length == locationSize -1) { $(this).hide(); }
            $('.map-container').append(baseMapTem);
            if ($('.map-container > div').length > 1)
                $('.map-remove').show();
            var elm = $('.map-container > div').eq($('.map-container > div').length - 1);
            if (isShowJieQu) {
                elm.find('#selJieQu').select2();
            }
            elm.find('#selLouCeng').select2();
            elm.find('#selCommon').select2();
            elm.find('#selShopCommon').select2();
            if (isShowJieQu) {
                //街区变更
                elm.find('#selJieQu').change(function () {
                    elm.find('#selLouCeng').html(jieQuChange(elm.find('#selJieQu').val()));
                    elm.find('#selLouCeng').val("");
                    elm.find('#s2id_selLouCeng').find('.select2-chosen').html("请选择");
                });
            }
            elm.find('#selShopCommon').html(commonChange("1"));
            // 公共设施Or商户ID
            elm.find('#selCommon').change(function () {
                elm.find('#selShopCommon').html(commonChange(elm.find('#selCommon').val()));
                elm.find('#selShopCommon').val("");
                elm.find('#s2id_selShopCommon').find('.select2-chosen').html("请选择");
            });
            // 如果是店铺ID 
            elm.find('#selShopCommon').change(function () {
                if ($(elm.find('#selShopCommon')).find("option:selected").attr('data-name') == "0") {
                    
                    elm.find('#selShopCommon').find('option[value="' + elm.find('#selShopCommon').val() + '"]').attr("selected", false);
                    elm.find('#selShopCommon').val("")
                    elm.find('#s2id_selShopCommon').find('.select2-chosen').html("请选择");
                    elm.find('#selShopCommon').find('option[value=""]').attr("selected", true);
                    App.showTips("该店铺地图尚未落位，无法选择");
                    return false;
                }
            });
        });
        //删除位置
        $('.map-container').on('click', '.map-remove', function () {
            $(this).parent().remove();
            $('.mapButton').show();
            if ($('.map-container > div').length == 1) { $('.map-remove').hide(); }
        });

    };

    /// 获取加载街区数据
    var getJieQuList = function (selectID) {
        var str = '';
        str += "<option value=''>请选择</option>";
        for (var i = 0; i < ItemEdit.$MallJieQu.length; i++) {
            str += '<option value="' + ItemEdit.$MallJieQu[i].ID + '" ' + (selectID == ItemEdit.$MallJieQu[i].ID ? 'selected="selected"' : '') +' >' + ItemEdit.$MallJieQu[i].Name + '</option>';
        }
        return str;
    };
    // 街区变更
    var jieQuChange = function (jiequId) {
        var str = "<option value=''>请选择</option>";
        if (jiequId != "") {
            if (ItemEdit.$MallJieQu.length > 0) {
                ItemEdit.$MallJieQu.forEach(function (item) {
                    if (item.ID == jiequId && item.BlockFloorItems != null && item.BlockFloorItems.length > 0) {
                        for (var i = 0; i < item.BlockFloorItems.length; i++) {
                            str += '<option value="' + item.BlockFloorItems[i].ID + '" >' + item.BlockFloorItems[i].Name + '</option>';
                        }
                    }
                });
            }
        }
        return str;
    }

    ///获取楼层
    var getLouCengList = function (blockID, selectID) {
        var str = '';
        str += "<option value=''>请选择</option>";
        if (blockID == "add") {
            for (var i = 0; i < ItemEdit.$MallLouCeng.length; i++) {
                str += '<option value="' + ItemEdit.$MallLouCeng[i].ID + '" >' + ItemEdit.$MallLouCeng[i].Name + '</option>';
            }
        }
        else if (blockID == "edit") {
            // 无街区编辑
            for (var i = 0; i < ItemEdit.$MallLouCeng.length; i++) {
                str += '<option value="' + ItemEdit.$MallLouCeng[i].ID + '" ' + (selectID == ItemEdit.$MallLouCeng[i].ID ? 'selected="selected"' : '') + '>' + ItemEdit.$MallLouCeng[i].Name + '</option>';
            }
        } else {
            if (ItemEdit.$MallJieQu.length > 0) {
                ItemEdit.$MallJieQu.forEach(function (item) {
                    if (item.ID == blockID && item.BlockFloorItems != null && item.BlockFloorItems.length > 0) {
                        for (var i = 0; i < item.BlockFloorItems.length; i++) {
                            str += '<option value="' + item.BlockFloorItems[i].ID + '" ' + (item.BlockFloorItems[i].ID == selectID ?'selected="selected"':'') + '>' + item.BlockFloorItems[i].Name + '</option>';
                        }
                    }
                });
            }
        }
        return str;
    };
    /// 公共设施还是店铺ID
    var getCommonList = function (selectID) {
        // 暂时隐藏“公共设施”选项，只保留“店铺ID”，并默认选中
        var str = '';
        str += "<option value='1' selected='selected'>店铺ID</option>";
        return str;
    }
    var editCommon = function (setType, selectID) {
        var str = "<option value=''>请选择</option>";
        if (Number(setType) == 1) {
            // 店铺            
            for (var i = 0; i < ItemEdit.$MallShops.length; i++) {
                str += '<option data-name="' + (ItemEdit.$MallShops[i].IsHasCoordinate?'1':'0') +'" value="' + ItemEdit.$MallShops[i].ID + '" ' + (ItemEdit.$MallShops[i].ID == selectID ?'selected="selected"':'') + ' >' + ItemEdit.$MallShops[i].Name + '</option>';
            }
        } else {
            //公共设施
            for (var i = 0; i < commonFacilities.length; i++) {
                str += '<option data-name="" value="' + commonFacilities[i].key + '"' + (commonFacilities[i].key == selectID ? 'selected = "selected"':'') + ' >' + commonFacilities[i].value + '</option>';
            }
        }
        return str;
    }

    /// 公共设施店铺变更
    var commonChange = function (commonValue) {
        var str =  "";
        if (commonValue == "1") {
            // 店铺ID
            str = "<option value='' selected='selected' >请选择</option>";
            for (var i = 0; i < ItemEdit.$MallShops.length; i++) {
                str += '<option data-name="' + (ItemEdit.$MallShops[i].IsHasCoordinate ? '1' : '0') +'" value="' + ItemEdit.$MallShops[i].ID + '" >' + ItemEdit.$MallShops[i].Name + '</option>';
            }
        } else {
            // 公共设施 
            for (var i = 0; i < commonFacilities.length; i++) {
                str += '<option data-name=""  value="' + commonFacilities[i].key + '" >' + commonFacilities[i].value + '</option>';
            }
        }
        return str;
    }

    //保存数据
    var saveCommValue = function () {
        var postData = {};
        postData.ID = $("#hidId").val();
        postData.MallID = App.getQueryStringByName("mallID");
        var title = $("#title").val().replace(/\s/g, "");
        if (title == "") {
            App.showTips("请输入服务名称");
            return false;
        }
        postData.Title = title;
        var titleImage = $("#hidTitleImage").val();
        if (titleImage == "") {
            App.showTips("请上传图标或选择备用图标");
            return false;
        }
        postData.TitleImage = titleImage;
        postData.DetailDesc = $("#detailDesc").val();
        if ($("#listDesc").val().replace(/\s/g, "") != "") {
            postData.DetailDesc = postData.DetailDesc + $("#listDesc").val();
        }
        postData.DetailImage = $("#hidDetailImage").val();
        var serviceLineList = [];
        var callContainerDiv = $('.call-container > div');
        var isContinue = true;
        var mess = "";
        if (callContainerDiv.length > 0) {
            for (var i = 0; i < callContainerDiv.length; i++) {
                var item = callContainerDiv[i];
                if ($(item).find('.callNum').val().replace(/\s/g, "") == "") {
                    mess = "请填写第" + (i + 1) + "行服务专线信息";
                    isContinue = false;
                    break;
                }
                var serviceLine = {
                    FrontTitle: "",
                    CallNum: $(item).find('.callNum').val()
                };
                serviceLineList.push(serviceLine);
            }
        }
        if (!isContinue) {
            App.showTips(mess);
            return false;
        }
        postData.ServiceLineList = serviceLineList;
        var locationList = [];
        var mapContainerDiv = $('.map-container > div');
        if (mapContainerDiv.length > 0) {
            for (var i = 0; i < mapContainerDiv.length; i++) {
                var item = mapContainerDiv[i];
                if ($(item).find('.mapTitle').val().replace(/\s/g, "") == "") {
                    mess = "请填写位置第" + (i + 1) + "行服务台信息";
                    isContinue = false;
                    break;
                }
                if ($("#hidIsUseBlockMap").val() == "1") {
                    if ($(item).find('#selJieQu').val() == "") {
                        mess = "请填写位置第" + (i + 1) + "行街区信息";
                        isContinue = false;
                        break;
                    }
                }
                if ($(item).find('#selLouCeng').val() == "") {
                    mess = "请填写位置第" + (i + 1) + "行楼层信息";
                    isContinue = false;
                    break;
                }
                
                if ($(item).find('#selShopCommon').val() == "") {
                    if ($(item).find('#selCommon').val() == "1") {
                        mess = "请填写位置第" + (i + 1) + "行店铺信息";
                    } else {
                        mess = "请填写位置第" + (i + 1) + "行公共设施信息";
                    }
                    isContinue = false;
                    break;
                }
                var locationListItem = {
                    BlockID:0,
                    FrontTitle: $(item).find('.mapTitle').val(),
                    FloorID: $(item).find('#selLouCeng').val(),
                    SetType: $(item).find('#selCommon').val() == "1"?"1":"0",
                    Facility: $(item).find('#selShopCommon').val(),
                    ShopID:0
                };
                if ($("#hidIsUseBlockMap").val() == "1") {
                    locationListItem.BlockID = $(item).find('#selJieQu').val();
                }
                if (locationListItem.SetType == "1") {
                    locationListItem.ShopID = $(item).find('#selShopCommon').val();
                }
                locationList.push(locationListItem);
            }
        }
        if (!isContinue) {
            App.showTips(mess);
            return false;
        }
        postData.LocationList = locationList;
        postData.RelatedServiceType = $("input[type='radio'][name='relatedServiceType']:checked").val();
        if (postData.RelatedServiceType == "2") {
            postData.RelatedServiceContent = $("#hidRelatedServiceContent").val();
        } else {
            postData.RelatedServiceContent = $("#relatedServiceType1").val();
        }
        $("#btn_Save").attr("disabled", "disabled").text("数据提交中...");
        $.ajax({
            type: "Post",
            data: JSON.stringify(postData),
            contentType: 'application/json',
            url: "/api/content/serviceModule/serviceModuleDoEdit",
            success: function (res) {

                //判断是否获取成功
                if (res.success) {
                    //还原保存按钮
                    $("#btn_Save").removeAttr("disabled").text("保存");

                    App.showTips("编辑成功");
                    setTimeout(function () {
                        window.location.href = '/ServiceModule/ServiceModuleList?mallid=' + Tools.GetParam("mallid") + "&groupID=" + App.getQueryStringByName('groupID');
                    }, 2000);
                } else {
                    //还原保存按钮
                    $("#btn_Save").removeAttr("disabled").text("保存");
                    App.showTips(res?.d?.msg);
                }
            },
            error: function (res) {
                //还原保存按钮
                $("#btn_Save").removeAttr("disabled").text("保存");
                App.showTips("网络异常，编辑失败");
            }
        });
    };

    var initEdit = function (locationArr) {
        if ($("#hidId").val() == "0") {
            return;
        }
        var isShowJieQu = $("#hidIsUseBlockMap").val() == "1" ? true : false;
        var baseMapTem = '';
        for (var i = 0; i < locationArr.length; i++) {
            var itemValue = locationArr[i];
            baseMapTem = '<div class="map-content">' +
                '<input type="text" class="form-control mapTitle locationClass" placeholder="请输入位置描述" value = "' + itemValue.FrontTitle + '" /> ' +
                '<label for="">';
            if (isShowJieQu) {
                var jiequ = '街区：' +
                    '<select name="" id="selJieQu" class="jiequ selLocationC" style="width:100px;">';
                jiequ += getJieQuList(itemValue.BlockID);
                jiequ += '</select></label><label for="">';
                baseMapTem += jiequ;
                baseMapTem += '楼层：<select name="" id="selLouCeng" class="louceng selLocationC" style="width:100px;">' + getLouCengList(itemValue.BlockID, itemValue.FloorID) +'</select></label>';

            } else {
                var louceng = '楼层：' +
                    '<select name="" id="selLouCeng" class="louceng selLocationC" style="width:100px;">';
                louceng += getLouCengList("edit", itemValue.FloorID);
                louceng += '</select></label>';
                baseMapTem += louceng;
            }
            var locationType = '<label><select name="" id="selCommon" class="common selLocationC" style="width:100px;">';
            locationType += getCommonList(itemValue.SetType);
            locationType += '</select></label>';
            baseMapTem += locationType;

            var shopCommon = '<label><select name="" id="selShopCommon" class="shopcommon selLocationC" style="width:150px;">';
            shopCommon += editCommon(itemValue.SetType,itemValue.Facility);
            shopCommon += '</select></label><i class="icon-remove map-remove" style="display:none;"></i></div>';
            baseMapTem += shopCommon;

            $('.map-container').append(baseMapTem);
            if ($('.map-container > div').length > 1)
                $('.map-remove').show();
           
            var elm = $('.map-container > div').eq($('.map-container > div').length - 1);
            if (isShowJieQu) {
                elm.find('#selJieQu').select2();
            }
            elm.find('#selLouCeng').select2();
            elm.find('#selCommon').select2();
            elm.find('#selShopCommon').select2();
            if (isShowJieQu) {
                //街区变更
                elm.find('#selJieQu').change(function () {
                    
                    $(this).parents(".map-content").find('#selLouCeng').html(jieQuChange($(this).parents(".map-content").find('#selJieQu').val()));
                    $(this).parents(".map-content").find('#s2id_selLouCeng').find('.select2-chosen').html("请选择");
                });
            }

            // 公共设施Or商户ID
            elm.find('#selCommon').change(function () {
                
                $(this).parents(".map-content").find('#selShopCommon').html(commonChange(elm.find('#selCommon').val()));
                $(this).parents(".map-content").find('#selShopCommon').val("");
                $(this).parents(".map-content").find('#s2id_selShopCommon').find('.select2-chosen').html("请选择");
                
               /* elm.find('#selShopCommon').html(commonChange(elm.find('#selCommon').val()));
                elm.find('#selShopCommon').val("");
                elm.find('#s2id_selShopCommon').find('.select2-chosen').html("请选择");*/
            });
            // 如果是店铺ID 
            elm.find('#selShopCommon').change(function () {
                if ($($(this).parents(".map-content").find('#selShopCommon')).find("option:selected").attr('data-name') == "0") {
                    $(this).parents(".map-content").find('#selShopCommon').find('option[value="' + $(this).parents(".map-content").find('#selShopCommon').val() +'"]').attr("selected", false);
                    $(this).parents(".map-content").find('#selShopCommon').val("")
                    $(this).parents(".map-content").find('#s2id_selShopCommon').find('.select2-chosen').html("请选择");
                    $(this).parents(".map-content").find('#selShopCommon').find('option[value=""]').attr("selected", true);
                    App.showTips("该店铺地图尚未落位，无法选择");
                    return false;
                }
            });


        }
    }
    // 获取公共设施
    var getCommunalFacilities = function (list) {
        /*var postData = {
            mallID: Tools.GetParam('mallid')
        };
        $.ajax({
            type: "Post",
            data: postData,
            url: "/ServiceModule/GetMallMapFacility/",
            success: function (res) {
                if (res.data != undefined && res.data != null) {
                    res.data.forEach(item => {
                        commonFacilities.push({ 'key': item.ClassID, 'value': item.Name })
                    });
                }
            },
            error: function (res) {
               
            }
        });*/

        if (list != null && list.length > 0) {
            list.forEach(item => {
                commonFacilities.push({ 'key': item.ItemKey, 'value': item.ItemValue })
            })
        }

    };
    
    var setVal = function () {
            $('#title').val($.c.Title);
            //$('#subTitle').prop('checked',$.c.subTitle=='true'?true:false);
            if ($.c.TitleImage != "") {
                var titleImage = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage($.c.TitleImage, 120, 1);
                $('#titleImage').attr('src', titleImage);
            }
            $('#listDesc').text($.c.ListDesc);
            $('#detailDesc').text($.c.DetailDesc);
            //$('#mainDetail').prop('checked',$.c.mainDetail=='true'?true:false);
            //$('#subDetail').prop('checked',$.c.mainDetail=='true'?true:false);
            if ($.c.DetailImage != "") {
                var detailImage = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage($.c.DetailImage, 640, 1);
                $('#detailImage').attr('src', detailImage);
            }
            if ($.c.ServiceLineList.length == 0) { $.c.ServiceLineList = [{ FrontTitle: "", CallNum: "" }] }
            var callStr = '', callLen = $.c.ServiceLineList.length;
            for (var i = 0; i < callLen; i++) {
                callStr += '<div class="call-content">' +
					'<input type="text" class="form-control callTitle" placeholder="客服中心：02186232334转3" value="' + ($.c.ServiceLineList[i].FrontTitle == null ? "" : $.c.ServiceLineList[i].FrontTitle) + '" />' +
					'<input type="text" class="form-control" placeholder="02186232334,3" value="' + ($.c.ServiceLineList[i].CallNum == null ? "" : $.c.ServiceLineList[i].CallNum) + '" />' +
					'<i class="icon-remove call-remove" ' + (callLen > 1 ? '' : 'style="display:none;"') + '></i>' +
				'</div>';
            }
            $('.call-container').html(callStr);
            if (callLen == 5) { $('.callButton').hide(); }
            $('#callSetCallTitle').prop('checked', $.c.callTitle == 'true' ? true : false);

            if ($.c.LocationList.length == 0) { $.c.LocationList = [{ FrontTitle: "", FloorID: -100, Facility: "" }] }
            
            if ($.c.RelatedServiceType == '1') {
                if ($.c.RelatedServiceContent != null) { $('#relatedServiceType1').val($.c.RelatedServiceContent) };
            } else {
                if ($.c.RelatedServiceContent != "") {
                    var relatedServiceContent = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage($.c.RelatedServiceContent, 640, 1);
                    $('#relatedServiceType2').attr('src', relatedServiceContent);
                }
            }
            $('.last-container > div').hide();
            $('.last-container div.last-' + $.c.RelatedServiceType).show();
            $('input[name="relatedServiceType"][value="' + $.c.RelatedServiceType + '"]').prop('checked', true).click();
        }

    return {
        init: function () {
            initPhoto();
            setVal();
            // 数据保存
            $("#btn_Save").click(function () {
                saveCommValue();
            });
        },
        $MallJieQu : $MallJieQu,
        $MallLouCeng: $MallLouCeng,
        $MallShops: $MallShops,
        initEdit: initEdit,
        getCommunalFacilities: getCommunalFacilities
    };
}();
(function ($) {
    var option = {
        fid: [
			//{ 'ID': '', 'Name': '请选择' },
			//{'key':'-3','value':'B3'},
			//{'key':'-2','value':'B2'},
			//{'key':'-1','value':'B1'},
			//{'key':'0','value':'1F'},
			//{'key':'1','value':'2F'},
			//{'key':'2','value':'3F'},
			//{'key':'3','value':'4F'}
        ],
        cont_hd: [
			{ 'key': '', 'value': '请选择' },
			{ 'key': 'elevator', 'value': '直梯' },
			{ 'key': 'stair', 'value': '楼梯' },
			{ 'key': 'escalator', 'value': '自动扶梯' },
			{ 'key': 'toilet', 'value': '洗手间' },
			{ 'key': 'service', 'value': '服务台' },
			{ 'key': 'a-toilet', 'value': '残障人士洗手间' },
			{ 'key': 'motherbaby', 'value': '母婴室' },
			{ 'key': 'cashier', 'value': '收银台' },
			{ 'key': 'vip', 'value': '会员处' },
			{ 'key': 'tailoring', 'value': '剪裁处' },
			{ 'key': 'atm', 'value': '自动取款机' },
			{ 'key': 'husband-nursery', 'value': '老公寄存处' },
			{ 'key': 'taxi', 'value': '出租车等候' }
        ]
    }

    var config = {//初始化配置
        "ID": 0,
        "MallID": App.getQueryStringByName("mallID"),
        "Title": "",
        "TitleImage": "",
        "ListDesc": "",
        "DetailDesc": "",
        "DetailImage": "",
        "ServiceLineList": [
			{ "FrontTitle": "", "CallNum": "" }
        ],
        "LocationList": [
			{ "FrontTitle": "", "FloorID": -100, "Facility": "" }
        ],
        "RelatedServiceType": "1",
        "RelatedServiceContent": "",
    };

    var tools = {
        init: function () {
            this.setVal();
            this.event();
        },
        event: function () {
            App.uploadifive("IconUploadify", "上传", 56, 25, "divQueueForUploadifyIcon", App.img_folder, App.UpLoadType.File, function () {//icon
                if (arguments[3] != null && arguments[2] != null) {
                    var resJSON = eval('(' + arguments[3] + ')');
                    if (resJSON.err == '') {
                        //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            if (pw !=ph) {
                                window.alert("请上传长宽比为1:1的图片");
                                return false;
                            }
                            $.c.TitleImage = App.img_folder + "/" + resJSON.filePath;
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
                        //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                        var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                        App.imgLoad(upUrl, function (pw, ph) {
                            if (pw != 640 || ph != 300) {
                                window.alert("请上传640像素*300像素的图片");
                                return false;
                            }
                            $.c.DetailImage = App.img_folder + "/" + resJSON.filePath;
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
                            $.c.RelatedServiceContent = App.img_folder + "/" + resJSON.filePath;
                            $("#relatedServiceType2").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        });
                    }
                    else {
                        window.alert(resJSON.err);
                    }
                }
            });

            var baseCallTem = '<div class="call-content">' +
						'<input type="text" class="form-control callTitle" placeholder="客服中心：02186232334转3" />' +
						'<input type="text" class="form-control" placeholder="02186232334,3" />' +
						'<i class="icon-remove call-remove" style="display:none;"></i>' +
					'</div>';
            var baseMapTem = '<div class="map-content">' +
				'<input type="text" class="form-control mapTitle" placeholder="F1 (服务台)" /> ' +
				'<label for="">' +
					'楼层：' +
					'<select name="" id="fid" class="fid" style="width:100px;">';
            baseMapTem += this.getFidOption();
            baseMapTem += '</select>' +
        '</label> ' +

        '<label for="">' +
            '公共设施或店铺ID：' +
            '<select name="" id="cont_hd" class="cont_hd" style="width:150px;">';
            baseMapTem += this.getCont_hdOption();
            baseMapTem += '</select>' +
        '</label>' +
        '<i class="icon-remove map-remove" style="display:none;"></i>' +
    '</div>';
            $('.fid').select2();
            try { $('.cont_hd').select2({ tags: true }); console.log(1); } catch (e) { $('.cont_hd').select2(); console.log(2); }

            $('.callButton').click(function () {//添加客服专线
                if ($('.call-container > div').length == 4) { $(this).hide(); }
                $('.call-container').append(baseCallTem);
                $('.call-remove').show();
            });

            $('.call-container').on('click', '.call-remove', function () {//删除客服专线
                $(this).parent().remove();
                $('.callButton').show();
                if ($('.call-container > div').length == 1) { $('.call-remove').hide(); }
            });

            $('.mapButton').click(function () {//添加位置
                if ($('.map-container > div').length == 4) { $(this).hide(); }
                $('.map-container').append(baseMapTem);
                $('.map-remove').show();
                var elm = $('.map-container > div').eq($('.map-container > div').length - 1);
                elm.find('#fid').select2();
                try { elm.find('#cont_hd').select2({ tags: true }); } catch (e) { elm.find('#cont_hd').select2(); }
            });

            $('.map-container').on('click', '.map-remove', function () {//删除位置
                $(this).parent().remove();
                $('.mapButton').show();
                if ($('.map-container > div').length == 1) { $('.map-remove').hide(); }
            });

            $('input[name="relatedServiceType"]').click(function () {
                if ($(this).val() == '1') {
                    $('.last-container > div').hide().eq(0).show();
                }
                if ($(this).val() == '2') {
                    $('.last-container > div').hide().eq(1).show();
                }
            });

            $('#formServiceModule').submit(function () {
                var title = $.trim($('#title').val()),
				listDesc = $.trim($('#listDesc').val()),
				detailDesc = $.trim($('#detailDesc').val());
                if (title.length == 0) { App.showTips('请输入标题'); return false; }
                if ($.c.TitleImage.length == 0) { App.showTips('请上传图标'); return false; }

                for (var i = 0; i < $('.call-content').length; i++) {
                    var input = $('.call-content').eq(i).find('input');
                    if (input.eq(0).val() != "" && input.eq(1).val() == "") { App.showTips('服务专线数据不完整'); return false; }
                    if (input.eq(1).val() != "" && !/^(\d+|\d+,{1}\d+)$/.test(input.eq(1).val())) { App.showTips('填写的号码只能是数字或英文逗号，逗号用来分隔分机号'); return false; }
                }

                var fids = [];
                var facs = [];
                var c = 0;
                for (var i = 0; i < $('.map-content').length; i++) {
                    var map = $('.map-content').eq(i);
                    if (map.find('input').val() != "") { c += 1; }
                    if (map.find('select').eq(0).val() != "") { fids.push(map.find('select').eq(0).val()); c += 1; }
                    if (map.find('select').eq(1).val() != "") { facs.push(map.find('select').eq(1).val()); c += 1; }
                    if (c > 0 && c < 3) { App.showTips('位置数据不完整'); return false; }
                }
                //if (tools.isRepeat(fids)) { App.showTips('楼层不能重复添加！'); return false; }
                //if (tools.isRepeat(facs)) { App.showTips('公共设施或店铺ID不能重复添加！'); return false; }

                if (!confirm('确认要保存吗？')) { return false; }
                $.c.Title = title;
                $.c.ListDesc = listDesc;
                $.c.DetailDesc = detailDesc;
                //$.c.mainDetail = $('#mainDetail').prop('checked')+'';
                //$.c.subDetail = $('#subDetail').prop('checked')+'';

                $.c.ServiceLineList = [];
                $('.call-content').each(function (i) {
                    var input = $(this).find('input');
                    if (input.eq(1).val() != "") {
                        $.c.ServiceLineList[i] = { FrontTitle: input.eq(0).val(), CallNum: input.eq(1).val() }
                    }
                });

                $.c.LocationList = [];
                $('.map-content').each(function (i) {
                    var select = $(this).find('select');
                    if (select.eq(0).val() != "" && select.eq(1).val() != "") {
                        $.c.LocationList[i] = { FrontTitle: $(this).find('input').val(), FloorID: select.eq(0).val(), Facility: select.eq(1).val() }
                    }
                });

                $.c.RelatedServiceType = $('input[name="relatedServiceType"]:checked').val();
                if ($.c.RelatedServiceType == '1') {
                    $.c.RelatedServiceContent = $.trim($('#relatedServiceType1').val());
                }

                var postData = Menu.toCamelCaseKeys($.c);
                $.ajax({
                    url: "/api/content/serviceModule/serviceModuleDoEdit",
                    type: "POST",
                    data: JSON.stringify(postData),
                    contentType: 'application/json',
                    success: function (res) {
                        if (res?.d?.bizCode == 1) {
                            App.showTips("保存成功", 1500, function () {
                                window.location.reload();
                            });
                        }
                        else {
                            App.showTips(res?.d?.msg || '操作失败');
                        }
                    },
                    error: function () {
                        App.showTips('操作失败，请重试！');
                    }
                });
                return false;
            });

            $('#checkIcon').click(function () {
                $('#divSetTitleImage').modal('show');
            });

            $('#btnChoose').click(function () {
                $.c.TitleImage = $('.pop_setImg li.active img').attr('imgname');
                $('#titleImage').attr("src", $('.pop_setImg li.active img').attr('src'));
                $('#divSetTitleImage').modal('hide');
            });

            $('.pop_setImg li').click(function () {
                $('.pop_setImg li').removeClass('active');
                $(this).addClass('active');
            });

            $('#btnRemoveIcon').click(function () {
                $("#titleImage").attr("src", $("#titleImage").attr("defaultSrc"));
                $.c.TitleImage = "";
            });
            $('#btnRemoveBig').click(function () {
                $("#detailImage").attr("src", $("#detailImage").attr("defaultSrc"));
                $.c.DetailImage = "";
            });
            $('#btnRemoveLast').click(function () {
                $("#relatedServiceType2").attr("src", $("#relatedServiceType2").attr("defaultSrc"));
                $.c.RelatedServiceContent = "";
            });
        },
        getFidOption: function (option) {
            var str = '';
            str += "<option value=''>请选择</option>";
            for (var i = 0; i < $.o.fid.length; i++) {
                str += '<option value="' + $.o.fid[i].ID + '" ' + (($.c.ID > 0 && option != -100 && option == $.o.fid[i].ID) ? 'selected="selected"' : '') + '>' + $.o.fid[i].Name + '</option>';
            }
            return str;
        },
        getCont_hdOption: function (option) {
            var str = '', isNullCount = 0;
            for (var i = 0; i < $.o.cont_hd.length; i++) {
                if (option == $.o.cont_hd[i].key) { isNullCount++; }
                str += '<option value="' + $.o.cont_hd[i].key + '" ' + (option ? (option == $.o.cont_hd[i].key ? 'selected="selected"' : '') : '') + '>' + $.o.cont_hd[i].value + '</option>';
            }
            if (isNullCount == 0 && option) { str += '<option value="' + option + '" selected="selected">' + option + '</option>'; }
            return str;
        },
        isRepeat: function (arr) {
            var hash = {};
            for (var i in arr) {
                if (hash[arr[i]]) {
                    return true;
                }
                // 不存在该元素，则赋值为true，可以赋任意值，相应的修改if判断条件即可
                hash[arr[i]] = true;
            }
            return false;
        },
        //处理图片路径(WidthBase)
        getNewImage: function (path, width, height) {
            var folder = path.substring(0, path.indexOf('/')) + "/";
            var url = path.slice(path.indexOf('/'));
            var pathArray = url.replace(/\//g, "").split('.');
            if (pathArray.length > 1) {
                if (!width || !height) {
                    return folder + pathArray[0] + "_50x50_1." + pathArray[1];
                }
                else {
                    return folder + pathArray[0] + "_" + width + "x" + height + "_3_0_0." + pathArray[1];
                }
            }
            return null;
        },
        setVal: function () {
            $('#title').val($.c.Title);
            //$('#subTitle').prop('checked',$.c.subTitle=='true'?true:false);
            if ($.c.TitleImage != "") {
                var titleImage = App.ImgBaseURL + "/" + tools.getNewImage($.c.TitleImage, 120, 1);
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
            var mapStr = '', mapLen = $.c.LocationList.length;
            for (var i = 0; i < mapLen; i++) {
                mapStr += '<div class="map-content">' +
                    '<input type="text" class="form-control mapTitle" placeholder="F1 (服务台)" value="' + ($.c.LocationList[i].FrontTitle == null ? "" : $.c.LocationList[i].FrontTitle) + '" /> ' +
                    '<label for="">' +
                        '楼层：' +
                        '<select name="" id="fid" class="fid" style="width:100px;">';
                mapStr += this.getFidOption($.c.LocationList[i].FloorID);
                mapStr += '</select>' +
            '</label> ' +

            '<label for="">' +
                '公共设施或店铺ID1：' +
                '<select name="" id="cont_hd" class="cont_hd" style="width:150px;">';
                mapStr += this.getCont_hdOption($.c.LocationList[i].Facility);
                mapStr += '</select>' +
            '</label>' +
            '<i class="icon-remove map-remove" ' + (mapLen > 1 ? '' : 'style="display:none;"') + '></i>' +
        '</div>';
            }
            $('.map-container').html(mapStr);
            if (mapLen == 5) { $('.mapButton').hide(); }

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
    }

    $.o = option;
    $.c = config;
    $.t = tools;

})(window.jQuery);

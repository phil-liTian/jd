var BaseEdit = function () {
    var form = $("#formEdit");
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        //form验证
        form.validate({
            errorElement: 'span',
            errorClass: 'help-block',
            focusInvalid: false,
            ignore: ".mc-sysfunction-root *", //跳转地址sysfunction，异步加载后不提示错误，顾改为.mc-sysfunction-root *  或.mc-sysfunction-root input
            rules: {
                //Title: {
                //    required: true,
                //},
                //Photo: {
                //    checkPhoto: true,
                //},
                //ModuleID: {
                //    required: true,
                //},
                SubModuleID: {
                    required: true,
                },
                EndTime: {
                    compareEndTime: true
                }
            },
            messages: {
                //Title: {
                //    required: "请输入标题",
                //},
                //Photo: {
                //    checkPhoto: "开启推荐位必须先设置图片！",
                //},
                //ModuleID: {
                //    required: "请选择模块"
                //},
                SubModuleID: {
                    required: "请选择模块"
                }
            },
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) {
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label
                    .closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
        //保存
        $('#btn-save').click(function () {
            save();
        });
        //保存
        $("#btn-save-only").click(function () {
            saveonly();
        });
        //返回
        $('#btn-back').click(function () {
            window.location.href = "/a/content/Recommend/RecommendList?groupID=7&type=" + $recommendType + "&mallID=" + $("#mallID").val();
        });
        $('#status').change(function () {
            displayByStatus($(this).is(':checked'));
        });

        $('#IsEnableWechatAd').change(function () {
            if ($(this).is(':checked')) {
                $("#divWechatAdID").show();
                $("#divWechatAdType").show();
                $("#divAdvertisingChannel").show();
            } else {
                $("#divWechatAdID").hide();
                $("#divWechatAdType").hide();
                $("#divAdvertisingChannel").hide();
            }
        });

        $('input[name="AdvertisingChannel"]').change(function () {
            var radChannelType = $("input[type='radio'][name='AdvertisingChannel']:checked").val();
            if (radChannelType == "1") {
                $("#lblWechatAdType0").html("Banner视频广告");
                $("#lblWechatAdType1").html("插屏广告");
                $("#lblWechatAdID").html("广告code");
            } else {
                $("#lblWechatAdID").html("微信广告id");
                $("#lblWechatAdType0").html("原生模板广告");
                $("#lblWechatAdType1").html("banner广告");
            }
            $("#WechatAdID").val("");
        });
        //enter keypress
        $('#mc-keyword').keypress(function (e) {
            if (e.which == 13) {
                //getList();
                return false;
            }
        });

        jQuery.validator.addMethod("compareEndTime", function (value, element) {
            return !App.compareDateTime($("#StartTime").val(), value);
        }, "结束时间不能小于开始时间");

        //$("#StartTime").datetimepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd hh:ii',
        //    pickerPosition: 'bottom-left',
        //    //todayBtn: true,
        //    //minuteStep: 1,
        //    language: 'cn'
        //});

        //$("#EndTime").datetimepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd hh:ii',
        //    pickerPosition: 'bottom-left',
        //    //todayBtn: true,
        //    //minuteStep: 1,
        //    language: 'cn'
        //});
        //$('#ShowTime').daterangepicker({
        //    "timePicker": true,
        //    "timePicker24Hour": true,
        //    "timePickerSeconds": true,
        //    "autoUpdateInput": false,
        //    "locale": {
        //        "separator": "~",
        //        "applyLabel": "确认",
        //        "cancelLabel": "取消",
        //        "format": "YYYY-MM-DD HH:mm:ss",
        //    }
        //}, function (start, end, label) {
        //});
            // "showDropdowns": true,
            // "linkedCalendars": false,
            // "autoUpdateInput": false,
            // "locale": {
            //     "separator": "~",
            //     "applyLabel": "确认",
            //     "cancelLabel": "删除",
            //     "format": "YYYY-MM-DD",
            // },
            // "startDate": new Date(),
            // "endDate": new Date(),
        $('#ShowTime').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD'), moment().add(1, 'days').format('YYYY-MM-DD')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD'), moment().format('YYYY-MM-DD')],
                '后7天': [moment().format('YYYY-MM-DD'), moment().add(7, 'days').format('YYYY-MM-DD')],
                '后30天': [moment().format('YYYY-MM-DD'), moment().add(30, 'days').format('YYYY-MM-DD')],
                '这个月': [moment().format('YYYY-MM') + '-01', moment().format('YYYY-MM') + '-' + moment().daysInMonth()],
                '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01', moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth()],
            },
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "applyLabel": "确认",
                "cancelLabel": "取消",
                "format": "YYYY-MM-DD HH:mm:ss",
            }
        }, function (start, end, label) {
        });

        $('#ShowTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + ' ~ ' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#StartTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        //jQuery.validator.addMethod('checkPhoto', function (value, element) { if ($("#status").is(':checked') && $("#photo").val() == "") return false; return true; }, '开启推荐位必须先设置图片！');//!false

        upDowmScrollPicRow("table_ScrollPic");

    }
    //上传图片
    var handleUploadify = function () {
        var photoWidth = base.cur_module == null ? $("#subModuleID").val() == "32" ? 750 : '' : base.cur_module.photoWidth
        var photoHeight = base.cur_module == null ? $("#subModuleID").val() == "32" ? 240 : '' : base.cur_module.photoHeight
        if (!photoWidth || !photoHeight) {
            return
        }
        $('.photoUploadify1Ref').cropper({
            message: {
                'iframeUrl': `${Menu.siteUrl_CardVoucherMP}a/publicpage/cropper`
                //'iframeUrl': `http://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [photoWidth, photoHeight],
                'autoCropWidth': photoWidth,
                'autoCropHeight': photoHeight,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "photoUploadify1Ref") {
                    var resJSON = data.resJSON;
                    $("#img_Photo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#txt_photo").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });
        $('.photoUploadify2Ref').cropper({
            message: {
                'iframeUrl': `${Menu.siteUrl_CardVoucherMP}a/publicpage/cropper`
                //'iframeUrl': `http://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [155, 155],
                'autoCropWidth': 155,
                'autoCropHeight': 155,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "photoUploadify2Ref") {
                    var resJSON = data.resJSON;
                    $("#img_Photo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#txt_photo").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });
        if ($('#photoUploadify').length != 0) {
            $('#uploadifive-photoUploadifyRef').remove()
            $('#photoUploadify').remove()
        }
        $("#photoUploadifyParent").prepend('<input id="photoUploadify" type="file" class="photoUploadifyRef" key="photoUploadifyRef" style="width: 100px; display: none;" />');
        $('.photoUploadifyRef').cropper({
            message: {
                'iframeUrl': `${Menu.siteUrl_CardVoucherMP}a/publicpage/cropper`
                //'iframeUrl': `http://mp-t.mallcoo.cn/a/publicpage/cropper`
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                'fixedNumber': [photoWidth, photoHeight],
                'autoCropWidth': photoWidth,
                'autoCropHeight': photoHeight,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true
            },
            callback: function (data) {
                if (data.resJSON && data.key == "photoUploadifyRef") {
                    var resJSON = data.resJSON;
                    $("#imgPhoto").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                    $("#photo").val(App.img_folder + "/" + resJSON.filePath);
                }
            }
        });
    }
    //删除图片
    var delPhoto = function () {
        $("#img_Photo").attr("src", App.ImgBaseURL + "/" + App.DefaultSrc).attr("defaultsrc", App.ImgBaseURL + "/" + App.DefaultSrc);
        $("#txt_photo").val("");
    }
    var delPhotoToDefualt = function () {
        $("#imgPhoto").attr("src", App.ImgBaseURL + "/" + App.DefaultSrc).attr("defaultsrc", App.ImgBaseURL + "/" + App.DefaultSrc);
        $("#photo").val("");
    }
    //保存
    var save = function () {
        form = $("#formEdit")
        if ($('#refID').val() == "") {
            App.showTips('请选择推荐位所在页面'); return false;
        }
        if ($("#status").is(':checked') && $("#photo").val() == "") {
            App.showTips('开启推荐位必须先设置图片！');
            return false
        };
        if (form.validate().form()) {
            var data = form.serializeObject();
            var msg = "确认要" + (data.ID > 0 ? "保存" : "创建") + "单独推荐位“" + data.RefName + "”吗？";
            if ($recommendType == 1)
                msg = "确认要保存公共推荐位“" + data.ModuleName + "-" + data.SubModuleName + "”吗？";
            if (!confirm(msg))
                return false;
            var scrollpics = $("#table_ScrollPic tbody tr");
            var scrollList = [];
            if (scrollpics.length > 0) {
                scrollpics.each(function (index, item) {
                    scrollList.push({
                        ID: $(item).find("td:eq(0)").data("id"),
                        Sort: $(item).find("td:eq(0)").text(),
                        Title: $(item).find("td:eq(1) span").text(),
                        Photo: $($(item).find("img")[0]).data("src"),
                        SysfunctionResID: $(item).find("td:eq(3)").attr("title"),
                        ResDesc: $(item).find("td:eq(4)").attr("title"),
                        Desc1: $(item).find("td:eq(5)").find("span").text(),
                        Desc2: $(item).find("td:eq(6)").find("span").text(),
                        Desc3: $(item).find("td:eq(7)").find("span").text(),
                    });
                });
            } else {
                App.showTips("请添加推荐位图片");
                return;
            }

            data.ScrollPictureList = scrollList;
            data.Status = $("#status").is(':checked') ? 1 : 0;
            data.DisablePublicForPrivate = $("#disablePublicForPrivate") != undefined && $("#disablePublicForPrivate").is(':checked') ? 1 : 0;
            data.RecommendType = $recommendType;
            if ($recommendType == 1) {
                //公共推荐位
                data.IsEnableWechatAd = $("#IsEnableWechatAd").is(":checked");
                if (data.IsEnableWechatAd) {
                    if ($("#hidPlugin").val() == "0") {
                        var advertisingChannel = $("input[type='radio'][name='AdvertisingChannel']:checked").val();
                        if (advertisingChannel == "1") {
                            App.showTips("尚未启用本渠道");
                            return;
                        }
                    }

                    if ($("#WechatAdID").val().replace(/\s/g, "") == "") {
                        App.showTips("请输入微信广告单元ID");
                        return;
                    }
                    var channel = $("input[type='radio'][name='AdvertisingChannel']:checked").val()
                    if (channel != "1") {
                        data.WechatAdID = $("#WechatAdID").val();
                        data.WechatAdType = $("input[type='radio'][name='WechatAdType']:checked").val();
                        var isEffect = false;
                        var postWechatData = { code: "32" }
                        $.ajax({
                            async: false,
                            url: "/api/content/Recommend/Recommend/GetListByCode",
                            type: "POST",
                            data: JSON.stringify(postWechatData),
                            contentType: 'application/json',
                            success: function (res) {
                                if (res?.d?.bizCode == 1) {
                                    if (res.data != null && res.data.length > 0) {
                                        var wechatEn = res.data.find(item => { return item.Name == data.WechatAdID; });
                                        if (wechatEn != null) {
                                            isEffect = true;
                                        }
                                    } else {
                                        App.showTips("请先配置有效的微信广告id");
                                        return;
                                    }
                                } else {
                                    App.showTips(res.mess);
                                    return;
                                }
                            },
                            error: function (res) {
                                App.showTips("查询微信广告单元ID失败");
                                return;
                            }
                        });
                        if (!isEffect) {
                            App.showTips("微信广告单元ID无效");
                            return;
                        }
                    }
                } else {
                    data.AdvertisingChannel = 0;
                    data.WechatAdID = "";
                    data.WechatAdType = 0;
                }
            } else {
                data.IsEnableWechatAd = false;
                data.AdvertisingChannel = 0;
                data.WechatAdID = "";
                data.WechatAdType = 0;
            }
            //data
            if (data.ShowTime != "") {
                var showTime = data.ShowTime.split("~");
                data.StartTime = showTime[0].trim();
                data.EndTime = showTime[1].trim();
            }
            else {
                data.StartTime = null;
                data.EndTime = null;
            }

            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);

            var postData = {
                recommendRequest: toCamelCaseKeys(data),
                saveSysfunctionRequest: sysf.NaviRightSysfunctionRes != null ? toCamelCaseKeys(sysf.NaviRightSysfunctionRes) : null,
            };
            $.ajax({
                url: "/api/content/Recommend/DoEdit",
                type: "POST",
                data: JSON.stringify(postData),
                contentType: 'application/json',
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res?.d?.bizCode == 1) {
                        App.showTips("保存成功", 1500, function () {
                            window.location.reload();

                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    //将对象属性转为小驼峰式（ID→Id）
    function toCamelCaseKeys(obj) {
        if (Array.isArray(obj)) return obj.map(toCamelCaseKeys);
        if (obj === null || typeof obj !== 'object') return obj;
        var result = {};
        for (var key in obj) {
            if (!obj.hasOwnProperty(key)) continue;
            // 先处理连续大写的ID→Id，如 MallID→MallId, SysfunctionResID→SysfunctionResId
            var newKey = key.replace(/ID(?=[A-Z]|$)/g, 'Id');
            // 首字母小写
            newKey = newKey.charAt(0).toLowerCase() + newKey.slice(1);
            result[newKey] = toCamelCaseKeys(obj[key]);
        }
        return result;
    }
    //保存
    var saveonly = function () {
        form = $("#formEdit")
        if ($('#refID').val() == "") {
            App.showTips('请选择推荐位所在页面'); return false;
        }
        if (form.validate().form()) {
            var data = form.serializeObject();
            var msg = "确认要" + (data.ID > 0 ? "保存" : "创建") + "单独推荐位“" + data.RefName + "”吗？";
            if ($recommendType == 1)
                msg = "确认要保存公共推荐位“" + data.ModuleName + "-" + data.SubModuleName + "”吗？";
            if (!confirm(msg))
                return false;
            data.ShowType = $("input[type='radio'][name='ShowType']:checked").val();
            if (data.ShowType == 1) {
                var scrollpics = $("#table_ScrollPic tbody tr");
                var scrollList = [];
                if (scrollpics.length > 0) {
                    scrollpics.each(function (index, item) {
                        scrollList.push({
                            ID: $(item).find("td:eq(0)").data("id"),
                            Sort: $(item).find("td:eq(0)").text(),
                            Title: $(item).find("td:eq(1) span").text(),
                            Photo: $($(item).find("img")[0]).data("src"),
                            SysfunctionResID: $(item).find("td:eq(3)").attr("title"),
                            ResDesc: $(item).find("td:eq(4)").attr("title"),
                            Desc1: $(item).find("td:eq(5)").find("span").text(),
                            Desc2: $(item).find("td:eq(6)").find("span").text(),
                            Desc3: $(item).find("td:eq(7)").find("span").text(),
                        });
                    });
                } else {
                    if ($("#status").is(':checked')) {
                        App.showTips("请添加展示内容");
                        return;
                    }
                }
                data.ScrollPictureList = scrollList;
            } else {
                if ($("#status").is(':checked') && $("#photo").val() == "") {
                    App.showTips('单图展示必须设置图片！');
                    return false
                };
            }
            data.Status = $("#status").is(':checked') ? 1 : 0;
            data.DisablePublicForPrivate = $("#disablePublicForPrivate") != undefined && $("#disablePublicForPrivate").is(':checked') ? 1 : 0;
            data.RecommendType = $recommendType;
            //data
            if (data.ShowTime != "") {
                var showTime = data.ShowTime.split("~");
                data.StartTime = showTime[0].trim();
                data.EndTime = showTime[1].trim();
            }
            else {
                data.StartTime = null;
                data.EndTime = null;
            }
            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);

            var postData = {
                recommendRequest: toCamelCaseKeys(data),
                saveSysfunctionRequest: sysf.get(data.ShowType) != null ? toCamelCaseKeys(sysf.get(data.ShowType)) : null,
            };
            $.ajax({
                url: "/api/content/Recommend/DoEdit",
                type: "POST",
                data: JSON.stringify(postData),
                contentType: 'application/json',
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res?.d?.bizCode == 1) {
                        App.showTips("保存成功", 1500, function () {
                            window.location.reload();

                        });
                    }
                    else {
                        App.showTips(res.d.msg || '操作失败');
                    }
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }
    }
    //设置placeholder
    var setPlaceholder = function () {
        if (base.cur_module != null) {
            $('#title').attr('placeholder', base.cur_module.title);
            $('#desc1').attr('placeholder', base.cur_module.desc1);
            $('#desc2').attr('placeholder', base.cur_module.desc2);
            $('#desc3').attr('placeholder', base.cur_module.desc3);
            $('#photo-remark').text("请上传大小在4M以内的图片。建议尺寸" + base.cur_module.photoWidth + "PX*" + base.cur_module.photoHeight + "PX。仅支持png/jpg/jpeg格式，RGB模式。");
        } else {
            if ($("#subModuleID").val() == "32") {
                $('#photo-remark').text("请上传大小在4M以内的图片。建议尺寸750PX*240PX。仅支持png/jpg/jpeg格式，RGB模式。");
            }
        }
    };
    //根据状态显示
    var displayByStatus = function (state) {
        if (state)
            $('.div-otherinfo').attr("style", "height:auto;overflow:hidden")
        else
            $('.div-otherinfo').attr("style", "height:0;overflow:hidden")
    }
    //sysfunction
    var sysf = {
        //功能资源id
        resIDList: [],
        isUpdateSysRes: true,
        //当前选择资源结果
        NaviRightSysfunctionRes: null,
        //初始化
        load: function (index, resIDList) {
            $(".sysfunction").eq(index).commonSysfunction({
                domain: Menu.$SiteDomain2,//MP后台的域名mp-t.mallcoo.cn
                mallID: $("#mallID").val(),//MallID
                isEdit: $("#id").val() > 0,//新增还是编辑
                resList: [],//资源列表，页面存在多个系统功能控件同时展现时会有多个资源
                resIDList: resIDList,//资源ID列表
                showMiniOption: true,
                showNoOption: true,//显示“无”选项
                onChange: function (value) {//操作控件时，将当前控件的操作结果记录下来
                    if (sysf.isUpdateSysRes) {//isUpdateSysRes是自定义参数，是为了在操作控件时才赋值，而在展现控件时不赋值
                        //右侧系统功能
                        sysf.NaviRightSysfunctionRes = $(".sysfunction").eq(index).getSysfunctionResult();//获取选择结果
                    }
                }
            });
        },
        //验证
        valid: function (index) {
            sysf.set(index); 
            //var sysfuncRes = sysf.get();
            if (sysf.get(index) == null) {//选了系统功能或自定义链接，但是又没选完时提示
                App.showTips("请设置跳转链接");
                return false;
            }
            if (sysf.get(index).success == false) {
                App.showTips("导航自定义按钮：" + sysf.get(index).err);
                return false;
            }
            return true;
        },
        //取数据
        get: function (index) {
            return $(".sysfunction").eq(index).getSysfunctionResult();
        },
        //设置数据
        set: function (index) {
            sysf.NaviRightSysfunctionRes = $(".sysfunction").eq(index).getSysfunctionResult();
        },
        //清除数据
        remove: function () {
            sysf.NaviRightSysfunctionRes = null;
        }
    }

    var confirmScrollPic = function (value) {
        var item = $("#formScrollPic").serializeObject();

        // 图片 
        if ((item.Photo == "" || item.Photo == null)) {
            App.showTips("滚屏图片必填一张");
            return;
        }

        var refLink = $("#divScrollPic input[name='mc-sysfunction-cmstype0']:checked ").val();
        if (refLink == 0) {
            sysf.remove();
        }
        else {
            if (!sysf.valid(value==1?1:0))
                return false;
        }
        var funcContent = sysf.get(value == 1 ? 1 : 0);
        if (funcContent != null)
            funcContent.ID = $("#sysfunctionResID" + value).val();
        var postData = funcContent != null ? {
                categoryId: funcContent.CategoryID,
                cmsType: funcContent.CmsType,
                id: funcContent.ID,
                jsEvent: funcContent.JsEvent,
                mallId: funcContent.MallID,
                optionLevel1: funcContent.OptionLevel1,
                optionLevel2: funcContent.OptionLevel2,
                optionType: funcContent.OptionType,
                refId: funcContent.RefID,
                refName: funcContent.RefName,
                resDesc: funcContent.ResDesc,
                subCategoryId: funcContent.SubCategoryID,
                typeLevel1: funcContent.TypeLevel1,
                typeLevel2: funcContent.TypeLevel2,
                url: funcContent.Url,
                miniprogram: funcContent.Miniprogram,
        } : {}
        $.ajax({
            url: "/api/content/Recommend/SaveSysfunction",
            type: "POST",
            async: false,//同步
            data: JSON.stringify(postData),
            contentType: 'application/json',
            success: function (res) {
                if (res?.d?.bizCode == 1) {
                    $("#sysfunctionResID" + value).val(res.d.data);
                    item.SysfunctionResID = res.d.data;
                }
                else if(res?.d) {
                    App.showTips(res.d.msg || '操作失败');
                    return;
                }
            },
            error: function () {
                App.showTips('操作失败，请重试！');
                return;
            }
        });
        if (!!sysf.get(value == 1 ? 1 : 0)) {
            item.ResDesc = sysf.get(value == 1 ? 1 : 0).ResDesc;
        }
        ;
        var template = $("#scrollPic_Template").html();
        // 判断已存在数量
        var _Num = $("#table_ScrollPic tbody tr").length + 1;
        if (item.PicRowID != "" && item.PicRowID != null && item.PicRowID > 0) {
            _Num = item.PicRowID;
        }
        var html = new EJS({ text: template }).render({ data: item, num: _Num });

        if (item.PicRowID != "" && item.PicRowID != null && item.PicRowID > 0)//编辑
        {
            var $currRow = $("#table_ScrollPic tbody tr:eq(" + (item.PicRowID - 1) + ")");
            $currRow.after($(html));
            $currRow.remove();
        }
        else {
            $("#table_ScrollPic tbody").append($(html)[0]);
        }
        upDowmScrollPicRow("table_ScrollPic");

        $("#divScrollPic").modal("hide");
    };
    var upDowmScrollPicRow = function (tableId) {
        var allTrs = $("#" + tableId + " tbody").find("tr");
        // 重置tr上移下移动状态
        if (allTrs.length > 1) {
            // 全部置为可移动
            allTrs.find("td[data-name='UpDownIcon'] a").removeAttr("disabled");
            var firstTr = $("#" + tableId + " tbody").find("tr:first");
            firstTr.find("td[data-name='UpDownIcon'] a:first").attr("disabled", "disabled");
            var lastTr = $("#" + tableId + " tbody").find("tr:last");
            lastTr.find("td[data-name='UpDownIcon'] a:last").attr("disabled", "disabled");
        }
    };
    var moveUpSrollPic = function (target, type) {
        var $tr = $(target).parents("tr");
        if ($tr.index() != 0) {
            $tr.fadeOut().fadeIn();
            var currRowNum = $tr.find("td:first").text();
            $tr.find("td:first").text($tr.prev().find("td:first").text());
            $tr.prev().find("td:first").text(currRowNum);
            $tr.prev().before($tr);

        }
        // 重置上移下移状态
        upDowmScrollPicRow(type == 1 ? "table_ScrollPic" : "divPluginType_table");
    }


    var editSrollPic = function (target,value) {
        sysf.remove();

        $("#sysfunctionResID" + value).val(0);
        //初始赋空
        //$("#formScrollPic").find("input").val("");
        $("#img_ItemPhoto").attr("defaultsrc", "");

        var $tr = $(target).parents("tr");
        $("input[name='PicRowID']").val($tr.find("td:eq(0)").text());
        $("input[name='PRowID']").val($tr.find("td:eq(0)").data("id"));
        $("#divScrollPic input[name='Title']").val($tr.find("td:eq(1)").find("span").text());

        $("#img_Photo").attr("defaultsrc", $tr.find("td:eq(2)").find("img").attr("src")).attr("src", $tr.find("td:eq(2)").find("img").attr("src"));
        $("input[name='Photo']").val($tr.find("td:eq(2)").find("img").data("src"));
        $("#sysfunctionResID" + value).val($tr.find("td:eq(3)").attr("title"));

        $("#txt_desc1").val($tr.find("td:eq(5)").find("span").text());
        $("#txt_desc2").val($tr.find("td:eq(6)").find("span").text());
        $("#txt_desc3").val($tr.find("td:eq(7)").find("span").text());

        var sysfId = parseInt(!$("#sysfunctionResID" + value).val() ? 0 : $("#sysfunctionResID" + value).val());
        var index = value == 1 ? 1 : 0;
        $(".sysfunction").eq(index).setCommonSysfunction(0, null, sysfId);

        $("#divScrollPic").modal("show");
    }

    var moveDownSrollPic = function (target, type) {
        var $tr = $(target).parents("tr");
        $tr.fadeOut().fadeIn();
        var currRowNum = $tr.find("td:first").text();
        $tr.find("td:first").text($tr.next().find("td:first").text());
        $tr.next().find("td:first").text(currRowNum);
        $tr.next().after($tr);
        // 重置上移下移状态
        upDowmScrollPicRow(type == 1 ? "table_ScrollPic" : "divPluginType_table");
    }

    var refreshTable = function (tableId) {
        var allTrs = $("#" + tableId + " tbody").find("tr");
        if (allTrs.length > 0) {
            allTrs.each(function (index, item) {
                $(item).find("td:first").text((index + 1));
            });
        }
        upDowmScrollPicRow(tableId);
    }

    var delSrollPic = function (target) {
        $(target).parents("tr").remove();
        refreshTable("table_ScrollPic");
    }

    return {
        init: function () {
            $('.make-switch').bootstrapSwitch();

            handleForm();
            //displayByStatus($('#status').is(':checked'));

            if ($('#id').val() == 0) {

            }
            else {
                base.setCurModule($('#subModuleID').val());
                setPlaceholder();
            }
            handleUploadify();
            $("#btn-add").click(function () {
                var type = $("input[type='radio'][name='ShowType']:checked").val();
                var max = type == 1 ? 10 : 5;
                if ($("#table_ScrollPic tbody tr").length >= max) {
                    App.showTips("添加失败，最多" + max + "张图片");
                    return;
                }
                sysf.remove();

                $("#divScrollPic input[type='text']").val("");

                $("input[name='PicRowID']").val("");
                $("input[name='PRowID']").val("");
                $("#img_Photo").attr("defaultsrc", App.FullDefaultSrc).attr("src", App.FullDefaultSrc);
                $("#txt_photo").val("");
                $("#sysfunctionResID").val(0);
                $("#sysfunctionResID1").val(0);


                $(".sysfunction").emptyCommonSysfunction();

                $("#divScrollPic").modal("show");
            });
            $(':radio[name="ShowType"]').on('change', function () {
                var displayType = this.value;
                if (displayType == 0) {
                    $("#SinglePhoto").show();
                    $("#MultiPhoto").hide();
                } else {
                    $("#MultiPhoto").show();
                    $("#SinglePhoto").hide();
                }
            });
            var resIDList = [];
            // 如果单独推荐位
            if (Number($("#isOnlyT").val()) > 0 && $("input[type='radio'][name='ShowType']:checked").val()==0) {
                var sysfId = parseInt(!$("#isOnlyT").val() ? 0 : $("#isOnlyT").val());
                resIDList.push(sysfId);
            }
            for (var i = 0; i < $(".sysfunction").length; i++) {
                sysf.load(i, resIDList);
            }  
            

        },
        save: save,
        delPhoto: delPhoto,
        delPhotoToDefualt: delPhotoToDefualt,
        setPlaceholder: setPlaceholder,
        confirmScrollPic: confirmScrollPic,
        moveUpSrollPic: moveUpSrollPic,
        moveDownSrollPic: moveDownSrollPic,
        delSrollPic: delSrollPic,
        editSrollPic: editSrollPic,
        handleUploadify: handleUploadify
    };
}();
//单独推荐位设置
var Edit = function () {
    var sub_modules = [];
    var handleForm = function () {
        //弹出选择click
        $('#btn-choose').click(function () {
            if ($('#sel-subModuleID').val() == "") {
                App.showTips('请选择模块');
            } else {
                //$('#hxTitles').text($('#sel-subModuleID').find('option:selected').text());
                $('#divChooseModule #hxTitles').text($('#sel-subModuleID').find('option:selected').text());
                if ($('#sel-subModuleID').val() == "31") {
                    $('#modalSearch').hide();
                } else {
                    $('#modalSearch').show();
                }
                $('#divChooseModule').modal("show");
                searchModuleList();
            }
        });
        //一级模块change
        $("#sel-moduleID").change(function () {
            $('#moduleID').val($(this).val());
            $('#moduleName').val($(this).find('option:selected').text());
            setSubModule($(this).val());
        });
        //二级模块change
        $("#sel-subModuleID").change(function () {
            $('#subModuleID').val($(this).val());
            $('#subModuleName').val($(this).find('option:selected').text());
            base.setCurModule($(this).val());
            BaseEdit.setPlaceholder();
            BaseEdit.handleUploadify();
        });
        //查询click
        $('#mc-search').click(function () {
            searchModuleList();
        });
    }
    //设置一级模块
    var setModule = function () {
        var modules = base.getModules();
        $("#sel-moduleID").html("<option value=''>请选择</option>");
        $.each(modules, function (index, item) {
            //if (index == 0) {
            //    $("#sel-moduleID").append("<option selected value='" + item.ID + "'>" + item.Name + "</option>");
            //    setSubModule(item.ID);
            //}
            //else {
            //    $("#sel-moduleID").append("<option value='" + item.ID + "'>" + item.Name + "</option>");
            //}
            $("#sel-moduleID").append("<option value='" + item.ID + "'>" + item.Name + "</option>");
        });
    }
    //设置二级模块
    var setSubModule = function (moduleID) {
        sub_modules = base.getSubModules(moduleID);
        $("#sel-subModuleID").html("<option value=''>请选择</option>");
        $('#subModuleID').val("");
        $('#subModuleName').val("请选择");
        $.each(sub_modules, function (index, item) {
            //if (index == 0) {
            //    $("#sel-subModuleID").append("<option selected value='" + item.ID + "'>" + item.Name + "</option>");
            //    $('#subModuleID').val(item.ID);
            //    $('#subModuleName').val(item.Name);
            //    $('#hxTitles').text($('#sel-subModuleID').find('option:selected').text());
            //    base.setCurModule(item.ID);
            //    BaseEdit.setPlaceholder();
            //    //searchModuleList();
            //}
            //else {
            //    $("#sel-subModuleID").append("<option value='" + item.ID + "'>" + item.Name + "</option>");
            //}
            $("#sel-subModuleID").append("<option value='" + item.ID + "'>" + item.Name + "</option>");
        });
        //$.ajax({
        //    url: "/Recommend/Recommend/GetSubModule",
        //    type: "POST",
        //    data: { moduleID: $("#sel-moduleID").val() },
        //    success: function (res) {
        //        $("#sel-subModuleID").html("<option value=''>请选择</option>");
        //        $('#subModuleID').val("");
        //        $('#subModuleName').val("请选择");
        //        if (res != null && res != "") {
        //            $.each(res, function (index, item) {
        //                if (def != undefined && def == index) {
        //                    $("#sel-subModuleID").append("<option selected value='" + item.ID + "'>" + item.Name + "</option>");
        //                    $('#subModuleID').val(item.ID);
        //                    $('#subModuleName').val(item.Name);
        //                    $('#hxTitles').text($('#sel-subModuleID').find('option:selected').text());
        //                    base.setModule(item.ID);
        //                    searchModuleList();
        //                }
        //                else {
        //                    $("#sel-subModuleID").append("<option value='" + item.ID + "'>" + item.Name + "</option>");
        //                }
        //            });
        //        }
        //    },
        //    error: function () {
        //        App.showTips("获取二级模块失败");
        //    }
        //});
    };
    //查询模块列表
    var searchModuleList = function (pageIndex) {
        var pageContent = $('#mc-list');
        App.blockUI(pageContent, false);

        var postData = {
            mallID: $('#mallID').val(),
            moduleType: $('#sel-subModuleID').val(),
            keyword: $('#mc-keyword').val(),
            jsFunc: "searchModuleList",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        $.ajax({
            url: "/api/content/Recommend/GetModuleListView",
            type: "POST",
            data: JSON.stringify(postData),
            contentType: 'application/json',
            success: function (res) {
                App.unblockUI(pageContent);
                if (res?.d?.data) {
                    const {data} = res.d.data
                    if(data?.length) {
                        data.forEach(f => {
                            if(f.logo) {
                                f.logo = Menu.GetImageUrl(f.logo, 50, 50)
                            }
                            if(f.status == 1) {
                                f.statusDesc = '启用'
                                f.statusCss = 'label-success'
                            }else {
                                f.statusDesc = '禁用'
                                f.statusCss = 'label-danger'
                            }
                        })
                    }
                    var isTuan = $('#sel-moduleID').val() == 3
                    var container = document.getElementById('mc-list');
                    var template = isTuan ? document.getElementById('tuan-template') : document.getElementById('shopList-template');
                    container.innerHTML = nunjucks.renderString(template.innerHTML, {
                        shopList: data || [],
                        categoryList: data || [],
                    })
                } else {
                    pageContent.html("暂无数据");
                }
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }
    //选择模块
    var selectionData = function (id, name) {
        name = decodeURI(name);
        var postData = {
            mallID: $('#mallID').val(),
            moduleType: $('#sel-subModuleID').val(),
            refID: id,
        }
        $.ajax({
            url: "/api/content/Recommend/ExistsModuleInfo",
            type: "POST",
            data: JSON.stringify(postData),
            contentType: 'application/json',
            success: function (res) {
                if (res &&res.d && res.d.bizCode != 1) {
                    if (confirm("此页面的推荐位“" + name + "”已存在，确认要修改此推荐位吗?")) {
                        window.location.href = "/a/content/Recommend/Edit?groupID=7&type=" + $recommendType + "&mallID=" + $("#mallID").val() + "&id=" + res.ID;
                    }
                } else {
                    $('#divChooseModule').modal('hide');
                    $('#lab-refID').text(id);
                    $('#lab-refName').text(name);
                    $('#refID').val(id);
                    $('#refName').val(name);
                    $(".step2").show();
                    App.updateUniform();
                }
            },
            error: function () {
                App.showTips('操作失败，请重试！');
            }
        });
    }
    return {
        init: function () {
            handleForm();
            if ($('#id').val() <= 0) {
                setModule();
                //默认弹出模块选择
                //$('#divChooseModule').modal("show");
                $('#moduleID').val($('#sel-moduleID').val());
                $('#moduleName').val($('#sel-moduleID').find('option:selected').text());
            }
            else {
                $(".step2").show();
            }
            window.searchModuleList = searchModuleList;
            window.selectionData = selectionData;
        },
    };
}();
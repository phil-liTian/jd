var Edit = function () {
    var form = $('#formEdit');
    var mallId = $("#MallID").val();
    var postData = function () {
        if (form.validate().form()) {
            var formData = form.serializeObject();
            formData.TagList = formData.TagList.split(",");

            if (formData.CommercialTypeID == 0 || formData.SubCommercialTypeID == 0) {
                App.showTips("必须选择商户业态");
                return;
            }
            if ($("#Desc").val().length > 30000) {
                App.showTips("商户简介富文本长度过长！");
                return;
            }

            if (formData.IsComment == "on") {
                formData.IsComment = true;
            } else {
                formData.IsComment = false;
            }

            var desc = window.filterXSSVal(formData.Desc);//XSS过滤
            var shopFloorString = formData.ShopFloorString;
            var isMallMap = formData.isMallMap;
            delete formData.Desc;
            delete formData.ShopFloorString;
            delete formData.isMallMap;

            //固定电话列表
            formData.TelphoneList = [];
            $("#TelphoneList li").each(function (index, item) {
                formData.TelphoneList.push({
                    PhoneRemark: $(item).data("telphoneremark"),
                    Phone: $(item).data("telphone")
                });
            });

            //卡优惠时间
            if (formData.PromotionEndTime == "") {
                formData.PromotionEndTime = null;
            }
            //else
            //{
            //    formData.PromotionEndTime = formData.PromotionEndTime + " " + inputmaskHMS(formData.PromotionEndTime_HH);
            //}
            formData.Photos = [];
            for (var i = 0; i < $(".shopphoto .imgPhoto").length; i++) {
                if ($(".shopphoto .imgPhoto").eq(i).attr("data-value") != null && $(".shopphoto .imgPhoto").eq(i).attr("data-image") == 1) {
                    formData.Photos.push($(".shopphoto .imgPhoto").eq(i).attr("data-value"))
                }
            }
            formData.Photo = $(".shopphoto .imgPhoto").eq(0).attr("data-value");
            if (formData.IsSupportCarousel == "on") {
                formData.IsSupportCarousel = true;
            }
            else {
                formData.IsSupportCarousel = false;
            };
            var rqData = {
                formInfo: JSON.stringify(formData),
                ShopFloorString: shopFloorString == undefined ? "" : shopFloorString,
                isMallMap: isMallMap,
                Desc: desc
            };

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Shop/DoEdit",
                success: function (res) {
                    if (res != null && res != "" && res.success) {
                        if (!Tools.GetParam("shopID") || Tools.GetParam("shopID") == "0") {
                            $("#divSaveShowTip").modal("show");
                        } else {
                            App.showTips(res.success ? "保存成功！" : res.err, 1500, function () {
                                window.location.href = "/Shop/List/?mallID=" + Tools.GetParam("mallID") + "&groupID=" + Tools.GetParam("groupID");
                            });
                        }

                    } else {
                        App.showTips(res.err);
                    }
                },
                error: function (res) {
                    App.showTips("保存失败，请重试!");
                }
            });
        }
    };

    //查询二级业态
    var initSubCategoryType = function () {
        var optionStr = "";
        var subTypeId = 0;
        var flag = false;

        var rqData = {
            code: $("#CommercialTypeID").val(),
            mallId: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/MallCategory/GetSubCategoryList",
            success: function (res) {
                if (res != null && res != "") {

                    subTypeId = $("#SubCommercialTypeID_choose").val();
                    $.each(res.SubCategoryList, function (i, item) {

                        if (item.val == subTypeId) {
                            optionStr += "<option value='" + item.val + "' selected>" + item.txt + "</option>";
                        }
                        else {
                            optionStr += "<option value='" + item.val + "'>" + item.txt + "</option>";
                        }
                    });
                    $("#SubCommercialTypeID").html(optionStr);
                }
            },
            error: function (res) {
                App.showTips("获取二级业态失败，请重试!");
            }
        });
    };


    var handleUploadify = function () {
        //var folder = "mc";
        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadifyLogo", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //$("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 160, 160));
                    //$("#Logo").val(App.img_folder + "/" + resJSON.filePath);

                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw != ph || pw < 200) {
                            //var tips = MpTools.getUploadPhotoTips(1, 200, 200, 4, true);
                            window.alert("请上传宽、高1:1，最小宽度 200PX，大小在4M以内的图片。建议尺寸200PX*200PX。支持png/jpg/jpeg/gif格式，RGB模式。");
                            return false;
                        }
                        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 160, 1));
                        $("#Logo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        App.uploadifive("PhotoUploadify", "上传", 56, 25, "divQueueForUploadifyPhoto", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    if ($(".shopphoto img").length >= 10) {
                        window.alert("最多上传10张图片");
                        return false;
                    }
                    if (!$("#IsSupportCarousel").is(":checked") && $(".imgPhoto").attr("data-image") == 1) {
                        window.alert("轮播图未开启时最多上传一张");
                        return false;
                    }
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw / ph != 125 / 94 || pw < 750) {
                            window.alert("请上传宽、高125:94，最小宽度750PX，大小在4M以内的图片。建议尺寸750PX*564PX。支持png/jpg/jpeg/gif格式，RGB模式。");
                            return false;
                        }
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 750, 1);
                        var value = App.img_folder + "/" + resJSON.filePath;
                        var count = $(".shopphoto").length;
                        if (count == 1 && $(".shopphoto img").attr("data-image") == 0) {
                            $(".shopphoto img").attr("src", src);
                            $(".shopphoto img").attr("data-image", 1);
                            $(".shopphoto img").attr("data-value", value);
                        } else {
                            var defaultsrc = $(".shopphoto img").eq(0).attr("defaultsrc");
                            $("#image-list").append(
                                "<div class=\"shopphoto\" draggable=\"true\">" +
                                "<img class=\"imgPhoto\" data-index=\"\" data-image=\"1\" data-value=\"" + value + "\" defaultsrc=\"" + defaultsrc + "\" src=\"" + src + "\" />" +
                                "<div class=\"delete-button\"><span class=\"glyphicon glyphicon-trash\"></span></div>" +
                                "</div>"
                            );
                        }
                        if ($("#Photo").val() == '' || $("#Photo").val() == null) {
                            $("#Photo").val(value);
                        }
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        }, "divQueueForUploadify1");
        $(document).on('click', '.delete-button', function () {
            if ($('.shopphoto').length > 1) {
                $(this).closest('.shopphoto').remove();
            } else {
                $(this).closest('.shopphoto').children("img").attr("data-image", 0);
                $(this).closest('.shopphoto').children("img").attr("data-value", "");
                $(this).closest('.shopphoto').children("img").attr("src", $(this).closest('.shopphoto').children("img").attr("defaultsrc"));
                $("#Photo").val("");
            }
        });
        $('#IsSupportCarousel').change(function () {
            var element = $('#IsSupportCarousel');
            if (!element.is(":checked")) {
                $("#Frequency").hide();
            }
            else {
                $("#Frequency").show();
            }
        });
        let draggedItem = null;
        $('#image-list').on('dragstart', '.shopphoto', function (e) {
            draggedItem = this;
            $(this).addClass('dragging');
            setTimeout(() => {
                $(this).hide();
            }, 0);
        });

        $('#image-list').on('dragend', '.shopphoto', function (e) {
            $(this).removeClass('dragging').show();
            draggedItem = null;
        });

        $('#image-list').on('dragover', '.shopphoto', function (e) {
            e.preventDefault();
        });

        $('#image-list').on('dragenter', '.shopphoto', function (e) {
            e.preventDefault();
            $(this).css('border', '2px dashed #ccc');
        });

        $('#image-list').on('dragleave', '.shopphoto', function (e) {
            $(this).css('border', '');
        });

        $('#image-list').on('drop', '.shopphoto', function (e) {
            e.preventDefault();
            $(this).css('border', '');

            if (draggedItem !== this) {
                let allItems = $('#image-list').children();
                let draggedIndex = allItems.index(draggedItem);
                let targetIndex = allItems.index(this);

                if (draggedIndex < targetIndex) {
                    $(this).after(draggedItem);
                } else {
                    $(this).before(draggedItem);
                }
            }
        });
    };

    jQuery.validator.addMethod("TextAreaLength", function (value, element, params) {
        var length = value.replace(/<[^<>]+?>/g, '').replace(/(\s|&nbsp;)+/g, '').length;//过滤html
        return length <= params;
    }, "长度超出范围");

    var handleEdit = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        //表单验证
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: { required: true, maxlength: 50 },
                SecondaryName: { maxlength: 50 },
                PinYin: { required: true },
                ShopCode: { maxlength: 50 },
                Address: { maxlength: 50 },
                SearchNum: { maxlength: 50 },
                Desc: { TextAreaLength: 1000 },
                CommercialType: { required: true },
                SubCommercialType: { required: true },
                //ShopType: { required: true },
                ShopMode: { required: true },
                OpStatus: { required: true },
                Area: { number: true },
                //Telphone: { phoneEx: true },
                Corner: { maxlength: 50 },
                PerCost: { digits: true },
                Rank: { required: true, digits: true },
                PraiseSum: { required: true, digits: true },
                PasswordForVerify: {
                    VerifyRepeat: true,
                    VerifyText: true
                }
            },
            messages: {
                Name: { required: "请填写商户名称", maxlength: "长度不能超过50个字符" },
                SecondaryName: { maxlength: "长度不能超过50个字符" },
                PinYin: { required: "请填写商户名称拼音" },
                ShopCode: { maxlength: "长度不能超过50个字符" },
                Address: { maxlength: "长度不能超过50个字符" },
                SearchNum: { maxlength: "长度不能超过50个字符" },
                Desc: { TextAreaLength: "长度不能超过1000个字符" },
                CommercialType: { required: "请选择一级业态" },
                SubCommercialType: { required: "请选择二级业态" },
                ShopType: { required: "请选择商户类型" },
                ShopMode: { required: "请选择商户模式" },
                OpStatus: { required: "请选择营业状态" },
                Area: { number: "格式不正确" },
                //Telphone: { phoneEx: "请输入正确的固定电话、手机号码或400电话" },
                Corner: { maxlength: "长度不能超过50个字符" },
                PerCost: { digits: "请输入不小于0的整数" },
                Rank: { digits: "请输入不小于0的整数", required: "请填写显示权重" },
                PraiseSum: { digits: "请输入不小于0的整数", required: "请填写点赞数" },
                PasswordForVerify: {
                    VerifyText: "只能输入英文和数字",
                    VerifyRepeat: "此口令已被使用，请更换口令！",

                }
            },
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element)
                    .closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element)
                    .closest('.form-group').removeClass('has-error'); // set error class to the control group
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

        //支持固定电话（区号-主叫-分机）、手机号码、400
        var isPhoneEx = function (value) {
            var length = value.length;
            //var reg = /^(0\d{2,3}-)?\d{7,8}(#\d{1,6})?$|^(((13[0-9]{1})|(15[0-9]{1})|(18[0-9]{1})|(14[0-9]{1})|(17[0-9]{1})|(19[0-9]{1}))+\d{8})$|^400\d{7}(#\d{1,6})?$/;
            //var reg = /^(\d{3,4}-)?\d{7,8}(#\d{1,6})?$|^1[0-9]\d{9}$/;
            var reg = /^(\d{3,4}-)?\d{3}(-)?\d{4,5}(#\d{1,6})?$|^1[0-9]\d{9}$/;

            return reg.test(value);
        };

        //控件效果初始化


        //控件事件绑定

        $("#BlockID").change(function () {
            var blockID = $(this).find("option:selected");
            if (blockID.val() == "0") {
                $("#BlockName").val("");
            } else {
                $("#BlockName").val(blockID.text());
            }
        });

        $('#CommercialTypeID').change(function () {
            initSubCategoryType();
            $("#CommercialTypeName").val($(this).find("option:selected").text());
        });

        $('#SubCommercialTypeID').change(function () {
            $("#SubCommercialTypeID_choose").val($(this).val());
            $("#SubCommercialTypeName").val($(this).find("option:selected").text());
        });

        $("#Name").blur(function () {
            if ($("#Name").val().length > 0 && $("#PinYin").val().length == 0) {
                App.getPinYin($("#Name").val(), "PinYin");
            }
        });

        $("#btnGetPinYin").click(function () {
            App.getPinYin($("#Name").val(), "PinYin");
        });
        $("#btnCancel").click(function () {
            window.location.href = "/Shop/List/?mallID=" + Tools.GetParam("mallID") + "&groupID=" + Tools.GetParam("groupID");
        });

        //提示
        $("p.frm_tips").hover(function () {
            $(this).siblings("a.frm_tips").show();
        }, function () {
            $(this).siblings("a.frm_tips").hide();
        });

        //添加固定电话
        $("#btnAddTelphone").click(function () {
            var telphoneRemark = $("#TelphoneRemark").val();

            var telphone = $("#Telphone").val();
            if (isPhoneEx(telphone) == false) {
                App.showTips("号码格式必须为“区号-主号码#分机号”，区号、分机号可不填。主号码可以是手机号。");
                return;
            }

            var fullPhone = telphone;
            if (telphoneRemark.length > 0) {
                fullPhone = telphoneRemark + "：" + telphone;
            }
            var html = '<li data-telphone="' + telphone + '" data-telphoneremark="' + telphoneRemark + '"><button type="button" class="close"></button><span>' + fullPhone + '</span></li>';
            $("#TelphoneList").append(html);

            $("#TelphoneRemark").val("");
            $("#Telphone").val("");
        });
        //移除固定电话
        $("#TelphoneList .close").live("click", function () {
            $(this).closest("li").remove();
        });
        //字数统计
        $("#PromotionInfo").keyup(function () {
            $("#WordCount").text($("#PromotionInfo").val().length + "/200");
        });

        //保存
        $('#btnSave').click(function () {

            postData();

        });

        //$("#TagList").select2({
        //    tags: ["休闲小憩", "随便吃吃", "情侣约会", "朋友聚会", "家庭聚会", "商务宴请"],
        //    maximumInputLength: 10,
        //});

        $('#ConerColor').colorpicker({
            format: 'hex'
        });
        $('#ConerColor').blur(function () {
            $('.coner-color').css("background-color", $('#ConerColor').val());
        }).click(function () {
            $('.coner-color').css("background-color", $('#ConerColor').val());
        });

        //$(".make-switch").bootstrapSwitch();
        //$(".form_datetime").datepicker({
        //    autoclose: true,
        //    format: 'yyyy-mm-dd',
        //    pickerPosition: 'bottom-left',
        //    //todayBtn: true,
        //    //minuteStep: 1,
        //    clearBtn: true,
        //    language: 'cn'
        //});
        //Inputmask("hh:mm:ss").mask($(".inputmask"));

        $('#PromotionEndTime').daterangepicker({
            "timePicker": true,
            "singleDatePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "autoUpdateInput": false,
            "locale": {
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
            "startDate": new Date(),
        }
            //, function(start, end, label) {
            //alert('开始时间: ' + start.format('YYYY-MM-DD HH:mm:ss'));
            //}
        );

        $('#PromotionEndTime').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#PromotionEndTime').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });


        $('#btnRemovePhoto').click(function () {
            $("#imgPhoto").attr("src", $("#imgPhoto").attr("defaultSrc"));
            $("#Photo").val('');
        });
        $('#btnRemoveLogo').click(function () {
            $("#imgLogo").attr("src", $("#imgPhoto").attr("defaultSrc"));
            $("#Logo").val('');
        });

        //var tips = MpTools.getUploadPhotoTips(1, 200, 200, 4);
        //$("#spanTips_Logo").html(tips);

        //tips = MpTools.getUploadPhotoTips(1, 750, 564, 4);
        //$("#spanTips_Photo").html(tips);

        //验证核销口令是否重复
        $.validator.addMethod("VerifyRepeat", function (value, element, param) {
            var b = false;
            $.ajax({
                type: "POST",
                async: false,
                data: "shopid=" + $("#ID").val() + "&mallId=" + $("#MallID").val() + "&passwordforverify=" + value,
                url: "/Shop/CheckVerifyRepeatIsExist",
                success: function (res) {
                    b = res.success;
                },
                error: function (res) {

                }
            });
            return b;
        }, $.validator.format("此口令已被使用，请更换口令！"));
        //英文和数字
        jQuery.validator.addMethod("VerifyText", function (value, element, params) {
            var reg = /^[a-zA-Z0-9]+$/;
            return this.optional(element) || reg.test(value);
        }, "只能输入英文和数字！");

        $("#ShopFloorString").select2({
            tags: ["", ""],
            maximumInputLength: 100,
            separator: ";",
        });

        $("#Name").select2({
            placeholder: "请填写商户名称",
            minimumInputLength: 1,
            allowClear: true,
            initSelection: function (element, callback) {
                var data = [{ Id: 0, CName: $("#Name").val() }];
                callback(data[0]);
            },
            ajax: {
                type: "POST",
                url: "/Shop/GetBrandList",
                dataType: 'json',
                data: function (term, page) {
                    return {
                        keyword: encodeURIComponent(term),
                    };
                },

                results: function (data, page) {
                    return {
                        results: data.brandList
                    };
                }
            },
            id: function (obj) {
                return obj.Id;
            },
            formatResult: function (brand) {
                if (brand.Id == "-1") {
                    return "搜索：" + brand.CName;
                }
                var img = !!brand.Logo ? App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(brand.Logo, 50, 1) : "/assets/img/default_shop.png";
                var fName = "";

                if (brand.FName && (brand.Alias && brand.Alias.length > 0)) {
                    fName = brand.FName + "/" + brand.Alias[0];
                } else {
                    if (brand.FName) {
                        fName = brand.FName
                    }
                    if (!!brand.Alias && brand.Alias.length > 0) {
                        fName = brand.Alias[0];
                    }
                }

                if (fName) {
                    fName = "(" + fName + ")";
                }

                var business = "";
                if (!!brand.Business1) {
                    business += brand.Business1;
                }
                if (!!brand.Business2) {
                    business = business + "-" + brand.Business2;
                }
                if (!!brand.Business3) {
                    business = business + "-" + brand.Business3;
                }
                var markup = `<table class='movie-result'>
                                <tr>
                                  <td valign='top'><img src=`+ img + `></td>
                                  <td valign='top'><h5 style='margin-left:5px;'>` + brand.CName + `<span style='margin-left:5px;'>` + fName + ` <span/></h5> 
                                                   <h5 style='margin-left:5px;'>` + business + `</h5>
                                  </td>
                                 
                                </tr>
                              </table > `;
                return markup;
            },
            formatSelection: function (brand) {
                if (!brand) {
                    return;
                }
                if (brand.Id > 0) {
                    if (confirm("请确认是否为店铺品牌,支持填充相应内容")) {
                        if (!!brand.CName) {
                            $('#Name').val(brand.CName);
                        } else if (!!brand.FName) {
                            $('#Name').val(brand.FName);
                        } else {
                            App.showTips("品牌数据有误，请选择其他品牌");
                            return;
                        }

                        if (brand.Id == -1) {
                            return brand.CName;
                        }
                        if (!!brand.Alias && brand.Alias.length > 0) {
                            $('#SecondaryName').val(brand.Alias[0]);
                        } else {
                            $('#SecondaryName').val("");
                        }

                        $('#PinYin').val(brand.PinYin);
                        $('#Desc').val(brand.Desc);
                        if (!!brand.Logo) {
                            $('#Logo').val(brand.Logo);
                            $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(brand.Logo, 750, 1));
                        } else {
                            $('#Logo').val("");
                            $("#imgLogo").attr("src", "");
                        }
                        return !!brand.CName ? brand.CName : brand.FName;
                    } else {
                        $('#Name').val("");
                    }
                    dropdownCssClass: "bigdrop"
                } else {
                    $('#Name').val(brand.CName);
                    return brand.CName;
                }

            },

            escapeMarkup: function (m) {
                return m;
            }
        });

        $("#btn_TagShow").click(function () {
            $("#modal_MallTagList").modal('show');
            searchMallTag();
        });

        $("#btn_SearchMallTag").click(function () {
            searchMallTag();
        });


    };

    /*将Inputmask的时分秒字符（hh:mm:ss）替换为0*/
    var inputmaskHMS = function (str) {
        return str.replace(/h/g, '0').replace(/m/g, '0').replace(/s/g, '0')
    };
    //加载标签
    var initTagList = function () {
        var postData = {
            mallId: mallId,
            keyword: $("#keyword").val(),
            tagType: 3,
            businessType: 1,
            hasCommon: true
        };
        $.ajax({
            type: "POST",
            url: "/Mall/MallTagListAll",
            data: postData,
            success: function (res) {
                if (res.m == 1) {
                    var tags = res.list.map(x => x.TagName);
                    $("#TagList").select2({
                        tags: tags,
                        maximumInputLength: 10,
                    });
                } else {
                    console.log(res);
                }
            },
            error: function (res) {

            }
        });
    };

    var current_malltag_pageIndex = 1;
    //搜索标签
    var searchMallTag = function (pageIndex) {
        var pageContent = $('#content_MallTagList');
        App.blockUI(pageContent, false);

        var postData = {
            mallId: mallId,
            keyword: $("#keyword").val(),
            tagType: 3,
            businessType: 1,
            hasCommon: false,
            jsFunc: "Edit.MallTag.SearchMallTag",
            pageIndex: (pageIndex == null) ? 1 : pageIndex,
            pageSize: App.PageSize
        };
        current_malltag_pageIndex = postData.pageIndex;
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Mall/MallTagListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#content_MallTagList').html(res);
                } else {
                    $('#content_MallTagList').html("暂无数据");
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

        $("#btn_AddMallTag").click(function () {
            $("#modal_AddMallTag").modal('show');
        });
    }

    var showMallTagEdit = function (id, name) {

        $("#modal_EditMallTag").modal('show');
        $("#input_EditMallTagID").val(id);
        $("#input_EditMallTagName").val(name);
    }

    //保存标签
    var saveMallTag = function () {
        var id = 0;
        var name = '';
        if ($("#modal_EditMallTag").is(':visible') && $("#input_EditMallTagID").val() > 0) {
            id = $("#input_EditMallTagID").val();
            name = $("#input_EditMallTagNewName").val();
        }
        if ($("#modal_AddMallTag").is(':visible')) {
            id = 0;
            name = $("#input_AddMallTagName").val();
        }
        if (!name) {
            App.showTips('请输入标签名称');
            return;
        }
        var postData = {
            id: id,
            name: name,
            mallId: mallId
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Mall/SaveMallTag",
            success: function (res) {
                if (res != null) {
                    if (res.m == 1 && res.d == true) {
                        $("#modal_AddMallTag").modal('hide');
                        $("#modal_EditMallTag").modal('hide');
                        $("#input_EditMallTagID").val('');
                        $("#input_EditMallTagName").val();
                        $("#input_EditMallTagNewName").val('');
                        $("#input_AddMallTagName").val('');
                        searchMallTag(current_malltag_pageIndex);
                    } else {
                        if (res.m == 2) {
                            App.showTips("当前标签名与其他标签有重复，请检查后重新设置！");
                        }
                        console.log(res);
                    }

                } else {
                    App.showTips('保存失败！');
                    console.log(res);
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
                console.log(res);
            }
        });

    }


    var deleteMallTag = function (id) {
        $("#modal_DeleteMallTag_Confirm").modal('show');
        $("#btn_DeleteMallTag_Confirm").click(function () {
            var postData = {
                id: id
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/Mall/DeleteMallTag",
                success: function (res) {
                    if (res != null && res.m == 1 && res.d == true) {
                        searchMallTag(current_malltag_pageIndex);
                    } else {
                        App.showTips('删除失败！');
                        console.log(res);
                    }
                },
                error: function (res) {
                    App.showTips('操作失败，请重试！');
                    console.log(res);
                }
            });
        });

    }

    return {
        Init: function () {
            handleEdit();
            handleUploadify();
            initSubCategoryType();
            initTagList();
        },
        MallTag: {
            SearchMallTag: searchMallTag,
            InitTagList: initTagList,
            ShowEdit: showMallTagEdit,
            Save: saveMallTag,
            DeleteTag: deleteMallTag
        }
    };
}();
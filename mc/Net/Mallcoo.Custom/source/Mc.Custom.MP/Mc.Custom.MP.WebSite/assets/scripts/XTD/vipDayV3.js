var config = function () {
    var validateList = [];
    var selectIndex = -1;
    var moveStartIndex = -1;//移动启示位置
    //绑定上传图片
    var uploadImg = function (id, queueId, success, error) {
        //初始化图片组件
        App.uploadifive(id, "上传", 56, 25, queueId, App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                var $obj = $(arguments[2].queueItem[0])
                if (resJSON.err == '') {
                    var fileType = resJSON.fileType.toLowerCase();
                    if (!(fileType == "png" || fileType == "jpeg" || fileType == "jpg")) //png、jpg、jpeg
                    {
                        window.alert("请选择PNG、JPG、JPEG格式的图片");
                        return false;
                    }
                    if (resJSON.fileSize / (1024 * 1024) > 2) {
                        window.alert("请上传2MB 以内的图片");
                        return false;
                    }
                    console.log(this, "this")
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (typeof success == "function") {
                            success(resJSON, $obj);
                        }
                    });

                    //App.imgLoad(upUrl, function (pw, ph) {
                    //    if (typeof success == "function") {
                    //        success(resJSON, arguments[2].queueItem[0]).attr("id"));
                    //    }
                    //});
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });
    }
    //验证
    var handleEdit = function () {
        var form = $("#formBaseData")
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Name: {
                    required: true,
                },
                Title: {
                    required: true,
                    maxlength: 10
                },
                timeTerm: {
                    required: true,
                },
                headPictureImgUrl: {
                    required: true,
                }
            },

            messages: {
                Name: {
                    required: "配置名称必须填写",
                },
                Title: {
                    required: "页面标题必须填写",
                },
                timeTerm: {
                    required: "请选择有效期",
                },
                headPictureImgUrl: {
                    required: "请选择头图",
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
        form = $("#formSeckillGiftData")
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                seckillGiftTitle: {
                    required: true
                },
                seckillGiftSubTitle: {
                    required: true,
                    maxlength: 30
                },
                seckillGiftMoreLink: {
                    required: true,
                },
                seckillGiftDiscountLink: {
                    required: true,
                },
                seckillGiftLength: {
                    giftLength: 4,
                },
                marketBonus: {
                    required: true,
                    bonus: true
                }
            },

            messages: {
                seckillGiftTitle: {
                    required: "标题必须填写",
                },
                seckillGiftSubTitle: {
                    required: "副标题必须填写",
                },
                seckillGiftMoreLink: {
                    required: "查看更多链接必须填写",
                },
                seckillGiftDiscountLink: {
                    required: "超多优惠链接必须填写",
                },
                marketBonus: {
                    required: "原积分必须填写",
                },
                seckillGiftLength: {
                    giftLength: "请选择四个礼品"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                if (element.name.indexOf("marketBonus") > -1) {
                    $(element).closest('td').addClass('has-error');
                } else {
                    $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
                }
            },
            unhighlight: function (element) { // revert the change done by hightlight
                if (element.name.indexOf("marketBonus") > -1) {
                    $(element).closest('td').removeClass('has-error');
                } else {
                    $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
                }
            },
            success: function (label) {
                var name = label.prev().attr("name")
                if (name && name.indexOf("marketBonus") > -1) {
                    label.closest('td').removeClass('has-error');
                } else {
                    label.closest('.form-group').removeClass('has-error');
                }
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
        form = $("#formSuperBrandData")
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                superBrandTitle: {
                    required: true
                },
                superBrandSubTitle: {
                    required: true,
                    maxlength: 30
                },
                //superBrandMoreLink: {
                //    required: true,
                //},
                brandLength: {
                    required: true,
                },
                brandImgUrl: {
                    required: true,
                },
                brandLength: {
                    min: 1,
                    max: 3
                },
                marketBonus: {
                    required: true,
                    bonus: true
                },
                brandLink: {
                    required: true,
                },
                brandMoreLink: {
                    required: true,
                },
                brandGiftLength: {
                    brandGiftLength: true,
                }
            },

            messages: {
                superBrandTitle: {
                    required: "标题必须填写",
                },
                superBrandSubTitle: {
                    required: "副标题必须填写",
                },
                //superBrandMoreLink: {
                //    required: "查看更多链接必须填写",
                //},
                brandImgUrl: {
                    required: "品牌图片必须上传",
                },
                marketBonus: {
                    required: "原积分必须填写",
                },
                brandLink: {
                    required: "打开内容必须填写",
                },
                brandMoreLink: {
                    required: "查看更多链接必须填写",
                },
                brandGiftLength: {
                    brandGiftLength: "请选择两个礼品或者四个礼品",
                },
                brandLength: {
                    min: "请添加品牌",
                    max: "最多只能添加三个品牌"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                if (element.name.indexOf("marketBonus") > -1) {
                    $(element).closest('td').addClass('has-error');
                } else {
                    $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
                }
            },
            unhighlight: function (element) { // revert the change done by hightlight
                if (element.name.indexOf("marketBonus") > -1) {
                    $(element).closest('td').removeClass('has-error');
                } else {
                    $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
                }
            },
            success: function (label) {
                var name = label.prev().attr("name")
                if (name && name.indexOf("marketBonus") > -1) {
                    label.closest('td').removeClass('has-error');
                } else {
                    label.closest('.form-group').removeClass('has-error');
                }
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
        // 验证积分输入的是否合法
        jQuery.validator.addMethod("bonus", function (value, element) {
            console.log(value)
            return /(^[1-9]\d*$)/.test(value);
        }, "请输入一个正确的积分值");
        // 验证gift的个数
        jQuery.validator.addMethod("giftLength", function (value, element, param) {
            return value == param;
        });
        jQuery.validator.addMethod("brandGiftLength", function (value, element) {
            return value == 2 || value == 4;
        });
        form = $("#formExcellentValueData")
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                excellentValueTitle: {
                    required: true,
                },
                excellentValueSubTitle: {
                    required: true,
                },
                excellentValueMoreLink: {
                    required: true,
                },
                excellentValueBtnMoreLink: {
                    required: true,
                },
                excellentValueLength: {
                    min: 1,
                    max: 4
                },
                marketBonus: {
                    required: true,
                    bonus: true
                }
            },

            messages: {
                excellentValueTitle: {
                    required: "标题必须填写",
                },
                excellentValueSubTitle: {
                    required: "副标题必须填写",
                },
                excellentValueMoreLink: {
                    required: "查看全部链接必须填写",
                },
                excellentValueLength: {
                    min: "请添加礼品",
                    max: "最多只能添加四个商品"
                },
                marketBonus: {
                    required: "原积分必须填写",
                },
                excellentValueBtnMoreLink: {
                    required: "按钮查看全部链接必须填写",
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                if (element.name.indexOf("marketBonus") > -1) {
                    $(element).closest('td').addClass('has-error');
                } else {
                    $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
                }
            },
            unhighlight: function (element) { // revert the change done by hightlight
                if (element.name.indexOf("marketBonus") > -1) {
                    $(element).closest('td').removeClass('has-error');
                } else {
                    $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
                }
            },
            success: function (label) {
                var name = label.prev().attr("name")
                if (name && name.indexOf("marketBonus") > -1) {
                    label.closest('td').removeClass('has-error');
                } else {
                    label.closest('.form-group').removeClass('has-error');
                }
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
        form = $("#formRecommendedsData")
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                //confirmTitle: {
                //    required: true,
                //    maxlength: 20,
                //},
                confirmImgUrl: {
                    required: true
                },
                //confirmLinkUrl: {
                //    required: true
                //},
            },

            messages: {
                //confirmTitle: {
                //    required: "请输入标题"
                //},
                confirmImgUrl: {
                    required: "请上传图片"
                },
                //confirmLinkUrl: {
                //    required: "请输入跳转链接"
                //}
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });
    }
    //加载tab
    var showTab = function (type) {
        if (type == 2)//跳转2的时候会判断第一板块的数据有没有都输入完成
        {
            if (!$("#formBaseData").validate().form()) {
                return
            }
        }
        $('#tabPage' + type).addClass('active in').siblings().removeClass('active in');
    }
    ///初始化
    var init = function () {
        $('.dd-list').on("mouseover mouseout", ".dd-item", function (event) {
            if (event.type == "mouseover") {
                $(this).find('.dd-pop:not(.disabled)').show();
            } else if (event.type == "mouseout") {
                $(this).find('.dd-pop:not(.disabled)').hide();
            }
        });
        //初始化时间
        $('#timeTerm').daterangepicker({
            "ranges": {
                '今天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(1, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '昨天': [moment().add(-1, 'days').format('YYYY-MM-DD HH:mm:ss'), moment().format('YYYY-MM-DD HH:mm:ss')],
                '后7天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(7, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '后30天': [moment().format('YYYY-MM-DD HH:mm:ss'), moment().add(30, 'days').format('YYYY-MM-DD HH:mm:ss')],
                '这个月': [moment().format('YYYY-MM') + '-01 00:00:00', moment().format('YYYY-MM') + '-' + moment().daysInMonth() + " 00:00:00"],
                '下个月': [moment().add(1, 'months').format('YYYY-MM') + '-01' + " 00:00:00", moment().add(1, 'months').format('YYYY-MM') + '-' + moment().add(1, 'months').daysInMonth() + " 00:00:00"],
            },
            "autoUpdateInput": false,
            "timePicker": true,
            "timePicker24Hour": true,
            "timePickerSeconds": true,
            "locale": {
                "direction": "ltr timeBtnRight",
                "customRangeLabel": "自定义",
                "separator": "~",
                "applyLabel": "确认",
                "cancelLabel": "删除",
                "format": "YYYY-MM-DD HH:mm:ss"
            },
        });
        $('#timeTerm').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD HH:mm:ss') + '~' + picker.endDate.format('YYYY-MM-DD HH:mm:ss'));
        });

        $('#timeTerm').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
        handleEdit()
        uploadImg("headPictureImgUploadify", "divQueueForHeadPictureImgUploadify", function (resJSON, $obj) {
            $obj = $obj.parents(".fileupload-new");
            $obj.find("img").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 180, 1));
            $obj.find("input[name='headPictureImgUrl']").val(App.img_folder + "/" + resJSON.filePath);
        })
        if ($.validator) {
            $.validator.prototype.elements = function () {
                var validator = this,
                    rulesCache = {};
                return $([]).add(this.currentForm.elements)
                    .filter(":input")
                    .not(":submit, :reset, :image, [disabled]")
                    .not(this.settings.ignore)
                    .filter(function () {
                        var elementIdentification = this.id || this.name;
                        !elementIdentification && validator.settings.debug && window.console && console.error("%o has no id nor name assigned", this);
                        if (elementIdentification in rulesCache || !validator.objectLength($(this).rules()))
                            return false;
                        rulesCache[elementIdentification] = true;
                        return true;
                    });
            };
        }
        var length = ($("#brandList").find(".brandItem").length || 0);
        console.log(length, "length")
        for (var i = 0; i < length; i++) {
            uploadImg(`brandImgUploadify${i}`, `divbrandImgUploadify${i}`, function (resJSON, $obj) {
                $obj = $obj.parents(".fileupload-new");
                $obj.find("img").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 180, 1));
                $obj.find("input[name='brandImgUrl']").val(App.img_folder + "/" + resJSON.filePath);
            })
        }
        //初始化验证状态
        if (id > 0) {
            validateList = [1, 2, 3, 4]
        }
        //移动
        $(".template-box")
            .sortable({
                placeholder: "dd-placeholder",
                items: "li.dd-function",
                stop: function (event, ui) {
                    if (moveStartIndex != -1) {
                        var moveEndIndex = $(".dd-list .dd-function").index($(ui.item))
                        console.log(moveStartIndex, moveEndIndex)
                        if (moveEndIndex != -1) {
                            if (moveStartIndex == selectIndex) {
                                selectIndex = moveEndIndex
                            }
                            else if (moveStartIndex < selectIndex) {
                                if (moveEndIndex >= selectIndex) {
                                    selectIndex--
                                }
                            } else if (moveStartIndex > selectIndex) {
                                if (moveEndIndex <= selectIndex) {
                                    selectIndex++
                                }
                            }
                        }
                    }
                    console.log(selectIndex)
                },
                start: function (event, ui) {
                    moveStartIndex = $(".dd-list .dd-function").index($(ui.item));
                }
            })
            .disableSelection();
        //初始化右边的参数
        $(".dd-list .dd-function:eq(0) .dd-pop a:eq(0)").trigger("click")
    }
    //选择礼品
    var selectGift = function (code, index) {
        $("#btnConfirmGift").data("code", code);
        $("#btnConfirmGift").data("index", index);
        var pageContent = $("#tabPage2");
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: siteDomain_Gift + "GiftPop/PopList?mallId=" + Menu.mallID,
            success: function (res) {
                $("#divShowGiftList").html(res);
                $("#divShowGift").modal("show")
                App.unblockUI(pageContent);
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI(pageContent);
            }
        });
    }
    var recommendedsTemplate = "{{if(it!=null){}}"
        + "{{for(var i in it){}}"
        + " <tr>"
        + "        <td>{{=(parseInt(i)+1)}}</td>"
        + "                  <td><img style='width:60px;' src='{{= App.ImgBaseURL + App.img_folder + '/'+ App.getNewImage(it[i].imgUrl, 60, 1)}}'/><input type='hidden' value='{{=it[i].imgUrl}}'></td>"
        + "                 <td class='white-space'>{{=it[i].title}}</td>"
        + "                     <td class='white-space'>{{=it[i].link}}</td>"
        + "                     <td><a href='javascript: void(0);' target='_self' class='c-sort-row' onclick = 'config.moveUpFuncItem({{=i}},4,this)'><i class='fa fa-angle-up'></i></a><a href='javascript:void(0);' class='c-sort-row'onclick='config.moveDownFuncItem({{=i}},4,this)'><i class='fa fa-angle-down'></i></a></td>"
        + "                     <td><a href='javascript: void(0); ' class='btn default btn-xs purple' onclick = 'config.editFuncItem({{=i}},4); '><i class='icon-edit'></i>编辑</a><a href='javascript: void (0); ' class='btn default btn-xs black'  onclick = 'config.delFuncItem({{=i}},4);'><i class='icon-trash'></i>删除</a></td>"
        + "              </tr>"
        + "               {{}}}"
        + "               {{}}}";
    //选中礼品
    var doSelectGift = function () {
        var selectGift = confirmGiftOn();
        if (!selectGift) {
            return
        }
        var code = $("#btnConfirmGift").data("code")
        var index = $("#btnConfirmGift").data("index")
        var list = getCurItemList(code, index)
        //判断是否重复选择
        var isSome = list.some(function (item) {
            return item.ID == selectGift.ID
        })
        if (isSome) {
            App.showTips('不能重复选择礼品!');
            return
        }
        list.push({
            ID: selectGift.ID,
            Name: selectGift.Name,
            Bonus: selectGift.Bonus || selectGift.Bonus,
            MarketBonus: "",
            PayType: selectGift.PayType,
            PayMoney: selectGift.PayMoney
        })
        formatTable(code, list, index)
        $("#divShowGift").modal('hide')
    }
    var formatTable = function (code, list, index) {
        var obj = "";
        if (code == 1) {
            obj = "#divFuncItems_SeckillGiftList"
            $("#seckillGiftLength").val(list.length)
        }
        if (code == 2) {
            if (typeof index != "undefined") {
                obj = `#brand${index} #divFuncItems_brandGiftList`
                $(`#brand${index}GiftLength`).val(list.length)
            } else {
                console.log(list, "list")
                $("#brandList").empty()
                var doTTemplate = doT.template($("#brandTempateList").html());
                $("#brandList").append(doTTemplate({ list: list }));
                $("#brandLength").val(list.length)
                for (var i = 0; i < list.length; i++) {
                    uploadImg(`brandImgUploadify${i}`, `divbrandImgUploadify${i}`, function (resJSON, $obj) {
                        $obj = $obj.parents(".fileupload-new");
                        $obj.find("img").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 180, 1));
                        $obj.find("input[name='brandImgUrl']").val(App.img_folder + "/" + resJSON.filePath);
                    })
                }
                return
            }
        }
        if (code == 3) {
            obj = "#divFuncItems_excellentValueGiftList"
            $("#excellentValueLength").val(list.length)
        }
        if (code == 4) {
            $("#divFuncItems_FocusPhoto table tbody").empty()
            var doTTemplate = doT.template(recommendedsTemplate);
            console.log(doTTemplate(list))
            $("#divFuncItems_FocusPhoto table tbody").append(doTTemplate(list));
            $("#divFuncItems_FocusPhoto table tbody tr:first").find("td i.fa-angle-up").parents("a").attr("disabled", "disabled")//第一个的上不能点
            $("#divFuncItems_FocusPhoto table tbody tr:last").find("td i.fa-angle-down").parents("a").attr("disabled", "disabled")//最后一个的下不能点
            $("#focusPhotoLength").val(list.length)
            return
        }
        $(obj + " table tbody").empty()
        var doTTemplate = doT.template($("#giftListTemplate").html());
        $(obj + " table tbody").append(doTTemplate({ list: list, code: code, index: index }));
        $(obj + " table tbody tr:first").find("td i.fa-angle-up").parents("a").attr("disabled", "disabled")//第一个的上不能点
        $(obj + " table tbody tr:last").find("td i.fa-angle-down").parents("a").attr("disabled", "disabled")//最后一个的下不能点

    }
    //排序-上
    var moveUpFuncItem = function (index, code, obj, itemIndex) {
        if ((typeof ($(obj).attr("disabled")) == "undefined")) {
            var list = getCurItemList(code, itemIndex)
            console.log(index, code, itemIndex)
            list[index] = list.splice(parseInt(index) - 1, 1, list[parseInt(index)])[0];
            console.log(list)
            formatTable(code, list, itemIndex)
        }
    }
    //排序-下
    var moveDownFuncItem = function (index, code, obj, itemIndex) {
        if ((typeof ($(obj).attr("disabled")) == "undefined")) {
            var list = getCurItemList(code, itemIndex)
            console.log(index, code, itemIndex)
            list[index] = list.splice(parseInt(index) + 1, 1, list[parseInt(index)])[0];
            console.log(list)
            formatTable(code, list, itemIndex)
        }
    }
    //获取list
    var getCurItemList = function (code, index) {
        console.log(code, "code");
        var curList = [];
        var $obj;
        if (code == 1) {
            $obj = $("#divFuncItems_SeckillGiftList table tbody tr")
        }
        if (code == 2) {
            if (typeof index != "undefined") {
                $obj = $(`#brand${index} #divFuncItems_brandGiftList table tbody tr`)
            }
            else {
                $("#brandList").find(".brandItem").each(function (index) {
                    console.log(index, "index")
                    curList.push({
                        BrandName: $(this).find("input[name='brandName']").val(),
                        BrandPicture: $(this).find("input[name='brandImgUrl']").val(),
                        BrandLink: $(this).find("input[name='brandLink']").val(),
                        MoreLink: $(this).find("input[name='brandMoreLink']").val(),
                        Gifts: getCurItemList(code, index)
                    })
                });
                return curList
            }

        }
        if (code == 3) {
            $obj = $("#divFuncItems_excellentValueGiftList table tbody tr")
        }
        if (code == 4) {
            $("#divFuncItems_FocusPhoto table tbody tr").each(function () {
                var title = $(this).find("td:eq(2)").text()
                var link = $(this).find("td:eq(3)").text()
                var imgUrl = $(this).find("td:eq(1) input").val()
                curList.push({
                    title: title,
                    link: link,
                    imgUrl: imgUrl
                })
            })
            return curList
        }
        $obj.each(function () {
            var payType = $(this).data("paytype");
            var id = $(this).find("td:eq(0)").text()
            var name = $(this).find("td:eq(1)").text()
            var marketBonus = $(this).find("td:eq(2) input").val()||0
            var bouns = $(this).find("td:eq(3)").text()
            var payMoney = $(this).find("td:eq(4)").text()
            curList.push({
                Name: name,
                MarketBonus: marketBonus,
                Bonus: bouns,
                ID: id,
                PayType: payType,
                PayMoney: payMoney == "--" ? 0: payMoney
            })
        })
        return curList
    };
    var addBrand = function () {
        var length = ($("#brandList").find(".brandItem").length || 0);
        if (length == 3) {
            App.showTips('最多只能添加三个品牌!');
            return
        }
        var doTTemplate = doT.template($("#AddBrandTempateItem").html());
        $("#brandList").append(doTTemplate({ index: length }))
        $("#brandLength").val($("#brandList").find(".brandItem").length)
        uploadImg(`brandImgUploadify${length}`, `divbrandImgUploadify${length}`, function (resJSON) {
            $(`#brandImg${length}`).attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 180, 1));
            $(`#brandImgUrl${length}`).val(App.img_folder + "/" + resJSON.filePath);
        })
    }
    //删除品牌
    var delBrand = function (index) {
        var list = getCurItemList(2)
        list.splice(index, 1)
        formatTable(2, list)
    }
    //推荐位
    var addRecommend = function (content, index) {
        var pageContent = $(".tab-pane.fade.in.active");
        App.blockUI(pageContent, false);
        $("#confirmImg").attr("src", $("#confirmImg").attr("defaultsrc"))
        $(":input", "#divConfirmFrom")
            .not(":button", ":reset", "hidden", "submit")
            .val("")
            .removeAttr("checked")
            .removeAttr("selected");
        if (handleEdit1Validate) {
            $("#divConfirmFrom .has-error").removeClass("has-error");
            handleEdit1Validate.resetForm()
        }
        if (content) {
            $("#confirmIndex").val(index)
            $("#confirmTitle").val(content.title)
            $("#confirmImg").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(content.imgUrl, 180, 1));
            $("#confirmImgUrl").val(content.imgUrl)
            $("#confirmLinkUrl").val(content.link)
        }
        $("#divConfirm_FuncItem").modal("show");
        App.unblockUI(pageContent);
    }
    var doRecommend = function () {
        handleEdit1()
        var form = $("#divConfirmFrom")
        if (form.validate().form()) {
            var index = $("#confirmIndex").val()
            var confirmTitle = $("#confirmTitle").val()
            var confirmLinkUrl = $("#confirmLinkUrl").val()
            var confirmImg = $("#confirmImgUrl").val()
            var confirmImgUrl = App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(confirmImg, 60, 1)
            var list = getCurItemList(4)
            if (index) {
                list[index] = {
                    title: confirmTitle,
                    link: confirmLinkUrl,
                    imgUrl: confirmImg
                }
            } else {
                list.push({
                    title: confirmTitle,
                    link: confirmLinkUrl,
                    imgUrl: confirmImg
                })
            }
            formatTable(4, list)
            $("#divConfirm_FuncItem").modal('hide')
        } else {
            console.log("验证未通过")
        }
    }
    //弹出框的表单提交
    var handleEdit1Validate;
    var handleEdit1 = function () {
        var form = $("#divConfirmFrom")
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        handleEdit1Validate = form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                //confirmTitle: {
                //    required: true,
                //    maxlength: 20,
                //},
                confirmImgUrl: {
                    required: true
                },
                //confirmLinkUrl: {
                //    required: true
                //},
            },

            messages: {
                //confirmTitle: {
                //    required: "请输入标题"
                //},
                confirmImgUrl: {
                    required: "请上传图片"
                },
                //confirmLinkUrl: {
                //    required: "请输入跳转链接"
                //}
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form) {
                success.show();
                error.hide();
            }
        });

    }
    //编辑
    var editFuncItem = function (index) {
        var list = getCurItemList(4)
        if (list[index]) {
            addRecommend(list[index], index)
        }
    }
    //保存
    var save = function (status) {
        if (!validationFunction()) {
            return
        }
        var pageContent = $(".tab-pane.fade.in.active");
        var postData = $("#formBaseData").serializeObject()
        var timeArea = postData.timeTerm.split('~');
        //推荐位数据处理结束
        var paraData = {
            Name: postData.Name,
            Title: postData.Title,
            Status: status,
            TemplateCode: postData.TemplateCode,
            StartTime: timeArea[0],
            EndTime: timeArea[1],
            MallID: postData.MallID,
            ID: postData.ID,
            HeadPicture: postData.headPictureImgUrl,
            PageContent:[]
        }
        $(".dd-list .dd-function").each(function () {
            paraData.PageContent.push({
                Key: $(this).data("key"),
                Content: JSON.stringify($(this).data("content"))
            })
        })
        if (status == 1) {
            var message = "发布将用此配置方案替换当前方案，确定要发布吗？";
            if (confirm(message)) {
                $.ajax({
                    type: "POST",
                    data: paraData,
                    url: "/XTD/DoVIPDayConfigEditV3?groupID=" + App.getQueryStringByName('groupID'),
                    success: function (res) {
                        App.unblockUI(pageContent);
                        if (res.success) {
                            App.showTips('操作成功！', 2000, function () {
                                window.location.href = "/XTD/VIPDayConfig?mallID=" + $("#mallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
                            });
                        } else {
                            App.showTips(res.err);
                        }
                    },
                    error: function (res) {
                        App.unblockUI(pageContent);
                        App.showTips('操作失败，请重试！');
                    }
                });
            }
        } else {

            $.ajax({
                type: "POST",
                data: paraData,
                url: "/XTD/DoVIPDayConfigEditV3?groupID=" + App.getQueryStringByName('groupID'),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('操作成功！', 2000, function () {
                            window.location.href = "/XTD/VIPDayConfig?mallID=" + $("#mallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
                        });
                    } else {
                        App.showTips(res.err);
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                }
            });
        }


    }
    //删除
    var delFuncItem = function (index, code, itemindex) {

        var list = getCurItemList(code, itemindex)
        list.splice(index, 1)
        formatTable(code, list, itemindex)
    }
    //删除图片
    var delUploadImg = function (obj) {
        var $imgInput = $(obj).siblings("input")
        var $img = $(obj).parent().siblings(".fileupload-new").find("img")
        $imgInput.val("");
        $img.attr("src", $img.attr("defaultsrc"))
    }
    //判断是否为空字符或null
    var isNullOrEmpty=function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }
    //编辑内容
    var editFunction = function (obj) {
        if (!validationFunction()) {
            return
        }
        selectIndex = $(".dd-list .dd-function").index($(obj).closest(".dd-function"))
        var $item = $(obj).closest(".dd-function");
        var key = $item.data("key");
        var content = $item.data("content");
        $(obj).closest(".dd-function").find(".dd-cur").show()
        $(obj).closest(".dd-function").siblings(".dd-function").find(".dd-cur").hide()
        formatFunction(key, content || null)
    }
    //格式化内容内容
    var formatFunction = function (key, content) {
        var idName = "";
        switch (key) {
            case 1:
                idName ="seckillGift"
                break;
            case 2:
                idName = "superBrand"
                break;
            case 3:
                idName = "excellentValue"
                break;
            case 4:
                idName = "graphic"
                break;
            default:
                break;
        }
        if (isNullOrEmpty(idName)) {
            return;
        }
        $(".box-right").empty()
        var doTTemplate = doT.template($(`#${idName}Template`).html());
        console.log(doTTemplate)
        $(".box-right").append(doTTemplate(content));
        handleEdit()
        if (key == 4) {
            uploadImg("confirmImgUploadify", "divQueueForUploadify", function (resJSON, $obj) {
                $obj = $obj.parents(".fileupload-new");
                $obj.find("img").attr("src", App.ImgBaseURL + App.img_folder + "/" + getImage(App.img_folder + "/" + resJSON.filePath));
                $obj.find("input[name='confirmImgUrl']").val(App.img_folder + "/" + resJSON.filePath);
                var $selectObj = $(`.dd-list .dd-function:eq(${selectIndex}) img`).attr("src", App.ImgBaseURL + App.img_folder + "/" + getImage(App.img_folder + "/" + resJSON.filePath))
            })
        }
        if (key == 2 && content && content.Brands) {
            debugger
            for (var i = 0; i < content.Brands.length; i++) {
                uploadImg(`brandImgUploadify${i}`, `divbrandImgUploadify${i}`, function (resJSON, $obj) {
                    $obj = $obj.parents(".fileupload-new");
                    $obj.find("img").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 180, 1));
                    $obj.find("input[name='brandImgUrl']").val(App.img_folder + "/" + resJSON.filePath);
                })
            }
        }
    }
    //返回礼品列表字符串
    var getGiftsStr = function (list, code, index) {
        console.log(list, code, index)
        var doTTemplate = doT.template($("#giftListTemplate").html());
        return doTTemplate({ list: list, code: code, index: index })
    }
    //返回品牌列表字符串
    var getBrandStr = function (list) {
        console.log(list)
        var doTTemplate = doT.template($("#brandTempateList").html());
        return doTTemplate({ list: list })
    }
    //返回原图
    var getImage=function (path) {
        var url = path.slice(path.indexOf('/'));
        var pathArray = url.replace(/\//g, "").split('.');
        if (pathArray.length > 1) {
            return pathArray[0] +"."+ pathArray[1];
        }
        return null;
    }
    //添加模板
    var addFunction = function (obj) {
        if ($(obj).attr("disabled")) {
            return
        }
        if (!validationFunction()) {
            return
        }
        var key = $(obj).data("key")
        if (key != 4)
        {
            $(obj).attr("disabled","disabled")
        }
        var doTTemplate = doT.template($("#contentTemplate").html());
        $(".dd-list").append(doTTemplate({ key: key }))
        formatFunction(key);
        selectIndex = $(".dd-list .dd-function").index($(".dd-list .dd-function:last"))
        $(".dd-list .dd-function:last").find(".dd-cur").show()
        $(".dd-list .dd-function:not(:last)").find(".dd-cur").hide()
    }
    //删除
    var confirmDelFunction = function (obj)
    {
        var message = "确定删除该组件吗？"
        if (confirm(message))
        {
            var delIndex = $(".dd-list .dd-function").index($(obj).closest(".dd-function"))
            var length = $(".dd-list .dd-function").length;
            var newselectIndex = selectIndex;
            //刷新位置
            if (delIndex != -1) {
                $(obj).closest(".dd-function").remove()
                if (selectIndex != -1) {
                    if (delIndex == selectIndex)//删除的就是选中的
                    {
                        if (length == (selectIndex + 1)) {
                            selectIndex = -1
                            if (length == 1) {
                                $(".box-right").empty()
                            } else {
                                editFunction($(`.dd-list .dd-function:eq(${newselectIndex - 1}) .dd-pop a`)[0])
                            }
                        } else {
                            selectIndex = -1
                            editFunction($(`.dd-list .dd-function:eq(${newselectIndex}) .dd-pop a`)[0])
                        }
                    } else {
                        if (delIndex != -1) {
                            if (delIndex < selectIndex) {
                                selectIndex--
                            }
                        }
                    } 
                }
               
            }
            //判断key
            var key = $(obj).closest(".dd-function").data("key");
            $(`ul.cfg-btn-group li a[data-key='${key}']`).removeAttr("disabled")
        }
    }
    //页面点击变更，验证数据
    var validationFunction = function () {
        if (selectIndex!=-1) {
            var $selectObj = $(`.dd-list .dd-function:eq(${selectIndex})`)
            var key = $selectObj.data("key");
            var obj = null
            if (key == 1)//跳转2的时候会判断第一板块的数据有没有都输入完成
            {
                if (!$("#formSeckillGiftData").validate().form()) {
                    return false
                }
                //积分秒杀数据处理
                var seckillGiftData = $("#formSeckillGiftData").serializeObject()
                obj = {
                    Title: seckillGiftData.seckillGiftTitle,
                    SubTitle: seckillGiftData.seckillGiftSubTitle,
                    MoreLink: seckillGiftData.seckillGiftMoreLink,
                    DiscountLink: seckillGiftData.seckillGiftDiscountLink,
                    Gifts: getCurItemList(1)
                }
            }
            if (key == 2) {
                if (!$("#formSuperBrandData").validate().form()) {
                    return false
                }
                //品牌数据处理
                var superBrandData = $("#formSuperBrandData").serializeObject()
                obj = {
                    Title: superBrandData.superBrandTitle,
                    SubTitle: superBrandData.superBrandSubTitle,
                    MoreLink: superBrandData.superBrandMoreLink,
                    Brands: getCurItemList(2)
                }
                //品牌数据处理结束
            }
            if (key == 3) {
                if (!$("#formExcellentValueData").validate().form()) {
                    return false
                }
                //超值兑换处理数据
                var excellentValueData = $("#formExcellentValueData").serializeObject()
                obj = {
                    Title: excellentValueData.excellentValueTitle,
                    SubTitle: excellentValueData.excellentValueSubTitle,
                    MoreLink: excellentValueData.excellentValueMoreLink,
                    Gifts: getCurItemList(3),
                    BtnMoreLink: excellentValueData.excellentValueBtnMoreLink
                }
               //超值兑换处理数据结束
            }
            if (key == 4) {
                if (!$("#formRecommendedsData").validate().form()) {
                    return false
                }
                //单图文处理数据
                var recommendedsData = $("#formRecommendedsData").serializeObject()
                obj = {
                    Title: recommendedsData.confirmTitle,
                    Picture: recommendedsData.confirmImgUrl,
                    Link: recommendedsData.confirmLinkUrl,
                }
              //单图文处理数据
            }
            console.log(obj)
            $selectObj.data("content", obj)
        }
        return true
      
    }
    return {
        uploadImg: uploadImg,
        showTab: showTab,
        init: init,
        selectGift: selectGift,
        doSelectGift: doSelectGift,
        moveUpFuncItem: moveUpFuncItem,
        moveDownFuncItem: moveDownFuncItem,
        addBrand: addBrand,
        addRecommend: addRecommend,
        doRecommend: doRecommend,
        editFuncItem: editFuncItem,
        delBrand: delBrand,
        save: save,
        delFuncItem: delFuncItem,
        delUploadImg: delUploadImg,
        isNullOrEmpty: isNullOrEmpty,
        editFunction: editFunction,
        getGiftsStr: getGiftsStr,
        getBrandStr: getBrandStr,
        getImage: getImage,
        addFunction: addFunction,
        confirmDelFunction: confirmDelFunction
    }
}()
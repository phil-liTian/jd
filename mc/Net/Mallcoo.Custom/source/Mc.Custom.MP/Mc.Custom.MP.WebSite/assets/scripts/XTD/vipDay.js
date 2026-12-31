var config = function () {
    var validateList = [];
    //绑定上传图片
    var uploadImg = function (id, queueId,success, error) {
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
                    console.log(this,"this")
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
                headPictureImgUrl:{
                    required: true,
                }
            },

            messages: {
                Name: {
                    required: "配置名称必须填写",
                },
                Title: {
                    required:"页面标题必须填写",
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
                    giftLength:"请选择四个礼品"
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
            return value == 2 || value==4;
        });
        form = $("#formExcellentValueData")
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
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
                    max:4
                },
                marketBonus: {
                    required: true,
                    bonus: true
                }
            },

            messages: {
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
                focusPhotoLength: {
                    max: 5,
                },
            },

            messages: {
                focusPhotoLength: {
                    max: "最多只能配置五张图片",
                },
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
        if (type==2)//跳转2的时候会判断第一板块的数据有没有都输入完成
        {
            if (!$("#formBaseData").validate().form())
            {
                return 
            }
            console.log($("#formBaseData").serializeObject(), "formBaseData.serializeObject")
            validateList.push(1)
            $.unique(validateList.sort());
        }
        if (type == 3)
        {
            if (!$("#formSeckillGiftData").validate().form()) {
                return
            }
            console.log($("#formSeckillGiftData").serializeObject(), "formSeckillGiftData.serializeObject")
            validateList.push(2)
            $.unique(validateList.sort());
        }
        if (type == 4) {
            if (!$("#formSuperBrandData").validate().form()) {
                return
            }
            console.log($("#formSuperBrandData").serializeObject(), "formSuperBrandData.serializeObject")
            validateList.push(3)
            $.unique(validateList.sort());
        }
        if (type == 5) {
            if (!$("#formExcellentValueData").validate().form()) {
                return
            }
            validateList.push(4)
            $.unique(validateList.sort());
        }
        var index = $("ul.xtd-nav-tabs li").index($("ul.xtd-nav-tabs li.active"));
        if (index + 1 == type) {
            return;
        }
        $(`ul.xtd-nav-tabs li:eq(${type - 1})`).addClass('active').siblings().removeClass('active')
        $('#tab' + type).addClass('active in').siblings().removeClass('active in');
    }
    ///初始化
    var init = function () {
        $('.xtd-nav-tabs a').click(function (e) {
            e.preventDefault();
            if ($(this).parent().hasClass("active")) {
                return
            }
            var index = $('.tab-pane.fade').index($(".tab-pane.fade.in.active"))
            if (index == 0)//跳转2的时候会判断第一板块的数据有没有都输入完成
            {
                if (!$("#formBaseData").validate().form()) {
                    return
                }
                console.log($("#formBaseData").serializeObject(), "formBaseData.serializeObject")
                validateList.push(1)
                $.unique(validateList.sort());
            }
            if (index == 1) {
                if (!$("#formSeckillGiftData").validate().form()) {
                    return
                }
                console.log($("#formSeckillGiftData").serializeObject(), "formSeckillGiftData.serializeObject")
                validateList.push(2)
                $.unique(validateList.sort());
            }
            if (index == 2) {
                if (!$("#formSuperBrandData").validate().form()) {
                    return
                }
                console.log($("#formSuperBrandData").serializeObject(), "formSuperBrandData.serializeObject")
                validateList.push(3)
                $.unique(validateList.sort());
            }
            if (index == 3) {
                if (!$("#formExcellentValueData").validate().form()) {
                    return
                }
                validateList.push(4)
                $.unique(validateList.sort());
            }
            $(this).tab('show');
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
        uploadImg("confirmImgUploadify", "divQueueForUploadify", function (resJSON, $obj) {
            $obj = $obj.parents(".fileupload-new");
            $obj.find("img").attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 180, 1));
            $obj.find("input[name='confirmImgUrl']").val(App.img_folder + "/" + resJSON.filePath);
        })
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
        if (id > 0)
        {
            validateList=[1,2,3,4]
        }
    }
    //选择礼品
    var selectGift = function (code,index)
    {
        $("#btnConfirmGift").data("code", code);
        $("#btnConfirmGift").data("index", index);
        var pageContent = $(".tab-pane.fade.in.active");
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
    var mcgiftContentTemplate = "{{if(it!=null){}}"
        + "{{for(var i in it.list){}}"
        + " <tr>"

        + "        <td>{{=it.list[i].id}}</td>"
        + "                 <td>{{=it.list[i].name}}</td>"
        + "                     <td><input type='Number' name='{{='marketBonus'}}' value='{{=it.list[i].marketBonus}}' class='form-control input-small' id='marketBonus{{=it.code}}{{=i}}{{=(it.index?it.index:'')}}'></td>"
        + "                     <td>{{=it.list[i].bonus}}</td>"
        + "                     <td><a href='javascript: void(0);' target='_self' class='c-sort-row' onclick = 'config.moveUpFuncItem({{=i}},{{=it.code}},this,{{=it.index}})'><i class='fa fa-angle-up'></i></a><a href='javascript:void(0);' class='c-sort-row'onclick='config.moveDownFuncItem({{=i}},{{=it.code}},this,{{=it.index}})'><i class='fa fa-angle-down'></i></a></td>"
        + "                     <td><a href='javascript:void(0); ' class='btn default btn-xs black'  onclick = 'config.delFuncItem({{=i}},{{=it.code}},{{=it.index}});'><i class='icon-trash'></i>删除</a></td>"
        + "              </tr>"
        + "               {{}}}"
        + "               {{}}}";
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
            return item.id == selectGift.ID
        })
        if (isSome) {
            App.showTips('不能重复选择礼品!');
            return
        }
        list.push({
            id: selectGift.ID,
            name: selectGift.Name,
            bonus: selectGift.Bonus || selectGift.Bonus,
            marketBonus: "",
        })
        formatTable(code, list,index)
        $("#divShowGift").modal('hide')
    }
    var formatTable = function (code, list, index) {
        var obj = "";
        if (code == 1) {
            obj = "#divFuncItems_SeckillGiftList"
            $("#seckillGiftLength").val(list.length)
        }
        if (code == 2)
        {
            if (typeof index != "undefined") {
                obj = `#brand${index} #divFuncItems_brandGiftList`
                $(`#brand${index}GiftLength`).val(list.length)
            } else
            {
                console.log(list, "list")
                $("#brandList").empty()
                var doTTemplate = doT.template($("#brandTempateList").html());
                $("#brandList").append(doTTemplate({ data: list }));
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
        if (code==3) {
            obj = "#divFuncItems_excellentValueGiftList"
            $("#excellentValueLength").val(list.length)
        }
        if (code==4) {
            $("#divFuncItems_FocusPhoto table tbody").empty()
            var doTTemplate = doT.template(recommendedsTemplate);
            console.log(doTTemplate(list))
            $("#divFuncItems_FocusPhoto table tbody").append(doTTemplate(list));
            $("#divFuncItems_FocusPhoto table tbody tr:first").find("td i.fa-angle-up").parents("a").attr("disabled", "disabled")//第一个的上不能点
            $("#divFuncItems_FocusPhoto table tbody tr:last").find("td i.fa-angle-down").parents("a").attr("disabled", "disabled")//最后一个的下不能点
            $("#focusPhotoLength").val(list.length)
            return
        }
        $(obj+" table tbody").empty()
        var doTTemplate = doT.template(mcgiftContentTemplate);
        $(obj +" table tbody").append(doTTemplate({ list: list, code: code, index: index }));
        $(obj +" table tbody tr:first").find("td i.fa-angle-up").parents("a").attr("disabled", "disabled")//第一个的上不能点
        $(obj +" table tbody tr:last").find("td i.fa-angle-down").parents("a").attr("disabled", "disabled")//最后一个的下不能点
        
    }
    //排序-上
    var moveUpFuncItem = function (index, code, obj, itemIndex) {
        if ((typeof ($(obj).attr("disabled")) == "undefined")) {
            var list = getCurItemList(code, itemIndex)
            list[index] = list.splice(index - 1, 1, list[index])[0];
            formatTable(code, list, itemIndex)
        }
    }
    //排序-下
    var moveDownFuncItem = function (index, code, obj,itemIndex) {
        if ((typeof ($(obj).attr("disabled")) == "undefined")) {
            var list = getCurItemList(code,itemIndex)
            list[index] = list.splice(index + 1, 1, list[index])[0];
            formatTable(code, list, itemIndex)
        }
    }
    //获取list
    var getCurItemList = function (code,index) {
        console.log(code, "code");
        var curList = [];
        var $obj;
        if (code==1)
        {
            $obj = $("#divFuncItems_SeckillGiftList table tbody tr")
        }
        if (code == 2)
        {
            if (typeof index != "undefined") {
                $obj = $(`#brand${index} #divFuncItems_brandGiftList table tbody tr`)
            }
            else
            {
                $("#brandList").find(".brandItem").each(function (index) {
                    console.log(index,"index")
                    curList.push({
                        brandName: $(this).find("input[name='brandName']").val(),
                        brandImgUrl: $(this).find("input[name='brandImgUrl']").val(),
                        brandLink: $(this).find("input[name='brandLink']").val(),
                        brandMoreLink: $(this).find("input[name='brandMoreLink']").val(),
                        gifts: getCurItemList(code, index)
                    })
                });
                return curList
            }
          
        }
        if (code == 3) {
            $obj = $("#divFuncItems_excellentValueGiftList table tbody tr")
        }
        if (code==4) {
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
            var id = $(this).find("td:eq(0)").text()
            var name = $(this).find("td:eq(1)").text()
            var marketBonus = $(this).find("td:eq(2) input").val()
            var bouns = $(this).find("td:eq(3)").text()
            curList.push({
                name: name,
                marketBonus: marketBonus,
                bonus: bouns,
                id: id,
            })
        })
        return curList
    };
    var addBrand = function () {
        var length = ($("#brandList").find(".brandItem").length || 0);
        if (length==3)
        {
            App.showTips('最多只能添加三个品牌!');
            return
        }
        var doTTemplate = doT.template($("#brandTempateList").html());
        $("#brandList").append(doTTemplate({ index: length }))
        $("#brandLength").val($("#brandList").find(".brandItem").length)
        uploadImg(`brandImgUploadify${length}`, `divbrandImgUploadify${length}`, function (resJSON) {
            $(`#brandImg${length}`).attr("src", App.ImgBaseURL + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 180, 1));
            $(`#brandImgUrl${length}`).val(App.img_folder + "/" + resJSON.filePath);
        })
    }
    //删除品牌
    var delBrand = function (index)
    {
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
        if (!validateList || validateList.indexOf(1)<0)
        {
            App.showTips("请填写页面设置模块");
            return
        }
        if (!validateList || validateList.indexOf(2) < 0) {
            App.showTips("请填写积分秒杀模块");
            return
        }
        if (!validateList || validateList.indexOf(3) < 0) {
            App.showTips("请填写超级品牌日模块");
            return
        }
        if (!validateList || validateList.indexOf(4) < 0) {
            App.showTips("请填写超值兑换模块");
            return
        }
        var pageContent = $(".tab-pane.fade.in.active");
        var postData = $("#formBaseData").serializeObject()
        var timeArea = postData.timeTerm.split('~');
        //积分秒杀数据处理
        var seckillGiftData = $("#formSeckillGiftData").serializeObject()
        var seckillGift = {
            SubTitle: seckillGiftData.seckillGiftSubTitle,
            MoreLink: seckillGiftData.seckillGiftMoreLink,
            DiscountLink: seckillGiftData.seckillGiftDiscountLink,
            Gifts:[]
        }
        var giftsList = getCurItemList(1)
        giftsList.forEach(function (item) {
            seckillGift.Gifts.push({
                ID: item.id,
                MarketBonus: item.marketBonus
            });
        });
        //积分秒杀结束
        //品牌数据处理
        var superBrandData = $("#formSuperBrandData").serializeObject()
        var superBrand = {
            SubTitle: superBrandData.superBrandSubTitle,
            MoreLink: superBrandData.superBrandMoreLink,
            Brands:[]
        }
        var brandList = getCurItemList(2)
        brandList.forEach(function (item) {
            var brand = {
                BrandPicture: item.brandImgUrl,
                BrandLink: item.brandLink,
                Gifts:[],
                MoreLink:item.brandMoreLink,
                BrandName: item.brandName
            }
            if (item.gifts)
            {
                item.gifts.forEach(function (subItem) {
                    brand.Gifts.push({
                        ID: subItem.id,
                        MarketBonus: subItem.marketBonus
                    });
                });
            }
            superBrand.Brands.push(brand);
        });
        //品牌数据处理结束

        //超值兑换处理数据
        var excellentValueData = $("#formExcellentValueData").serializeObject()
        var excellentValue = {
            SubTitle: excellentValueData.excellentValueSubTitle,
            MoreLink: excellentValueData.excellentValueMoreLink,
            Gifts: [],
            BtnMoreLink: excellentValueData.excellentValueBtnMoreLink
        }
        var excellentValueGiftsList = getCurItemList(3)
        excellentValueGiftsList.forEach(function (item) {
            excellentValue.Gifts.push({
                ID: item.id,
                MarketBonus: item.marketBonus
            });
        });
        //超值兑换处理数据结束

        //推荐位数据处理
        if (!$("#formRecommendedsData").validate().form()) {
            return
        }
        var recommendedsData = getCurItemList(4)
        var recommendeds = [];
        recommendedsData.forEach(function (item) {
            recommendeds.push({
                Title: item.title,
                Picture: item.imgUrl,
                Link: item.link
            });
        });
        //推荐位数据处理结束
        var paraData = {
            Name: postData.Name,
            Title: postData.Title,
            Status: status,
            TemplateCode: postData.TemplateCode,
            StartTime: timeArea[0],
            EndTime: timeArea[1],
            SeckillGift: seckillGift,
            SuperBrand: superBrand,
            ExcellentValue: excellentValue,
            MallID: postData.MallID,
            Recommendeds: recommendeds,
            ID: postData.ID,
            HeadPicture: postData.headPictureImgUrl
        }

        console.log(paraData,"paraData")
        if (status == 1) {
            var message = "发布将用此配置方案替换当前方案，确定要发布吗？";
            if (confirm(message)) {
                $.ajax({
                    type: "POST",
                    data: paraData,
                    url: "/XTD/DoVIPDayConfigEdit?groupID=" + App.getQueryStringByName('groupID'),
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
                url: "/XTD/DoVIPDayConfigEdit?groupID=" + App.getQueryStringByName('groupID'),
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
    var delFuncItem = function (index,code,itemindex) {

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
    return{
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
        delUploadImg: delUploadImg
    }
}()
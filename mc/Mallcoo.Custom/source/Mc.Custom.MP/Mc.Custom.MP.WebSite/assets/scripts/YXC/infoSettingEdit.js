
var edit = function () {
    var optionsitem;//存储设置参数选项的obj
    var init = function ()
    {
        //图片 初始化
        App.uploadifive("ListLogoUploadify", "上传", 56, 25, "divQueueForUploadifyListImg", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    if (resJSON.fileSize / (1024 * 1024) > 4) {
                        window.alert("请上传小于4M的图片");
                        return false;
                    }
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        //if (pw != 690 || ph != 360) { App.showTips("请上传690PX*360PX的图片"); return false; }
                        $("#Image_img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Image").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //时间初始化
        dateTimeInit()
        //确认日期选项
        $("#btnSaveDatepickerOptions").click(function () {

            if (optionsitem != null) {
                $(optionsitem).parent("td").find("span").data("isdefault", $('#isDateDefault').is(':checked'));
                $(optionsitem).parent("td").find("span").data("defaultvalue", $("#txtDatepickerDefault").val());
                optionsitem = null;
                $("#divDatepickerOptions").modal("hide");
            } else {
                App.showTips("字段内容设置失败");
            }
        });
        $("#btnSaveDropdownOptions").click(function () {
            if (optionsitem != null) {
                $(optionsitem).parent("td").find("span").data("isdefault", $('#isDropDefault').is(':checked'));
                $(optionsitem).parent("td").find("span").data("defaultvalue", $("#txtDropDefault").val());
                $(optionsitem).parent("td").find("span").data("original-title", $("#dropdownOptions").val());
                $(optionsitem).parent("td").find("span").html($("#dropdownOptions").val())
                optionsitem = null;
                $("#divDropdownOptions").modal("hide");
            } else {
                App.showTips("字段内容设置失败");
            }

        })
        //初始化开关
        $('.inputSwitch').bootstrapSwitch({
            onText: '<i class="fa fa-check"></i>',

            offText: '<i class="fa fa-remove"></i>',
            handleWidth: '20',
            //切换事件
            onSwitchChange: function (event, state) {
                if ($(event.currentTarget).attr("name") == "IsAddTag")
                {
                    var isAddTag = $(event.currentTarget).is(':checked')
                    if (isAddTag) {
                        $("#divMemberTagIDList").show()
                        $("#divCRMTagIDList").show()
                    } else {
                        $("#divMemberTagIDList").hide()
                        $("#divCRMTagIDList").hide()
                    }
                }
            }
        });
        //联动单选按钮的值
        $("#dropdownOptions").blur(function () {
            var str = $("#dropdownOptions").val()
            var options = [{ id: "", text: "请选择" }]
            if (str) {
                var optionList = str.split(',');
                optionList.forEach(function (item, index) {
                    if (!item)
                    {
                        return
                    }
                    var itemList = item.split(':');
                    if (itemList && itemList.length > 1) {
                        options.push({
                            id: itemList[0],
                            text: itemList[1],
                        })
                    }
                    else if (itemList) {
                        options.push({
                            id: index,
                            text: itemList[0],
                        })
                    }

                })
            }
            var value = $('#txtDropDefault').val()
            $('#txtDropDefault').empty()
            $('#txtDropDefault').select2('destroy').empty();
            $.each(options, function () {
                if (value == this.id)
                {
                    $('#txtDropDefault').append('<option value="' + this.id + '" selected>' + this.text + '</option>');
                } else{

                    $('#txtDropDefault').append('<option value="' + this.id + '">' + this.text + '</option>');
                }
            });
            $('#txtDropDefault').select2()
        })

        //保存数据
        $("#btnSave").click(function () {
            var pageContent = $("#editform");
            if (!pageContent.validate().form()) {
                return
            }
            var postData = $("#editform").serializeObject()
            postData.IsAddTag = postData.IsAddTag == "on"
            if (!postData.IsAddTag) {
                postData.MemberTagID = ""
                postData.CRMTagID = ""
            }
            if (postData.IsAddTag) {
                if (isNullOrEmpty(postData.MemberTagID) || isNullOrEmpty(postData.CRMTagID)) {
                    App.showTips('请配置相应标签!');
                    return;
                }
            }
            if (isNullOrEmpty(postData.Image)) {
                App.showTips('请上传头图!');
                return;
            }

            postData.InfoFieldsSetting = getFieldList()
            var isTip = false
            $(postData.InfoFieldsSetting).each(function (index, item) {
                var isSome = postData.InfoFieldsSetting.some(function (subItem, subIndex) {
                    return item.Name == subItem.Name && index != subIndex
                })
                if (isSome)
                {
                    App.showTips(`存在相同的字段名称：${item.NameDes}`);
                    isTip = true
                    return;
                }
                //if (item.Name =="PetHeadImg"&&index!==0) {
                //    App.showTips("宠物头像必须放在第一个");
                //    isTip = true
                //    return;
                //}
                //if (item.Name == "ChildHeadImg" && index !== 0) {
                //    App.showTips("子女头像必须放在第一个");
                //    isTip = true
                //    return;
                //}
                item.IsMust = item.IsMust == 1
                item.IsModify = item.IsModify==1
            })
            if (isTip) {
                return
            }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/YXC/doAncillaryInfoSettingEdit?groupID=" + App.getQueryStringByName('groupID'),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips('操作成功！', 2000, function () {
                            window.location.href = "/YXC/AncillaryInfoList?mallID=" + $("#MallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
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
        })

        $("#MemberTagName").focus(function ()
        {
            selectShop()
        });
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
        handleEdit()
    }

    //判断是否为空字符或null
    var isNullOrEmpty = function (value) {

        if (value == null || String.prototype.trim.call(value) === "") {
            return true;
        }
        else {
            return false;
        }
    }
    //时间初始化
    var dateTimeInit = function () {
        //初始化时间
        $('.date-picker').daterangepicker({
            "showDropdowns": true,
            "singleDatePicker": true,
            "autoUpdateInput": false,
            "locale": {
                "format": "YYYY-MM-DD"
            },
        });
        $('.date-picker').on('apply.daterangepicker', function (ev, picker) {
            $(this).val(picker.startDate.format('YYYY-MM-DD'));
        });

        $('.date-picker').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });
    }
    var addField = function () {
        var doTTemplate = doT.template($("#addField").html());
        var trLength = $("#FieldList").find("tr").length || 0
        $("#FieldList").append(doTTemplate(trLength));
        $(`#FieldList tr:eq(${trLength}) .select2me`).select2();
        $("#FieldList tr:first td:eq(10)").find("a[name='SortUp']").attr("disabled", "disabled");
        $("#FieldList tr:not(:first)").find("td:eq(10) a[name='SortUp']").removeAttr("disabled");
        $("#FieldList tr:last td:eq(10)").find("a[name='SortDown']").attr("disabled", "disabled");
        $("#FieldList tr:not(:last)").find("td:eq(10) a[name='SortDown']").removeAttr("disabled");
    }
    var changeFieldName = function (obj) {
        var dtr = $(obj).parents("tr");
        var value = $(obj).val()
        if (value) {
            setting.forEach(function (item) {
                if (item.Name == value) {
                    dtr.find("td:eq(2) input").val(item.ShowName);
                    dtr.find("td:eq(3) select").val(item.Type||"").trigger('change');
                    dtr.find("td:eq(4) span").data("isdefault", item.isdefault).data("defaultvalue", item.DefaultValue).data("ispre", item.Options ? "True" : "false").html(item.Options);
                    if (item.Type > 0) {
                        dtr.find("td:eq(3) select").attr("readonly", "readonly")
                    } else {
                        dtr.find("td:eq(3) select").removeAttr("readonly")
                    }
                    dtr.find("td:eq(9) input").val(item.PlaceHolder)
                }
            });
        } else
        {
            dtr.find("td:eq(2) input").val("");
            dtr.find("td:eq(3) select").val(0).trigger('change');
            dtr.find("td:eq(3) select").removeAttr("readonly");
            dtr.find("td:eq(9) input").val("");
        }
    }
    var changeFieldType = function (obj) {
        var key = $(obj).val();
        var nexttd = $(obj).parents("td").next();
        $(nexttd).find("a").remove();
        switch (key) {
            case "0":
                $(nexttd).find("a").remove();
                break;
            case "1"://文本
                $(nexttd).find("a").remove();
                break;
            case "5": //单选
                $(nexttd).find("a").remove();
                $(nexttd).prepend("<a href='javascript: void(0);' onclick='edit.changeDropdownOptions(this)'><i class='icon-edit'></i></a>");
                break;
            case "10": //日期
                $(nexttd).find("a").remove();
                $(nexttd).prepend("<a href='javascript: void(0);' onclick='edit.changeDateOptions(this)'><i class='icon-edit'></i></a>");
                $(nexttd).find("span").html("--").show();
                break;
            case "15": //图片
                $(nexttd).find("a").remove();
                break;
            case "20": //数字
                $(nexttd).find("a").remove();
                break;
            default:
        }
    }
    //获取列表
    var getFieldList = function ()
    {
        var infoFieldsSetting=[]
        $("#FieldList tr").each(function (index) {
            infoFieldsSetting.push({
                Type: $(this).find("td:eq(3) select").val(),
                Name: $(this).find("td:eq(1) select").val(),
                NameDes: $(this).find("td:eq(1) select option:selected").text(),
                ShowName: $(this).find("td:eq(2) input").val(),
                PlaceHolder: $(this).find("td:eq(9) input").val(),
                IsModify: $(this).find("td:eq(6) select").val(),
                IsMust: $(this).find("td:eq(5) select").val(),
                Options: $(this).find("td:eq(4) span").html(),
                IsDefaultValue: $(this).find("td:eq(4) span").data("isdefault") || false,
                DefaultValue: $(this).find("td:eq(4) span").data("defaultvalue")||'',
                MinLength: $(this).find("td:eq(7) input").val(),
                MaxLength: $(this).find("td:eq(8) input").val()
            });
        })
        return infoFieldsSetting
    }
    var formatField = function (list) {
        console.log(list,"list")
        var doTTemplate = doT.template($("#formatField").html());
        $("#FieldList").empty()
        $("#FieldList").html(doTTemplate({ array: list }));
        $(`#FieldList .select2me`).each(function () {
            console.log($(this).attr("readonly"))
            var isReadonly = typeof ($(this).attr("readonly")) != "undefined"
            $(this).select2()
            if (isReadonly) {
                $(this).select2("disable", isReadonly)
            }
        });
        $("#FieldList tr:first td:eq(10)").find("a[name='SortUp']").attr("disabled","disabled");
        $("#FieldList tr:last td:eq(10)").find("a[name='SortDown']").attr("disabled","disabled");
    }
    var sortItemUp = function (obj) {
        var dtr = $(obj).parents("tr");
        var trs = $(obj).closest("tbody").children();
        var index = trs.index($(dtr));
        if ((typeof ($(obj).attr("disabled")) == "undefined")) {
            var list = getFieldList()
            list[index] = list.splice(index - 1, 1, list[index])[0];
            formatField(list)
        }
    }
    var sortItemDown = function (obj) {
        var dtr = $(obj).parents("tr");
        var trs = $(obj).closest("tbody").children();
        var index = trs.index($(dtr));
        if ((typeof ($(obj).attr("disabled")) == "undefined")) {
            var list = getFieldList()
            list[index] = list.splice(index + 1, 1, list[index])[0];
            formatField(list)
        }
    }
    //时间弹框
    var changeDateOptions = function (obj) {
        var span = $(obj).parent("td").find("span");
        var isdefault = $(span).data("isdefault")
        var defaultvalue = $(span).data("defaultvalue")
        if (isdefault == undefined)
        {
            isdefault = false
        }
        if (isdefault != $("#divDatepickerOptions #isDefault").is(':checked')) {
            $('#divDatepickerOptions #isDefault').bootstrapSwitch('toggleState');
        }
        $("#divDatepickerOptions #txtDatepickerDefault").val(defaultvalue || '');
        optionsitem = obj
        $("#divDatepickerOptions").modal("show");
    }
    //单选按钮弹框
    var changeDropdownOptions = function (obj) {
        var span = $(obj).parent("td").find("span");
        var isdefault = $(span).data("isdefault")
        var defaultvalue = $(span).data("defaultvalue")
        var options = $(span).html()
        var ispre = $(span).data("ispre")
        $("#divDropdownOptions #dropdownOptions").val(options).trigger('blur')
        if (ispre && ispre.toLowerCase()=="true") {
            $("#divDropdownOptions #IsDropdownOptions").hide()
        } else {
            $("#divDropdownOptions #IsDropdownOptions").show()
        }
        if (isdefault == undefined) {
            isdefault = false
        }
        if (isdefault != $("#divDropdownOptions #isDropDefault").is(':checked')) {
            $('#divDropdownOptions #isDropDefault').bootstrapSwitch('toggleState');
        }
        $("#divDropdownOptions #txtDropDefault").val(defaultvalue || '').trigger('change');
        optionsitem = obj
        $("#divDropdownOptions").modal("show");
    }
    //删除
    var delItem = function (obj) {
        var dtr = $(obj).parents("tr");
        var trs = $(obj).closest("tbody").children();
        var index = trs.index($(dtr));
        var list = getFieldList()
        list.splice(index, 1)
        formatField(list)
    }
    var handleEdit = function () {
        var form = $("#editform")
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        handleEdit1Validate = form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                Title: {
                    required: true
                },
                MainTitle: {
                    required: true
                },
                SubTitle: {
                    required: true
                },
                MemberTagID: {
                    MemberTagID: true
                },
                CRMTagID: {
                    CRMTagID: true
                },
                Image: {
                    required: true
                },
                FieldName: {
                    required: true
                },
                FieldDesc: {
                    required: true
                },
                FieldType: {
                    required: true
                },
                IsMust: {
                    required: true
                },
                IsModify: {
                    required: true
                },
                MaxLength: {
                    digits: true,
                    range:[0,200],
                },
                MinLength: {
                    digits: true,
                    range: [0, 200]
                }
            },
            messages: {
                Title: {
                    required: "页面标题必须填写"
                },
                MainTitle: {
                    required: "主标题必须填写"
                },
                SubTitle: {
                    required: "副标题必须填写"
                },
                Image: {
                    required: "请上传头图"
                },
                FieldName: {
                    required: "请选择字段名称"
                },
                FieldDesc: {
                    required: "请填写前端显示名称"
                },
                FieldType:{
                    required:"请选择输入类型"
                },
                IsMust: {
                    required: "请选择是否必填"
                },
                IsModify: {
                    required: "请选择是否可修改"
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
        // 判断浮点数value是否大于0
        jQuery.validator.addMethod("MemberTagID", function (value, element) {
            var isAddTag = $("#IsAddTag").is(':checked')
            if (isAddTag) {
                return value
            } else {
                return true
            }
        }, "请选择标签");
        // 判断浮点数value是否大于0
        jQuery.validator.addMethod("CRMTagID", function (value, element) {
            var isAddTag = $("#IsAddTag").is(':checked')
            if (isAddTag) {
                return value
            } else {
                return true
            }
        }, "请输入标签");
    }
    var selectShop = function () {
        var MemberTagID = $("#MemberTagID").val();
        seller_shopIdList = [];
        if (MemberTagID) {
            seller_shopIdList.push(MemberTagID)
        }
        App.blockUI($("#editform"), false);
        $.ajax({
            type: "Get",
            xhrFields: { withCredentials: true },
            url: "/XTD/SelectMemberTagView?mallID=" + Tools.GetParam("mallid"),
            success: function (res) {
                $("#seller_Content").html(res);
                App.unblockUI($("#editform"));
                //
                $('#seller_Modal').modal('show');
            },
            error: function (res) {
                App.showTips('加载数据失败!');
                App.unblockUI($("#editform"));
            }
        });
    };
    var addTag = function (shops, sids) {
        $(shops).each(function (index, item) {
            $("#MemberTagName").val(item.Name);
            $("#MemberTagID").val(item.ID);
        })
    };
    var delPhoto = function (d) {
        $("#" + d + "_img").attr("src", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg").attr("srcvalue", App.ImgBaseURL + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg");
        $("#" + d).val("");
    };
    var ConfirmClose = function () {
        location.href = Menu.siteUrl + "YXC/AncillaryInfoList?mallID=" + $("#MallID").val() + "&groupID=" + App.getQueryStringByName('groupID');
    };
    return {
        init:init,
        addField: addField,
        changeFieldName: changeFieldName,
        changeFieldType: changeFieldType,
        getFieldList: getFieldList,
        formatField: formatField,
        sortItemUp: sortItemUp,
        sortItemDown: sortItemDown,
        changeDateOptions: changeDateOptions,
        changeDropdownOptions: changeDropdownOptions,
        delItem: delItem,
        addTag: addTag,
        delPhoto: delPhoto,
        ConfirmClose: ConfirmClose,
    }
}();
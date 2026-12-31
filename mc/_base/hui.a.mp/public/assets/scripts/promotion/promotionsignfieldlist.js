var type = $("#type").val();
var List = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 10,
            jsFunc: "List.getList",
            MallID: $("#mallID").val(),
            Desc: $("#sDesc").val(),
            status: $('#sStatus').val(),
            fieldSource: $("#mallID").val() >0 ? 2 : 1,
            sf: sortField,
            sd: sortDirection,
        };
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json; charset=UTF-8",
            async: false,
            url: "/api/hui/Promotion/PromotionSignFieldListView",
            success: function (res) {
                App.unblockUI(pageContent);
                
                // 使用新的渲染函数处理响应数据
                if (typeof renderPromotionSignFieldListTable === 'function') {
                    renderPromotionSignFieldListTable(res);
                } else {
                    // 兼容旧格式，直接显示HTML
                    if (res != null && res != "") {
                        $("#divList").html(res);
                    } else {
                        $("#divList").html("暂无数据");
                    }
                }
                fixedTableColumn();
                $(".tooltips").tooltip({ html: true, container: $('body') });
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var form = $("#formEdit");
    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span',
            errorClass: 'help-block',
            focusInvalid: true,
            ignore: '',
            rules: {
                Desc: {
                    required: true,
                },
                MinLength: {
                    validLength3:true,
                    validLength2: true,
                    validLength: true,
                },
                MaxLength: {
                    validLength3: true,
                    validLength2: true,
                    validLength: true,
                },

                Rank: {
                    digits: true,
                }
            },
            messages: {
                Desc: {
                    required: "请输入字段名称",
                },
                Rank: {
                    digits: "请输入正整数",
                }
            },
            groups: {
                checkLength: "MinLength MaxLength"
            },
            errorPlacement: function (error, element) {
                if (element.attr("name") == "MinLength" || element.attr("name") == "MaxLength")
                    error.insertAfter("#minLength");
                else
                    error.insertAfter(element);
            },
            invalidHandler: function (event, validator) { //display error alert on form submit
                success.hide();
                error.show();
            },
            highlight: function (element) {
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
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

        $("#btnSearch").click(function () {
            getList();
        });

        $("#btnPostSave").click(function () {
            save();
        });
        //上传图片
        App.uploadifive("iconUploadify", "上传", 56, 25, "divQueueForUploadifyIcon", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if ((pw != 32) || ph > 32) {
                            App.showTips('请上传32像素*32像素的图片');
                            return;
                        }
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1);
                        $("#imgIcon").attr("src", src);
                        $("#icon").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        ////删除图标
        //$("#btnRemoveIcon").click(function () {
        //    $("#imgIcon").attr("src", App.ImgBaseURL + "/" + App.DefaultSrc).attr("defaultsrc", App.ImgBaseURL + "/" + App.DefaultSrc);
        //    $("#icon").val("");
        //});
        //添加选项
        $("#btnFieldOption").click(function () {
            var option = $.trim($("#fieldOption").val());
            if (option != "") {
                var succ = true;
                $("#fieldOptionList li").each(function () {
                    var ov = $(this).find("span").text();
                    if (ov == option) {
                        App.showTips('选项已存在');
                        succ = false;
                        return;
                    }
                });
                if (succ) {
                    $("#fieldOptionList").append(addOptionItem([{ ID: 0, Name: option }]));
                    $("#fieldOption").val("");
                    $("#fieldOption").focus();
                }
            }
        });
        //删除选项
        $("#fieldOptionList").delegate("button", "click", function () {
            $(this).parent(0).remove();
        });
        //类型change
        $('#type').change(function () {
            type = $(this).val();
            typeChangeDisplay(0);
        })
        // 字数限制
        jQuery.validator.addMethod("validLength", function (value, element) {
            var min = $.trim($("#minLength").val());
            var max = $.trim($("#maxLength").val());
            if (min == "" || max == "")
                return false;
            if (isNaN(min) || isNaN(max))
                return false;
            var minInt = parseInt(min);
            var maxInt = parseInt(max);
            if (minInt < 0 || maxInt < 0)
                return false;
            if (minInt > maxInt)
                return false;
            if (minInt == maxInt && minInt != 0)
                return false;
            return true;
        }, "最大值必须大于最小值");//"请正确填写字数限制");


        // 字数限制
        jQuery.validator.addMethod("validLength2", function (value, element) {
            if(type!=9)
            {
                return true;
            }
            var min = $.trim($("#minLength").val());
            var max = $.trim($("#maxLength").val());
           
            var minInt = parseInt(min);
            var maxInt = parseInt(max);
            if (minInt > 17 || minInt<=0 )
            {
                return false;
            }
            if (maxInt > 17 || maxInt<=0)
            {
                return false;
            }
            return true;
        }, "数字类字段的位数只能在1-17之间");


        // 字数限制
        jQuery.validator.addMethod("validLength3", function (value, element) {
            if (type != 9) {
                return true;
            }
            var min = $.trim($("#minLength").val());
            var max = $.trim($("#maxLength").val());

            var minInt = parseInt(min);
            var maxInt = parseInt(max);
            if (minInt > maxInt) {
                return false;
            }
           
            return true;
        }, "最大值不能小于最小值");

        //验证选项
        jQuery.validator.addMethod("validOptionItem", function (value, element) {
            return (type == 7 || type == 5 || type == 4 || type == 14) && $("#fieldOptionList li").length > 0;
        }, "请添加选项");
        $('#fieldOption').keypress(function (e) {
            if (e.which == 13) {
                //getList();
                return false;
            }
        });
        $("#desc").blur(function () {
            var remark = (type == 1 || type == 9 || type == 10) ? "请输入" : "请选择";
            $("#placeHolder").attr("placeholder", remark + $(this).val());
        });
    }

    //执行修改状态操作
    var changeStatus = function (id, status, desc) {

        if (status == 0)
            if (!confirm("确认要禁用“" + desc + "”字段吗？禁用后，使用报名填写信息功能时将无法添加此字段！"))
                return false;
        var rqData = {
            id: id,
            status: status
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/api/hui/Promotion/PromotionSignFieldChangeStatus",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.m === 1) {
                        getList();
                    }
                    else {
                        App.showTips(res.err);
                    }
                }
            },
            error: function (res) {
                App.showTips('状态修改失败，请重试!');
            }
        });

    }
    //编辑弹出
    var edit = function (id) {
        type = "1";
        $('#id').val(id);
        $('#divEdit').modal("show");
        form[0].reset();
        $("#formEdit").find(".form-group").removeClass("has-error");
        $("#formEdit .help-block").hide();
        //$('#desc').removeAttr("disabled");
        $('#type').removeAttr("disabled");
        $("#fieldOptionList").html("");
        //$("#imgIcon").attr("src", $("#imgIcon").attr("defaultsrc"));
        $("#icon").val($("#icon").attr("defaultvalue"));
        $("#isChecked").closest("span").removeClass("checked");
        $("#isChecked").attr("checked", "");
        editInitData(id);
        if (id == 0)
            typeChangeDisplay(id);
    }
    //编辑加载数据
    var editInitData = function (id) {
        if (id == 0)
            return;
        $.ajax({
            url: "/api/hui/Promotion/PromotionSignFieldGetData",
            type: "GET",
            data: { id: id },
            success: function (res) {
                if (res.d.data != null) {
                    type = res.d.data.Type;
                    $('#desc').val(res.d.data.Desc);//.attr("disabled", "disabled");
                    $('#type').val(res.d.data.Type).attr("disabled", "disabled");
                    $('#placeHolder').val(res.d.data.PlaceHolder);
                    $('#minLength').val(res.d.data.MinLength);
                    $('#maxLength').val(res.d.data.MaxLength);
                    $('#rank').val(res.d.data.Rank);

                    /*if (res.d.data.Icon != null && res.d.data.Icon != "") {
                        var src = App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(res.d.data.Icon, 500, 1);
                        $("#imgIcon").attr("src", src);
                        $("#icon").val(res.d.data.Icon);
                    }*/

                    if (res.d.data.IsChecked) {
                        $("#isChecked").closest("span").addClass("checked");
                        $("#isChecked").attr("checked", res.d.data.IsChecked ? "checked" : "");
                    }
                    if (res.dictdata != null) {
                        $("#fieldOptionList").html(addOptionItem(res.dictdata));
                    }
                }
                typeChangeDisplay(id);
               
            },
            error: function () {
                App.unblockUI(pageContent);
                App.showTips('加载数据失败，请重试！');
            }
        });

    }
    //根据状态显示 1|文本类，7|单选类|，5|多选类，8|省市区，6|年月日，9|数字类，10|图片类,2|文本类(多行)，4|单选类（Radio button）,14|多选类（CheckBox）
    var typeChangeDisplay = function (sid) {
        var desc = $("#desc").val();
        if (type == "1" ) {
            $(".div_fieldOption").hide();
            //$(".div_icon").show();
            $(".div_placeHolder").show();
            $(".div_numLength").show();
            $("#placeHolder").attr("placeholder", "请输入" + desc);
            if (sid == 0) {
                $("#minLength").val("0");
                $("#maxLength").val("0");
            }
        }else if (type == "2") {
            $(".div_fieldOption").hide();
            //$(".div_icon").show();
            $(".div_placeHolder").show();
            $(".div_numLength").show();
            $("#placeHolder").attr("placeholder", "请输入" + desc);
            if (sid == 0) {
                $("#minLength").val("0");
                $("#maxLength").val("0");
            }
        }

        else if (type == "9") {
            if (sid == 0) {
                $("#minLength").val("1");
                $("#maxLength").val("16");
            }
            $(".div_fieldOption").hide();
            //$(".div_icon").show();
            $(".div_placeHolder").show();
            $(".div_numLength").show();
            $("#placeHolder").attr("placeholder", "请输入" + desc);
        }

        else if (type == "7" || type == "4") {
            $(".div_fieldOption").show();
            //$(".div_icon").show();
            $(".div_placeHolder").show();
            $(".div_numLength").hide();
            $("#placeHolder").attr("placeholder", "请选择" + desc);
        }
        else if (type == "5" || type == "14") {
            $(".div_fieldOption").show();
            //$(".div_icon").hide();
            $(".div_placeHolder").hide();
            $(".div_numLength").hide();
            $("#placeHolder").attr("placeholder", "请选择" + desc);
        }
        else if (type == "8" || type == "6") {
            $(".div_fieldOption").hide();
            //$(".div_icon").show();
            $(".div_placeHolder").show();
            $(".div_numLength").hide();
            $("#placeHolder").attr("placeholder", "请选择" + desc);
        }
        else if (type == "10") {
            $(".div_fieldOption").hide();
            //$(".div_icon").hide();
            $(".div_placeHolder").show();
            $(".div_numLength").hide();
            $("#placeHolder").attr("placeholder", "请输入" + desc);
        }
        else if (type == "17") {
            $(".div_fieldOption").hide();
            //$(".div_icon").hide();
            $(".div_placeHolder").show();
            $(".div_numLength").hide();
            $("#placeHolder").attr("placeholder", "请输入" + desc);
        }
    }
    //根据状态添加验证，同时清掉隐藏控件的值
    var typeChangeValidSet = function () {
        if (type == "1" || type == "9") {
            $("#fieldOption").rules('remove', 'validOptionItem');
            $("#minLength").rules('add', { validLength: true });
            $("#maxLength").rules('add', { validLength: true });
        }
        else if (type == "7" || type == "4") {
            $("#fieldOption").rules("add", { validOptionItem: true });
            $("#minLength").rules('remove', 'validLength');
            $("#maxLength").rules('remove', 'validLength');
        }
        else if (type == "5" || type == "14") {
            $("#fieldOption").rules("add", { validOptionItem: true });
            $("#minLength").rules('remove', 'validLength');
            $("#maxLength").rules('remove', 'validLength');
        }
        else if (type == "8" || type == "6") {
            $("#fieldOption").rules('remove', 'validOptionItem');
            $("#minLength").rules('remove', 'validLength');
            $("#maxLength").rules('remove', 'validLength');
        }
        else if (type == "10") {
            $("#fieldOption").rules('remove', 'validOptionItem');
            $("#minLength").rules('remove', 'validLength');
            $("#maxLength").rules('remove', 'validLength');
        }
    }
    //根据状态设置表单数据
    var typeChangeFormSet = function () {
        if ($("#placeHolder").val() == "") {
            $("#placeHolder").val($("#placeHolder").attr("placeholder"));
        }
        if (type == "1" || type == "9") {
        }
        else if (type == "7" || type == "4") {
            $("#minLength").val("0");
            $("#maxLength").val("0");
        }
        else if (type == "5" || type == "14") {
            //$("#icon").val("");
            $("#placeHolder").val("");
            $("#minLength").val("0");
            $("#maxLength").val("0");
        }
        else if (type == "8" || type == "6") {
            $("#minLength").val("0");
            $("#maxLength").val("0");
        }
        else if (type == "10") {
            //$("#icon").val("");
            $("#minLength").val("0");
            $("#maxLength").val("0");
        }
    }
    //添加选项数据 arr: [{ID:1,Name:"男"}]
    var addOptionItem = function (arr) {
        var html = "";
        arr.forEach(function (o, i) {
            html += "<li><button class=\"close\"></button><span data-id=\"" + o.ID + "\">" + o.Name + "</span></li>";
        });
        return html;
    }
    //获取选项数据
    var getOptionItem = function () {
        var arr = [];
        if (type == "7" || type == "5" || type == "4" || type == "14") {
            $("#fieldOptionList li").each(function () {
                var id = $(this).find("span").data("id");
                var ov = $(this).find("span").text();
                arr.push({ ID: id, Name: ov });
            });
        }
        return arr;
    }
    //保存
    var save = function () {
        typeChangeValidSet();

        if (form.validate().form()) {
            typeChangeFormSet();

            var desc = $("#desc").val();
            if ($("#id").val() == 0)
                if (!confirm("确认要新增“" + desc + "”字段吗？新增后字段类型无法修改！"))
                    return false;

            var data = form.serializeObject();
            data.IsChecked = $("#isChecked").parent(0).hasClass("checked");
            data.FieldSource = $("#mallID").val() == "" ? 1 : 2;

            var fieldOptions = getOptionItem();

            var pageContent = $('.portlet-body');
            App.blockUI(pageContent, false);

            var postData = {
                formData: JSON.stringify(data),
                fieldOptionData: fieldOptions.length > 0 ? JSON.stringify(fieldOptions) : "",
                exe: 0
            };

            $.ajax({
                url: "/api/hui/Promotion/PromotionSignFieldDoEdit",
                type: "POST",
                data: JSON.stringify(postData),
                contentType: "application/json;charset=UTF-8",
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.m === 1) {
                        $('#divEdit').modal("hide");
                        App.showTips("保存成功");
                        getList();
                    }
                    else if (res.err == "IsExists") {
                        if (!confirm("“" + desc + "”已存在，确认操作吗？"))
                            return false;
                        postData.exe = 1
                        $.ajax({
                            url: "/api/hui/Promotion/PromotionSignFieldDoEdit",
                            type: "POST",
                            data: postData,
                            success: function (res1) {
                                if (res1.success) {
                                    $('#divEdit').modal("hide");
                                    App.showTips("保存成功");
                                    getList();
                                }
                                else {
                                    App.showTips(res1.message || '操作失败');
                                }
                            },
                            error: function () {
                                App.showTips('操作失败，请重试！');
                            }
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


    //添加字段模板
    var showWriteRIIInfo = function () {
        $("#div_writeRIIInfo").modal("show");
        
        $.ajax({
            type: "GET",
            url: "/api/hui/Promotion/GetWriteRIIInfoPreset",
            success: function (res) {
                if (res != null && res != "" && res.d != null) {
                    var data = "";
                    var data1 = "";
                    for (var i in res.d?.d) {
                        data += "<label title=\"" + res.d.d[i].Desc + "\"><input type=\"checkbox\" name=\"ckb_wriField\" data-id=\"" + res.d?.d[i].ID + "\" data-icon=\"" + res.d?.d[i].Icon + "\" data-field-type=\"" + res.d.d[i].Type + "\">" + res.d.d[i].Desc + "</label>";
                    }
                    $("#div_wriFields").html(data);
                    $("#div_wriCustomFields").html(data1);
                }
            },
            error: function (res) { }
        });
    }



    //选择报名表单字段
    var chooseWriteRIIInfo = function () {
        var arrFids = [];
        var strFNames = "";
        $("input[name='ckb_wriField']:checked").each(function (i,item) {
            arrFids.push($(item).data("id"));
            strFNames += "【"+$(item).parent(0).text()+"】";
        });
        console.log('strFNames', strFNames);
        

        if (!confirm("确认要新增 " + strFNames + " 字段吗？"))
            return false;

        var postData = {
            mallID:$("#mallID").val(),
            fidList: arrFids
        }

        $.ajax({
            type: "POST",
            data: JSON.stringify(postData),
            contentType: "application/json;charset=UTF-8",
            url: "/api/hui/Promotion/AddWriteRIIInfoPreset",
            success: function (res) {
                if (res != null && res != "" && res.m === 1) {
                    getList();//reload

                    $('#div_writeRIIInfo').modal("hide");
                    App.showTips("添加成功,请在列表中查看或修改！");

                } else {
                    App.showTips('操作失败，请重试！');
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });
    }




    var sortField = "";
    var sortDirection = "";
    var toggleSort = function (elem, name) {
        var preSortDirection = $(elem).attr("class");

        if (preSortDirection.indexOf("desc") > 0) {
            $(elem).attr("class", "sorting_asc");
            sortDirection = "asc";
        } else {
            $(elem).attr("class", "sorting_desc");
            sortDirection = "desc";
        }
        sortField = name;

        getList();
    }

    return {
        init: function () {
            handleForm();
            getList();
        },
        getList: getList,
        edit: edit,
        save: save,
        changeStatus: changeStatus,
        toggleSort: toggleSort,
        showWriteRIIInfo: showWriteRIIInfo,
        chooseWriteRIIInfo: chooseWriteRIIInfo

    };
}();
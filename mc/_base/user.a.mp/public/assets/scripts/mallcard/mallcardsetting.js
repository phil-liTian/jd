var MallCardSettingList = function () {
    var form = $('#cardfieldform');
    var form1 = $('#profilefieldform');
    var form2 = $('#mustfieldform');


    //添加项
    var addCardField = function (formid) {
        var newRowID = $('#' + formid + ' tbody tr').length;

        var FieldSort_newRowID = "FieldSort_" + newRowID;
        var FieldName_newRowID = "FieldName_" + newRowID;
        var FieldDesc_newRowID = "FieldDesc_" + newRowID;
        var FieldType_newRowID = "FieldType_" + newRowID;
        var IsDisplay_newRowID = "IsDisplay_" + newRowID;
        var IsCard_newRowID = "IsCard_" + newRowID;
        var IsMust_newRowID = "IsMust_" + newRowID;
        var IsModify_newRowID = "IsModify_" + newRowID;
        var MinLength_newRowID = "MinLength_" + newRowID;
        var MaxLength_newRowID = "MaxLength_" + newRowID;
        var PlaceHolder_newRowID = "PlaceHolder_" + newRowID;

        var thtml = '<tr><td style="width:60px"><input name="' + FieldSort_newRowID + '" type="text" placeholder="" class="form-control" value="" disabled style="width:50px"></td>';
        thtml += '<td><div class="form-group" style="margin:0"><select name="' + FieldName_newRowID + '" class="form-control select2me" onchange="changeFieldName(this)" style="min-width:140px"><option value="">请选择</option>';
        thtml += $("#fieldslist").val();
        thtml += '</select></div></td>';
        thtml += '<td><div class="form-group" style="margin:0"><input name="' + FieldDesc_newRowID + '" type="text" placeholder="" class="form-control" value="" style="min-width:140px"> </div></td>';
        thtml += '<td><a href="javascript:void(0);" onclick="changeLogo(this)"><img src="" alt="" width="40" height="40"><input type="hidden" value=""/></a></td>';
        //2.0
        thtml += '<td><div class="form-group" style="margin:0"><select name="' + FieldType_newRowID + '" class="form-control" onchange="changeFieldType(this)" style="min-width:140px"><option value="">请选择</option>';
        thtml += $("#fieldstypelist").val();
        thtml += '</select></div></td>';
        thtml += '<td><span class="msg-tooltip msg-content" data-toggle="tooltip" data-placement="bottom" data-original-title=""></span></td>';
        //End-2.0
        if (formid != "mustfieldform") {
            thtml += '<td><div class="form-group" style="margin:0"><select name="' + IsDisplay_newRowID + '" class="form-control" onchange="changeIsDisplay(this)" style="width:90px"><option value="">请选择</option><option value="1">是</option><option value="0">否</option></select></div></td>';
        } else {
            thtml += '<td class="hide"><div class="form-group" style="margin:0"><select name="' + IsDisplay_newRowID + '" class="form-control" onchange="changeIsDisplay(this)" style="width:90px"><option value="">请选择</option><option value="1">是</option><option value="0">否</option></select></div></td>';
        }
        if (formid == "cardfieldform") {
            thtml += '<td><div class="form-group" style="margin:0"><select name="' + IsCard_newRowID + '" class="form-control" style="width:90px"><option value="">请选择</option><option value="1">是</option><option value="0">否</option></select></div></td>';
        } else {
            thtml += '<td class="hide"><div class="form-group" style="margin:0"><select name="' + IsCard_newRowID + '" class="form-control" style="width:90px"><option value="">请选择</option><option value="1">是</option><option value="0">否</option></select></div></td>';
        }
        thtml += '<td><div class="form-group" style="margin:0"><select name="' + IsMust_newRowID + '" class="form-control" style="width:90px"><option value="">请选择</option><option value="1">是</option><option value="0">否</option></select></div></td>';
        if (formid != "mustfieldform") {
            thtml += '<td><div class="form-group" style="margin:0"><select name="' + IsModify_newRowID + '" class="form-control" style="width:90px"><option value="">请选择</option><option value="1">是</option><option value="0">否</option></select></div></td>';
        } else {
            thtml += '<td class="hide"><div class="form-group" style="margin:0"><select name="' + IsModify_newRowID + '" class="form-control" style="width:90px"><option value="">请选择</option><option value="1">是</option><option value="0">否</option></select></div></td>';
        }
        thtml += '<td style="margin:0"><div class="form-group"><input name="' + MinLength_newRowID + '" type="text" placeholder="" class="form-control" value="" style="width:90px"></div></td>';
        thtml += '<td style="margin:0"><div class="form-group"><input name="' + MaxLength_newRowID + '" type="text" placeholder="" class="form-control" value="" style="width:90px"></div></td>';
        thtml += '<td style="margin:0"><input name="' + PlaceHolder_newRowID + '" type="text" placeholder="" class="form-control" value="" style="width:160px"></td>';
        thtml += '<td><a name="SortUp" href="javascript:void(0)" class="btn default btn-xs purple" onclick="sortItemUp(this)"><i class="icon-arrow-up"></i></a>';
        thtml += '<a name="SortDown" href="javascript:void(0)" class="btn default btn-xs purple" onclick="sortItemDown(this)"><i class="icon-arrow-down"></i></a></td>';
        thtml += '<td><a href="javascript:void(0)" class="btn default btn-xs purple" onclick="delItem(this)"><i class="icon-remove"></i>删除</a></td></tr>';
        $('#' + formid + ' tbody').append(thtml);

        var addtr = $('#' + formid + ' tbody').find("tr:last");
        validFieldName($(addtr).find("[name='" + FieldName_newRowID + "']"));
        validFieldDesc($(addtr).find("[name='" + FieldDesc_newRowID + "']"));
        validEntryType($(addtr).find("[name='" + FieldType_newRowID + "']"));
        if (formid == "cardfieldform") {
            validIsCard($(addtr).find("[name='" + IsCard_newRowID + "']"));
        }
        validIsMust($(addtr).find("[name='" + IsMust_newRowID + "']"));
        if (formid != "mustfieldform") {
            validIsDisplay($(addtr).find("[name='" + IsDisplay_newRowID + "']"));
            validIsModify($(addtr).find("[name='" + IsModify_newRowID + "']"));
        }
        validMinLength($(addtr).find("[name='" + MinLength_newRowID + "']"));
        validMaxLength($(addtr).find("[name='" + MaxLength_newRowID + "']"));

        SetArrow(formid);
        SetSort(formid);
        $("select[name='" + FieldName_newRowID + "']").select2({});
    };

    //添加规则
    function validFieldName(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择字段名称" } });
    }
    function validFieldDesc(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请填写前端显示名称" } });
    }
    function validEntryType(obj) {
        if ($(obj).val() != undefined) {
            $(obj).rules("remove");
            $(obj).rules("add", { required: true, messages: { required: "请选择输入类型" } });
        }
    }
    function validIsCard(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择是否为开卡字段" } });
    }
    function validIsDisplay(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择是否在C端显示" } });
    }
    function validIsMust(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择是否必填项" } });
    }
    function validIsModify(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择是否可修改项" } });
    }
    function validMinLength(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { digits: true, max: 200, messages: { digits: "请输入整数", max: "最大值不超过200" } });
    }
    function validMaxLength(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { digits: true, max: 200, messages: { digits: "请输入整数", max: "最大值不超过200" } });
    }

    function IsJSON(str) {
        if (typeof str == 'string') {
            try {
                var obj = JSON.parse(str);
                if (typeof obj == 'object' && obj) {
                    return true;
                } else {
                    return false;
                }

            } catch (e) {
                return false;
            }
        }

        return false;
    }

    //字段名称改变
    var MallCardFieldsSettingList = "";
    var changeFieldName = function (item) {
        var dtr = $(item).parents("tr");

        var trs = $(item).closest("tbody").children();
        var index = trs.index($(dtr));
        var FieldType_newRowID = "FieldType_" + index;
        var thtml = '<div class="form-group" style="margin:0"><select name="' + FieldType_newRowID + '" class="form-control" onchange="changeFieldType(this)" style="min-width:140px"><option value="">请选择</option>';
        thtml += $("#fieldstypelist").val();
        thtml += '</select></div>';
        var singleHtml = '<div class="form-group" style="margin:0"><select name="' + FieldType_newRowID + '" class="form-control" style="min-width:140px" onchange="changeFieldType(this)">';
        singleHtml += "<option value='7' >单选类</option><option value='4' >单选类（Radio button）</option>";
        singleHtml += '</select></div>';
        var manyHtml = '<div class="form-group" style="margin:0"><select name="' + FieldType_newRowID + '" class="form-control" style="min-width:140px" onchange="changeFieldType(this)">';
        manyHtml += "<option value='5' >多选类</option><option value='14' >多选类（CheckBox）</option>";
        manyHtml += '</select></div>';
        if ($(item).val() != "" && MallCardFieldsSettingList != "") {
            $(MallCardFieldsSettingList).each(function (index, value) {
                if (value.Name == $(item).val()) {
                    console.log(1111, value)
                    dtr.find("td:eq(2) input").val(value.Desc);
                    dtr.find("td:eq(3) img").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(value.Icon, 100, 1));
                    dtr.find("td:eq(3) input").val(value.Icon);
                    if (value.IsPre == true) {
                        if (value.Type == "单选类") {
                            dtr.find("td:eq(4)").html(singleHtml);
                            dtr.find("td:eq(5)").find("a").remove();
                            dtr.find("td:eq(5)").prepend("<a href='javascript: void(0);' Data-IsPre=" + value.IsPre + " onclick='changeSingleOptions(this)'><i class='icon-edit'></i></a>");
                        } else if (value.Type == "多选类") {
                            dtr.find("td:eq(4)").html(manyHtml);
                            dtr.find("td:eq(5)").find("a").remove();
                            dtr.find("td:eq(5)").prepend("<a href='javascript: void(0);' Data-IsPre=" + value.IsPre + " onclick='changeManyOptions(this)'><i class='icon-edit'></i></a>");
                        } else if (value.Type == "省市区") {
                            
                            dtr.find("td:eq(4)").html(value.Type);
                            dtr.find("td:eq(5)").find("a").remove();
                            dtr.find("td:eq(5)").prepend("<a href='javascript: void(0);' Data-IsPre=" + value.IsPre + " onclick='changeProCityAreaOptions(this)'><i class='icon-edit'></i></a>");
                        } else if (value.Type == "日期类") {
                            dtr.find("td:eq(4)").html(value.Type);
                            dtr.find("td:eq(5)").find("a").remove();
                            dtr.find("td:eq(5)").prepend("<a href='javascript: void(0);' Data-IsPre=" + value.IsPre + " onclick='changeDatepickerOptions(this)'><i class='icon-edit'></i></a>");
                        } else if (value.Type == "证件类")
                        {
                            dtr.find("td:eq(4)").html(value.Type);
                            dtr.find("td:eq(5)").find("a").remove();
                            dtr.find("td:eq(5)").prepend("<a href='javascript: void(0);' Data-IsPre=" + value.IsPre + " onclick='changeCredentialsOptions(this)'><i class='icon-edit'></i></a>");
                        }
                        else {
                            dtr.find("td:eq(4)").html(value.Type);
                            dtr.find("td:eq(5)").find("a").remove();
                            dtr.find("td:eq(5)").find("span").html("--");
                        }

                        //dtr.find("td:eq(5)").find("a").remove();
                        // 对于预设字段，从 FieldsOptions 字典获取选项值
                        var optionsValue = value.Options;
                        if (value.IsPre && typeof FieldsOptions !== 'undefined') {
                            var opKey = value.OpenMallCardField || value.Name;
                            if (FieldsOptions[opKey]) {
                                optionsValue = FieldsOptions[opKey];
                            }
                        }
                        dtr.find("td:eq(5)").find("span").html(optionsValue);
                    } else {
                        dtr.find("td:eq(4)").html(thtml);
                        dtr.find("td:eq(5)").find("a").remove();
                        dtr.find("td:eq(5)").find("span").html("--");
                    }
                    //if (value.Name == "Credentials") {
                    //    dtr.find("td:eq(4)").html(value.Type);
                    //    dtr.find("td:eq(5)").find("a").remove();
                    //    dtr.find("td:eq(5)").prepend("<a href='javascript: void(0);' Data-IsPre=" + value.IsPre + " onclick='changeCredentialsOptions(this)'><i class='icon-edit'></i></a>");
                    //}
                    dtr.find("td:eq(10) input").val(value.MinLength);
                    dtr.find("td:eq(11) input").val(value.MaxLength);
                    dtr.find("td:eq(12) input").val(value.PlaceHolder);
                    //if (value.OpenMallCardField=="Province") {
                    //    dtr.find("td:eq(11) input").attr("disabled", true);
                    //} else {
                    //    dtr.find("td:eq(11) input").attr("disabled", false);
                    //}
                }
            })
        } else {
            dtr.find("td:eq(2) input").val("");
            dtr.find("td:eq(3) img").attr("src", "");
            dtr.find("td:eq(3) input").val("");
            dtr.find("td:eq(4)").html(thtml);
            dtr.find("td:eq(5)").find("a").remove();
            dtr.find("td:eq(5)").find("span").html("");
            dtr.find("td:eq(10) input").val("");
            dtr.find("td:eq(11) input").val("");
            dtr.find("td:eq(12) input").val("");
        }
    }

    //字段类型改变
    var changeFieldType = function (item) {
        var key = $(item).val();
        var nexttd = $(item).parents("td").next();
        var isPre = $(nexttd).find("a").attr("Data-IsPre");
        switch (key) {
            case "4":
            case "7":
                $(nexttd).find("a").remove();
                $(nexttd).prepend("<a href='javascript: void(0);' Data-IsPre=" + isPre + " onclick='changeSingleOptions(this)'><i class='icon-edit'></i></a>");
                $(nexttd).find("span").show();
                break;
            case "5":
            case "14":
                $(nexttd).find("a").remove();
                $(nexttd).prepend("<a href='javascript: void(0);' Data-IsPre=" + isPre + " onclick='changeManyOptions(this)'><i class='icon-edit'></i></a>");
                $(nexttd).find("span").show();
                break;
            case "6":
                $(nexttd).find("a").remove();
                $(nexttd).prepend("<a href='javascript: void(0);' Data-IsPre=" + isPre + " onclick='changeDatepickerOptions(this)'><i class='icon-edit'></i></a>");
                $(nexttd).find("span").show();
                break;
            case "12":
                $(nexttd).find("a").remove();
                $(nexttd).prepend("<a href='javascript: void(0);' Data-IsPre=" + isPre + " onclick='changeProCityAreaOptions(this)'><i class='icon-edit'></i></a>");
                $(nexttd).find("span").show();
                break;
            case "15":
                $(nexttd).find("a").remove();
                $(nexttd).prepend("<a href='javascript: void(0);' Data-IsPre=" + isPre + " onclick='changeMultiLevelOptions(this)'><i class='icon-edit'></i></a>");
                $(nexttd).find("span").show();
                break;
            default:
                $(nexttd).find("a").remove();
                $(nexttd).find("span").html("");
                $(nexttd).find("span").hide();
                break;
        }
        //if (key == 5 || key == 7 || key == 4 || key == 14) {//单选类和多选类
        //    $(nexttd).find("a").remove();
        //    $(nexttd).prepend("<a href='javascript: void(0);' onclick='changeOptions(this)'><i class='icon-edit'></i></a>");
        //    $(nexttd).find("span").show();
        //} else if (key == 15) {//多级联动下拉选择
        //    $(nexttd).find("a").remove();
        //    $(nexttd).prepend("<a href='javascript: void(0);' onclick='changeMultiLevelOptions(this)'><i class='icon-edit'></i></a>");
        //    $(nexttd).find("span").show();
        //} else {
        //    $(nexttd).find("a").remove();
        //    $(nexttd).find("span").hide();
        //}
    }

    //删除
    var delItem = function (item) {
        if (confirm("确认要删除该条数据？")) {
            var formid = $(item).parents("form").attr("id");
            $(item).parent("td").parent("tr").remove();
            SetArrow(formid);
            SetSort(formid);
        }
    }

    //向上排序
    var sortItemUp = function (item) {
        var $tr = $(item).parents("tr");
        if ($tr.index() != 0) {
            $tr.prev().before($tr);
            var formid = $(item).parents("form").attr("id");
            SetArrow(formid);
            SetSort(formid);
        }

    }

    //向下排序
    var sortItemDown = function (item) {
        var trLength = $(item).parents("tbody").children().length;
        var $tr = $(item).parents("tr");
        if ($tr.index() != trLength - 1) {
            $tr.next().after($tr);
            var formid = $(item).parents("form").attr("id");
            SetArrow(formid);
            SetSort(formid);
        }
    }

    //设置箭头状态
    function SetArrow(formid) {
        var length = $("#" + formid).find("tbody tr").length;
        $("#" + formid).find("tbody tr").each(function (i, value) {
            if (i == 0) {
                $(value).find("[name='SortUp']").attr("disabled", true);
            } else {
                $(value).find("[name='SortUp']").attr("disabled", false);
            }
            if (i == length - 1) {
                $(value).find("[name='SortDown']").attr("disabled", true);
            } else {
                $(value).find("[name='SortDown']").attr("disabled", false);
            }
        });
    }

    //重新排序
    function SetSort(formid) {
        $("#" + formid).find("tbody tr").each(function (i, value) {
            $(value).find("td:eq(0) input").val(i + 1);
        });
    }

    //初始化规则
    function validInit(formid) {
        $.each($('#' + formid + ' tbody tr'), function (i, value) {
            var FieldName_newRowID = "FieldName_" + i;
            var FieldDesc_newRowID = "FieldDesc_" + i;
            var FieldType_newRowID = "FieldType_" + i;
            var IsDisplay_newRowID = "IsDisplay_" + i;
            var IsCard_newRowID = "IsCard_" + i;
            var IsMust_newRowID = "IsMust_" + i;
            var IsModify_newRowID = "IsModify_" + i;
            var MinLength_newRowID = "MinLength_" + i;
            var MaxLength_newRowID = "MaxLength_" + i;
            validFieldName(($(value).find("[name='" + FieldName_newRowID + "']")));
            validFieldDesc(($(value).find("[name='" + FieldDesc_newRowID + "']")));
            validEntryType(($(value).find("[name='" + FieldType_newRowID + "']")));
            //validIsCard(($(value).find("[name='" + IsCard_newRowID + "']")));
            //validIsMust(($(value).find("[name='" + IsMust_newRowID + "']")));
            //validIsModify(($(value).find("[name='" + IsModify_newRowID + "']")));
            if (formid == "cardfieldform") {
                validIsCard($(value).find("[name='" + IsCard_newRowID + "']"));
            }
            validIsMust($(value).find("[name='" + IsMust_newRowID + "']"));
            if (formid != "mustfieldform") {
                validIsDisplay($(value).find("[name='" + IsDisplay_newRowID + "']"));
                validIsModify($(value).find("[name='" + IsModify_newRowID + "']"));
            }
            validMinLength(($(value).find("[name='" + MinLength_newRowID + "']")));
            validMaxLength(($(value).find("[name='" + MaxLength_newRowID + "']")));
        });
    }

    //保存
    var saveInfo = function () {
        if (form.validate().form() && form1.validate().form() && form2.validate().form()) {
            var tip1 = valFields1("cardfieldform");
            if (tip1 != "") {
                alert("会员字段重复，重复字段为：" + tip1);
                return;
            }
            var tip2 = valFields1("profilefieldform");
            if (tip2 != "") {
                alert("个人资料字段重复，重复字段为：" + tip2);
                return;
            }
            var tip3 = valFields1("mustfieldform");
            if (tip3 != "") {
                alert("绑卡必填字段重复，重复字段为：" + tip3);
                return;
            }
            var tip = valFields2();
            if (tip != "") {
                alert("会员字段和个人资料字段重复，重复字段为：" + tip);
                return;
            }

            var tmp = checkDuplicate();
            if (tmp.length > 0) {
                alert("会员字段和个人资料字段的前端显示名称重复，重复名称为：" + tmp);
                return;
            }
            var tip41 = valFields3("cardfieldform");
            if (tip41 != "") {
                alert(tip41 + "没有添加选项");
                return;
            }
            var tip42 = valFields3("profilefieldform");
            if (tip42 != "") {
                alert(tip42 + "没有添加选项");
                return;
            }
            var tip43 = valFields3("mustfieldform");
            if (tip43 != "") {
                alert(tip43 + "没有添加选项");
                return;
            }

            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);

            var cardfielddata = [];
            $.each($('#cardfieldform tbody tr'), function (i, value) {
                // 获取Type值：优先从select获取，如果没有select则从文本获取并转换为对应的类型值
                var typeValue = $(value).find("td:eq(4) select").val();
                if (typeValue === undefined || typeValue === "") {
                    var typeText = $(value).find("td:eq(4)").text().trim();
                    // 根据类型文本在MallCardFieldsTypeDict中查找对应的key
                    for (var key in MallCardFieldsTypeDict) {
                        if (MallCardFieldsTypeDict[key] === typeText) {
                            typeValue = key;
                            break;
                        }
                    }
                }
                cardfielddata.push({
                    ID: $(value).find("td:eq(0) input").val(),
                    Name: $(value).find("td:eq(1) select").val(),
                    Desc: $(value).find("td:eq(2) input").val(),
                    Icon: $(value).find("td:eq(3) input").val(),
                    Type: typeValue,
                    Options: (typeValue != undefined && (typeValue == 5 || typeValue == 7 || typeValue == 4 || typeValue == 14 || typeValue == 15)) || $(value).find("td:eq(1) select").val() == "Credentials" ? $(value).find("td:eq(5) span").text() : "",
                    IsDefaultValue: $(value).find("td:eq(5) span").attr("Data-IsDefault") != undefined && $(value).find("td:eq(5) span").attr("Data-IsDefault").toLowerCase() == "true" ? true : false,
                    DefaultValue: $(value).find("td:eq(5) span").attr("Data-IsDefaultValue") != undefined ? $(value).find("td:eq(5) span").attr("Data-IsDefaultValue") : "",
                    IsDisplay: $(value).find("td:eq(6) select").val() == "1" ? true : false,
                    IsCard: $(value).find("td:eq(7) select").val() == "1" ? true : false,
                    IsMust: $(value).find("td:eq(8) select").val() == "1" ? true : false,
                    IsModify: $(value).find("td:eq(9) select").val() == "1" ? true : false,
                    MinLength: $(value).find("td:eq(10) input").val(),
                    MaxLength: $(value).find("td:eq(11) input").val(),
                    PlaceHolder: $(value).find("td:eq(12) input").val(),
                    Sort: $(value).find("td:eq(0) input").val(),
                })
            });

            var profilefielddata = [];
            $.each($('#profilefieldform tbody tr'), function (i, value) {
                // 获取Type值：优先从select获取，如果没有select则从文本获取并转换为对应的类型值
                var typeValue = $(value).find("td:eq(4) select").val();
                if (typeValue === undefined || typeValue === "") {
                    var typeText = $(value).find("td:eq(4)").text().trim();
                    // 根据类型文本在MallCardFieldsTypeDict中查找对应的key
                    for (var key in MallCardFieldsTypeDict) {
                        if (MallCardFieldsTypeDict[key] === typeText) {
                            typeValue = key;
                            break;
                        }
                    }
                }
                profilefielddata.push({
                    ID: $(value).find("td:eq(0) input").val(),
                    Name: $(value).find("td:eq(1) select").val(),
                    Desc: $(value).find("td:eq(2) input").val(),
                    Icon: $(value).find("td:eq(3) input").val(),
                    Type: typeValue,
                    Options: (typeValue != undefined && (typeValue == 5 || typeValue == 7 || typeValue == 4 || typeValue == 14 || typeValue == 15)) || $(value).find("td:eq(1) select").val() == "Credentials" ? $(value).find("td:eq(5) span").text() : "",
                    IsDefaultValue: $(value).find("td:eq(5) span").attr("Data-IsDefault") != undefined && $(value).find("td:eq(5) span").attr("Data-IsDefault").toLowerCase() == "true" ? true : false,
                    DefaultValue: $(value).find("td:eq(5) span").attr("Data-IsDefaultValue") != undefined ? $(value).find("td:eq(5) span").attr("Data-IsDefaultValue") : "",
                    IsDisplay: $(value).find("td:eq(6) select").val() == "1" ? true : false,
                    IsCard: false,
                    IsMust: $(value).find("td:eq(8) select").val() == "1" ? true : false,
                    IsModify: $(value).find("td:eq(9) select").val() == "1" ? true : false,
                    MinLength: $(value).find("td:eq(10) input").val(),
                    MaxLength: $(value).find("td:eq(11) input").val(),
                    PlaceHolder: $(value).find("td:eq(12) input").val(),
                    Sort: $(value).find("td:eq(0) input").val(),
                })
            });

            var mustfielddata = [];
            $.each($('#mustfieldform tbody tr'), function (i, value) {
                // 获取Type值：优先从select获取，如果没有select则从文本获取并转换为对应的类型值
                var typeValue = $(value).find("td:eq(4) select").val();
                if (typeValue === undefined || typeValue === "") {
                    var typeText = $(value).find("td:eq(4)").text().trim();
                    // 根据类型文本在MallCardFieldsTypeDict中查找对应的key
                    for (var key in MallCardFieldsTypeDict) {
                        if (MallCardFieldsTypeDict[key] === typeText) {
                            typeValue = key;
                            break;
                        }
                    }
                }
                mustfielddata.push({
                    ID: $(value).find("td:eq(0) input").val(),
                    Name: $(value).find("td:eq(1) select").val(),
                    Desc: $(value).find("td:eq(2) input").val(),
                    Icon: $(value).find("td:eq(3) input").val(),
                    Type: typeValue,
                    Options: (typeValue != undefined && (typeValue == 5 || typeValue == 7 || typeValue == 4 || typeValue == 14 || typeValue == 15)) || $(value).find("td:eq(1) select").val() == "Credentials" ? $(value).find("td:eq(5) span").text() : "",
                    IsDefaultValue: $(value).find("td:eq(5) span").attr("Data-IsDefault") != undefined && $(value).find("td:eq(5) span").attr("Data-IsDefault").toLowerCase()=="true"? true : false,
                    DefaultValue: $(value).find("td:eq(5) span").attr("Data-IsDefaultValue") != undefined ? $(value).find("td:eq(5) span").attr("Data-IsDefaultValue") : "",
                    IsDisplay: true,
                    IsCard: false,
                    IsMust: $(value).find("td:eq(7) select").val() == "1" ? true : false,
                    IsModify: false,
                    MinLength: $(value).find("td:eq(9) input").val(),
                    MaxLength: $(value).find("td:eq(10) input").val(),
                    PlaceHolder: $(value).find("td:eq(11) input").val(),
                    Sort: $(value).find("td:eq(0) input").val(),
                })
            });

            var rqData = "cardfielddata=" + JSON.stringify(cardfielddata);
            rqData += "&profilefielddata=" + JSON.stringify(profilefielddata);
            rqData += "&mustfielddata=" + JSON.stringify(mustfielddata);
            rqData += "&completematerialdesc=" + $("#CompleteMaterialDesc").val();
            $.ajax({
                type: "POST",
                data: rqData,
                url: "/api/user/MallCard/SaveCardConfig?mallID=" + $("#MallID").val(),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("保存成功！", 1500, function () {
                                setTimeout(function () {
                                    window.location.reload();
                                });
                            })
                        }
                        else {
                            App.showTips(res.Message);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("保存失败，请重试!");
                }
            });

        }
    }

    $('#btnSave').click(function () {
        saveInfo();
    });

    var checkDuplicate = function () {
        var arr = [];
        var tmp = [];
        $("#cardfieldform").find("tbody tr").each(function (i, ivalue) {
            arr.push($(ivalue).find("td:eq(2) input").val());
        });
        $("#profilefieldform").find("tbody tr").each(function (i, ivalue) {
            arr.push($(ivalue).find("td:eq(2) input").val());
        });

        arr.sort().sort(function (a, b) {
            if (a.trim() == b.trim() && tmp.indexOf(a) === -1) {
                tmp.push(a.trim());
            }
        });

        return tmp;
    }
    //删除logo
    $('#btnRemovePhoto').click(function () {
        $("#imgLogo").attr("src", "");
        $("#Logo").val('');
    });

    var logoitem = null;
    //更换图标
    var changeLogo = function (item) {
        $("#divShow").modal("show");
        $("#imgLogo").attr("src", $(item).find("img").attr("src"));
        $("#Logo").val($(item).find("input").val());
        logoitem = item;
    }

    //确认图标
    $('#btnSaveLogo').click(function () {
        if (logoitem != null) {
            $(logoitem).find("img").attr("src", $("#imgLogo").attr("src"));
            $(logoitem).find("input").val($("#Logo").val());
            logoitem = null;
        }
        $("#divShow").modal("hide");
    });

    var optionsitem = null;
    var changeIsDisplay = function (item) {
        var tds = $(item).closest("tr").find("td");
        if ($(item).find("option:selected").val() == "0") {
            if ($(tds).eq(7).find("select option:selected").val() == "") {
                $(tds).eq(7).find("select option:eq(2)").attr("selected", true);
            }
            if ($(tds).eq(8).find("select option:selected").val() == "") {
                $(tds).eq(8).find("select option:eq(2)").attr("selected", true);
            }
            if ($(tds).eq(9).find("select option:selected").val() == "") {
                $(tds).eq(9).find("select option:eq(1)").attr("selected", true);
            }

            $(tds).eq(7).find("select").attr("disabled", true);
            $(tds).eq(8).find("select").attr("disabled", true);
            $(tds).eq(9).find("select").attr("disabled", true);
            $(tds).eq(10).find("input").attr("disabled", true);
            $(tds).eq(11).find("input").attr("disabled", true);
            $(tds).eq(12).find("input").attr("disabled", true);
        } else if ($(item).find("option:selected").val() == "1") {
            $(tds).eq(7).find("select").removeAttr("disabled");
            $(tds).eq(8).find("select").removeAttr("disabled");
            $(tds).eq(9).find("select").removeAttr("disabled");
            $(tds).eq(10).find("input").removeAttr("disabled");
            $(tds).eq(11).find("input").removeAttr("disabled");
            $(tds).eq(12).find("input").removeAttr("disabled");
        }
    }
    var changeCredentialsOptions = function (item) {
        var itemSpan = $(item).parent("td").find("span");
        var itemValue = $(itemSpan).html();
        var itemValueList = [];
        if (itemValue != "" && itemValue != undefined) {
            itemValueList = itemValue.split(',');
        }

        $.each($('input[type="checkbox"][name="ckxCredentialsType"]'), function (i, value) {
            $(value).removeAttr("checked");
            $(value).parent("span").removeClass("checked");
            if (itemValueList.length > 0 && itemValueList.indexOf($(value).val()) != -1) {
                $(value).attr("checked", true);
                $(value).parent("span").addClass("checked");
            }
        });

        $("#divCredentialsOptions").modal("show");
        optionsitem = item;
    }

    $("#btnSaveCredentialsptions").click(function () {
        var selList = $('input[type="checkbox"][name="ckxCredentialsType"]:checked');
        if (selList.length == 0) {
            $("#lblCredentialsOptips").text("请选择支持的证件类型");
            return;
        }
        var valueList = [];
        $.each($(selList), function (i, value) {
            valueList.push($(value).val());
        });
        if (optionsitem != null) {
            $(optionsitem).parent("td").find("span").html(valueList.join(','));
            $(optionsitem).parent("td").find("span").attr("data-original-title", valueList.join(','));
            inittooltips();
            optionsitem = null;
        }
        $("#divCredentialsOptions").modal("hide");
    });

    //编辑单选项
    var changeSingleOptions = function (item) {
        var isPre = $(item).attr("Data-IsPre");
        if (isPre != true) {
            //console.log(1);
            $("#divSingleTips").show();
            $("#SingleOptions").show();
        } else {
            $("#divSingleTips").hide();
            $("#SingleOptions").hide();
        }

        var itemSpan = $(item).parent("td").find("span");
        var isDefault = $(itemSpan).attr("Data-IsDefault");
        if (isDefault != undefined && isDefault.toLowerCase() == "true") {
            $("#yesSingleDefault").attr("checked", true);
            $("#yesSingleDefault").parent("span").addClass("checked");
            $("#noSingleDefault").remove("checked");
            $("#noSingleDefault").parent("span").removeClass("checked");
        } else {
            $("#noSingleDefault").attr("checked", true);
            $("#noSingleDefault").parent("span").addClass("checked");
            $("#yesSingleDefault").remove("checked");
            $("#yesSingleDefault").parent("span").removeClass("checked");
        }

        //$(optionsitem).parent("td").find("span").attr("Data-IsDefault", $("input[name='IsSingleDefaultValue']:checked").val());
        //$(optionsitem).parent("td").find("span").attr("Data-IsDefaultValue", $("#selSingleDefault").val());
        //console.log($(itemSpan).attr("Data-IsDefault"));
        var itemValue = $(item).parent("td").find("span").html();
        $("#divSingleOptions").modal("show");
        $("#lblSingleOptips").text("");
        $("#selSingleDefault").html("<option value=''>请选择</option>");
        $("#divSingleOptions #SingleOptions").val(itemValue);
        var dictArray = new Array();
        if (itemValue != "") {
            var itemValueList = itemValue.split(',');
            if (itemValueList.length > 0) {
                for (var i = 0; i < itemValueList.length; i++) {
                    var value = itemValueList[i];
                    if (value.split(':').length == 1) {
                        dictArray[value] = value;
                    }
                    else if (value.split(':').length == 2) {
                        var key = value.split(':')[0];
                        dictArray[key] = value.split(':')[1];
                    }
                }
            }
        }

        var isDefaultValue = $(itemSpan).attr("Data-IsDefaultValue");
  
        var selectStr = "";
        for (var key in dictArray) {
            if (isDefaultValue != "" && isDefaultValue != undefined && isDefaultValue == key) {
                selectStr += '<option value="' + key + '" selected>' + dictArray[key] + '</option>';
            } else {
                selectStr += '<option value="' + key + '">' + dictArray[key] + '</option>';
            }
        }
        if (selectStr != "") {
            $("#selSingleDefault").append(selectStr);
        }

        dictArray = null;
        optionsitem = item;
    }
    //确认单选项
    $("#btnSaveSingleOptions").click(function () {
        var op = $("#SingleOptions").val().replace(/，/g, ',').replace(/\n/g, '').replace(/：/g, ':').replace(/\s+/g, '');
        if (op.length == 0) {
            $("#lblSingleOptips").text("请至少输入两个选项！");
            return;
        } else {
            var reg = RegExp(/[\"\”\“\&]/);
            if (reg.test(op)) {
                $("#lblSingleOptips").text("请勿输入(\",”，&)等特殊字符");
                return;
            }

            var arr = op.split(',');
            if (arr.length < 2 || arr.length > 50) {
                $("#lblSingleOptips").text("请输入2-50个选项！");
                return;
            } else {
                var arrtemp = unique(arr);
                if (arrtemp.length != arr.length) {
                    $("#lblSingleOptips").text("请勿输入重复选项！");
                    return;
                }

                var isOne = false;
                var isTwo = false;
                var dictList = [];
                var isNnll = false;
                var isErr = false;
                for (var i = 0; i < arr.length; i++) {
                    if (arr[i].length < 1 || arr[i].length > 30) {
                        $("#lblSingleOptips").text("每个选项的长度为1-30！");
                        return;
                    }

                    var dict = arr[i].split(':');
                    if (dict.length == 1) {
                        isOne = true;
                    } else if (dict.length == 2) {
                        isTwo = true;
                        dictList.push(dict[0]);
                        if (dict[0] == "" || dict[1] == "") {
                            isNnll = true;
                        }
                    } else {
                        isErr = true;
                    }
                }

                if (isErr) {
                    $("#lblSingleOptips").text("输入的数据格式错误！");
                    return;
                }

                if (isOne && isTwo) {
                    $("#lblSingleOptips").text("只能选择一种输入格式！");
                    return;
                } else if (!isOne && isTwo) {
                    var dicttemp = unique(dictList);
                    if (dicttemp.length != arr.length) {
                        $("#lblSingleOptips").text("请勿输入重复枚举值！");
                        return;
                    }
                }

                if (isNnll) {
                    $("#lblSingleOptips").text("请输入完整信息！");
                    return;
                }
            }
        }
        if (optionsitem != null) {
            $(optionsitem).parent("td").find("span").html(op);
            $(optionsitem).parent("td").find("span").attr("data-original-title", op);
            $(optionsitem).parent("td").find("span").attr("Data-IsDefault", $("input[name='IsSingleDefaultValue']:checked").val());
            $(optionsitem).parent("td").find("span").attr("Data-IsDefaultValue", $("#selSingleDefault").val());
            inittooltips();
            optionsitem = null;
        }
        $("#divSingleOptions").modal("hide");
    })

    $("#SingleOptions").change(function () {
        $("#lblSingleOptips").text("");
        var op = $("#SingleOptions").val().replace(/，/g, ',').replace(/\n/g, '').replace(/：/g, ':').replace(/\s+/g, '');
        if (op.length == 0) {
            $("#lblSingleOptips").text("请至少输入两个选项！");
            return;
        } else {
            var reg = RegExp(/[\"\”\“\&]/);
            if (reg.test(op)) {
                $("#lblSingleOptips").text("请勿输入(\",”，&)等特殊字符");
                return;
            }

            var arr = op.split(',');
            if (arr.length < 2 || arr.length > 50) {
                $("#lblSingleOptips").text("请输入2-50个选项！");
                return;
            } else {
                var arrtemp = unique(arr);
                if (arrtemp.length != arr.length) {
                    $("#lblSingleOptips").text("请勿输入重复选项！");
                    return;
                }

                var isOne = false;
                var isTwo = false;
                var dictList = [];
                var isNnll = false;
                var isErr = false;
                for (var i = 0; i < arr.length; i++) {
                    if (arr[i].length < 1 || arr[i].length > 30) {
                        $("#lblSingleOptips").text("每个选项的长度为1-30！");
                        return;
                    }

                    var dict = arr[i].split(':');
                    if (dict.length == 1) {
                        isOne = true;
                    } else if (dict.length == 2) {
                        isTwo = true;
                        dictList.push(dict[0]);
                        if (dict[0] == "" || dict[1] == "") {
                            isNnll = true;
                        }
                    } else {
                        isErr = true;
                    }
                }

                if (isErr) {
                    $("#lblSingleOptips").text("输入的数据格式错误！");
                    return;
                }

                if (isOne && isTwo) {
                    $("#lblSingleOptips").text("只能选择一种输入格式！");
                    return;
                } else if (!isOne && isTwo) {
                    var dicttemp = unique(dictList);
                    if (dicttemp.length != arr.length) {
                        $("#lblSingleOptips").text("请勿输入重复枚举值！");
                        return;
                    }
                }

                if (isNnll) {
                    $("#lblSingleOptips").text("请输入完整信息！");
                    return;
                }
            }
        }

        $("#selSingleDefault").html("<option value=''>请选择</option>");

        var dictArray = new Array();
        var itemValueList = op.split(',');
        if (itemValueList.length > 0) {
            for (var i = 0; i < itemValueList.length; i++) {
                var value = itemValueList[i];
                if (value.split(':').length == 1) {
                    dictArray[value] = value;
                }
                else if (value.split(':').length == 2) {
                    var key = value.split(':')[0];
                    dictArray[key] = value.split(':')[1];
                }
            }
        }

        var selectStr = "";
        for (var key in dictArray) {
            selectStr += '<option value="' + key + '">' + dictArray[key] + '</option>';
        }
        if (selectStr != "") {
            $("#selSingleDefault").append(selectStr);
        }
    });
    //编辑多选项
    var changeManyOptions = function (item) {
        
        var isPre = $(item).attr("Data-IsPre");
        if (isPre != true) {
            //console.log(1);
            $("#divManyTips").show();
            $("#ManyOptions").show();
        } else {
            $("#divManyTips").hide();
            $("#ManyOptions").hide();
        }

        var itemSpan = $(item).parent("td").find("span");
        var isDefault = $(itemSpan).attr("Data-IsDefault");
        if (isDefault != undefined && isDefault.toLowerCase() == "true") {
            $("#yesManyDefault").attr("checked", true);
            $("#yesManyDefault").parent("span").addClass("checked");
            $("#noManyDefault").remove("checked");
            $("#noManyDefault").parent("span").removeClass("checked");
        } else {
            $("#noManyDefault").attr("checked", true);
            $("#noManyDefault").parent("span").addClass("checked");
            $("#yesManyDefault").remove("checked");
            $("#yesManyDefault").parent("span").removeClass("checked");
        }

        var itemValue = $(item).parent("td").find("span").html();
        $("#divManyOptions").modal("show");
        $("#lblManyOptips").text("");
        $("#selManyDefault").html("");
        $("#s2id_selManyDefault").find(".select2-search-choice").remove();
        $("#divManyOptions #ManyOptions").val(itemValue);
        var dictArray = new Array();
        if (itemValue != "") {
            var itemValueList = itemValue.split(',');
            if (itemValueList.length > 0) {
                for (var i = 0; i < itemValueList.length; i++) {
                    var value = itemValueList[i];
                    if (value.split(':').length == 1) {
                        dictArray[value] = value;
                    }
                    else if (value.split(':').length == 2) {
                        var key = value.split(':')[0];
                        dictArray[key] = value.split(':')[1];
                    }
                }
            }
        }
        var isDefaultValue = $(itemSpan).attr("Data-IsDefaultValue");
        var defaultValueArray = [];
        if (isDefaultValue != "" && isDefaultValue != undefined) {
            defaultValueArray = isDefaultValue.split(',');
        }

        var showStr = "";
        var selectStr = "";
        for (var key in dictArray) {
            if (defaultValueArray.indexOf(key) != -1) {
                selectStr += '<option value="' + key + '" selected>' + dictArray[key] + '</option>';
                showStr += '<li class="select2-search-choice"><div>' + key + '</div><a href="#" onclick="return false;" class="select2-search-choice-close" tabindex="-1"></a></li>';
            } else {
                selectStr += '<option value="' + key + '">' + dictArray[key] + '</option>';
            }
        }
        if (selectStr != "") {
            $("#selManyDefault").append(selectStr);
            $("#selManyDefault").val(defaultValueArray).trigger("change");
        }

        dictArray = null;
        optionsitem = item;
    }
    //确认多选项
    $("#btnSaveManyOptions").click(function () {
        var op = $("#ManyOptions").val().replace(/，/g, ',').replace(/\n/g, '').replace(/：/g, ':').replace(/\s+/g, '');
        if (op.length == 0) {
            $("#lblManyOptips").text("请至少输入两个选项！");
            return;
        } else {
            var reg = RegExp(/[\"\”\“\&]/);
            if (reg.test(op)) {
                $("#lblManyOptips").text("请勿输入(\",”，&)等特殊字符");
                return;
            }

            var arr = op.split(',');
            if (arr.length < 2 || arr.length > 50) {
                $("#lblManyOptips").text("请输入2-50个选项！");
                return;
            } else {
                var arrtemp = unique(arr);
                if (arrtemp.length != arr.length) {
                    $("#lblManyOptips").text("请勿输入重复选项！");
                    return;
                }

                var isOne = false;
                var isTwo = false;
                var dictList = [];
                var isNnll = false;
                var isErr = false;
                for (var i = 0; i < arr.length; i++) {
                    if (arr[i].length < 1 || arr[i].length > 30) {
                        $("#lblManyOptips").text("每个选项的长度为1-30！");
                        return;
                    }

                    var dict = arr[i].split(':');
                    if (dict.length == 1) {
                        isOne = true;
                    } else if (dict.length == 2) {
                        isTwo = true;
                        dictList.push(dict[0]);
                        if (dict[0] == "" || dict[1] == "") {
                            isNnll = true;
                        }
                    } else {
                        isErr = true;
                    }
                }

                if (isErr) {
                    $("#lblManyOptips").text("输入的数据格式错误！");
                    return;
                }

                if (isOne && isTwo) {
                    $("#lblManyOptips").text("只能选择一种输入格式！");
                    return;
                } else if (!isOne && isTwo) {
                    var dicttemp = unique(dictList);
                    if (dicttemp.length != arr.length) {
                        $("#lblManyOptips").text("请勿输入重复枚举值！");
                        return;
                    }
                }

                if (isNnll) {
                    $("#lblManyOptips").text("请输入完整信息！");
                    return;
                }
            }
        }
        if (optionsitem != null) {
            $(optionsitem).parent("td").find("span").html(op);
            $(optionsitem).parent("td").find("span").attr("data-original-title", op);
            $(optionsitem).parent("td").find("span").attr("Data-IsDefault", $("input[name='IsManyDefaultValue']:checked").val());
            $(optionsitem).parent("td").find("span").attr("Data-IsDefaultValue", $("#selManyDefault").val());
            inittooltips();
            optionsitem = null;
        }
        $("#divManyOptions").modal("hide");
    })
    $("#ManyOptions").change(function () {
        $("#lblManyOptips").text("");
        var op = $("#ManyOptions").val().replace(/，/g, ',').replace(/\n/g, '').replace(/：/g, ':').replace(/\s+/g, '');
        if (op.length == 0) {
            $("#lblManyOptips").text("请至少输入两个选项！");
            return;
        } else {
            var reg = RegExp(/[\"\”\“\&]/);
            if (reg.test(op)) {
                $("#lblManyOptips").text("请勿输入(\",”，&)等特殊字符");
                return;
            }

            var arr = op.split(',');
            if (arr.length < 2 || arr.length > 50) {
                $("#lblManyOptips").text("请输入2-50个选项！");
                return;
            } else {
                var arrtemp = unique(arr);
                if (arrtemp.length != arr.length) {
                    $("#lblManyOptips").text("请勿输入重复选项！");
                    return;
                }

                var isOne = false;
                var isTwo = false;
                var dictList = [];
                var isNnll = false;
                var isErr = false;
                for (var i = 0; i < arr.length; i++) {
                    if (arr[i].length < 1 || arr[i].length > 30) {
                        $("#lblManyOptips").text("每个选项的长度为1-30！");
                        return;
                    }

                    var dict = arr[i].split(':');
                    if (dict.length == 1) {
                        isOne = true;
                    } else if (dict.length == 2) {
                        isTwo = true;
                        dictList.push(dict[0]);
                        if (dict[0] == "" || dict[1] == "") {
                            isNnll = true;
                        }
                    } else {
                        isErr = true;
                    }
                }

                if (isErr) {
                    $("#lblManyOptips").text("输入的数据格式错误！");
                    return;
                }

                if (isOne && isTwo) {
                    $("#lblManyOptips").text("只能选择一种输入格式！");
                    return;
                } else if (!isOne && isTwo) {
                    var dicttemp = unique(dictList);
                    if (dicttemp.length != arr.length) {
                        $("#lblManyOptips").text("请勿输入重复枚举值！");
                        return;
                    }
                }

                if (isNnll) {
                    $("#lblManyOptips").text("请输入完整信息！");
                    return;
                }
            }
        }

        $("#selManyDefault").html("");
        $("#s2id_selManyDefault").find(".select2-search-choice").remove();
        var dictArray = new Array();

        var itemValueList = op.split(',');
        if (itemValueList.length > 0) {
            for (var i = 0; i < itemValueList.length; i++) {
                var value = itemValueList[i];
                if (value.split(':').length == 1) {
                    dictArray[value] = value;
                }
                else if (value.split(':').length == 2) {
                    var key = value.split(':')[0];
                    dictArray[key] = value.split(':')[1];
                }
            }
        }

        var selectStr = "";
        for (var key in dictArray) {
            selectStr += '<option value="' + key + '">' + dictArray[key] + '</option>';
        }
        if (selectStr != "") {
            $("#selManyDefault").append(selectStr);
        }
    });
    ////////////////////////////////// 多级选项 Start ////////////////////////////////////////////
    var mloptionsitem = null;
    //编辑多级选项
    var changeMultiLevelOptions = function (item) {
        //$("#divMultiLevelOptions").modal("show");
        var itemSpan = $(item).parent("td").find("span");
        $("#lblMultiLeveloptips").text("");
        $("#divMultiLevelOptions #MultiLevelOptions").val($(itemSpan).html());

        var isDefault = $(itemSpan).attr("Data-IsDefault");
        if (isDefault != undefined &&isDefault.toLowerCase() == "true") {
            $("#yesMultiLevelDefault").attr("checked", true);
            $("#yesMultiLevelDefault").parent("span").addClass("checked");
            $("#noMultiLevelDefault").remove("checked");
            $("#noMultiLevelDefault").parent("span").removeClass("checked");
        } else {
            $("#noMultiLevelDefault").attr("checked", true);
            $("#noMultiLevelDefault").parent("span").addClass("checked");
            $("#yesMultiLevelDefault").remove("checked");
            $("#yesMultiLevelDefault").parent("span").removeClass("checked");
        }

        $("#diyProvincialAreas").val("");
        $("#s2id_diyProvinces").find('.select2-chosen').text("请选择");
        $("#diyProvince").val("");
        $("#diyProvinceID").val("");
        $("#s2id_diyCitys").find('.select2-chosen').text("请选择");
        $("#diyCity").val("");
        $("#diyCityID").val("");
        $("#s2id_diyDistricts").find('.select2-chosen').text("请选择");
        $("#diyDistrict").val("");
        $("#diyDistrictID").val("");

        var isDefaultValue = $(itemSpan).attr("Data-IsDefaultValue");
        //isDefaultValue = '{"ProvinceID":430000,"CityID":430100,"DistrictsID":430103,"Province":"湖南省","City":"长沙市","Districts":"天心区"}';
        $("#ProvincialAreas").val(isDefaultValue);

        if (isDefaultValue != "" && isDefaultValue != undefined) {
            var areasObj = eval('(' + isDefaultValue + ')');
            if (areasObj.ProvinceID != "" && areasObj.ProvinceID != undefined) {
                $("#diyProvince").val(areasObj.Province);
                $("#diyProvinceID").val(areasObj.ProvinceID);
                initDiyProCityArea("diyProvince");
                //$("#diyProvinces").val(areasObj.ProvinceID).trigger("change");
                
            }
            if (areasObj.CityID != "" && areasObj.CityID != undefined) {
                $("#diyCity").val(areasObj.City);
                $("#diyCityID").val(areasObj.CityID);
                initDiyProCityArea("diyCity");
                //$("#diyCitys").val(areasObj.CityID).trigger("change");
            }
            if (areasObj.DistrictsID != "" && areasObj.DistrictsID != undefined) {
                $("#diyDistrict").val(areasObj.Districts);
                $("#diyDistrictID").val(areasObj.DistrictsID);
                initDiyProCityArea("diyDistrict");
                //$("#diyDistricts").val(areasObj.DistrictsID).trigger("change");
            }
            $("#ProvincialAreas").val(isDefaultValue);
        } else if (itemSpan.html() != "" && itemSpan.html() != undefined) {
            initDiyProCityArea("diyProvince");
        }

        $("#divMultiLevelOptions").modal("show");
        mloptionsitem = item;
    }
    //确认多级选项
    $("#btnSaveMultiLevelOptions").click(function () {
        var op = $("#MultiLevelOptions").val();
        if (op.length == 0) {
            $("#lblMultiLeveloptips").text("请输入选项！");
            return;
        } else {
            if (!IsJSON(op)) {
                $("#lblMultiLeveloptips").text("请输入正确的Json格式！");
                return;
            }
        }
        if (mloptionsitem != null) {
            $(mloptionsitem).parent("td").find("span").html(op);
            $(mloptionsitem).parent("td").find("span").attr("data-original-title", op);
            $(mloptionsitem).parent("td").find("span").attr("Data-IsDefault", $("input[name='IsMultiLevelDefaultValue']:checked").val());
            $(mloptionsitem).parent("td").find("span").attr("Data-IsDefaultValue", $("#diyProvincialAreas").val());
            inittooltips();
            mloptionsitem = null;
        }
        $("#divMultiLevelOptions").modal("hide");
    })

    $('#diyProvinces').change(function () {
        $('#diyProvinces').val($(this).val());
        if ($("#diyProvinces option:selected").val() != "") {
            $("#diyProvince").val($("#diyProvinces option:selected").text());
            $("#diyProvinceID").val($(this).val());
        } else {
            $("#diyProvince").val("");
        }

        //$("#diyProvince").valid();

        var optionStr = "";
        var districtName = $("#diyCity").val();
        $("#s2id_diyCitys").find('.select2-chosen').text("请选择");
        $("#diyCitys").html("");
        $("#diyCityID").val("");
        $("#s2id_diyDistricts").find('.select2-chosen').text("请选择");
        $("#diyDistricts").html("");
        $("#diyDistrictID").val("");
        var postData = {
            code: $("#diyProvinces").val(),
            subcode: "",
            level: 2,
            objStr: $("#MultiLevelOptions").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetDiyListByCode"),
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.Data.List,
                        function (i, item) {
                            if (item.Name == districtName) {
                                optionStr += "<option value='" +
                                    item.Code +
                                    "' selected>" +
                                    item.Name +
                                    "</option>";
                                $("#diyCity").val(item.Name);
                                $("#diyCityID").val(item.Code);
                            } else {
                                if (i == 0) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyCity").val(item.Name);
                                    $("#diyCityID").val(item.Code);
                                    $("#s2id_diyCitys").find('.select2-chosen').text(item.Name);

                                    changeDiyCityDefault(item.Code);
                                } else {
                                    optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                }
                            }
                            $("#diyCitys").html(optionStr);
                            $("#diyDistricts").html("");
                            $("#diyDistrict").val("");
                            $("#diyDistrictID").val("");
                        });
                }
            }
        });
        $("#diyCitys").val("");
        $("#diyCity").val("");
        diyProvinceChange();
    });
    $('#diyCitys').change(function () {
        $("#diyCityID").val($(this).val());
        if ($("#diyCitys option:selected").val() != "") {
            $("#diyCity").val($("#diyCitys option:selected").text());
        } else {
            $("#diyCity").val("");
        }

        var optionStr = "";
        var districtName = $("#diyDistrict").val();
        $("#s2id_diyDistricts").find('.select2-chosen').text("请选择");
        $("#diyDistrictsID").val("");
        $("#diyDistricts").html("");

        var postData = {
            code: $("#diyProvinces").val(),
            subcode: $("#diyCitys").val(),
            level: 3,
            objStr: $("#MultiLevelOptions").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetDiyListByCode"),
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.Data.List,
                        function (i, item) {
                            if (item.Name == districtName) {
                                optionStr += "<option value='" +
                                    item.Code +
                                    "' selected>" +
                                    item.Name +
                                    "</option>";
                                $("#diyDistrict").val(item.Name);
                                $("#diyDistrictID").val(item.Code);
                            } else {
                                if (i == 0) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict").val(item.Name);
                                    $("#diyDistrictID").val(item.Code);
                                    $("#s2id_diyDistricts").find('.select2-chosen').text(item.Name);
                                    diyProvinceChange();
                                } else {
                                    optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                }
                            }
                            $("#diyDistricts").html(optionStr);
                        });
                }
            }
        });
        $("#diyDistricts").html("");
        $("#diyDistricts").val("");
        $("#diyDistrict").val("");
        diyProvinceChange();
    });
    $('#diyDistricts').change(function () {
        if ($("#diyDistricts option:selected").val() != "") {
            $("#diyDistrict").val($("#diyDistricts option:selected").text());
            $("#diyDistrictID").val($(this).val());
        } else {
            $("#diyDistrict").val("");
            $("#diyDistrictID").val("");
        }
        diyProvinceChange();
    });

    var initDiyProCityArea = function (obj) {
        var optionStr = "";
        var childName = $("#" + obj).val();
        var postData = {};
        if (obj == "diyProvince") {
            postData = {
                code: "admin",
                subcode: "",
                level: 1,
                objStr: $("#MultiLevelOptions").val()
            };
        } else if (obj == "diyCity") {
            postData = {
                code: $("#diyProvinces").val(),
                subcode: $("#diyCitys").val(),
                level: 2,
                objStr: $("#MultiLevelOptions").val()
            };
        } else {
            postData = {
                code: $("#diyProvinces").val(),
                subcode: $("#diyCitys").val(),
                level: 3,
                objStr: $("#MultiLevelOptions").val()
            };
        }

        if (childName !== "") {
            $("#s2id_" + obj + "s").find('.select2-chosen').text(childName);
        }
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetDiyListByCode"),
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.Data.List, function (i, item) {
                        if (item.Name == childName) {
                            optionStr += "<option value='" + item.Code + "' selected>" + item.Name + "</option>";
                            $("#" + obj).val(item.Name);
                            $("#" + obj + "ID").val(item.Code);
                        }
                        else {
                            optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                        }
                        $("#" + obj + "s").html(optionStr);
                    });
                }
            }
        });
    }

    function diyProvinceChange() {
        if ($("#diyProvince").val() == undefined || $("#diyProvince").val() == "") {
            $("#diyProvincialAreas").val('');
        } else {
            var remark = '{"ProvinceID":"' + $("#diyProvinceID").val() + '","CityID":"' + ($("#diyCityID").val() == undefined || $("#diyCityID").val() == "" ? 0 : $("#diyCityID").val()) + '","DistrictsID":"' + ($("#diyDistrictID").val() == undefined || $("#diyDistrictID").val() == "" ? 0 : $("#diyDistrictID").val()) + '","Province":"' + $("#diyProvince").val() + '","City":"' + $("#diyCity").val() + '","Districts":"' + $("#diyDistrict").val() + '"}';
            $("#diyProvincialAreas").val(remark);
        }
    }

    var changeDiyCityDefault = function (value) {
        $("#diyCityID").val(value);

        var optionStr = "";
        var districtName = $("#diyDistrict").val();
        $("#s2id_diyDistricts").find('.select2-chosen').text("请选择");
        $("#diyDistrictsID").val("");
        $("#diyDistricts").html("");
        var postData = {
            code: $("#diyProvinces").val(),
            subcode: value,
            level: 3,
            objStr: $("#MultiLevelOptions").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetDiyListByCode"),
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.Data.List,
                        function (j, item) {
                            if (item.Name == districtName) {
                                optionStr += "<option value='" +
                                    item.Code +
                                    "' selected>" +
                                    item.Name +
                                    "</option>";
                                $("#diyDistrict").val(item.Name);
                                $("#diyDistrictID").val(item.Code);
                            } else {
                                if (j == 0) {
                                    optionStr += "<option value='" +
                                        item.Code +
                                        "' selected>" +
                                        item.Name +
                                        "</option>";
                                    $("#diyDistrict").val(item.Name);
                                    $("#diyDistrictID").val(item.Code);
                                    $("#s2id_diyDistricts").find('.select2-chosen').text(item.Name);
                                    diyProvinceChange();
                                } else {
                                    optionStr += "<option value='" + item.Code + "'>" + item.Name + "</option>";
                                }
                            }
                            $("#diyDistricts").html(optionStr);
                        });
                }
            }
        });

        $("#diyDistricts").html("");
        $("#diyDistricts").val("");
        $("#diyDistrict").val("");
        diyProvinceChange();
    }

    $("#MultiLevelOptions").change(function () {
        $("#lblMultiLeveloptips").text("");
        var op = $("#MultiLevelOptions").val();
        if (op.length == 0) {
            $("#lblMultiLeveloptips").text("请输入选项！");
            return;
        } else {
            if (!IsJSON(op)) {
                $("#lblMultiLeveloptips").text("请输入正确的Json格式！");
                return;
            }
        }

        $("#s2id_diyProvinces").find('.select2-chosen').text("请选择");
        $("#diyProvincialAreas").val("");
        $("#diyProvince").val("");
        $("#diyProvinceID").val("");
        $("#s2id_diyCitys").find('.select2-chosen').text("");
        $("#diyCitys").html("");
        $("#diyCity").val("");
        $("#diyCityID").val("");
        $("#s2id_diyDistricts").find('.select2-chosen').text("");
        $("#diyDistricts").html("");
        $("#diyDistrict").val("");
        $("#diyDistrictID").val("");
        initDiyProCityArea("diyProvince");
    });
    ////////////////////////////////// 多级选项 End ////////////////////////////////////////////


    ////////////////////////////////// 省市区选项 Start ////////////////////////////////////////////

    //编辑省市区选项
    var changeProCityAreaOptions = function (item) {
        var itemSpan = $(item).parent("td").find("span");
        var isDefault = $(itemSpan).attr("Data-IsDefault");
        if (isDefault != undefined &&isDefault.toLowerCase() == "true") {
            $("#yesProCityAreaDefault").attr("checked", true);
            $("#yesProCityAreaDefault").parent("span").addClass("checked");
            $("#noProCityAreaDefault").remove("checked");
            $("#noProCityAreaDefault").parent("span").removeClass("checked");
        } else {
            $("#noProCityAreaDefault").attr("checked", true);
            $("#noProCityAreaDefault").parent("span").addClass("checked");
            $("#yesProCityAreaDefault").remove("checked");
            $("#yesProCityAreaDefault").parent("span").removeClass("checked");
        }
        $("#ProvincialAreas").val("");
        $("#Province").val("");
        $("#ProvinceID").val("");
        $("#City").val("");
        $("#CityID").val("");
        $("#District").val("");
        $("#DistrictID").val("");

        var isDefaultValue = $(itemSpan).attr("Data-IsDefaultValue");
        //isDefaultValue = '{"ProvinceID":430000,"CityID":430100,"DistrictsID":430103,"Province":"湖南省","City":"长沙市","Districts":"天心区"}';
        $("#ProvincialAreas").val("");

        if (isDefaultValue != "" && isDefaultValue != undefined) {
            var areasObj = eval('(' + isDefaultValue + ')');
            if (areasObj.ProvinceID != "" && areasObj.ProvinceID != undefined) {
                $("#Province").val(areasObj.Province);
                $("#ProvinceID").val(areasObj.ProvinceID);
                $("#selProvinces").val(areasObj.ProvinceID).trigger("change");
                initProCityArea(areasObj.ProvinceID, "City");
            }
            if (areasObj.CityID != "" && areasObj.CityID != undefined) {
                $("#City").val(areasObj.City);
                $("#CityID").val(areasObj.CityID);
                $("#selCitys").val(areasObj.CityID).trigger("change");
                initProCityArea(areasObj.CityID, "District");
            }
            if (areasObj.DistrictsID != "" && areasObj.DistrictsID != undefined) {
                $("#District").val(areasObj.Districts);
                $("#DistrictID").val(areasObj.DistrictsID);
                $("#selDistricts").val(areasObj.DistrictsID).trigger("change");
            }
            $("#ProvincialAreas").val(isDefaultValue);
        }

        $("#divProCityAreaOptions").modal("show");
        optionsitem = item;
    }
    //确认省市区选项
    $("#btnSaveProCityAreaOptions").click(function () {

        if (optionsitem != null) {
            $(optionsitem).parent("td").find("span").attr("Data-IsDefault", $("input[name='IsProCityAreaDefaultValue']:checked").val());
            $(optionsitem).parent("td").find("span").attr("Data-IsDefaultValue", $("#ProvincialAreas").val());
            optionsitem = null;
        }
        $("#divProCityAreaOptions").modal("hide");
    })

    $('#selProvinces').change(function () {
        $("#ProvinceID").val($(this).val());
        if ($("#selProvinces option:selected").val() != "") {
            $("#Province").val($("#selProvinces option:selected").text());
        } else {
            $("#Province").val("");
        }

        //$("#Province").valid();

        var optionStr = "";
        var districtName = $("#City").val();
        $("#s2id_selCitys").find('.select2-chosen').text("请选择");
        $("#s2id_selDistricts").find('.select2-chosen').text("请选择");
        var postData = {
            parentId: $("#selProvinces").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.Data.List,
                        function (i, item) {
                            if (item.Name == districtName) {
                                optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                $("#City").val(item.Name);
                                $("#CityID").val(item.Id);
                            } else {
                                optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                            }
                            $("#selCitys").html(optionStr);
                            $("#selDistricts").html("");
                            $("#District").val("");
                            $("#DistrictsID").val("");
                        });
                }
            }
        });
        $("#selCitys").val("");
        $("#City").val("");
        ProvinceChange();
    });
    $('#selCitys').change(function () {
        $("#CityID").val($(this).val());
        if ($("#selCitys option:selected").val() != "") {
            $("#City").val($("#selCitys option:selected").text());
        } else {
            $("#City").val("");
        }

        //$("#City").valid();

        var optionStr = "";
        var districtName = $("#District").val();
        $("#s2id_selDistricts").find('.select2-chosen').text("请选择");
        var postData = {
            parentId: $("#selCitys").val()
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
            success: function (res) {
                if (res != null && res != "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.Data.List,
                        function (i, item) {
                            if (item.Name == districtName) {
                                optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                $("#District").val(item.Name);
                                $("#DistrictsID").val(item.Id);
                            } else {
                                optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                            }
                            $("#selDistricts").html(optionStr);
                        });
                }
            }
        });
        $("#selDistricts").html("");
        $("#selDistricts").val("");
        $("#District").val("");
        ProvinceChange();
    });
    $('#selDistricts').change(function () {
        if ($("#selDistricts option:selected").val() != "") {
            $("#District").val($("#selDistricts option:selected").text());
            $("#DistrictID").val($(this).val());

            $("#ProvincialAreas").val();
        } else {
            $("#District").val("");
            $("#DistrictID").val("");
        }
        ProvinceChange();
    });

    var initProCityArea = function (parentid, obj) {
        var optionStr = "";
        var childName = $("#" + obj).val();

        var postData = {
            parentId: parentid
        };
        if (childName !== "") {
            $("#s2id_" + obj).find('.select2-chosen').text(childName);
        }
        $.ajax({
            type: "POST",
            async: false,
            data: postData,
            url: mpGlobalUtils.createRequestPath("/Service/GetRegionListByParentId"),
            success: function (res) {
                if (res !== null && res !== "") {
                    optionStr = "<option value=''>请选择</option>";
                    $.each(res.Data.List,
                        function (i, item) {
                            if (item.Name == childName) {
                                optionStr += "<option value='" + item.Id + "' selected>" + item.Name + "</option>";
                                $("#" + obj).val(item.Name);
                                $("#" + obj + "ID").val(item.Id);
                            } else {
                                optionStr += "<option value='" + item.Id + "'>" + item.Name + "</option>";
                            }
                            $("#sel" + obj + "s").html(optionStr);
                        });
                }
            }
        });
    };
    function ProvinceChange() {
        if ($("#Province").val() == undefined || $("#Province").val() == "" || $("#City").val() == undefined || $("#City").val() == "" || $("#District").val() == undefined || $("#District").val() == "") {
            $("#ProvincialAreas").val("");
        } else {
            var remark = '{"ProvinceID":' + $("#ProvinceID").val() + ',"CityID":' + $("#CityID").val() + ',"DistrictsID":' + $("#DistrictID").val() + ',"Province":"' + $("#Province").val() + '","City":"' + $("#City").val() + '","Districts":"' + $("#District").val() + '"}';
            $("#ProvincialAreas").val(remark);
        }

    }
    ////////////////////////////////// 省市区选项 End ////////////////////////////////////////////
    //编辑日期选项
    var changeDatepickerOptions = function (item) {
        var itemSpan = $(item).parent("td").find("span");
        var isDefault = $(itemSpan).attr("Data-IsDefault");
        if (isDefault != undefined &&isDefault.toLowerCase() == "true") {
            $("#yesDatepickerDefault").attr("checked", true);
            $("#yesDatepickerDefault").parent("span").addClass("checked");
            $("#noDatepickerDefault").remove("checked");
            $("#noDatepickerDefault").parent("span").removeClass("checked");
        } else {
            $("#noDatepickerDefault").attr("checked", true);
            $("#noDatepickerDefault").parent("span").addClass("checked");
            $("#yesDatepickerDefault").remove("checked");
            $("#yesDatepickerDefault").parent("span").removeClass("checked");
        }

        $("#txtDatepickerDefault").val("");

        var isDefaultValue = $(itemSpan).attr("Data-IsDefaultValue");

        if (isDefaultValue != "" && isDefaultValue != undefined) {
            $("#txtDatepickerDefault").val(isDefaultValue);
        }

        $("#divDatepickerOptions").modal("show");
        optionsitem = item;
    }
    //确认日期选项
    $("#btnSaveDatepickerOptions").click(function () {

        if (optionsitem != null) {
            $(optionsitem).parent("td").find("span").attr("Data-IsDefault", $("input[name='IsDatepickerDefaultValue']:checked").val());
            $(optionsitem).parent("td").find("span").attr("Data-IsDefaultValue", $("#txtDatepickerDefault").val());
            optionsitem = null;
        }
        $("#divDatepickerOptions").modal("hide");
    })

    function unique(arr) {
        var result = [], hash = {};
        for (var i = 0, elem; (elem = arr[i]) != null; i++) {
            if (!hash[elem.toLowerCase()]) {
                result.push(elem);
                hash[elem.toLowerCase()] = true;
            }
        }
        return result;
    }

    //检查字段重复
    function valFields1(formid) {
        var tip = "";
        //字段间不能重复
        var arr = [];
        $("#" + formid).find("tbody tr").each(function (i, ivalue) {
            if ($.inArray($(ivalue).find("td:eq(1) select").val(), arr) == -1) {
                arr.push($(ivalue).find("td:eq(1) select").val());
            } else {
                tip += $(ivalue).find("td:eq(1) select").find("option:selected").text() + " ";
            }
        });
        return tip;
    }
    function valFields2() {
        var tip = "";
        //开卡字段和个人资料不能重复
        $("#cardfieldform").find("tbody tr").each(function (i, ivalue) {
            $("#profilefieldform").find("tbody tr").each(function (j, jvalue) {
                if ($(ivalue).find("td:eq(1) select").val() == $(jvalue).find("td:eq(1) select").val()) {
                    tip += $(ivalue).find("td:eq(1) select").find("option:selected").text() + " ";
                }
            });
        });
        return tip;
    }
    //单选多选的选项不能为空
    function valFields3(formid) {
        var tip = "";
        $("#" + formid).find("tbody tr").each(function (i, ivalue) {
            if ($(ivalue).find("td:eq(4) select").val() == 5 || $(ivalue).find("td:eq(4) select").val() == 7) {
                if ($(ivalue).find("td:eq(5) span").html() == "" || $(ivalue).find("td:eq(5) span").html() == "--") {
                    tip += $(ivalue).find("td:eq(1) select").find("option:selected").text() + " ";
                }
            }
        });
        return tip;
    }

    var handleForm = function () {
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);

        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
            },

            messages: {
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

        var error1 = $('.alert-danger', form1);
        var success1 = $('.alert-success', form1);

        form1.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
            },

            messages: {
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success1.hide();
                error1.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            //unhighlight: function (element) { // revert the change done by hightlight
            //    $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            //},
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form1) {
                success1.show();
                error1.hide();
            }

        });

        var error2 = $('.alert-danger', form2);
        var success2 = $('.alert-success', form2);

        form2.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
            },

            messages: {
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success2.hide();
                error2.show();
            },
            highlight: function (element) { // hightlight error inputs
                $(element).closest('.form-group').addClass('has-error'); // set error class to the control group
            },
            //unhighlight: function (element) { // revert the change done by hightlight
            //    $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            //},
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form2) {
                success2.show();
                error2.hide();
            }

        });


        App.uploadifive("LogoUploadify", "上传", 56, 25, "divQueueForUploadify", App.img_folder, App.UpLoadType.File, function () {
            if (arguments[3] != null && arguments[2] != null) {
                var resJSON = eval('(' + arguments[3] + ')');
                if (resJSON.err == '') {
                    //var upUrl = App.UploadBaseURL + "/" + App.img_folder + "/" + resJSON.filePath;
                    var upUrl = App.ImgBaseURL + App.img_folder + "/" + resJSON.fileGuid + "." + resJSON.fileType;
                    App.imgLoad(upUrl, function (pw, ph) {
                        if (pw > 32 || ph > 32) {
                            var tips = MpTools.getUploadPhotoTips(1, 32, 32, 4, true);
                            window.alert(tips);
                            return false;
                        }
                        $("#imgLogo").attr("src", App.ImgBaseURL + "/" + App.img_folder + "/" + App.getNewImage(App.img_folder + "/" + resJSON.filePath, 500, 1));
                        $("#Logo").val(App.img_folder + "/" + resJSON.filePath);
                    });
                }
                else {
                    window.alert(resJSON.err);
                }
            }
        });

        //上传图片提示文案
        var tips = MpTools.getUploadPhotoTips(1, 32, 32, 4);
        $("#spanTips_Photo").html(tips);

        $('.date-picker').datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            language: 'cn',
            clearBtn: true
        });
    }

    var inittooltips = function () {
        $("[data-toggle='tooltip']").tooltip();
    }

    return {
        init: function (settinglistarr) {
            handleForm();
            MallCardFieldsSettingList = settinglistarr;
            window.delItem = delItem;
            window.addCardField = addCardField;
            window.sortItemUp = sortItemUp;
            window.sortItemDown = sortItemDown;
            window.changeLogo = changeLogo;
            window.changeIsDisplay = changeIsDisplay;
            //window.changeOptions = changeOptions;
            window.changeFieldName = changeFieldName;
            window.changeFieldType = changeFieldType;
            window.changeSingleOptions = changeSingleOptions;
            window.changeManyOptions = changeManyOptions;
            window.changeMultiLevelOptions = changeMultiLevelOptions;
            window.changeProCityAreaOptions = changeProCityAreaOptions;
            window.changeDatepickerOptions = changeDatepickerOptions;
            window.changeCredentialsOptions = changeCredentialsOptions;
            validInit('cardfieldform');
            validInit('profilefieldform');
            validInit('mustfieldform');
            inittooltips();
            //fixedTableColumn('', '', 2);
            //$(".dataTables_empty").parents("tr").remove();
        }
    };
}();


var CardEditor = function () {

    var form = $('#formMallCardEdit');

    //已选择字段集合
    var FieldIDList = "";
    //字段集合
    var FieldList = {};
    //加载开卡字段数据
    var LoadField = function (settinglist, requiredlsit) {
        var html = "";
        var checkhtml = "";
        FieldList = settinglist;
        //是否选中
        var isCheck = false;
        //循环组装数据
        $(FieldList).each(function (index, item) {
            //判断是否为修改时的初始化
            if (jQuery.isEmptyObject(requiredlsit)) {
                html += "<option value='" + item.Name + "'>" + item.Desc + "</option>";
            } else {
                //判断当前商户是否为已经选择过的
                $(requiredlsit).each(function (index2, item2) {
                    if (item2.Name == item.Name) {
                        isCheck = true;
                        FieldIDList += item2.Name + ",";
                        //判断是否选中
                        if (item2.IsMust == "true") {
                            checkhtml += "<li id=\"" + item2.Name + "li\" sort=\"" + item2.Sort + "\" style=\"padding:2px 0px 1px 383px;border-bottom:1px #eee solid\"><input id=\"" + item2.Name + "check\" data=\"" + item2.Name + "\" type=\"checkbox\" checked=\"checked\"/></li>";
                        } else {
                            checkhtml += "<li id=\"" + item2.Name + "li\" sort=\"" + item2.Sort + "\" style=\"padding:2px 0px 1px 383px;border-bottom:1px #eee solid\"><input id=\"" + item2.Name + "check\" data=\"" + item2.Name + "\" type=\"checkbox\" /></li>";
                        }

                    }
                });
                //判断当前商户是否需要设置为选中状态
                if (isCheck) {
                    html += "<option value='" + item.Name + "' selected>" + item.Desc + "</option>";
                    isCheck = false;
                } else {
                    html += "<option value='" + item.Name + "'>" + item.Desc + "</option>";
                }
            }
        });

        $("#dll_Shop").html(html);
        //初始化商户选择控件
        $('#dll_Shop').multiSelect({
            selectableOptgroup: true,
            afterInit: function (ms) {
                var that = this,
                    $selectableSearch = that.$selectableUl.prev(),
                    $selectionSearch = that.$selectionUl.prev(),
                    selectableSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selectable:not(.ms-selected)',
                    selectionSearchString = '#' + that.$container.attr('id') + ' .ms-elem-selection.ms-selected';

                that.qs1 = $selectableSearch.quicksearch(selectableSearchString)
                    .on('keydown', function (e) {
                        if (e.which === 40) {
                            that.$selectableUl.focus();
                            return false;
                        }
                    });

                that.qs2 = $selectionSearch.quicksearch(selectionSearchString)
                    .on('keydown', function (e) {
                        if (e.which == 40) {
                            that.$selectionUl.focus();
                            return false;
                        }
                    });
                $("#ms-dll_Shop").css("float", "left");
                $("#divopencard").append("<div id=\"checkdiv\" class=\"ms-selection\"><ul id=\"checkul\" class=\"ms-list\"></ul></div>");
                $("#checkdiv").css("border", "1px solid #ccc").css("width", "410px").css("height", "200px");
                $("#checkul").append(checkhtml);
            },
            afterSelect: function (t) {
                this.qs1.cache();
                this.qs2.cache();
                //取得商户ID，存入集合
                FieldIDList += t + ",";
                GetSort(t);
                $("#checkul").append("<li id=\"" + t + "li\" sort=\"" + sort + "\" style=\"padding:2px 0px 1px 383px;border-bottom:1px #eee solid\"><input id=\"" + t + "check\" data=\"" + t + "\" type=\"checkbox\" /></li>");
                LiSort();
            },
            afterDeselect: function (t) {
                this.qs1.cache();
                this.qs2.cache();
                //取得商户ID，移出集合
                FieldIDList = FieldIDList.replace(t + ",", "");
                var li = "#" + t + "li";
                $(li).remove();
                LiSort();
            }
        });


    };
    //获取排序的序号
    var sort;
    function GetSort(t) {
        $(FieldList).each(function (index, item) {
            if (item.Name == t) {
                sort = item.Sort;
                return false;
            }
        })
    }

    //重新排序
    function LiSort() {
        var arr = [];
        $("#checkul").children().each(function () {
            arr.push($(this));
        });
        arr.sort(function (a, b) {
            var sa = $(a).attr("Sort");
            var sb = $(b).attr("Sort");
            return parseInt(sa) - parseInt(sb);
        });
        $("#checkul").children().remove();
        for (var i = 0; i < arr.length; i++) {
            $("#checkul").append(arr[i]);
        }
    }

    //新增、编辑-单项目
    var postData = function (mid) {
        if (form.validate().form()) {
            var formData = form.serializeObject();
            //formData.MallName = $("#MallID").find("option:selected").text();
            formData.MallID = mid;
            //if (FieldIDList.lastIndexOf(',') > -1) {
            //    FieldIDList = FieldIDList.substring(0, FieldIDList.length - 1);
            //}
            //if (FieldIDList.length > 0) {
            //    formData.FieldIDList = FieldIDList.split(',');
            //}
            //else {
            //    formData.FieldIDList = [];
            //}
            var pageContent = $('form');
            App.blockUI(pageContent, false);
        }
        //if (formData.HaveAppPassword == "on") {
        //    formData.HaveAppPassword = true;
        //}
        //else {
        //    formData.HaveAppPassword = false;
        //};
        //if (formData.IsThirdCRM == "on") {
        //    formData.IsThirdCRM = true;
        //    if (formData.IsChangeMallCard == "on") {
        //        formData.IsChangeMallCard = true;
        //    }
        //    else {
        //        formData.IsChangeMallCard = false;
        //    }
        //}
        //else {
        //    formData.IsThirdCRM = false;
        //}
        //if (formData.IsUnbindMallCard == "on") {
        //    formData.IsUnbindMallCard = true;
        //}
        //else {
        //    formData.IsUnbindMallCard = false;
        //}
        //if (formData.IsOpenCard == "on") {
        //    formData.IsOpenCard = true;
        //}
        //else {
        //    formData.IsOpenCard = false;
        //}
        //if (formData.IsBingMallCard == "on") {
        //    formData.IsBingMallCard = true;
        //}
        //else {
        //    formData.IsBingMallCard = false;
        //}
        //if (formData.IsWXOpenCard == "on") {
        //    formData.IsWXOpenCard = true;
        //}
        //else {
        //    formData.IsWXOpenCard = false;
        //}
        //if (formData.IsRegisterOpenCard == "on") {
        //    formData.IsRegisterOpenCard = true;
        //}
        //else {
        //    formData.IsRegisterOpenCard = false;
        //}
        if (formData.IsDefaultUserAgreementContent == "on") {
            formData.IsDefaultUserAgreementContent = true;
        }
        else {
            formData.IsDefaultUserAgreementContent = false;
        }

        //var fieldcheckedarr = [];
        //$("#checkul input:checkbox:checked").each(function (index, item) {
        //    var dd = $(this).attr("data");
        //    fieldcheckedarr.push(dd);
        //});
        //var idlist = JSON.stringify(formData.FieldIDList);
        //delete formData.FieldIDList;
        //delete formData.dll_Shop;
        var reqData = {
            settingInfo: JSON.stringify(formData),
            //fieldidList: idlist,
            //fieldCheckList: JSON.stringify(fieldcheckedarr)
        };

        $.ajax({
            type: "POST",
            data: reqData,
            url: CallUrl.clientUserUrl + "/Service/SaveCardConfig?mallID=" + $("#MallID").val(),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success == true) {
                    App.showTips("保存成功");
                    setTimeout(function () {
                        //window.location.reload();
                    }, 2000);
                } else {
                    App.showTips("保存失败," + res.Message);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('保存失败，请重试!');
            }
        });
    }


    var handleBasicInfo = function () {
        // 注册 NotEqualsZero
        //jQuery.validator.addMethod("NotEquals", function (value, element, params) {
        //    return value != params;
        //});
        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                //MallID: {
                //    NotEquals: 0
                //},
            },

            messages: {
                //MallID: {
                //    NotEquals: "请选择项目名称"
                //},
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
            },
        });

        $('#UserAgreementContent').xheditor({
            tools: 'skin1',
            loadCSS: Menu.$SiteDomain_Res + "libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!" + Menu.$SiteDomain_Res + "libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });



        $("#IsDefaultUserAgreementContent").change(function () {
            if ($(this).is(":checked")) {
                $("#UserAgreementContent").xheditor().setSource($("#defaultUserAgreementContentDiv").html());
            } else {
                $("#UserAgreementContent").xheditor().setSource("");
            }
        });
        //$('#btnSave').click(function () {
        //    postData();
        //});
    }

    ///是否启用第三方会员系统
    var changeThirdCRM = function () {
        if ($("#IsThirdCRM").is(":checked")) {
            $("#divchange").slideDown();
            //开通第三方会员系统 微信关注及开卡不可用
            $("#IsWXOpenCard").attr("checked", false);
            $("#IsWXOpenCard").parent().removeClass("switch-on").addClass("switch-off");
            $("#divIsWXOpenCard").hide();
            //----
            if ($("#IsOpenCard").is(":checked")) {
                $("#divIsRegisterOpenCard").show();
            } else {
                $("#divIsRegisterOpenCard").hide();
            }

        } else {
            $("#divchange").slideUp();
            $("#IsChangeMallCard").attr("checked", false);
            $("#IsChangeMallCard").parent().removeClass("switch-on").addClass("switch-off");
            $("#IsOpenCard").attr("checked", false);
            $("#IsOpenCard").parent().removeClass("switch-on").addClass("switch-off");
            $("#IsBingMallCard").attr("checked", false);
            $("#IsBingMallCard").parent().removeClass("switch-on").addClass("switch-off");
            //开通第三方会员系统 微信关注及开卡不可用
            $("#divIsWXOpenCard").show();
            //---
            $("#divIsRegisterOpenCard").show();
        }
    }

    //是否支持开卡
    var changeOpenCard = function () {
        if ($("#IsThirdCRM").is(":checked") && !$("#IsOpenCard").is(":checked")) {
            $("#IsRegisterOpenCard").attr("checked", false);
            $("#IsRegisterOpenCard").parent().removeClass("switch-on").addClass("switch-off");
            $("#divIsRegisterOpenCard").hide();
        } else {
            $("#divIsRegisterOpenCard").show();
        }
    }

    return {
        //main function to initiate the module
        init: function () {
            handleBasicInfo();
            //LoadField(settinglist, requiredlsit);
            window.PostMallCardSettingData = postData;
            //$("#IsThirdCRM").change(function () {
            //    changeThirdCRM();
            //});
            //changeThirdCRM();
            //$("#IsOpenCard").change(function () {
            //    changeOpenCard();
            //});
            //changeOpenCard();
        }
    };

}();
var List = function () {
    var form = $('#fieldform');

    //添加项
    var addField = function (table) {
        var newRowID = $('#' + table + ' tbody tr').length;

        var FieldSort_newRowID = "FieldSort_" + newRowID;
        var FieldAmount_newRowID = "FieldAmount_" + newRowID;
        var FieldValueNumber_newRowID = "FieldValueNumber_" + newRowID;


        var thtml = '<tr>';
        thtml += '<td><div class="form-group" style="margin:0"><input name="' + FieldAmount_newRowID + '" type="text" placeholder="券规则ID" class="form-control" value="" entity_id=""></div></td>';
        thtml += '<td><a href="javascript:void(0)" class="btn default purple" onclick="delItem(this)"><i class="icon-remove"></i>删除</a></td></tr>';
        $('#' + table + ' tbody').append(thtml);


        //var addtr = $('#' + formid + ' tbody').find("tr:last");
        //validFieldName($(addtr).find("[name='" + FieldName_newRowID + "']"));
        //validFieldDesc($(addtr).find("[name='" + FieldDesc_newRowID + "']"));
        //validEntryType($(addtr).find("[name='" + FieldType_newRowID + "']"));
        //if (formid == "cardfieldform") {
        //    validIsCard($(addtr).find("[name='" + IsCard_newRowID + "']"));
        //}
        //validIsMust($(addtr).find("[name='" + IsMust_newRowID + "']"));
        //if (formid != "mustfieldform") {
        //    validIsModify($(addtr).find("[name='" + IsModify_newRowID + "']"));
        //}
        //validMinLength($(addtr).find("[name='" + MinLength_newRowID + "']"));
        //validMaxLength($(addtr).find("[name='" + MaxLength_newRowID + "']"));

        //SetArrow(formid);
        //SetSort(formid);
        ////$("select[name='" + FieldName_newRowID + "']").select2({});
    };

    //删除
    var delItem = function (item) {
        //if (confirm("确认要删除该条数据？")) {
        var formid = $(item).parents("table").attr("id");
        $(item).parent("td").parent("tr").remove();
        //SetArrow(formid);
        //SetSort(formid);
        //}
    }

    ////向上排序
    //var sortItemUp = function (item) {
    //    var $tr = $(item).parents("tr");
    //    if ($tr.index() != 0) {
    //        $tr.prev().before($tr);
    //        var formid = $(item).parents("form").attr("id");
    //        SetArrow(formid);
    //        SetSort(formid);
    //    }

    //}

    ////向下排序
    //var sortItemDown = function (item) {
    //    var trLength = $(item).parents("tbody").children().length;
    //    var $tr = $(item).parents("tr");
    //    if ($tr.index() != trLength - 1) {
    //        $tr.next().after($tr);
    //        var formid = $(item).parents("form").attr("id");
    //        SetArrow(formid);
    //        SetSort(formid);
    //    }
    //}

    ////设置箭头状态
    //function SetArrow(formid) {
    //    var length = $("#" + formid).find("tbody tr").length;
    //    $("#" + formid).find("tbody tr").each(function (i, value) {
    //        if (i == 0) {
    //            $(value).find("[name='SortUp']").attr("disabled", true);
    //        } else {
    //            $(value).find("[name='SortUp']").attr("disabled", false);
    //        }
    //        if (i == length - 1) {
    //            $(value).find("[name='SortDown']").attr("disabled", true);
    //        } else {
    //            $(value).find("[name='SortDown']").attr("disabled", false);
    //        }
    //    });
    //}

    ////设置顺序
    //function SetSort(formid) {
    //    $("#" + formid).find("tbody tr").each(function (i, value) {
    //        $(value).find("td:eq(0) input").val(i + 1);
    //    });
    //}

    //保存
    var saveInfo = function () {
        var fielddata = [], fielddata1 = [];
        var checked = true;
        $.each($('#RuleIdsLteMinutes tbody tr'), function (i, o) {
            var v = $(o).find("td:eq(0) input").val();
            if (v != "") {
                if ($.inArray(v, fielddata) >= 0) {
                    App.showTips(v + " 有重复", 5000);
                    checked = false;
                    return false;
                }
                fielddata.push(v);
            }
        });
        if (!checked) { return false; }
        $.each($('#RuleIdsGtMinutes tbody tr'), function (i, o) {
            var v = $(o).find("td:eq(0) input").val();
            if (v != "") {
                if ($.inArray(v, fielddata1) >= 0) {
                    App.showTips(v + " 有重复", 5000);
                    checked = false;
                    return false;
                }
                fielddata1.push(v);
            }
        });
        if (!checked) { return false; }
        if (form.validate().form()) {
            var pageContent = $('#divcontent');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();

            //券规则配置
            formData.CouponLimitType = $("input[name='CouponLimitType']:checked").val();
            formData.RuleIdsLteMinutes = fielddata;
            formData.RuleIdsGtMinutes = fielddata1;

            //var cardfielddata = [];
            //$.each($('#cardfieldform tbody tr'), function (i, value) {
            //    if ($(value).find("td:eq(0) input").val() != "") {

            //        cardfielddata.push({
            //            MallID: $("#mallID").val(),
            //            RuleId: $(value).find("td:eq(0) input").val(),
            //            //Amount: $(value).find("td:eq(1) input").val(),
            //            //Coin: $(value).find("td:eq(2) input").val(),
            //            ID: $(value).find("td:eq(0) input").attr("entity_id"),
            //            //Desc: $(value).find("td:eq(2) input").val(),
            //            //Icon: $(value).find("td:eq(3) input").val(),
            //            //Type: $(value).find("td:eq(4) select").val(),
            //            //Options: $(value).find("td:eq(4) select").val() != undefined && ($(value).find("td:eq(4) select").val() == 5 || $(value).find("td:eq(4) select").val() == 7) ? $(value).find("td:eq(5) span").text() : "",
            //            //IsCard: $(value).find("td:eq(6) select").val() == "1" ? true : false,
            //            //IsMust: $(value).find("td:eq(7) select").val() == "1" ? true : false,
            //            //IsModify: $(value).find("td:eq(8) select").val() == "1" ? true : false,
            //            //MinLength: $(value).find("td:eq(9) input").val(),
            //            //MaxLength: $(value).find("td:eq(10) input").val(),
            //            //PlaceHolder: $(value).find("td:eq(11) input").val(),
            //            //Sort: $(value).find("td:eq(0) input").val(),
            //        })
            //    }
            //});

            //var cardfielddata1 = [];
            //$.each($('#cardfieldform1 tbody tr'), function (i, value) {
            //    cardfielddata1.push({
            //        DisplayOrder: $(value).find("td:eq(0) input").val(),
            //        Amount: $(value).find("td:eq(1) input").val(),
            //        Diamonds: $(value).find("td:eq(2) input").val(),
            //        ID: $(value).find("td:eq(1) input").attr("ruleID"),
            //        //Desc: $(value).find("td:eq(2) input").val(),
            //        //Icon: $(value).find("td:eq(3) input").val(),
            //        //Type: $(value).find("td:eq(4) select").val(),
            //        //Options: $(value).find("td:eq(4) select").val() != undefined && ($(value).find("td:eq(4) select").val() == 5 || $(value).find("td:eq(4) select").val() == 7) ? $(value).find("td:eq(5) span").text() : "",
            //        //IsCard: false,
            //        //IsMust: $(value).find("td:eq(7) select").val() == "1" ? true : false,
            //        //IsModify: $(value).find("td:eq(8) select").val() == "1" ? true : false,
            //        //MinLength: $(value).find("td:eq(9) input").val(),
            //        //MaxLength: $(value).find("td:eq(10) input").val(),
            //        //PlaceHolder: $(value).find("td:eq(11) input").val(),
            //        //Sort: $(value).find("td:eq(0) input").val(),
            //    })
            //});

            //var mustfielddata = [];
            //$.each($('#mustfieldform tbody tr'), function (i, value) {
            //    mustfielddata.push({
            //        ID: $(value).find("td:eq(0) input").val(),
            //        Name: $(value).find("td:eq(1) select").val(),
            //        Desc: $(value).find("td:eq(2) input").val(),
            //        Icon: $(value).find("td:eq(3) input").val(),
            //        Type: $(value).find("td:eq(4) select").val(),
            //        Options: $(value).find("td:eq(4) select").val() != undefined && ($(value).find("td:eq(4) select").val() == 5 || $(value).find("td:eq(4) select").val() == 7) ? $(value).find("td:eq(5) span").text() : "",
            //        IsCard: false,
            //        IsMust: $(value).find("td:eq(7) select").val() == "1" ? true : false,
            //        IsModify: false,
            //        MinLength: $(value).find("td:eq(9) input").val(),
            //        MaxLength: $(value).find("td:eq(10) input").val(),
            //        PlaceHolder: $(value).find("td:eq(11) input").val(),
            //        Sort: $(value).find("td:eq(0) input").val(),
            //    })
            //});

            //var rqData = "cardfielddata=" + JSON.stringify(cardfielddata);
            ////rqData += "&cardfielddata1=" + JSON.stringify(cardfielddata1);
            ////rqData += "&mustfielddata=" + JSON.stringify(mustfielddata);
            //rqData += "&ids=" + $("#ids").val();
            ////rqData += "&ids1=" + $("#ids1").val();
            var postData = {
                formData: JSON.stringify(formData)
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountManage/HqgParkCouponSave"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.m == 1) {
                            App.showTips("保存成功！", 1500, function () {
                                setTimeout(function () {
                                    //window.location.reload();
                                    location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List?mallID=" + $("#mallID").val() + "&groupid=6");
                                });
                            })
                        }
                        else {
                            $("#divErr").modal("show");
                            $("#divErr .modal-title").text(res.e);
                            if (res.d && res.d.sames) {
                                $("#divErr .showErr").text(res.d.sames);
                            }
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

    var handleForm = function () {

        var error = $('.alert-danger', form);
        var success = $('.alert-success', form);
        form.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                Minute: {
                    min: 0,
                    digits: true,
                },
                CouponUseNumber: {
                    //min: 1,
                    digits: true,
                    CouponUseNumberCheck: true,
                },
                CouponUseNumberEveryTime: {
                    digits: true,
                    CouponUseNumberEveryTimeCheck: true,
                }
            },

            messages: {
                Minute: {
                    min: "请输入大于等于0的整数",
                    digits: "请输入大于等于0的整数",
                },
                CouponUseNumber: {
                    //min: "请输入大于0的整数",
                    digits: "请输入大于0的整数",
                    CouponUseNumberCheck: "请输入大于0的整数",
                },
                CouponUseNumberEveryTime: {
                    //min: "请输入大于0的整数",
                    digits: "请输入大于0的整数",
                    CouponUseNumberEveryTimeCheck: "请输入大于0的整数",
                },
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

        jQuery.validator.addMethod("CouponUseNumberCheck", function (value, element) {
            if ($("input[name='CouponLimitType']:checked").val() == 1 && ($("#CouponUseNumber").val() == "0" || $("#CouponUseNumber").val().trim() == ""))
                return false;
            return true;
        }, "请输入大于0的整数");
        jQuery.validator.addMethod("CouponUseNumberEveryTimeCheck", function (value, element) {
            if ($("input[name='CouponLimitType']:checked").val() == 2 && ($("#CouponUseNumberEveryTime").val() == "0" || $("#CouponUseNumberEveryTime").val().trim() == ""))
                return false;
            return true;
        }, "请输入大于0的整数");

    }

    return {
        init: function () {
            handleForm();
            //SetArrow("cardfieldform");
            //SetArrow("cardfieldform1");

            window.addField = addField;
            window.delItem = delItem;
            //window.sortItemUp = sortItemUp;
            //window.sortItemDown = sortItemDown;

        },
        //ExportOpenUser: ExportOpenUser
    };
}();
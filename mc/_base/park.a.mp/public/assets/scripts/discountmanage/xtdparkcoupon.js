var CVL = {

    // url: Menu.siteUrl_CardVoucherMP + "/Service/AutoCompleteSuggestForCVR",
    url: App.currentDomainUrl + "api/coupon/Service/AutoCompleteSuggestForCVR",

    //临时记录ruleid，方便后面的查询快速查询
    selectRuleID: "",
    //完成券编号和券名称的自动补全,暂不考虑做更详细的封装
    initAutoComplete: function (complete) {
        complete.input.select2({
            ajax: {
                url: mpGlobalUtils.createRequestPath("/DiscountManage/AutoCompleteSuggestForCVR"),//complete.url,
                dataType: 'json',
                quietMillis: 250,
                delay: 250,
                type: "POST",
                data: function (params) {
                    console.log("params", params);
                    complete.textChanged && complete.textChanged(params);
                    return complete.data(params);
                },
                results: function (data, page) { // parse the results into the format expected by Select2.
                    // since we are using custom formatting functions we do not need to alter the remote JSON data
                    //这边一个注意事项：data中必须含有id的字段
                    return { results: data.d };
                },
                cache: true
            },
            //escapeMarkup: function (markup) { return markup; }, // let our custom formatter work
            minimumInputLength: 0,
            initSelection: function (element, callback) {
                // the input tag has a value attribute preloaded that points to a preselected repository's id
                // this function resolves that id attribute to an object that select2 can render
                // using its formatResult renderer - that way the repository name is shown preselected
                var id = $(element).val();
            },
            formatResult: complete.formatResult,
            formatSelection: complete.formatSelection,
            dropdownCssClass: "bigdrop", // apply css that makes the dropdown taller
            escapeMarkup: function (m) { return m; }, // we do not want to escape markup since we are displaying html in results
        });
    },
    //为当前页面初始化自动补全事件
    initAutoCompleteForPage: function (suffix) {

        //初始化券编号
        CVL.initAutoComplete({
            input: $("#txt_RN_" + suffix),
            url: CVL.url,
            data: function (params) {
                return {
                    fieldName: "Name",
                    fieldValue: params,
                    maxSelectSize: 10,
                    mallID: $("#mallID").val()
                };
            },
            formatResult: function (repo) {
                if (repo.id == "-1") {
                    if (repo.ruleno == "") {
                        return "【清空】";
                    }
                    return "搜索：" + repo.ruleno;
                }
                var markup = repo.ruleno + "[" + repo.name + "]";;
                return markup;
            },
            formatSelection: function (repo) {
                var markup = "";
                if (repo.id != "-1") {
                    markup = repo.ruleno + "[" + repo.name + "]";
                }
             
                $("#txt_RN_" + suffix).val(repo.ruleno);
                CVL.selectRuleID = repo.id;
                $("#txt_RN_" + suffix).attr("data-str", markup);
                return markup;
                //return repo.ruleno;
            }
        });
    },
}

var DiscountManage = function () {
    var form = $('#cardfieldform');

    //添加项
    var addField = function (i) {
        var newRowID = $('#item' + i + ' tbody tr').length;

        var FieldSort_newRowID = "FieldSort_" + newRowID;
        var FieldAmount_newRowID = "FieldAmount_" + newRowID;
        var FieldValueNumber_newRowID = "FieldValueNumber_" + newRowID;

        //var placeholder = formid == "cardfieldform" ? "等于XX金币" : "等于XX钻石";

        var thtml = '<tr>';
        //thtml += '<td><div class="form-group" style="margin:0"><div style="min-width:140px"><input id="txt_RN_' + i + '_' + newRowID + '" name="RN_' + i + '_' + newRowID + ' type="text" class="form-control js_input"></div></div></td>';
        thtml += '<td><div class="form-group" style="margin:0"><input name="' + FieldAmount_newRowID + '" type="text" placeholder="券规则ID" class="form-control" value="" entity_id="" autocomplete="off"></div></td>';
        thtml += '<td><a href="javascript:void(0)" class="btn default btn-xs purple" onclick="delItem(this)"><i class="icon-remove"></i>删除</a></td></tr>';
        $('#item' + i + ' tbody').append(thtml);

        //CVL.initAutoCompleteForPage(i + '_' + newRowID);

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
        //var formid = $(item).parents("form").attr("id");
        $(item).parent("td").parent("tr").remove();
        //SetArrow(formid);
        //SetSort(formid);
        //}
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

    //设置顺序
    function SetSort(formid) {
        $("#" + formid).find("tbody tr").each(function (i, value) {
            $(value).find("td:eq(0) input").val(i + 1);
        });
    }

    //保存
    var saveInfo = function () {
        var cardfielddata = [];
        var checked = true;
        $.each($(".fieldItem"), function (i, item) {
            console.log(item);
            var mallName = $(item).find(".park").text();
            var couponLimitType = $("input[name='CouponLimitType" + i + "']:checked").val();
            // 智选参数
            var CouponIsIntellegent = $("input[name='CouponIsIntellegent" + i + "']:checked").val() == 'on';
            var CouponCanExceed = $("input[name='CouponCanExceed" + i + "']:checked").val() == 'on';
            var IntellegentType = $("input[name='IntellegentType" + i + "']").val();

            // 智选参数
            var reg = /^[1-9]+[0-9]*$/;
            if (couponLimitType == "1") {
                if (!reg.test($("#CouponUseNumber" + i).val())) {
                    App.showTips(mallName + "：每日最多请输入大于0的整数", 5000);
                    checked = false;
                    return false;
                }
                if ($("#CouponUseNumberEveryTime" + i).val() != "" && !reg.test($("#CouponUseNumberEveryTime" + i).val())) {
                    $("#CouponUseNumberEveryTime" + i).val($("#CouponUseNumberEveryTime" + i).data("defvalue"));
                }
            } else if (couponLimitType == "2") {
                if (!reg.test($("#CouponUseNumberEveryTime" + i).val())) {
                    App.showTips(mallName + "：每次最多请输入大于0的整数", 5000);
                    checked = false;
                    return false;
                }
                if ($("#CouponUseNumber" + i).val() != "" && !reg.test($("#CouponUseNumber" + i).val())) {
                    $("#CouponUseNumber" + i).val($("#CouponUseNumber" + i).data("defvalue"));
                }
            }
            else {
                if ($("#CouponUseNumber" + i).val() != "" && !reg.test($("#CouponUseNumber" + i).val())) {
                    $("#CouponUseNumber" + i).val($("#CouponUseNumber" + i).data("defvalue"));
                }
                if ($("#CouponUseNumberEveryTime" + i).val() != "" && !reg.test($("#CouponUseNumberEveryTime" + i).val())) {
                    $("#CouponUseNumberEveryTime" + i).val($("#CouponUseNumberEveryTime" + i).data("defvalue"));
                }
            }

            cardfielddata.push({
                ID: $(item).find(".park").data("id"),
                MallID: $("#mallID").val(),
                ParkID: $(item).find(".park").data("pid"),
                CouponLimitType: couponLimitType,
                CouponUseNumber: $("#CouponUseNumber" + i).val(),
                CouponUseNumberEveryTime: $("#CouponUseNumberEveryTime" + i).val(),
                Type: 1,
                RuleIds: [],
                RuleString: [],
                CouponIsIntellegent: CouponIsIntellegent,
                CouponCanExceed: CouponCanExceed,
                IntellegentType: IntellegentType,
            })
            $.each($('#item' + i + ' tbody tr'), function (j, value) {
                //var $item = $(value).find("td:eq(0) input.js_input");
                //var v = $.trim($item.val()), str = $.trim($item.attr("data-str") || "");
                var v = $.trim($(value).find("td:eq(0) input").val());
                if (v != "") {
                    if ($.inArray(v, cardfielddata[i].RuleIds) >= 0) {
                        App.showTips(mallName + "：" + v + " 有重复", 5000);
                        checked = false;
                        return false;
                    }
                    //cardfielddata[i].RuleString.push(str);
                    cardfielddata[i].RuleIds.push(v);
                }
            });
            if (!checked) { return false; }
            //if (cardfielddata[i].RuleIds.length == 0) { App.showTips(mallName+"：请输入券规则ID", 5000); checked = false;return false; }
        })
        if (!checked) { return false; }
        //if (form.validate().form()) {
        var pageContent = $('#divcontent');
        App.blockUI(pageContent, false);

        // 表单数据
        //var formData = form.serializeObject();

        //券规则配置
        //formData.CouponLimitType = $("input[name='CouponLimitType']:checked").val();
        //formData.RuleIds = cardfielddata;
        //formData.Type = type;
        var postData = {
            formData: JSON.stringify(cardfielddata)
        };
        console.log(cardfielddata);

        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/XTDSaveParkCoupon"),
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
                        //App.showTips(res.err);
                    }
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("保存失败，请重试!");
            }
        });
        //}
    }

    $('#btnSave').click(function () {
        saveInfo();
    });

    var handleForm = function () {

        //券智选按钮事件
        $("[id^='CouponIsIntellegent-switch']").on("switch-change", function (e, data) {
            var index = e.currentTarget.dataset.index
            if (data.value) {
                $("#CouponCanExceed-wrap" + index).show();
            } else {
                $("#CouponCanExceed-wrap" + index).hide();
            }
        });
        //var error = $('.alert-danger', form);
        //var success = $('.alert-success', form);
        //form.validate({
        //    errorElement: 'span', //default input error message container
        //    errorClass: 'help-block', // default input error message class
        //    focusInvalid: true, // do not focus the last invalid input
        //    ignore: "",
        //    rules: {
        //        CouponUseNumber: {
        //            //min: 1,
        //            digits: true,
        //            CouponUseNumberCheck: true,
        //        },
        //        CouponUseNumberEveryTime: {
        //            digits: true,
        //            CouponUseNumberEveryTimeCheck: true,
        //        }
        //    },

        //    messages: {
        //        CouponUseNumber: {
        //            //min: "请输入大于0的整数",
        //            digits: "请输入大于0的整数",
        //            CouponUseNumberCheck: "请输入大于0的整数",
        //        },
        //        CouponUseNumberEveryTime: {
        //            //min: "请输入大于0的整数",
        //            digits: "请输入大于0的整数",
        //            CouponUseNumberEveryTimeCheck: "请输入大于0的整数",
        //        },
        //    },

        //    invalidHandler: function (event, validator) { //display error alert on form submit
        //        success.hide();
        //        error.show();
        //    },
        //    highlight: function (element) { // hightlight error inputs
        //        debugger
        //        $(element)
        //            .closest('.form-group').addClass('has-error'); // set error class to the control group
        //    },
        //    unhighlight: function (element) { // revert the change done by hightlight
        //        debugger
        //        $(element)
        //            .closest('.form-group').removeClass('has-error'); // set error class to the control group
        //    },
        //    success: function (label) {
        //        debugger
        //        label
        //            .closest('.form-group').removeClass('has-error'); // set success class to the control group
        //    },
        //    submitHandler: function (form) {
        //        success.show();
        //        error.hide();
        //    }
        //});

        //jQuery.validator.addMethod("MultiCouponUseNumberCheck", function (value, element) {
        //    if ($("input[name='MultiCouponLimitType']:checked").val() == 1 && ($("#MultiCouponUseNumber").val() == "" || $("#MultiCouponUseNumber").val() == "0"))
        //        return false;
        //    return true;
        //}, "请输入大于0的整数");
        //jQuery.validator.addMethod("CouponUseNumberCheck", function (value, element) {
        //    if ($("input[name='CouponLimitType']:checked").val() == 1 && ($("#CouponUseNumber").val() == "0" || $("#CouponUseNumber").val().trim() == ""))
        //        return false;
        //    return true;
        //}, "请输入大于0的整数");
        //jQuery.validator.addMethod("CouponUseNumberEveryTimeCheck", function (value, element) {
        //    if ($("input[name='CouponLimitType']:checked").val() == 2 && ($("#CouponUseNumberEveryTime").val() == "0" || $("#CouponUseNumberEveryTime").val().trim() == ""))
        //        return false;
        //    return true;
        //}, "请输入大于0的整数");

        //if ($("#txt_RN_0_1").length > 0) {
        //    CVL.initAutoCompleteForPage("0_1");
        //}
        //CVL.initAutoCompleteForPage("2");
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
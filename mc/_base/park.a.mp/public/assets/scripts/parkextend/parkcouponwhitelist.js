//var List = function () {

//    //获取分页列表
//    var getList = function (pageIndex) {

//        var pageContent = $('#divList');
//        App.blockUI(pageContent, false);

//        var postData = {
//            mallID: $("#mallID").val(),
//            //status: $("#status").val(),
//            keyword: $("#keyword").val(),
//            jsFunc: "ParkList.getList",
//            pageIndex: (pageIndex == null) ? 1 : pageIndex,
//            pageSize: App.PageSize
//        };

//        $.ajax({
//            type: "POST",
//            data: postData,
//            url: "/ParkExtend/ParkCouponWhiteListView",
//            success: function (res) {
//                App.unblockUI(pageContent);

//                if (res != null && res != "") {
//                    $('#divList').html(res);
//                } else {
//                    $('#divList').html("暂无数据");
//                }
//                fixedTableColumn();
//            },
//            error: function (res) {
//            }
//        });
//    }

//    //执行修改状态操作
//    var changeStatus = function (id, status) {

//        var rqData = {
//            id: id,
//            status: status
//        };

//        $.ajax({
//            type: "POST",
//            data: rqData,
//            url: "/ParkExtend/ChangeParkCouponWhiteStatus",
//            success: function (res) {
//                getList();
//            },
//            error: function (res) {
//                App.showTips('状态修改失败，请重试!');
//            }
//        });

//        $("#btnConfirm").unbind("click");
//    }

//    var add = function () {
//        $('#divAdd').modal('show');
//    }

//    var handle = function () {

//        $('#Keyword').keypress(function (e) {
//            if (e.which == 13) {
//                getList();
//            }
//        });

//        $("#btnSearch").click(function () {
//            getList();
//        });

//        $("#btnSave").click(function () {
//            var postData = {
//                mallID: $("#mallID").val(),
//                rules : $('#ruleId').val()
//            };

//            $.ajax({
//                type: "POST",
//                data: postData,
//                url: "/ParkExtend/DoEditParkCouponWhiteList",
//                success: function (res) {
//                    $('#divAdd').modal('hide');
//                    getList();
//                },
//                error: function (res) {
//                    App.showTips('修改失败，请重试!');
//                }
//            });


//        });
//    }

//    return {
//        //main function to initiate the module
//        init: function () {
//            handle();
//            getList();
//            window.changeStatus = changeStatus;
//            fixedTableColumn();
//        },

//        getList: getList,
//        add:add
//        //,showModal: showModal
//    };

//}();

var List = function () {
    var form = $('#cardfieldform');

    //添加项
    var addCardField = function (formid) {
        var newRowID = $('#' + formid + ' tbody tr').length;

        var FieldSort_newRowID = "FieldSort_" + newRowID;
        var FieldAmount_newRowID = "FieldAmount_" + newRowID;
        var FieldValueNumber_newRowID = "FieldValueNumber_" + newRowID;

        //var placeholder = formid == "cardfieldform" ? "等于XX金币" : "等于XX钻石";

        var thtml = '<tr>';
        thtml += '<td><div class="form-group" style="margin:0"><input name="' + FieldAmount_newRowID + '" type="text" placeholder="券规则ID" class="form-control" value="" entity_id=""></div></td>';
        thtml += '<td><a href="javascript:void(0)" class="btn default btn-xs purple" onclick="delItem(this)"><i class="icon-remove"></i>删除</a></td></tr>';
        $('#' + formid + ' tbody').append(thtml);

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
        var formid = $(item).parents("form").attr("id");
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
        $.each($('#cardfieldform tbody tr'), function (i, value) {
            var v = $(value).find("td:eq(0) input").val();
            if (v != "") {
                if ($.inArray(v, cardfielddata) >= 0) {
                    App.showTips(v + " 有重复", 5000);
                    checked = false;
                    return false;
                }
                cardfielddata.push(v)
            }
        });
        if (!checked) { return false; }
        //if (form.validate().form() && form1.validate().form() && form2.validate().form()) {
        if (form.validate().form()) {
            var pageContent = $('#divcontent');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();

            //券规则配置
            formData.MultiCouponLimitType = $("input[name='MultiCouponLimitType']:checked").val();
            formData.CouponLimitType = $("input[name='CouponLimitType']:checked").val();
            formData.RuleIds = cardfielddata;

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
                url: mpGlobalUtils.createRequestPath("/ParkExtend/SaveParkCouponWhiteList"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res && res.m === 1) {
                        if (res.e == 'success') {
                            App.showTips("保存成功！", 1500, function () {
                                setTimeout(function () {
                                    //window.location.reload();
                                    location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List?mallID=" + $("#mallID").val() + "&groupid=6");
                                });
                            })
                        }
                        else {
                            App.showTips(res.e);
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
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                MultiCouponUseNumber: {
                    //min: 1,
                    digits: true,
                    MultiCouponUseNumberCheck: true,
                },
                CouponUseNumber: {
                    //min: 1,
                    digits: true,
                    CouponUseNumberCheck: true,
                },
            },

            messages: {
                MultiCouponUseNumber: {
                    //min: "请输入大于0的整数",
                    digits: "请输入大于0的整数",
                    MultiCouponUseNumberCheck: "请输入大于0的整数",
                },
                CouponUseNumber: {
                    //min: "请输入大于0的整数",
                    digits: "请输入大于0的整数",
                    CouponUseNumberCheck: "请输入大于0的整数",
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

        jQuery.validator.addMethod("MultiCouponUseNumberCheck", function (value, element) {
            if ($("input[name='MultiCouponLimitType']:checked").val() == 1 && ($("#MultiCouponUseNumber").val() == "" || $("#MultiCouponUseNumber").val() == "0"))
                return false;
            return true;
        }, "请输入大于0的整数");
        jQuery.validator.addMethod("CouponUseNumberCheck", function (value, element) {
            if ($("input[name='CouponLimitType']:checked").val() == 1 && $("#CouponUseNumber").val() == "0")
                return false;
            return true;
        }, "请输入大于0的整数");
    }

    return {
        init: function () {
            handleForm();
            //SetArrow("cardfieldform");
            //SetArrow("cardfieldform1");

            window.addCardField = addCardField;
            window.delItem = delItem;
            //window.sortItemUp = sortItemUp;
            //window.sortItemDown = sortItemDown;

        },
        //ExportOpenUser: ExportOpenUser
    };
}();
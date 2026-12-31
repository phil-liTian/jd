var Edit = function () {
    var form = $('#cardfieldform');
    //保存
    var saveInfo = function () {

        if (form.validate().form()) {
            var pageContent = $('#divcontent');
            App.blockUI(pageContent, false);

            // 表单数据
            var formData = form.serializeObject();
            //券码限制
            formData.IsCouponRuleLimit = formData.IsCouponRuleLimit == 'on'
            if (formData.IsCouponRuleLimit) {
                formData.CouponRuleList = []
                var checked = true;
                $.each($('#item' + ' tbody tr'), function (j, value) {
                    var v = $.trim($(value).find("td:eq(0) input").val());
                    if (v != "") {
                        if ($.inArray(v, formData.CouponRuleList) >= 0) {
                            App.showTips(v + " 有重复", 5000);
                            checked = false;
                            return false;
                        }
                        formData.CouponRuleList.push(v);
                    }
                });
                if (formData.CouponRuleList.length <= 0) {
                    App.showTips("券码排除开关打开，请添加券模版编号", 5000);
                    checked = false;
                }

                if (!checked) { App.unblockUI(pageContent); return false; }
            } else {
                formData.CouponRuleList = []
            }
            formData.CycleLimitSetModel = {
                CycleLimitType: formData.CycleLimitType,
                CycleLimitCount: formData.CycleLimitCount,
                IsCouponRuleLimit: formData.IsCouponRuleLimit,
                CouponRuleList: formData.CouponRuleList
            }
            console.log(formData);
            //App.unblockUI(pageContent);
            //return
            var postData = {
                formData: JSON.stringify(formData)
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: mpGlobalUtils.createRequestPath("/DiscountCore/CouponCycleSetSave"),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success == true) {
                            App.showTips("保存成功！", 1500, function () {
                                setTimeout(function () {
                                    //window.location.reload();
                                    location.href = mpGlobalUtils.createPageRoutePath("/ParkExtend/List?MallID=" + $("#MallID").val() + "&groupid=6");
                                });
                            })
                        }
                        else {
                            $("#divErr").modal("show");
                            $("#divErr .modal-title").text(res.err);
                            $("#divErr .showErr").text(res.sames);
                            //App.showTips(res.err);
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
                CycleLimitCount: {
                    //min: 1,
                    digits: true,
                },
            },
            messages: {
                CycleLimitCount: {
                    //min: "请输入大于0的整数",
                    digits: "会员数请输入大于0数字",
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

        //券码限制按钮事件
        $("#IsCouponRuleLimit-switch").on("switch-change", function (e, data) {
            if (data.value) {
                $("#item").removeClass("display_none");
            } else {
                $("#item").addClass("display_none");
            }
        });
    }

    //添加项
    var addField = function () {
        var newRowID = $('#item' + '.table tbody tr').length;

        var FieldSort_newRowID = "FieldSort_" + newRowID;
        var FieldAmount_newRowID = "FieldAmount_" + newRowID;
        var FieldValueNumber_newRowID = "FieldValueNumber_" + newRowID;


        var thtml = '<tr>';
        thtml += '<td><div class="form-group" style="margin:0"><input name="' + FieldAmount_newRowID + '" type="text" placeholder="券模板编号" class="form-control" value="" entity_id="" autocomplete="off"></div></td>';
        thtml += '<td><a href="javascript:void(0)" class="btn default btn-xs purple" onclick="delItem(this)"><i class="icon-remove"></i>删除</a></td></tr>';
        $('#item' + ' tbody').append(thtml);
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

    return {
        init: function () {
            handleForm();
            window.addField = addField;
            window.delItem = delItem;
        }
    };
}();
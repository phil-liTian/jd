var List =function() {
    var form = $('#bonusClearRuleform');
    Inputmask("m-d").mask($("input[data-name='ClearTime']"));
    Inputmask("m-d").mask($("input[data-name='ClearEndTime']"));
    var indexNum = 100;

    //保存
    var saveInfo = function () {
        if (form.validate().form()){

            var formdata = [];
            $.each($("#divBCRuleList div[name='yesdata']"), function (i, value) {
                formdata.push({
                    ID: $(value).find("[data-name='ID']").val(),
                    MallID:$("#MallID").val(),
                    ClearTime: $(value).find("[data-name='ClearTime']").val(),
                    ClearYear: $(value).find("[data-name='ClearYear']").val(),
                    ClearEndTime:$(value).find("[data-name='ClearEndTime']").val()
                });
            });

            if (formdata.length == 0)
            {
                $("#btnSave").removeAttr("disabled");
                $("#btnSave").html("保存");
                App.showTips("请新增积分清零规则！");
                return false;
            }

            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);

            var rqData = "formdata=" + JSON.stringify(formdata);

            var myVerify = doEditBonusClearRuleVerify(rqData);
            if (myVerify.code === 500) {
                App.showTips(myVerify.err, 5000);
                // setTimeout(function() {
                $("#btnSave").removeAttr("disabled");
                $("#btnSave").html("保存");
                App.unblockUI(pageContent);
                //}, 5000);
                return false;
            }
            if (myVerify.code === 201) {
                if (!confirm("您设置的清零时间间隔小于31天，请确认已了解可能导致的问题？")) {
                    $("#btnSave").removeAttr("disabled");
                    $("#btnSave").html("保存");
                    App.unblockUI(pageContent);
                    return false;
                }
            }

            $.ajax({
                type: "POST",
                data: rqData,
                beforeSend: function (item) {
                    $("#btnSave").attr("disabled", true);
                    $("#btnSave").html("执行中...");
                },
                complete: function (XHR, TS) {
                    $("#btnSave").removeAttr("disabled");
                    $("#btnSave").html("保存");
                },
                url: "/Bonus/DoEditBonusClearRule?mallID=" + $("#MallID").val(),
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
                            App.showTips(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips("保存失败，请重试!");
                }
            });

        }
    };
    function doEditBonusClearRuleVerify(rqData) {
        var result = { err: "成功", code: 200 };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Bonus/DoEditBonusClearRuleVerify?mallID=" + $("#MallID").val(),
            async: false,
            beforeSend: function (item) {
                $("#btnSave").attr("disabled", true);
                $("#btnSave").html("执行中...");
            },
            complete: function (XHR, TS) {
                $("#btnSave").removeAttr("disabled");
                $("#btnSave").html("保存");
            },
            success: function (res) {
                //setTimeout(function() {
                result.err = res.err;
                result.code = res.code;
                //},3000);
            },
            error: function (res) {
                result.err = "请求失败，请重试";
                result.code = 500;
            }
        });
        return result;
    }

    function doEditBonusClearRuleVerify(rqData) {
        var result = { err: "成功", code: 200 };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Bonus/DoEditBonusClearRuleVerify?mallID=" + $("#MallID").val(),
            async: false,
            beforeSend: function (item) {
                $("#btnSave").attr("disabled", true);
                $("#btnSave").html("执行中...");
            },
            complete: function (XHR, TS) {
                $("#btnSave").removeAttr("disabled");
                $("#btnSave").html("保存");
            },
            success: function (res) {
                //setTimeout(function() {
                result.err = res.err;
                result.code = res.code;
                //},3000);
            },
            error: function (res) {
                result.err = "请求失败，请重试";
                result.code = 500;
            }
        });
        return result;
    }

    $('#btnSave').click(function () {
        saveInfo();
    });

    //添加积分清零规则
    var AddBonusClearRule = function (bonusClearYearDict) {
        $("#divBCRuleList div[name='nodata']").remove();
        $("#btnSave").show();
        var newIndex = $("#divBCRuleList div[name='yesdata']").length;
        if (newIndex >= 3)
        {
            App.showTips('最多可添加3条积分清零规则!');
            return;
        }

        var newRowID = indexNum = indexNum + 1;
        var ID_newRowID = "ID_" + newRowID;
        var ClearTime_newRowID = "ClearTime_" + newRowID;
        var ClearYear_newRowID = "ClearYear_" + newRowID;
        var ClearEndTime_newRowID = "ClearEndTime_" + newRowID;
        var objbonusClearYearDict = eval('(' + bonusClearYearDict + ')');
        var strhtml = "<div name='yesdata' class='row'><div class='col-md-12'><input type='hidden' data-name='ID' value='0'><div class='form-group'><label class='control-label col-md-2'>规则<span name='spIndex'>" + (newIndex + 1) + "</span>：每年的</label><div class='form-group col-md-1'><input type='text' data-name='ClearTime' name='" + ClearTime_newRowID + "' class='form-control' tabindex='1' data-inputmask=\"'alias':'m-d'\" style='min-width:65px;text-align:center;' value=''></div>"
        strhtml += '<div class="col-md-1" style="padding:0px;width:100px;"><input type="text" disabled="disabled" value="00:00:00" class="form-control" style="width:85px;"></div><label style="text-align:left;padding-left:0px;width:50px;" class="control-label col-md-1">清除</label>'
        strhtml += '<div class="form-group col-md-1" style="min-width:125px;"><select data-name="ClearYear" name="' + ClearYear_newRowID + '" class="form-control" style="width:100px;"><option value="">请选择</option>'
        $.each(objbonusClearYearDict, function (name, value) {
            strhtml += '<option value="' + name + '">' + value + '</option>';
        });
        strhtml += '</select></div><div class="form-group col-md-1"><input type="text" data-name="ClearEndTime" name="' + ClearEndTime_newRowID + '" class="form-control" tabindex="1" data-inputmask=""alias":"m-d"" style="min-width:65px;text-align:center;" value=""></div>'
        strhtml += '<div class="col-md-1" style="padding:0px;width:100px;"><input type="text" disabled="disabled" value="00:00:00" class="form-control" style="width:85px;"></div><label style="text-align:left;padding-left:0px;width:100px;" class="control-label col-md-1">之前的积分</label>'
        strhtml += '<div class="col-md-2"><a href="javascript:void(0);" onclick="delItem(this,this)" class="btn green btn-sm">删除</a></div></div></div></div>'
        $("#divBCRuleList").append(strhtml);
        Inputmask("m-d").mask($("input[data-name='ClearTime']"));
        Inputmask("m-d").mask($("input[data-name='ClearEndTime']"));
        var addtr = $("#divBCRuleList div[name='yesdata']:last");
        validClearTime(($(addtr).find("[name='" + ClearTime_newRowID + "']")));
        validClearYear(($(addtr).find("[name='" + ClearYear_newRowID + "']")));
        validClearEndTime(($(addtr).find("[name='" + ClearEndTime_newRowID + "']")));
    };

    //删除
    var delItem = function (id, obj) {
        if (isNaN(id))
        {
            $(obj).parents("div[name='yesdata']").remove();
            updateHtmlIndex();
            return;
        }
        
        if (confirm("确认要删除该条数据？")) {
            var rqData = "id=" + id + "&status=-1";

            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: rqData,
                url: "/Bonus/UpdateStatusBonusClearRule?mallID=" + $("#MallID").val(),
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.err, 1500, function () {
                            $(obj).parents("div[name='yesdata']").remove();
                            updateHtmlIndex();
                        });
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);

                    App.showTips('操作失败，请重试！');
                }
            });
        }
        return false;
        
    };

    //修改html
    var updateHtmlIndex = function () {
        if ($("#divBCRuleList div[name='yesdata']").length == 0) {
            var strhtml = '<div class="row" name="nodata"><div class="col-md-12"><div class="form-group"><label class="control-label col-md-6">暂无数据</label></div></div></div>'
            $("#divBCRuleList").append(strhtml);
            $("#btnSave").hide();
        } else {
            $.each($("#divBCRuleList div[name='yesdata']"), function (i, value) {
                var index = i + 1;
                $(value).find("span[name='spIndex']").text(index);
            });
        }
    };

    //编辑
    var upItem = function (obj) {
        $(obj).hide();
        var item = $(obj).parents("div[name='yesdata']");
        $(item).find("input[data-name='ClearTime']").removeAttr("disabled");
        $(item).find("select[data-name='ClearYear']").removeAttr("disabled");
        $(item).find("input[data-name='ClearEndTime']").removeAttr("disabled");
    };

    //添加验证
    function validClearTime(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, MaskDate: true, messages: { required: "请填写日期", MaskDate:"时间格式不正确" } });
    };

    function validClearYear(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择年份" } });
    };

    function validClearEndTime(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, MaskDate: true, messages: { required: "请填写日期", MaskDate:"时间格式不正确" } });
    };

    //初始化验证
    function validInit() {
        var bcrList = $("#divBCRuleList div[name='yesdata']");
        if (bcrList.length > 0)
        {
            $.each($(bcrList), function (i,value) {
                var ClearTime_newRowID = "ClearTime_" + i;
                var ClearYear_newRowID = "ClearYear_" + i;
                var ClearEndTime_newRowID = "ClearEndTime_" + i;

                validClearTime(($(value).find("[name='" + ClearTime_newRowID + "']")));
                validClearYear(($(value).find("[name='" + ClearYear_newRowID + "']")));
                validClearEndTime(($(value).find("[name='" + ClearEndTime_newRowID + "']")));
            });
        }
    };

    jQuery.validator.addMethod("MaskDate", function (value, element) {
        return value.indexOf("_") <= 0;
    }, "格式不正确");

    var handleInfo = function () {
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
    }

    return {
        //main function to initiate the module
        init: function () {
            handleInfo();
            window.AddBonusClearRule = AddBonusClearRule;
            window.delItem = delItem;
            window.upItem = upItem;
            validInit();
        }
    };

}();
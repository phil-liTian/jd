var List = function () {

    var form = $('#upform');
    var form1 = $("#deform");

    //加载
    var searchData = function (gradeType) {
        var obj;
        if (gradeType == 0) {
            obj = $('#divUpList');
        } else if (gradeType == 1) {
            obj = $('#divDeList');
        }
        var rqData = "mallID=" + $("#MallID").val();
        rqData += "&gradeType=" + gradeType;
        rqData += "&pageIndex=" + 1;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = obj;
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/GradeChangeRuleListView?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    obj.html(res);
                    validInit();
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                $('#modal_tip_body').html('搜索失败，请重试!');
                $('#modal_tip').modal('show');
                setTimeout(function () {
                    $('#modal_tip').modal('hide');
                }, 2000);
            }
        });

        return false;
    }

    var getUpList = function (pageIndex) {
        var rqData = "mallID=" + $("#MallID").val();
        rqData += "&gradeType=0";
        rqData += "&pageIndex=" + (pageIndex == null) ? 1 : pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        // var pageContent = $('#divUpList');
        // App.blockUI(pageContent, false);

        // $.ajax({
        //     type: "POST",
        //     data: rqData,
        //     url: mpGlobalUtils.createRequestPath("/Member/GradeChangeRuleListView?groupID=" + App.getQueryStringByName('groupID')),
        //     success: function (res) {
        //         App.unblockUI(pageContent);
        //         if (res != null && res != "") {
        //             obj.html(res);
        //             validInit();
        //         }
        //     },
        //     error: function (res) {
        //         App.unblockUI(pageContent);
        //         $('#modal_tip_body').html('搜索失败，请重试!');
        //         $('#modal_tip').modal('show');
        //         setTimeout(function () {
        //             $('#modal_tip').modal('hide');
        //         }, 2000);
        //     }
        // });

        const mockData = {
            list:[],
            pageIndex:1,
            pageSize:20,
            totalCount:30,
            gradeType:0
        }

        mpGlobalUtils.renderNjkTemplate({
            containerId: 'divUpList',
            templateId: 'b-template',
            data: mockData,
        });

        // 初始化分页组件
        $("#pager0").mcPager({
            pageIndex: pageIndex || mockData.pageIndex,
            pageSize: mockData.pageSize || 20,
            totalPageCount:mockData.totalCount || 0,
            className: "pagination",
            ajaxProviderFormat: "List.getUpList({0})"
        });
    }

    var getDeList = function (pageIndex) {
        var rqData = "mallID=" + $("#MallID").val();
        rqData += "&gradeType=1";
        rqData += "&pageIndex=" + (pageIndex == null) ? 1 : pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        // var pageContent = $('#divDeList');
        // App.blockUI(pageContent, false);

        // $.ajax({
        //     type: "POST",
        //     data: rqData,
        //     url: mpGlobalUtils.createRequestPath("/Member/GradeChangeRuleListView?groupID=" + App.getQueryStringByName('groupID')),
        //     success: function (res) {
        //         App.unblockUI(pageContent);
        //         if (res != null && res != "") {
        //             obj.html(res);
        //             validInit();
        //         }
        //     },
        //     error: function (res) {
        //         App.unblockUI(pageContent);
        //         $('#modal_tip_body').html('搜索失败，请重试!');
        //         $('#modal_tip').modal('show');
        //         setTimeout(function () {
        //             $('#modal_tip').modal('hide');
        //         }, 2000);
        //     }
        // });

        const mockData = {
            list:[],
            pageIndex:1,
            pageSize:20,
            totalCount:50,
            gradeType:1
        }

        mpGlobalUtils.renderNjkTemplate({
            containerId: 'divDeList',
            templateId: 'c-template',
            data: mockData,
        });

        // 初始化分页组件
        $("#pager1").mcPager({
            pageIndex: pageIndex || mockData.pageIndex,
            pageSize: mockData.pageSize || 10,
            totalPageCount:mockData.totalCount || 0,
            className: "pagination",
            ajaxProviderFormat: "List.getDeList({0})"
        });
    }

    //添加升级项
    var addUpGrade = function (cardleveldict, upgradetimeconditiondict, upgradebonusconditiondict) {
        $("#divUpList tr[name='nodata']").remove();

        var newRowID = $("#divUpList tbody tr").length;
        var ID_newRowID="ID_"+newRowID;
        var CardLevelBe_newRowID = "CardLevelBe_" + newRowID;
        var CardLevelAf_newRowID = "CardLevelAf_" + newRowID;
        var UpGradeTimeCondition_newRowID = "UpGradeTimeCondition_" + newRowID;
        var UpGradeBonusCondition_newRowID = "UpGradeBonusCondition_" + newRowID;
        var BonusCondition_newRowID = "BonusCondition_" + newRowID;

        var trhtml = '<tr><td class="display-hide"><input type="hidden" name="'+ID_newRowID+'" value="0"/></td><td><div class="form-group col-md-10"><select name="' + CardLevelBe_newRowID + '" class="form-control"><option value="">请选择</option>';
        var objcardlevel = eval('(' + cardleveldict + ')'); 
        var objupgradetimecondition = eval('(' + upgradetimeconditiondict + ')');
        var objupgradebonuscondition = eval('(' + upgradebonusconditiondict + ')');
        $.each(objcardlevel,function(name,value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += '</select></div></td><td><div class="form-group col-md-10"><select name="' + CardLevelAf_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objcardlevel, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += '</select></div></td><td><div class="form-group col-md-10"><select name="' + UpGradeTimeCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objupgradetimecondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += '</select></div></td><td class="col-md-3"><div class="row"><div class="form-group"><div class="col-md-7"><select name="' + UpGradeBonusCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objupgradebonuscondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += '</select></div><div class="col-md-4"><input name="' + BonusCondition_newRowID + '" type="text" placeholder="" class="form-control" value=""></div></div></div></td>';

        trhtml += '<td><a href="javascript:;" class="btn btn-xs default black" onclick="delItem(this)"><i class="icon-trash"></i>删除</a></td></tr>';
        $("#divUpList tbody").append(trhtml);

        var addtr=$("#divUpList tbody").find("tr:last");
        validCardLevel($(addtr).find("[name='" + CardLevelBe_newRowID + "']"));
        validCardLevel($(addtr).find("[name='" + CardLevelAf_newRowID + "']"));
        validUpGradeTimeCondition($(addtr).find("[name='" + UpGradeTimeCondition_newRowID + "']"));
        validUpGradeBonusCondition($(addtr).find("[name='" + UpGradeBonusCondition_newRowID + "']"));
        validBonusCondition($(addtr).find("[name='" + BonusCondition_newRowID + "']"));
    };
    //添加降级项
    var addDeGrade = function (cardleveldict, degradetimeconditiondict, degradebonusconditiondict) {
        $("#divDeList tr[name='nodata']").remove();

        var newRowID = $("#divDeList tbody tr").length;
        var ID_newRowID="ID_"+newRowID;
        var CardLevelBe_newRowID = "CardLevelBe_" + newRowID;
        var CardLevelAf_newRowID = "CardLevelAf_" + newRowID;
        var DeGradeTimeCondition_newRowID = "DeGradeTimeCondition_" + newRowID;
        var DeGradeBonusCondition_newRowID = "DeGradeBonusCondition_" + newRowID;
        var BonusCondition_newRowID = "BonusCondition_" + newRowID;

        var trhtml = '<tr><td class="display-hide"><input type="hidden" name="'+ID_newRowID+'" value="0"/></td><td><div class="form-group col-md-10"><select name="' + CardLevelBe_newRowID + '" class="form-control"><option value="">请选择</option>';
        var objcardlevel = eval('(' + cardleveldict + ')');
        var objdegradetimecondition = eval('(' + degradetimeconditiondict + ')');
        var objdegradebonuscondition = eval('(' + degradebonusconditiondict + ')');
        $.each(objcardlevel, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += '</select></div></td><td><div class="form-group col-md-10"><select name="' + CardLevelAf_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objcardlevel, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += '</select></div></td><td><div class="form-group col-md-10"><select name="' + DeGradeTimeCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objdegradetimecondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += '</select></div></td><td class="col-md-3"><div class="row"><div class="form-group"><div class="col-md-7"><select name="' + DeGradeBonusCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objdegradebonuscondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += '</select></div><div class="col-md-4"><input name="' + BonusCondition_newRowID + '" type="text" placeholder="" class="form-control" value=""></div></div></div></td>';

        trhtml += '<td><a href="javascript:;" class="btn btn-xs default black" onclick="delItem(this)"><i class="icon-trash"></i>删除</a></td></tr>';
        $("#divDeList tbody").append(trhtml);

        var addtr = $("#divDeList tbody").find("tr:last");
        validCardLevel($(addtr).find("[name='" + CardLevelBe_newRowID + "']"));
        validCardLevel($(addtr).find("[name='" + CardLevelAf_newRowID + "']"));
        validUpGradeTimeCondition($(addtr).find("[name='" + DeGradeTimeCondition_newRowID + "']"));
        validUpGradeBonusCondition($(addtr).find("[name='" + DeGradeBonusCondition_newRowID + "']"));
        validBonusCondition($(addtr).find("[name='" + BonusCondition_newRowID + "']"));
    };

        //保存
    var saveInfo = function () {
        if (form.validate().form()&&form1.validate().form()) {
            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);

            var formdata = [];
            $.each($('#divUpList tbody tr'), function (i, value) {
                if ($(value).attr("name") != "nodata") {
                    var ID_newRowID = "ID_" + i;
                    var CardLevelBe_newRowID = "CardLevelBe_" + i;
                    var CardLevelAf_newRowID = "CardLevelAf_" + i;
                    var UpGradeTimeCondition_newRowID = "UpGradeTimeCondition_" + i;
                    var UpGradeBonusCondition_newRowID = "UpGradeBonusCondition_" + i;
                    var BonusCondition_newRowID = "BonusCondition_" + i;
                    formdata.push({
                        ID: $(value).find("[name='" + ID_newRowID + "']").val(),
                        CurrentMemberCardConfigID: $(value).find("[name='" + CardLevelBe_newRowID + "']").val(),
                        PositionMemberCardConfigID: $(value).find("[name='" + CardLevelAf_newRowID + "']").val(),
                        UpGradeTimeCondition: $(value).find("[name='" + UpGradeTimeCondition_newRowID + "']").val(),
                        UpGradeBonusCondition: $(value).find("[name='" + UpGradeBonusCondition_newRowID + "']").val(),
                        BonusCondition: $(value).find("[name='" + BonusCondition_newRowID + "']").val(),
                        GradeType: 0
                    })
                }
            });

            $.each($('#divDeList tbody tr'), function (i, value) {
                if ($(value).attr("name") != "nodata") {
                    var ID_newRowID = "ID_" + i;
                    var CardLevelBe_newRowID = "CardLevelBe_" + i;
                    var CardLevelAf_newRowID = "CardLevelAf_" + i;
                    var DeGradeTimeCondition_newRowID = "DeGradeTimeCondition_" + i;
                    var DeGradeBonusCondition_newRowID = "DeGradeBonusCondition_" + i;
                    var BonusCondition_newRowID = "BonusCondition_" + i;
                    formdata.push({
                        ID: $(value).find("[name='" + ID_newRowID + "']").val(),
                        CurrentMemberCardConfigID: $(value).find("[name='" + CardLevelBe_newRowID + "']").val(),
                        PositionMemberCardConfigID: $(value).find("[name='" + CardLevelAf_newRowID + "']").val(),
                        DeGradeTimeCondition: $(value).find("[name='" + DeGradeTimeCondition_newRowID + "']").val(),
                        DeGradeBonusCondition: $(value).find("[name='" + DeGradeBonusCondition_newRowID + "']").val(),
                        BonusCondition: $(value).find("[name='" + BonusCondition_newRowID + "']").val(),
                        GradeType: 1
                    })
                }
            });

            var formDataUp = form.serializeObject();
            var formDataDe = form1.serializeObject();
            if (formDataUp.IsCardAutoUpgrade == "on") {
                formDataUp.IsCardAutoUpgrade = true;
            }
            else {
                formDataUp.IsCardAutoUpgrade = false;
            }
            if (formDataDe.IsCardAutoDegrade == "on") {
                formDataDe.IsCardAutoDegrade = true;
            }
            else {
                formDataDe.IsCardAutoDegrade = false;
            }
            var rqData = "&formdata=" + JSON.stringify(formdata);
            rqData += "&iscardautoupgrade=" + formDataUp.IsCardAutoUpgrade;
            rqData += "&iscardautodegrade=" + formDataDe.IsCardAutoDegrade;
            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/SaveGradeChangeRule?mallID=" + $("#MallID").val()),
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

    //删除明细
    var delItem = function (id) {
        if (isNaN(id)) {//动态添加的item
            $(id).parent("td").parent("tr").remove();
            return;
        }
        if (confirm("确认要删除该条数据？")) {
            var rqData = "ID=" + id + "&status=-1";

            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);

            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/UpdateStatusGradeChangeRule"),
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.Message, 1500, function () {
                            window.location.reload();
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
    }

    $('#btnSave').click(function () {
        saveInfo();
    });

    //添加规则
    function validCardLevel(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择会员等级" } });
    }
    function validUpGradeTimeCondition(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择时间" } });
    }
    function validUpGradeBonusCondition(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择获得积分" } });
    }
    function validBonusCondition(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, digits: true, messages: { required: "请输入积分", digits: "请输入不小于0的整数"} });
    }

    //初始化规则
    function validInit() {
        $.each($('#divUpList tbody tr'), function (i, value) {
            var CardLevelBe_newRowID = "CardLevelBe_" + i;
            var CardLevelAf_newRowID = "CardLevelAf_" + i;
            var UpGradeTimeCondition_newRowID = "UpGradeTimeCondition_" + i;
            var UpGradeBonusCondition_newRowID = "UpGradeBonusCondition_" + i;
            var BonusCondition_newRowID = "BonusCondition_" + i;
            validCardLevel(($(value).find("[name='" + CardLevelBe_newRowID + "']")));
            validCardLevel(($(value).find("[name='" + CardLevelAf_newRowID + "']")));
            validUpGradeTimeCondition(($(value).find("[name='" + UpGradeTimeCondition_newRowID + "']")));
            validUpGradeBonusCondition(($(value).find("[name='" + UpGradeBonusCondition_newRowID + "']")));
            validBonusCondition(($(value).find("[name='" + BonusCondition_newRowID + "']")));
        });

        $.each($('#divDeList tbody tr'), function (i, value) {
            var CardLevelBe_newRowID = "CardLevelBe_" + i;
            var CardLevelAf_newRowID = "CardLevelAf_" + i;
            var DeGradeTimeCondition_newRowID = "DeGradeTimeCondition_" + i;
            var DeGradeBonusCondition_newRowID = "DeGradeBonusCondition_" + i;
            var BonusCondition_newRowID = "BonusCondition_" + i;
            validCardLevel(($(value).find("[name='" + CardLevelBe_newRowID + "']")));
            validCardLevel(($(value).find("[name='" + CardLevelAf_newRowID + "']")));
            validUpGradeTimeCondition(($(value).find("[name='" + DeGradeTimeCondition_newRowID + "']")));
            validUpGradeBonusCondition(($(value).find("[name='" + DeGradeBonusCondition_newRowID + "']")));
            validBonusCondition(($(value).find("[name='" + BonusCondition_newRowID + "']")));
        });
    }

    var handleBasicInfo = function () {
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


    }

    return {
        //main function to initiate the module
        init: function () {
            handleBasicInfo();
            window.delItem = delItem;
            window.addUpGrade = addUpGrade;
            window.addDeGrade = addDeGrade;
            // searchData(0);
            // searchData(1);
            getUpList();
            getDeList();
            //validInit();
            // 处理权限控制
            // $('[data-permission-cell]').each(function() {
            //     var $element = $(this);
            //     var permission = $element.data('permission');
            //     if (permission) {
            //         checkPermission([permission], $element[0]);
            //     }
            // });
            // var deleteButtons = document.querySelectorAll('[id^="delete-btn-"]');
            // deleteButtons.forEach(function(btn) {
            //     checkPermission(['GradeChangeRuleEdit'], btn);
            // });
        },
        getUpList: getUpList,
        getDeList: getDeList
    };

}();

var List = function () {

    var form = $('#upform');
    var form1 = $("#deform");
    var form2 = $("#fiscalform");
    var indexNum = 100;
    var cardleveldict = [
        [1, '普通会员'],
        [2, '银卡会员'],
        [3, '金卡会员'],
        [4, '钻石会员']
    ]

    //加载
    var searchData = function (gradeType,pageIndex) {
        var obj;
        if (gradeType == 0) {
            obj = $('#divUpList');
        } else if (gradeType == 1) {
            obj = $('#divDeList');
        }
        var rqData = "mallID=" + $("#MallID").val();
        rqData += "&gradeType=" + gradeType;
        rqData += "&pageIndex=" + pageIndex||1;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=searchData";

        var pageContent = obj;
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/GradeChangeRuleListViewV2?groupID=" + App.getQueryStringByName('groupID')),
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
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divUpList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/GradeChangeRuleListViewV2?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    const { Data, PageIndex, PageSize, TotalCount } = res.Data
                    const mockData = {
                        GradeChangeRuleList: Data,
                        pageIndex: PageIndex,
                        pageSize: PageSize,
                        totalCount: TotalCount,
                        gradeType:0,
                        cardleveldict,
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

    var getDeList = function (pageIndex) {

        var rqData = "mallID=" + $("#MallID").val();
        rqData += "&gradeType=1";
        rqData += "&pageIndex=" + (pageIndex == null) ? 1 : pageIndex;
        rqData += "&pageSize=" + 10;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#divDeList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/GradeChangeRuleListViewV2?groupID=" + App.getQueryStringByName('groupID')),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    const { Data, PageIndex, PageSize, TotalCount } = res.Data
                    const mockData = {
                        GradeChangeRuleList: Data,
                        pageIndex: PageIndex,
                        pageSize: PageSize,
                        totalCount: TotalCount,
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
                        pageSize: mockData.pageSize || 20,
                        totalPageCount:mockData.totalCount || 0,
                        className: "pagination",
                        ajaxProviderFormat: "List.getDeList({0})"
                    });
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

        return false
    }

    //添加升级项
    var addUpGrade = function (cardleveldict, upgradetimeconditiondict, upgradebonusconditiondict, gradeyearconditiondict) {
        $("#divUpList tr[name='nodata']").remove();
        var newRowID = indexNum = indexNum + 1;
        var ID_newRowID = "ID_" + newRowID;
        var CardLevelBe_newRowID = "CardLevelBe_" + newRowID;
        var CardLevelAf_newRowID = "CardLevelAf_" + newRowID;
        var UpGradeTimeCondition_newRowID = "UpGradeTimeCondition_" + newRowID;
        var gradeyearCondition_newRowID = "GradeyearCondition_" + newRowID;
        var UpGradeCondition_newRowID = "UpGradeCondition_" + newRowID;
        var ConditionValue_newRowID = "ConditionValue_" + newRowID;

        var trhtml = '<tr name="yesdata"><td class="display-hide"><input data-name="ID" type="hidden" name="' + ID_newRowID + '" value="0"/></td><td><div class="form-group col-md-10"><select data-name="CardLevelBe" name="' + CardLevelBe_newRowID + '" class="form-control"><option value="">请选择</option><option value="-1">不限</option>';
        var objcardlevel = eval('(' + cardleveldict + ')');
        var objupgradetimecondition = eval('(' + upgradetimeconditiondict + ')');
        var objupgradebonuscondition = eval('(' + upgradebonusconditiondict + ')');
        var objgradeyearcondition = eval('(' + gradeyearconditiondict + ')');
        $.each(objcardlevel, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += '</select></div></td><td><div class="form-group col-md-10"><select data-name="CardLevelAf" name="' + CardLevelAf_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objcardlevel, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        });
        trhtml += '</select></div></td><td colspan="4"><div class="tableinner fixed_table" style="margin-top:-9px;"><table><tbody name="tbdUpGradeCondition"><tr><td width="33%;" style="border-top:none;"><div class="row"><label class="control-label col-md-1" style="padding-left:0px;margin-left:-20px;width:5%;float:left;"></label><div class="form-group col-md-8"><select onchange="showGradeYearCondition(this)" data-name="UpGradeTimeCondition" name="' + UpGradeTimeCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objupgradetimecondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        });
        trhtml += '</select></div><div class="form-group col-md-5" style="padding-left:25px;"><select style="visibility:hidden;" data-name="GradeyearCondition" name="' + gradeyearCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objgradeyearcondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        });
        trhtml += '</select></div></div></td><td width="33%;" style="border-top:none;padding-left:0px;"><div class="form-group col-md-10"><select data-name="UpGradeCondition" name="' + UpGradeCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objupgradebonuscondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += "</select></div></td><td style='border-top:none;padding-left:0px;'><div class='form-group col-md-10' style='padding-left:0px;'><input data-name='ConditionValue' name='" + ConditionValue_newRowID + "' type='text' placeholder='' class='form-control' value=''></div></td><td style='border-top:none;padding-left:0px;'><a onclick='addUpGradeCondition(this)' class='btn green btn-sm'>添加条件</a><a onclick='delUpGradeCondition(this)' class='btn green btn-sm'>删除条件</a></td></tr></tbody></table></div></td>";

        trhtml += '<td><a href="javascript:;" class="btn btn-xs default black" onclick="delItem(this,this)"><i class="icon-trash"></i>删除</a></td></tr>';
        $("#divUpList tbody[name='upTbody']").append(trhtml);

        var addtr = $("#divUpList tbody[name='upTbody'] tr").eq(-2);
        validCardLevel($(addtr).find("[name='" + CardLevelBe_newRowID + "']"));
        validCardLevel($(addtr).find("[name='" + CardLevelAf_newRowID + "']"));
        validUpGradeTimeCondition($(addtr).find("[name='" + UpGradeTimeCondition_newRowID + "']"));
        validUpGradeBonusCondition($(addtr).find("[name='" + UpGradeCondition_newRowID + "']"));
        validBonusCondition($(addtr).find("[name='" + ConditionValue_newRowID + "']"));
    };
    //添加降级项
    var addDeGrade = function (cardleveldict, degradetimeconditiondict, degradeconditiondict, gradeyearconditiondict) {
        $("#divDeList tr[name='nodata']").remove();

        var newRowID = indexNum = indexNum + 1;
        var ID_newRowID = "ID_" + newRowID;
        var CardLevelBe_newRowID = "CardLevelBe_" + newRowID;
        var CardLevelAf_newRowID = "CardLevelAf_" + newRowID;
        var DeGradeTimeCondition_newRowID = "DeGradeTimeCondition_" + newRowID;
        var gradeyearCondition_newRowID = "GradeyearCondition_" + newRowID;
        var DeGradeBonusCondition_newRowID = "DeGradeCondition_" + newRowID;
        var ConditionValue_newRowID = "ConditionValue_" + newRowID;

        var trhtml = '<tr name="yesdata"><td class="display-hide"><input type="hidden" data-name="ID" name="' + ID_newRowID + '" value="0"/></td><td><div class="form-group col-md-10"><select data-name="CardLevelBe" name="' + CardLevelBe_newRowID + '" class="form-control"><option value="">请选择</option>';
        var objcardlevel = eval('(' + cardleveldict + ')');
        var objdegradetimecondition = eval('(' + degradetimeconditiondict + ')');
        var objdegradecondition = eval('(' + degradeconditiondict + ')');
        var objgradeyearcondition = eval('(' + gradeyearconditiondict + ')');
        $.each(objcardlevel, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += '</select></div></td><td><div class="form-group col-md-10"><select data-name="CardLevelAf" name="' + CardLevelAf_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objcardlevel, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })
        trhtml += '</select></div></td><td colspan="3"><div class="tableinner fixed_table" style="margin-top:-9px;"><table><tbody name="tbdDeGradeCondition"><tr><td width="38%;" style="border-top:none;"><div class="row"><div class="form-group col-md-8"><select onchange="showGradeYearCondition(this)" data-name="DeGradeTimeCondition" name="' + DeGradeTimeCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objdegradetimecondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        });
        trhtml += '</select></div><div class="form-group col-md-5" style="padding-left:25px;"><select style="visibility:hidden;" data-name="GradeyearCondition" name="' + gradeyearCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objgradeyearcondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        });

        trhtml += '</select></div></div></td><td width="38%;" style="border-top:none;padding-left:0px;"><div class="form-group col-md-10"><select data-name="DeGradeCondition" name="' + DeGradeBonusCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objdegradecondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        })

        trhtml += "</select></div></td><td style='border-top:none;padding-left:25px;'><div class='form-group col-md-10' style='padding-left:0px;'><input data-name='ConditionValue' name='" + ConditionValue_newRowID + "' type='text' placeholder='' class='form-control' value=''></div></td></tr></tbody></table></div></td>";

        trhtml += '<td><a href="javascript:;" class="btn btn-xs default black" onclick="delItem(this,this)"><i class="icon-trash"></i>删除</a></td></tr>';
        $("#divDeList tbody[name='deTbody']").append(trhtml);

        var addtr = $("#divDeList tbody[name='deTbody'] tr").eq(-2);
        validCardLevel($(addtr).find("[name='" + CardLevelBe_newRowID + "']"));
        validCardLevel($(addtr).find("[name='" + CardLevelAf_newRowID + "']"));
        validUpGradeTimeCondition($(addtr).find("[name='" + DeGradeTimeCondition_newRowID + "']"));
        validUpGradeBonusCondition($(addtr).find("[name='" + DeGradeBonusCondition_newRowID + "']"));
        validBonusCondition($(addtr).find("[name='" + ConditionValue_newRowID + "']"));
    };

    //保存
    var saveInfo = function () {

        if (form2.validate().form() && form.validate().form() && form1.validate().form()) {
            var pageContent = $('.page-content');
            App.blockUI(pageContent, false);

            var formdata = [];
            $.each($('#divUpList tbody tr[name="yesdata"]'), function (i, value) {
                if ($(value).attr("name") != "nodata") {
                    var conditiondata = [];
                    $.each($(value).find("tbody[name='tbdUpGradeCondition'] tr"), function (j, chivalue) {
                        if ($(chivalue).find("[data-name='UpGradeTimeCondition']").val() == "CurrentTotalYear" || $(chivalue).find("[data-name='UpGradeTimeCondition']").val() == "TotalYear") {
                            conditiondata.push({
                                UpGradeTimeCondition: $(chivalue).find("[data-name='UpGradeTimeCondition']").val(),
                                UpGradeCondition: $(chivalue).find("[data-name='UpGradeCondition']").val(),
                                ConditionValue: $(chivalue).find("[data-name='ConditionValue']").val(),
                                GradeTimeYearCondition: $(chivalue).find("[data-name='GradeyearCondition']").val()
                            });
                        } else {
                            conditiondata.push({
                                UpGradeTimeCondition: $(chivalue).find("[data-name='UpGradeTimeCondition']").val(),
                                UpGradeCondition: $(chivalue).find("[data-name='UpGradeCondition']").val(),
                                ConditionValue: $(chivalue).find("[data-name='ConditionValue']").val()
                            });
                        }

                    });

                    formdata.push({
                        ID: $(value).find("[data-name='ID']").val(),
                        CurrentMemberCardConfigID: $(value).find("[data-name='CardLevelBe']").val(),
                        PositionMemberCardConfigID: $(value).find("[data-name='CardLevelAf']").val(),
                        GradeConditionList: conditiondata,
                        GradeType: 0
                    })
                }
            });

            $.each($('#divDeList tbody tr[name="yesdata"]'), function (i, value) {
                if ($(value).attr("name") != "nodata") {
                    var conditiondata = [];
                    $.each($(value).find("tbody[name='tbdDeGradeCondition'] tr"), function (j, chivalue) {
                        if ($(chivalue).find("[data-name='DeGradeTimeCondition']").val() == "CurrentTotalYear") {
                            conditiondata.push({
                                DeGradeTimeCondition: $(chivalue).find("[data-name='DeGradeTimeCondition']").val(),
                                DeGradeCondition: $(chivalue).find("[data-name='DeGradeCondition']").val(),
                                ConditionValue: $(chivalue).find("[data-name='ConditionValue']").val(),
                                GradeTimeYearCondition: $(chivalue).find("[data-name='GradeyearCondition']").val()
                            });

                        } else {
                            conditiondata.push({
                                DeGradeTimeCondition: $(chivalue).find("[data-name='DeGradeTimeCondition']").val(),
                                DeGradeCondition: $(chivalue).find("[data-name='DeGradeCondition']").val(),
                                ConditionValue: $(chivalue).find("[data-name='ConditionValue']").val()
                            });
                        }

                    });

                    formdata.push({
                        ID: $(value).find("[data-name='ID']").val(),
                        CurrentMemberCardConfigID: $(value).find("[data-name='CardLevelBe']").val(),
                        PositionMemberCardConfigID: $(value).find("[data-name='CardLevelAf']").val(),
                        GradeConditionList: conditiondata,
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

            var myStrategyType = 0;
            var myStrategyTypeURL = "";
            if ($("#StrategyType0").is(":checked")) {
                myStrategyType = 0;
                myStrategyTypeURL = "";
            }
            else if ($("#StrategyType1").is(":checked")) {
                myStrategyType = 1;
                myStrategyTypeURL = "";
            }
            else if ($("#StrategyType2").is(":checked")) {
                myStrategyType = 2;
                myStrategyTypeURL = $.trim($("#txtStrategyTypeURL").val());
                if ($.trim($("#txtStrategyTypeURL").val()) === "") {                    
                    App.showTips('请输入URL!');
                    return false;
                }               
            }
             
            var rqData = "formdata=" + JSON.stringify(formdata);
            rqData += "&iscardautoupgrade=" + formDataUp.IsCardAutoUpgrade;
            rqData += "&iscardautodegrade=" + formDataDe.IsCardAutoDegrade;
            rqData += "&fiscalStartMonth=" + $("#FiscalStartMonth").val();
            rqData += "&strategyType=" + myStrategyType;
            rqData += "&strategyTypeURL=" + encodeURIComponent(myStrategyTypeURL);
            $.ajax({
                type: "POST",
                data: rqData,
                url: mpGlobalUtils.createRequestPath("/Member/SaveGradeChangeRuleV2?mallID=" + $("#MallID").val()),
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
    var delItem = function (id,obj) {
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
                url: mpGlobalUtils.createRequestPath("/Member/UpdateStatusGradeChangeRuleV2?mallID=" + $("#MallID").val() +""),
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res != null && res != "") {
                        App.showTips(res.success ? "操作成功！" : res.Message, 1500, function () {
                            $(obj).parent("td").parent("tr").remove();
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

    $("input[type='radio'][name='StrategyType']").change(function () {
        codeDisplayModeHandle();
    });
    var codeDisplayModeHandle = function () {
        var codeDisplayMode = $("input[type='radio'][name='StrategyType']:checked").val();   
        $.uniform.update($("input[type = 'radio'][name = 'StrategyType']").attr("checked", false));
        if (codeDisplayMode == "1") {//CardNo
            $.uniform.update($("#StrategyType1").attr("checked", true));
        } else if (codeDisplayMode == "2") {//DynamicMemberNo            
            $.uniform.update($("#StrategyType2").attr("checked", true));
        } else if (codeDisplayMode == "0") {//Diy
            $.uniform.update($("#StrategyType0").attr("checked", true));
        }
    }

    //升级时间条件change事件
    var showGradeYearCondition = function (obj) {
        var condition = $(obj).find("option:selected").val();
        if (condition == "CurrentTotalYear" || condition == "TotalYear") {
            $(obj).parent().parent().find("div:last").find("select").attr("style", "visibility:visible");
            validGradeYearCondition($(obj).parent().parent().find("div:last").find("select"));
        } else {
            $(obj).parent().parent().find("div:last").find("select").attr("style", "visibility:hidden");
            $(obj).parent().parent().find("div:last").find("select").val("");
            $(obj).parent().parent().find("div:last").find("span").text("");
            $(obj).parent().parent().find("div:last").find("select").rules("remove");
        }
    }

    //删除升级条件
    var delUpGradeCondition = function (obj) {
        var tbodyobj = $(obj).closest("tbody[name='tbdUpGradeCondition']").find("tr");
        if (tbodyobj.length == 1) {
            App.showTips('至少保留一个升级条件!');
            return;
        } else {
            if ($(obj).parent().parent().find("label").text() == "") {
                $(obj).closest("tbody[name='tbdUpGradeCondition']").find("tr:eq(1)").find("label").text("");
            }
        }

        $(obj).parents("tbody[name='tbdUpGradeCondition'] tr").remove();
    }

    //添加升级条件
    var addUpGradeCondition = function (obj) {
        //var newRowID = $(obj).closest("tr[name='yesdata']").index();
        var newRowID = indexNum = indexNum + 1;
        var newConditionID = $(obj).closest("tbody[name='tbdUpGradeCondition']").find("tr").length;
        if (newConditionID >= 3) {
            App.showTips('最多可添加3个升级条件!');
            return;
        }

        var UpGradeTimeCondition_newRowID = "UpGradeTimeCondition_" + newRowID;
        var UpGradeCondition_newRowID = "UpGradeCondition_" + newRowID;
        var ConditionValue_newRowID = "ConditionValue_" + newRowID;
        var gradeyearCondition_newRowID = "GradeyearCondition_" + newRowID;

        var upgradetimeconditiondict = $("#upGradeCondition").attr("data-upgradetimeconditiondict");
        var upgradebonusconditiondict = $("#upGradeCondition").attr("data-upgradebonusconditiondict");
        var gradeyearconditiondict = $("#upGradeCondition").attr("data-gradeyearconditiondict");
        var objupgradetimecondition = eval('(' + upgradetimeconditiondict + ')');
        var objupgradebonuscondition = eval('(' + upgradebonusconditiondict + ')');
        var objgradeyearcondition = eval('(' + gradeyearconditiondict + ')');

        var trhtml = '<tr><td width="33%;" style="border-top:none;"><div class="row"><label class="control-label col-md-1" style="padding-left:0px;margin-left:-20px;width:5%;float:left;">或</label><div class="form-group col-md-8"><select onchange="showGradeYearCondition(this)" data-name="UpGradeTimeCondition" name="' + UpGradeTimeCondition_newRowID + '" class="form-control"><option value="">请选择';
        $.each(objupgradetimecondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        });
        trhtml += '</select></div><div class="form-group col-md-5" style="padding-left:25px;"><select style="visibility:hidden;" data-name="GradeyearCondition" name="' + gradeyearCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objgradeyearcondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        });
        trhtml += '</select></div></div></td><td width="33%;" style="border-top:none;padding-left:0px;"><div class="form-group col-md-10"><select data-name="UpGradeCondition" name="' + UpGradeCondition_newRowID + '" class="form-control"><option value="">请选择</option>';
        $.each(objupgradebonuscondition, function (name, value) {
            trhtml += '<option value="' + name + '">' + value + '</option>';
        });
        trhtml += "</select></div></td><td style='border-top:none;padding-left:0px;'><div class='form-group col-md-10' style='padding-left:0px;'><input data-name='ConditionValue' name='" + ConditionValue_newRowID + "' type='text' placeholder='' class='form-control' value=''></div></td><td style='border-top:none;padding-left:0px;'><a onclick='addUpGradeCondition(this)' class='btn green btn-sm'>添加条件</a><a onclick='delUpGradeCondition(this)' class='btn green btn-sm'>删除条件</a></td></tr>";
        $(obj).parents("tbody[name='tbdUpGradeCondition']").append(trhtml);

        var addtr = $("table tbody[name='tbdUpGradeCondition']").find("tr:last");
        validUpGradeTimeCondition($(addtr).find("[name='" + UpGradeTimeCondition_newRowID + "']"));
        validUpGradeBonusCondition($(addtr).find("[name='" + UpGradeCondition_newRowID + "']"));
        validBonusCondition($(addtr).find("[name='" + ConditionValue_newRowID + "']"));
    }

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
        $(obj).rules("add", { required: true, messages: { required: "请选择条件" } });
    }
    function validBonusCondition(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, digits: true, min: 1, messages: { required: "请输入积分/金额", digits: "请输入不小于0的整数", min: "请输入大于0的整数" } });
    }
    function validGradeYearCondition(obj) {
        $(obj).rules("remove");
        $(obj).rules("add", { required: true, messages: { required: "请选择年限" } });
    }

    //初始化规则
    function validInit() {
        var upList = $('#divUpList tbody tr[name="yesdata"]');
        var deList = $('#divDeList tbody tr[name="yesdata"]');
        if (upList.length > 0) {
            $.each($(upList), function (i, value) {
                var CardLevelBe_newRowID = "CardLevelBe_" + i;
                var CardLevelAf_newRowID = "CardLevelAf_" + i;

                validCardLevel(($(value).find("[name='" + CardLevelBe_newRowID + "']")));
                validCardLevel(($(value).find("[name='" + CardLevelAf_newRowID + "']")));

                $.each($(value).find("tbody[name='tbdUpGradeCondition'] tr"), function (j, chivalue) {
                    var UpGradeTimeCondition_newRowID = "UpGradeTimeCondition_" + i + "_" + j;
                    var UpGradeCondition_newRowID = "UpGradeCondition_" + i + "_" + j;
                    var ConditionValue_newRowID = "ConditionValue_" + i + "_" + j;
                    
                    if ($(chivalue).find("[data-name='UpGradeTimeCondition']").val() == "CurrentTotalYear" || $(chivalue).find("[data-name='UpGradeTimeCondition']").val() == "TotalYear") {
                        var GradeyearCondition_newRowID = "GradeyearCondition_" + i + "_" + j;
                        validGradeYearCondition(($(chivalue).find("[name='" + GradeyearCondition_newRowID + "']")));
                    }

                    validUpGradeTimeCondition(($(chivalue).find("[name='" + UpGradeTimeCondition_newRowID + "']")));
                    validUpGradeBonusCondition(($(chivalue).find("[name='" + UpGradeCondition_newRowID + "']")));
                    validBonusCondition(($(chivalue).find("[name='" + ConditionValue_newRowID + "']")));
                });
            });
        }

        if (deList.length > 0) {
            $.each($(deList), function (i, value) {
                var CardLevelBe_newRowID = "CardLevelBe_" + i;
                var CardLevelAf_newRowID = "CardLevelAf_" + i;

                validCardLevel(($(value).find("[name='" + CardLevelBe_newRowID + "']")));
                validCardLevel(($(value).find("[name='" + CardLevelAf_newRowID + "']")));

                $.each($(value).find("tbody[name='tbdDeGradeCondition'] tr"), function (j, chivalue) {
                    var DeGradeTimeCondition_newRowID = "DeGradeTimeCondition_" + i + "_" + j;
                    var DeGradeBonusCondition_newRowID = "DeGradeCondition_" + i + "_" + j;
                    var ConditionValue_newRowID = "ConditionValue_" + i + "_" + j;
                    if ($(chivalue).find("[data-name='DeGradeTimeCondition']").val() == "CurrentTotalYear") {
                        var GradeyearCondition_newRowID = "GradeyearCondition_" + i + "_" + j;
                        validGradeYearCondition(($(chivalue).find("[name='" + GradeyearCondition_newRowID + "']")));
                    }
                    validUpGradeTimeCondition(($(value).find("[name='" + DeGradeTimeCondition_newRowID + "']")));
                    validUpGradeBonusCondition(($(value).find("[name='" + DeGradeBonusCondition_newRowID + "']")));
                    validBonusCondition(($(value).find("[name='" + ConditionValue_newRowID + "']")));
                })
            });
        }
    }

    $("#btnSave_Sub").click(function () {
        var myStrategyType = 0;
        var myStrategyTypeURL = "";
        if ($("#StrategyType0").is(":checked")) {
            myStrategyType = 0;
            myStrategyTypeURL = "";
        }
        else if ($("#StrategyType1").is(":checked")) {
            myStrategyType = 1;
            myStrategyTypeURL = "";
        }
        else if ($("#StrategyType2").is(":checked")) {
            myStrategyType = 2;
            myStrategyTypeURL = $.trim($("#txtStrategyTypeURL").val());
            if ($.trim($("#txtStrategyTypeURL").val()) === "") {
                App.showTips('请输入URL!');
                return false;
            }
        }
        var rqData = "strategyType=" + myStrategyType;
        rqData += "&strategyTypeURL=" + encodeURIComponent(myStrategyTypeURL);
        var pageContent = $('.page-content');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: mpGlobalUtils.createRequestPath("/Member/SaveGradeChangeRule_StrategyTypeV2?mallID=" + $("#MallID").val()),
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
    });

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
            unhighlight: function (element) { // revert the change done by hightlight
                $(element).closest('.form-group').removeClass('has-error'); // set error class to the control group
            },
            success: function (label) {
                label.closest('.form-group').removeClass('has-error'); // set success class to the control group
            },
            submitHandler: function (form1) {
                success1.show();
                error1.hide();
            }

        });

        var error2 = $('.alert-danger', form1);
        var success2 = $('.alert-success', form1);

        form2.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: false, // do not focus the last invalid input
            ignore: "",
            rules: {
                FiscalStartMonth: {
                    required: true,
                    digits: true,
                    max: 12,
                    min: 1
                }
            },

            messages: {
                FiscalStartMonth: {
                    required: "请输入积分财年",
                    digits: "请输入正确的月份",
                    max: "请输入正确的月份",
                    min: "请输入正确的月份"
                }
            },

            invalidHandler: function (event, validator) { //display error alert on form submit
                success2.hide();
                error2.show();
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
            submitHandler: function (form1) {
                success2.show();
                error2.hide();
            }

        });

    }
    var myShopModel = function (data) {        
        var datajson = eval('(' + $("#" + data).val() + ')');
        $("#shopLists").html('');
        var html = '';
        $.each(datajson, function (i, item) {
            html += '<span class="s-check-busines-btn "  title="' + item.Name + '">【' + item.ID + '】' + item.Name + '</span>';
        })
        $("#shopLists").html(html);
        $("#divShowUpgrade").modal('show');
    }

    // 权限检查 - 删除按钮
    var checkDeletePermission = function () {
        var deleteButtons = document.querySelectorAll('[id^="delete-btn-"]');
        deleteButtons.forEach(function(btn) {
            checkPermission(['GradeChangeRuleEdit'], btn);
        });
    }
    
    return {
        //main function to initiate the module
        init: function (crmType) {
            if (crmType == 1 || crmType == 2) {
                handleBasicInfo();
                // window.delItem = delItem;
                // window.addUpGrade = addUpGrade;
                // window.addDeGrade = addDeGrade;
                // window.addUpGradeCondition = addUpGradeCondition;
                // window.delUpGradeCondition = delUpGradeCondition;
                // window.showGradeYearCondition = showGradeYearCondition;
                // window.searchData = searchData;
                // searchData(0, 1);
                // searchData(1, 1);
                getUpList();
                getDeList();
            }
            else {
                window.myShopModel = myShopModel;
            }
            codeDisplayModeHandle();
            checkDeletePermission();
            //validInit();
        },
        getUpList: getUpList,
        getDeList: getDeList,
        delItem: delItem,
        addUpGrade: addUpGrade,
        addDeGrade: addDeGrade,
        addUpGradeCondition: addUpGradeCondition,
        delUpGradeCondition: delUpGradeCondition,
        showGradeYearCondition: showGradeYearCondition
    };

}();

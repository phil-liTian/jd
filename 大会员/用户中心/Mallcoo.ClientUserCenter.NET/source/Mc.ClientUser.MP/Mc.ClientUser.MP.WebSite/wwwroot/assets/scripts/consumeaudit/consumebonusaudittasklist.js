var List = function () {
    var form = $('#formInfo');
    var auditForm = $('#formAuditTask');

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var rqData = "taskName=" + $('#formInfo #TaskName').val().trim();
        rqData += "&taskStatus=" + $('#TaskStatus').val();
        rqData += "&mallid=" + $('#MallID').val();
        rqData += "&pageIndex=" + pageIndex;
        rqData += "&pageSize=" + 20;
        rqData += "&jsfunc=searchData";

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/ConsumeAudit/ConsumeBonusAuditTaskListView?groupID=" + App.getQueryStringByName('groupID'),
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $('#list').html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('操作失败，请重试!');
            }
        });

        return false;
    };

    //获取错误类型列表
    var getErrorTypeList = function () {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        var rqData = {
            mallID: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/ConsumeAudit/GetConsBonusAuditErrorTypeList",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.data != null && res.data != "") {
                    var htmlStr = "";
                    //循环组装数据
                    $(res.data).each(function (index, item) {
                        if (item.IsBase) {
                            htmlStr += '<div class="row" data-IsBase="true" data-ID="' + item.ID + '"><div class="form-group"><label class="control-label col-md-1"></label ><div class="col-md-8"><p class="form-control-static" name="pErrorTypeName">' + item.Name + '</p></div></div ></div >';
                        } else {
                            htmlStr += '<div class="row" data-IsBase="false" data-ID="' + item.ID + '"><div class="form-group"><label class="control-label col-md-1"></label ><div class="col-md-8"><input class="form-control" name="iptErrorTypeName" type="text" value="' + item.Name + '" placeholder="不超过10个字" maxlength="10" /></div><div><i class="icon-trash" style="font-size:20px;padding-top:10px;cursor:pointer;" onclick="delErrorType(this)"></i></div></div></div>';
                        }
                    });

                    if (!isNullOrEmpty(htmlStr)) {
                        $("#divErrorTypeList").html(htmlStr);
                    }
                }

                $("#divErrorType").modal('show');
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    };
    //保存错误类型信息
    var saveErrorTypeInfo = function () {
        if ($("#divErrorTypeList .row").length == 0) {
            app.showTips("暂无操作数据，保存失败");
            return;
        }
        var mallID = $("#MallID").val();
        var errorTypeList = [];
        $.each($("#divErrorTypeList .row"), function (i, value) {
            var errorTypeName = "";
            var isBase = $(value).attr("data-IsBase");
            if (isBase == "true") {
                errorTypeName = $(value).find("p[name='pErrorTypeName']").text();
            } else {
                errorTypeName = $(value).find("input[name='iptErrorTypeName']").val();
            }
            if (!isNullOrEmpty(errorTypeName)) {
                errorTypeList.push({
                    ID: $(value).attr("data-ID"),
                    MallID: mallID,
                    Name: errorTypeName,
                    IsBase: isBase,
                });
            }
        });

        if (errorTypeList.length == 0) {
            app.showTips("暂无操作数据，保存失败");
            return;
        }
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        var rqData = {
            mallID: mallID,
            errorTypeData: encodeURIComponent(JSON.stringify(errorTypeList))
        };

        $.ajax({
            type: "POST",
            data: rqData,
            url: "/ConsumeAudit/DoConsBonusAuditErrorTypeEdit",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.success) {
                    App.showTips("保存成功！", 2000, function () {
                        $("#divErrorType").modal('hide');
                    });
                } else {
                    App.showTips(res.err, 2000);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    }
    //删除错误类型
    var delErrorType = function (obj) {
        $(obj).closest("div .row").remove();
    }
    //删除审计任务
    var delAuditTask = function (id) {
        $("#DelConfirmValue").val("");
        $("#DelAuditTaskID").val(id);
        $("#divDelAuditTask").modal('show');
    };

    //确认删除消费积分审计任务
    var doDelAuditTask = function () {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        var rqData = {
            id: $("#DelAuditTaskID").val(),
            mallID: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/ConsumeAudit/DoDelConsBonusAuditTask",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.success ? "删除成功!" : res.err, 2000, function () {
                   // searchData();
                    window.location.reload();
                });
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    }
    //终止审计任务
    var endAuditTask = function (id) {
        $("#EndConfirmValue").val("");
        $("#EndAuditTaskID").val(id);
        $("#divEndAuditTask").modal('show');
    }
    //确认终止消费积分审计任务
    var doEndAuditTask = function () {
        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);
        var rqData = {
            id: $("#EndAuditTaskID").val(),
            mallID: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/ConsumeAudit/DoEndConsBonusAuditTask",
            success: function (res) {
                App.unblockUI(pageContent);
                App.showTips(res.success ? "终止成功!" : res.err, 2000, function () {
                    //searchData();
                    window.location.reload();
                });
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
            }
        });
    }
    //修改审计任务
    var updAuditTask = function (id) {
        auditForm.validate().resetForm();
        $("#AuditTargetPercentage").closest(".has-error").removeClass("has-error");
        var rqData = {
            id: id,
            mallID: $("#MallID").val()
        };
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/ConsumeAudit/GetConsBonusAuditTaskByID",
            success: function (res) {
                if (res.data != null && res.data != "") {
                    var auditedPercentage = res.data.AuditedCount == 0 ? 0 : Math.floor((res.data.AuditedCount / res.data.AuditCount) * 100) / 100 * res.data.AuditTargetPercentage;
                    $("#pAudited").text(auditedPercentage + " %");
                    $("#AuditTargetPercentage").val(res.data.AuditTargetPercentage);

                    $("#UpdAuditTaskID").val(id);
                    $("#divUpdAuditTargetPercentage").modal('show');
                } else
                {
                    App.showTips("查询不到该消费审计任务！");
                }
            },
            error: function (res) {
                App.showTips('操作失败，请重试!');
            }
        });
    }
    //确认修改消费积分审计任务
    var doUpdAuditTask = function () {
        if (auditForm.validate().form()) {
            var formData = auditForm.serializeObject();
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            formData.ID = $("#UpdAuditTaskID").val();
            var data = {};
            data.postData = JSON.stringify(formData);
            $.ajax({
                type: "POST",
                data: data,
                url: "/ConsumeAudit/DoConsumeBonusAuditTaskEdit?mallID=" + $("#MallID").val(),
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res != null && res != "") {
                        if (res.success) {
                            App.showTips("修改成功！", 1500, function () {
                                //searchData();
                                //$("#divUpdAuditTargetPercentage").modal('hide');
                                window.location.reload();
                            });
                        } else {
                            App.showTips(res.err);
                        }
                    }
                },
                error: function (res) {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试!');
                }
            });
        }
    }
    //导出消费积分审计记录
    var exportConsAuditRecord = function (id) {
        $("#TaskID").val(id);
        $("#divExportTipsForm").modal('show');
    }

    //处理表单
    var handleForm = function () {
        var error = $('.alert-danger', auditForm);
        var success = $('.alert-success', auditForm);

        auditForm.validate({
            errorElement: 'span', //default input error message container
            errorClass: 'help-block', // default input error message class
            focusInvalid: true, // do not focus the last invalid input
            ignore: "",
            rules: {
                AuditTargetPercentage: {
                    required: true,
                }
            },

            messages: {
                AuditTargetPercentage: {
                    required: "请输入审计目标",
                }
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

        $(".date-picker").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            clearBtn: true,
            language: 'cn'
        });
        //查询
        $('#btnSearch').click(function () {
            searchData();
        });
        //补充错误类型
        $("#btnErrorType").click(function () {
            getErrorTypeList();
        });

        //添加一条错误类型
        $("#btnAddErrorType").click(function () {
            if ($("#divErrorTypeList .row").length >= 20) {
                App.showTips("操作已取消，最多支持添加20条错误类型，无法再添加！");
                return;
            }
            var htmlStr = '<div class="row" data-IsBase="false" data-ID="0"><div class="form-group"><label class="control-label col-md-1"></label ><div class="col-md-8"><input class="form-control" name="iptErrorTypeName" type="text" value="" placeholder="不超过10个字" maxlength="10" /></div><div><i class="icon-trash" style="font-size:20px;padding-top:10px;cursor:pointer;" onclick="delErrorType(this)"></i></div></div></div>';
            $("#divErrorTypeList").append(htmlStr);
        });

        //保存错误类型
        $("#btnConfirmErrorType").click(function () {
            saveErrorTypeInfo();
        });

        //消费积分审计删除、文本框变化事件(onblur oninput onpropertychange多事件)
        $("#DelConfirmValue").bind('blur input propertychange', function () {
            if (!isNullOrEmpty($(this).val()) && $(this).val() == "DELETE") {
                $("#btnConfirmDelAuditTask").removeClass("default").addClass("blue");
                $("#btnConfirmDelAuditTask").attr("disabled", false);
            }
        });

        //确认删除消费积分审计任务
        $("#btnConfirmDelAuditTask").click(function () {
            if (isNullOrEmpty($("#DelConfirmValue").val()) || $("#DelConfirmValue").val() != "DELETE") {
                App.showTips("操作失败，请按照正常流程进行删除！");
                return;
            }

            doDelAuditTask();
        });

        //确认终止消费积分审计任务
        $("#btnConfirmEndAuditTask").click(function () {
            doEndAuditTask();
        });

        //确认修改消费积分审计任务
        $("#btnConfirmUpdAuditPercentage").click(function () {
            doUpdAuditTask();
        });

        //初始化输入框
        $("#AuditTargetPercentage").inputmask("decimal", { digits: 2, allowMinus: false });
        $('#AuditTargetPercentage').rules("add", { max: 100, min: 0.01, messages: { max: "最大100%", min: "输入值必须大于0" } });

        //导出数据按钮初始化
        $('#btnExportCancel').click(function () {
            $("#divExportTipsForm").modal("hide");
        });
    }

    var ExporExcel = {
        init: function () {
            $('#btnExportOK').click(function () {
                ExporExcel.Expor();
            });
        },
        Expor: function () {
            var rqData = "taskID=" + $('#TaskID').val().trim();
            rqData += "&mallid=" + $('#MallID').val();
            rqData += "&jsfunc=searchData";
            rqData += "&exportCount=" + $(":radio[name='exportCount']:checked").val();

            var pageContent = $('#list').closest('.portlet');
            $.ajax({
                type: "GET",
                //data: rqData,
                url: "/ConsumeAudit/ConsBonusAuditRecordExpor?" + rqData,
                timeout: 2000,
                success: function (res) {
                    App.unblockUI(pageContent);
                    $("#divExporExcelMsg").html(res.mess);
                    $("#divExporExcel").modal('show');
                },
                complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                    if (status == 'timeout') {//超时,status还有success,error等值的情况
                        App.unblockUI(pageContent);
                        $("#divExporExcelMsg").html("请等待一段时间后去下载中心下载");
                        $("#divExporExcel").modal('show');
                    }
                },
                error: function (res) {
                    //alert("发生错误，导出失败！");
                }
            });
        }
    }

    return {
        init: function () {
            handleForm();
            searchData();
            ExporExcel.init();
            window.searchData = searchData;
            window.delErrorType = delErrorType;
            window.delAuditTask = delAuditTask;
            window.endAuditTask = endAuditTask;
            window.updAuditTask = updAuditTask;
            window.exportConsAuditRecord = exportConsAuditRecord;
        }
    };
}();
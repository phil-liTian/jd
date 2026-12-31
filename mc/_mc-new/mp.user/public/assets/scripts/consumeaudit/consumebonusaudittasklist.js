var List = function () {
    var form = $('#formInfo');
    var auditForm = $('#formAuditTask');

    // 格式化日期时间
    var formatDateTime = function(dateStr) {
        if (!dateStr) return '-';
        var d = new Date(dateStr);
        var year = d.getFullYear();
        var month = ('0' + (d.getMonth() + 1)).slice(-2);
        var day = ('0' + d.getDate()).slice(-2);
        var hour = ('0' + d.getHours()).slice(-2);
        var minute = ('0' + d.getMinutes()).slice(-2);
        var second = ('0' + d.getSeconds()).slice(-2);
        return year + '-' + month + '-' + day + ' ' + hour + ':' + minute + ':' + second;
    };

    // 渲染列表（使用模板）
    var renderList = function(data) {
        if (!data || !data.Items || data.Items.length === 0) {
            return NoDataTemplate;
        }

        // 处理数据，添加序号和格式化时间
        var dataList = [];
        for (var i = 0; i < data.Items.length; i++) {
            var item = data.Items[i];
            dataList.push({
                ID: item.ID,
                RowNum: (data.PageIndex - 1) * data.PageSize + i + 1,
                Name: item.Name || item.TaskName || '-',
                BonusStartTime: item.BonusStartTime || '-',
                BonusEndTime: item.BonusEndTime || '-',
                ConsumeStartTime: item.ConsumeStartTime || '',
                ConsumeEndTime: item.ConsumeEndTime || '',
                Status: item.Status,
                Creator: item.Creator || '-',
                CreateTime: formatDateTime(item.CreateTime)
            });
        }

        // 获取模板并渲染
        var template = document.getElementById('b-template');
        if (!template) {
            console.error('Template not found: b-template');
            return '<div class="tableinner fixed_table"><table class="table table-striped table-bordered table-hover"><tbody><tr><td colspan="8" style="text-align: center">模板加载失败</td></tr></tbody></table></div>';
        }
        
        var templateStr = template.innerHTML;
        var html = nunjucks.renderString(templateStr, {
            dataList: dataList,
            mallID: $('#MallID').val()
        });
        
        return html;
    };

    // 跳转到审核页面
    var goToAudit = function(taskID) {
        var url = Menu.siteUrl + 'ConsumeAudit/ConsumeBonusAudit?mallID=' + $('#MallID').val() + '&taskID=' + taskID;
        window.location.href = url;
    };

    // 跳转到编辑页面
    var goToEdit = function(taskID) {
        var url = Menu.siteUrl + 'ConsumeAudit/ConsumeBonusAuditTaskEdit?mallID=' + $('#MallID').val() + '&id=' + taskID;
        window.location.href = url;
    };

    // 跳转到记录列表页面
    var goToRecordList = function(taskID) {
        var url = Menu.siteUrl + 'ConsumeAudit/ConsumeBonusAuditRecordList?mallID=' + $('#MallID').val() + '&taskID=' + taskID;
        window.location.href = url;
    };

    //搜索
    var searchData = function (pageIndex) {
        pageIndex = pageIndex || 1;

        var params = {
            taskName: $('#formInfo #TaskName').val().trim(),
            taskStatus: $('#TaskStatus').val(),
            mallID: $('#MallID').val(),
            pageIndex: pageIndex,
            pageSize: 20,
            groupID: App.getQueryStringByName('groupID')
        };

        var pageContent = $('#list').closest('.portlet');
        App.blockUI(pageContent, false);

        MpService.ConsumeAudit.getTaskListView(params).then(function(res) {
            App.unblockUI(pageContent);
            if (res.Code === 1 && res.Data) {
                var listHtml = renderList(res.Data.Data);
                $('#list').html(listHtml);
                
                // 初始化分页
                $('#list').append('<div id="pager"></div>');
                $('#pager').mcPager({
                    pageIndex: res.Data.PageIndex,
                    pageSize: res.Data.PageSize,
                    total: res.Data.Total,
                    onPageChange: function(pageIndex) {
                        searchData(pageIndex);
                    }
                });
            } else {
                $('#list').html(renderList(null));
            }
            fixedTableColumn();
        }).catch(function(err) {
            console.log('%c ===>', 'font-size:20px;color:#5c5c;', err)
            App.unblockUI(pageContent);
            App.showTips('操作失败，请重试!');
        });

        return false;
    };

    //获取错误类型列表
    // MpService 中缺少此接口（GetConsBonusAuditErrorTypeList），暂时保留 $.ajax 调用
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
    // MpService 中缺少此接口（DoConsBonusAuditErrorTypeEdit），暂时保留 $.ajax 调用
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
        MpService.ConsumeAudit.doDelTask($("#DelAuditTaskID").val(), $("#MallID").val()).then(function(res) {
            App.unblockUI(pageContent);
            App.showTips(res.Code === 1 ? "删除成功!" : res.Message, 2000, function () {
                window.location.reload();
            });
        }).catch(function(err) {
            App.unblockUI(pageContent);
            App.showTips('操作失败，请重试!');
        });
    }
    //终止审计任务
    var endAuditTask = function (id) {
        $("#EndConfirmValue").val("");
        $("#EndAuditTaskID").val(id);
        $("#divEndAuditTask").modal('show');
    }
    //确认终止消费积分审计任务
    // MpService 中缺少此接口（DoEndConsBonusAuditTask），暂时保留 $.ajax 调用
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
        MpService.ConsumeAudit.getTaskByID(id, $("#MallID").val()).then(function(res) {
            if (res.Code === 1 && res.Data) {
                var auditedPercentage = res.Data.AuditedCount == 0 ? 0 : Math.floor((res.Data.AuditedCount / res.Data.AuditCount) * 100) / 100 * res.Data.AuditTargetPercentage;
                $("#pAudited").text(auditedPercentage + " %");
                $("#AuditTargetPercentage").val(res.Data.AuditTargetPercentage);
                $("#UpdAuditTaskID").val(id);
                $("#divUpdAuditTargetPercentage").modal('show');
            } else {
                App.showTips("查询不到该消费审计任务！");
            }
        }).catch(function(err) {
            App.showTips('操作失败，请重试!');
        });
    }
    //确认修改消费积分审计任务
    var doUpdAuditTask = function () {
        if (auditForm.validate().form()) {
            var formData = auditForm.serializeObject();
            var pageContent = $('#list').closest('.portlet');
            App.blockUI(pageContent, false);
            formData.ID = $("#UpdAuditTaskID").val();
            var postDataStr = JSON.stringify(formData);
            MpService.ConsumeAudit.doTaskEdit(postDataStr).then(function(res) {
                App.unblockUI(pageContent);
                if (res.Code === 1) {
                    App.showTips("修改成功！", 1500, function () {
                        window.location.reload();
                    });
                } else {
                    App.showTips(res.Message || '操作失败');
                }
            }).catch(function(err) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试!');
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
        
        //新增任务
        $('#btnAddTask').click(function () {
            var url = Menu.siteUrl + 'ConsumeAudit/ConsumeBonusAuditTaskEdit?mallID=' + $('#MallID').val();
            window.location.href = url;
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
            var params = {
                taskID: $('#TaskID').val().trim(),
                mallID: $('#MallID').val(),
                exportCount: $(":radio[name='exportCount']:checked").val()
            };

            MpService.ConsumeAudit.exportRecords(params).catch(function(err) {
                App.showTips('导出失败，请重试！');
            });
            $("#divExportTipsForm").modal("hide");
            $("#divExporExcelMsg").html("导出任务已提交，请等待下载");
            $("#divExporExcel").modal('show');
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
            // 暴露跳转函数到全局作用域
            window.goToAudit = goToAudit;
            window.goToEdit = goToEdit;
            window.goToRecordList = goToRecordList;
        }
    };
}();
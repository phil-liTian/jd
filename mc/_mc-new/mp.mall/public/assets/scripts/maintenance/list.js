var List = function () {
    var status = "";
    var isSuccess = true;
    //正整数
    var PositiveInteger = function (value) {
        var reg = /^[1-9]\d*$/;
        return !reg.test(value);
    };

    //大于0的小数
    var Positive = function (value) {
        var parnt = /^(\d|[1-9]\d+)(\.\d+)?$/;
        return !parnt.exec(value)
    }

    /* 获取列表数据 */
    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            MallID: $.trim($("#txt_MallID").val()),
            Status: $("#sel_Status").val(),
            IsEmergencyDelay: $("#sel_IsEmergencyDelay").val(),
            AreaCode: $("#sel_AreaCode").val(),
            StopStartTime: $("#stopStartTime").val(),
            StopEndTime: $("#stopEndTime").val(),
            MallType: $("#mallType").val(),
            StrFunc: "List.getList",
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: 10//App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MainTenance/ListView",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    $('#divList').html(res);
                } else {
                    $('#divList').html("暂无数据");
                }
                fixedTableColumn();

            },
            error: function (res) {
                $('#modal_tip_body').html("获取列表异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

    };

    /* 获取列表数据 */
    var updateMallStatus = function () {
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            url: "/MainTenance/UpdateMallStatus",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.mess!="") {
                    App.showTips("部分同步失败："+res.mess);
                }
                List.getList();

            },
            error: function (res) {
                $('#modal_tip_body').html("同步项目状态异常：，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });

    };

    /* 加载upload*/
    var uploadFile = function (options) {
        if (App.getBrowserVersion() < 10) {
            alert("你的浏览器版本太低");
        }
        else {
            if (options.uploadUrl == "") {
                alert("上传处理地址不能为空")
            }
            var _uploadify = $('#' + options.fileID).uploadifive({
                'fileTypeExts': ' *.xls; *.xlsx' || options.fileTypeExts,
                'auto': true,
                'multi': false || options.multi,
                'buttonText': '上传' || options.btnText,
                'buttonClass': 'button-size' || options.btnClass,//自定义样式
                'width': 56 || options.btnW,
                'height': 25 || options.btnH,
                'queueID': '' || options.queueID,
                'removeCompleted': true,
                'formData': null || options.formData,// { 'folder': folder, 'UpLoadFileType': fileType },
                'uploadScript': '' || options.uploadUrl,
                'onSelect': function () {
                },
                'onError': function () {
                    if (arguments[3] != null) {
                        window.alert('上传错误请重试，代码：' + arguments[3].info);
                    }
                },
                'onUploadComplete': options.onComplete
            });
        }
    }

    /* 导入数据 */
    var importData = function () {
        uploadFile({
            fileID: "fileUploadMaintenance", btnText: "批量导入",
            formData: "",
            uploadUrl: "/MainTenance/ImportMaintenance",
            onComplete: function (file, data) {
                if (data != null) {
                    var res = JSON.parse(data);
                    if (res.Code == 200) {
                        App.showTips("数据导入成功");
                        $("#div_UploadMaintenance").modal('hide');
                    }
                    else {
                        alert("上传失败：\n" + res.msg);
                    }
                }
                //导入之后刷新列表数据
                getList(1);
            }
        });
    };

    /* 弹出导入框 */
    var showDialog = function () {
        $("#div_UploadMaintenance").modal('show');
    };

    /* 导出数据 */
    var exportData = function () {
        var tr = $("#divList").find('tbody tr');
        if (tr.length == 1 && tr.find('td').html() == "暂无数据") {
            alert("没有可以导出的数据");
            return;
        }
        var rqData = "txt_MallID=" + $("#txt_MallID").val();
        rqData += "&sel_Status=" + $("#sel_Status").val();
        rqData += "&isEmergencyDelay=" + $("#sel_IsEmergencyDelay").val();
        rqData += "&sel_AreaCode=" + $("#sel_AreaCode").val();
        rqData += "&stopStartTime=" + $("#stopStartTime").val();
        rqData += "&stopEndTime=" + $("#stopEndTime").val();
        rqData += "&mallType=" + $("#mallType").val();

        location.href = "/MainTenance/ExportMaintenance?" + rqData;
    };
        
    /* 
     *申请续保 btnDelayAuditPass
     *维保开始日期为上一期的实际结束日期
    */
    var applyRenewal = function (id, startTime, endTime, status) {
        $("#btnApplySure").attr("disabled", false);
        $("#hidMaintenanceId").val(id);
        if (status == "Normal") {
            $("#txt_StartTime").val(startTime);
        } else {
            $("#txt_StartTime").val(endTime);
        }
        $("#txt_EndTime").val("");
        $("#txt_UnitCount").val("");
        $("#txt_Money").val("");
        $("#txt_Desc").val("");
        
        $("#btnApplySure").click(function () {
            $("#btnApplySure").attr("disabled", true);
            if (!isSuccess) {
                $("#btnApplySure").attr("disabled", false);
                console.log("不允许重复点击");
                return;
            }
            isSuccess = false;
            if ($("#txt_StartTime").val() == "") {
                isSuccess = true;
                $("#btnApplySure").attr("disabled", false);
                App.showTips("维保开始时间不能为空");
                return;
            }
            if ($("#txt_EndTime").val() == "") {
                isSuccess = true;
                $("#btnApplySure").attr("disabled", false);
                App.showTips("维保到期时间不能为空");
                return;
            }
            if ($("#txt_StartTime").val() > $("#txt_EndTime").val()) {
                isSuccess = true;
                $("#btnApplySure").attr("disabled", false);
                App.showTips("维保到期时间不得小于维保开始时间");
                return;
            }
            if ($("#txt_UnitCount").val() == "") {
                isSuccess = true;
                $("#btnApplySure").attr("disabled", false);
                App.showTips("申请续保年限不能为空");
                return;
            }
            if ($("#txt_Money").val() == "") {
                isSuccess = true;
                $("#btnApplySure").attr("disabled", false);
                App.showTips("缴纳续保费用不能为空");
                return;
            }
            if ($("#ContractNumber").val() == "") {
                isSuccess = true;
                $("#btnApplySure").attr("disabled", false);
                App.showTips("合同编号不能为空");
                return;
            }
            //调用申请续保
            var postData = {
                ID: $("#hidMaintenanceId").val(),
                StartTime: $("#txt_StartTime").val(),
                EndTime: $("#txt_EndTime").val(),
                UnitCount: $("#txt_UnitCount").val(),
                Money: $("#txt_Money").val(),
                ContractNumber: $("#txt_ContractNumber").val(),
                Desc: $("#txt_Desc").val()
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/MainTenance/ApplyForRenewal",
                success: function (res) {
                    $("#btnApplySure").attr("disabled", false);
                    isSuccess = true;
                    //若成功则刷新页面
                    if (res.success) {
                        App.showTips("申请续保成功");
                        getList(1);
                        $("#div_ApplyTips").modal('hide');
                    } else {
                        App.showTips(res.mess);
                    }
                    
                },
                error: function (res) {
                    isSuccess = true;
                    $("#btnApplySure").attr("disabled", false);
                    $('#modal_tip_body').html("申请续保异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
        //$("#btnApplySure").unbind('click').bind('click', function () {
            
        //});
        $("#div_ApplyTips").modal('show');
    };
    
    /* 申请延期 */
    var appDelay = function (id, startTime) {
        $("#hidDelayId").val(id);
        $("#txt_DelayEndTime").val(startTime);
        $("#btnApplyDelaySure").unbind('click').bind('click', function () {
            if (!$("#txt_DelayUnitCount").val()) {
                App.showTips("请填写申请延期时限");
                return;
            }
            if (!$("#txtDelayArea").val()) {
                App.showTips("请填写申请延期理由");
                return;
            }
            //调用申请延期
            var postData = {
                ID: $("#hidDelayId").val(),
                UnitCount: $("#txt_DelayUnitCount").val(),
                Desc:$("#txtDelayArea").val()
            };
            $.ajax({
                type: "POST",
                data: postData,
                url: "/MainTenance/ApplyForDelay",
                success: function (res) {
                    if (res.success) {
                        //若成功则刷新页面
                        getList(1);
                        $("#div_ApplyDelayTips").modal('hide');
                    } else {
                        $('#modal_tip_body').html("申请延期异常，" + res.mess);
                        $('#modal_tip').modal('show');
                    }
                    
                },
                error: function (res) {
                    $('#modal_tip_body').html("申请延期异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                }
            });
        });
        $("#div_ApplyDelayTips").modal('show');
    };

    //强制停用
    var forcedDisuse = function (id) {
        $("#forcedDisuseId").val(id);
        $("#btnForcedDisuseSure").unbind('click').bind('click', function () {
            if (!$("#forcedDisuseRemark").val()) {
                App.showTips("请填写强制停用备注");
                return;
            }
            var postData = { id: id, remark: $("#forcedDisuseRemark").val() }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/MainTenance/ForcedDisuse",
                success: function (res) {
                    if (res.success) {
                        
                        getList(1);
                    } else {
                        $('#modal_tip_body').html(res.mess);
                        $('#modal_tip').modal('show');
                    }
                    $("#div_forcedDisuse").modal('hide');
                },
                error: function (res) {
                    $('#modal_tip_body').html("强制停用异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                    $("#div_forcedDisuse").modal('hide');
                }
            });
        });
        $("#div_forcedDisuse").modal('show');
    };
    //强制启用
    var forcedOpening = function (id) {
        $("#forcedOpeningId").val(id);
        $("#btnForcedOpeningSure").unbind('click').bind('click', function () {
            if (!$("#forcedOpeningRemark").val()) {
                App.showTips("请填写强制启用备注");
                return;
            }
            var postData = { id: id, remark: $("#forcedOpeningRemark").val() }
            $.ajax({
                type: "POST",
                data: postData,
                url: "/MainTenance/ForcedOpening",
                success: function (res) {
                    if (res.success) {
                        getList(1);
                    } else {
                        $('#modal_tip_body').html(res.mess);
                        $('#modal_tip').modal('show');
                    }
                    $("#div_forcedOpening").modal('hide');
                },
                error: function (res) {
                    $('#modal_tip_body').html("强制启用异常，" + res.responseText);
                    $('#modal_tip').modal('show');
                    $("#div_forcedOpening").modal('hide');
                }
            });
        });
        $("#div_forcedOpening").modal('show');
    };

    var modifyMaintenance = function (id, startTime, endTime, onLineTime, status, stateDesc) {
        $("#btnModifyMaintenance").attr("disabled", false);
        $("#modifyMaintenanceId").val(id);
        $("#modifyMaintenance_StartTime").val(startTime);
        $("#modifyMaintenance_EndTime").val(endTime);
        $("#modifyMaintenance_OnlineTime").val(onLineTime);

        $("#btnModifyMaintenance").unbind('click').bind('click', function () {
            $("#btnModifyMaintenance").attr("disabled", true);
            if (!isSuccess) {
                $("#btnModifyMaintenance").attr("disabled", false);
                console.log("不允许重复点击");
                return;
            }
            isSuccess = false;

            if (!$("#modifyMaintenance_StartTime").val()) {
                isSuccess = true;
                $("#btnModifyMaintenance").attr("disabled", false);
                App.showTips("请填写维保开始时间");
                return;
            }
            if (!$("#modifyMaintenance_EndTime").val()) {
                isSuccess = true;
                $("#btnModifyMaintenance").attr("disabled", false);
                App.showTips("请填写维保到期时间");
                return;
            }
            if (!$("#modifyMaintenance_OnlineTime").val()) {
                isSuccess = true;
                $("#btnModifyMaintenance").attr("disabled", false);
                App.showTips("请填写上线时间");
                return;
            }
            if (!$("#modifyMaintenance_Desc").val()) {
                isSuccess = true;
                $("#btnModifyMaintenance").attr("disabled", false);
                App.showTips("请填写备注");
                return;
            }
            if ($("#modifyMaintenance_StartTime").val() > $("#modifyMaintenance_EndTime").val()) {
                isSuccess = true;
                $("#btnModifyMaintenance").attr("disabled", false);
                App.showTips("维保到期时间不得小于维保开始时间");
                return;
            }
            var postData = {
                id: id,
                startTime: $("#modifyMaintenance_StartTime").val(),
                endTime: $("#modifyMaintenance_EndTime").val(),
                onlineTime: $("#modifyMaintenance_OnlineTime").val(),
                remark: $("#modifyMaintenance_Desc").val()
            }
            var msg = "";
            if (status == "Normal" || status == "DueSoon") {
                if (new Date(Date.parse($("#modifyMaintenance_StartTime").val())) > new Date()) {
                    msg = "当前状态为" + stateDesc+"，维保时间调整为：" + $("#modifyMaintenance_StartTime").val() + "至" + $("#modifyMaintenance_EndTime").val() + "后，维保尚未生效，项目无法正常使用。";
                }
            } else {
                if (new Date(Date.parse($("#modifyMaintenance_StartTime").val())) > new Date()) {
                    msg = "当前状态为" + stateDesc +"，维保时间调整为：" + $("#modifyMaintenance_StartTime").val() + "至" + $("#modifyMaintenance_EndTime").val() + "后，维保尚未生效，项目无法正常使用。";
                } else if (new Date(Date.parse($("#modifyMaintenance_StartTime").val())) < new Date() && new Date(Date.parse($("#modifyMaintenance_EndTime").val())) > new Date()) {
                    msg = "当前状态为" + stateDesc +"，维保时间调整为：" + $("#modifyMaintenance_StartTime").val() + "至" + $("#modifyMaintenance_EndTime").val() + "后，状态更新为正常。";
                }
            }

            if (!msg || confirm(msg) == true) {
                $.ajax({
                    type: "POST",
                    data: postData,
                    url: "/MainTenance/ModifyMaintenance",
                    success: function (res) {
                        isSuccess = true;
                        $("#btnModifyMaintenance").attr("disabled", false);
                        if (res.success) {
                            getList(1);
                        } else {
                            $('#modal_tip_body').html(res.mess);
                            $('#modal_tip').modal('show');
                        }
                        $("#div_modifyMaintenance").modal('hide');
                    },
                    error: function (res) {
                        $("#btnModifyMaintenance").attr("disabled", false);
                        isSuccess = true;
                        $('#modal_tip_body').html("调整维保时间异常，" + res.responseText);
                        $('#modal_tip').modal('show');
                        $("#div_modifyMaintenance").modal('hide');
                    }
                });
            } else {
                $("#btnModifyMaintenance").attr("disabled", false);
                isSuccess = true;
                return false;
            }
            
        });
        $("#div_modifyMaintenance").modal('show');
    };

    /* 
     * 审核
     * id
     * type 类型 1:续保；2:延期
    */
    var auditDelay = function (id,type,hisid) {
        //审核先弹出申请信息
        var postData = {
            id:id
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MainTenance/GetByID",
            success: function (res) {
                if (res.success) {
                    if (type == 2) {
                        //展示申请信息
                        $("#hidDelayAuditID").val(id);
                        $("#hidDelayHistoryID").val(hisid);
                        $("#lbl_EndTime").html(res.data.EndTime);
                        $("#lbl_DelayTerm").html(res.data.UnitCountStr);
                        $("#lbl_DelayDesc").html(res.data.Desc);
                        $("#div_DelayAudit").modal('show');
                    } else {
                        //续保
                        $("#hidRenewalAuditID").val(id);
                        $("#hidRenewalHistoryID").val(hisid);
                        $("#lbl_StartRenewalTime").html(res.data.StarTime);
                        $("#lbl_EndRenewalTime").html(res.data.EndTime);
                        $("#lbl_RenewalTerm").html(res.data.UnitCountStr);
                        $("#lbl_RenewalMoney").html(res.data.Money);
                        $("#lbl_RenewalDesc").html(res.data.Desc);
                        $("#div_RenewalAudit").modal('show');
                    }

                } else {
                    $('#modal_tip_body').html(res.mess);
                    $('#modal_tip').modal('show');
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("查询维保信息异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    }

    /* 延期审核结果 */
    var auditDelyResult = function (isSuccess) {
        var pageContent = $('#div_DelayAudit');
        App.blockUI(pageContent, false);
        var postData = {
            ID: $("#hidDelayAuditID").val(),
            HistoryID: $("#hidDelayHistoryID").val(),
            AuditResult: isSuccess,
            Desc: $("#txtAuditDelayDesc").val()
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MainTenance/ExpiredAudit",
            success: function (res) {
                $("#div_DelayAudit").modal("hide");
                App.unblockUI(pageContent);
                if (res.success) {
                    //续保访问数据成功
                    getList(1);
                } else {
                    $('#modal_tip_body').html(res.mess);
                    $('#modal_tip').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html("续保审核异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };

    /* 续保审核结果 */
    var auditRenewalResult = function (isSuccess) {
        var pageContent = $('#div_RenewalAudit');
        App.blockUI(pageContent, false);
        var postData = {
            ID: $("#hidRenewalAuditID").val(),
            HistoryID: $("#hidRenewalHistoryID").val(),
            AuditResult: isSuccess,
            Desc: $("#txtAuditRenewalDesc").val()
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MainTenance/RenewalAudit",
            success: function (res) {
                $("#div_RenewalAudit").modal('hide');
                App.unblockUI(pageContent);
                if (res.success) {
                    //续保访问数据成功
                    getList(1);
                } else {
                    $('#modal_tip_body').html(res.mess);
                    $('#modal_tip').modal('show');
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);
                $('#modal_tip_body').html("续保审核异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };
    
    /* 强制停用 */
    //var forcedDisuse = function (id) {
    //    if (confirm("确定强制停用？"))
    //    {
    //        var postData = { id: id }
    //        $.ajax({
    //            type: "POST",
    //            data: postData,
    //            url: "/MainTenance/ForcedDisuse",
    //            success: function (res) {
    //                if (res.success) {
    //                    getList(1);
    //                } else {
    //                    $('#modal_tip_body').html(res.mess);
    //                    $('#modal_tip').modal('show');
    //                }
    //            },
    //            error: function (res) {
    //                $('#modal_tip_body').html("强制停用异常，" + res.responseText);
    //                $('#modal_tip').modal('show');
    //            }
    //        });
    //    }
    //};

    /* 强制启用 */
    //var forcedOpening = function (id) {
    //    if (confirm("确定强制启用？")) {
    //        var postData = { id: id }
    //        $.ajax({
    //            type: "POST",
    //            data: postData,
    //            url: "/MainTenance/ForcedOpening",
    //            success: function (res) {
    //                if (res.success) {
    //                    getList(1);
    //                } else {
    //                    $('#modal_tip_body').html(res.mess);
    //                    $('#modal_tip').modal('show');
    //                }
    //            },
    //            error: function (res) {
    //                $('#modal_tip_body').html("强制启用异常，" + res.responseText);
    //                $('#modal_tip').modal('show');
    //            }
    //        });
    //    }
    //};

    /* 点击编辑 */
    var editMaintenance = function (id, Status) {
        status = Status;
        var postData = { id: id }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MainTenance/EditMaintenance",
            success: function (res) {
                if (res.success) {

                    $("#hidID").val(id);
                    $("#status").val(Status);
                    $("#txt_EditPeriod").val(res.data.Period);
                    $("#txt_EditLinkMan").val(res.data.LinkMan);
                    $("#txt_EditMobile").val(res.data.Mobile);
                    $("#sel_EditArear").val(res.data.AreaID);
                    $("#Email_Normal").val(res.data.Email);
                    $("#Grade_Normal").val(res.data.Grade);
                    $("#Renewal_Normal").val(res.data.Renewal);
                    $("#Maintenancer_Normal").val(res.data.Maintenancer);
                    $("#Operator_Normal").val(res.data.Operator);
                    $("#Amount_Normal").val(res.data.Amount);
                    if (Status != "None") {
                        $("#txt_EditStartTime").val(ConvertDate(res.data.StartTime));
                        $("#txt_EditEndTime").val(ConvertDate(res.data.EndTime));
                        $("#txt_OnlineTime").val(ConvertDate(res.data.OnlineTime));
                        $("#txt_EditStartTime").attr("disabled", true);
                        $("#txt_EditEndTime").attr("disabled", true);
                        $("#txt_OnlineTime").attr("disabled", true);
                    } else {
                        $("#txt_EditStartTime").val("");
                        $("#txt_EditEndTime").val("");
                        $("#txt_OnlineTime").val("");
                        $("#txt_EditStartTime").attr("disabled", false);
                        $("#txt_EditEndTime").attr("disabled", false);
                        $("#txt_OnlineTime").attr("disabled", false);
                    }

                    $("#div_Edit").modal('show');
                } else {
                    $('#modal_tip_body').html(res.mess);
                    $('#modal_tip').modal('show');
                }
            },
            error: function (res) {
                $('#modal_tip_body').html("编辑访问异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };

    /* json返回时间戳转换时间类型 */
    function ConvertDate(jsondate) {
        var date = new Date(parseInt(jsondate.replace("/Date(", "").replace(")/", ""), 10));
        var year = date.getFullYear();
        var month = date.getMonth() + 1;
        var day = date.getDate();
        return year + "-" + add0(month) + "-" + add0(day);
    }
    function add0(m) { return m < 10 ? '0' + m : m }


    /* 编辑保存 */
    var editSave = function () {
        if (status = "None") {
            //判断数据
            if ($("#txt_EditStartTime").val() == "") {
                //$('#modal_tip_body').html("开始时间不能为空");
                //$('#modal_tip').modal('show');
                App.showTips("开始时间不能为空");
                return;
            }
            if ($("#txt_EditEndTime").val() == "") {
                App.showTips("结束时间不能为空");
                return;
            }
            if ($("#txt_OnlineTime").val() == "") {
                App.showTips("上线时间不能为空");
                return;
            }
            
            if ($("#txt_EditStartTime").val() > $("#txt_EditEndTime").val()) {
                App.showTips("开始时间不能大于结束时间");
                return;
            }
        }
        if ($("#txt_EditPeriod").val() == "" || Number($("#txt_EditPeriod").val()) < 1) {
            App.showTips("维保周期不能为空且不能小于1");
            return;
        }
        if ($("#sel_EditArear").val() < 1) {
            App.showTips("请选择所属区域");
            return;
        }

        var postData = {
            ID: $("#hidID").val(),
            Status: $("#status").val(),
            StartTime: $("#txt_EditStartTime").val(),
            EndTime: $("#txt_EditEndTime").val(),
            Period: $("#txt_EditPeriod").val(),
            OnlineTime: $("#txt_OnlineTime").val(),
            LinkMan: $("#txt_EditLinkMan").val(),
            Mobile: $("#txt_EditMobile").val(),
            Email: $("#Email_Normal").val(),
            Grade: $("#Grade_Normal").val(),
            Renewal: $("#Renewal_Normal").val(),
            Maintenancer: $("#Maintenancer_Normal").val(),
            Operator: $("#Operator_Normal").val(),
            Amount: $("#Amount_Normal").val(),
            AreaCode: $("#sel_EditArear").val(),
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/MainTenance/EditSave",
            success: function (res) {
                $("#div_Edit").modal('hide');
                if (res.success) {
                    getList(1);
                } else {
                    $('#modal_tip_body').html(res.mess);
                    $('#modal_tip').modal('show');
                }
            },
            error: function (res) {
                $("#div_Edit").modal('hide');
                $('#modal_tip_body').html("编辑异常，" + res.responseText);
                $('#modal_tip').modal('show');
            }
        });
    };


    /* 初始加载 */
    var handForm = function () {
        /* 日期选择控件初始化 */
        $(".txt_data").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            language: 'cn'
        });

        $("#btnSearch").click(function () {
            getList(1);
        });

        importData();
        getList(1);
    };

    return {
        init: function () {
            handForm();
            window.PositiveInteger = PositiveInteger;
        },
        getList: getList,
        importData: importData,
        exportData: exportData,
        showDialog: showDialog,
        applyRenewal: applyRenewal,
        appDelay: appDelay,
        auditDelay: auditDelay,
        forcedOpening: forcedOpening,
        forcedDisuse: forcedDisuse,
        auditDelyResult:auditDelyResult,
        auditRenewalResult: auditRenewalResult,
        editMaintenance: editMaintenance,
        editSave: editSave,
        updateMallStatus: updateMallStatus,
        modifyMaintenance: modifyMaintenance
    }
}();
var List = function () {
    var queryType = 1;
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
        queryType = 1;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            MallID: $.trim($("#txt_MallID").val()),
            Product: !$("#txt_Product").val() ? [] : $("#txt_Product").val(),
            SignAreaID: $("#txt_SignAreaID").val(),
            AreaID: $("#txt_AreaID").val(),
            StopStartTime: $("#StopStartTime").val(),
            StopEndTime: $("#StopEndTime").val(),
            ProjectTypeID: $("#txt_ProjectTypeID").val(),
            ProjectLevelID: $("#txt_ProjectLevelID").val(),
            Loss: $("#txt_Loss").val(),
            StrFunc: "List.getList",
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: 10//App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Operation/ListView",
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

    var getSeniorList = function (pageIndex) {
        queryType = 2;
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData = {
            MallID: $.trim($("#Senior_MallID").val()),
            City: $("#Senior_City").val(),
            IsOnline: $("#Senior_OnLine").val(),
            MallStatus: $("#Senior_Status").val(),
            keywords: $("#Senior_Keyword").val(),
            MaintenanceStatus: $("#Senior_MaintenanceStatus").val(),
            MaintenanceIsEmergencyDelay: $("#Senior_IsEmergencyDelay").val(),
            MaintenanceAreaID: $("#Senior_MaintenanceAreaID").val(),
            MaintenanceStartTime: $("#Senior_stopStartTime").val(),
            MaintenanceEndTime: $("#Senior_stopEndTime").val(),
            MaintenanceRenewal: $("#Senior_MaintenanceRenewal").val(),
            MaintenanceOnlineStartTime: $("#Senior_MaintenanceOnlineStartTime").val(),
            MaintenanceOnlineEndTime: $("#Senior_MaintenanceOnlineEndTime").val(),
            Product: !$("#Senior_Product").val() ? [] : $("#Senior_Product").val(),
            AreaID: $("#Senior_AreaID").val(),
            StopStartTime: $("#Senior_ServiceStartTime").val(),
            StopEndTime: $("#Senior_ServiceEndTime").val(),
            CityAreaID: $("#Senior_CityAreaID").val(),
            ProjectTypeID: $("#Senior_ProjectTypeID").val(),
            ProjectLevelID: $("#Senior_ProjectLevelID").val(),
            Loss: $("#Senior_Loss").val(),
            StrFunc: "List.getSeniorList",
            PageIndex: (pageIndex == null) ? 1 : pageIndex,
            PageSize: 10//App.PageSize
        };

        $.ajax({
            type: "POST",
            data: postData,
            url: "/Operation/ListSeniorView",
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

    //重置
    var reset = function () {
        $('#Senior_City').val(null).trigger("change");
        $('#Senior_MallID').val(null).trigger("change");
        $("#Senior_OnLine").val("");
        $("#Senior_Status").val("");
        $("#Senior_Keyword").val("");
        $("#Senior_MaintenanceStatus").val("");
        $("#Senior_IsEmergencyDelay").val("");
        $("#Senior_MaintenanceAreaID").val("");
        $("#Senior_stopStartTime").val("");
        $("#Senior_stopEndTime").val("");
        $("#Senior_MaintenanceRenewal").val("");
        $("#Senior_MaintenanceOnlineStartTime").val("");
        $("#Senior_MaintenanceOnlineEndTime").val("");
        $("#Senior_AreaID").val("");
        $('#Senior_CityAreaID').val(null).trigger("change");
        $("#Senior_ProjectTypeID").val("");
        $("#Senior_ProjectLevelID").val("");
        $('#Senior_Product').val(null).trigger("change");
        $("#Senior_Loss").val("");
        $("#Senior_ServiceStartTime").val("");
        $("#Senior_ServiceEndTime").val("");
    };
        
    //编辑修改
    var modifyOperation = function () {

        var Products = [];
        $("input[type='checkbox'][name='Products']").each(function () {
            if ($(this).is(":checked")) {
                Products.push($(this).val());
            }
        });
        var postData = {
            param: {
                ID: $("#hidID").val(),
                AreaID: $("#AreaID").val(),
                AreaName: $("#AreaID").val() == "" ? "":$("#AreaID  option:selected").text().trim(),
                CityAreaID: $("#AreaID").val() != 3 ? "" : $("#CityAreaID").val(),
                CityAreaName: $("#AreaID").val() != 3 ? "" : ($("#CityAreaID").val() == "" ? "" : $("#CityAreaID option:selected").text()),
                ProjectTypeID: $("input[name='ProjectTypeID']:checked").val(),
                ProjectTypeName: $("input[name='ProjectTypeID']:checked").data("name"),
                ProjectLevelID: $("input[name='ProjectLevelID']:checked").val(),
                ProjectLevelName: $("input[name='ProjectLevelID']:checked").data("name"),
                Products: Products,
                ProductDesc: $("#ProductDesc").val(),
                BusinessManager: $("#BusinessManager").val(),
                ProjectManager: $("#ProjectManager").val(),
                CustomerManager: $("#CustomerManager").val(),
                Manager: $("#Manager").val(),
                ManagerPosition: $("#ManagerPosition").val(),
                ManagerMobile: $("#ManagerMobile").val(),
                ManagerEmail: $("#ManagerEmail").val(),
                Contacts: $("#Contacts").val(),
                ContactsPosition: $("#ContactsPosition").val(),
                ContactsMobile: $("#ContactsMobile").val(),
                ContactsEmail: $("#ContactsEmail").val(),
                MallArea: $("#MallArea").val(),
                OpenTime: $("#OpenTime").val(),
                Loss: $("input[name='Loss']:checked").val(),
                LossTime: $("#LossTime").val(),
                LossReason: $("#LossReason").val(),
                LossType: $("#LossType").val(),
                ThirdSupplier: $("#ThirdSupplier").val(),
                ServiceEndTime: $("#ServiceEndTime").val()

            }
        }
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Operation/ModifyOperation",
            success: function (res) {
                isSuccess = true;
                $("#btnModifyMaintenance").attr("disabled", false);
                if (res.success) {
                    getList(1);
                } else {
                    $('#modal_tip_body').html(res.mess);
                    $('#modal_tip').modal('show');
                }
                $("#div_Edit").modal('hide');
            },
            error: function (res) {
                isSuccess = true;
                $('#modal_tip_body').html("保存失败，" + res.responseText);
                $('#modal_tip').modal('show');
                $("#div_Edit").modal('hide');
            }
        });
      
    };

    var clear = function () {
        $("#AreaID").val("");
        $("#CityAreaID").val("");
        $(("input[name='ProjectTypeID']")).each(function () {
            if ($(this).is(":checked")) {
                $(this).attr("checked", false);
            }
        });
        $(("input[name='ProjectLevelID']")).each(function () {
            if ($(this).is(":checked")) {
                $(this).attr("checked", false);
            }
        });
        $("input[type='checkbox'][name='Products']").each(function () {
            if ($(this).is(":checked")) {
                $(this).attr("checked", false);
            }
        });
        $("#Products").val("");
        $("#ProductDesc").val("");
        $("#BusinessManager").val("");
        $("#Manager").val("");
        $("#ManagerPosition").val("");
        $("#ManagerMobile").val("");
        $("#ManagerEmail").val("");
        $("#Contacts").val("");
        $("#ContactsPosition").val("");
        $("#ContactsMobile").val("");
        $("#ContactsEmail").val("");
        $(("input[name='Loss']")).each(function () {
            if ($(this).is(":checked")) {
                $(this).attr("checked", false);
            }
        });
        $("#ServiceEndTime").val("");
        $("#LossTime").val("");
        $("#LossReason").val("");
        $("#LossType").val("");
        $("#ThirdSupplier").val("");

        $(":radio").uniform({ radioClass: 'myRadioClass' })
        $(":checkbox").uniform({ checkboxClass: 'mycheckboxClass' })
    }

    var updateLoss = function () {

        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            url: "/Operation/UpdateLoss",
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res.success == true) {
                    List.getList(1);
                } else {
                    App.showTips("同步失败");
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips("同步失败" + res.responseText);
            }
        });

    };

    var exportOperation = function () {
        var param1 = {
            MallID: $.trim($("#txt_MallID").val()),
            Product: !$("#txt_Product").val() ? [] : $("#txt_Product").val(),
            SignAreaID: $("#txt_SignAreaID").val(),
            AreaID: $("#txt_AreaID").val(),
            StopStartTime: $("#StopStartTime").val(),
            StopEndTime: $("#StopEndTime").val(),
            ProjectTypeID: $("#txt_ProjectTypeID").val(),
            ProjectLevelID: $("#txt_ProjectLevelID").val(),
            Loss: $("#txt_Loss").val(),
        };
        var param2 = {
            MallID: $.trim($("#Senior_MallID").val()),
            City: $("#Senior_City").val(),
            IsOnline: $("#Senior_OnLine").val(),
            MallStatus: $("#Senior_Status").val(),
            keywords: $("#Senior_Keyword").val(),
            MaintenanceStatus: $("#Senior_MaintenanceStatus").val(),
            MaintenanceIsEmergencyDelay: $("#Senior_IsEmergencyDelay").val(),
            MaintenanceAreaID: $("#Senior_MaintenanceAreaID").val(),
            MaintenanceStartTime: $("#Senior_stopStartTime").val(),
            MaintenanceEndTime: $("#Senior_stopEndTime").val(),
            MaintenanceRenewal: $("#Senior_MaintenanceRenewal").val(),
            MaintenanceOnlineStartTime: $("#Senior_MaintenanceOnlineStartTime").val(),
            MaintenanceOnlineEndTime: $("#Senior_MaintenanceOnlineEndTime").val(),
            Product: !$("#Senior_Product").val() ? [] : $("#Senior_Product").val(),
            AreaID: $("#Senior_AreaID").val(),
            StopStartTime: $("#Senior_ServiceStartTime").val(),
            StopEndTime: $("#Senior_ServiceEndTime").val(),
            CityAreaID: $("#Senior_CityAreaID").val(),
            ProjectTypeID: $("#Senior_ProjectTypeID").val(),
            ProjectLevelID: $("#Senior_ProjectLevelID").val(),
            Loss: $("#Senior_Loss").val(),
        };
  
        var pageContent = $('#divList');
        App.blockUI(pageContent, false);

        var postData =
        {
            queryType: queryType,
            param1: param1,
            param2: param2
        };
        $.ajax({
            type: "POST",
            data: postData,
            url: "/Operation/DownOperation?",
            timeout: 2000,
            success: function (res) {
                App.unblockUI(pageContent);
                $("#divMsg").html(res.mess);
                $("#divTipsForm").modal('show');
            },
            complete: function (XMLHttpRequest, status) { //请求完成后最终执行参数
                if (status == 'timeout') {//超时,status还有success,error等值的情况
                    App.unblockUI(pageContent);
                    $("#divMsg").html("请等待一段时间后去下载中心下载");
                    $("#divTipsForm").modal('show');
                }
            },
            error: function (res) {
                //alert("发生错误，导出失败！");
            }
        });

    }

    /* 编辑保存 */
    var editSave = function () {
        if (status = "None") {
            //判断数据
            if ($("#txt_EditStartTime").val() == "") {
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

        getList(1);

        $('#AreaID').change(function () {
            if ($("#AreaID").val() == "3") {
                $("#cityArea").show();
            } else {
                $("#cityArea").hide();
            }

        });
        $("#txt_Product").select2();
        $("#Senior_Product").select2();
    };

    return {
        init: function () {
            handForm();
            window.PositiveInteger = PositiveInteger;
        },
        getList: getList,
        getSeniorList: getSeniorList,
        editSave: editSave,
        modifyOperation: modifyOperation,
        reset: reset,
        updateLoss: updateLoss,
        exportOperation: exportOperation
    }
}();
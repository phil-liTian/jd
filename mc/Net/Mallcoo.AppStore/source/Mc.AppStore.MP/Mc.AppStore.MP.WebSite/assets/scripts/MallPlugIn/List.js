var List = function () {
    
    var basicInit = function () {
        $(".form_datetime").datepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            language: 'cn'
        });
        
    }

    var sortField = "";
    var sortDir = "";

    var getList = function (pageIndex) {
        var pageContent = $('#divList');
        // 校验
        var keyWord = $("#Name").val() || "";
        var regex = /^[\d|A-z|\u4E00-\u9FFF]+$/i;
        //if (keyWord !== "" && !regex.test(keyWord)) {
        //    App.showTips("应用名称不可以输入特殊字符");
        //    return false;
        //}

        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 20,
            jsFunc: "List.getList",
            mallID: $("#MallID").val(),
            pID: $("#pID").val(),
            name: $("#Name").val() || "",
            beginEndTime: $("#beginEndTime").val(),
            endEndTime: $("#endEndTime").val(),
            status: $("#Status").val(),
            isFree: $("#IsFree").val(),
            isExpired: $("#IsExpired").val(),
            pluginTypeID: $("#PluginTypeID").val(),
            sortBy: sortField,
            sortDir: sortDir
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            url: "/MallPlugIn/MallPlugInListView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                    // 排序样式
                    if (sortField !== "" && sortDir !== "") {
                        $("th[data-field='" + sortField + "']").removeClass("sorting").addClass("sorting_" + sortDir);
                    }
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    }

    var exportMallPlugin = function()
    {
        var postData = {
            mallID: $("#MallID").val(),
            pID: $("#pID").val(),
            name: $("#Name").val() || "",
            beginEndTime: $("#beginEndTime").val(),
            endEndTime: $("#endEndTime").val(),
            status: $("#Status").val(),
            isFree: $("#IsFree").val(),
            isExpired: $("#IsExpired").val(),
            pluginTypeID: $("#PluginTypeID").val()
        };
        // 导出
        location.href = "/MallPlugin/MallPluginExport?" + parseParam(postData);
    }

    var parseParam = function (param, key) {
        var paramStr = "";
        for (var ig in param)
            paramStr += "&" + ig + "=" + param[ig];
        return paramStr.substr(1);
    };


    function initDateTime() {
        $("#StartTime,#EndTime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            minView: 2,
            language: 'cn'
        });

        $("#StartTime").change(function () {
            $('#EndTime').datetimepicker('setStartDate', getMyDate(Date.parse($("#StartTime").val()) + 24 * 3600 * 1000));
        });

        $("#EndTime").change(function () {
            $('#StartTime').datetimepicker('setEndDate', getMyDate(Date.parse($("#EndTime").val()) - 24 * 3600 * 1000));
        });

        $('#StartTime').datetimepicker('setEndDate', getMyDate(Date.parse($("#EndTime").val()) - 24 * 3600 * 1000));
        $('#EndTime').datetimepicker('setStartDate', getMyDate(Date.parse($("#StartTime").val()) + 24 * 3600 * 1000));
    }
    function getMyDate(str) {
        var oDate = new Date(str),
            oYear = oDate.getFullYear(),
            oMonth = oDate.getMonth() + 1,
            oDay = oDate.getDate(),
            oTime = oYear + '-' + getzf(oMonth) + '-' + getzf(oDay);//最后拼接时间  
        return oTime;
    };
    function getzf(num) {
        if (parseInt(num) < 10) {
            num = '0' + num;
        }
        return num;
    } 

    var editPlugIn = function (pid,id,status) 
    {
        //已取消
        if(typeof(status)!='undefined'&&status == -3)
        {
            App.showTips('该应用的所有订单已取消，请重新订购！');
            return;
        }
        $.ajax({
            type: "POST",
            async: false,
            data: { pid: pid, id: id },//data: { mallID: _mid, pid: pid, id: id },
            url: "/MallPlugIn/MallPlugInEdit",
            success: function (res) {
                var htmlStr = "";
                if (res != null && res != "") {
                    $("#MallPlugInEditDiv").html(res);
                    initDateTime();
                }
                    
                $("#divModal").modal("show");
            },
            error: function (res) {
                App.showTips('操作失败，请重试！');
            }
        });

        
        
    }

    //添加插件
    var savePlugIn = function () {
        //if ($("#ServiceHelperField").val() != "0" && ($("#ContractNo").val() == "" || $.trim($("#ContractNo").val()) == "")) {
        //    App.showTips('请填写合同编号！');
        //    return false;
        //}
        if (confirm("确定续订您所选择应用吗?")) {
            var data = $("#piForm").serializeObject();

            var pageContent = $('#divModal');
            App.blockUI(pageContent, false);
            data.IsReNew = true;
            $.ajax({
                url: "/MallPlugIn/DoSaveMallPlugIn",
                type: "POST",
                data: data,
                success: function (res) {
                    App.unblockUI(pageContent);

                    if (res.success) {
                        App.showTips("续订完成", 2000, function () {
                            $("#divModal").modal("hide");
                            $("#PID").val("");
                            getList();
                            //setTimeout(function () { window.location.href = "/MallPlugIn/MallPlugInList?mallID=" + data.MallID; }, 500);
                        });
                    }
                    else {
                        $("#divModal").modal("hide");
                        App.showTips(res.message || '操作失败');
                    }
                    
                    
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                    $("#divModal").modal("hide");
                }
            });
        }
    }

    
    var sortBy = function (target,field) {
        sortField = field;
        // 当前排序
        sortDir = $(target).hasClass("sorting_desc") ? "asc" : "desc";
        getList();
        //if ($(target).hasClass("sorting_desc")) {
        //    $(target).removeClass("sorting").removeClass("sorting_desc").addClass("sorting_asc");
        //} else {
        //    $(target).removeClass("sorting").removeClass("sorting_asc").addClass("sorting_desc");
        //}
        //// 清除排序
        //$(target).siblings("th[class^='sorting']").removeClass("sorting_asc").removeClass("sorting_desc").addClass("sorting");
    }

    var updatePlugInStatus = function (id, remark,status) {
        $("#removeModal").modal("show");
        $("#RemoveRemark").val(remark);
        $("#dId").val(id);
        $("#curStatus").val(status);
        if (status == 2)// 启用变成禁用
        {
            $("#operTitle").text("禁用应用");
        }
        else if (status == -2)
        {
            $("#operTitle").text("启用应用");
        }
        else
        {
            $("#operTitle").text("删除应用");
        }
    }

    var removeConfirm = function () {
        var curStatus = $("#curStatus").val();
        // 校验
        var removeRemark = $("#RemoveRemark").val() || "";
        var regex = /^[\d|A-z|\u4E00-\u9FFF]+$/i;
        if (removeRemark !== "" && !regex.test(removeRemark)) {
            App.showTips("备注不可以输入特殊字符");
            return false;
        }
        if (removeRemark.length > 200) {
            App.showTips("最多可输入200个字符");
            return false;
        }
        if (confirm(curStatus == 2 ? "确认禁用该应用吗?" : (curStatus == -2 ? "确定启用该应用吗?" : "确认删除该应用吗?"))) {
            $.ajax({
                url: "/MallPlugIn/RemoveMallPlugIn",
                type: "POST",
                data: { id: $("#dId").val(), status: curStatus, remark: removeRemark },
                success: function (res) {
                    if (res.success) {
                        App.showTips("操作成功");
                    }
                    else {
                        App.showTips(res.message || '操作成功');
                    }
                    $("#removeModal").modal("hide");
                    getList();
                },
                error: function () {
                    App.showTips('操作失败，请重试！');
                    $("#removeModal").modal("hide");
                }
            });
        }
    }

    

    return {
        init: function () {
            basicInit()
            getList();
        },
        getList: getList,
        editPlugIn: editPlugIn,
        savePlugIn: savePlugIn,
        sortBy: sortBy,
        removeConfirm: removeConfirm,
        updatePlugInStatus: updatePlugInStatus,
        exportMallPlugin: exportMallPlugin
    };
}();
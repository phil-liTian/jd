var List = function () {

    var pageContent = $('#divList');

    var getList = function (pageIndex) {
        // 校验
        var keyWord = $("#Name").val() || "";
        var regex = /^[\d|A-z|\u4E00-\u9FFF]+$/i;
        if (keyWord !== "" && !regex.test(keyWord)) {
            App.showTips("应用名称不可以输入特殊字符");
            return false;
        }

        var postData = {
            pageIndex: pageIndex || 1,
            pageSize: 20,
            jsFunc: "List.getList",
            name: $("#Name").val() || ""
        };

        App.blockUI(pageContent, false);

        $.ajax({
            type: "POST",
            data: postData,
            async: false,
            url: "/MallPlugIn/MallPlugInManageView",
            success: function (res) {
                App.unblockUI(pageContent);

                if (res != null && res != "") {
                    $("#divList").html(res);
                }
                fixedTableColumn();
            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });
    };

    var handleForm = function () {

        $('#Name').keypress(function (e) {
            if (e.which == 13) {
                getList();
            }
        });
    }

    function initDateTime() {
        $("#StartTime").datetimepicker({
            autoclose: true,
            format: 'yyyy-mm-dd',
            pickerPosition: 'bottom-left',
            //todayBtn: true,
            //minuteStep: 1,
            minView: 2,
            language: 'cn'
        });
        // 最小值判定
        if ($("#StartTime").data("min")== 1) {
            $('#StartTime').datetimepicker('setStartDate', $("#StartTime").val());
        }
    }

    var addPlugInModal = function (id) {
        // 取对应的插件
        $.ajax({
            type: "POST",
            async: false,
            data: { mallID: _mid, pid: id },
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
    var addPlugIn = function() {
        // 非试用周期，合同编号必填，否则非比填
        if ($("#ServiceHelperField").val() != "0" && ($("#ContractNo").val() == "" || $.trim($("#ContractNo").val()) == ""))
        {
            App.showTips('请填写合同编号！');
            return false;
        }

        if (confirm("确定添加您所选择应用吗?")) {
            var data = $("#piForm").serializeObject();

            var pageContent = $('#divModal');
            App.blockUI(pageContent, false);
            //delete data.Remark;
            //var postData = {
            //    postData: JSON.stringify(data),
            //    remark: $("#Remark").val()
            //};

            $.ajax({
                url: "/MallPlugIn/DoSaveMallPlugIn",
                type: "POST",
                data: data,
                success: function (res) {
                    App.unblockUI(pageContent);
                    if (res.success) {
                        App.showTips(res.message, 1500, function () {
                            setTimeout(function () { window.location.href = "/MallPlugIn/MallPlugInList?mallID=" + _mid + "&pid=" + data.PID; }, 500);
                        });
                    }
                    else {
                        App.showTips(res.message || '操作失败');
                    }
                    $("#divModal").modal("hide");
                },
                error: function () {
                    App.unblockUI(pageContent);
                    App.showTips('操作失败，请重试！');
                    $("#divModal").modal("hide");
                }
            });
        }
    }

    return {
        init: function () {
            getList();
            handleForm();
        },
        getList: getList,
        addPlugInModal:addPlugInModal,
        addPlugIn: addPlugIn
    };
}();
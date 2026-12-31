var Edit = function () {
    /**
     * 开-关按钮操作
     * @param 对象ID obj
     * @param 打开还是关闭 flag
     */
    var doToggle = function (obj, flag) {
        if (flag == true) {
            $("#" + obj).parent().attr("class", "switch-on switch-animate");
            $("#" + obj).attr("checked", true);
        } else {
            $("#" + obj).parent().attr("class", "switch-off switch-animate");
            $("#" + obj).attr("checked", false);
        }
    };
    /**
     * 
     * */
    var isDeclarePass = function () {

        if ($("#txtHolidayHourLimit").val() == "") {
            App.showTips('节假日与公休日时间不能为空!');
            return false;
        }
        if ($("#txtUnHolidayHourLimit").val() == "") {
            App.showTips('非节假日与非公休日时间不能为空!');
            return false;
        }

        return true;
    };

    /**
     * 获取数据
     * */
    var loadData = function () {
        var pageContent = $('.form');
        var postData = {
            mallID: Tools.GetParam("mallID"),
            parkID: Tools.GetParam("parkID")
        };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/LoadDiscountRule"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res.m !== 1) {
                    App.showTips(res.e);
                }
                $("#hidruleID").val(res.d.ID);
                $("#txtHolidayHourLimit").val("");
                $("#txtUnHolidayHourLimit").val("");
                doToggle("IsIntellegent", false);
                if (res.d.ID > 0) {
                    $("#txtHolidayHourLimit").val(res.d.HolidayHourLimit);
                    $("#txtUnHolidayHourLimit").val(res.d.WorkDayHourLimit);
                    doToggle("IsIntellegent", res.d.IsIntellegent);
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('获取数据失败，请重试!');
            }
        });
    };

    /**
     * 保存数据
     * */
    var postSaveData = function () {
        if (!isDeclarePass()) {
            return;
        }
        var pageContent = $('.form');
        var postData = {
            RuleID: $("#hidruleID").val(),
            mallID: $("#hidmallID").val(),
            parkID: $("#hidparkID").val(),
            HolidayHourLimit: $("#txtHolidayHourLimit").val(),
            UnHolidayHourLimit: $("#txtUnHolidayHourLimit").val(),
            IsIntellegent: $("#IsIntellegent").is(":checked")
        };
        App.blockUI(pageContent, false);
        $.ajax({
            type: "POST",
            data: postData,
            url: mpGlobalUtils.createRequestPath("/DiscountManage/IGCDiscountRuleSave"),
            success: function (res) {
                App.unblockUI(pageContent);
                if (res != null && res != "") {
                    App.showTips(res.m === 1 ? "保存成功！" : res.e, 1500, function () {
                        loadData();
                    });
                }
            },
            error: function (res) {
                App.unblockUI(pageContent);

                App.showTips('保存失败，请重试!');
            }
        });
    };

    //初始化数据
    var handleEdit = function () {

        $("#btnYes").click(function () {
            $("#btnSure").attr("disabled", false);
            $("#divSureTips").modal('show');
        });

        /**
         保存数据
         */
        $('#btnSure').click(function () {
            $("#btnSure").attr("disabled", true);
            $("#divSureTips").modal('hide');
            postSaveData();
        });
        /**
         * 放弃
         **/
        $("#btnCancel").click(function () {
            loadData();
        });
        loadData();
    }

    return {
        init: function () {
            handleEdit();
        }
    };
}();
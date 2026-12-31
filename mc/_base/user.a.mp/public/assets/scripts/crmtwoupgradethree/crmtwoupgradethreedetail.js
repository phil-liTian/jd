var crmTwoUpgradeThreeSetting = function () {
    //App.getQueryStringByName('groupID')

    var saveInfo = function (isSwitch) {
        $.ajax({
            type: "POST",
            url: "/api/user/CrmTwoUpgradeThree/CrmTwoUpgradeThreeSave?id=" + App.getQueryStringByName('id') + "&isSwitch=" + isSwitch,
            beforeSend: function (item) {
                $("#btnUpgradeCRMThree").attr("disabled", true);
            },
            success: function (res) {
                //App.unblockUI(pageContent);
                if (res != null && res != "") {
                    if (res.code !== 200) {
                        App.showTips(res.Message);
                    }
                    else {
                        loadsetInterval();
                    }
                }
            },
            error: function (res) {
                App.showTips("保存失败，请重试!");
            }
        });
    };
    $("#btnUpgradeCRMThree").click(function () {       
        var mycount = parseInt($("#hiddMallcount").val());       
        if (mycount == 1) {
            if (confirm("请确定要升级？")) {
                $("#divConfirm").modal("show");
            }
            $("#btnConfirm").unbind("click");
            $("#btnConfirm").bind("click", (function () {
                saveInfo(1);
            }));

            $("#btnNoConfirm").unbind("click");
            $("#btnNoConfirm").bind("click", (function () {                
                saveInfo(0);
            }));
        }
        else {
            if (confirm("请确定要升级？")) {
                saveInfo(0);
            }
        }

        

    });

    var nIntervId;
    function loadsetInterval() {
        nIntervId = setInterval(function () {
            loadDetail();
        }, 1000);
    }

    var loadDetail = function () {
        $.ajax({
            type: "POST",
            url: "/api/user/CrmTwoUpgradeThree/GetCrmTwoUpgradeThree?id=" + App.getQueryStringByName('id'),
            success: function (res) {
                if (res != null && res != "") {
                    if (res.code !== 200) {
                        clearInterval(nIntervId);
                    }
                    else {
                        if (res.data.UpgradeStatus !== 1) {
                            $("#p_detal").html(res.data.UpgradeDetails);
                            $("#UpgradeSpeed2").html(res.data.UpgradeSpeed.toString() + " %");
                            $("#UpgradeSpeed1").width(res.data.UpgradeSpeed.toString() + "%");

                            clearInterval(nIntervId);
                        }
                        else {
                            $("#p_detal").html(res.data.UpgradeDetails);
                            $("#UpgradeSpeed2").html(res.data.UpgradeSpeed.toString() + " %");
                            $("#UpgradeSpeed1").width(res.data.UpgradeSpeed.toString() + "%");
                        }
                    }
                }
                else {
                    clearInterval(nIntervId);
                }
            },
            error: function (res) {
                App.showTips("失败，请重试!");
            }
        });
    };
    return {
        init: function (upStatus) {
            if (upStatus === "1") {
                loadsetInterval();                
            }
        },
    };
}();
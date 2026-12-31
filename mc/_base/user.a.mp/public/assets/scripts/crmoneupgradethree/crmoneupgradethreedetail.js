var crmOneUpgradeThreeSetting = function () {
    //App.getQueryStringByName('groupID')

    var saveInfo = function () {     
        $.ajax({
            type: "POST",            
            url: "/api/user/CrmOneUpgradeThree/CrmOneUpgradeThreeSave?id=" + App.getQueryStringByName('id'),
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
        if (confirm("请确定要升级？")) {
            saveInfo();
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
            url: "/api/user/CrmOneUpgradeThree/GetCrmOneUpgradeThree?id=" + App.getQueryStringByName('id'),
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

var LiftRule = {

    LiftRuleList: function () {
        var postData = {
            MallID: $mid
        };

        invokeAPI($SiteDomain_API + "User/GetLiftRule", postData, {
            successCallback: function (res) {
                if (res != null) {
                    //不显示升降级规则
                    if (res.d.ShowType == 0) {
                        $("#noDataDiv").attr("style", "display:block");

                    } else if (res.d.ShowType == 2) {//只显示升级规则
                        $("#isUpRuleDiv").attr("style", "display:block");

                        var upList = res.d.UpgradeList;
                        //升级
                        if (upList != null && upList.length > 0) {
                            var str = '';
                            for (i = 0; i < upList.length; i++) {
                                str += '<p><em class="marr10">•</em>' + upList[i] + '</p>';
                            }
                            $("#upRuleDiv").html(str);
                        } else {
                            $("#upRuleDiv").html("暂无规则");
                        }

                    } else if (res.d.ShowType == 3) {//只显示降级规则
                        $("#isDpRuleDiv").attr("style", "display:block");
                        var dpList = res.d.DownGradeList;
                        //降级
                        if (dpList != null && dpList.length > 0) {
                            var str = '';
                            for (i = 0; i < dpList.length; i++) {
                                str += '<p><em class="marr10">•</em>' + dpList[i] + '</p>';
                            }
                            $("#dpRuleDiv").html(str);
                        } else {
                            $("#dpRuleDiv").html("<div class='nodata'>暂无规则</div>");
                        }

                    } else if (res.d.ShowType == 1) {//显示所有
                        $("#isUpRuleDiv").attr("style", "display:block");
                        $("#isDpRuleDiv").attr("style", "display:block");
                        var upList = res.d.UpgradeList;
                        var dpList = res.d.DownGradeList;
                        //升级
                        if (upList != null && upList.length > 0) {
                            var str = '';
                            for (i = 0; i < upList.length; i++) {
                                str += '<p><em class="marr10">•</em>' + upList[i] + '</p>';
                            }
                            $("#upRuleDiv").html(str);
                        } else {
                            $("#upRuleDiv").html("<div class='nodata'>暂无规则</div>");
                        }
                        //降级
                        if (dpList != null && dpList.length > 0) {
                            var str = '';
                            for (i = 0; i < dpList.length; i++) {
                                str += '<p><em class="marr10">•</em>' + dpList[i] + '</p>';
                            }
                            $("#dpRuleDiv").html(str);
                        } else {
                            $("#dpRuleDiv").html("<div class='nodata'>暂无规则</div>");
                        }
                    }
                }
            }
        }, 1);

    }
}
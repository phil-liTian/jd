
var Raiders = {
    ReadyFunction: function () {
        Raiders.MallCardList();
        Raiders.GradeChangeRuleList();
        Raiders.GradeUpConditionList();
    },

    MallCardList: function () {
        var postData = {
            MallID: $mid
        }

        invokeAPI($SiteDomain_API + "User/GetMemberRaidersCard", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    if (res.d.MemberCardConfigList != null && res.d.MemberCardConfigList.length > 0) {
                        $("#divMallCard").attr("style", "display:block");
                    }
                    var mallCardTempFn = doT.template($("#mallCardTemplate").html());
                    var html = mallCardTempFn(res.d);
                    $("#divMallCard").append(html);
                }
            }
        })
    },

    GradeChangeRuleList: function () {
        var postData = {
            MallID: $mid
        };

        invokeAPI($SiteDomain_API + "User/GetGradeChangeRuleListV2", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    //不显示升降级规则
                    if (res.d.ShowType == 0) {
                        $("#divNoData").attr("style", "display:block");

                    } else {
                        $("#divYesData").attr("style", "display:block");
                        var updeGradeRuleTemp = doT.template($("#updeGradeRuleTemplate").html());
                        var html = updeGradeRuleTemp(res.d);
                        $("#divUpdeRule").append(html);
                    }
                    ////不显示升降级规则
                    //if (res.d.ShowType == 0) {
                    //    $("#divNoData").attr("style", "display:block");

                    //} else if (res.d.ShowType == 2) {//只显示升级规则
                    //    $("#divIsUpGrade").attr("style", "display:block");

                    //    var upList = res.d.UpgradeList;
                    //    //升级
                    //    if (upList != null && upList.length > 0) {
                    //        var str = '';
                    //        for (i = 0; i < upList.length; i++) {
                    //            str += '<p>' + upList[i] + '</p>' + (i == upList.length - 1 ? '' : '<br />');
                    //        }
                    //        $("#divUpGrade").html(str);
                    //    } else {
                    //        $("#divUpGrade").html("暂无规则");
                    //    }

                    //} else if (res.d.ShowType == 3) {//只显示降级规则
                    //    $("#divIsDeGrade").attr("style", "display:block");
                    //    var dpList = res.d.DownGradeList;
                    //    //降级
                    //    if (dpList != null && dpList.length > 0) {
                    //        var str = '';
                    //        for (i = 0; i < dpList.length; i++) {
                    //            str += '<p>' + dpList[i] + '</p>' + (i == dpList.length - 1 ? '' : '<br />');
                    //        }
                    //        $("#divDeGrade").html(str);
                    //    } else {
                    //        $("#divDeGrade").html("暂无规则");
                    //    }

                    //} else if (res.d.ShowType == 1) {//显示所有
                    //    $("#divIsUpGrade").attr("style", "display:block");
                    //    $("#divIsDeGrade").attr("style", "display:block");
                    //    var upList = res.d.UpgradeList;
                    //    var dpList = res.d.DownGradeList;
                    //    //升级
                    //    if (upList != null && upList.length > 0) {
                    //        var str = '';
                    //        for (i = 0; i < upList.length; i++) {
                    //            str += '<p>' + upList[i] + '</p>' + (i == upList.length - 1 ? '' : '<br />');
                    //        }
                    //        $("#divUpGrade").html(str);
                    //    } else {
                    //        $("#divUpGrade").html("暂无规则");
                    //    }
                    //    //降级
                    //    if (dpList != null && dpList.length > 0) {
                    //        var str = '';
                    //        for (i = 0; i < dpList.length; i++) {
                    //            str += '<p>' + dpList[i] + '</p>' + (i == dpList.length - 1 ? '' : '<br />');
                    //        }
                    //        $("#divDeGrade").html(str);
                    //    } else {
                    //        $("#divDeGrade").html("暂无规则");
                    //    }
                    //}
                }
            }
        })
    },

    GradeUpConditionList: function () {
        var postData = {
            MallID: $mid
        }

        invokeAPI($SiteDomain_API + "User/GetMallCardUpCondition", postData, {
            successCallback: function (res) {
                if (res != null && res.d != null) {
                    var conditionTempFn = doT.template($("#upConditionTemplate").html());
                    var html = conditionTempFn(res.d);
                    $("#divCondition").append(html);
                    if (res.d.GradeConditionList != null && res.d.GradeConditionList.length > 0) {
                        $("#divCondition").attr("style", "display:block");
                        Raiders.ProgressRate();
                    }
                } 
            }
        })
    },
    ProgressRate: function () {
        $('.circle').each(function (index, e) {
            var v = $(this).find('.pie_right').find('.right').css('transform');
            var num = v.replace(/rotate\((\d*||\d+\.\d*)deg\)/, '$1') % 360;
            if (num <= 180) {
                $(this).find('.pie_right').find('.right').css('transform', "rotate(" + num + "deg)");
            } else {
                $(this).find('.pie_right').find('.right').css('transform', "rotate(180deg)");
                $(this).find('.pie_left').find('.left').css('transform', "rotate(" + (num - 180) + "deg)");
            };
        });
    }
}
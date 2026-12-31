
var cmManager = {
    getDetail: function () {
        var _that = this;
        var postData = { mallid: $mid };
        invokeAPI($SiteDomain_API + "CMManager/GetCMManager", postData, {
            successCallback: function (res) {
                debugger;
                if (res.m == 1) {
                    $('#href').attr('href', $SiteDomain + $mid + "/CMManager/AddMessage");
                    $("#name").text("我是  " + res.d.NickName);
                    $("#email").text(res.d.Email);
                    $("#weChat").text(res.d.WeChat);
                    $("#motto").text(res.d.Motto);
                    $("#Land").html(res.d.Land + "个点赞");
                    $("#CustomerUserID").val(res.d.CustomerUserID);
                    $("#ManagerUserID").val(res.d.CmsUserID);
                    var labels = res.d.Labels;
                    var str = "";
                    var phoneStr = "";
                    for (var i = 0; i < labels.length; i++) {
                        var a = i + 1;
                        if (labels[i]!="") {
                            str += "<span class='itag itagpo" + a + "'>" + labels[i] + "</span>";
                        }
                        
                    }
                    $('#labels').html(str)
                    phoneStr = "<a href='tel:" + res.d.Mobile + "'>\n<div class='bgicon'><i class='smc smcdianhua'></i></div>\n<span>给我来电</span>\n</a>";
                    $('#phone').html(phoneStr)
                    if (util.getCookie($("#CustomerUserID").val() + $("#ManagerUserID").val() + $mid)) {
                        $("#addLand").addClass("cur");
                    }

                } else {
                    $("#hasManager").addClass("dis_none");
                    $("#noManager").removeClass("dis_none");
                }
                
            },
            errorCallback: function (res) {
                $("#hasManager").addClass("dis_none");
                $("#noManager").removeClass("dis_none");
    
            },
            showLoadingFun: function () {
                lib.showLoading("加载中");
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },

    addLand: function () {
        var postData = { mallid: $mid };
        invokeAPI($SiteDomain_API + "CMManager/addLand", postData, {
            successCallback: function (res) {
                debugger;
                if (res.m == 1) {
                    $("#addLand").addClass("cur");
                    util.setCookie($("#CustomerUserID").val() + $("#ManagerUserID").val() + $mid, true,86400000);
                    cmManager.getDetail();

                }

            },
            errorCallback: function (res) {
                $("#hasManager").addClass("dis_none");
                $("#noManager").removeClass("dis_none");

            },
            showLoadingFun: function () {
                lib.showLoading("加载中");
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },

}

$(function () {
    $('#addLand').click(function (e) {
        var cookie = util.getCookie($("#CustomerUserID").val() + $("#ManagerUserID").val() + $mid);
        if (cookie) {
            lib.showTip("今天已经赞过了，明天再来吧");
            return;
        }
        cmManager.addLand();
    })

})

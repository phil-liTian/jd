
var CMservice = {
    addCMservice: function () {
        if ($("#mobile").val() == "") {
            alert("手机号不能为空！");
            return;
        }
        if ($("#name").html() == "") {
            alert("会员姓名不能为空！");
            return;
        }
        if ($("#card").html() == "") {
            alert("会员卡号不能为空！");
            return;
        }
        if ($("#showtype").val() == "") {
            alert("服务类型不能为空！");
            return;
        }
        if ($("#showdate").val() == "") {
            alert("服务开始时间不能为空！");
            return;
        }
        $("#submitbtn").hide();
        var Data = {
            mallID: Tools.GetParam("mallID"),
            userID: $("#userID").html(), 
            serviceType: $("#showtype").val(), 
            serviceStartTime: $("#showdate").val(),
            managerID: $("#managerID").html(),
        };

        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/AddCMService",
            success: function (res) {
                $("#submitbtn").show();
                if (res.m == 1) {
                    window.location.href = $SiteDomain_Current + "/CM/CMService/EditService?mallID=" + Tools.GetParam("mallID") + "&ID=" + res.result.Data.ID;

                }

            },
            error: function (res) {
                $("#submitbtn").show();
            }
        });
    },
    getCustomer: function () {
        if ($("#mobile").val() == "") {
            alert("手机号不能为空！");
            return;
        }

        var Data = {
            mallID: Tools.GetParam("mallID"),
            mobile: $("#mobile").val(),
        };

        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/CMService/GetCustomer",
            success: function (res) {
                if (res.m == 1 && res.result.Code == 1 && res.result.Data != null) {
                    $("#name").html(res.result.Data.UserRealName);
                    $("#card").html(res.result.Data.MallCardNo);
                    $("#id").html(res.result.Data.ID);
                    $("#userID").html(res.result.Data.UserID);
                    $("#managerID").html(res.result.Data.ManagerID);

                } else {
                    $("#name").html("");
                    $("#card").html("");
                    $("#id").html("");
                    $("#userID").html("");
                    $("#managerID").html("");
                }

            },
            error: function (res) {
                App.unblockUI(pageContent);
                App.showTips('操作失败，请重试！');
            }
        });

    },
    getDetail: function () {
        if (Tools.GetParam("mobile") != null && Tools.GetParam("mobile") != "") {
            $("#mobile").val(Tools.GetParam("mobile"));
            CMservice.getCustomer();

        }
    },

}
$(function () {
    $('#submitbtn').click(function (e) {
        CMservice.addCMservice();
    })

    $('#btnSearch').click(function (e) {
        CMservice.getCustomer();
    })

})

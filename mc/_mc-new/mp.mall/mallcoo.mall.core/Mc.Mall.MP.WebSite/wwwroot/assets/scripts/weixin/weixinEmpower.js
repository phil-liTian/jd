
function showDiv() {
    preAddWx(function () {
        $('#divShow').modal('show');
    });
}

function showInfo() {
    $('#divShowInfo_Wx').modal('show');
}

function preAddWx(callback) {
    $.ajax({
        type: "POST",
        data: "mallID=" + $("#MallID").val(),
        url: "/Weixin/AddEmpower",
        success: function (res) {
            if (res) {
                if (res.success) {
                    $("#btnAdd1").attr("href", res.url);
                    if (callback) {
                        callback();
                    }
                } else {
                    App.showTips(res.err);
                }
            } else {
                App.showTips('获取预授权码失败!');
            }
        },
        error: function (res) {
        }
    });
}

function shuaxin()
{
    window.location.reload();
}

function showMsg(msg) {
    if (msg) {
        App.showTips(msg, 3000, function () {
            window.location.href = "/Weixin/WeixinEmpower?" + "mallID=" + $("#MallID").val() + "&groupID=4";
        });
    }
}

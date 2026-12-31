var TaobaoEdit = function () {
    var _MallID = $("#MallID").val();
    var _ID = $("#taobaoAuthID").val();
    function showInfo(type) {
        $('#divShowInfo_Taobao').modal('show');
    }

    function beginAuth() {
        $('#divBeginAuth_Taobao').modal('show');
    }

    function confirmAuth() {
        var url = getAuthUrl();

        var popup = window.open('_blank');
        popup.location = url;

        loopCheckPopup(popup);
    }

    function getAuthUrl() {
        var url;
        $.ajax({
            type: "POST",
            async: false,
            data: "mallID=" + _MallID,
            url: "/Taobao/GetAuthUrl",
            success: function (res) {
                url = res.url;
            },
            error: function (res) {
            }
        });

        return url;
    }

    function cancelAuth() {
       
        $.ajax({
            type: "POST",
            async: false,
            data: {
                mallid: _MallID,
                id: _ID
            },
            url: "/Taobao/CalcelAuth",
            success: function (res) {
                $('#divShowInfo_Taobao').modal('hide');
                showMsg(res.Message);
                if (res.Code == 1) {
                    window.reload();
                }
                return "";
            },
            error: function (res) {
               
            }
        });

    }

  

    function loopCheckPopup(popup) {
        var loop = setInterval(function () {
            if (popup.closed) {
                clearInterval(loop);
                console.log("popup closed");
                window.location.reload();
            }
        }, 500);
    }

    return {
        init: function () {

        },
        showInfo: showInfo,
        beginAuth: beginAuth,
        confirmAuth: confirmAuth,
        cancelAuth: cancelAuth

    };
}();

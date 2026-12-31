//新美大授权
var MeiduanEdit = function () {

    function handleEdit () {

    }

    function showInfo() {
        $('#divShowInfo_MeiTuan').modal('show');
    }

    function showDiv() {
        prepareAuth(function (url) {
            $('#btnAuthMeituan').data("url", url);
            $('#divShow_Meituan').modal('show');
        });
    }

    function prepareAuth(callback) {
        var mallID = $("#MallID").val();

        $.ajax({
            type: "POST",
            data: "mallID=" + mallID,
            url: "/Meituan/GetMeituanAuthUrl",
            success: function (res) {
                if (!res) {
                    App.showTips('获取授权链接失败!');
                    return;
                }

                if (res.success) {
                     if (callback) {
                         callback(res.url);
                    }
                }
                else {
                    App.showTips(res.err);
                }
            },
            error: function (res) {
            }
        });
    }

    function auth() {
        var url = $('#btnAuthMeituan').data("url");
        if (!url) {
            App.showTips("获取授权链接失败");
            return;
        }

        var popup = window.open('_blank');
        popup.location = url;
        $('#divShow_Meituan').modal('hide');

        loopCheckPopup(popup);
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

    //写法2
    function openUrl(url) {
        var a = $('<a href="' + url + '" target="_blank"></a>')[0];
        var e = document.createEvent('MouseEvents');
        e.initEvent('click', true, true);
        a.dispatchEvent(e);
    }

    return {
        init: function () {
            handleEdit();
        },
        auth: auth,
        showDiv: showDiv,
        showInfo: showInfo,
    }
}();
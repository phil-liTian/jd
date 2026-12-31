//说明；文字长按复制

(function () {
    //长按事件 callback
    function longpress(id, cb) {
        //var timeOutEvent;
        //document.querySelector('#' + id).addEventListener('touchstart', function (e) {
        //    clearTimeout(timeOutEvent);// 开启定时器前先清除定时器，防止重复触发
        //    // 开启延时定时器
        //    timeOutEvent = setTimeout(function () {
        //        cb(); // 调用长按之后的逻辑函数func
        //    }, 300);
        //});

        //document.querySelector('#' + id).addEventListener('touchmove,touchend', function (e) {
        //    // 长按过程中，手指若移动则清除定时器||时间小于我们设置的长按时间，则为点击事件,中断长按逻辑
        //    clearTimeout(timeOutEvent);
        //});

        $("#" + id).on({
            touchstart: function (e) {
                timeOutEvent = setTimeout(function () {
                    //此处为长按事件
                    cb();
                }, 500);
            },
            touchmove: function () {
                clearTimeout(timeOutEvent);
                timeOutEvent = 0;
                e.preventDefault();
            },
            touchend: function (e) {
                clearTimeout(timeOutEvent);
                if (timeOutEvent != 0) {//点击
                    //此处为点击事件----在此处添加跳转详情页
                }
                return false;
            }
        });
    }

    //复制到剪切板
    function copy(id,successCallback) {
        var clipboard = new Clipboard('#' + id);
        clipboard.on("success", function (e) {
            successCallback(e);
        });
    }

    var pressCopy = {
        longpress: longpress,
        copy: copy
    }
    window.pressCopy = pressCopy;
})();


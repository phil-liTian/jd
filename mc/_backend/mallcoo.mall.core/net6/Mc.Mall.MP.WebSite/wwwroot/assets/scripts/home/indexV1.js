var IndexEdit = function () {

    var articleList = function () {
        var rqData = "pageIndex=" + 1;
        rqData += "&pageSize=" + 3;
        $.ajax({
            type: "POST",
            data: rqData,
            url: "/Home/AtricleList",
            success: function (res) {
                if (res != null && res != "") {
                    if (res.success == "1") {
                        var obj = JSON.parse(res.data);
                        var trs = "";
                        $.each(obj, function (n, value) {
                            //var JsonDateValue = new Date(value.PubDate).Format("yyyy/MM/dd");
                            trs += "<div class=\"det-list\"><p class=\"det-title\">" + value.Title + "</p><p class=\"det-des\">" + value.Summary + "</p><p class=\"det-time\">" + value.PubDate + "<a href=\"http://www.mallcoo.cn/News/NewsDetails?id=" + value.ID + "\" target=\"_blank\"><button class=\"det-btn\">详细</button></a></p></div>";
                        });
                        $("#articlelist").append(trs);
                    }
                }
            },
            error: function (res) {
                $("#articlelist").append("加载失败，请重试!");
            }
        });
    }

    Date.prototype.Format = function (fmt) { //IE下无效 
        var o = {
            "M+": this.getMonth() + 1, //月份 
            "d+": this.getDate(), //日 
            "h+": this.getHours(), //小时 
            "m+": this.getMinutes(), //分 
            "s+": this.getSeconds(), //秒 
            "q+": Math.floor((this.getMonth() + 3) / 3), //季度 
            "S": this.getMilliseconds() //毫秒 
        };
        if (/(y+)/.test(fmt)) fmt = fmt.replace(RegExp.$1, (this.getFullYear() + "").substr(4 - RegExp.$1.length));
        for (var k in o)
            if (new RegExp("(" + k + ")").test(fmt)) fmt = fmt.replace(RegExp.$1, (RegExp.$1.length == 1) ? (o[k]) : (("00" + o[k]).substr(("" + o[k]).length)));
        return fmt;
    }

    var handleForm = function () {
        $('.page-con-left .pro-list li').each(function () {
            var _this = $(this);
            _this.hover(function () {
                _this.siblings().removeClass("hover");
                _this.addClass("hover");
            }, function () {
                _this.removeClass("hover");
            });
        });
        $('.btn-blue').click(function () {
            $('.all-mask').show();
            $('.all-mask').next().show();
            $('body').bind('mousewheel', function () {
                return false;
            });
        });
        $('.all-mask').click(function () {
            $(this).hide();
            $(this).next().hide();
            $('body').unbind('mousewheel');
        });
    }

    return {
        init: function () {
            handleForm();
            articleList();
        }
    };

}();
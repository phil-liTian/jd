/// <autosync enabled="true" />
/// <reference path="../app.js" />

(function ($) {
    
    function More(data, callback) {
        isLoading = true;
        invokeAPIAsync("/UserInfo/GetBonusHistoryList", data, true, "post"
            , function (res) {
                if (res.m == 1) {
                    $("#totalBonus").html(res.d.TotalBonus);
                    callback(res.d.BonusHistorySModelList);
                }
                else {
                    dialog(res.e);
                }
            });
    }
    function Init() {
        isLoading = true;
        pi = 1;
        pc = 1;
        $("#thelist").html("");
        var data = {
            pageIndex: pi,
            pageSize: ps
        };
        More(data, callback)
    }

    var callback = function (res) {
        if (res && res.length > 0) {
            pc += 2;
        }
        else {
            pc = pi;
        }
        if (res && res.length > 0) {
            $(".nothings").hide();
            var html = new EJS({ text: $('#listview').html() }).render({ list: res });
            $("#thelist").append(html);
        } else {
            $(".nothings").show();
            if ($("#thelist").html() == "") {
                $(".nothings").html("很遗憾，没有找到所查询的数据～");
            } else {
                $(".nothings").html("已加载全部");
            }
            pi = 1;
            pc = 1;
        }
        isLoading = false;
    };

    function GetMore() {
        if (isLoading) {
            return;
        }
        pi++;
        if (pi < pc) {
            var data = {
                pageIndex: pi,
                pageSize: ps
            };
            More(data, callback);
        }
    }

    //初始化列表展示
    function InitListInfo() {
        invokeAPIAsync("UserInfo/GetUserAndBonus", null, true, "post",
                function (res) {
                    var userInfoHtml = userInfoTemp.render({ userInfo: res.d });
                    $("#div_UserInfo").html(userInfoHtml);
                }
            )
    }

    function List() {
        this.init = function () {
            isLoading = false;
            $(window).scroll(function () {
                if ($(document).scrollTop() >= $(document).height() - $(window).height()) {
                    GetMore();
                }
            });
            Init();
        };
        this.action = function () {
            
        };
    }

    window.list = new List;

})(Zepto || jQuery);
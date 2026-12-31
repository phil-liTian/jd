var tools = {
    //判断{}对象是否为空
    isEmptyObject: function (e) {
        var t;
        for (t in e)
            return !1;
        return !0
    },
    // 获取url中的参数 a.aspx?id=123 => 123
    getQueryString: function (name) {
        var val = window.location.search.substr(1)
        if (util.isNullOrEmpty(val)) {
            return null;
        }

        name = name || "";
        name = name.toLowerCase();

        var array = val.split("&");
        for (var i = 0; i < array.length; i++) {
            var temp = array[i].split("=");
            if (temp[0].toLowerCase() === name) {
                return temp.length > 1 ? temp[1] : null;
            }
        }
        return null;
    },
    starLevel: function (n,targetId,target) {
        for (i = 0; i < n; i++) {
            if (typeof (target) != 'undefined')
            {
                $(target).find("i").eq(i).removeClass().addClass("mp-star2");
                //$(target).find("i").each(function () {
                //    $(this).eq(i).removeClass().addClass("mp-star2");
                //})
            }
            else if (typeof (targetId)!='undefined')
            {
                $(targetId).eq(i).removeClass().addClass("mp-star2");
            }
            else
            {
                $(".starlist i").eq(i).removeClass().addClass("mp-star2");
            }
            
        }
    },
    formateDate: function (v) {
        if (!v)
            return "";
        if (v.length < 16)
            return v;
        return v.substr(0, 16).replace(/\//g, "-")
    }
};
var custom_common = {
    getAvatar: function (n, t) {
        var i = "";
        if (util.isNullOrEmpty(t))
        {
            i = util.formatImgUrl("mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png",300,300);
            $("#" + n).attr("src", i);
        }
        else {
            if (t.indexOf("http") == 0) {
                $("#" + n).attr("src", t);
            } else {
                $("#" + n).attr("src", util.formatImgUrl(t, 300, 300));
            }
     
        }
    },
    // 获取url中的参数 a.aspx?id=123 => 123
    getQueryString: function (url, name) {
        var val = url;
        if (util.isNullOrEmpty(val)) {
            return null;
        }
        var data = util.decodeUrlParams(val);
        if(data){
            return data[name];
        }
        return null;
    },
}
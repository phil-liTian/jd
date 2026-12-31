var global = {
    //获取token（先取url中的token，再取cookie中的token）
    getToken: function () {
        return util.getQueryString($TokenName) || util.getCookie($TokenName);
    }
}
var user_global = {
    getAvatar: function (avatar, w, h) {
        if (avatar.indexOf('http://') > -1) {
            return avatar;
        } else {
            return util.formatImgUrl(avatar, w, h);
        }
    },
}
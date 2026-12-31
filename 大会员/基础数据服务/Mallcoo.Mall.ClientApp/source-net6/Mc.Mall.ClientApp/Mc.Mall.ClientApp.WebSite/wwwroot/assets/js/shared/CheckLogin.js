CheckLogin = {
    //js判断是否登陆
    isLogin: function () {
        var _token = util.getQueryString($TokenName) || util.getCookie($TokenName);
        if (!util.isNullOrEmpty(_token)) {
            return true;
        }
        return false;
    }
}
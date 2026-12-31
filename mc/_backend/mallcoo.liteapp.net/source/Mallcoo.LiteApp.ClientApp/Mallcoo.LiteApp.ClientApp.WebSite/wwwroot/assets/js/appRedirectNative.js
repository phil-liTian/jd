;
(function (global) {

    _isAppRedirect = function () {
        return _type == 1 || _type == 2;
    }
    function AppRedirect() {

        this.isAppRedirect = _isAppRedirect;
    }

    //页面跳转 
    AppRedirect.prototype.gotoMiniAppPage = function (miniid, minipath, h5url) {
        if (_isAppRedirect() && global.MallcooJavaScriptInterface && global.MallcooJavaScriptInterface.OpenWXMiniProgram) {           
            MallcooJavaScriptInterface.OpenWXMiniProgram(miniid, minipath);
        }
        else {
            //跳转到h5url
            appNative.gotoPage(decodeURIComponent(h5url));
        }
        //回退
        setTimeout(appNative.backPage(), 500);
    }
    global.appRedirect = new AppRedirect();
})(window);

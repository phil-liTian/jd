var maskAD_park = {
    //页面加载时候的检查
    check: function () {
        this.appendStyle(this.showAD);
    },
    //显示
    showAD: function () {
        var that = this;
        var postData = { MallID: $mid };
        invokeAPI($SiteDomain_API + "SaicMobility/GetRightSet", postData, {
            successCallback: function (res) {
                //res.d.IsShow = true;
                //res.d.Url = "http://www.baidu.com";
                if (res != null && res.d != null && res.d.IsShow) {
                    console.log(document.querySelector('.maskADS_park'));
                    if (!document.querySelector('.maskADS_park')) {
                        $("body").append('<div class="maskADS_park a"><div class="positionADS_park"><div><img src="' + util.formatImgUrl(res.d.Photo, 750, 800, 3, 100, "_raw") + '"' + ((res.d.Url || "" != "") ? ' data-href="' + res.d.Url + '"' : '') + '></div><span class="closeADS_park Sicon-close" onclick="maskADClose_park()"></span></div></div>')
                        $("body").append("<script>document.querySelector('.maskADS_park') && document.querySelector('.maskADS_park').addEventListener('touchmove', function (e) { e.preventDefault(); }, false); function maskADClose_park() {$('.maskADS_park').hide();}</script>")
                    }
                }
            },
            errorCallback: function (res) { },
            showLoadingFun: function () { },
            hideLoadingFun: function () { }
        }, 1);
    },
    //加载需要的css
    appendStyle: function (cb) {
        var that = this;
        var style = document.createElement("style");
        style.innerHTML = ".maskADS_park {position: fixed; top: 0; left: 0; z-index: 99999;width: 100%; height: 100%;background: rgba(0,0,0,.5);text-align: center;}" +
            ".positionADS_park {position: absolute; top: 50%; left: 0;width: 100%;transform: translate(0%,-50%);-webkit-transform: translate(0%,-50%);}" +
            ".maskADS_park img {width:8rem;max-height: 10.08rem;}" +
            ".closeADS_park {margin-top: 0.6rem;font-size: 36px;}.closeADS_park:before {color: #ddd;}";
        document.body.appendChild(style);
        if ("onload" in style) {
            style.onload = cb.call(that);
        }
        else {
            style.onreadystatechange = function () {
                if (/loaded|complete/.test(style.readyState)) {
                    cb.call(that);
                }
            }
        }
    },
}
$(document).ready(function () {
    maskAD_park.check();
});

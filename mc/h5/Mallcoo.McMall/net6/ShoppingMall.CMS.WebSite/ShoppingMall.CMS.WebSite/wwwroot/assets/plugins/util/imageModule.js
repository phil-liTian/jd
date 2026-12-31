
var imageModule = function () {
    var mpUrl = Menu.siteUrl_MP;
    //绑定class、w宽度、h高度、func回调方法
    var init = function (id,w,h,func) {
        $('#' + id).cropper({
            message: {
                'iframeUrl': mpUrl + 'a/publicpage/cropper'
            },
            settings: {
                'buttonClass': 'button-size',//自定义样式
            },
            option: {
                'uploadType': 'original',
                'fixed': true,
                'maxSize': 4,
                "fixedNumber": [w, h],
                "autoCropWidth": w,
                "autoCropHeight": h,
                'fixedBox': false,
                'canMoveBox': true,
                "canMove": false,
                'centerBox': true,
                "imgFolder":"mc",//电商默认 图片folder
            },
            callback: function (data) {
                if (data.resJSON && data.key == id) {
                    func(data.resJSON)
                }
                if (data.resJSON && data.key == "uploadInputRef") {
                    func(data.resJSON)
                }
                //func(data.resJSON)
            }
        })
    }
    return {
        init: init
    }
}();

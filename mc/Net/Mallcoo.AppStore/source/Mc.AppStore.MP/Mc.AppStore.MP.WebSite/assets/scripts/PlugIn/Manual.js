var Manual = function () {
    var xhEditor = function () {
        //初始化
        $('#ManualContent').xheditor({
            tools: 'skin1',
            width: "90%",
            height: "800px",
            loadCSS: "//res.mallcoo.net/libs/xheditor/1.1.14/xheditorResetSet.css",
            upImgUrl: "!//res.mallcoo.net/libs/xheditor/1.1.14/upload.html", upImgExt: "jpg,jpeg,gif,png",
        });
    }

    return {
        init: function () {
            xhEditor();
        },
 
    }
}();
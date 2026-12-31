var config = function () {
    var pageContent = $('#formInfo');
    var copyPageUrl = function () {
        var Url2 = document.getElementById("PageUrl");//获取文本框id

        Url2.select(); // 选择对象用户定义的代码区域

        document.execCommand("Copy"); //原生copy方法执行浏览器复制命令

        alert("活动地址复制成功"); //弹窗
    }
    return {
        init: function () {
         
        },
        copyPageUrl: copyPageUrl
    };
}();
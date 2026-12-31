
var message = {
    addMessage: function () {
        if ($("#content").val() == "") {
            alert("留言不能为空！");
            return;
        }
        if ($("#content").val().length > 200) {
            alert("留言内容不超过200字");
            return;
        }
        var postData = { mallid: $mid, Content:$("#content").val() };
    
        invokeAPI($SiteDomain_API + "CMManager/AddMessage", postData, {
            successCallback: function (res) {
                if (res.m == 1) {
                    lib.showTip("您的留言已通知到客户经理");
                    app.gotoPage($SiteDomain + $mid + "/CMManager/Index");

                } 
               
            },
            errorCallback: function (res) {
                if (res.m == 2) {
                    lib.showTip("您的留言评率太快了,请两小时后再试");
                }
            },
            showLoadingFun: function () {
                lib.showLoading("加载中");
            },
            hideLoadingFun: function () {
                lib.hideLoading();
            }
        }, 1);
    },
    getDetail: function () { },
}
$(function () {
    $('#save').click(function (e) {
        message.addMessage();
    })

})

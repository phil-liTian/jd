
var loading = false; //加载状态
var pageIndex = 1;
var MessageList = {
    getList: function (isAppend=false) {
        var Data = {
            mallID: Tools.GetParam("mallID"),
            pageIndex: pageIndex,
            pageSize:10
        };
        loading = true;
        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/Message/GetCMMessageList",
            success: function (res) {
                if (res.m == 1) {
                    var html = messageListTemp(res.result);
                    if (isAppend) {
                        $('#MessageList').append(html);
                        
                    } else {
                        $('#MessageList').html(html);
                    }

                    if (res.result.length > 0 && res.result.length < 10) {
                        var allData = "<p style='margin-top:10px; text-align:center'>以上为全部</p>"
                        $('#MessageList').append(allData);
                    } else if (res.result.length == 0 && pageIndex == 1) {
                        var noData = "<p style='margin-top:20px; text-align:center'>暂无数据</p>"
                        $('#MessageList').append(noData);
                    }
                    
                    loading = false;
                    pageIndex += 1;

                }
                
            },
            error: function (res) {

            }
        });

    },

    readMessage: function (id, isRead) {
        if (isRead=="true") {//已读的不做处理
            return;
        }
        var Data = {
            mallID: Tools.GetParam("mallID"),
            id: id
        };
        loading = true;
        $.ajax({
            type: "POST",
            data: Data,
            url: "/CM/Message/readMessage",
            success: function (res) {
                if (res.m == 1) {
                    window.location.reload();
                }

            },
            error: function (res) {

            }
        });

    },
    

}
// 继续加载
function loadonnew() {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0;

    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading) {
        MessageList.getList(true);
    }
}
window.addEventListener('scroll', loadonnew, false);

$(function () {
    MessageList.getList(false);
    
})

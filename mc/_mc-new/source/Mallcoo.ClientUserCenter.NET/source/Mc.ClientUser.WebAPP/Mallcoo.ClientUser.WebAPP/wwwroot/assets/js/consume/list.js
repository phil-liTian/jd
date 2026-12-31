;
// 初次加载
var pageIndex = 1, pageSize = 15;
var over = false; //所有数据
var loading = false; //加载状态
app.onReady(function () {
    consume.list(false);
});


// 继续加载
function loadonnew() {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.body.scrollTop || document.documentElement.scrollTop;

    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !loading) {
        consume.list(true);
    }
}
window.addEventListener('scroll', loadonnew, false);

var consume = {
    // 填充数据 isAppend：是否是继续加载
    list: function (isAppend) {
        if (over) {
            return false;
        }
        // 加载中
        loading = true;
        var requestData = { MallID: $mid, PageIndex: pageIndex, PageSize: pageSize };
        invokeAPI($SiteDomain_API + "Consume/GetList", requestData, {
            successCallback: function (res) {
                var result = res.d, list = result.consumeHistoryList, listSize = list.length;
                if (pageIndex != 1) {
                    // 最后一页
                    if (result != null && listSize < pageSize) {
                        over = true;
                        if ($('#thelist .nodata').length == 0) {
                            $('#loadmsg').html('以上为全部');
                        }
                        if (listSize == 0) {
                            return;
                        }
                    }
                    else {
                        $('#loadmsg').html('<span>正在加载中...</span>');
                    }
                }
                pageIndex += 1;

                if (res.m == 1) {
                    var str = '';
                    if (listSize > 0) {
                        var tempList = doT.template($('#tempList').html());
                        str = tempList(list);
                    }
                    else {
                        str = '<div class="nodata">暂无数据</div>';
                    }
                    if (isAppend) {
                        $('#thelist').append(str);
                    }
                    else {
                        $('#thelist').html(str);
                    }
                    // 加载结束
                    loading = false;
                }
            },
            showLoadingFun: function () {
                $('#loadmsg').html('<span>正在加载中...</span>');
            },
            hideLoadingFun: function () {
                $('#loadmsg').html('');
            }
        });
    }
}
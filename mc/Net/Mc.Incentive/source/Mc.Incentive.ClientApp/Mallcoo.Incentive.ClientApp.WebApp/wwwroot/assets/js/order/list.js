//满赠订单列表页JS

var list = {
    pageSize: 50,    //每页展示条数
    pageIndex: 1,    //当前页码
    loading: false,   //当前是否正在加载数据
    getList: function (pIndex) {
        if (list.over) {
            return;
        }
        list.loading = true;
        var postData = {
            MallID: $mid,
            PageSize: list.pageSize,
            PageIndex: pIndex
        };
        invokeAPI($SiteDomain_API + "order/GetOrderList", postData, {
            successCallback: function (res) {
                if (res.d == null || res.d.length < list.pageSize) {
                    list.over = true;
                    if ((res.d == null || res.d.length == 0) && list.pageIndex == 1) {
                        $('#loadmsg').html('暂无数据');
                    }
                    else {
                        $('#loadmsg').html('以上为全部');
                    }
                }
                var tempIndexList = doT.template($('#orderList').html());
                var html = tempIndexList(res.d);
                $("#div_List").append(html);

                list.pageIndex += 1;
                list.loading = false;
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    initData: function () {     //初始化所有获取数据的操作
        list.getList(1);
    },
    initEvent: function () {    //初始化所有绑定事件的操作

    }
}

var loadNew = function () {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.documentElement.scrollTop || document.body.scrollTop;
    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !list.loading) {
        list.getList(list.pageIndex);
    }
}
// 继续加载
window.addEventListener('scroll', loadNew, false);
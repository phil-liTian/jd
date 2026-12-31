var index = {
    pageSize: 10,    //每页展示条数
    pageIndex: 1,     //当前页码
    over: false,    //所有数据是否已加载完成（true：已加载完成）
    loading:false,  //加载状态（ture：加载开始，false：加载结束）
    getList: function (pindex) {
        if (index.over) {
            return;
        }
        index.loading = true;
        var postData = {
            MallID:$mid,
            PageSize: index.pageSize,
            PageIndex: pindex,
            IncentiveType: 0 //所有数据
        };
        invokeAPI($SiteDomain_API + "IncentiveInfo/GetList", postData, {
            successCallback: function (res) {
                if (res.d == null || res.d.length < index.pageSize) {
                    index.over = true;
                    if ((res.d == null || res.d.length == 0) && index.pageIndex == 1) {
                        $('#loadmsg').html('暂无数据');
                    }
                    else {
                        $('#loadmsg').html('以上为全部');
                    }
                }
                var tempIndexList = doT.template($('#IndexList').html());
                var html = tempIndexList(res.d);
                $("#div_List").append(html);

                index.pageIndex += 1;
                index.loading = false;
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    initData: function () { //初始化所有获取数据的js
        index.getList(1);
    },
    initEvent: function () { //初始化所有绑定事件的js

    }
}

var loadNew = function () {
    var h = document.documentElement.clientHeight;
    var h1 = document.documentElement.scrollHeight;
    var h2 = document.documentElement.scrollTop || document.body.scrollTop;
    // 离底部100px && 非加载中状态
    if (h2 >= h1 - h - 400 && !index.loading) {
        index.getList(index.pageIndex);
    }
}
// 继续加载
window.addEventListener('scroll', loadNew, false);
var mall = {
    //商场列表
    list: function () {
        var projectAppId = util.getQueryString('_appId');
        if (!util.isNullOrEmpty(projectAppId)) {
            mall.getListByProjectAppId(projectAppId)
        } else {
            mall.getListByMid();
        }
    },
    //根据mid获取list
    getListByMid: function () {
        var postData = { MallID: $mid };
        invokeAPI($sp_api_home + 'Mall/GetListByMallID', postData, {
            successCallback: function (res) {
                console.log(res)
                var str = '';
                if (res.d != null && res.d.MallList != null) {
                    var ml = res.d.MallList;
                    var temList = doT.template($('#tempList').html());
                    str = temList(ml);
                } else {
                    str = '<div class="nodata">暂无数据</div>';
                }
                $('#theList').html(str);
            }, errorCallback: function (res) {
                console.log(res);
            }
        });
    },
    //根据appid获取list
    getListByProjectAppId: function (appId) {
        var postData = { ProjectAPPID: appId };
        invokeAPI($sp_api_home + 'Mall/GetListByProjectAPPID', postData, {
            successCallback: function (res) {
                if (res.d != null && res.d.MallList != null) {
                    var ml = res.d.MallList;
                    var temList = doT.template($('#tempList').html());
                    str = temList(ml);
                } else {
                    str = '<div class="nodata">暂无数据</div>';
                }
                $('#theList').html(str);
            }
        });
    },
}
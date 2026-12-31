;
var tell = '';
var mall = {
    //商场简介
    introduction: function (mid) {
        var postData = {
            ID: mid
        };
        invokeAPI($sp_api_home + "Mall/Get?_type=3", postData, {
            successCallback: function (res) {
                console.log(res);
                if (res != null && res.d != null) {
                    var str = '<div class="cofco-item" data-id="' + res.d.ID + '">' + //data-href="' + $SiteDomain + ml[i].ID + '"
                        '<div class="cofco-name">' +
                        '<span class="en">' + res.d.ENName + '</span>' +
                        '<span class="ch"><em class="higli"></em>' + res.d.Name + '</span>' +
                        '</div>' +
                        '<div class="cofco-addr dis_box">' +
                        '<div class="cofco-addr-top"></div>' +
                        '<div class="pic"><img src="' + util.formatImgUrl(res.d.Photo, 200, 120) + '" alt="" width="100" height="60"></div>' +
                        '<p class="box_flex cofco-addr-des"><i class="Sicon-addr-3"></i>' + res.d.Address + '</p>' +
                        '</div></div>';
                    $('#theList').append(str)
                }
            }
        }, 1);
    },

    //商场列表
    list: function () {
        var projectAppId = util.getQueryString('_appId');
        var isSameAppId = util.getQueryString('_isSameAppId') || 0;
        if (!util.isNullOrEmpty(projectAppId)) {
            mall.getListByProjectAppId(projectAppId)
        } else {
            mall.getListByMid(isSameAppId);
        }
    },
    //根据mid获取list
    getListByMid: function (isSameAppId) {
        var postData = { MallID: $mid, IsSameAppId: isSameAppId };
        invokeAPI($sp_api_home + 'Mall/GetListByMallID', postData, {
            successCallback: function (res) {
                if (res.d != null && res.d.MallList != null) {
                    var str = '';
                    var ml = res.d.MallList;
                    if (ml.length > 0) {
                        for (var i = 0; i < ml.length; i++) {
                            if (ml[i]) {
                                str += '<div class="cofco-item" data-id="' + ml[i].ID + '">' + //data-href="' + $SiteDomain + ml[i].ID + '"
                                        '<div class="cofco-name">' +
                                            '<span class="en">' + ml[i].ENName + '</span>' +
                                            '<span class="ch"><em class="higli"></em>' + ml[i].Name + '</span>' +
                                        '</div>' +
                                        '<div class="cofco-addr dis_box">' +
                                            '<div class="cofco-addr-top"></div>' +
                                            '<div class="pic"><img src="' + util.formatImgUrl(ml[i].Photo, 200, 120) + '" alt="" width="100" height="60"></div>' +
                                            '<p class="box_flex cofco-addr-des"><i class="Sicon-addr-3"></i>' + ml[i].Address + '</p>' +
                                        '</div></div>';
                            }
                        }
                    }
                }
                $('#theList').html(str);
                mall.getMallList();
            }
        });
    },
    //根据appid获取list
    getListByProjectAppId: function (appId) {
        var postData = { ProjectAPPID: appId };
        invokeAPI($sp_api_home + 'Mall/GetListByProjectAPPID', postData, {
            successCallback: function (res) {
                if (res.d != null && res.d.MallList != null) {
                    var str = '';
                    var ml = res.d.MallList;
                    for (var i = 0; i < ml.length; i++) {
                        str += '<div class="cofco-item" data-id="' + ml[i].ID + '">' + //data-href="' + $SiteDomain + ml[i].ID + '"
                                '<div class="cofco-name">' +
                                    '<span class="en">' + ml[i].ENName + '</span>' +
                                    '<span class="ch"><em class="higli"></em>' + ml[i].Name + '</span>' +
                                '</div>' +
                                '<div class="cofco-addr dis_box">' +
                                    '<div class="cofco-addr-top"></div>' +
                                    '<div class="pic"><img src="' + util.formatImgUrl(ml[i].Photo, 200, 120) + '" alt="" width="100" height="60"></div>' +
                                    '<p class="box_flex cofco-addr-des"><i class="Sicon-addr-3"></i>' + ml[i].Address + '</p>' +
                                '</div></div>';
                    }
                    $('#theList').html(str);
                    mall.getMallList()
                }
            }
        });
    },
    //环球港定制增加商场列表
    getMallList: function () {
        var list = [11689, 11664, 11557, 11190]
        for (var i in list) {
            mall.introduction(list[i])
        }
    },
}

//商场列表跳转
$('#theList').bind('click', function (e) {
    var $tar = $(e.target), $item = $tar.closest('.cofco-item');
    var gotoMid = $item.data('id');
    if ($item.length) {
        if ($IsFromApp) {
            appNative.goBackHome(gotoMid);
        } else {
            app.gotoPage($SiteDomain_Home + gotoMid)
        }
    }
})

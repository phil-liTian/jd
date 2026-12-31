
var mc_Share = {
    getMall: function () {
        var _this = this;
        invokeAPI($sp_api_home + 'mall/get', { ID: $mid }, {
            successCallback: function (res) {
                if (res.d != null) {
                    var mallname = res.d.Name;
                    $mcShare.Title = '积分商城';
                    $mcShare.Content = mallname + '-积分商城';
                    $mcShare.Image = 'https://i1.mallcoo.cn/sp_mall/6452nd43-1435-4277-a5ff-e7d966d5444b_300x1_3_0_0.png';
                    if ($IsFromMp) {
                        mcWeiXinShare.wxShareMsg();
                    }
                }

            }, errorCallback: function () {

            }
        });
    }
}
mc_Share.getMall();
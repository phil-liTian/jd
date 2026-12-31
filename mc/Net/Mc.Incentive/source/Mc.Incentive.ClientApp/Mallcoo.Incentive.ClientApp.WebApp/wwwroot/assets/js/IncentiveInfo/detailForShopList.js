//满赠基础规则用户额外参与机会相关配置信息Model
var extraChanceInfo = {}

var detailForShopList = {
    pageSize: 10,       //每页展示条数
    pageIndex: 1,       //当前页码
    over: false,        //数据是否已加载完（true：已加载完）
    loading: false,     //当前是否正在加载数据（true：正在加载数据）
    meetModel: null,    //消费聚合信息存储
    getBaseInfo: function () {  //满赠活动基本信息
        var postData = {
            IBRID: ibrID,
            MallID: $mid
        };
        invokeAPI($SiteDomain_API + "IncentiveInfo/GetIncentiveBaseInfoByID", postData, {
            successCallback: function (res) {
                res.d.MallID = $mid;
                var tempBaseInfoShop = doT.template($('#baseInfo_groupShop').html());
                var htmlShop = tempBaseInfoShop(res.d);
                $("#div_baseInfo_shop").html(htmlShop);
            }
        });
    },
    mallShowEvent: function () {
        //活动规则的 展开/收起 动画
        $(document).tapDelegate(".presentin .div_mall", function () {
            $(this).next("div").toggle();
            $(this).toggleClass("rotate");
        });
    },
    initData: function () { //初始化数据
        detailForShopList.getBaseInfo();
    },
    initEvent: function () { //初始化事件绑定
        detailForShopList.mallShowEvent();
    }
}
var _userReceiveList;
var loading = false; //加载状态
var list = {
    //正常页数
    pageIndex: 1,
    //数量
    pageSize: 10,
    //是否结束加载数据
    isOver: false,
    //初始化
    init: function () {
        // 继续加载
        window.addEventListener('scroll', loadonnew, false);
        function loadonnew() {
            var h = document.documentElement.clientHeight;
            var h1 = document.documentElement.scrollHeight;
            var h2 = document.body.scrollTop || document.documentElement.scrollTop;
            // 离底部100px && 非加载中状态
            if (h2 >= h1 - h - 400 && !list.loading) {
                list.LoadData();
            }
        }
        list.LoadData();
    },
    //加载数据
    LoadData: function () {
        //加载完
        if (list.isOver) {
            return;
        }
        list.loading = true;
        var postData = {
            MallID: $mid,
            PromotionID: null,
            PageIndex: list.pageIndex,
            PageSize: list.pageSize
        };
        var url = $SiteDomain_Promotion_API + "Promotion/GetUserReveiveRecordList";
        invokeAPI(url, postData, {
            successCallback: function (res) {
                list.pageIndex += 1;
                if (res != null && res.d != null) {
                    _userReceiveList = res.d.UserReceiveList;
                    if (_userReceiveList.length == 0 || _userReceiveList.length == 0) {
                        if (list.pageIndex == 1) {
                            $("#promotionCouponRecordList").html("<div class=\"loadnew\">暂无记录</div>");
                        }
                        return;
                    }
                    var tempOC = doT.template($('#displayStyleTemp').html());
                    var html = tempOC(_userReceiveList);
                    $("#promotionCouponRecordList").append(html);
                    if (_userReceiveList.length < list.pageSize) {
                        $("#promotionCouponRecordList").append("<div class=\"loadnew\">以上为全部</div>");
                        list.isOver = true;  //加载已结束
                    }
                    list.loading = false;
                }
            }
        });
    },
}

$('#btnViewCoupon').bind('click', function (e) {
    app.gotoPage($SiteDomain_MyCoupon_WebSite);
})
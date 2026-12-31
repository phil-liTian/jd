;
var myscroll0 = null;
var myscroll1 = null;
var myscroll2 = null;
var myscroll3 = null;
$st_isLazy = true;//是否延迟调用埋点方法
var $st_type = 'activity';

var list = {
    //页数
    pageIndex: 0,
    //数量
    pageSize: 10,
    //是否结束加载数据（正常）
    isOver: false,
    //初始化
    init: function () {
        //埋点方法
        statistics.doTrackPv();
        list.LoadMyActivityList(false);
        // 继续加载
        window.addEventListener('scroll', loadonnew, false);
        function loadonnew() {
            var h = document.documentElement.clientHeight;
            var h1 = document.documentElement.scrollHeight;
            var h2 = document.body.scrollTop || document.documentElement.scrollTop;
            // 离底部100px && 非加载中状态
            if (h2 >= h1 - h - 400) {
                list.LoadMyActivityList(true);
            }
        }

        $("#h_HeadTitle").text("我的活动");
    },
    //加载优惠或活动集合 isPage 是否为分页加载
    LoadMyActivityList: function (isPage) {
        if (list.isOver) {
            return;
        }
        list.isOver = true;
        list.pageIndex++;

        var postData = {};
        postData.MallID = $mid;
        postData.PageIndex = list.pageIndex;
        postData.PageSize = list.pageSize;

        invokeAPI($SiteDomain_Promotion_API + "Promotion/MyPromotionList", postData, {
            successCallback: function (res) {
                var proList = res.d;
                if (!proList || proList.length == 0) {
                    $('#loadmsg').html('暂无数据');
                }
                var tempOC = doT.template($('#displayStyleTemp').html());
                var html = tempOC(res.d)
                if (isPage) {
                    $("#div_displayStyle").append(html);
                } else {
                    $("#div_displayStyle").html(html);
                }
                if (proList && proList.length > 0) {
                    if (proList.length >= list.pageSize) {
                        list.isOver = false;
                    }
                }
            },
            showLoadingFun: function () { $('#loadmsg').html('<span>正在加载中...</span>'); },
            hideLoadingFun: function () { $('#loadmsg').html(''); }
        });
    },
    //取得状态名称
    GetStatusName: function (status) {
        switch (status) {
            case 1:
                return "进行中";
            case 2:
                return "即将开始";
            case 3:
                return "已结束";
        }
    },
    //取得状态名称
    GetAuditStatusName: function (status) {
        switch (status) {
            case 1:
                return "待审核";
            case 2:
                return "报名成功";
            case 3:
                return "报名失败";
        }
    },
    GetStatusFlag: function (status) {
        if (status == 1) {
            return 'flag2';
        } else if (status == 2) {
            return 'flag1';
        } else if (status == 3) {
            return 'flag3';
        }
    },
    GetAuditStatusFlag: function(status){
        switch (status) {
            case 1:
                return "cor-85";
            case 2:
                return "cor-8e";
            case 3:
                return "f_tipcolor";
        }
    },
    //跳转页面
    Jump: function (id, version) {
        if (version == 2) {
            return $SiteDomain + $mid + '/activity/detailV2?id=' + id;
        } else {
            return $SiteDomain + $mid + '/activity/detail?id=' + id;
        }
       
    },
};
// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');


Page(master.build({

    /**
     * 页面的初始数据
     */
    data: {
        jifen: getApp().globalData.jifen,
        navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
        giftAPIDomain: api.ApiRootUrl_Gift, // api域名
        windowHeight: '',
        recordHref: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/record`,//兑换记录的链接
        showScore: true,
        scoreUseableImg: 'https://i1.mallcoo.cn/sp_mall/77p816fd-3149-4faf-abf5-c2749ed1d6a2.png',
        userInfo: {},
        typeList: [],
        scoreList: [],
        giftList: [],
        imgUrl: '',
        typeId: '',
        bonusTypeDesc: '',
        canExchange: false,
        scoreSort: '', //0 升序，1 降序
        pageIndex: 1,
        pageSize: 10,
        loadText: '', //加载提醒文案
        loading: false, //加载状态   true表示加载中
        over: false, //是否加载完成  true表示加载全部
        isNodata: false, //是否无数据
        minBouns: '',
        maxBouns: '',
        shareData: {}
    },
    scoreUseableTap: function () {
        let showScore = this.data.showScore
        this.setData({
            showScore: !showScore,
            scoreUseableImg: showScore ? 'https://i1.mallcoo.cn/sp_mall/7ape1f99-ce82-4d58-8ac6-adc425439c41.png' : 'https://i1.mallcoo.cn/sp_mall/77p816fd-3149-4faf-abf5-c2749ed1d6a2.png'
        })
    },
    getShareContent: function () {
        let _this = this;
        let postData = {
          MallID: getApp().globalData.mallId
        };
        //获取推荐图
        common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetShareContent', postData, {
          successCallback: function (res) {
            let result = res.d;
            if (result.Photo) {
              result.Photo = common.formatImgUrl(result.Photo, 500, 400, 1, 80, 'jpg')
            }
            _this.setData({
              shareData: result
            })
          },
          errorCallback: function (res) { }
        });
      },
    // 查询会员信息
    getMallCard: function () {
        let _this = this
        let postData = {
            MallID: getApp().globalData.mallId,
        }
        // 获取分类
        common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, postData, {
            successCallback: function (res) {
                let userInfo = res.d
                _this.setData({
                    userInfo,
                })
            },
            errorCallback: function (res) {

            },
        })
    },
    //获取礼品类型类别
    basicInit: function () {
        let _this = this
        let postData = {
            mid: getApp().globalData.mallId,
        }
        // 获取分类
        common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/GetGiftCategoryList`, postData, {
            successCallback: function (res) {
                let result = res.d
                let typeList = []
                typeList = result.map((m, i) => ({
                    TypeDesc: m.n,
                    TypeId: m.ID,
                    TypeImg: i == 0 ? 'https://i1.mallcoo.cn/sp_mall/79z899d4-5fdb-4f42-85da-19903c9ee6df.png' : common.formatImgUrl(m.p, 52, 52, 0, 80, '_raw'),
                    select: i == 0 ? true : false,
                }))
                _this.setData({
                    typeList
                })
            },
            errorCallback: function (res) { },
        })
    },

    typeListTap: function (e) {
        let id = e.currentTarget.dataset.id
        let isNeedRefresh = this.data.typeId != id
        if (isNeedRefresh) {
            let typeList = this.data.typeList
            typeList.forEach(element => {
                element.select = id == element.TypeId
            })
            this.setData({
                typeList,
                typeId: id == '-1' ? '' : id
            })
            this.getData(true)
        }
    },
    getPointSegment() {
        let that = this
        let postData = {
            mallid: getApp().globalData.mallId,
            configNo: 'gift_point_segment',
        }
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/CustomPage/getModulsByName', postData, {
            successCallback: function (res) {
                let scoreList = []
                if (res.d.bizCode == 1) {
                    let segment = res.d.data.find(f => f.moduleId == 'segment').elementList
                    scoreList = segment.map(m => ({
                        BonusTypeDesc: m.name,
                        BonusTypeImg: common.formatImgUrl(m.property.img.value, 52, 52, 1, 100, '_raw'),
                        minBouns: m.property.min.value,
                        maxBouns: m.property.max.value,
                        select: false
                    }))

                }
                scoreList.unshift({
                    BonusTypeDesc: '全部',
                    BonusTypeImg: 'https://i1.mallcoo.cn/sp_mall/79z899d4-5fdb-4f42-85da-19903c9ee6df.png',
                    minBouns: '',
                    maxBouns: '',
                    select: true
                })
                that.setData({
                    scoreList
                })
            },
            errorCallback: function (res) { }
        })
    },
    scoreListTap: function (e) {
        let bonusTypeDesc = e.currentTarget.dataset.iconname
        let isNeedRefresh = this.data.bonusTypeDesc != bonusTypeDesc
        let minBouns = ''
        let maxBouns = ''
        if (isNeedRefresh) {
            let scoreList = this.data.scoreList
            scoreList.forEach(element => {
                element.select = bonusTypeDesc == element.BonusTypeDesc
                if (bonusTypeDesc == element.BonusTypeDesc) {
                    minBouns = element.minBouns
                    maxBouns = element.maxBouns
                }
            })
            this.setData({
                scoreList,
                bonusTypeDesc,
                minBouns,
                maxBouns
            })
            this.getData(true)
        }
    },

    canExchangeTap: function () {
        let canExchange = this.data.canExchange
        this.setData({
            canExchange: !canExchange
        })
        this.getData(true)
    },
    scoreSortTap: function () {
        let scoreSort = this.data.scoreSort
        scoreSort = scoreSort != '' ? scoreSort == '0' ? '1' : '' : '0'
        this.setData({
            scoreSort
        })
        this.getData(true)
    },

    getData: function (first) {
        let _this = this;
        if (_this.data.loading) { //加载中
            return;
        }
        if (first) //如果重新加载则初始化pageIndex=1；items=[]
        {
            _this.setData({
                pageIndex: 1,
                giftList: [],
                over: false,
                isNodata: false,
            })
        }
        if (_this.data.over) { //加载完成
            return;
        }

        let postData = {
            mid: getApp().globalData.mallId,
            pi: _this.data.pageIndex,
            ps: _this.data.pageSize,
            cid: _this.data.typeId,
            ce: _this.data.canExchange ? 1 : '',
            bs: _this.data.scoreSort,
            MinBonus: _this.data.minBouns,
            MaxBonus: _this.data.maxBouns,
        };
        // 加载中
        this.setData({
            loading: true,
            loadText: '正在加载中...'
        })
        wx.showLoading({
            title: '加载中',
            mask: true
        })
        common.invokeAPI(`${this.data.giftAPIDomain}giftmanager/GetGiftInfoList`, postData, {
            successCallback: function (res) {
                wx.hideLoading()
                let result = res.d
                let giftList = _this.data.giftList
                _this.data.isNodata = false
                if (result == null || result.length == 0) { //没有数据的时候
                    if (_this.data.pageIndex == 1) {
                        _this.data.loadText = ""
                        _this.data.isNodata = true
                    } else {
                        _this.data.loadText = "以上为全部"
                    }
                    _this.data.over = true
                } else {
                    result.forEach(ele => {
                        ele.integral = ele.IsVipPrice ? ele.DiscountBonus : ele.b;
                        ele.payMoney = ele.IsVipPrice ? ele.DiscountPayMoney : ele.PayMoney
                        ele.LogUrl = ele.iht ? common.formatImgUrl(ele.tn, 328, 320, 1) : common.formatImgUrl(ele.p, 328, 320, 1)
                        ele.isSoldOut = ele.sc <= 0 || (ele.LimitStockType != 0 && ele.LimitStockCount <= 0)
                        ele.href = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/detail?gid=${ele.id}`
                    })
                    giftList = giftList.concat(result)
                    _this.data.loadText = ""
                    if (result.length < _this.data.pageSize) {
                        _this.data.loadText = "以上为全部";
                        _this.data.over = true
                    }
                }
                _this.setData({
                    pageIndex: _this.data.pageIndex + 1,
                    over: _this.data.over,
                    loadText: _this.data.loadText,
                    loading: false,
                    isNodata: _this.data.isNodata,
                    giftList
                })
            },
            errorCallback: function (res) {
                wx.hideLoading();
                _this.setData({
                    loading: false,
                    loadText: "",
                })
                wx.showToast({
                    title: typeof (res.e) == 'undefined' ? "访问异常,请重试" : res.e,
                    icon: 'none',
                    duration: 2000
                })
            }
        });
    },

    /**
  * 加载更多
  */
    loadMore: function () {
        this.getData(false)
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
        //获取页面高度用于scroll分页加载
        let that = this
        wx.getSystemInfo({
            success: function (res) {
                that.setData({
                    windowHeight: res.windowHeight - that.data.navigationBarHeight
                })
            },
        })
        this.getMallCard()
        this.basicInit()
        this.getPointSegment()
        this.getData(true)
        this.getShareContent()
    },


    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {

    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {

    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {

    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
        let shareUrl = this.shareUrl;
        let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : getApp().globalData.jifen + "商城"
        let photo = this.data.shareData && this.data.shareData.Photo ? this.data.shareData.Photo : ''
        return {
        title: title,
        path: shareUrl,
        imageUrl: photo,
        }
    },
    onShareTimeline: function () {
        let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : getApp().globalData.jifen + "商城"
        return {
            title: title,
        }
    },
}))
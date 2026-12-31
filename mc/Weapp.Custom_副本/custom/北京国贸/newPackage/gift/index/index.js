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
        windowHeight: '',
        recordHref: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/bjgm/gift/order/list`,//兑换记录的链接
        showScore: true,
        scoreUseableImg: 'https://i1.mallcoo.cn/sp_mall/77p816fd-3149-4faf-abf5-c2749ed1d6a2.png',
        userInfo: {},
        typeList: [],
        scoreList: [],
        yetaiList: [],
        giftList: [],
        imgUrl: '',
        typeId: '',
        bonusTypeId: '',
        catalogTypeId: '',
        canExchange: false,
        scoreSort: 0, //0 默认，1升序，2，降序
        pageIndex: 1,
        pageSize: 10,
        loadText: '', //加载提醒文案
        loading: false, //加载状态   true表示加载中
        over: false, //是否加载完成  true表示加载全部
        isNodata: false, //是否无数据
    },
    scoreUseableTap: function () {
        let showScore = this.data.showScore
        this.setData({
            showScore: !showScore,
            scoreUseableImg: showScore ? 'https://i1.mallcoo.cn/sp_mall/7ape1f99-ce82-4d58-8ac6-adc425439c41.png' : 'https://i1.mallcoo.cn/sp_mall/77p816fd-3149-4faf-abf5-c2749ed1d6a2.png'
        })
    },
    //查询会员信息
    getMemberByCardNo: function () {
        let _this = this;
        let postData = {
            MallID: getApp().globalData.mallId,
        };
        //获取分类
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/GetMemberByCardNo2', postData, {
            successCallback: function (res) {
                _this.setData({
                    userInfo: res.d.data,
                })
            },
            errorCallback: function (res) { }
        })
    },

    //获取礼品类型类别
    getTicketType: function () {
        let _this = this;
        let postData = {
            MallID: getApp().globalData.mallId,
        };
        //获取分类
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/NEW_GetTicketType', postData, {
            successCallback: function (res) {
                let typeList = []
                if (res.d.bizCode == 1) {
                    typeList = res.d.data.map(m => ({
                        TypeDesc: m.TypeDesc,
                        TypeId: m.TypeId,
                        TypeImg: _this.data.imgUrl + m.TypeImg,
                        select: false
                    }))
                }
                typeList.unshift({
                    TypeDesc: '全部',
                    TypeId: '-1',
                    TypeImg: 'https://i1.mallcoo.cn/sp_mall/70p81723-fb48-46ce-93dd-f80037c4dc04.png',
                    select: true
                })
                _this.setData({
                    typeList
                })
            },
            errorCallback: function (res) { }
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
    //获取礼品积分类型类别
    getTicketBonusType: function () {
        let _this = this;
        let postData = {
            MallID: getApp().globalData.mallId,
        };
        //获取分类
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/NEW_GetTicketBonusType', postData, {
            successCallback: function (res) {
                let scoreList = []
                if (res.d.bizCode == 1) {
                    scoreList = res.d.data.map(m => ({
                        BonusTypeId: m.BonusTypeId,
                        BonusTypeDesc: m.BonusTypeDesc,
                        BonusTypeImg: _this.data.imgUrl + m.BonusTypeImg,
                        select: false
                    }))
                }
                scoreList.unshift({
                    BonusTypeDesc: '全部',
                    BonusTypeId: '-1',
                    BonusTypeImg: 'https://i1.mallcoo.cn/sp_mall/70p81723-fb48-46ce-93dd-f80037c4dc04.png',
                    select: true
                })
                _this.setData({
                    scoreList
                })
            },
            errorCallback: function (res) { }
        })
    },
    scoreListTap: function (e) {
        let id = e.currentTarget.dataset.id
        let isNeedRefresh = this.data.bonusTypeId != id
        if (isNeedRefresh) {
            let scoreList = this.data.scoreList
            scoreList.forEach(element => {
                element.select = id == element.BonusTypeId
            })
            this.setData({
                scoreList,
                bonusTypeId: id == '-1' ? '' : id
            })
            this.getData(true)
        }
    },
    //获取礼品业态分类列表
    getTicketCatalogType: function () {
        let _this = this;
        let postData = {
            MallID: getApp().globalData.mallId,
        };
        //获取分类
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/NEW_GetTicketCatalogType', postData, {
            successCallback: function (res) {
                let yetaiList = []
                if (res.d.bizCode == 1) {
                    yetaiList = res.d.data
                }
                yetaiList.unshift({
                    TypeDesc: '全部礼品',
                    TypeId: '-1',
                    select: true
                })
                _this.setData({
                    yetaiList
                })
            },
            errorCallback: function (res) { }
        })
    },
    yetaiListTap: function (e) {
        let id = e.currentTarget.dataset.id
        let isNeedRefresh = this.data.catalogTypeId != id
        if (isNeedRefresh) {
            let yetaiList = this.data.yetaiList
            yetaiList.forEach(element => {
                element.select = id == element.TypeId
            })
            this.setData({
                yetaiList,
                catalogTypeId: id == '-1' ? '' : id
            })
            this.getData(true)
        }
    },

    //获取图片地址前缀
    getImgUrl: function () {
        let _this = this;
        let postData = {
            MallID: getApp().globalData.mallId,
            ConfigKey: 'BJGM_Img_Url'
        };
        //获取分类
        common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
            successCallback: function (res) {
                _this.setData({
                    imgUrl: res.d.ConfigValue
                })
                _this.getTicketType()
                _this.getTicketBonusType()
                _this.getData(true)
            },
            errorCallback: function (res) { }
        })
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
        scoreSort = scoreSort != 0 ? scoreSort == 1 ? 2 : 0 : 1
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
            MallID: getApp().globalData.mallId,
            PageIndex: _this.data.pageIndex,
            PageSize: _this.data.pageSize,
            TypeId: _this.data.typeId,
            BonusTypeId: _this.data.bonusTypeId,
            canExchange: _this.data.canExchange ? 1 : '',
            BonusSort: _this.data.scoreSort == 0 ? '' : _this.data.scoreSort,
            CatalogTypeId: _this.data.catalogTypeId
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
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/NEW_GetTicketList', postData, {
            successCallback: function (res) {
                wx.hideLoading()
                let result = res.d.data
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
                        ele.LogUrl = _this.data.imgUrl + ele.LogUrl
                        ele.href = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/bjgm/gift/detail?id=${ele.AtivityId}`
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

    gotoFavor: function () {
        common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/bjgm/gift/collection`)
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
        this.getMemberByCardNo()
        this.getImgUrl()
        this.getTicketCatalogType()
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

}))
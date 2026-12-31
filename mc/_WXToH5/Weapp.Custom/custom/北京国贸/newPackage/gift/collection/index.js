// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");


Page(master.build({

    /**
     * 页面的初始数据
     */
    data: {
        jifen: getApp().globalData.jifen,
        navigationBarHeight: (getApp().globalData.statusBarHeight + 44 + 18),
        windowHeight: '',
        imgUrl: '',
        collectionList: [],
        isNodata: false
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
                _this.getData()
            },
            errorCallback: function (res) { }
        })
    },
    getData: function () {
        let _this = this
        let postData = {
            MallID: getApp().globalData.mallId,
        }
        wx.showLoading({
            title: '加载中',
            mask: true
        })
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/NEW_GetCollectedList', postData, {
            successCallback: function (res) {
                wx.hideLoading()
                let isNodata = true
                let collectionList = []
                if (res.d.bizCode == 1) {
                    let result = res.d.data
                    isNodata = result.length == 0
                    result.forEach(ele => {
                        ele.LogUrl = _this.data.imgUrl + ele.LogUrl
                    })
                    collectionList = result
                }
                _this.setData({
                    isNodata,
                    collectionList
                })
            },
            errorCallback: function (res) {
                wx.hideLoading();
                wx.showToast({
                    title: typeof (res.e) == 'undefined' ? "访问异常,请重试" : res.e,
                    icon: 'none',
                    duration: 2000
                })
            }
        });
    },
    colleTap: function (e) {
        let id = e.currentTarget.dataset.id
        let index = e.currentTarget.dataset.index
        let _this = this;
        let postData = {
            MallID: getApp().globalData.mallId,
            AtivityId: id,
            Type: 0
        }
        wx.showLoading({
            title: '处理中',
            mask: true
        })
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/NEW_GiftCollection', postData, {
            successCallback: function (res) {
                wx.hideLoading()
                if (res.d.bizCode == 1 && res.d.data) {
                    let collectionList = _this.data.collectionList
                    collectionList.splice(index, 1)
                    let isNodata = collectionList.length == 0
                    _this.setData({
                        collectionList,
                        isNodata
                    })
                }
            },
            errorCallback: function (res) {
                wx.hideLoading()
            }
        })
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
        this.getImgUrl()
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
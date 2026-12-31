// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');


Page(master.build({

    /**
     * 页面的初始数据
     */
    data: {
        id: '',
        jifen: getApp().globalData.jifen,
        navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
        userInfo: {},
        imgUrl: '',
        giftInfo: {},
        numbers: 1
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
                _this.getTicketDetail()
            },
            errorCallback: function (res) { }
        })
    },
    //获取礼品详情
    getTicketDetail: function () {
        let _this = this;
        let postData = {
            MallID: getApp().globalData.mallId,
            AtivityId: this.data.id
        }
        //获取分类
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/NEW_GetTicketDdetail', postData, {
            successCallback: function (res) {
                let giftInfo
                let picList = []
                if (res.d.bizCode == 1) {
                    giftInfo = res.d.data
                    giftInfo.showImg = _this.data.imgUrl + giftInfo.BannerUrl[0]
                }

                _this.setData({
                    giftInfo,
                })
            },
            errorCallback: function (res) { }
        })
    },
    callbackA: function (e) {
        let numbers = e.detail.count
        this.setData({
            numbers
        })
    },
    //兑换
    exchange: function () {
        if (this.data.userInfo.Bonus < this.data.giftInfo.Bouns * this.data.numbers) {
            common.showToast('积分不足，请重新选择数量')
            return
        }
        let _this = this;
        let postData = {
            MallID: getApp().globalData.mallId,
            ativityId: this.data.id,
            num: this.data.numbers,
        }
        wx.showLoading({
            title: '兑换中',
            mask: true
        })
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/NEW_BonusOfGift', postData, {
            successCallback: function (res) {
                wx.hideLoading()
                if (res.d.bizCode == 1 && res.d.data) {
                    common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/bjgm/gift/result?result=1`)
                    return
                }
                let msg = encodeURIComponent(res.d.msg)
                common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/bjgm/gift/result?result=0&msg=${msg}`)
            },
            errorCallback: function (res) {
                wx.showToast({
                    title: typeof (res.e) == 'undefined' ? "访问异常,请重试" : res.e,
                    icon: 'none',
                    duration: 2000
                })
                wx.hideLoading()
            }
        })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
        this.setData({
            id: options.id ? options.id : ''
        })
        this.getImgUrl()
        this.getMemberByCardNo()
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
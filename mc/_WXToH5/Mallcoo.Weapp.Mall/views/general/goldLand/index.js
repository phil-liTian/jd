// views/identity/index/index.js
const api = require('../../../utils/config/api.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const master = require('../../../utils/app/master.js')

Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        mallId: '',
        mallName: '',
        btnImg: '',
        redirectUrl: '',
        isGoldAuth: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: async function (options) {
        let redirectUrl = options.redirectUrl || encodeURIComponent(getApp().globalData.homePageUrl)
        let mallId = options.an
        let isGoldAuth = common.getCookie('_gold_auth_' + mallId)
        let token = common.getCookie(siteCommon.Cookie_TokenName)
        let btnImg = common.isLogin() && isGoldAuth && isGoldAuth == token ? 'https://i1.mallcoo.cn/sp_mall/75m25eda-3537-4f28-a24c-711f2653358a.png' : 'https://i1.mallcoo.cn/sp_mall/7dm64006-5247-48ab-ba86-fa6d4d712563.png'
        this.setData({
            redirectUrl,
            mallId,
            btnImg,
            isGoldAuth
        })
        this.getMallCardSetting()
        if (!common.isLogin()) {
            common.removeCookie('_gold_auth_' + this.data.mallId)
        }
        if (common.isLogin() && isGoldAuth && isGoldAuth == token) {
            common.goRoutePage(decodeURIComponent(redirectUrl))
        }
    },

    /**
     * 获取商场配置
     */
    getMallCardSetting: function () {
        var self = this;
        common.invokeAPI(api.LiteAppGetMall, { ID: this.data.mallId }, {
            successCallback: function (res) {
                self.setData({
                    mallName: !!res.d.Name ? res.d.Name : self.data.mallName,
                })
            },
            errorCallback: function () {
            },
        })
    },

    auth: function () {
        if (!common.isLogin()) {
            let url = `${getApp().globalData.domain}a/general/${getApp().globalData.mallId}/goldland/index?ss=6&an=${this.data.mallId}&redirectUrl=${this.data.redirectUrl}`
            common.goAuthPage(url)
            return
        }
        if (this.data.isGoldAuth == common.getCookie(siteCommon.Cookie_TokenName)) {
            common.goRoutePage(decodeURIComponent(this.data.redirectUrl))
            return
        }
        let that = this
        let data = {
            dataSource: '11',
            mallId: getApp().globalData.mallId,
            targetMallId: this.data.mallId
        }
        this.setData({
            btnImg: 'https://i1.mallcoo.cn/sp_mall/7am45d4f-7e91-444a-9bc4-287c242eaae0.png',
        })
        common.invokeAPI(getApp().globalData.domain + 'api/smartvend/userBind/getBindInfo', data, {
            successCallback(res) {
                if (res.m == 1 && res.d && res.d.data) {
                    common.setCookie('_gold_auth_' + that.data.mallId, common.getCookie(siteCommon.Cookie_TokenName))
                    that.setData({
                        btnImg: 'https://i1.mallcoo.cn/sp_mall/75m25eda-3537-4f28-a24c-711f2653358a.png',
                        isGoldAuth: common.getCookie(siteCommon.Cookie_TokenName),
                    })
                } else {
                    wx.showToast({
                        title: res.d.msg
                    })
                }

            },
            errorCallback(res) {
            }
        })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: async function () {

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
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
}))

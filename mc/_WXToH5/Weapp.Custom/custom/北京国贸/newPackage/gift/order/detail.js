// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");


Page(master.build({

    /**
     * 页面的初始数据
     */
    data: {
        navigationBarHeight: (getApp().globalData.statusBarHeight + 44 + 18),
        orderInfo: {},
        id: '',
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
        this.setData({
            id: options.id
        })
        this.getData()
    },
    getData: function () {
        let _this = this

        let postData = {
            MallID: getApp().globalData.mallId,
            SerialId: _this.data.id,
            pageIndex: 1,
            pageSize: 10,
        };
        // 加载中
        wx.showLoading({
            title: '加载中',
            mask: true
        })
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/GM_GetTicketList', postData, {
            successCallback: function (res) {
                wx.hideLoading()
                if (res.d.bizCode == 1) {
                    let orderInfo = res.d.data.TicketList[0]
                    switch (orderInfo.TicketType) {
                        case '0':
                            orderInfo.ticketTypeStr = '优惠券'
                            break
                        case '2':
                            orderInfo.ticketTypeStr = '礼品券'
                            break
                        case '5':
                            orderInfo.ticketTypeStr = '礼金券'
                            break
                        case '6':
                            orderInfo.ticketTypeStr = '停车券'
                            break
                    }
                    orderInfo.qrImg = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateColorQrCode?code=${orderInfo.SerialId}&w=308&h=308&foreColor=%230e0d0d&backColor=%23dad1c4`
                    if (orderInfo.Instructions) {
                        orderInfo.Instructions = common.htmlDeCode(orderInfo.Instructions)
                    }
                    if (orderInfo.Range) {
                        orderInfo.Range = common.htmlDeCode(orderInfo.Range)
                    }
                    _this.setData({
                        orderInfo
                    })
                }




            },
            errorCallback: function (res) {
                wx.hideLoading()
                wx.showToast({
                    title: typeof (res.e) == 'undefined' ? "访问异常,请重试" : res.e,
                    icon: 'none',
                    duration: 2000
                })
            }
        });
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
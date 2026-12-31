// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");


Page(master.build({

    /**
     * 页面的初始数据
     */
    data: {
        navigationBarHeight: (getApp().globalData.statusBarHeight + 44 + 18),
        windowHeight: '',
        orderList: [],
        ticketState: '',
        pageIndex: 1,
        pageSize: 10,
        loadText: '', //加载提醒文案
        loading: false, //加载状态   true表示加载中
        over: false, //是否加载完成  true表示加载全部
        isNodata: false, //是否无数据
        navBarData: [{
            ticketState: '',
            title: '全部',
            selected: true,
        },
        {
            ticketState: '1',
            title: '已兑换',
            selected: false,
        },
        {
            ticketState: '4',
            title: '已使用',
            selected: false,
        },
        {
            ticketState: '2',
            title: '已过期',
            selected: false,
        },],
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
        let that = this
        wx.getSystemInfo({
            success: function (res) {
                that.setData({
                    windowHeight: res.windowHeight - that.data.navigationBarHeight
                })
            },
        })
        this.getData()
    },
    tabTap: function (e) {
        let ticketState = e.currentTarget.dataset.state
        let navBarData = this.data.navBarData
        navBarData.forEach(ele => {
            ele.selected = ticketState == ele.ticketState
        })
        this.setData({
            pageIndex: 1,
            loadText: '',
            loading: false,
            over: false,
            isNodata: false,
            orderList: [],
            navBarData,
            ticketState,
        })
        this.getData()
    },
    getData: function () {
        let _this = this;
        if (_this.data.loading || _this.data.over) { //加载中
            return;
        }

        let postData = {
            MallID: getApp().globalData.mallId,
            pageIndex: _this.data.pageIndex,
            pageSize: _this.data.pageSize,
            ticketState: _this.data.ticketState,
            action: 'FF'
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
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/BJGM/GM_GetTicketList', postData, {
            successCallback: function (res) {
                wx.hideLoading()
                let result = res.d.data.TicketList
                let orderList = _this.data.orderList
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
                        ele.href = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/bjgm/gift/order/detail?id=${ele.SerialId}`
                        switch (ele.TicketType) {
                            case '0':
                                ele.ticketTypeStr = '优惠券'
                                break
                            case '2':
                                ele.ticketTypeStr = '礼品券'
                                break
                            case '5':
                                ele.ticketTypeStr = '礼金券'
                                break
                            case '6':
                                ele.ticketTypeStr = '停车券'
                                break
                        }
                    })
                    orderList = orderList.concat(result)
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
                    orderList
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
        this.getData()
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
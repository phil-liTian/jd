// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");


Page(master.build({

    /**
     * 页面的初始数据
     */
    data: {
        navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
        richBg: '',
        id: '',
        taskid: '',
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
        this.setData({
            id: options.id ? options.id : '',
            // taskid: options.taskid ? options.taskid : ''
        })
        this.getScanBG()
    },

    getScanBG() {
        let that = this;
        let postData = {
            mallid: getApp().globalData.mallId,
            id: this.data.id,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/content/article/getdetail', postData, {
            successCallback: function (res) {
                console.log(res)
                if (res.m == 1) {
                    that.setData({
                        richBg: res.d.c
                    })
                }
            },
            errorCallback: function (res) {
            }
        })
    },

    scan() {
        common.scanQRCode(res => {
            // common.goRoutePage(res.result, 'redirectTo')
            let params = this.getUrlParams(res.result)
            let taskId = params.taskId
            // if (!taskId || taskId != this.data.taskid) {
            //     common.showToast('对不起，无法识别二维码，请您确认扫码信息是否正确', '', 4000)
            //     return
            // }
            let pointId = params.pointId
            var pages = getCurrentPages()   //当前页面
            var prevPage = pages[pages.length - 2]   //上一页面
            if (prevPage && prevPage.route == 'newPackage/green/index/index') {
                prevPage.setData({
                    pointId,
                    taskId,
                })
                wx.navigateBack({
                    //返回
                    delta: 1
                })
                return
            }
            common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ydg/greenlife/index?pointId=${pointId}&taskId=${taskId}`, 'redirectTo')
        })
    },

    getUrlParams(url) {
        const paramsRegex = /[?&]+([^=&]+)=([^&]*)/gi
        const params = {}
        let match;
        while (match = paramsRegex.exec(url)) {
            params[match[1]] = match[2]
        }
        return params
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
// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");


Page(master.build({

    /**
     * 页面的初始数据
     */
    data: {
        list: [],
        myIndex: 0,
        myData: {},
        bgUrl: '',
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
        this.getData()
        this.getBgImg()
    },
    getBgImg() {
        let that = this
        let postData = {
            mallid: getApp().globalData.mallId,
            configNo: 'gf_bg_img',
        }
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/CustomPage/getModulsByName', postData, {
            successCallback: function (res) {
                if (res.d.bizCode == 1) {
                    let elementList = res.d.data.find(f => f.moduleId == 'module1').elementList
                    that.setData({
                        bgUrl: common.formatImgUrl(elementList[0].property.rankBg.value, 750, 560, 1, 100, '_raw')
                    })
                }

            },
            errorCallback: function (res) { }
        })
    },

    getData() {
        let that = this
        let postData = {
            mallid: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/YiDiGang/rankingGreenValue', postData, {
            successCallback: function (res) {
                if (res.d.bizCode == 1 && res.d.data) {
                    let list = res.d.data.rankingGreenValueList
                    let myData = res.d.data.my
                    list.forEach((element, index) => {
                        element.isTopThree = index < 3
                        if (index == 0) {
                            element.medal = 'https://i1.mallcoo.cn/sp_mall/7bpepf52-af78-42c1-a599-569bf5b96a55.png'
                        }
                        if (index == 1) {
                            element.medal = 'https://i1.mallcoo.cn/sp_mall/76p5p8a9-7fb2-400c-a7eb-cdcf2e4034fd.png'
                        }
                        if (index == 2) {
                            element.medal = 'https://i1.mallcoo.cn/sp_mall/71p4p1a8-9ba2-46fb-b537-775166eb81c0.png'
                        }
                        element.avatar = common.formatImgUrl(element.avatar, 72, 72, 1)
                    })
                    myData.avatar = common.formatImgUrl(myData.avatar, 72, 72, 1)
                    that.setData({
                        myIndex: res.d.data.myIndex,
                        myData,
                        list
                    })
                }
            },
            errorCallback: function (res) { }
        })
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
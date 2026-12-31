const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
var siteCommon = require('../../utils/config/site.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      loading: false,
      status: 1,
      cityMedalID: '',
      rightID: '',
      rightList: null,
      contentText: '',
    },
    
    changeStatus(e) {
      var status = e.detail.current + 1 >= this.data.rightList.length ? 0 : e.detail.current + 1
      if(this.data.rightList){
        let info = this.data.rightList[status]
        this.setData({
          contentText: info.Content
        })
      }
      this.setData({
        status: status
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (options && options.cmid) {
        this.setData({
          cityMedalID: decodeURIComponent(options.cmid),
        })
        this.GetMemberRightList()
      }

      if (options && options.rid) {
        this.setData({
          rightID: decodeURIComponent(options.rid),
        })
      }
    },

    GetMemberRightList: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        CityMedalID: self.data.cityMedalID,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/CityMemberRight/GetMemberRightList', postData, {
        successCallback: function (res) {
          if (res.d) {
            var sIndex = 0
            var cText = ''
            res.d.map((item, index) => {
              item.TitleImage = common.formatImgUrl(item.TitleImage, 92, 92, 3, 100, 'png')
              if(self.data.rightID == item.ID){
                  sIndex = index;
                  cText = item.Content
              }
            })
            self.setData({
              rightList: self.handleArr(res.d, sIndex),
              status: 1,
              contentText: cText
            })
            
            if(common.isNullOrEmpty(self.data.contentText) && self.data.rightList && self.data.rightList.length > 0){
              self.setData({
                status: 1,
                contentText: self.data.rightList[1].Content
              })
            }


          }
        },
        errorCallback: function (res) { },
      })
    },
    handleArr(arr, start) {
      if(arr.length < 4) return;
      return arr.slice(start - 1).concat(arr.slice(0, start - 1))
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
  })
)

const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      title: "剩余车位查询",
      APIDomain: getApp().globalData.domain + 'api/custom/', //api域名
      WebDomain: getApp().globalData.domain + 'a/custom/', //web域名
      parkList: [],
      c_index: 0,
      latitude: 0,
      longitude: 0,
    },
    handleShowDetail: function (e) {
      let index = e.currentTarget.dataset.index;
      let showDetail = this.data.parkList[index].showDetail;
      let key = `parkList[${index}].showDetail`
      this.setData({
        [key]: !showDetail
      })
    },
    getParkList: function () {
      let _this = this;
      let postData = {
        Mallid: getApp().globalData.mallId
      }
      common.invokeAPI(
        _this.data.APIDomain + 'XTD/GetParkList',
        postData,
        {
          successCallback: function (res) {
            let result = res.d
            if (result != null || result.length > 0) {
              result.forEach(item => {
                item.showDetail = true

              });
              _this.setData({
                parkList: result
              })
              _this.getDistance();
            }
          },
          errorCallback: function (res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        },
      )
    },
    handleOpenLocation: function (e) {
      const latitude = e.currentTarget.dataset.latitude;
      const longitude = e.currentTarget.dataset.longitude;
      const name = e.currentTarget.dataset.name;
      wx.openLocation({
        latitude,
        longitude,
        name,
        scale: 18
      })
    },
    getDistance: function () {
      let self = this;
      let parkList = self.data.parkList;
      let index = self.data.c_index;
      let latitude = self.data.latitude;
      let longitude = self.data.longitude
      if(latitude==0||longitude==0){
        parkList[index].distance = "--"
      }else{
        let distance = common.getDistance(
          latitude,
          longitude,
          parkList[index].Latitude,
          parkList[index].Longitude
        )
        parkList[index].distance = distance.toFixed(2) > 100 ? '>100km' : distance.toFixed(2) + 'km';
      }
      index++;
      self.setData({
        parkList,
        c_index: index
      })
      if (index < parkList.length) {
        self.getDistance();
      }
    },

    getLocation: function () {
      let _this = this;
      wx.getLocation({
        type: 'wgs84',
        success(res) {
          let {
            latitude,
            longitude
          } = res
          _this.setData({
            latitude,
            longitude
          })
        },
        fail(err) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '位置认证失败，请允许位置获取'
          })
          _this.setData({
            latitude: 0,
            longitude: 0
          })
          console.log(err)
        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      //假数据，请勿使用
      this.getParkList();
      this.getLocation();
    },


    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      //顶部切换数据
      //初始数据为空

    },


    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {

    },
  })
)

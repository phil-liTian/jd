const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pageIndex: 1,
      pageSize: 15,
      over: false,
      loading: false,
      loadmsg: '',
      dataNone: 'none',
      pageData: [],
      backurl: '',
      innerHeight: 0,
    },
    getdata: function(isAppend) {
      let self = this
      if (self.data.over) {
        return false
      }
      // 加载中
      self.data.loading = true
      var requestData = {
        MallID: getApp().globalData.mallId,
        PageIndex: self.data.pageIndex,
        PageSize: self.data.pageSize,
      }
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetPosTicketBonusListAll', requestData, {
        successCallback: function(res) {
          var result = res.d
          if (self.data.pageIndex != 1) {
            // 最后一页
            if (result != null && result.length < self.data.pageSize) {
              //self.data.over = true;
              if (self.data.dataNone == 'none') {
                self.setData({
                  loadmsg: '以上为全部',
                  over: true,
                })
              }
              if (result.length == 0) {
                return
              }
            } else {
              self.setData({
                loadmsg: '正在加载中...',
              })
            }
          }
          self.data.pageIndex += 1
          self.setData({
            pageIndex: self.data.pageIndex,
          })
          if (res.m == 1) {
            var listall = self.data.pageData
            var list = result
            if (list.length > 0) {
              for (var i = 0; i < list.length; i++) {
                var datalist = list[i]
                datalist.img = common.formatImgUrl(common.img_folder + '/' + list[i].PosTicketPhoto, 144, 144, 1)
                datalist.url = self.domain + 'a/user/' + getApp().globalData.mallId + '/ApplyRecordDetals?id=' + datalist.ID
                if (list[i].Status == 1) {
                  if (list[i].IsOnlyMark) {
                    // datalist.strconsume = '消费' + list[i].Amount + '元 审核通过'
                    datalist.strconsume = '审核通过'
                  } else {
                    // datalist.strconsume = '消费' + list[i].Amount + '元 获得' + list[i].Bonus + getApp().globalData.jifen
                    datalist.strconsume = '获得' + Number(list[i].Bonus).toLocaleString() + getApp().globalData.jifen
                  }
                }
                list[i].CreateTime = common.dateFormat(list[i].CreateTime, 'yyyy-MM-dd HH:mm:ss')
                list[i] = datalist
                listall.push(datalist)
              }

              if (list.length < self.data.pageSize) {
                self.setData({
                  loadmsg: '以上为全部',
                  over: true,
                })
              }
              self.setData({
                pageData: listall,
              })
            } else {
              self.setData({
                dataNone: 'block',
              })
            }
            self.setData({
              loading: false,
            })
          }
        },
      })
    },
    setScrollHeight() {
      const _this = this
      const query = wx.createSelectorQuery()
      query.select('#inner-h').boundingClientRect()
      query.exec(function(res) {
        if (res && res[0]) {
          _this.setData({
            innerHeight: res[0].height + 64,
          })
        }
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {},
    loadMore: function() {
      this.getdata(true)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.setData({
        pageIndex: 1,
        pageSize: 15,
        over: false,
        loading: false,
        loadmsg: '',
        dataNone: 'none',
        pageData: [],
        backurl: this.domain + 'a/user/' + getApp().globalData.mallId + '/selfintegral',
      })
      this.getdata(false)
      this.setScrollHeight()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    // /**
    //  * 用户点击右上角分享
    //  */
    // onShareAppMessage: function () {

    // }
  }),
)

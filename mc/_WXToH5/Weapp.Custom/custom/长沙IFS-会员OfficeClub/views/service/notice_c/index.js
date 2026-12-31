const master = require('../../../utils/app/master.js')
const { getMessageList, readMessage } = require('../../../extra/apis/service/message')
const common = require('../../../utils/common.js')
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/views/service/notice_c',
        _signid: 0,
        _tit: '收件匣',
      },
      lastItemID: '',
      lastItemTime: null,
      pageSize: 15,
      loading: false, //加载中
      list: [],
      today: '',
    },
    onLoad: function() {
      const now = new Date()
      const today = `${now.getFullYear()}-${now.getMonth() + 1}-${now.getDate()}`
      this.setData({
        today,
      })
      this.getList()
    },
    getList() {
      let postData = {
        LastId: this.data.lastItemID,
        LastTime: this.data.lastItemTime,
        pagesize: this.data.pageSize,
        ispaging: true,
      }

      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      getMessageList(postData)
        .then(res => {
          setTimeout(() => {
            wx.hideLoading()
          }, 0)
          if (res.d && res.m) {
            const result = res.d
            if (result.TotalCount <= 0) {
              this.setData({
                noData: true,
              })
              return
            }

            // 存储最后一条ID
            if (result.LastMsg) {
              this.setData({
                lastItemID: result.LastMsg.Id,
                lastItemTime: result.LastMsg.PageTime,
              })
            }
            let list = []
            result?.MsgList?.forEach(n => {
              const timeArr2 = n.PageTime?.split('.')
              list.push({
                ...n,
                title: n.Title,
                text: n.Message,
                time: timeArr2 && timeArr2[0],
                status: n.IsUnRead,
                msgId: n.Id,
              })
            })
            this.setData({
              list,
            })
          }
        })
        .catch(() => {
          setTimeout(() => {
            wx.hideLoading()
          }, 0)
        })
    },
    openHandler(e) {
      const { item, index, url } = e.currentTarget.dataset
      if (item.status) {
        readMessage({ messageid: item.msgId }).then(res => {
          if (res.d && res.m) {
            this.setData({
              [`list[${index}].status`]: false,
            })
          }
        })
      }
      if (url) {
        common.goRoutePage(url)
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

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

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      console.log('loadMore')
      if (!this.data.loading) {
        this.getList()
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)

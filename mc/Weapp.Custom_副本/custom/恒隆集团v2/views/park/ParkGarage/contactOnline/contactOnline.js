// views/home/Feedback/List.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      messageList: [],
      textareaVal: '', //输入框内容
      scrollTop: 0,
      textareaLine: '',
      phoneNumber: '',
      freshClass: '',
      orderId: '',
      sendLoading: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.data.orderId = options.orderId
      this.getList()
      this.getMobile()
    },

    handleRefresh() {
      if (this.data.freshClass) return
      this.setData({
        freshClass: 'ani-refresh',
      })
      setTimeout(() => {
        this.setData({
          freshClass: '',
        })
      }, 800)
      this.getList()
    },

    handleClickPhone() {
      if (this.data.phoneNumber === '') {
        common.showToast('客服电话未配置')
        return
      }
      wx.makePhoneCall({
        phoneNumber: this.data.phoneNumber,
      })
    },

    getMobile() {
      let postdata = {
        MallID: getApp().globalData.mallId,
        OrderNo: this.data.orderId,
      }

      //接口还没好，待接入
      common.invokeAPI(api.ApiRootUrl_Custom + 'MechanicalParking/GetAdminPhoneNumber', postdata, {
        successCallback: res => {
          if (res.m === 1) {
            this.setData({
              phoneNumber: res.d,
            })
          }
        },
        errorCallback: function (res) { },
      })
    },

    getList() {
      let postdata = {
        MallID: getApp().globalData.mallId,
        OrderNo: this.data.orderId,
        PageIndex: 1,
        PageSize: 10,
      }

      common.invokeAPI(api.ApiRootUrl_Custom + 'MechanicalParking/GetMessageList', postdata, {
        successCallback: res => {
          let list = res.d.reverse()
          for (var i in list) {
            if (list[i].Avatar) {
              if (!list[i].Avatar.startsWith('https')) {
                list[i].Avatar = common.formatImgUrl(list[i].Avatar, 80, 80, 1, 80, '_raw')
              }
            } else {
              list[i].Avatar = getApp().globalData.defaultImgUrl
            }
            if (list[i].UserID != common.getUid()) {
              list[i].position = 'left'
            } else {
              list[i].position = 'right'
            }
          }
          this.setData(
            {
              messageList: list,
            },
            () => {
              setTimeout(() => {
                wx.createSelectorQuery()
                  .select('.suggest-list')
                  .boundingClientRect(rect => {
                    this.setData({
                      scrollTop: rect.height,
                    })
                  })
                  .exec()
              }, 100)
            },
          )
        },
        errorCallback: function (res) { },
      })
    },

    imgPreview: function (e) {
      common.imgPreview(e)
    },

    //发送
    sendup() {
      let { textareaVal } = this.data
      if (common.isNullOrEmpty(textareaVal) || textareaVal.length < 5) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: '请填写至少5个字',
        })
        return
      }
      if (this.data.sendLoading) return
      this.data.sendLoading = true
      let postdata = {
        MallID: getApp().globalData.mallId,
        OrderNo: this.data.orderId,
        UserID: common.getUid(),
        Content: textareaVal,
        ProduceType: 0,
      }
      common.invokeAPI(api.ApiRootUrl_Custom + 'MechanicalParking/sendmessage', postdata, {
        successCallback: () => {
          this.getList()
          this.setData(
            {
              textareaVal: '',
            },
            () => {
              setTimeout(() => {
                wx.createSelectorQuery()
                  .select('.suggest-list')
                  .boundingClientRect(rect => {
                    this.setData({
                      scrollTop: rect.height,
                    })
                  })
                  .exec()
              }, 100)
            },
          )
          this.data.sendLoading = false
        },
        errorCallback: (res) => {
          this.data.sendLoading = false
          if (!res) return
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e || res.errMsg,
          })
        },
      })
    },
    // 键盘输入
    bindinput(e) {
      this.setData({
        textareaVal: e.detail.value,
      })
    },
  }),
)

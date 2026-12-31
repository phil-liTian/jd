const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      activityID: '',
      detail: {},
      conf: {},
      showDetail: true,
    },
    getActivityDetail() {
      var postData = {
        MallID: getApp().globalData.mallId,
        activityNo: this.data.activityID
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/DFXTD/Invite/GetActivityDetail`, postData, {
        successCallback: (res) => {
          if (res.d.bizCode == 1) {
            let detail = res.d.data
            detail.actime = common.dateFormat(detail.startTime, 'yyyy.MM.dd') + '-' + common.dateFormat(detail.endTime, 'yyyy.MM.dd');
            let startTime = new Date(detail.startTime).getTime()
            let endTime = new Date(detail.endTime).getTime()
            let nowTime = new Date(detail.systemTime).getTime()
            detail.bottomStyle = ''
            detail.btnStr = '点击确认开通'
            if (detail.status == 2) {
              detail.bottomStyle = 'dis'
              detail.btnStr = '活动已下架'
            }
            if (nowTime < startTime) {
              detail.bottomStyle = 'dis'
              detail.btnStr = '活动未开始'
            }
            if (nowTime > endTime) {
              detail.bottomStyle = 'dis'
              detail.btnStr = '活动已结束'
            }
            this.setData({ 
              detail
            })
          } else {
            common.showToast(res.d.msg)
          }
        },
        errorCallback: function (res) {
          common.showToast(res.e ? res.e : res.errMsg)
        },
      })
    },
    onLoad: function (options) {
      this.setData({
        activityID: options.Id || ''
      })
      this.getActivityDetail()
    },
    onReady: function () {

    },
    confirm() {
      if (this.data.detail.bottomStyle == 'dis') { return }
      var postData = {
        MallID: getApp().globalData.mallId,
        activityNo: this.data.activityID
      }
      wx.showLoading({
        title: '加载中',
        mask: true
      })
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/DFXTD/Invite/ConfirmOpen`, postData, {
        successCallback: (res) => {
          let conf = {}
          conf.img = res.d.bizCode == 1 ? 'https://i1.mallcoo.cn/sp_mall/74tbb2e5-ba6c-4e2c-be3c-e6d45bcb2e75.png' : 'https://i1.mallcoo.cn/sp_mall/77t0b1e4-6d18-4bec-8989-0508a08a7f0b.png'
          conf.title = res.d.bizCode == 1 ? res.d.data.type == 1 ? '升级成功' : '保级成功' : res.d.msg
          conf.imgStyle = res.d.bizCode == 1 ? '' : 'er'
          conf.text1 = res.d.bizCode == 1 ? res.d.data.type == 1 ? '恭喜您成功开通' : `您已是${res.d.data.cardTitle}等级会员` : ''
          conf.text2 = res.d.bizCode == 1 ? res.d.data.type == 1 ? `${res.d.data.cardTitleUp}等级会员` : '将为您延期一年' : ''
          this.setData({
            conf,
            showDetail: false
          })
          wx.hideLoading();
        },
        errorCallback: function (res) {
          wx.hideLoading();
          common.showToast(res.e ? res.e : res.errMsg)
        },
      })
    }
  })
)

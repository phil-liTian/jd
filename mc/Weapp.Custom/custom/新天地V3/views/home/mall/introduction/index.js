const master = require('../../../../utils/app/master.js')

Page(master.build({
  data: {
    phoneList: [
      { name: '新天地时尚I礼宾台', phone: '021-63112288' },
      { name: '新天地广场礼宾台', phone: '021-63330066' },
      { name: '新天地湖滨道礼宾台', phone: '021-63336688' },
      { name: '新天地东台里礼宾台', phone: '021-53820666' },
      { name: '新天地东台里礼宾台LG1礼宾台', phone: '021-53820666' },
    ],
    isShowPhoneModal: false,
    currentPhone: '',
  },

  openPhoneModal: function (e) {
    this.setData({
      currentPhone: e.currentTarget.dataset.phone,
      isShowPhoneModal: true,
    })
  },

  closePhoneModal: function () {
    this.setData({
      isShowPhoneModal: false,
    })
  },

  onLoad: function () {
    // 硬编码内容，无需请求接口
  },

  onReady: function () {
    // noop
  },

  onShow: function () {
    // noop
  },

  onHide: function () {
    // noop
  },

  onUnload: function () {
    // noop
  },

  onPullDownRefresh: function () {
    // noop
  },

  onReachBottom: function () {
    // noop
  },
}))

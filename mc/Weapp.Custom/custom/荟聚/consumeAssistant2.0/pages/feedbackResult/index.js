import common from '../../../../utils/common.js'
const master = require('../../../../utils/app/master.js')
Page(
  master.build({
    data: {
      paddingTop: getApp().globalData.statusBarHeight + 44 + 'px',
      info: {},
    },
    onLoad(ops) {
      const { workOrderNo } = ops
      this.getInfo(workOrderNo)
    },
    copy(e) {
      wx.setClipboardData({
        data: e.currentTarget.dataset.code,
        success(res) {
          console.log(res)
        },
      })
    },
    getInfo(workOrderNo) {
      common.invokeAPI(
        `${getApp().globalData.domain}api/assistant2/workOrder/getDetailByNo`,
        { workOrderNo },
        {
          successCallback: res => {
            if (res.m == 1 && res.d && res.d.bizCode == 1) {
              this.setData({
                info: res.d.data,
              })
            } else {
              wx.showToast({
                title: res?.d?.msg,
                icon: 'error',
              })
            }
          },
          errorCallback: error => {
            console.log('error', error)
          },
        }
      )
    },
  })
)

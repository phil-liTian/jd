import master from '../../../../utils/app/master'
import common from '../../../../utils/common'

// 通行管理页：仅承载会员码组件 wbc-member-qrcode，进页（onLoad）打开，切回页面（非首次 onShow）重新打开
Page(
  master.build({
    data: {
      // 是否已完成首次打开：首次 onShow 紧随 onLoad，用于跳过以免重复拉数据
      isFirstIn: true,
    },

    onLoad () {
      this.openMemberQrcode()
    },

    onShow () {
      // 首次 onShow 紧随 onLoad，弹窗已由 onLoad 打开，不重复加载；之后每次回到页面再重新打开
      if (this.data.isFirstIn) {
        this.data.isFirstIn = false
      } else {
        this.openMemberQrcode()
      }
    },

    openMemberQrcode () {
      const memberQrcode = this.selectComponent('#memberQrcode')
      if (!memberQrcode) return
      memberQrcode.open()
    },

    // 会员码弹窗关闭：回退到上一页；无上级页面（直接打开本页）时回服务首页
    onQrcodeClose () {
      if (getCurrentPages().length > 1) {
        wx.navigateBack({ delta: 1 })
      } else {
        const { domain, mallId } = getApp().globalData
        common.goRoutePage(`${domain}a/custom/${mallId}/service`, 'reLaunch')
      }
    },
  })
)

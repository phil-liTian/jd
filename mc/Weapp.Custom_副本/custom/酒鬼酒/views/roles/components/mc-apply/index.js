import common from '../../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    pagedata: {
      type: Object,
      default: {},
      observer: function (newValue) {
        this.setData({
          udata: newValue,
        })
        if (newValue?.evSwitch === 1 && !common.isNullOrEmpty(newValue?.evBusinessConfigId)) {
          this.checkIsWxFollower()
        }
      },
      immediate: true,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    udata: {},
    hasFollowed: false,// 企微组件ID

  },
  methods: {
    checkIsWxFollower() {
      let url = `${getApp().globalData.domain}api/distribution/wechat/checkMcUserIsFollower`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId, businessConfigId: this.data.udata.evBusinessConfigId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1) {
              this.setData({
                hasFollowed: true,
              })
            } else {
              this.setData({
                hasFollowed: false,
              })
            }
            // 如果已经关注了返回到yos需要关闭弹框
            this.selectComponent('#mcQyCode')?.handleCloseModal()
          },
        }
      )
    },
    applyAgent() {
      if (this.data.udata.isdisabled) {
        return false
      }
      if (this.data.udata?.evSwitch === 1 && !this.data.hasFollowed) {
        this.selectComponent('#mcQyCode').init({
          businessConfigId: this.data.udata.evBusinessConfigId, // 配置id
          extend: {
            codeType: 3,
            codeTitle: '关注企微，可获取更多权益',
            codeDesc: '长按图片识别可快速关注',
          },
        })
        return
      }
      this.triggerEvent('submitClick', '')
    },
  },

})

import common from '../../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    proTabs: {
      type: Object,
      default: {},
      observer: function (newValue) {
        this.setData({
          tabs: newValue,
        })
      },
      immediate: true,
    },
    proRankData: {
      type: Object,
      default: {},
      observer: function (newValue) {
        this.setData({
          rankdata: newValue,
        })
      },
      immediate: true,
    },
    proTpData: {
      type: Object,
      default: Object,
      observer: function (newValue) {
        this.setData({
          tpdata: newValue,
        })
      },
      immediate: true,
    },
    proFeeListData: {
      type: Object,
      default: Object,
      observer: function (newValue) {
        this.setData({
          feeListData: newValue,
        })
      },
      immediate: true,
    },
    proType: {
      type: String,
      default: 'sindex',
      observer: function (newValue) {
        this.setData({
          ptype: newValue,
        })
      },
      immediate: true,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    tabs: {},
    tpdata: {},
    rankdata: {},
    feeListData: {},
    ptype: 'sindex',// 'sindex'我的下级，‘mywallet’我的钱包
  },
  methods: {
    gotoPage(e) {
      const { url } = e.currentTarget.dataset
      common.goRoutePage(url)
    },
    changetab(e) {
      this.triggerEvent('changetab', e)
    },
    golink() {
      common.goRoutePage(`${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/settled/index`)
    },

  },

})

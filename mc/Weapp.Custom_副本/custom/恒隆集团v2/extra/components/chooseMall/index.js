import { getMallInfoList } from '../../extraUtils/getMall'
const common = require('../../../utils/common.js')
Component({
  properties: {},
  data: {
    mallName: '',
    showContainer: false,
    mallId: '',
  },
  methods: {
    showMainExplain() {
      this.selectComponent('#mallExplain').showHandler()
    },
    chooseItem(e) {
      const { item } = e.currentTarget.dataset
      this.setData({
        mallName: item?.MallName,
        mallId: item?.MallId,
        isShowChoosePopup: false,
      })
    },
    showChoosePopup() {
      this.setData({
        isShowChoosePopup: true,
      })
    },
    closeChoosePopup() {
      this.setData({
        isShowChoosePopup: false,
      })
    },
    confirmHandler() {
      this.setData({
        showContainer: false,
      })
      const { mallId } = this.data
      // getApp().setMallId(mallId)
      // common.switchMall()
      // common.setCookie('selectMallId', mallId)
      this.triggerEvent('choose', mallId)
    },
  },
  async ready() {
    const mallInfoList = await getMallInfoList()
    this.setData({
      mallInfoList: mallInfoList,
    })
  },
})

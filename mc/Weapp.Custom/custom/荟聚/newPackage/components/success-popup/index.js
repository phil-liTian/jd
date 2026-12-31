import { getSuccessPopupRights } from '../../../extra/apis/config'
const common = require('../../../utils/common.js')

Component({
  properties: {
    showPopup: {
      type: Boolean,
      value: false,
      observer (val) {
        if (val) {
          this.setData({ swiperCurrent: 0 })
        }
      },
    },
  },
  data: {
    rights: [],
    swiperCurrent: 0,
  },
  lifetimes: {
    attached () {
      this._loadRights()
    },
  },
  methods: {
    _loadRights () {
      getSuccessPopupRights().then(list => {
        if (list.length > 0) {
          this.setData({ rights: list })
        }
      })
    },
    onSwiperChange (e) {
      this.setData({ swiperCurrent: e.detail.current })
    },
    onCardTap (e) {
      const { link } = e.currentTarget.dataset
      if (!link) return
      common.goRoutePage(link, 'navigateTo')
    },
    onClose () {
      this.triggerEvent('closePopup')
    },
  },
})

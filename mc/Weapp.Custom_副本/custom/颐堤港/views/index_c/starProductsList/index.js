const master = require('../../../utils/app/master.js')
import { getProductList } from '../shopGetData'

Page(master.build({
  data: {
    navTop: getApp().globalData.statusBarHeight + 10,
  },
  onLoad: function () {
    this.getList()
  },
  getList () {
    getProductList.call(this, {type: 1, pageSize: 10})
  },
}))

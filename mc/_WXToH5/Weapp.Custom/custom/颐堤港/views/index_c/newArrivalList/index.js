const master = require('../../../utils/app/master.js')
import { getShopList } from '../shopGetData'
Page(master.build({
  data: {
    navTop: getApp().globalData.statusBarHeight + 10,
  },
  onLoad: function () {
    this.getList()
  },
  getList () {
    getShopList.call(this, {resource: 'in', type: 3, pageIndex: 1, pageSize: 10}, true)
  },
}))

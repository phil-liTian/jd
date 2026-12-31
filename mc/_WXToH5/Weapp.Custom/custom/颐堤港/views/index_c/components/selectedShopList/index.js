import commonBehavior from '../../../../extra/components/commonBehavior'
import {getShopList} from '../../shopGetData'

function setUrl () {
  const {domain,mallId} = getApp().globalData
  return {
    moreUrl: `${domain}a/custom/${mallId}/selectedShopList`,
    detailUrl: `${domain}a/custom/${mallId}/selectedShopList`,
  }
}

Component({
  behaviors: [commonBehavior],
  properties: {
    countNum: {
      type: Number,
      value: null,
    },
    IsGrayTheme: {
      type: String,
    },
  },
  data: {
    list: [],
    ...setUrl(),
  },
  ready () {
    this.getList()
  },
  methods: {
    getList (){
      getShopList.call(this, {type: 1, pageIndex: 1, pageSize: 3}, true)
    },
  },
})

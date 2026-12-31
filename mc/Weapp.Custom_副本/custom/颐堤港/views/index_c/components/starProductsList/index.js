import commonBehavior from '../../../../extra/components/commonBehavior'
import {getProductList} from '../../shopGetData'

function setUrl () {
  const {domain,mallId} = getApp().globalData
  return {
    moreUrl: `${domain}a/custom/${mallId}/starProductsList`,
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
    ...setUrl(),
  },
  ready () {
    this.getList()
  },
  methods: {
    getList () {
      getProductList.call(this, {type: 1, pageSize: 3})
    },
  },
})

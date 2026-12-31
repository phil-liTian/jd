import commonBehavior from '../../../../extra/components/commonBehavior'
import {getProductList} from '../../shopGetData'

function setUrl () {
  const {domain,mallId} = getApp().globalData
  return {
    moreUrl: `${domain}a/custom/${mallId}/newSeasonList`,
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
    list: [{},{},{},{}],
    ...setUrl(),
    imageOptions: {
      width: 534,
      height:500,
    },
  },
  ready () {
    this.getList()
  },
  methods: {
    getList () {
      getProductList.call(this, {type: 2, pageSize: 3, pageIndex: 1})
    },
  },
})

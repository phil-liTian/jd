import commonBehavior from '../../../../extra/components/commonBehavior'
import { getShopList} from '../../shopGetData'

function setUrl () {
  const {domain,mallId} = getApp().globalData
  return {
    moreUrl: `${domain}a/custom/${mallId}/newArrivalList`,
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
    console.log(this.data, '法律纠纷')
  },
  methods: {
    getList () {
      getShopList.call(this, {type: 3, pageSize: 3, pageIndex: 1})
    },
  },
})

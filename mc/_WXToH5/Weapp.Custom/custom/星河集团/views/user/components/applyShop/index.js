import baseBehavior from '../../../../utils/behavior/baseBehavior'
import {getShopList} from '../../pointsRedemption/api'

Component({
  behaviors: [baseBehavior],
  properties: {
    activityId: {
      type: String,
    },
  },
  data: {
    tabIndex: 0,
    tabList: [
      { label: '业态', value: 2 },
      { label: '楼层', value: 1 },
    ],
  },
  ready () {
    this.getShopList()
  },
  methods: {
    getShopList () {
      const {tabIndex, tabList, activityId,key} = this.data
      getShopList({
        id: activityId,
        type: tabList[tabIndex]?.value,
        key,
      }).then(res => {
        if(res.d.bizCode !== 1) {
          return
        }
        this.setData({
          shopList: res.d.data.shopModelList,
          totalCount: res.d.data.totalCount,
        })

      })
    },
    inputHandler ({detail: {value}, currentTarget: {dataset: {name}}}) {
      this.setData({
        [name]: value,
      })
    },
    tabChange ({ currentTarget: { dataset: { index } } }) {
      this.setData({
        tabIndex: index,
      })
      this.getShopList()
    },
  },
})

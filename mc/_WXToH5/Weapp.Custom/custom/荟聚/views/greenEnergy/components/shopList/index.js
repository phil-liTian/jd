import { getPageObj, getPageUrl } from '../../../../extra/extraUtils/extraUtils'
import { getConsumptionTaskList } from '../../apis/index'
import commonBehaviors from '../../../../extra/components/commonBehavior'
import common from '../../../../utils/common'
import styleBehavior from '../../behavirs/style'
Component({
  behaviors: [commonBehaviors, styleBehavior],
  externalClasses: ['item-class'],
  properties: {
    showCategory: {
      type: Boolean,
      value: true,
    },
    keyword: {
      type: String,
      value: '',
    },
    taskId: {
      type: Number,
    },
  },
  observers: {
    keyword (value = '') {
      const { originList } = this.data
      this.setData({
        list1: originList.filter(n => n.name.includes(value) && !n.hasPointShop),
        list2: originList.filter(n => n.name.includes(value) && n.hasPointShop),
      })
    },
  },
  data: {
    originList: [],
    ...getPageUrl([{ pre: 'custom', next: 'greenEnergyTask', name: 'taskDetail' }]),
  },
  ready () {
    this.getList()
    this.getThemeConfig()
  },
  methods: {
    uploadPhoto (e) {
      if (!common.isLogin()) {
        common.goAuthPage(getPageObj(-1).pageUrl)
        return
      }
      this.gotoPage(e)
    },
    selectFloor ({
      currentTarget: {
        dataset: { index },
      },
    }) {
      if (index === this.data.activeIndex) {
        index = -1
      }
      this.setData({
        activeIndex: index,
      })
      const { floorList, originList } = this.data
      const floorName = index === -1 ? '' : floorList[index]
      this.setData({
        list1: originList.filter(n => n.floorName.includes(floorName) && !n.hasPointShop),
        list2: originList.filter(n => n.floorName.includes(floorName) && n.hasPointShop),
      })
    },
    getList (params) {
      const { floorList, activeIndex, keyword } = this.data
      this.setData({
        isLoading: true,
      })
      getConsumptionTaskList({
        ...params,
        Key: keyword,
        FloorID: floorList?.[activeIndex]?.ID || '',
      })
        .then(res => {
          if (res.bizCode !== 1) {
            this.setData({
              loading: false,
            })
            return
          }
          const { shopInfoDtoList } = res.data
          const floorNameSet = new Set()
          const [list1, list2] = [[], []]
          shopInfoDtoList?.forEach(n => {
            if (n.floorName) {
              floorNameSet.add(n.floorName)
            }
            const newItem = {
              ...n,
              logoURL: n.logo || 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png',
            }
            if (!n.hasPointShop) {
              list1.push(newItem)
            } else {
              list2.push(newItem)
            }
          })
          this.setData({
            list1,
            list2,
            originList: shopInfoDtoList,
            floorList: [...floorNameSet].sort().reverse(),
            isLoading: false,
          })
        })
        .catch(() => {
          this.setData({
            isLoading: false,
          })
        })
    },
  },
})

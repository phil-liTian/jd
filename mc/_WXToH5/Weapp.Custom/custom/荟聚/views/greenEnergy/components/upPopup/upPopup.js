import styleBehavior from '../../behavirs/style'
import { getTreeSaplingPop, popConfirm} from '../../apis/index'
import common from '../../../../utils/common'
import { getPageUrl } from '../../../../extra/extraUtils/extraUtils'
import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [styleBehavior, commonBehavior],
  properties: {
    currentLevelConfig: {
      type: Object,
    },
  },
  data: {
    current: 0,
    isShow: false,
    lastLevel: 1,
    treeStateList: ['', '树苗','幼树','大树'],
    ...getPageUrl([
      { pre: 'custom', next: 'greenEnergyRecord', name: 'greenEnergyRecord' },
      { pre: 'custom', next: 'greenEnergyMyCertificates', name: 'myCertificates' },
      { pre: 'coupon', next: '', name: 'coupon' },
    ]),
  },
 
  observers: {
    isShow (value) {
      this.triggerEvent('changeShow', value)
    },
  },
  ready (){
    this.getThemeConfig(1)
    if (common.isLogin()) {
      this.getTreeSaplingPop()
    }
  },
  methods: {
    confirmHandler ({ currentTarget: { dataset: { index, item } } }) {
      this.data.popList.splice(index, 1)
      popConfirm({
        id: this.data.popList.length === 0 ? null : item.id,
      }).then(res => { 
        if (res.bizCode !== 1) {
          return
        }
      })
      this.setData({
        popList: this.data.popList,
        current: index > (this.data.popList.length - 1)? index - 1:index,
      })
      if (!this.data.popList.length) { 
        this.close()
      }
    },
    getTreeSaplingPop () {
      getTreeSaplingPop().then(res => {
        if (res.bizCode !== 1) {
          return
        }
        const { data } = res
        // 找到最大的 treeLevel
        if (!data) { 
          return
        }
        const maxTreeLevel = Math.max(...data.map(item => item.treeLevel))
        // 过滤和排序数据
        const filteredData = data.filter(item =>
          item.treeState === 3 ||
          (item.treeLevel === maxTreeLevel && (item.treeState === 1 || item.treeState === 2))
        )
        const sortedData = filteredData.sort((a, b) => {
          if (a.treeLevel !== b.treeLevel) {
            return a.treeLevel - b.treeLevel // 从大到小排序
          }
          return a.treeState - b.treeState // treeState 从小到大排序
        })
        this.setData({
          current: 0,
          popList: sortedData,
          isShow: sortedData.length,
        })
      })
    },
    checkUp (){
      this.getTreeSaplingPop()
    },
    close () {
      this.setData({
        isShow: false,
      })
    },
    show () {
      this.setData({
        isShow: true,
      })
    },
    viewReward ({ currentTarget: { dataset: { item } } }) {
      const { type } = item
      let url = ''
      if (type === 1) { 
        url = this.data.greenEnergyRecordUrl
      }
      if (type === 2) { 
        url = this.data.myCertificatesUrl
      }
      if (type === 3) { 
        url = this.data.couponUrl
      }
      this.gotoPage({
        currentTarget: {
          dataset: {
            url,
          },
        },
      })
      
    },
  },
})




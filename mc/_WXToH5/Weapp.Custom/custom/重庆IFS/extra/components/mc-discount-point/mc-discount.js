import {getMedalDiscounts} from '../../apis/custom'
import commonBehavior from '../commonBehavior'
import rmb2PointsConfig from '../../extraUtils/rmb2PointsConfig'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {
    params: {
      type: Object,
      observer: 'initData',
    },
    total: {
      type: Number,
    },
    payType: {
      type: Number,
      value: 1,
    },
  },
  data: {
    jifen: getApp().globalData.jifen,

  },
  methods: {
    checkboxChange (e) {
      const {HasDiscountOverlay, RightsList, discountAmount} = this.data
      const {total} = this.properties
      const {index} = e.currentTarget.dataset
      const item = RightsList[index]
      /* 多选 */
      if(HasDiscountOverlay) {
        if(!item.selected && total <= discountAmount) {
          common.showToast('已达到最大抵扣额，无需抵扣')
          this.setData({
            [`RightsList[${index}].selected`]: false,
          })
          return
        }
        this.setData({
          [`RightsList[${index}].selected`]: !RightsList[index].selected,
        })
      }else {
        const fundIndex = RightsList.findIndex((n) => n.selected)
        if(fundIndex !== -1) {
          this.setData({
            [`RightsList[${fundIndex}].selected`]: false,
            [`RightsList[${index}].selected`]: fundIndex !== index,
          })
        }else {
          this.setData({
            [`RightsList[${index}].selected`]: true,
          })
        }
      }
      this.setRightsList()
    },
    setRightsList () {
      const {RuleName, RightsList,customRight} = this.data
      const selectedRights = RightsList.filter(n => n.selected)
      const ids = selectedRights.map(n => n.RightsID)
      const amount = selectedRights.reduce((res, n) => res += n.Amount, 0)
      ids.push('custom_medalDiscount_bonus')
      this.data.discountAmount = amount
      this.triggerEvent('change', {
        RightsList: [{
          ...(RightsList[0] || customRight),
          RightsID: ids.join(','),
          RightsName: RuleName,
        }],
        discountAmount: amount,
      })
    },
    async initData (params) {
      if(!params.BusiType) {
        return
      }

      if(this.data.payType !== 1) {
        return
      }

      const rmb2PointsRatio = await rmb2PointsConfig()
      getMedalDiscounts({
        ...params,
      }).then(res => {
        if(!res.d) {
          return
        }
        const {HasDiscountOverlay,RightsList,RuleName} = res.d
        this.setData({
          HasDiscountOverlay,
          customRight: RightsList.find(m => m.RightsID === 'custom_medalDiscount_bonus'),
          RightsList: RightsList.filter(m => m.RightsID !== 'custom_medalDiscount_bonus').map(n => ({
            ...n,
            Amount: Math.floor(n.Amount * rmb2PointsRatio / 100),
          })),
          RuleName,
        })
        this.setRightsList()
      })
    },
  },

})

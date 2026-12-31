import baseBehavior from '../../../utils/behavior/baseBehavior' 
import commonBehavior from '../commonBehavior'
import { getUserAndMallCard2 } from '../../apis/common.js'
import { getMyCouponCount, getMallCardUpCondition } from '../../apis/user.js'
import { getPageUrl } from '../../extraUtils/extraUtils'
import { initAndRender } from '../../extraUtils/drawProcessCircle'
import common from '../../../utils/common.js'
Component({
  behaviors: [baseBehavior, commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    isLogin: {
      type: Boolean,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    ...getPageUrl([
      {
        pre: 'user',
        next: 'Point/List',
        name: 'pointList',
      },
      {
        pre: 'coupon',
        next: '',
        name: 'coupon',
      }, {
        pre: 'user',
        name: 'raiders',
        next: 'right/raiders',
      },
    ]),
   
    
  },
  onShow () {
    this.init()
  },
  observers: {
    isLogin () {
      this.init()
    },
  },
  pageLifetimes: {
    show () {
      this.init()
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    init () {
      if (common.isLogin()) {
        this.getUserMallAndCard()
        this.getMyCouponCount()
        this.getMallCardUpCondition()
      }
    },
    getMallCardUpCondition () {
      getMallCardUpCondition().then(res => {
        if(!res.d) {
          return
        }
        const { GradeConditionList,NextMemberCardName} = res.d
        const isMaxLevel = GradeConditionList.length  === 0
        this.setData({
          ruleList: !isMaxLevel ? GradeConditionList?.map(n => ({
            ...n,
            ConditionNumberValue: +n.ConditionNumberValue,
          })): [{ProgressRate: 360},{ProgressRate: 360}],
          isMaxLevel,
          NextMemberCardName,
        })
        initAndRender.call(this, {
          id: '#processCanvas',
          oWidth: 75,
          renderList: GradeConditionList.map((n, i) => {
            return {
              process: n.ProgressRate / 360,
              innerColor1: i === 1 ? '#DFCDB9' : '#584D47',
              innerColor2: i === 1 ? '#C69E70' : '#A8A3A0',
              outerColor: '#eee',
              r: i === 1 ? 65 / 2 : 50 / 2,
              outLineWidth: 4,
              innerLineWidth: 4,
              start: Math.PI * 2 / 3,
              end: Math.PI * 7 / 3,
            }
          }),
        })
      })
    },
    getMyCouponCount () {
      getMyCouponCount({
        SearchType: 1,
      }).then(res => {
        if (res.m !== 1) {
          return
        }
        this.setData({
          couponCount: String(res.d),
        })
      })
    },
    getUserMallAndCard () {
      getUserAndMallCard2().then(res => {
        if (res.d) {
          this.setData({
            userInfo: res.d,
          })
        }
      })
    },
  
  },
})

import commonBehavior from '../commonBehavior.js'
import { getRelegationDiffAmount, getUpgradeProgress, getUserExpiredBouns } from '../../apis/customV3.js'
import {getUserInfo, mallCardGet} from '../../apis/userApi'
import {getPageUrl} from '../../extraUtils/extraUtils'
import common from '../../../utils/common'
Component({
  behaviors: [commonBehavior],
  
  properties: {
 
  },
  
  data: {
    ...getPageUrl([
      {
        pre: 'user',
        next: 'Point/List',
        name: 'pointList',
      },
    ]),
    pointsValue: 0,
    expiryDate: '',
    expiringPoints: 0,
    relegationAmount: 0,
    relegationProgress: 0,
    upgradeAmount: 0,
    upgradeProgress: 0,
    currentAmount: 0,
    monthAmount: 0,
    dayAmount: 0,
    yearAmount: 0,
    upgradeList: [],
  },

  lifetimes: {
    attached () {
      this.setData({
        isLogin: common.isLogin(),
      })
      this.loadMemberData()
    },
  },

  methods: {
    formatRemark20Date (remark20Str) {
      if (remark20Str && remark20Str.length === 14) {
        const year = remark20Str.substring(0, 4)
        const month = remark20Str.substring(4, 6)
        const day = remark20Str.substring(6, 8)
        return `${year}.${month}.${day}`
      }
      return ''
    },
    getMallCard (){
      mallCardGet().then(res => {
        if(res.m === 1) {
          this.setData({
            cardInfo: {
              ...res.d,
              Bonus: common.numSeparateFormat(res.d.Bonus || 0),
            },
          })
        }
      })
      return getUserInfo().then(res => {
        if(res.m === 1) {
          const expiryDate = res.d.Remark20
          this.setData({
            expiryDate: this.formatRemark20Date(expiryDate),
          })
        }
      })
    },
    // 加载会员数据
    async loadMemberData () {
      try {
        // 并行请求三个接口
        const [relegationRes, progressRes, expiredRes] = await Promise.all([
          this.getRelegationData(),
          this.getProgressData(), 
          this.getExpiredBounsData(),
          this.getMallCard(),
        ])

        // 更新数据
        this.updateMemberInfo(relegationRes, progressRes, expiredRes)
      } catch (error) {
        console.error('加载会员数据失败:', error)
        wx.showToast({
          title: '数据加载失败',
          icon: 'none',
        })
      }
    },

    // 获取保级金额数据
    async getRelegationData () {
      const res = await getRelegationDiffAmount({})
  
      if (res.d.bizCode === 1) {
        return res.d.data
      }
      throw new Error(res.msg || '获取保级金额失败')
    },

    
    // 获取升级进度数据
    async getProgressData () {
      const res = await getUpgradeProgress({})

      if (res.d.bizCode === 1) {
        return res.d.data
      }
      throw new Error(res.msg || '获取升级进度失败')
    },

    // 获取清零积分数据
    async getExpiredBounsData () {
      const res = await getUserExpiredBouns({})

      
      if (res.d.bizCode === 1) {
        return res.d.data
      }
      throw new Error(res.msg || '获取清零积分失败')
    },

    // 更新会员信息
    updateMemberInfo (relegationData, progressData, expiredData) {
      console.log(relegationData, progressData, expiredData)
      // 计算保级进度百分比
      const relegationProgress = (relegationData.amount && relegationData.relegationAmount 
        ? Math.min(100, Math.round((relegationData.amount / relegationData.relegationAmount) * 100))
        : 0) || 100
      const progressDataItem = progressData.list[0] || {}
      // 计算升级进度百分比 
      const upgradeProgress = 100 - (progressDataItem
        ? Math.min(100, Math.round((progressDataItem.diffYearAmount / progressDataItem.ruleYearAmount) * 100))
        : 0 || 0)

      this.setData({
        noUp: !progressDataItem.ruleYearAmount,
        // 当前金额和积分
        pointsValue: common.numSeparateFormat(relegationData.amount || 0),
        currentAmount: common.numSeparateFormat(relegationData.amount || 0),
        
        // 保级相关
        relegationAmount: common.numSeparateFormat(relegationData.relegationAmount || 0),
        relegationProgress: relegationProgress,
        
        // 升级相关
        yearAmount: common.numSeparateFormat(progressDataItem.diffYearAmount || 0),
        upgradeList: progressData.list || [],
        upgradeProgress: upgradeProgress,
        
        // 清零积分
        expiringPoints: common.numSeparateFormat(expiredData.Bonus || 0),
        
        
      })
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', common.numSeparateFormat(parseFloat((progressDataItem.ruleYearAmount - progressDataItem.diffYearAmount).toFixed(2))))
    },


    // 刷新数据
    onRefresh () {
      this.loadMemberData()
    },
  },
})
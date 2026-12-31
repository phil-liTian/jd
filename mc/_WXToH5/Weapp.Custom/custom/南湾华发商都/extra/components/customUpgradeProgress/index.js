import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getUpgradeCondition, getUserAndMallCard, getMemberCardConfig } from '../../apis/user'
import { getUpgradeConfig } from '../../apis/config'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      value: false,
      observer (value) {
        if (value) {
          this.loadUpgradeData()
        }
      },
    },
  },
  data: {
    show: false,
    nowGradeName: '',
    nextGradeName: '',
    primaryCondition: null,
    progressRate: 0,
    showPopup: false,
    conditionSubText: '',
    conditionDescText: '',
    bgColor: '#f7f7f7',
    hintText: '消费信息稍有延迟，如未及时更新，请稍后再试',
    arrowLeft: 0,
    tagLeft: 0,
  },
  lifetimes: {
    attached () {
      this.loadConfig()
    },
  },
  methods: {
    loadConfig () {
      getUpgradeConfig().then(cfg => {
        if (!cfg) return
        this.setData({
          bgColor: cfg.upgradeBgColor || '#f7f7f7',
          hintText: cfg.upgradeHintText || '消费信息稍有延迟，如未及时更新，请稍后再试',
        })
      }).catch(err => console.warn('[customUpgradeProgress] 配置读取失败', err))
    },
    loadUpgradeData () {
      Promise.all([
        getUpgradeCondition({ UID: common.getUid() }),
        getUserAndMallCard(),
        getMemberCardConfig(),
      ]).then(([res, cardRes, cardCfgRes]) => {
        console.log('%c [customUpgradeProgress] res.d =>', 'font-size:20px;color:#7a5943;', res?.d)
        console.log('%c [customUpgradeProgress] cardRes.d =>', 'font-size:20px;color:#7a5943;', cardRes?.d)
        console.log('%c [customUpgradeProgress] cardCfgRes.d =>', 'font-size:20px;color:#7a5943;', cardCfgRes?.d)
        if (!res || !res.d) return
        const condition = res.d

        // 通过 GetMemberCardConfig 的卡列表（CardLevel === nowGradeCode/nextGradeCode）反查卡级名称
        const cardList = Array.isArray(cardCfgRes?.d) ? cardCfgRes.d : []
        const findCardName = code => {
          if (code === undefined || code === null) return ''
          const item = cardList.find(c => String(c.Code) === String(code))
          return item ? item.Title : ''
        }
        const NowMemberCardName = findCardName(condition.nowGradeCode) || cardRes?.d?.CardTitle || ''
        const NextGradingMemberCardName = findCardName(condition.nextGradeCode) || condition.nextGradeName || condition.NextGradingMemberCardName || ''
        const nowGradeCode = condition.nowGradeCode
        const nextGradeCode = condition.nextGradeCode
        const isMaxLevel = !nextGradeCode || nextGradeCode === nowGradeCode

        // 与 raiders_c 保持一致：金额需 /100，并按 monitorPeriod 排序
        const GradeConditionList = (condition.gradeRuleConditionDTOs || [])
          .sort((a, b) => a.monitorPeriod - b.monitorPeriod)
          .map(n => {
            const needConsumeAmount = parseFloat((n.needConsumeAmount / 100).toFixed(2))
            const consumeAmount = parseFloat((n.consumeAmount / 100).toFixed(2))
            const totalAmount = parseFloat((needConsumeAmount + consumeAmount).toFixed(2))
            const progressRate = totalAmount ? Math.min(100, parseFloat((consumeAmount / totalAmount * 100).toFixed(1))) : 0
            const ConditionTitle = n.monitorPeriod === 1 ? '今日消费' : '自升级之日起一年内消费'
            const TagTitle = n.monitorPeriod === 1 ? '今日' : '年度'
            return { ...n, needConsumeAmount, consumeAmount, totalAmount, progressRate, unit: '元', ConditionTitle, TagTitle }
          })

        if (isMaxLevel || !GradeConditionList.length) {
          console.log('%c [customUpgradeProgress] 已达最高级', 'font-size:20px;color:#e74c3c;')
          // 已是最高级，显示100%进度
          this.setData({
            show: true,
            nowGradeName: NowMemberCardName,
            nextGradeName: '',
            progressRate: 100,
            conditionSubText: '',
            conditionDescText: '',
            tagLeft: 140, // 528/2 - 248/2 = 140，标签居中
            arrowLeftPercent: 50,
          })
          return
        }

        // 进度条默认展示「年度累计消费」进度（monitorPeriod !== 1）
        const item = GradeConditionList.find(n => n.monitorPeriod !== 1) || GradeConditionList[0]
        const progress = item.progressRate

        // 气泡文案使用「今日消费」条件（monitorPeriod === 1），与进度条(年度)刻意不同
        const tagCond = GradeConditionList.find(n => n.monitorPeriod === 1) || item
        const tagNeed = Math.max(0, parseFloat((tagCond.totalAmount - tagCond.consumeAmount).toFixed(2)))
        const tagNeedText = (Number.isInteger(tagNeed) ? String(tagNeed) : tagNeed.toFixed(2)).replace(/\B(?=(\d{3})+(?!\d))/g, ',')
        const primaryCondition = { ...tagCond, needConsumeAmount: tagNeed, needConsumeAmountText: tagNeedText }

        // 弹窗文案：年度在前、今日在后（monitorPeriod 降序），使用简短标题
        const popupList = [...GradeConditionList].sort((a, b) => b.monitorPeriod - a.monitorPeriod)
        const conditionSubText = `${popupList
          .map(n => {
            const nd = Math.max(0, parseFloat((n.totalAmount - n.consumeAmount).toFixed(2)))
            const ndText = (Number.isInteger(nd) ? String(nd) : nd.toFixed(2)).replace(/\B(?=(\d{3})+(?!\d))/g, ',')
            return `${n.TagTitle}再消费${ndText}元`
          })
          .join('/')}升级`
        const conditionDescText = popupList
          .map(n => `${n.ConditionTitle}满 ${n.totalAmount} 元`)
          .join(' / ')

        // 计算三角和标签位置
        // progress-track 宽度 528rpx，标签可超出左右各 60rpx
        const trackWidth = 528
        const overflowX = 60 // 标签可超出 progress-track 的距离
        const tagMinWidth = 248
        const arrowPos = progress / 100 * trackWidth // 三角固定位置：进度填充右边缘(rpx)
        
        // 标签可移动范围
        const minLeft = -overflowX
        const maxLeft = trackWidth + overflowX - tagMinWidth
        
        // 优先让三角在标签中间
        let tagLeft = arrowPos - tagMinWidth / 2
        
        // 边界限制
        tagLeft = Math.max(minLeft, Math.min(maxLeft, tagLeft))
        
        // 计算三角相对于标签的位置百分比，始终对准进度位置
        const arrowLeftPercent = ((arrowPos - tagLeft) / tagMinWidth) * 100

        this.setData({
          show: true,
          nowGradeName: NowMemberCardName || '',
          nextGradeName: NextGradingMemberCardName || '',
          primaryCondition,
          progressRate: progress,
          conditionSubText,
          conditionDescText,
          tagLeft,
          arrowLeftPercent,
        })
      }).catch(err => {
        console.warn('[customUpgradeProgress] 升级数据加载失败', err)
      })
    },

    onProgressTap () {
      this.setData({ showPopup: true })
    },

    onPopupClose () {
      this.setData({ showPopup: false })
    },
  },
})

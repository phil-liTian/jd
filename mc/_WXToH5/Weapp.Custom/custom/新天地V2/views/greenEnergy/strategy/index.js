const master = require('../../../utils/app/master.js')
import { getGreenConventionShopNameList, getGreenStrategyPage } from '../../../extra/apis/greenEnergy/greenEnergy'
import pageBehaviors from '../../../extra/behaviors/pageBehaviors'
Page(
  master.build({
    behaviors: [pageBehaviors],
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      list: [
        {
          title: '商户消费获得绿心',
          subTitle: '查看GreenPledge租户清单',
          content: '',
        },
        {
          title: 'iTIANDI积分兑换绿心',
          content: '',
        },
        {
          title: 'iTIANDI活动获得绿心',
          content: '',
        },
      ],
    },
    onLoad() {
      this.init()
    },
    async init() {
      return await Promise.all([this.getGreenConventionShopNameList(), this.getGreenStrategyPage()])
    },
    async getGreenStrategyPage() {
      return await getGreenStrategyPage().then(res => {
        if (res.d.data) {
          this.setData({
            ['list[2].content']: res.d.data?.activityStrategy,
            ['list[1].content']: res.d.data?.giftStrategy,
          })
        }
      })
    },
    async getGreenConventionShopNameList() {
      return await getGreenConventionShopNameList().then(res => {
        if (res.d.data) {
          this.setData({
            ['list[0].content']: res.d.data?.join('、'),
          })
        }
      })
    },
    changeStatus(e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        [`list[${index}].status`]: !this.data.list[index]?.status,
      })
    },
  }),
)

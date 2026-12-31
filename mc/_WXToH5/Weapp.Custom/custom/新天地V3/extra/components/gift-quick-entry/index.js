import { goRoutePage } from '../../../utils/route/route.js'

// 快捷入口默认配置：type 决定跳转逻辑，icon/text 为展示内容
const DEFAULT_ENTRY_LIST = [
  {
    type: '1',
    text: '停车缴费',
    icon: 'https://i1.mallcoo.cn/sp_mall/84b5nc22-a885-4739-845c-8122a90647e7.png',
  },
  {
    type: '2',
    text: '自主积分',
    icon: 'https://i1.mallcoo.cn/sp_mall/82bcn184-c27d-4ba1-bfba-53b5e5f433cc.png',
  },
  {
    type: '3',
    text: '在线客服',
    icon: 'https://i1.mallcoo.cn/sp_mall/8cb1n873-2c7d-4222-ae7f-4549d491bf02.png',
  },
]

Component({
  properties: {
    // 支持外部覆盖快捷入口列表
    entryList: {
      type: Array,
      value: DEFAULT_ENTRY_LIST,
    },
  },
  methods: {
    // 快捷入口跳转
    onEntryTap (e) {
      const type = e.currentTarget.dataset.type
      const app = getApp()
      const { domain, mallId } = app.globalData
      let url = ''
      switch (type) {
        case '1':
          url = `${domain}a/parking/${mallId}` // 停车缴费
          break
        case '2':
          url = `${domain}a/user/${mallId}/selfintegral` // 自助积分
          break
        case '3':
          url = '' // 在线客服
          break
      }
      if (url) {
        goRoutePage(url)
      }
    },
  },
})
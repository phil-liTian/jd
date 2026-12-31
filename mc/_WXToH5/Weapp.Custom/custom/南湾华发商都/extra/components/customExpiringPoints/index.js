import commonBehavior from '../commonBehavior'
import { getUserExpiredBonus, getMallCardUpCondition } from '../../apis/user'
import { getExpiringConfig } from '../../apis/config'

Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
      value: false,
      observer (value) {
        if (value) this.loadData()
      },
    },
  },
  data: {
    show: false,
    point: '',
    month: '',
    day: '',
    time: '',
    jifen: '积分',
    btnLink: '',
  },
  lifetimes: {
    attached () {
      this.setData({ jifen: getApp().globalData.jifen || '积分' })
    },
  },
  methods: {
    loadData () {
      console.log('%c [customExpiringPoints] loadData 开始', 'font-size:20px;color:#7a5943;')
      Promise.all([
        getExpiringConfig(),
        getMallCardUpCondition(),
        getUserExpiredBonus(),
      ]).then(([cfg, v2Res, bonusRes]) => {
        console.log('%c [customExpiringPoints] v2Res.d =>', 'font-size:20px;color:#7a5943;', JSON.stringify(v2Res?.d))
        console.log('%c [customExpiringPoints] bonusRes.d =>', 'font-size:20px;color:#7a5943;', JSON.stringify(bonusRes?.d))

        const tips = v2Res?.d?.ExpiredBounsTips || bonusRes?.d?.ExpiredBounsTips || ''
        console.log('%c [customExpiringPoints] tips =>', 'font-size:20px;color:#7a5943;', tips)

        const jifen = getApp().globalData.jifen || '积分'
        const btnLink = cfg?.expiringLink?.Url || (cfg?.expiringLink ? cfg.expiringLink : '')

        if (!tips) {
          console.log('%c [customExpiringPoints] tips 为空，展示 0 积分兜底', 'font-size:20px;color:#27ae60;')
          this.setData({ show: true, point: '0', month: '12', day: '31', time: '', jifen, btnLink })
          return
        }

        const pointMatch = tips.match(new RegExp(`\\d+${jifen}`))
        const point = pointMatch ? pointMatch[0].match(/\d+/)?.[0] : null
        console.log('%c [customExpiringPoints] point =>', 'font-size:20px;color:#7a5943;', point)
        if (!point) {
          console.log('%c [customExpiringPoints] 退出: point 未匹配', 'font-size:20px;color:#e74c3c;')
          return
        }

        let month, day, time
        if (point === '0') {
          month = '12'
          day = '31'
          time = ''
        } else {
          const dateMatch = tips.match(/(\d+)月(\d+)日(?:\s*(\d{2}:\d{2}:\d{2}))?/)
          console.log('%c [customExpiringPoints] dateMatch =>', 'font-size:20px;color:#7a5943;', dateMatch)
          if (!dateMatch) {
            console.log('%c [customExpiringPoints] 退出: 日期未匹配', 'font-size:20px;color:#e74c3c;')
            return
          }
          month = dateMatch[1]
          day = dateMatch[2]
          time = dateMatch[3] || ''
        }

        console.log('%c [customExpiringPoints] 显示 =>', 'font-size:20px;color:#27ae60;', `您有 ${point} ${jifen}将在 ${month}月${day}日${time ? ` ${time}` : ''} 过期`)
        this.setData({ show: true, point, month, day, time, jifen, btnLink })
      }).catch(err => {
        console.log('%c [customExpiringPoints] 数据加载失败', 'font-size:20px;color:#e74c3c;', err)
      })
    },
    onBtnTap () {
      if (this.data.btnLink) {
        this.gotoPage({ currentTarget: { dataset: { url: this.data.btnLink } } })
      }
    },
  },
})

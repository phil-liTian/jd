import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
const baseBehavior = require('../../../utils/behavior/baseBehavior')
import { getMemberProfileV3 } from '../../apis/user'
import { getMainMall } from '../../extraUtils/getMall'
import '../../extraUtils/polyfill'
import { getMallExtentionConfig } from '../../apis/common'
const processLevelList = ['#B0B0B0', '#7e7c77', '#efcb94', '#d47d60', '#86aad8', '#5cb082']

Component({
  behaviors: [commonBehavior, baseBehavior],
  properties: {
    UnReadNoticeCount: {
      type: Number,
    },
    currentMall: {
      type: Object,
    },
    userInfo: {
      type: Object,
      observer (value) {
        this.setData({
          isLogin: !!value?.Mobile,
        })
        if (common.isLogin() && !this.data.getData) {
          this.data.getData = true
          this.getMemberProfileV3()
          this.setMainMall()
        }
      },
    },
  },
  data: {
    ...(function () {
      const { statusBarHeight, domain, mallId } = getApp().globalData
      return {
        nowDate: common.dateFormat(new Date(), 'yyyy年M月d日'),
        pointsList: `${domain}a/custom/${mallId}/HL/PointWaitReview`,
        navbarHeight: statusBarHeight + 44,
        subscribeMessageConfig: [
          {
            msgkey: 203,
            template: null,
          },
        ],
      }
    })(),
  },

  methods: {

    setMainMall () {
      getMainMall().then(mainMall => {
        this.setData({
          mainMall,
        })
      }).catch(res => {
        common.showToast(res?.e || '网络错误，请稍后重试')
      })

    },
    initCanvas (process, keepProcess) {
      wx.createSelectorQuery()
        .in(this)
        .select('#processBar')
        .fields({ node: true, size: true }, res => {
          const { width, height, node: canvas } = res
          const ctx = canvas.getContext('2d')
          const dpr = wx.getSystemInfoSync().pixelRatio
          canvas.width = width * dpr
          canvas.height = height * dpr
          ctx.scale(dpr, dpr)
          this.render(canvas, ctx, width / 335, process, keepProcess)
        })
        .exec()
    },
    render (canvas, ctx, ratio, process, keepProcess) {
      const lineWidth = 12 * ratio
      const r = 130 * ratio
      ctx.save()
      ctx.beginPath()
      ctx.lineWidth = lineWidth
      ctx.lineCap = 'round'
      ctx.strokeStyle = '#135455'
      ctx.shadowOffsetX = 0
      ctx.shadowOffsetY = 2
      ctx.shadowBlur = 4
      ctx.shadowColor = 'rgba(0, 0, 0, 0.15)'
      const cx = r + lineWidth - 2 * ratio + 27.5 * ratio
      const cy = r + lineWidth + 12 * ratio
      ctx.arc(cx, cy, r, Math.PI, Math.PI * 2)
      ctx.stroke()
      // 画弧线
      this.sector(ctx, cx, cy, r, Math.PI, process)
      ctx.restore()
      // 画保级
      if (keepProcess && keepProcess <= 100) {
        ctx.save()
        ctx.beginPath()
        const angle = keepProcess / 100 * Math.PI
        const tx = keepProcess <= 50 ? r * Math.cos(angle) : -r * Math.cos(Math.PI - angle)
        ctx.translate(cx - 5 - tx + lineWidth / 2 - 2, cy - 5 - r * Math.sin(angle) + lineWidth / 2)
        ctx.rotate(angle)
        ctx.moveTo(-12, 0)
        ctx.lineTo(12, 0)
        ctx.strokeStyle = '#fff'
        ctx.lineWidth = 1
        ctx.stroke()  // 绘制线条
        // 保级文字
        ctx.restore()
        ctx.translate(cx - 5 - tx, cy - 5 - r * Math.sin(angle))
        ctx.fillStyle = '#fff'
        ctx.font = '12px Arial' // 设置字体样式和大小
        let [tX, tY] = [-24 * ratio - lineWidth, 12 * ratio - (100 * keepProcess / 100)]
        if (keepProcess > 35 && keepProcess < 70) {
          tY = -12 * ratio + 3
          tX = -12 * ratio + 5
        }
        if ((keepProcess >= 70 && keepProcess <= 90) || (keepProcess < 10)) {
          tX = lineWidth + 10
          tY = 12 * ratio
        }
        ctx.fillText('保级', tX, tY)
        ctx.restore()
      }

      // if(keepProcess && keepProcess <= 100) {
      //   const image = canvas.createImage()
      //   image.src = 'https://i1.mallcoo.cn/sp_mall/7ei73cb0-a94e-4588-839e-88c43b6d8129.png'
      //   image.onload = () => {
      //     ctx.save()
      //     const angle = keepProcess / 100 * Math.PI
      //     const tx = keepProcess <= 50 ? r * Math.cos(angle) : -r * Math.cos(Math.PI - angle)
      //     ctx.translate(cx - 5 - tx, cy - 5 - r * Math.sin(angle))
      //     ctx.drawImage(image, 0,0, 10, 10)
      //     // 绘制保级
      //     ctx.fillStyle = '#fff'
      //     ctx.font = '12px Arial' // 设置字体样式和大小
      //     let [tX, tY] = [-24 * ratio - lineWidth + 5,12 * ratio - 5]
      //     if(keepProcess > 35 && keepProcess < 70) {
      //       tY = -12 * ratio + 3
      //       tX = -12 * ratio + 5
      //     }
      //     if((keepProcess >= 70 && keepProcess <= 90 ) || (keepProcess < 10)) {
      //       tX = lineWidth + 5
      //     }
      //     ctx.fillText('保级', tX, tY)
      //     ctx.restore()
      //   }
      // }
    },
    sector (ctx, cx, cy, r, startAngle, pro) {
      const process = Math.min(pro, 100)
      if (process === 0) {
        return
      }
      const { TierCode } = this.data
      ctx.beginPath()
      ctx.strokeStyle = processLevelList[TierCode === '000000000' ? 0 : Math.max(0, Math.min(5, TierCode.at(-1)))]
      ctx.lineCap = 'round'
      ctx.arc(cx, cy, r, startAngle, Math.PI * (1 + process / 100))
      ctx.stroke()
    },

    getMemberProfileV3 () {
      Promise.all([getMemberProfileV3(), getMallExtentionConfig({
        ConfigKey: 'Custom_HL_KeepTire_config',
        MallId: 10000,
      })]).then(([res, configRes]) => {
        if (!res.d) {
          return
        }
        const configList = JSON.parse(configRes.d.ConfigValue || {})
        const reg = /(\d{4})\-(\d{2})\-(\d{2})/
        let { ValidityPeriod, AvailablePoints, UpgradeValue, CurrentTierConsume, NextTierName, TierName, KeepTierValue, TierCode, FullName } = res.d.MemberProfile || {}

        const { MemberCardList } = res.d
        const needValue = UpgradeValue + CurrentTierConsume
        const isGreenCard = (TierCode === '100000005' || TierCode === '100000006')
        const isBlurCard = TierCode === '100000004'
        /* 是否是保级年 */
        const isKeepYear = ValidityPeriod && common.dateFormat(ValidityPeriod.replace('-', '/'), 'yyyy') === common.dateFormat(new Date(), 'yyyy')
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', isGreenCard)
        if (isBlurCard && isKeepYear) {
          KeepTierValue = Math.max(parseFloat((configList[TierCode] - CurrentTierConsume).toFixed(2)), 0)
          // KeepTierValue = parseFloat((configList[TierCode] - CurrentTierConsume).toFixed(2))
        }

        this.setData({
          TierCode,
          KeepTierValue,
          UpgradeValue,
          CurrentTierConsume,
          NextTierName,
          TierName,
          userName: FullName,
          AvailablePoints,
          validityPeriod: ValidityPeriod?.replace(reg, '$1年$2月$3日'),
          needValue,
          isGreenCard,
          isBlurCard,
          ValidityPeriod,
          isKeepYear,
          cardInfo: MemberCardList.find(n => n.Code === TierCode),
        }, () => {
          let process = CurrentTierConsume / needValue * 100
          let keepProcess = KeepTierValue && (KeepTierValue + CurrentTierConsume) / needValue * 100 || 0
          /* 如果不是保级年且是蓝宝会员 或者是绿宝 */
          if (isGreenCard || (!isKeepYear && isBlurCard)) {
            process = 100
            keepProcess = 0
          }
          if (keepProcess === 0 && isKeepYear && configList[TierCode]) {
            keepProcess = configList[TierCode] / needValue * 100
          }
          /* 是蓝卡保级年未保级 */
          if (isBlurCard && isKeepYear && KeepTierValue) {
            process = CurrentTierConsume / configList[TierCode] * 100
          }
          /* 是蓝卡保级年已保级 */
          if (isBlurCard && isKeepYear && !KeepTierValue) {
            process = 100
          }
          this.initCanvas(process, !isKeepYear || (isBlurCard || isGreenCard) ? 0 : keepProcess)
        })

      })
    },
    gotoAuth () {
      common.goAuthPage()
    },
    openQrCode () {
      this.triggerEvent('openQrCode')
    },
    showMallExplain () {
      this.selectComponent('#mallExplain').showHandler()
    },
  },
})

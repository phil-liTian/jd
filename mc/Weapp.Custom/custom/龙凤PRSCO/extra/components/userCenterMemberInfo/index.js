// userCenterMemberInfo component
import behavior from '../commonBehavior.js'
import common from '../../../utils/common'
import { getUserAndMallCard2 } from '../../apis/common'
import { getUnreadMessageCount } from '../../apis/msg'
import { mallCardGet, getUserInfo } from '../../apis/userApi'
import { getMyCouponCount } from '../../apis/coupon'
import {
  getMallCardUpCondition,
  getConsumeAmonutSum,
  getNewMallCardPreDeCondition
} from '../../apis/user.js'
import { getPageUrl } from '../../extraUtils/extraUtils'

Component({
  behaviors: [behavior],
  data: {
    ...getPageUrl([
      { pre: 'user', name: 'center', next: 'center' },
      { pre: 'user', name: 'info', next: 'info' },
      { pre: 'user', name: 'cardinfo', next: 'cardinfo' },
      { pre: 'coupon', name: 'coupon', next: '' },
      { pre: 'user', next: 'Point/List', name: 'pointDetail' },
      { pre: 'user', next: 'Notice/List', name: 'messageList' },
      { pre: 'user', name: 'raiders', next: 'Right/Privilege' },
    ]),
    isLogin: false, // 登录状态
    userInfo: null, // 用户信息
    cardInfo: null, // 会员卡信息
    couponCount: 0, // 优惠券数量
    UnReadNoticeCount: 0, // 未读消息数
    upConditionItem: null, // 升级条件
    NextMemberCardName: '', // 下一等级名称
    process: 0, // 进度百分比
    yearConsumeAmount: 0, // 年度消费金额
    item1: null, // 今日消费条件
    item2: null, // 年度消费条件
    conditionType: 1, // 条件类型(1:升级 2:保级)
  },

  lifetimes: {
    attached () {
      // 组件实例进入页面节点树时执行
    },
  },

  ready () {
    const isLogin = common.isLogin()
    this.setData({
      isLogin,
    })
    if (isLogin) {
      this.init()
    }
  },

  methods: {
    goAuthPage: function () {
      let pageUrl = this.pageUrl
      common.goAuthPage(pageUrl)
    },
    // 初始化数据获取
    init () {
      this.getUserAndMallCard2()
      this.getMyCouponCount()
      this.getUnreadMessageCount()
      this.getMallCardUpCondition()
      this.getYearConsumeAmount()
    },

    // 获取用户和会员卡基本信息
    getUserAndMallCard2 () {
      Promise.all([getUserAndMallCard2(), mallCardGet(), getUserInfo()])
        .then(([res1, res2, res3]) => {
          this.setData({
            userInfo: {
              ...res1.d,
              ...res2.d,
              ...res3.d,
              CardPhoto: common.formatImgUrl(res1.d?.CardPhoto),
            },
            ...getPageUrl([
   
              { pre: 'user', name: 'raiders', next: `Right/Privilege?level=${res2.d.CardLevel + 1}`},
            ]),
          })
   
        })
        .catch(err => {
          console.error('获取用户信息失败:', err)
        })
    },

    // 获取优惠券数量
    getMyCouponCount () {
      getMyCouponCount({
        SearchType: 1,
      })
        .then(res => {
          let couponCount = res.d
          this.setData({
            couponCount,
          })
        })
        .catch(err => {
          console.error('获取优惠券数量失败:', err)
        })
    },

    // 获取未读消息数
    getUnreadMessageCount () {
      if (!common.isLogin()) {
        return
      }
      getUnreadMessageCount()
        .then(res => {
          if (res.d) {
            this.setData({
              UnReadNoticeCount: res.d.count,
            })
          }
        })
        .catch(err => {
          console.error('获取未读消息数失败:', err)
        })
    },

    // 获取会员升级条件
    getMallCardUpCondition () {
      getMallCardUpCondition()
        .then(res => {
          const { GradeConditionList, NextMemberCardName } = res.d
          const item = GradeConditionList?.find(
            n => n.ConditionTitle === '自升级之日起一年内消费'
          )
          const item2 = GradeConditionList?.find(
            n => n.ConditionTitle === '今日消费'
          )
          const item3 = GradeConditionList?.find(
            n => n.ConditionTitle === '本月消费' || n.ConditionTitle === '当月消费'
          )
          if (item2) {
            item2.needValue = parseFloat(
              (item2.ConditionNumberValue - item2.CurrentValue).toFixed(2)
            )
          }
          if (item3) {
            item3.needValue = parseFloat(
              (item3.ConditionNumberValue - item3.CurrentValue).toFixed(2)
            )
          }
          if (item) {
            item.needValue = parseFloat(
              (item.ConditionNumberValue - item.CurrentValue).toFixed(2)
            )
            const process = item.ConditionNumberValue
              ? (item.CurrentValue / item.ConditionNumberValue) * 100
              : 0
            this.initCanvas(process)
            this.setData({
              upConditionItem: item2,
              NextMemberCardName,
              process,
              item2: item,
              item1: item2,
              item3: item3,
            })
          } else {
            this.initCanvas(100)
            // this.getNewMallCardPreDeCondition()
          }
        })
        .catch(err => {
          console.error('获取会员升级条件失败:', err)
        })
    },

    // 获取新会员卡预定条件(保级)
    getNewMallCardPreDeCondition () {
      getNewMallCardPreDeCondition()
        .then(res => {
          const {
            MallCardPreDeDetailList,
            MallCardConditionValue,
            ConditionValue,
            TitleBefore,
          } = res.d.data || {}
          const item =
            MallCardPreDeDetailList?.[MallCardPreDeDetailList?.length - 1]
          const process = ConditionValue
            ? (MallCardConditionValue / item.ConditionValue) * 100
            : 0

          if (item) {
            item.needValue = parseFloat(
              (item.ConditionValue - MallCardConditionValue).toFixed(2)
            )

            this.setData({
              conditionType: 2,
              item2: item,
              upConditionItem: {
                ConditionTitle: item.Remark.split('金额')[0],
                ConditionNumberValue: item.ConditionValue,
                CurrentValue: MallCardConditionValue,
                needValue: parseFloat(
                  (item.ConditionValue - MallCardConditionValue).toFixed(2)
                ),
              },
              process,
              NextMemberCardName: TitleBefore,
            })
            this.initCanvas(process)
          }
        })
        .catch(err => {
          console.error('获取新会员卡预定条件失败:', err)
        })
    },

    // 获取年度消费金额
    async getYearConsumeAmount () {
      try {
        const res = await getConsumeAmonutSum()

        if (res.d) {
          this.setData({
            yearConsumeAmount: res.d.ConsumeAmountSum,
          })
        }
      } catch (error) {
        console.error('获取年度消费金额失败:', error)
      }
    },

    // 初始化Canvas进度条
    initCanvas (process) {
      wx.createSelectorQuery()
        .in(this)
        .select('#processBar')
        .fields({ node: true, size: true }, res => {
          if (!res) return

          const { width, height, node: canvas } = res
          const ctx = canvas.getContext('2d')
          const dpr = wx.getSystemInfoSync().pixelRatio

          // 设置canvas实际尺寸,考虑DPI
          canvas.width = width * dpr
          canvas.height = height * dpr
          ctx.scale(dpr, dpr)

          this.render(canvas, ctx, process)
        })
        .exec()
    },

    // 渲染函数
    render (canvas, ctx, process) {
      const dpr = wx.getSystemInfoSync().pixelRatio
      const canvasWidth = canvas.width / dpr
      const canvasHeight = canvas.height / dpr

      // SVG原始尺寸
      const svgW = 645.273
      const svgH = 175.738
      const scaleX = canvasWidth / svgW
      const scaleY = canvasHeight / svgH

      // 绘制背景（30%透明度）
      this.drawArcShape(ctx, scaleX, scaleY, 'rgba(165, 137, 91, 0.5)')

      // 根据进度绘制已完成部分
      const clampedProcess = Math.min(Math.max(process || 0, 0), 100)
      if (clampedProcess > 0) {
        this.drawProgressArc(
          ctx,
          scaleX,
          scaleY,
          '#402c2357',
          clampedProcess / 100
        )
      }
    },

    // 在贝塞尔曲线上取点
    bezierPoint (p0, p1, p2, p3, t) {
      const mt = 1 - t
      return [
        mt * mt * mt * p0[0] +
          3 * mt * mt * t * p1[0] +
          3 * mt * t * t * p2[0] +
          t * t * t * p3[0],
        mt * mt * mt * p0[1] +
          3 * mt * mt * t * p1[1] +
          3 * mt * t * t * p2[1] +
          t * t * t * p3[1],
      ]
    },

    // 根据进度绘制已完成的弧形
    drawProgressArc (ctx, scaleX, scaleY, color, progress) {
      // 外弧从左到右，只含主弧3段（不含右侧封口弧）
      const outerSegs = [
        [
          [0, 175.738],
          [14.642, 153.16],
          [31.742, 131.924],
          [51.227, 112.439],
        ],
        [
          [51.227, 112.439],
          [123.727, 39.939],
          [220.108, 0],
          [322.637, 0],
        ],
        [
          [322.637, 0],
          [425.165, 0],
          [521.546, 39.939],
          [594.047, 112.439],
        ],
      ]
      // 内弧从左到右，只含主弧3段（不含右侧封口弧）
      const innerSegs = [
        [
          [0, 175.738],
          [14.381, 175.738],
          [27.942, 169.106],
          [36.883, 157.855],
        ],
        [
          [36.883, 157.855],
          [103.683, 73.544],
          [206.957, 19.373],
          [322.637, 19.373],
        ],
        [
          [322.637, 19.373],
          [438.317, 19.373],
          [542.149, 73.842],
          [608.949, 158.563],
        ],
      ]
      // 右侧封口弧（外弧端→底部右端）
      const outerCapSeg = [
        [594.047, 112.439],
        [613.531, 131.924],
        [630.632, 153.16],
        [645.273, 175.738],
      ]
      // 右侧封口弧（内弧端→底部右端）
      const innerCapSeg = [
        [608.949, 158.563],
        [617.518, 169.404],
        [630.557, 175.738],
        [644.379, 175.738],
      ]

      const steps = 60

      // 采样外弧和内弧主弧
      const outerPts = this.sampleBezierSegments(outerSegs, steps)
      const innerPts = this.sampleBezierSegments(innerSegs, steps)

      // 采样右侧封口弧（外弧侧和内弧侧）
      const outerCapPts = []
      const innerCapPts = []
      for (let i = 0; i <= steps; i++) {
        const t = i / steps
        outerCapPts.push(
          this.bezierPoint(
            outerCapSeg[0],
            outerCapSeg[1],
            outerCapSeg[2],
            outerCapSeg[3],
            t
          )
        )
        innerCapPts.push(
          this.bezierPoint(
            innerCapSeg[0],
            innerCapSeg[1],
            innerCapSeg[2],
            innerCapSeg[3],
            t
          )
        )
      }

      // 拼接完整外弧 = 主弧 + 外侧封口弧（跳过封口弧第一个点，避免重复）
      const fullOuterPts = outerPts.concat(outerCapPts.slice(1))
      // 拼接完整内弧 = 主弧 + 内侧封口弧（跳过封口弧第一个点，避免重复）
      const fullInnerPts = innerPts.concat(innerCapPts.slice(1))

      // 计算完整外弧累积弧长
      const outerLens = this.calcAccumLengths(fullOuterPts)
      const outerTotalLen = outerLens[outerLens.length - 1]

      // 计算完整内弧累积弧长
      const innerLens = this.calcAccumLengths(fullInnerPts)
      const innerTotalLen = innerLens[innerLens.length - 1]

      // 外弧和内弧按同一进度截断
      const outerCutIdx = this.findCutIndex(outerLens, progress * outerTotalLen)
      const innerCutIdx = this.findCutIndex(innerLens, progress * innerTotalLen)

      ctx.save()
      ctx.scale(scaleX, scaleY)
      ctx.beginPath()

      // 1. 外弧（从左到截断点）
      ctx.moveTo(fullOuterPts[0][0], fullOuterPts[0][1])
      for (let i = 1; i <= outerCutIdx; i++) {
        ctx.lineTo(fullOuterPts[i][0], fullOuterPts[i][1])
      }

      // 2. 连接外弧截断点到内弧截断点
      ctx.lineTo(fullInnerPts[innerCutIdx][0], fullInnerPts[innerCutIdx][1])

      // 3. 内弧反向回到左端
      for (let i = innerCutIdx - 1; i >= 0; i--) {
        ctx.lineTo(fullInnerPts[i][0], fullInnerPts[i][1])
      }

      ctx.closePath()
      ctx.fillStyle = color
      ctx.fill()
      ctx.restore()
    },

    // 将多段贝塞尔曲线采样为点序列
    sampleBezierSegments (segments, steps) {
      const points = []
      for (let s = 0; s < segments.length; s++) {
        const seg = segments[s]
        const start = s === 0 ? 0 : 1
        for (let i = start; i <= steps; i++) {
          const t = i / steps
          points.push(this.bezierPoint(seg[0], seg[1], seg[2], seg[3], t))
        }
      }
      return points
    },

    // 计算点序列的累积弧长
    calcAccumLengths (points) {
      const lens = [0]
      for (let i = 1; i < points.length; i++) {
        const dx = points[i][0] - points[i - 1][0]
        const dy = points[i][1] - points[i - 1][1]
        lens.push(lens[i - 1] + Math.sqrt(dx * dx + dy * dy))
      }
      return lens
    },

    // 根据目标弧长找到截断索引
    findCutIndex (lens, targetLen) {
      for (let i = 1; i < lens.length; i++) {
        if (lens[i] >= targetLen) return i
      }
      return lens.length - 1
    },

    // 绘制完整月牙形弧线（用于背景）
    drawArcShape (ctx, scaleX, scaleY, color) {
      ctx.save()
      ctx.scale(scaleX, scaleY)
      ctx.beginPath()
      ctx.moveTo(594.047, 112.439)
      ctx.bezierCurveTo(521.546, 39.939, 425.165, 0, 322.637, 0)
      ctx.bezierCurveTo(220.108, 0, 123.727, 39.939, 51.227, 112.439)
      ctx.bezierCurveTo(31.742, 131.924, 14.642, 153.16, 0, 175.738)
      ctx.lineTo(0, 175.738)
      ctx.bezierCurveTo(14.381, 175.738, 27.942, 169.106, 36.883, 157.855)
      ctx.bezierCurveTo(103.683, 73.544, 206.957, 19.373, 322.637, 19.373)
      ctx.bezierCurveTo(438.317, 19.373, 542.149, 73.842, 608.949, 158.563)
      ctx.bezierCurveTo(617.518, 169.404, 630.557, 175.738, 644.379, 175.738)
      ctx.lineTo(645.273, 175.738)
      ctx.bezierCurveTo(630.632, 153.16, 613.531, 131.924, 594.047, 112.439)
      ctx.closePath()
      ctx.fillStyle = color
      ctx.fill()
      ctx.restore()
    },

    // 跳转登录页面
    gotoLogin () {
      let url = this.pageUrl || this.data.centerUrl
      common.goAuthPage(url)
    },

    // 打开会员码
    openQrcode () {
      this.triggerEvent('openQrCode')
    },
  },
})

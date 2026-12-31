import commonBehavior from '../commonBehavior.js'
import {mallCardGet} from '../../apis/userApi'
import common from '../../../utils/common'
import {getPageUrl} from '../../extraUtils/extraUtils'
import {getNewMallCardPreDeCondition, getMallCardUpCondition, getConsumeAmonutSum } from '../../apis/user.js'
Component({
  behaviors: [commonBehavior],
  
  properties: {
   
  },

  data: {
    ...getPageUrl([
      {pre: 'user', name: 'raiders', next: 'right/raiders'},
 
    ]),
    // 组件内部数据
  },

  lifetimes: {
   
  },
  ready (){
    const isLogin = common.isLogin() 
    this.setData({
      isLogin,
    })
    if(isLogin) {
      this.init()
    }
  },

  methods: {
    init () {
      this.mallCardGet()
      this.getMallCardUpCondition()
      this.getYearConsumeAmount()
    },
    getMallCardUpCondition () {
      getMallCardUpCondition().then(res => {
        const {GradeConditionList, NextMemberCardName} = res.d
        const item = GradeConditionList?.find(n => n.ConditionTitle === '自升级之日起一年内消费')
        const item2 = GradeConditionList?.find(n => n.ConditionTitle === '今日消费')
        if(item) {
          item.needValue = parseFloat((item.ConditionNumberValue - item.CurrentValue).toFixed(2))
          if(item2) {
            item2.needValue = parseFloat((item2.ConditionNumberValue - item2.CurrentValue).toFixed(2))
          }
          const process = item.ConditionNumberValue ? item.CurrentValue / item.ConditionNumberValue * 100 : 0
          this.setData({
            upConditionItem: item2,
            NextMemberCardName,
            process,
            item2: item,
            item1: item2,
          })
          this.initCanvas(process)
        }else {
          this.getNewMallCardPreDeCondition()
        }
      })
    },
    getNewMallCardPreDeCondition () {
      getNewMallCardPreDeCondition().then(res => {
        const {MallCardPreDeDetailList, MallCardConditionValue, ConditionValue, TitleBefore} = res.d.data || {}
        const item = MallCardPreDeDetailList?.[MallCardPreDeDetailList?.length - 1]
        const process = ConditionValue ? MallCardConditionValue / item.ConditionValue * 100 : 0
        if(item) {
          if(item) {
            item.needValue = parseFloat((item.ConditionValue - MallCardConditionValue).toFixed(2))
          }
          this.setData({
            type: 2,
            item2: item,
            upConditionItem: {
              ConditionTitle: item.Remark.split('金额')[0],
              ConditionNumberValue: item.ConditionValue,
              CurrentValue: MallCardConditionValue,
              needValue: parseFloat((item.ConditionValue - MallCardConditionValue).toFixed(2)),
            },
            process,
            NextMemberCardName: TitleBefore,
          })
          this.initCanvas(process)
        }
      })
    },
    async mallCardGet () {
      const res = await mallCardGet()
      this.setData({
        cardInfo: res.d,
      })
   
    },

    // 初始化canvas
    initCanvas (process) {
      wx.createSelectorQuery()
        .in(this)
        .select('#processBar')
        .fields({ node: true, size: true }, res => {
          if (!res) return
          
          const { width, height, node: canvas } = res
          const ctx = canvas.getContext('2d')
          const dpr = wx.getSystemInfoSync().pixelRatio
          
          // 设置canvas实际尺寸，考虑DPI
          canvas.width = width * dpr
          canvas.height = height * dpr
          ctx.scale(dpr, dpr)
          
          // 计算比例（基于参考代码的335宽度）
          const ratio = width / 1200
          
          this.render(canvas, ctx, ratio, process)
        })
        .exec()
    },

    // 渲染函数
    render (canvas, ctx, ratio, process) {
      const lineWidth = 4 * ratio
      const r = 600 * ratio
      
      // 计算中心点
      const cx = r + 2 * ratio
      const cy = r + 2 * ratio
      
      // 绘制100%进度背景（灰色 #f2f2f2）
      ctx.save()
      ctx.beginPath()
      ctx.lineWidth = lineWidth
      ctx.lineCap = 'round'
      ctx.strokeStyle = '#f2f2f2'
      // 使用指定的角度范围：-0.195π到0.195π
      ctx.arc(cx, cy, r, -(0.195 + 1 / 2) * Math.PI, (0.195 - 1 / 2) * Math.PI)
      ctx.stroke()
      ctx.restore()
      
      // 绘制80%进度（深灰色 #191919）
      this.sector(ctx, cx, cy, r, -(0.195 + 1 / 2) * Math.PI, process, ratio)
    },

    // 绘制扇形进度
    sector (ctx, cx, cy, r, startAngle, pro, ratio) {
      const process = Math.min(pro, 100)
      if (process === 0) {
        return
      }
      
      ctx.save()
      ctx.beginPath()
      ctx.strokeStyle = '#191919'
      ctx.lineCap = 'round'
      ctx.lineWidth = ratio * 4
      
      // 计算结束角度：从startAngle(-0.195π)开始，总范围0.39π
      const totalAngle = 0.39 * Math.PI // 总角度范围
      const endAngle = startAngle + (totalAngle * process / 100)
      
      ctx.arc(cx, cy, r, startAngle, endAngle)
      // ctx.arc(cx, cy, r, -2 * Math.PI / 4  , 0 )
      ctx.stroke()
      ctx.restore()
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
  },
})
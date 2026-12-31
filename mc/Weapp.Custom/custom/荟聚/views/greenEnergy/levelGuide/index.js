import master from '../../../utils/app/master'
import styleBehavior from '../behavirs/style'
import {renderLevelGuide} from '../utils/drawProcessCircle'
Page(master.build({
  behaviors: [styleBehavior],
  data: {
    treeSaplingModelList: [],
  },

  async onLoad () {
    await this.getThemeConfig(1)
    await Promise.all([this.getEnergyTreeConfig(), this.getUserEnergyInfo(true)])
    await this.setCurrentLevel()
    this.initCanvas()
  },

  initCanvas () {
    wx.createSelectorQuery()
      .in(this)
      .select('#processCanvas')
      .fields({ node: true, size: true }, res => {
        const { width, height, node: canvas } = res || {}
        if (!canvas) {
          return
        }
        const ctx = canvas.getContext('2d')
        const dpr = wx.getSystemInfoSync().pixelRatio
        canvas.width = width * dpr
        canvas.height = height * dpr
        ctx.scale(dpr, dpr)
        
        renderLevelGuide.call(this, 0.33 * this.data.currentStep + 0.15, ctx, width / 750, {
          isMax: this.data.isMax,
        })
      })
      .exec()
  },
}))





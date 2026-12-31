/*
 * @Author: phil
 * @Date: 2025-06-30 16:26:24
 */
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(
  master.build({
    data: {
      bottomHeight:0,
      tabs:['物品认领','失物登记'],
      currentTab:0,
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    },
    onLoad (option){

      const tab = option.tab ?? 1
        this.setData({
          currentTab:tab
        })
      this.safeAreaHandle()
    },
   
    async safeAreaHandle () {
      let { screenHeight, pixelRatio, safeArea: { bottom } } = await wx.getWindowInfo()
      this.setData({
        bottomHeight: (screenHeight - bottom) * pixelRatio,
      })
    },
    changeTab (e) {
      const index = e.currentTarget.dataset.index
      common.saAddEventArg({
        eventarg: ['806df1', '79a065'][index]
      })
      
      this.setData({
        currentTab: index,
      })
    },
  })
)

/*
 * @Author: your name
 * @Date: 2022-01-26 15:04:43
 * @LastEditTime: 2022-02-16 20:44:47
 * @LastEditors: lqiao
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\monthly-rule\index.ts
 */
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const headBarHeight = getApp().globalData.statusBarHeight + 44
const scrollHeight = getApp().globalData.windowHeight
import { getParkConfig } from '../../extra/extraUtils/extraUtils'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/wyyzc/monthlyRule',
        _signid: 0,
        _tit: '包月规则',
      },
      scrollHeight: scrollHeight,
      headBarHeight: headBarHeight,
      monthlyExplain: ''
    },
    onLoad: async function(option) {
      const parkConfig = await getParkConfig()
      this.setData({
        monthlyExplain: parkConfig.monthlyExplain || ''
      })
    },
    onReady: function() {},
    backRoute() {
      wx.navigateBack()
    }
  }),
)

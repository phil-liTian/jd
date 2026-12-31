const master = require('../../../utils/app/master.js')
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'

Page(master.build({
  data: {
    pointList: [], //无感积分入口（CMS 配置「Self service points/module4」：module4ele0 图片 + linkConfig.url 跳转链接）
  },

  //无感积分入口配置：读取 CMS「Self service points/module4」，与 selfintegralhome getConfig 同样走 getDataByTemplate
  //接口返回每个元素的 module4ele0 为卡片图片、linkConfig.url 为跳转链接，对应原页面中写死的支付宝/微信无感积分入口
  getConfig () {
    getDataByTemplate('Self service points', 'module4', ['module4ele0']).then((res) => {
      if (!res.show) {
        return
      }
      this.setData({
        pointList: (res?.list || []).map(it => ({
          name: it.name,
          icon: it.module4ele0,
          url: it.url,
        })),
      })
    }).catch(() => {})
  },

  onLoad () {
    this.getConfig()
  },

  onShareAppMessage () {
    return {
      title: '无感积分',
      path: this.shareUrl,
    }
  },
}))

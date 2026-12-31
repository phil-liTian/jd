import commonBehavior from '../commonBehavior'
const xs = ['-224', '-156', '0' ,'156', '224']
const ys = ['228', '72', '0' ,'72', '228']
const xs4 = ['-224', '-102','102', '224']
const ys4 = ['160', '0','0', '160']
import {getModulesByName} from '../../apis/common'
Component({
  behaviors: [commonBehavior],
  properties: {

  },
  data: {
    showBottomMoreModal: false,
  },
  ready () {
    getModulesByName({
      templateName: '恒隆集团首页配置',
    }).then(res => {
      if (!res.d.data) {
        return
      }
      const templateList = res.d.data
      this.setData({
        templateList,
      })
      this.init(templateList)
    })
  },
  methods: {
    gotoPage2 (e) {
      const {url} = e.currentTarget.dataset
      if(url.includes('#memberQrcode')) {
        this.triggerEvent('openQrCode')
        this.closeBottomMoreModal()
      }else if(url.includes('#openCamera')){
        this.triggerEvent('openCamera')
      }else if(url.includes('#openScanCode')){
        this.triggerEvent('openScanCode')
      }else{
        this.gotoPage(e)
      }
    },
    init (templateList) {
      if(!templateList) {
        return
      }
      const config = templateList.find(n => n.name === '恒隆集团-小程序-首页-固底更多菜单组件') || {elementList: []}
      const {elementList } = config
      const menus = elementList.map(n => {
        const {property: {icon}, linkConfig} = n
        return {
          photo: icon?.value,
          url: linkConfig?.url,
        }
      })
      this.setData({
        menus,
      })
    },
    openMoreBottom () {
      this.setData({
        showBottomMoreModal: true,
      }, () => {
        const {menus} = this.data
       this.deepAnimate(0, menus.length === 4 ? xs4: xs, menus.length ===  4? ys4: ys)
      })
    },
    deepAnimate (i = 0, xs, ys) {
      if(this.data.menus.length === 4 && i >= 4 || i >= 5) {
        return
      }
      const animats = i === 0 ? [{opacity: 0},{opacity: 1}]  :  [{
        translateX: `${xs[i - 1]}rpx`,
        translateY: `${ys[i - 1]}rpx`,
        opacity: 0,
      }, {
        translateX: `${xs[i]}rpx`,
        translateY: `${ys[i]}rpx`,
        opacity: 1,
      }]
      this.animate(`.item${i}`,animats , 150)
      setTimeout(() => {
        this.deepAnimate(i + 1, xs, ys)
      }, 75)
    },
    closeBottomMoreModal () {
      this.setData({
        showBottomMoreModal: false,
      })
    },

  },
})

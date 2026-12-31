import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
import { getPageObj} from '../../extraUtils/extraUtils'
import {switchMall} from '../../../utils/auth/switchMall'
Component({
  behaviors: [commonBehavior],
  ready () {
    this.getMallList()
  },
  data: {
    userInfo: {},
    ...(function () {
      const {statusBarHeight} = getApp().globalData
      const {top, height} = wx.getMenuButtonBoundingClientRect()
      return {
        navLeftHeight: height + (top - statusBarHeight) * 2,
        statusBarHeight,
      }
    })(),
  },
  methods: {
    changeMall (e) {
      getApp().globalData.setMallStatus = 1
      const { id: mallId } = e.currentTarget.dataset
      this.hideMenu()
      if (+mallId === getApp().globalData.mallId) {
        return
      }
      getApp().setMallId(mallId)
      common.setCookie('selectMallId', mallId)
      const currentPage = getPageObj(-1)
      currentPage.onLoad(currentPage.options)
      
    },
    getMallList (){
      getDataByTemplate('homeComponents', '商场列表', ['mallId', 'logo'], true).then(res => {
        const mallList = res.list
        const { mallId } = getApp().globalData 
        const currentMall = mallList.find(n => +n.mallId === mallId) || {}
        this.setData({
          mallList: mallList,
          currentMall: {
            ...currentMall,
            logo: !currentMall.logo ? '' : common.formatImgUrl(currentMall.logo,null, null, 1, 100, '_raw'),
          },
        })
      })
    },
    showMenu () {
      if(this.data.showMenu){
        return
      }
      // this.animate('.popup', [{ translateY: '-100%' },{translateY: 0}], 0)
      this.setData({
        showMenu: true,
      })
      this.data.showMenu = true
      this.triggerEvent('show', true)

    },
    hideMenu () {
      if(!this.data.showMenu){
        return
      }
      this.setData({
        showMenu: false,
      })
      // this.animate('.popup', [{ translateY: '0' },{translateY: '-100%'}], 0)
      this.data.showMenu = false
      this.triggerEvent('show', false)
    },
  },
})

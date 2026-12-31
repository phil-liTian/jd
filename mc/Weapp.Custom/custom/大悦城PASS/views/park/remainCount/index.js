import master from '../../../utils/app/master.js'
import common from '../../../utils/common'
import {freeSpaceNum} from './api'
import {getUserAndMallCard2 as getUserAndMallCard , getModulesByName} from '../../../extra/apis/common'
import parseTemplate from '../../../extra/extraUtils/parseTemplate'

Page(master.build({
  data: {
    ...(function (){
      const {domain, mallId} = getApp().globalData
      return {
        isShowConfirm: false,
        isLogin: -1,
        pageUrl: `${domain}a/custom/${mallId}/remainCount/index`,
        parkIndexUrl: `${domain}a/parking/${mallId}/home/index`,
        areaList: [{
          label: 'A',
        }],
      }
    }()),
  },
  onShow () {
    this.getFreeSpaceNum()
    this.getConfig()
  },
  closeConfirm () {
    this.setData({
      isShowConfirm: false,
    })
  },
  async confirmGotoLogin () {
    if(this.data.rule?.show) {
      this.setData({
        isShowConfirm: true,
      })
      try {
        await this.selectComponent('#confirm')?.data?.promise
        this.gotoLogin()
      }catch (e) {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
      }
    }
  },
  closeHandler () {
    this.selectComponent('#confirm')?.cancelHandler()
  },
  confirmHandler () {

    this.selectComponent('#confirm')?.confirmHandler()
  },
  getConfig () {
    getModulesByName({
      templateName: '剩余车位',
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      const {data} = res.d
      const {show: meunsShow, elementList: menuList} = data?.find(n => n.name === '菜单') || {}
      const {show: advShow, elementList: advList} = data?.find(n => n.name === '广告') || {}
      const {show: ruleShow, elementList: ruleList} = data?.find(n => n.name === '规则') || {}
      this.setData({
        rule: {
          show: ruleShow,
          content: parseTemplate(ruleList?.[0], ['rule'])?.rule,
        },
        advertising: {
          show: advShow,
          list: advList?.map(n => parseTemplate(n, ['photo'])),
        },
        menusItem: {
          show: meunsShow,
          list: menuList?.map(n => parseTemplate(n, ['photo'])),
        },
      })
    })
  },
  autologinCallback () {
    this.setData({
      isLogin: common.isLogin() ? 1 :0,
    })
    if(this.data.isLogin) {
      this.getUserAndMallCard()
    }
  },
  getUserAndMallCard () {
    getUserAndMallCard().then(res => {
      if(res.d){
        this.setData({
          userInfo: res.d,
        })
      }
    })
  },
  getFreeSpaceNum () {
    freeSpaceNum().then(res => {
      if(res.d.bizCode === 1){
        const {sum:totalCount, list:areaList} = res.d.data
        this.setData({
          totalCount,
          areaList,
        })
      }
    })
  },
  gotoLogin: function () {
    common.goAuthPage(this.pageUrl || this.data.pageUrl)
  },
}))

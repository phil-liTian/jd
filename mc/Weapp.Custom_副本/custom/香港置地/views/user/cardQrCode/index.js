import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getUserAndMallCard as getUserAndMallCard2 } from '../../../extra/apis/common'
import drawQrcode from './weapp.qrcode.min'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import getIcon from '../../../extra/extraUtils/iconManager'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import {getMemberTagByUserID} from '../../../extra/apis/user'
import {getRect} from '../../../extra/extraUtils/extraUtils'
Page(master.build({
  data: {
    ...(function () {
      const {statusBarHeight} = getApp().globalData
      const {top, height} = wx.getMenuButtonBoundingClientRect()
      return {
        navLeftHeight: height + (top - statusBarHeight) * 2,
        statusBarHeight,
      }
    })(),
    ...getPageUrl([
      {
        pre: 'user',
        next: 'cardinfo',
        name: 'cardInfo',
      },
    ]),
  },
  onShow () {
    this.getUserInfo()
    this.getCurrentMall()
  },
  getCurrentMall (){
    getDataByTemplate('homeComponents', '商场列表', ['mallId', 'logo'], true).then(res => {
      const mallList = res.list
      const { mallId } = getApp().globalData
      const currentMall = mallList.find(n => +n.mallId === mallId) || {}
      this.setData({
        currentMall: {
          ...currentMall,
          logo: !currentMall.logo ? '' : common.formatImgUrl(currentMall.logo,null, null, 1, 100, '_raw'),
        },
      })
    })
  },
  getConfig () {
    getMemberTagByUserID().then(res =>{
      if(res.d.bizCode !== 1){
        return
      }
      const {MemberTagList} = res.d.data
      const MemberTagStrList = MemberTagList.map(n => n.TagName)
      getIcon(MemberTagStrList, '用户身份标签图标').then(iconItem => {
        this.setData({
          tagBarPhoto: iconItem?.tagBarPhoto || '',
        })
      })
    })

  },
  getUserInfo () {
    getUserAndMallCard2().then(res => {
      if(res.d){

        this.setData({
          userInfo: res.d,
        })
        this.getConfig()
        getRect(this, '.qr-iamge').then(resDom => {
          if(!resDom) {
            return
          }
          const {width, height } = resDom
          drawQrcode({
          width: width,
          height: height,
          canvasId: 'qrCode',
          text: res.d.CardNo,
          background: 'rgba(0,0,0,0)',
        })
        })
        
      }
    })
  },
}))

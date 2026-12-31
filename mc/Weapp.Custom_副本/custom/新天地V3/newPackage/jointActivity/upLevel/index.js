import master from '../../../utils/app/master'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import {queryLTMemberInfo,syncMemberToXTD, addMemberTag} from '../../../extra/apis/customv3'
import {getMallExtentionConfig } from '../../../extra/apis/common'
import {getMallCard } from '../../../extra/apis/user/index'
import common from '../../../utils/common'
import {getPageUrl, goBack} from '../../../extra/extraUtils/extraUtils'
export default Page(master.build({
  data: {
    ...getPageUrl([
      {
        pre: 'custom',
        next: 'jointActivity/result',
        name: 'result',
      },
    ]),
  },
  onLoad () {
    this.getConfig()
    this.userCard()
    this.getMallCard()
    this.addMemberTag()
  },
  addMemberTag () {
    addMemberTag()
  },
  getMallCard () {
    getMallCard().then(res => {
      this.setData({
        userInfo: res.d,
      })
    })
  },
  getConfig () {
    getDataByTemplate('ltHotalConfig', 'upConfig', ['desc','authName', 'authDesc','authUrl' ]).then((res) => {
      const configs = res.list[0]
      this.setData({
        configs,
      })
    
    })
  },
  async getCardConfig () {
    try{
      const res = await getMallExtentionConfig({
        ConfigKey: 'iTiandi_Brilliant_MemberConfig',
      })
      return JSON.parse(res.d.ConfigValue)
    }catch(e) {
      return {}
    }
  },
  authProtocol () {
    this.setData({
      isAuth: !this.data.isAuth,
    })
  },
  gotoResult (type, errorType, navType, msg ){
    const {activityId} = this.options
    const {cardItem} =  this.data
    common.goRoutePage(`${this.data.resultUrl}?type=${type || ''}&errorType=${errorType  || ''}&activityId=${activityId  || ''}&successCardTitle=${cardItem.CardTitle || ''}&errorTips=${msg || ''}`, navType ||  'redirectTo')
  },
  userCard () {
    Promise.all([queryLTMemberInfo({
      ltToken: this.options.ltToken,
    }), this.getCardConfig() ]).then(([userInfo, cardConfig]) => {
      if(userInfo.d.bizCode !== 1){
        this.setData({
          showError: true,
          errorMsg: userInfo.d.msg,
        })
        return
      }
      let {memberLevel} = userInfo.d.data
    
      const {CardMapping} = cardConfig
      const item = CardMapping?.find(n => n.LYLevel === memberLevel)
      
      this.setData({
        cardItem: {
          ...item,
          CardLevel: +item.CardLevel,
        },
      })
      // if(memberMobile !== common.getCookie(siteCommon.Cookie_Mobile)) {
      //   this.gotoResult('error', '1')
      //   return 
      // }
      if(!item) {
        this.setData({
          showError: true,
          errorMsg: '当前朗廷等级无法参与活动',
        })
        return
      }
    })
  },
  goBack,
  syncMemberToXTD () {
    if(!this.data.isAuth) {
      common.showToast(`请先阅读${this.data.configs.authName}`)
      return
    }
    const {ltToken, activityId} = this.options
    syncMemberToXTD({ltToken, activityId}).then(res => {
      if(res.d.bizCode === 1) {
        this.setData({
          disabled: true,
        })
        this.gotoResult('success', '', 'reLaunch')
      }else if(+res.d.bizCode === 10001) {
        this.gotoResult('error', '2', 'reLaunch')
      }else if(+res.d.bizCode === 10002) {
        this.gotoResult('error', '3', 'reLaunch')
      }else if(+res.d.bizCode === 10003) {
        this.gotoResult('error', '1', 'reLaunch')
      }else{
        this.gotoResult('error', '4', 'reLaunch', encodeURIComponent(res.d.msg))  
      }
    })
  },
}))

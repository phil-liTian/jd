import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getAvailablePrivileges, getMemberCardConfigsAndPrivilegeStyle2,getUserAndMallCard } from '../../../extra/apis/user/index'
import { certificationHandler } from '../../../extra/apis/customv3'
Page(master.build({
  data: {
    ...(function () {
      const { statusBarHeight } = getApp().globalData
      return {
        isCertification: false,
        rightList: [],
        navigationBarHeight: (statusBarHeight + 44),
      }
    }()),
  },
  goAuth (){
    common.goAuthPage(this.pageUrl)
  },
  onLoad () {
    if(common.isLogin()) {
      getUserAndMallCard().then(res => {
        if (res.d.CardNo) {
          this.getRights()
        }else{
          this.goAuth()
        }
      })
    }else{
      this.goAuth()
    }
  },
  async getRights () {
    const res = await getMemberCardConfigsAndPrivilegeStyle2()
    if(res.d.bizCode !== 1){
      return
    }
    const { MemberCardConfigs } = res.d.data
    const levle2Config = MemberCardConfigs.find(n => n.CardLevel === 2)
    getAvailablePrivileges({
      MemberCardConfigID: levle2Config.ID,
    }).then(res => {
      if(res.d.bizCode !== 1){
        return
      }
      this.setData({
        rightList: res.d.data?.map(n => ({
          ...n,
        })),
      })
    })
  },
  goHome () {
    const url = getApp().globalData.homePageUrl
    common.goRoutePage(url, 'reLaunch')
  },
  certificationHandler () {
    certificationHandler({
      encryMobile: decodeURIComponent(this.options.code),
    }).then(res => {
      this.setData({
        isCertification: res.d.data?.owner ? 'success' : 'error',
        mobile: res.d.data?.mobile,
        isCertificationReuslt: true,
      })
    })
  },
}))
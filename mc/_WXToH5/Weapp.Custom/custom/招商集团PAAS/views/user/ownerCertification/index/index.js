import master from '../../../../utils/app/master'
import {getActivity, upgradeOneCard} from '../../../../extra/apis/custom3'
import {getMallCard } from '../../../../extra/apis/user/index'
import common from '../../../../utils/common'
import {getPageUrl, goBack} from '../../../../extra/extraUtils/extraUtils'

export default Page(master.build({
  data: {
    ...getPageUrl([
      {
        pre: 'custom',
        next: 'ownerCertification/result',
        name: 'result',
      },
    ]),
  },
  onLoad () {
    this.getMallCard()
    this.getActivity()
  },
  getActivity () {
    getActivity({
      Id: this.options.id,
    }).then(res => {
      if(res.d.bizCode !== 1) {
        setTimeout(() => {
          common.showToast(res.d.msg)
        }, 300)
      }
      this.setData({
        configs: res.d.data,
      })
    }).catch(res => {
      setTimeout(() => {
        common.showToast(res.d.msg)
      }, 300)
    })
  },
  getMallCard () {
    getMallCard({
    }).then(res => {
      this.setData({
        userInfo: res.d,
      })
    })
  },
 
 
  authProtocol () {
    this.setData({
      isAuth: !this.data.isAuth,
    })
  },
  gotoResult (type, errorType, navType, msg ){
    common.goRoutePage(`${this.data.resultUrl}?cardTitle=${this.data.configs?.CardTypeName || ''}&type=${type || ''}&errorType=${errorType  || ''}&activityId=${this.options.id}&successCardTitle=&errorTips=${msg || ''}`, navType ||  'redirectTo')
  },

  goBack,
  upgradeOneCard () {
    upgradeOneCard({Id: this.options.id}).then(res => {
      const bizCode = +res.d.bizCode
      if(bizCode === 1) {
        this.setData({
          disabled: true,
        })
        this.data.resData = res.d.data
        this.gotoResult('success', '', 'reLaunch')
      }else if(bizCode === 20001) {
        this.gotoResult('error', '1', 'reLaunch')
      }else if(bizCode === 20000) {
        this.gotoResult('error', '2', 'reLaunch')
      }else if(bizCode === 20002) {
        this.gotoResult('error', '3', 'reLaunch')
      }else{
        common.showToast(res.d.msg)
      }
    })
  },

}))

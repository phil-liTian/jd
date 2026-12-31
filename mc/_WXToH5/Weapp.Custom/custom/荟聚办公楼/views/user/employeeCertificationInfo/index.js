import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { applyHJEmployeeResult } from '../../../extra/apis/employeeCertification'
import { getUserAndMallCard } from '../../../extra/apis/common'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import { getMall } from '../../../extra/apis/home'
Page(master.build({
  data: {
    ...getPageUrl([]),
    ...(function () {
      return {
        loading: 0,
       
      }
    }()),
  },
  getData () {
    applyHJEmployeeResult().then(res => {
      if (res.bizCode !== 1 || !res?.data?.id) {
        common.showToast('请稍后重试')
        return
      }
      this.setData({
        detail: res.data,
      })
    })
  },
  onLoad () {
    this.getData()
    this.getMall()
  },
  getMall () { 
    const {  mallId } = getApp().globalData
    getMall({
      ID: mallId,
    }).then(res => {
      this.setData({
        mallInfo: res.d,
      })
    })
  },
  autologinCallback () {
    if (!common.isLogin()) {
      return
    }
    getUserAndMallCard().then((res) => {
      if (!res) {
        return
      }
      this.setData({
        userInfo: res.d,
      })
    })
  },
}))

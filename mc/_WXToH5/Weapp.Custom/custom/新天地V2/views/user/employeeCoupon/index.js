import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getPageUrl} from '../../../extra/extraUtils/extraUtils'
import {receiveCouponByEmployee} from '../../../extra/apis/customv3'

Page(master.build({
  data: {
    ...getPageUrl([
      {
        pre: 'coupon',
        next: '',
        name: 'couponList',
      },

    ]),
  },
  inputHandler ({ 
    detail: { 
      value,
    },
    currentTarget: { 
      dataset: { 
        name,
      },
    },
  }) {
    this.data[name] = value
  },
  closeHandler () {
    this.setData({
      showPopup: false,
    })
  },
  sumbit () { 
    const { userId, cardId } = this.data
    if (!userId) {
      common.showToast('请输入员工工号')
      return
    }
    if (!cardId) {
      common.showToast('请输入证件号后6位')
      return
    }
    receiveCouponByEmployee({
      IDCardLastSixDigits: cardId,
      WorkNumber: userId,
    }).then(res => {
      if(res.d.bizCode === 2) {
        this.setData({
          showPopup: true,
          popupType: 'success2',
        })
        return
      }
      if(res.d.bizCode === 4) {
        common.showToast('证件号后六位不正确')
        return
      }
      if(res.d.bizCode !== 1) {
        common.showToast(res.d.msg)
        return
      }
      this.setData({
        showPopup: true,
        popupType: 'success',
      })

    }).catch()
  },
}))

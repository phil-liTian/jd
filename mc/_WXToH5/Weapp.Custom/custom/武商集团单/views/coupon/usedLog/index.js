const master = require('../../../utils/app/master.js')
import { couponChangeAngjie } from '../../../extra/apis/coupon'
Page(
  master.build({
    onLoad() {
      this.getList()
      this.setData({
        amount: this.options.amount,
      })
    },
    getList() {
      couponChangeAngjie({
        coupon: this.options.id,
      }).then(res => {
        if (res?.d?.bizCode === 1) {
          this.setData({
            list: res.d.data?.ReturnObject?.map(n => ({
              ...n,
              decAmount: n.strType === '使用' || n.strType === '退货' ? n.decAmount * -1 : n.decAmount
            })) || [],
          })
        }
      })
    },
  }),
)

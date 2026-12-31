import master from '../../../utils/app/master.js'
import {reserveOrderDetail} from '../apis/bookings'
Page(master.build({
  data: {
    ...(function (){
      const {jifen} = getApp().globalData
      return {
        jifen,
        detail: {
          status: 0,
        },
      }
    }()),
  },
  onLoad (){
    this.getDetail()
  },
  getDetail () {
    reserveOrderDetail({
      orderID: this.options.id,
    }).then(res => {
      if(res.d){
        const {reserveStatus: status, ...rest} = res.d
        this.setData({
          detail: {
            ...rest,
            status,
          },
        })
      }
    })
  },
}))

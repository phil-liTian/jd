import master from '../../../utils/app/master'
import {getPageUrl, goBack} from '../../../extra/extraUtils/extraUtils'
import {getLeaseOrderDetail, getLeaseItemDetail} from '../apis/index'
Page(master.build({
  data: {
    loading: true,
    title: '',
    ...getPageUrl([{
      pre: 'custom',
      next: 'hardwareLease/orderList',
      name: 'orderList',
    }]),
  },
  goBack,
  async onLoad () {
    try{
      const res = await getLeaseOrderDetail({ orderNo: this.options.id })
      
      const { orderStatus, deviceNo, ...detail } = res.data
      this.setData({
        orderStatus,
        msg: res.msg,
        orderDetail: detail,
      })
      this.data.orderStatus = orderStatus
      this.data.msg = res.msg
      this.data.orderDetail = detail
      await this.getDetail(deviceNo)
      this.setData({
        loading: false,
      })
    } catch (error) {
      this.setData({
        loading: false,
      })
    }
  },
  getDetail (id){
    return getLeaseItemDetail({deviceNo: id}).then(res => {
     
      if(res.bizCode !== 1){
        return
      }
      this.setData({
        detail: res.data,
        orderStatus: this.data.orderStatus,
        msg: this.data.msg, 
        orderDetail: this.data.orderDetail,
      })
    })
  },
}))


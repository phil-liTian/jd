import master from '../../../utils/app/master'
import { applyQrCode } from '../../apis/authenticate'
import { getUserInfo } from '../../../extra/apis/user'
Page(master.build({
  data: {
    ...(function () {
      return {
        loading: true,
      }
    }()),
  },
  reloead () {
    this.setData({
      loading: true,
    })
    applyQrCode().then(res => {
      if (res.d?.data) {
        this.setData({
          imageData: res.d.data,
        })
      }
      this.setData({
        loading: false,
      })
    }).catch(() => {
      this.setData({
        loading: false,
      })
    })
  },
  onShow () {
    this.reloead()
    this.getUserInfo()
  },
  getUserInfo () {
    getUserInfo().then(res => {
      if(res.d){
        this.setData({
          userInfo: res.d,
        })
      }
    })
  },
}))
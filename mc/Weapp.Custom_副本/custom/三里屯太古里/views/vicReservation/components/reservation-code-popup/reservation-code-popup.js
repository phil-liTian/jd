import checkDistance from '../../../../utils/adress'
import { getReservationConfig} from '../../../../extra/apis/vicReservation'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 是否显示预约码弹窗
    showReservationCode: {
      type: Boolean,
      value: false,
    },
    item: {
      type: Object,
      value: false,
    },
  },

  observers: {
    async showReservationCode (value) {
      if(value) {
     
      
        try {
          await this.data.getConfigPromise
          let {reservationSession, reservationDate, cancelReturnTimeOrigin} = this.data.item
          // 检查预约时间是否有效
          const isReservationTimeValid = this.checkReservationTime(reservationSession, reservationDate, cancelReturnTimeOrigin)
          if (!isReservationTimeValid) {
            this.setData({
              errorShow: true,
              errMsg: `游廊 Loggia 入场二维码将于预约前 ${this.data.config.comeInBefore} 分钟生成，凭码可提前入场，感谢您的预订～`,
            })
            return
          }

          try{
            await checkDistance.call(this, {
              hasGPS: true,
              gpsRadius: this.data.config.scanCodeDistance,
              location: this.data.config.vicLocation,
            })
            this.selectComponent('#memberQrcode').openQrcode()

          }catch(e) {
            // this.selectComponent('#memberQrcode').openQrcode()
            this.setData({
              errorShow: true,
              errMsg: e.message,
            })
          }
        } catch(e) {
          console.log(e)
          return
        }
      }
    },
  },

  ready () {
    if(!this.data.getConfigPromise) {
      this.data.getConfigPromise = this.getReservationConfig()
    }
  },
  methods: {
    closeConfirm () {
      this.setData({
        errorShow: false,
      })
    },
    getReservationConfig () {
      return getReservationConfig().then(res => {
        if(res.d.bizCode === 1) {
          this.setData({
            config: res.d.data,
          })
        }
      })
    },
    
    // 检查预约时间是否有效
    checkReservationTime (reservationSession, reservationDate, cancelReturnTime) {
      // 从cancelReturnTime获取年份
      const year = cancelReturnTime.split(' ')[0].split('-')[0]
      
      // 解析预约日期和时间
      const month = reservationDate.match(/(\d+)月/)[1]
      const day = reservationDate.match(/(\d+)日/)[1]
      const [hour, minute] = reservationSession.split(':')
      
      // 创建预约时间的Date对象
      const reservationTime = new Date(year, month - 1, day, hour, minute)
      // 获取当前时间
      const now = new Date()
      
      // 检查是否是今天
      const isToday = reservationTime.toDateString() === now.toDateString()
      // 计算30分钟前的临界时间
      const thirtyMinutesAgo = new Date(now.getTime() + this.data.config.comeInBefore * 60 * 1000)
      

      if (!isToday) {
        return false
      }
      console.log('%c ===>', 'font-size:20px;color:#5c5c;',new Date(thirtyMinutesAgo),new Date(reservationTime) )
      
      if (reservationTime > thirtyMinutesAgo) {
        return false
      }
      
      return true
    },
  },
})
import master from '../../../utils/app/master'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import {getReservationInfo, getReservationConfig, getUserFreeReservationCount} from '../../../extra/apis/vicReservation'
import { setImages } from '../../../extra/extraUtils/setImageTemplate'
Page(master.build({
  data: {
    ...getPageUrl([
      {pre: 'custom',next: 'tgl/vicOrderList',name: 'vicOrderList'},
      {pre: 'custom', next: 'tgl/vicReservationConfirm', name: 'vicReservationConfirm'},
    ]),
    // 当前预约信息
    currentReservation: null,
    showReservationCodePopup: false,
    showErrorPopup: false,
    isShow: true,
    isTempEntryAvailable: true,
  },
  /**
   * 显示预约码
   */
  onShowReservationCode () {
    this.setData({
      showReservationCodePopup: true,
    })
  },
  onLoad () {
    this.loadCurrentReservation()
    this.getReservationConfig()
    setTimeout(() => {
      this.setData({
        isShow: false,
      })
    }, 5000)
  },
  getReservationConfig () {
    getReservationConfig().then(res => {
      if(res.d.bizCode === 1) {
        const configData = setImages(res.d.data,['homePageImg'])
        
        // 检查 availableDates 是否包含当前日期
        let isTempEntryAvailable = true
        if (configData.availableDates && configData.availableDates.length > 0) {
          const today = this.getTodayDate()
          isTempEntryAvailable = configData.availableDates.includes(today)
        }
        
        this.setData({
          config: configData,
          isTempEntryAvailable: isTempEntryAvailable,
        })
      }
    })
  },
  getTodayDate () {
    const today = new Date()
    const year = today.getFullYear()
    const month = String(today.getMonth() + 1).padStart(2, '0')
    const day = String(today.getDate()).padStart(2, '0')
    return `${year}-${month}-${day}`
  },
  closeHandler () {
    this.setData({
      showErrorPopup: false,
      showReservationCodePopup: false,
    })
  },
  /**
   * 加载当前预约信息
   */
  async loadCurrentReservation () {
    try {
      const result = await getReservationInfo({
      })

      if (result.d?.bizCode === 1) {
        this.setData({
          currentReservation: result.d.data,
        })
      } 
      if (result.d?.bizCode !== 1) {
        this.setData({
          showErrorPopup: true,
          errorMsg: result.d.msg,
        })
      } 
    } catch (error) {
      console.error('获取预约信息失败:', error)
    }
  },
  closeConfirm () {
    this.setData({
      errorShow: false,
    })
    if(this.data.currentType === 'cur') {
      return
    }
    this.gotoPage(this.data.currentItem)
  },
  cancelConfirm () {
    this.setData({
      errorShow: false,
    })
  },
  checkCount (e) {
    const {type} = e.currentTarget.dataset
    this.setData({
      currentType: type,
      currentItem: {
        currentTarget: e.currentTarget,
      },
    })
    getUserFreeReservationCount({
      reservationCategory: type === 'cur' ? 2 : 1,
    }).then(res => {
      if(res.d.bizCode !== 1) {
        this.setData({
          errorShow: true,
          
          errMsg: type === 'cur' ? res.d.msg : '本月免费预约入场次数已用完，需要消耗积分，是否进入 VIC Lounge 体验',
        })
        return
      }
      if(res.d.data.freeReservationCount <= 0 ) {
        this.setData({
          errorShow: true,
          currentItem: {
            currentTarget: e.currentTarget,
          },
          errMsg:  type === 'cur' ? res.d.msg : '本月免费预约入场次数已用完，需要消耗积分，是否进入 VIC Lounge 体验',
        })
      }else{
        this.gotoPage(e)
      }
    
    }).catch(() => {
      this.setData({
        errorShow: true,
        currentItem: {
          currentTarget: e.currentTarget,
        },
        errMsg: type === 'cur' ? '本月免费预约入场次数已用完' : '本月免费预约入场次数已用完，需要消耗积分，是否进入 VIC Lounge 体验',
      })

    })
   
  },
}))
import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {mallCardGet} from '../../../extra/apis/userApi'
import {
  getAvailableSessions,
  getAfternoonTea,
  vicReservation,
  getUserFreeReservationCount,
  getReservationConfig,
  getReservationInfo
} from '../../../extra/apis/vicReservation'
import {getDateLabel} from '../index/utils.js'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
// VIC会员预约确认页面
Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    ...getPageUrl([
      {pre: 'custom',next: 'tgl/vicReservationResult',name: 'result'},
    ]),
    jifen: getApp().globalData.jifen,
    step: 'selectedTimeAndCount',
    // 选择的人数
    selectedPersonCount: 1,

    // 人数选项 - 根据配置动态生成
    personOptions: [],

    // 选择的日期索引
    selectedDateIndex: 0,

    // 日期选项 - 将通过接口动态获取
    dateOptions: [],

    // 选择的时间索引
    selectedTimeIndex: '',

    // 时间选项 - 将通过接口动态获取
    timeOptions: [],

    // 是否可以进行下一步
    canNextStep: false,

    reservationCategory: 1,

    // 是否可以选择日期
    canSelectDate: true,

    // 下午茶套餐选项
    afternoonTeaOptions: [],
    selectedTea: null,

    // 用户免费次数信息
    userFreeCount: {
      freeReservationCount: 0, // 免费预约次数
      freeAfternoonTeaCount: 0, // 免费下午茶次数
    },

    // 加载状态
    loading: {
      sessions: false,
      userInfo: false,
      afternoonTea: false,
      config: false,
      submitting: false,
    },

    // 预约说明
    reservationDescription: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  mallCardGet () {
    mallCardGet().then(res => {
      if(res.m === 1) {
        this.setData({
          cardInfo: {
            ...res.d,
          },
        })
      }
    })
  },
  async onLoad () {
    this.mallCardGet()

    // 处理预约类型参数
    const reservationCategory = this.options.type === 'cur' ? 2 : 1 // 默认为提前预约
    this.data.reservationCategory = reservationCategory
    const canSelectDate = reservationCategory === 1 // 只有提前预约才能选择日期
    await this.loadUserFreeCount()
    this.getReservationConfig()
    await getReservationInfo().then(res => {
      if(res.d.bizCode === 1) {
        this.setData({
          reservationInfo: res.d.data,
          reservationDescription: res.d.data.reservationDesc,
        })
      }
    })

    this.setData({
      reservationCategory,
      canSelectDate: canSelectDate,
    })

    // 初始化页面数据
    this.initPageData()
  },
  getReservationConfig () {
    return getReservationConfig().then(res => {
      if(res.d.bizCode === 1) {
        const config = res.d.data
        this.setData({
          config: config,
        })
        // 根据接口返回的人数限制生成人数选项
        this.generatePersonOptions(config.personLimitCount)
      }
    })
  },
  /**
   * 初始化页面数据
   */
  async initPageData () {
    // 生成日期选项
    this.generateDateOptions()

    // 加载可预约场次（函数内部会根据当前选择的日期或使用今天）
    await this.loadAvailableSessions()

    // 并行加载用户信息、下午茶套餐和预约配置
    await Promise.all([
      this.loadAfternoonTeaOptions(),
    ])
  },

  /**
   * 加载下午茶套餐选项
   */
  async loadAfternoonTeaOptions () {
    try {
      this.setData({
        'loading.afternoonTea': true,
      })

      const result = await getAfternoonTea()

      if(result && result.d.bizCode === 1) {
        // 确保下午茶数据格式正确
        const teaOptions = (result.d.data || []).map(item => ({
          packageId: String(item.packageId || ''),
          packageName: item.packageName || '',
          packageDescription: item.packageDescription || '',
          packageImage: item.packageImage || '',
          price: item.price || 0,
          available: item.available !== false, // 默认为可用
        }))

        this.setData({
          afternoonTeaOptions: teaOptions,
        })
      }
    } catch(error) {
      console.error('加载下午茶套餐失败:',error)
      wx.showToast({
        title: '获取下午茶信息失败',
        icon: 'none',
      })
    } finally {
      this.setData({
        'loading.afternoonTea': false,
      })
    }
  },

  /**
   * 加载用户免费次数
   */
  async loadUserFreeCount () {
    try {
      const reservationCategory = this.data.reservationCategory
      const packageId = this.data.selectedTea?.packageId || ''

      const result = await getUserFreeReservationCount({
        reservationCategory,
        packageId,
      })

      if(result && result.d.bizCode === 1) {
        const data = result.d.data || {}
        this.setData({
          userFreeCount: data,
        })
      }
    } catch(error) {
      console.error('加载用户免费次数失败:',error)
      // 不显示错误提示，静默处理
    }
  },

  /**
   * 加载可预约场次
   */
  async loadAvailableSessions () {
    try {
      this.setData({
        'loading.sessions': true,
      })

      // 获取当前选择的日期，如果没有选择则使用今天
      let reservationDate
      const {selectedDateIndex,dateOptions} = this.data

      if(dateOptions && dateOptions.length > 0 && selectedDateIndex >= 0) {
        // 使用当前选择的日期
        reservationDate = dateOptions[selectedDateIndex]?.value
      } else {
        // 如果没有选择日期，使用今天
        const today = new Date()
        reservationDate = this.formatDate(today)
      }
      if(!reservationDate) {
        return
      }

      const result = await getAvailableSessions({
        reservationDate: reservationDate,
        personCount: this.data.selectedPersonCount,
      })

      if(result && result.d.bizCode === 1) {
        const sessions = result.d.data || []
        // 转换为页面需要的格式，确保数据格式正确
        const timeOptions = sessions.map(session => ({
          time: session.sessionTime || '',
          display: session.sessionTime || '',
          available: session.available !== false, // 默认为可用
          remainingSlots: session.remainingSlots || 0,
          sessionId: session.sessionId || '',
        }))

        this.setData({
          timeOptions: timeOptions,
        })

        // 生成日期选项（未来3天）
        this.generateDateOptions()
      }
    } catch(error) {
      console.error('加载可预约场次失败:',error)
    } finally {
      this.setData({
        'loading.sessions': false,
      })
    }
  },

  /**
   * 生成人数选项
   */
  generatePersonOptions (personLimitCount) {
    const limit = personLimitCount || 4 // 默认最多4人
    const personOptions = Array.from({length: limit},(_,i) => ({
      value: i + 1,
      label: `${i + 1} 人`,
    }))

    this.setData({
      personOptions: personOptions,
    })
  },

  /**
   * 生成日期选项
   */
  generateDateOptions () {
    const dateOptions = []
    const {reservationCategory, config} = this.data

    if(reservationCategory === 2) {
      // 当天预约，只显示今天，不可选择
      const today = new Date()
      dateOptions.push({
        date: this.formatShortDate(today),
        label: '今天',
        fullDate: this.formatFullDate(today),
        value: this.formatDate(today),
        disabled: true, // 标记为不可选择
      })
    } else {
      // 提前预约，使用接口返回的可预约日期列表
      const availableDates = config.availableDates || []
      const today = this.formatDate(new Date())
      
      availableDates.forEach(dateStr => {
        // 过滤今天的日期
        if (dateStr === today) {
          return
        }
        
        const date = new Date(dateStr)
        const label = getDateLabel(date)

        dateOptions.push({
          date: this.formatShortDate(date),
          label: label,
          fullDate: this.formatFullDate(date),
          value: dateStr,
          disabled: false,
        })
      })
    }

    this.setData({
      dateOptions: dateOptions,
    })
  },


  /**
   * 格式化日期 yyyy-MM-dd
   */
  formatDate (date) {
    const year = date.getFullYear()
    const month = String(date.getMonth() + 1).padStart(2,'0')
    const day = String(date.getDate()).padStart(2,'0')
    return `${year}-${month}-${day}`
  },

  /**
   * 格式化短日期 MM/dd
   */
  formatShortDate (date) {
    const month = String(date.getMonth() + 1).padStart(2,'0')
    const day = String(date.getDate()).padStart(2,'0')
    return `${month}/${day}`
  },

  /**
   * 格式化完整日期 MM月dd日
   */
  formatFullDate (date) {
    const month = date.getMonth() + 1
    const day = date.getDate()
    return `${month}月${day}日`
  },

  /**
   * 检查是否可以进行下一步
   */
  async checkNextStepStatus () {
    const {selectedPersonCount,selectedDateIndex,selectedTimeIndex,dateOptions,timeOptions} = this.data
    
    // 构造预约信息用于验证
    const reservationInfo = {
      personCount: selectedPersonCount,
      date: dateOptions[selectedDateIndex],
      time: timeOptions[selectedTimeIndex],
    }
    
    // 使用共用的validateReservation逻辑进行验证
    const isValid = await this.validateReservation(reservationInfo, false)
    
    this.setData({
      canNextStep: isValid,
    })
    
    return isValid
  },

  /**
   * 选择人数
   */
  async onSelectPerson (e) {
    const personCount = e.currentTarget.dataset.count
    this.setData({
      selectedPersonCount: personCount,
      selectedTimeIndex: '', // 重置时间选择
      selectedDateIndex: this.data.reservationCategory === 1 ? '' : 0, // 重置时间选择
    })
    this.loadAvailableSessions()
    await this.checkNextStepStatus()
  },

  /**
   * 选择日期
   */
  async onSelectDate (e) {
    const dateIndex = e.currentTarget.dataset.index
    const {reservationCategory,dateOptions} = this.data
    const selectedDate = dateOptions[dateIndex]

    // 如果是当天预约模式或者日期被禁用，则不允许选择
    if(reservationCategory === 2 || selectedDate.disabled) {
      return
    }

    this.setData({
      selectedDateIndex: dateIndex,
      selectedTimeIndex: '', // 重置时间选择
    })

    // 重新加载该日期的可预约场次
    // 重新加载该日期的可预约场次
    this.loadAvailableSessions()
    await this.checkNextStepStatus()
  },

  /**
   * 选择时间
   */
  async onSelectTime (e) {
    const timeIndex = e.currentTarget.dataset.index
    this.setData({
      selectedTimeIndex: timeIndex,
    })

    // 触发选择事件
    this.triggerEvent('timeSelected',{
      index: timeIndex,
      time: this.data.timeOptions[timeIndex],
    })
    await this.checkNextStepStatus()
  },
  async selectedTeaHandler (e) {
    this.setData({
      selectedTea: e.detail,
    })
    await this.loadUserFreeCount()
    this.onStepConfirm()
  },
  /**
   * 返回上一页
   */
  onGoBack () {
    wx.navigateBack({
      delta: 1,
    })
  },
  teaPreStep () {
    this.selectComponent('#teaSelector').hidden()
  },
  async onNextStep () {
    const {selectedPersonCount,selectedDateIndex,selectedTimeIndex,dateOptions,timeOptions} = this.data
    
    // 构造预约信息用于验证
    const reservationInfo = {
      personCount: selectedPersonCount,
      date: dateOptions[selectedDateIndex],
      time: timeOptions[selectedTimeIndex],
    }
    
    // 使用共用的validateReservation逻辑进行验证
    if(!await this.validateReservation(reservationInfo)) {
      return
    }

    if(this.data.reservationCategory === 1) {
      this.selectComponent('#teaSelector').show()
    } else {
      await this.onStepConfirm()
    }
  },
  onStepConfirm () {
   
    if(this.updateConfirmationData()) {
      this.setData({
        step: 'confirm',
      })
    }
  },

  /**
   * 更新确认页面数据
   */
  updateConfirmationData () {
    const {selectedPersonCount,selectedDateIndex,selectedTimeIndex,dateOptions,timeOptions,selectedTea} = this.data

    // 检查是否选择了预约时间
    if(selectedTimeIndex === '' || selectedTimeIndex < 0 || !timeOptions.length || selectedTimeIndex >= timeOptions.length) {
      wx.showToast({
        title: '请选择预约时间',
        icon: 'none',
      })
      return false
    }

    // 确保数组索引有效
    if(dateOptions.length > selectedDateIndex && timeOptions.length > selectedTimeIndex) {
      const selectedDate = dateOptions[selectedDateIndex]
      const selectedTime = timeOptions[selectedTimeIndex]

      // 可以在这里添加额外的数据处理逻辑
      console.log('确认页面数据:',{
        personCount: selectedPersonCount,
        date: selectedDate,
        time: selectedTime,
        tea: selectedTea,
      })
    }

    return true
  },
  /**
   *  确认预约
   */
  closeConfirm () {
    this.setData({
      errorShow: false,
    })
    this.onConfirmReservation()
  },
  onConfirmReservationShow () {
    if(this.data.isSubmiting) {
      return
    }
    if(this.data.userFreeCount.exceedReservationPoints){
      this.setData({
        errorShow: true,
        errMsg: `本月免费预约入场次数已用完，是否需要花 ${this.data.userFreeCount.exceedReservationPoints} 积分，进入 VIC Lounge 体验`,
      })
      return
    }
    this.onConfirmReservation()
   
  },
  async onConfirmReservation () {
    const {selectedPersonCount,selectedDateIndex,selectedTimeIndex,dateOptions,timeOptions} = this.data

    // 获取选中的数据
    const selectedDate = dateOptions[selectedDateIndex]
    const selectedTime = timeOptions[selectedTimeIndex]
    this.data.isSubmiting = true
    // 构造预约信息
    const reservationInfo = {
      personCount: selectedPersonCount,
      date: selectedDate,
      time: selectedTime,
      fullDateTime: `${selectedDate.fullDate} ${selectedDate.label} ${selectedTime.time}`,
      timestamp: Date.now(),
    }

    try{
      // 验证预约信息
      if(!await this.validateReservation(reservationInfo)) {
        setTimeout(() => {
          this.data.isSubmiting = false
        },2000)
        return
      }

      // 调用预约API
      await this.submitReservation(reservationInfo)
    }catch(e) {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
    }
    setTimeout(() => {
      this.data.isSubmiting = false
    }, 2000)
  },

  /**
   * 提交预约请求
   */
  async submitReservation (reservationInfo) {
    try {
      if(this.data.loading.submitting) {
        return
      }

      if(this.data.reservationLoading) {
        return
      }
      this.data.reservationLoading = true
      this.setData({
        'loading.submitting': true,
      })

      // 解析时间
      const {reservationCategory} = this.data
      const requestData = {
        reservationDate: reservationInfo.date.value,
        reservationSession: reservationInfo.time.time,
        personCount: reservationInfo.personCount,
        reservationCategory, // 1:提前预约
        reservationType: 1, // 1:线上预约
        hasAfternoonTea: !!this.data.selectedTea,
        packageId: this.data.selectedTea ? String(this.data.selectedTea.packageId || '') : '',
      }

      const result = await vicReservation(requestData)

      if(result && result.d.bizCode === 1) {
        common.showToast('预约成功')
        // 预约成功后跳转到预约详情页面
        setTimeout(() => {
          this.data.reservationLoading = false
          this.gotoPage({
            currentTarget: {
              dataset: {
                routeType: 'redirectTo',
                url: `${this.data.resultUrl}?id=${result.d.data}`,
              },
            },
          })
        },1500)
      } else {
        this.data.reservationLoading = false        
        common.showToast(result.d.msg)
      }
    } catch(error) {
      this.data.reservationLoading = false  
      console.error('预约失败:',error)
    } finally {
      this.setData({
        'loading.submitting': false,
      })
    }
  },

  /**
   * 验证预约信息
   */
  async validateReservation (reservationInfo, showError = true) {
    // 添加200ms延迟
    await new Promise(resolve => setTimeout(resolve, 200))

    if(!reservationInfo.date || !reservationInfo.date.value) {
      if(showError) {
        wx.showToast({
          title: '请选择预约日期',
          icon: 'none',
        })
      }
      return false
    }

    if(!reservationInfo.time || !reservationInfo.time.time) {
      if(showError) {
        wx.showToast({
          title: '请选择预约时间',
          icon: 'none',
        })
      }
    
      return false
    }

    // 验证时间格式
    if(!/^\d{2}:\d{2}$/.test(reservationInfo.time.time)) {
      if(showError) {
        wx.showToast({
          title: '预约时间格式错误',
          icon: 'none',
        })
      }
    
      return false
    }

    // 验证下午茶选择
    if(this.data.selectedTea && !this.data.selectedTea.packageId) {
      wx.showToast({
        title: '下午茶套餐信息不完整',
        icon: 'none',
      })
      return false
    }

    return true
  },

  /**
   * 获取当前选中的预约信息摘要
   */
  getReservationSummary () {
    const {selectedPersonCount,selectedDateIndex,selectedTimeIndex,dateOptions,timeOptions} = this.data
    const selectedDate = dateOptions[selectedDateIndex]
    const selectedTime = timeOptions[selectedTimeIndex]

    return `${selectedDate.fullDate} ${selectedDate.label} ${selectedTime.time}\n${selectedPersonCount} 人`
  },
  

}))
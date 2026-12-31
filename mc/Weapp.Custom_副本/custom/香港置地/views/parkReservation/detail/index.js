import master from '../../../utils/app/master'
import { getBottomMenu } from '../index/options'
import { sendSmsCode, reserve } from '../../../extra/apis/parkReservation'
import common from '../../../utils/common'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'

Page(master.build({
  data: {
    ...getPageUrl([{
      pre: 'custom',
      name: 'orderList',
      next: 'parkReservation/orderList',
    }]),
    bottomMenu: getBottomMenu(),
    selectedDateTime: '', // 存储用户选择的日期和时间
    mobile: '', // 手机号
    code: '', // 验证码
    plateNo: '', // 车牌号
    config: null, // 配置信息
    codeButtonText: '获取验证码', // 验证码按钮文本
    codeButtonDisabled: false, // 验证码按钮是否禁用
    submitButtonDisabled: false, // 提交按钮是否禁用
    countdown: 60, // 倒计时
    countdownTimer: null, // 倒计时定时器
    defaultProvince: '粤', // 默认车牌省份
    dfPlateNo: '', // 默认车牌号
    showDateTimePickerFlag: false, // 是否显示日期时间选择器
    errors: {}, // 表单错误信息
  },
  // 显示日期时间选择器
  showDateTimePicker () {
    this.setData({
      showDateTimePickerFlag: true,
    })
  },
  
  // 日期时间选择器确认事件处理函数
  onDateTimeConfirm (e) {
    const { selectedDateTime, timestamp } = e.detail
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
    
    this.setData({
      selectedDateTime,
      timestamp, // 保存时间戳
      showDateTimePickerFlag: false,
      'errors.enterTime': '',
    })
  },
  
  // 车牌键盘事件处理
  _tapEvent ({detail: {plateNo: value}}) {
    this.setData({
      plateNo: value,
    })
    if(value.length >= 7 ){
      this.setData({
        'errors.plateNo': '',
      })
    }
  },
  
  _showEvent () {
    // 车牌键盘显示事件
  },
  
  _hideEvent () {
    // 车牌键盘隐藏事件
  },
  
  // 手机号输入处理
  handleMobileInput (e) {
    const mobile = e.detail.value
    const errors = { ...this.data.errors }
    
    // 清除错误提示
    if (mobile && /^1[3-9]\d{9}$/.test(mobile)) {
      delete errors.mobile
    }
    
    this.setData({
      mobile,
      errors,
    })
  },
  
  // 验证码输入处理
  handleCodeInput (e) {
    const code = e.detail.value
    const errors = { ...this.data.errors }
    
    // 清除错误提示
    if (code) {
      delete errors.code
    }
    
    this.setData({
      code,
      errors,
    })
  },
  
  // 发送验证码
  sendCode () {
    const { mobile, codeButtonDisabled } = this.data
    const errors = { ...this.data.errors }
    
    if (codeButtonDisabled) return
    
    // 验证手机号
    if (!mobile) {
      errors.mobile = '请输入手机号'
      this.setData({ errors })
      return
    }
    
    if (!/^1[3-9]\d{9}$/.test(mobile)) {
      errors.mobile = '请输入正确的手机号'
      this.setData({ errors })
      return
    }
    
    this.setData({
      codeButtonDisabled: true,
      errors,
    })
    
    // 调用发送验证码接口
    sendSmsCode({
      Mobile: mobile,
    }).then(res => {
      if (res.d && res.d.bizCode === 1) {
        wx.showToast({
          title: '验证码已发送',
          icon: 'success',
        })
        this.startCountdown()
      } else {
        wx.showToast({
          title: res.e || '发送验证码失败',
          icon: 'none',
        })
        this.setData({
          codeButtonDisabled: false,
        })
      }
    }).catch(err => {
      console.error('发送验证码失败', err)
      wx.showToast({
        title: '发送验证码失败',
        icon: 'none',
      })
      this.setData({
        codeButtonDisabled: false,
      })
    })
  },
  
  // 开始倒计时
  startCountdown () {
    this.setData({
      codeButtonText: `${this.data.countdown}s后重发`,
      countdownTimer: setInterval(() => {
        if (this.data.countdown > 1) {
          this.setData({
            countdown: this.data.countdown - 1,
            codeButtonText: `${this.data.countdown - 1}s后重发`,
          })
        } else {
          clearInterval(this.data.countdownTimer)
          this.setData({
            countdown: 60,
            codeButtonText: '获取验证码',
            codeButtonDisabled: false,
          })
        }
      }, 1000),
    })
  },
  
  // 提交预约
  submitReservation () {
    const { mobile, code, plateNo, selectedDateTime, submitButtonDisabled,timestamp } = this.data
    const errors = {}
    let hasError = false
    
    if (submitButtonDisabled) {
      return
    }
    
    // 验证表单
    if (!plateNo) {
      errors.plateNo = '请输入车牌号'
      hasError = true
    }
    
    if (!selectedDateTime) {
      errors.enterTime = '请选择入场时间'
      hasError = true
    }
    
    if (!mobile) {
      errors.mobile = '请输入手机号'
      hasError = true
    } else if (!/^1[3-9]\d{9}$/.test(mobile)) {
      errors.mobile = '请输入正确的手机号'
      hasError = true
    }
    
    if (!code) {
      errors.code = '请输入验证码'
      hasError = true
    }
    
    if (hasError) {
      this.setData({ errors })
      return
    }
    
    this.setData({
      errors: {},
      submitButtonDisabled: true,
    })
    
    
    // 格式化为ISO字符串
    
    // 调用预约接口
    reserve({
      Code: code,
      AppointmentTime: common.dateFormat(new Date(timestamp), 'yyyy-MM-dd HH:mm:ss'),
      Mobile: mobile,
      PlateNo: plateNo,
    }).then(res => {
      if (res.d && res.d.bizCode === 1) {
        wx.showToast({
          title: '预约成功',
          icon: 'success',
        })
        
        // 预约成功后返回上一页
        setTimeout(() => {
          this.gotoPage({
            currentTarget: {
              dataset: {
                url: this.data.orderListUrl,
                routeType: 'redirectTo',
              },
            },
          })
        }, 2000)
      } else {
        wx.showToast({
          title: res.d?.msg || '预约失败',
          icon: 'none',
        })
        this.setData({
          submitButtonDisabled: false,
        })
      }
    }).catch(err => {
      console.error('预约失败', err)
      wx.showToast({
        title: '预约失败',
        icon: 'none',
      })
      this.setData({
        submitButtonDisabled: false,
      })
    })
  },
  
  onUnload () {
    // 清除倒计时定时器
    if (this.data.countdownTimer) {
      clearInterval(this.data.countdownTimer)
    }
  },
}))

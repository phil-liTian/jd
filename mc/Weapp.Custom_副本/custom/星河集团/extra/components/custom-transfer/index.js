const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,

      observer: function (newVal) {
        this.setData({
          _isShow: newVal,
          _bottom: !newVal ? '-100%' : '0px',
        })
        if(!newVal){
          this.closepal()
        }
      },
    },
    cardno: {
      type: String,
      value: '',

      observer: function (newVal) {
        this.setData({
          cardno: newVal,
        })
        if (this.data.transtype == 2 && newVal) {
          this.gettransfereddata()
        }
      },
    },

    //转赠 || 转赠撤回
    transtype: {
      type: String,
      value: '',
      observer: function (newVal) {
        this.setData({
          transtype: newVal,
        })
      },
    },

    // 输入框密码位数
    valuelength: {
      type: Number,
      value: 0,
      // 监听输入框密码变化
      observer: function (newVal) {
        // 当输入框的值等于6时
        let disa = newVal >= 6 ? false : true
        this.setData({
          isdisabled: disa,
        })
      },
    },
    // 输入框聚焦状态
    getfocus: {
      type: Boolean,
      value: false,
    },
    // 输入框初始内容
    inputvalue: {
      type: String,
      value: '',
    },
    // 输入框聚焦样式
    focusclass: {
      type: Boolean,
      value: false,
    },
    // 输入框格子数
    valuenum: {
      type: Array,
      value: [1, 2, 3, 4, 5, 6],
    },
    // 是否明文展示
    see: {
      type: Boolean,
      value: false,
    },
  },

  observers: {},

  pageLifetimes: {
    show () {
      if (common.isLogin()) {
        this.HasPaymentPassword()
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    paysetUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/setpassword`, // 设置支付密码地址,
    _isShow: false,
    _bottom: '-100%',
    isSetpas: null,
    isdisabled: true,
    isrevoke: true,
    active1: false,
    active2: false,
    transtep1: true,
    transtep2: false,
    transtep3: false,
    transtep4: false,
    transtep5: false,
    disabledstep1: true,
    disabledstep2: true,
    previousCursor1:0,
    subscribeMessageConfig: [
      {
        msgkey: 602, 
        template: null,
      },
    ],
  },
  ready () { },
  /**
   * 组件的方法列表
   */
  methods: {
    // 关闭弹框
    closepal () {
      // 只关闭弹框，因为我也不知道有没有登记成功
      this.setData({
        _isShow: false,
        _bottom: '-100%',

        input1: '',
        input2: '',
        inputvalue: '',
        valuelength: 0,
        disabledstep1: true,
        disabledstep2: true,
        active1: false,
        active2: false,
        transtep1: true,
        transtep2: false,
        transtep3: false,
        transtep4: false,
        transtep5: false,
        previousCursor1:0,
      })
      this.triggerEvent('closeCB')
    },

    // 我知道了
    knowtap () {
      this.setData({
        _isShow: false,
        _bottom: '-100%',
      })
      //重新刷新当前页面
      this.triggerEvent('closeCB')
      wx.navigateBack({
        delta: 1,
      })
    },

    // setp1 输入
    handleinput1: function (e) {
      let value = e.detail.value.replace(/\D/g, '')  // 去除非数字字符
      let cursor = e.detail.cursor
      let previousCursor1 = this.data.previousCursor1
      let input1 = this.data.input1
      if (cursor > previousCursor1) {
        //输入时
        input1 = this.formatPhoneNumber(value)
      } else if (cursor < previousCursor1) {
        //删除时
        input1 = input1.slice(0, input1.length - 1)
      }

      this.setData({
        previousCursor1: cursor,
        input1,
      })
    },

    // setp1 焦点消失
    handleblur1 (e) {
      // 校验输入的手机号
      let trimstr = this.data.input1.replace(/\s+/g, '')
      let active1 = this.data.active1
      if (!common.isMobile(trimstr)) {
        wx.showToast({
          title: '请填写正确的手机号',
          icon: 'none',
          duration: 2000,
        })
        active1 = false
      } else {
        active1 = true
      }

      this.setData({
        disabledstep1: active1 ? false : true,
        active1,
      })
    },

    

    formatPhoneNumber: function (value) {
      let newValue = ''
      for (let i = 0; i < value.length; i++) {
        if (i === 3 || i === 7) {
          newValue += ' '
        }
        newValue += value[i]
      }
      return newValue
    },

    handleinputnew1 (e) {
      let text = e.detail.value
      let len = text.length
      let textnew = ''
      if (len == 4 || len == 9) {
        let phone1 = text.substr(0, len - 1)
        let phone2 = text.substr(len - 1)
        textnew = `${phone1} ${phone2}`
      }
      this.setData({
        inputnew1: textnew,
      })
    },

    //step1下一步
    gonext1 () {
      if (this.data.disabledstep1) return
      this.checkTransferMoney()
    },

    //校验转赠金额
    checkTransferMoney () {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardNo: this.data.cardno,
        receiveMobile: this.data.input1.replace(/\s*/g,''),
      }

      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/CheckPresent`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1 && res.d.data) {
            this.setData({
              transtep2: true,
              transtep1: false,
              input2:this.data.input1,
            })
          } else {
            common.showToast(res.d.msg)
            return
          }
        },
      })
    },


    //step2下一步
    gonext2 () {
      this.setData({
        transtep3: true,
        transtep2: false,
      })
    },

    //step3
    gonext3 (){
      if(this.data.disabledstep3)return
      this.setData({
        transtep4: true,
        transtep3: false,
      })
    },

    // 获得焦点时
    getfocus () {
      this.setData({
        focusclass: true,
      })
    },
    // 失去焦点时
    blur () {
      this.setData({
        focusclass: false,
      })
    },

    // 点击聚焦
    setfocus () {
      this.setData({
        getfocus: true,
      })
    },

    // 获取输入框的值
    getvalue (data) {
      // 设置空数组用于明文展现
      let valarr = []
      // 获取当前输入框的值
      let nowval = data.detail.value.substr(0, 6)
      // 遍历把每个数字加入数组
      for (let i = 0; i < 6; i++) {
        valarr.push(nowval.substr(i, 1))
      }
      // 获取输入框值的长度
      let valuelength = data.detail.value.length
      // 更新数据
      this.setData({
        valuelength,
        valarr,
        inputvalue: nowval,
      })
    },

    //step3 输入支付密码
    gonext3 () {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardNo: this.data.cardno,
        cardPwd: this.data.inputvalue,
        receiveMobile: this.data.input2.replace(/\s*/g,''),
      }

      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/CardNewPresent`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            this.setData({
              transresult: res.d.data,
              transtep4: true,
              transtep3: false,
            })
            this.triggerEvent('sendno', this.data.transresult.recordNo)
          } else {
            common.showToast(res.d.msg)
          }
        },
      })
    },

    // 确认撤回转赠
    confirmrevoke () {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardNo: this.data.cardno,
      }

      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/CancelCardPresent`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            this.setData({
              isrevoke: false,
            })
            //回到我的卡包页
            let cardurl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/mycardbag`
            common.goRoutePage(cardurl)
          }
        },
      })
    },

    // 查询当前卡转增信息
    gettransfereddata () {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardNo: this.data.cardno,
      }

      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetCardPresentRecord`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            this.setData({
              transdata: res.d.data,
            })
          }
        },
      })
    },

    // 是否已设置支付密码
    HasPaymentPassword () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/HasPaymentPassword`, postData, {
        successCallback: res => {
          let isSetpas = this.data.isSetpas
          if (res.d.bizCode == 1) {
            isSetpas = true
          } else {
            isSetpas = false
          }
          this.setData({
            isSetpas,
          })
        },
      })
    },

    // 去设置密码
    gotoset () {
      common.goRoutePage(this.data.paysetUrl)
    },
  },
})

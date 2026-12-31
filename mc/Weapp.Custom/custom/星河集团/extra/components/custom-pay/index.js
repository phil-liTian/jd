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
        if(newVal){
          this.getfocus()
        }
      },
    },

    //用于传卡名称
    ctype:{
      type: String,
      value: '',

      observer: function (newVal) {
        this.setData({
          ctype: newVal,
        })
      },
    },

    //卡包单张卡跳去支付页不展示支付顺序
    cardsigle:{
      type: String,
      value: '0',

      observer: function (newVal) {
        this.setData({
          cardsigle: newVal,
        })
      },
    },

    //副卡需要传activityId查询适用商家
    activityId:{
      type: String,
      value: '',

      observer: function (newVal) {
        this.setData({
          activityId: newVal,
        })
      },
    },

    //用于传卡等级主卡副卡，适用商家传参
    clevel:{
      type: String,
      value: '',

      observer: function (newVal) {
        this.setData({
          clevel: newVal,
        })
      },
    },

    //用于传卡等级主卡副卡，适用商家传参
    cardno:{
      type: String,
      value: '',

      observer: function (newVal) {
        this.setData({
          cardno: newVal,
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
        let disa = newVal >= 6?false:true
        this.setData({
          isdisabled:disa,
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
  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _bottom: '-100%',
    isSetpas: null,
    paysetUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/setpassword`, // 设置支付密码地址,
    remitUrl: '',
    isdisabled:true,
  },

  ready () {
    if(common.isLogin()){
        this.HasPaymentPassword()
      }
  },
  /**
   * 组件的方法列表
   */
  methods: {
    // 关闭弹框
    closepal () {
      this.setData({
        _isShow: false,
        _bottom: '-100%',
        valuelength:0,
        valarr:[],
        inputvalue:'',
      })
      this.triggerEvent('closeCB')
    },

    // 去设置密码
    gotoset () {
      common.goRoutePage(this.data.paysetUrl)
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
      let nowval = data.detail.value.substr(0,6)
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
            isSetpas:isSetpas,
          })
        },
      })
    },
    
    // 校验输入的密码
    CheckCardPwd () {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardPwd:this.data.inputvalue,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/CheckCardPwd`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1 && res.d.data) {
            // 输入的支付密码和之前设置的一致，则跳去付款页
            this.closepal()
            
            // 付款页地址
            let url = ''
            if(this.data.ctype){
              url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/remit?cardName=${this.data.ctype}&cardLever=${this.data.clevel}&cardActivityID=${this.data.activityId}&cardsigle=${this.data.cardsigle}&cardno=${this.data.cardno}`
            }else{
              url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/remit?cardLever=${this.data.clevel}&cardActivityID=${this.data.activityId}&cardsigle=${this.data.cardsigle}&cardno=${this.data.cardno}`
            }

            common.goRoutePage(url)
          }else{
            common.showToast(res.d.msg)
          }
        },
      })
    },
  },
})

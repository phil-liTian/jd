const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const siteCommon = require('../../../utils/config/site.js')

const app = getApp()

Page(
  master.build({
    data: {
      mybagUrl:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/mycardbag`,// 我的卡包页
      step1: true,
      step2: false,
      step3: false,
      step4: false,
      userPhone: '',
      isCountDown: false, // 是否获取短信验证码
      countNum: '60',
      disabledstep: 'disabled', // 下一步
      valuenum: [1, 2, 3, 4, 5, 6],
      inputvalue1: '', // 密码1
      inputvalue2: '', // 密码2
      inputvalue3: '', // 支付密码
      focusclass: false,
      see: false,
      lasttime: 3,
      usecode: true, // 默认用验证码验证
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let userPhone = common.getCookie(siteCommon.Cookie_Mobile)
      let str = `${userPhone.substring(0, 3)} ${userPhone.substring(3, 7)} ${userPhone.substring(7, 11)}`
      this.setData({
        userPhone: str,
      })
    },

    // 点击用密码验证
    usepas () {
      this.setData({
        usecode: false,
      })
    },

    // 获取验证码
    GetSendVCode () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/SendVCode`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            this.countdown()
            this.setData({
              isCountDown: true,
            })
            common.showToast('验证码发送成功')
          } else {
            common.showToast(res.d.msg)
          }
        },
        errorCallback: err => {
          common.showToast(err.e)
          return false
        },
      })
    },
    // 获取验证码后倒计时
    countdown () {
      let countNum = this.data.countNum
      this.setData({
        timer: setInterval(() => {
          countNum--
          this.setData({
            countNum: countNum,
          })
          // 倒计时过程
          if (countNum == 0) {
            clearInterval(this.data.timer)
            // 关闭定时器之后
            this.setData({
              isCountDown: false,
              countNum: '60',
            })
          }
        }, 1000),
      })
    },

    // 获取输入的验证码内容
    bindoldNoteCode (e) {
      let disabledstep = this.data.disabledstep
      var msg = e.detail.value
      disabledstep = msg ? '' : 'disabled'
      this.setData({
        phonecode: msg,
        disabledstep: disabledstep,
      })
    },
    // step1下一步
    gonext1 () {
      if (this.data.usecode) {
        this.codetype()
      } else {
        this.CheckCardPwd()
      }
    },
    // 用验证码方式
    codetype () {
      let postData = {
        MallID: getApp().globalData.mallId,
        vCode: this.data.phonecode,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/CheckVCode`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1 && res.d.data) {
            this.setData({
              step1: false,
              step2: true,
            })
          } else {
            this.setData({
              oldNoteCode: '',
              disabledstep: true,
            })
            common.showToast(res.d.msg)
          }
        },
      })
    },

    // 用支付密码方式，验证输入密码对不对
    CheckCardPwd () {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardPwd: this.data.inputvalue3,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/CheckCardPwd`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1 && res.d.data) {
            // 输入的支付密码和之前设置的一致则跳下一步
            this.setData({
              step1: false,
              step2: true,
              valuelength: 0,
              valarr: [],
            })
          } else {
            this.setData({
              valuelength:0,
              valarr: [],
              inputvalue3:'',
            })
            common.showToast(res.d.msg)
          }
        },
      })
    },

    // step2下一步
    gonext2 () {
      if(this.data.inputvalue1.length<6){
        common.showToast('密码位数不足')
        return
      }
      
      this.setData({
        step2: false,
        step3: true,
        valuelength: 0,
        valarr: [],
      })
    },

    // step3下一步
    gonext3 () {
      if (this.data.inputvalue2 != this.data.inputvalue1) {
        common.showToast('密码不一致请重新输入')
        this.setData({
          inputvalue2: '',
          valarr: [],
          valuelength: 0,
        })
        return
      }
      // changeType：1 找回密码 2：修改密码|设置密码 3：原密码修改密码
      // 设置密码只需要传newPwd
      let postData = {}
      if (this.data.phonecode) {
        postData = {
          MallID: getApp().globalData.mallId,
          vCode: this.data.phonecode,
          changeType: 2,
          newPwd: this.data.inputvalue2,
        }
      } else {
        postData = {
          MallID: getApp().globalData.mallId,
          changeType: 3,
          oldPwd: this.data.inputvalue3,
          newPwd: this.data.inputvalue2,
        }
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/UpdatePassword`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1 && res.d.data) {
            this.setData({
              step3: false,
              step4: true,
              valuelength: 0,
              valarr: [],
            })
            this.timeInterval()
          } else {
            this.setData({
              inputvalue2: '',
            })
            common.showToast(res.d.msg)
          }
        },
        errorCallback: err => {
          common.showToast(err.e)
        },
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
    getvalue1 (data) {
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
        inputvalue3: nowval,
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
        inputvalue1: nowval,
      })
    },

    // 获取输入框的值
    getvalue2 (data) {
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
        inputvalue2: nowval,
      })
    },

    // 最后一步处理倒计时
    timeInterval () {
      let lasttime = this.data.lasttime
      var interval = setInterval(() => {
        if (lasttime > 1) {
          lasttime--
          this.setData({
            lasttime,
          })
          console.log('lasttime', lasttime)
        } else {
          // 返回我的卡包页
          clearInterval(interval)
          common.goRoutePage(this.data.mybagUrl)
        }
      }, 1000)
      this.setData({
        interval,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      clearInterval(this.data.interval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      clearInterval(this.data.interval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
  })
)

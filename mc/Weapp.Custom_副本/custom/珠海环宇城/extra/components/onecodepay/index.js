// const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Component({
  options: {
    multipleSlots: true,
  },
  externalClasses: [],
  /**
   * 组件的属性列表
   */
  properties: {
    payshow: {
      type: Boolean,
      value: false,
      immediate: true,
      observer: function (newVal) {
        this.setData({
          payshow: newVal,
        })

        if(newVal){
          this.GetMemberCode()
        }
      },
    },

    taptype: {
      type: String,
      value: '',
      immediate: true,
      observer: function (newVal) {
        this.setData({
          taptype: newVal,
        })
      },
    },
  },

  data: {
    username:'',
    identityID:'',
    showstep1:true, // 未开通第一步
    ischeck:false,
    opensuccess:null,// 是否签约
    protoUrl:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ZHHYC/protocolpg`,// 一码付协议
    qrCodeShowLoading:false,
  },
  
  ready () {
  },
  pageLifetimes: {
    show () {
      if(this.data.unbind){
        this.closecodepop()
        this.setData({
          opensuccess: null,
          unbind:  false,
          showstep1: true,
        })
        this.GetMemberCode()
      }
    },
  },
  methods: {
    unbindHandler (){
      this.setData({
        taptype: 3,
        unbind: true,
        showstep1: false,
        opensuccess: false,
      })
    },
    // 第一步的返回
    closestep1 (){
      this.setData({
        payshow:false,
      })
    },
    // 第二步的返回
    closestep2 (){
      this.setData({
        showstep1:true,
      })
      if(this.data.unbind) {
        this.setData({
          opensuccess: !!this.data.qrcodeImg,
          taptype: 1,
        })
      }
    },
    // 下一步
    nextstep (){
      this.setData({
        showstep1:false,
      })
    },

    // 勾选协议
    checktap (){
      let ischeck = this.data.ischeck
      this.setData({
        ischeck:!ischeck,
      })
    },

    // 关闭一码付弹框
    closecodepop (){
      this.setData({
        payshow:false,
      })
      clearInterval(this.data.setListInterval)
    },

    inputinfo1 (e){
      let val = e.detail.value
      this.setData({
        username:val,
      })
    },

    inputinfo2 (e){
      let val = e.detail.value
      this.setData({
        identityID:val,
      })
    },

    // 确认提交
    confirmtap (){
      if(this.data.username==''){
        common.showToast('请输入姓名')
        return
      }else if(this.data.identityID==''){
        common.showToast('请输入身份证号')
        return
      }else if(!this.data.ischeck){
        common.showToast('请勾选一码付协议')
        return
      }
      let postData = {
        MallID: getApp().globalData.mallId,
        registeredName:this.data.username,
        registeredIDNo:this.data.identityID,
        returnUrl:`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/ZHZX/SignInAsMember`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            // 签约成功
            let url = res.d.data
            common.goRoutePage(url)
          }else{
            common.showToast(res.d.msg)
          }
        },
      })
    },

    // 跳转协议
    goprotocol (e){
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
    // 会员信息查询
    GetMemberCode () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/ZHZX/GetMemberCode`, postData, {
        successCallback: res => {
          let taptype = this.data.taptype
          if (res.d.bizCode == 1) {
            // 签约成功
            let result = res.d.data
            let opensuccess = this.data.opensuccess
            if(result.qrCode){
              // 有code直接显示 一码付二维码
              opensuccess = true
              const qrcodeImg = `${getApp().globalData.domain}a/custom/Common/QrCode?qr=${result.qrCode}`
              this.setData({
                qrcodeImg,
              })

              // 每五分钟自动刷新一次一码付
              clearInterval(this.data.setListInterval)
              var setListInterval = setInterval(()=> {
                this.getMallCardNew()
              }, 300000)
              this.setData({
                setListInterval: setListInterval,
              })
              
            }else{
              // 没有开通
              opensuccess = false
              taptype = 3
            }
            this.setData({
              opensuccess,
              taptype,
            })
          }else{
            taptype = 3
            // 未签约成功
            this.setData({
              showstep1:true,
              opensuccess:false,
              taptype,
            })
          }
        },
      })
    },

    // 票券领取
    GetTicket () {
      let postData = {
        MallID: getApp().globalData.mallId,
        returnUrl:`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/ZHZX/TicketCollection`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let url = res.d.data
            common.goRoutePage(url)
          }else{
            common.showToast(res.d.msg)
          }
        },
      })
    },

    // 一码付
    getMallCardNew: function (e) {
      let qrCodeShowLoading = this.data.qrCodeShowLoading
      this.setData({
        qrCodeShowLoading: true,
      })
      setTimeout(() => {
        this.setData({
          qrCodeShowLoading: false,
        })
      }, 500)
      
      this.GetMemberCode()
    },
  },
})

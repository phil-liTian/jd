// components/mc-popprotocol/mc-popprotocol.js

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    cancelText: {
      type: String,
      value: '取消',
    },
    confirmText: {
      type: String,
      value: '我接受',
    },
    agreementName:{
      type: String,
      value: '',
    },
    agreementContent: {
      type: String,
      value: '',
    },
    isShow: {
      type: Boolean,
      value: false,
    },
    isConfirm: {
      type: Boolean,
      value: false,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isShow: false,
    isConfirm:false,
    agreement: {},
  },

  /**
   * 组件的方法列表
   */
  methods: {
    // getProtocol() { //外部调用此方法展示弹出层
    //   //模拟数据
    //   this.setData({
    //     agreement: {
    //       AgreementName: '这是标题',
    //       AgreementContent: '这是内容这是内容这是内容这是内容这是内容',
    //     },
    //   })
    //   this.setData({
    //     isShow: true,
    //   })
    // },
    handleCancel() {
      this.triggerEvent("NotAcceptCallBack");
      this.setData({
        isShow: false,
      })
    },
    handleConfirm() {
      this.triggerEvent("AcceptCallBack");
      // this.setData({
      //   isShow: false,
      // })
    },
  
    stopPageScroll() { return },
  },
})

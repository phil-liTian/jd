// views/storedCard/components/realNameAuth.js
const common = require('../../../../utils/common')
const api = require('../../../../utils/config/api.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function(newVal, oldVal) {
        if (newVal) {
          this.checkNeedAuth()
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    realNameAuthObj: {
      show: false,
      name: '',
      cardNo: '',
      DialogContent: {
        tit: '实名认证',
        cancleBtn: '', //为空时候不显示
        confirmBtn: '提交',
        isShowBottomBtn: true, //显示底部按钮
        isShowClose: true, //是否展示X 关闭
      },
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //检查是否需要授权
    checkNeedAuth() {
      common.invokeAPI(
        api.ApiRootUrl_storedCard + 'member/checkUserAuth',
        {
          mallId: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res?.d?.data?.needAuth) {
              this.setData({
                ['realNameAuthObj.show']: true,
              })
            } else {
              this.triggerEvent('closeCallBack',{needAuth:false,authed:false})
            }
          },
          errorCallback: () => {
            this.triggerEvent('closeCallBack',{needAuth:false,authed:false})
          },
        }
      )
    },
    hideRealNameAuthpop() {
      this.setData({
        ['realNameAuthObj.show']: false,
      })
      this.triggerEvent('closeCallBack',{needAuth:true,authed:false})

    },
    HandleRealNameAuthConfirm() {
      const { name, cardNo } = this.data.realNameAuthObj

      if (common.isNullOrEmpty(name)) {
        common.showToast('请填写姓名')
        return
      }
      if (common.isNullOrEmpty(cardNo)) {
        common.showToast('请填写身份证号')
        return
      }
      common.invokeAPI(
        api.ApiRootUrl_storedCard + 'member/authenticate',
        {
          mallId: getApp().globalData.mallId,
          name: name,
          identityNo: cardNo,
        },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1) {
              this.setData({
                ['realNameAuthObj.show']: false,
              })
              this.triggerEvent('closeCallBack',{needAuth:true,authed:true})
            } else {
              common.showToast(res.d?.msg || '实名认证失败，请重试！')
            }
          },
          errorCallback:()=>{
            common.showToast(res.d?.msg ||  '实名认证失败，请重试！')
          }
        }
      )
    },
    bindNo(e) {
      this.setData({
        ['realNameAuthObj.cardNo']: e.detail.value,
      })
    },
    bindName(e) {
      this.setData({
        ['realNameAuthObj.name']: e.detail.value,
      })
    },
  },
})

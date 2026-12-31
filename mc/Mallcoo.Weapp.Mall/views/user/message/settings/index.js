const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js');
const app = getApp()

let _t1 = null
let _t2 = null
Page(
  master.build({
    data: {
      isInnerNotice: false,
      isShowComfirm: false,
      confirmbtnDisable: false,
      constr: ''
    },
    onLoad() {
      this.getSettings()
    },
    onUnload() {
      clearTimeout(_t1)
      clearInterval(_t2)
    },
    switchChange() {
      const isInnerNotice = !this.data.isInnerNotice
      this.setData({
        isInnerNotice
      }, () => {
        clearTimeout(_t1)
        _t1 = setTimeout(() => {
          if(!isInnerNotice) {
            this.setData({
              isShowComfirm: true,
              confirmbtnDisable: true
            }, () => {
              this.handleConfirm()
            })
            return
          }
          this.setSettings()
        }, 500)
      })
    },
    getSettings() {
      const self = this
      common.invokeAPI(
        api.ApiRoutUrl_Msg2 +  'notifyMessage/userMessageSetting',
        {
          mallId: getApp().globalData.mallId,
          channel: 8,
          userId: common.getUid()
        },
        {
          successCallback(res) {
            if(res.m === 1) {
              self.setData({isInnerNotice: !res.d})
            }
          },
          errorCallback() {
            //
          }
        }
      )
    },
    setSettings() {
      const self = this
      common.invokeAPI(
        api.ApiRoutUrl_Msg2 +  'notifyMessage/toggleMessage',
        {
          mallId: getApp().globalData.mallId,
          channel: 8,
          userId: common.getUid(),
          disabled: !self.data.isInnerNotice
        },
        {
          successCallback(res) {
            console.log(res)
            if(res.m !== 1) {
              //
            }
          },
          errorCallback() {
            //
          }
        }
      )
    },
    cancel() {
      this.setData({isShowComfirm: false, isInnerNotice: true, confirmbtnDisable: true, constr: ''})
    },
    confirm() {
      this.setData({isShowComfirm: false}, () => {
        this.setSettings()
      })
    },
    handleConfirm() {
      let n = 3
      this.setData({
        constr: `确定关闭 ${n}s`
      })
      _t2 = setInterval(() => {
        if(n === 1) {
          clearInterval(_t2)
          this.setData({
            constr: '确定',
            confirmbtnDisable: false
          })
          return
        }
        n -= 1
        this.setData({
          constr: `确定关闭 ${n}s`
        })
      }, 1000)
    }
  })
)

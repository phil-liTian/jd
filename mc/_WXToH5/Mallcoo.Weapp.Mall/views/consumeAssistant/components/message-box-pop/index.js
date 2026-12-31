


const common = require('../../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    wrapStyle: {
      type: String,
      value:""
    },
    show: {
      type: Boolean,
      value: false,
      observer (newVal, oldVal) {
        if(newVal) {
          this.getUnReadMsg()
        }
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    messageList: []
  },
  ready(){
    // this.getUnReadMsg()
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
    handData(arr = []) {
      const today = new Date().setHours(0, 0, 0, 0);
      const yesterday = new Date(today - 86400000).setHours(0, 0, 0, 0);
      return arr.map(obj => {
        const produceTime = new Date(obj.produceTime);
        const oldTime = new Date(obj.produceTime);
        const key = produceTime.setHours(0, 0, 0, 0);
        let textValue = '';

        const hour = ('0' + oldTime.getHours()).slice(-2);
        const minute = ('0' + oldTime.getMinutes()).slice(-2);
        const day = ('0' + oldTime.getDate()).slice(-2);
        const month = ('0' + (oldTime.getMonth() + 1)).slice(-2);


        if (key === today) {
          textValue = '今天';
          obj.time = hour + ':' + minute;
        } else if (key === yesterday) {
          textValue = '昨天';
          obj.time = hour + ':' + minute;
        } else {
          textValue = (produceTime.getMonth() + 1).toString() + '月';
          obj.time = month + '-' + day + ' ' + hour + ':' + minute;
        }
        obj.text = textValue;
        return obj
      })
    },
    close() {
      this.triggerEvent('close')
    },
    receivePrize (e) {
      let data = {
        mallId: getApp().globalData.mallId,
        missionId: e.currentTarget.dataset.id
      }
      common.invokeAPI(`${getApp().globalData.domain}api/medal/mission/receivePrize`, data, {
        successCallback: (res) => {
          console.log(res)
          if (res.m == 1 && res.d) {
            wx.showToast({
              title: '领取成功'
            })
          } else {
            wx.showToast({
              title: res.e,
              icon: 'none'
            })
          }
        },
        errorCallback: (error) => {
          wx.showToast({
            title: error.e,
            icon: 'error'
          })
        }
      })
    },
    getUnReadMsg() {
      if(!common.isLogin()) {
        this.setData({
          isLogin: common.isLogin()
        })
        return 
      } 
      let data = {
        mallId: getApp().globalData.mallId,
        cursor:  null,
        limit: 20,
        read: false,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/assistantstd/messageBox/getUnRead`, data, {
        successCallback: (res) => {
          if (res.m == 1 && res.d) {
            let data = res.d.data, arr = []
            if (Array.isArray(data)) {
              arr = this.handData(data)
            }
            this.setData({
              messageList: [ ...arr],
            })
          }
          
        },
        errorCallback: (error) => {
          console.log(error)
        }
      })
    },
    gotoMsg() {
      common.goRoutePage(`${getApp().globalData.domain}a/view/assistant/${getApp().globalData.mallId}/messageBox`)
    }
  }
})


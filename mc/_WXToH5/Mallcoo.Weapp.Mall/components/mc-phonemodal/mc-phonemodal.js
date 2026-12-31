// views/park/components/PhoneModal/PhoneModal.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function (newVal) {
        this._oprate(newVal);
      }
    },
    phone: {
      type: String,
      value: '',
      observer: function (newVal) {
        let phoneList = []
        if (newVal != '') {
          phoneList = this.formatMobile(newVal)
        }
        this.setData({
          phoneList
        })
      }
    },
    isIphoneX: {
      type: Boolean,
      vale: false
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    isShowPhone: false,
    phoneList: [],
    isShowPanel: false
  },

  /**
   * 组件的方法列表
   */
  methods: {
    preventMove() { },
    _oprate(_isShow) {
      this.setData({
        isShowPhone: _isShow,
        isShowPanel: _isShow
      });
    },
    closePhoneBox(e) {
      this.setData({
        isShowPanel: false
      })
      setTimeout(() => {
        this.triggerEvent("close");
      }, 250)
    },
    makePhoneCall(e) {
      const { num } = e.currentTarget.dataset
      if (num === '') return
      wx.makePhoneCall({
        phoneNumber: num,
      });
      this.closePhoneBox();
    },
    formatMobile(newVal) {
      // 以,符号分割手机号
      let phoneList = newVal.replace(/，/g, ',').split(',');

      // 处理：和:分割电话号码在IOS上无法拨号的情况,删除号码中的非数字
      let mapPhoneList = phoneList.filter((item) => item !== '').map(item => {
        let phone = item
        if (phone.includes(':')) {
          let arr = phone.split(':')
          if (arr.length > 1) {
            phone = arr[arr.length - 1].replace(/\D+/g, '')
          }
        } else if (phone.includes('：')) {
          let arr = phone.split('：')
          if (arr.length > 1) {
            phone = arr[arr.length - 1].replace(/\D+/g, '')
          }
        }
        return {
          phoneLabel: item,
          phoneValue: phone
        }
      })
      return mapPhoneList
    }
  }
})

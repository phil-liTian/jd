const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

// components/mc-search/mc-search.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    inputData: {
      type: Object,
      value: {},
      observer: function(newval) {
        this.setData({
          commentinputData: newval,
          txtInput: newval.txtInput,
        })
        if (common.isNullOrEmpty(newval.placeholder)) {
          this.getSeachConfig()
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    foucus: false,
    txtInput: '',
    cancleName: '取消',
    commentinputData: { placeholder: '', showCancle: true },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    getSeachConfig() {
      const that = this
      var url = api.ApiRootUrl_Shopping + 'Config/GetMallConfigByMallID?_mid=' + getApp().globalData.mallId
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (!common.isNullOrEmpty(res?.d?.SearchDefault)) {
              that.setData({
                ['commentinputData.placeholder']: res.d.SearchDefault,
              })
            }
          },
        }
      )
    },
    handleblur(e) {
      this.setData({
        txtInput: e.detail.value,
        // foucus: false,
      })
      // if (!e.detail.value) {
      //   this.setData({
      //     cancleName: '搜索',
      //   })
      // }
      console.log('handleblur' + this.data.foucus, this.data.txtInput)
      this.triggerEvent('inputResult', this.data.txtInput)
    },
    bindlinkto() {
      // var url = getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/search';
      // common.goRoutePage(url,'redirectTo');
      wx.navigateBack({
        delta: 1,
      })
    },
    clearSearch() {
      this.setData({
        txtInput: '',
        cancleName: '取消',
        foucus: false,
      })
      console.log('clearSearch',this.data.foucus)
      this.triggerEvent('inputResult', this.data.txtInput)
    },
    handInput(e) {
      console.log('输入',this.data.foucus)
      this.setData({
        foucus: true,
        txtInput: e.detail.value,
        cancleName: '搜索',
      })
    },
    handleConfirm(e) {

      this.setData({
        txtInput: e.detail.value,
        foucus: false,
      })
      // if (!e.detail.value) {
      //   this.setData({
      //     cancleName: '搜索',
      //   })
      // }
      console.log('handleConfirm',this.data.foucus)

      // this.triggerEvent('inputResult', this.data.txtInput)
    },
    handleFocous(e) {
      this.setData({
        foucus: true,
      })
      // if (!e.detail.value) {
      //   this.setData({
      //     cancleName: '搜索',
      //   })
      // } else {
      //   this.setData({
      //     cancleName: '取消',
      //   })
      // }
      console.log(this.data.foucus,'聚焦')
    },
    cancel() {
      if (this.data.cancleName == '取消') {
        this.setData({
          txtInput: '',
          foucus: false,
        })
      }
      this.triggerEvent('inputResult', this.data.txtInput)
    },
  },
})

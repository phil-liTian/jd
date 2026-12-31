// components/ParkMenu/ParkMenu.js
const util = require('../../utils/util.js')
const common = require('../../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  externalClasses: ['custom-class'],
  properties: {
    isIphoneX: {
      type: Boolean,
      value: false,
      observer: function(newVal) {
        this.setData({
          _isIphoneX: newVal,
        })
      },
    },
    buttonList: {
      type: Array,
      value: [],
      observer: function(newVal) {
        this.setData({
          // _buttonList: newVal
        })
      },
    },
    highLightIndex: {
      type: Number,
      value: -1,
      observer: function(newVal) {
        this.setData({
          _highLightIndex: newVal,
        })
      },
    },
    highBtnId: {
      type: String,
      value: '',
      observer: function(newVal) {
        this.setData({
          _btnId: newVal,
        })
      },
    },
    parkId: {
      type: Number,
      value: -1,
      observer: function(newVal) {
        if (newVal == -1) {
          return
        }
        this.setData({
          _pid: newVal,
        })
        this.getMenu()
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isIphoneX: false,
    _highLightIndex: 0,
    _buttonList: [],
    _btnId: 0,
    _sadata_my_cars: {
      _btnEvent: 'my_cars',
      event_type: 'click',
    },
    _sadata_pay_record: {
      _btnEvent: 'pay_record',
      event_type: 'click',
    },
  },
  lifetimes: {
    created() {
      var app = getApp()
      this.app = app

      //this.getMenu();
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    getMenu() {
      const curhandle = this

      if (curhandle.data._pid == 0) {
        //如果外面传进来的Pid=0，则取第一个车场的PID
        const postData = {
          mallID: getApp().globalData.mallId,
          parkType: 1,
          // uuid: common.getLigthUID()
        }
        const api = getApp().globalData.domain + 'api/taikooli/Park/ParkInfoList'
        common.invokeAPI(api, postData, {
          successCallback: res => {
            if (util.isHasData(res)) {
              curhandle.setData({
                _pid: res.d[0].parkID,
              })
              curhandle.getButtonList()
            } else {
              curhandle.setData({
                _buttonList: [],
              })
              return
            }
          },
          errorCallback: err => {
            // common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
          },
        })
      } else {
        curhandle.getButtonList()
      }
    },
    getButtonList: function() {
      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
        parkID: this.data._pid,
      }
      const api = getApp().globalData.domain + 'api/taikooli/Park/ParkInfo'
      common.invokeAPI(api, postData, {
        successCallback: res => {
          const data = res.d
          data.buttonList.forEach(item => {
            item.icon = common.formatImgUrl(item.icon, 300, 300, 1, 60, '_raw')
            let url = item.url,
              hash = url.split('#')[1],
              urlNow = url.split('#')[0],
              suffix = `_ops_id=5&_ops_data=${encodeURIComponent(item.name)}`,
              gotourl = !common.isNullOrEmpty(urlNow.match(/\?.*/)) ? `${urlNow}&${suffix}` : `${urlNow}?${suffix}`
            gotourl = hash ? `${gotourl}#${hash}` : gotourl
            item.url = gotourl
          })
          this.setData({
            _buttonList: data.buttonList.map(n => {
              if (n.name === '车辆缴费') {
                n.activeIcon = 'https://i1.mallcoo.cn/sp_mall/7f493b0a-c2be-42e6-bd0d-555c2e4ab6af.png'
              }
              if (n.name === '缴费记录') {
                n.activeIcon = 'https://i1.mallcoo.cn/sp_mall/774a3793-67e5-49e0-ba60-6761599bb800.png'
              }
              console.log('%c ===>', 'font-size:20px;color:#5c5c;', n)
              return n
            }),
          })
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },
    gotoPage: function gotoPage(e) {
      let dataset = e.currentTarget.dataset
      let url = dataset.url
      let id = dataset.id
      // this.triggerEvent('tapProxy', {url: url, type: id, sadata: this.data.sadata})
      if (id == this.data._pid + '3') {
        common.saAddEventArg(this.data._sadata_my_cars)
      } else if (id == this.data._pid + '2') {
        common.saAddEventArg(this.data._sadata_pay_record)
      }
      if (common.isNullOrEmpty(url)) {
        return
      }
      common.goRoutePage(url, 'redirectTo', false, true)
    },
  },
})

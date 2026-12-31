// views/shopping/components/areachoose/index.js
const common = require('../../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  // properties: {
  //   show: {
  //     type: Boolean,
  //     value: false,
  //     observer: function(newVal, oldVal) {
  //       this.setData({
  //         showService: newVal,
  //       })
  //       if (newVal) {
  //         this.gethighwayList()
  //       }
  //     },
  //   },
  // },

  /**
   * 组件的初始数据
   */
  data: {
    highwayList: [],
    serviceAreaList: [],
    selectedHighway: { highWayCode: '', highWaySimpleName: '全部高速' },
    selectedService: {},
    // selectedServiceArea: {},
    currentServiceAreas: [],
    inputData: {
      placeholder: '请输入服务区名称',
      showCancle: false,
      type: 'search',
    },
    searchKey: '',
    showService: false,
  },
  // onload: function () {
  //   this.getLocation()
  // },
  lifetimes: {
    ready () {
      this.getLocation()
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    serviceHandler () {
      this.setData({
        showService: true,
        searchKey: '',
      })
      this.gethighwayList()
    },
    getNearServiceArea () {
      let self = this
      // common.invokeAPI(
      //   `${getApp().globalData.domain}api/hbci/area/getNearServiceArea`,
      //   {
      //     mallId: getApp().globalData.mallId,
      //     lat: self.data.locationObj.lat,
      //     lng: self.data.locationObj.lng,
      //   },
      //   {
      //     successCallback: function (res) {
      //       console.log(res, 'newa')
      //       if (res.d?.bizCode === 1) {
      //         self.setData({
      //           selectedService: { ...res.d.data },
      //         })
      //         self.triggerEvent('areaselect', {
      //           serviceArea: { ...res.d.data },
      //         })
      //       }
      //     },
      //   }
      // )
      self.setData({
        selectedService: {serviceAreaName: '全部' },
      })
      self.triggerEvent('areaselect', {
        serviceArea: {serviceAreaName: '全部',isAll:true,id:0 },
      })
    },
    getLocation () {
      let self = this
      if(!common.isNullOrEmpty(self.data.selectedService.serviceAreaName)){
        return
      }
      // return new Promise((resolve, reject) => {
      wx.getLocation({
        type: 'wgs84',
        success: res => {
          const locationObj = {
            lat: res.latitude,
            lng: res.longitude,
          }
          self.setData({
            locationObj,
          })
          self.triggerEvent('setlocation', {locationObj})
          self.getNearServiceArea()
          // resolve()
        },
        fail: () => {
          self.getserviceAreaList(true)
          // reject()
        },
      })
      // })
    },
    inputResult (e) {
      // 搜索结果
      this.setData({
        searchKey: e.detail,
        selectedHighway: { highWayCode: '', highWaySimpleName: '' },
        // selectedService: {},
      })
      this.getserviceAreaList(false, true)
    },
    // 获取全部服务器
    gethighwayList () {
      const that = this
      common.invokeAPI(
        `${getApp().globalData.domain}api/hbci/area/getHighwayList`,
        { mallId: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            if (res?.d?.bizCode === 1 && res.d.data) {
              that.setData({
                highwayList: [
                  { highWayCode: '', highWaySimpleName: '全部高速' },
                ].concat(res.d.data),
              })
              that.getserviceAreaList()
            }
          },
        }
      )
    },
    // 获取全部服务区
    getserviceAreaList (isLocation = false, findHighway = false) {
      const that = this
      common.invokeAPI(
        `${getApp().globalData.domain}api/hbci/area/getServiceAreaList`,

        {
          mallId: getApp().globalData.mallId,
          highWayCode: this.data.selectedHighway.highWayCode,
          serviceKey: this.data.searchKey,
        },
        {
          successCallback: function (res) {
            if (res?.d?.bizCode === 1 && res.d?.data) {
              if (isLocation) {
                that.setData({
                  selectedService: res.d.data[0],
                })
                that.triggerEvent('areaselect', {
                  serviceArea: { ...res.d.data[0] },
                })
              } else if (findHighway) {
                let newHighwayList = that.data.highwayList.filter(item =>
                  res.d.data
                    .map(item1 => item1.highWayCode)
                    .includes(item.highWayCode)
                )
                that.setData({
                  highwayList: newHighwayList,
                  serviceAreaList: res.d.data,
                })
              } else {
                that.setData({
                  serviceAreaList: res.d.data,
                })
              }
            }
          },
        }
      )
    },
    onHighwaySelect (e) {
      const highway = e.currentTarget.dataset.highway
      this.setData({
        selectedHighway: highway,
      })
      this.getserviceAreaList()
    },
    HandleClose () {
      this.setData({
        showService: false,
      })
    },
    onServiceAreaSelect (e) {
      const serviceArea = e.currentTarget.dataset.servicearea
      this.triggerEvent('areaselect', {
        serviceArea: { ...serviceArea, show: true },
        show: false,
      })
      this.setData({
        selectedService: serviceArea,
        showService: false,
      })
    },
  },
})

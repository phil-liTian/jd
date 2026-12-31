// components/mc-address-picker/mc-address-picker.js
import common from '../../../../utils/common.js'
import api from '../../../../utils/config/api.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    initAddress: {
      type: Object,
      value: {},
      observer: function (newVal, oldVal) {
        if (Object.keys(newVal).length) {
          console.log('dagatatat--------', newVal)
          let self = this
          this.setData(
            {
              areaData: newVal,
              hideLastCol: false,
            },
            function () {
              self.initAddress()
            },
          )
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    scrollTop: 0,
    isShow: false,
    isVisible: false,
    selectedEle: '',
    hideLastCol: false,
    areaData: {
      Provice: '',
      City: '',
      County: '',
      town: '',
      ProvinceCode: '',
      CityCode: '',
      CountyCode: '',
      townCode: '',
    },
    provinceData: [], //省
    cityData: [], //市
    countyData: [], //区
    townData: [], //镇
    curIndex: 0, //当前选中项
  },

  /**
   * 组件的方法列表
   */
  methods: {
    hide: function () {
      this.setData(
        {
          isVisible: false,
          scrollTop: '',
        },
        () => {
          setTimeout(() => {
            this.setData({
              isShow: false,
            })
          }, 300)
        },
      )
    },
    show: function () {
      this.initAddressData()
      this.setData(
        {
          isShow: true,
          scrollTop: this.data.curIndex * 40,
        },
        () => {
          this.setData({
            isVisible: true,
          })
        },
      )
    },
    preventTouchMove: function () {
      return false
    },
    initAddress: function () {
      const self = this
      console.log('1', self.data)
      self.initAddressData(function (res) {
        res = {
          dataArr: res || [],
        }
        let nowR = res.dataArr.filter(item => item.selected)
        let nowItem = res.dataArr
        let isFinish = (nowItem.length > 0 && nowR.length > 0) || nowItem.length == 0
        self.setData({
          hideLastCol: isFinish && self.data.selectedEle != 'townData',
        })
        self.triggerEvent('initFinish', { isFinish: isFinish })
      })
    },
    //切换nav时获取数据
    handlePicker: function (e) {
      var type = e.currentTarget.dataset.type
      if (type == 'province') {
        this.getRegionData(0, 'provinceData', this.data.areaData.ProvinceCode)
      } else if (type == 'city') {
        this.getRegionData(this.data.areaData.ProvinceCode, 'cityData', this.data.areaData.CityCode)
      } else if (type == 'county') {
        this.getRegionData(this.data.areaData.CityCode, 'countyData', this.data.areaData.CountyCode)
      } else if (type == 'town') {
        this.getRegionData(this.data.areaData.CountyCode, 'townData', this.data.areaData.TownCode)
      }
    },
    handleSelect: function (e) {
      var that = this
      var dataset = e.currentTarget.dataset
      var i = dataset.idx
      var type = dataset.type

      if (type == 'province') {
        var Name = this.data.provinceData[i].Name,
          ID = this.data.provinceData[i].ID
        this.data.provinceData.forEach(function (item, index) {
          if (item.selected) {
            that.setData({
              ['provinceData[' + index + '].selected']: false,
            })
          }
        })

        this.setData({
          cityData: [],
          'areaData.Provice': Name,
          'areaData.ProvinceCode': ID,
          'areaData.City': '',
          'areaData.CityCode': '',
          'areaData.County': '',
          'areaData.CountyCode': '',
          'areaData.Town': '',
          'areaData.TownCode': '',
          ['provinceData[' + i + '].selected']: true,
        })

        this.getRegionData(ID, 'cityData', this.data.areaData.CityCode)
      } else if (type == 'city') {
        //选择当前列某一项时加select状态
        var Name = this.data.cityData[i].Name,
          ID = this.data.cityData[i].ID
        this.data.cityData.forEach(function (item, index) {
          if (item.selected) {
            that.setData({
              ['cityData[' + index + '].selected']: false,
            })
          }
        })
        this.setData({
          countyData: [],
          'areaData.CityCode': ID,
          'areaData.County': '',
          'areaData.CountyCode': '',
          'areaData.Town': '',
          'areaData.TownCode': '',
          ['cityData[' + i + '].selected']: true,
        })

        //获取当前选中项的子列数据并展示
        this.getRegionData(ID, 'countyData', this.data.areaData.CountyCode, function (data) {
          if (!data.length) {
            that.setData({
              hideLastCol: true,
              'areaData.City': Name,
            })
            that.hide()
            that.triggerEvent('getdata', { areaData: that.data.areaData })
          } else {
            that.setData({
              hideLastCol: false,
              'areaData.City': Name,
            })
          }
        })
      } else if (type == 'county') {
        var Name = this.data.countyData[i].Name,
          ID = this.data.countyData[i].ID
        this.data.countyData.forEach(function (item, index) {
          if (item.selected) {
            that.setData({
              ['countyData[' + index + '].selected']: false,
            })
          }
        })
        this.setData({
          'areaData.CountyCode': ID,
          'areaData.Town': '',
          'areaData.TownCode': '',
          ['countyData[' + i + '].selected']: true,
        })

        this.getRegionData(ID, 'townData', this.data.areaData.TownCode, function (data) {
          if (!data.length) {
            that.setData({
              hideLastCol: true,
              'areaData.County': Name,
            })
            that.hide()
            that.triggerEvent('getdata', { areaData: that.data.areaData })
          } else {
            that.setData({
              hideLastCol: false,
              'areaData.County': Name,
            })
          }
        })
      } else if (type == 'town') {
        var ID = this.data.townData[i].ID
        var Name = ''
        ID == 0 ? (Name = '') : (Name = this.data.townData[i].Name)
        this.data.townData.forEach(function (item, index) {
          if (item.selected) {
            that.setData({
              ['townData[' + index + '].selected']: false,
            })
          }
        })
        this.setData({
          'areaData.Town': Name,
          'areaData.TownCode': ID,
          ['townData[' + i + '].selected']: true,
        })
        this.hide()
        this.triggerEvent('getdata', { areaData: this.data.areaData })
      }
    },
    getRegionData: function (parentID, dataName, childrenID, callback, isInit) {
      var that = this
      isInit = isInit || false

      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'Region/GetChildren?parentID=' + parentID + `&type=1`,
        {},
        {
          successCallback: function (res) {
            if (!common.isNullOrEmpty(res.d.r)) {
              that.data.curIndex = 0
              res.d.r.forEach(function (item, index) {
                if (item.ID == childrenID) {
                  item.selected = true
                  that.data.curIndex = index
                } else {
                  item.selected = false
                }
              })
              if (dataName == 'townData') {
                res.d.r.splice(res.d.r.length, 0, {
                  Depth: 4,
                  ID: 0,
                  Name: '暂不选择',
                  ParentID: parentID,
                  ' ZipCode': null,
                  red: true,
                })
              }
              that.setData({
                selectedEle: dataName,
                [dataName]: res.d.r,
                scrollTop: that.data.curIndex * 40,
              })
            } else if (isInit && dataName == 'townData') {
              that.getRegionData(that.data.areaData.CityCode, 'countyData', that.data.areaData.CountyCode, callback)
              return
            }
            if (typeof callback == 'function') {
              callback(res.d.r || [])
            }
          },
          errorCallback: function (res) {
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        },
      )
    },
    getFinishResult: function (parentID, dataName, childrenID, callback) {
      var that = this
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'Region/GetChildren?parentID=' + parentID + `&type=1`,
        {},
        {
          successCallback: function (res) {
            if (!common.isNullOrEmpty(res.d.r)) {
              res.d.r.forEach(function (item) {
                if (item.ID == childrenID) {
                  item.selected = true
                  that.data.curIndex = index
                } else {
                  item.selected = false
                }
              })
            }
            if (typeof callback == 'function') {
              callback({
                dataArr: res.d.r || [],
              })
            }
          },
          errorCallback: function (res) {
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        },
      )
    },
    initAddressData: function (callback) {
      console.log(this.data.areaData)
      var code, beforeCode, name
      if (this.data.areaData.Town) {
        beforeCode = this.data.areaData.CountyCode
        code = this.data.areaData.TownCode
        name = 'townData'
      } else if (this.data.areaData.County) {
        if (this.data.areaData.City == this.data.areaData.County) {
          beforeCode = this.data.areaData.CityCode
          code = this.data.areaData.CountyCode
          name = 'countyData'
          this.setData({
            hideLastCol: true,
          })
        } else {
          beforeCode = this.data.areaData.CountyCode
          code = this.data.areaData.TownCode
          name = 'townData'
        }
      } else if (this.data.areaData.City) {
        if (this.data.areaData.Province == this.data.areaData.City) {
          beforeCode = this.data.areaData.ProvinceCode
          code = this.data.areaData.CityCode
          name = 'cityData'
          this.setData({
            hideLastCol: true,
          })
        } else {
          beforeCode = this.data.areaData.CityCode
          code = this.data.areaData.CountyCode
          name = 'countyData'
        }
      } else if (this.data.areaData.ProvinceCode) {
        beforeCode = this.data.areaData.ProvinceCode
        code = this.data.areaData.CityCode
        name = 'cityData'
      } else {
        beforeCode = 0
        code = this.data.areaData.ProvinceCode
        name = 'provinceData'
      }
      this.getRegionData(beforeCode, name, code, callback, true)
    },
  },
})

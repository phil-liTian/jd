import { getMall } from '../../apis/home'
import common from '../../../utils/common'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
    },
    changeMallData: {
      type: Object,
      value: {},
      observer: function (val) {
        if (!val) { 
          return
        }
        this.getMallByMallID()
        this.getMallList(val)
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    curMallName: '',
    curMallAddress: '',
    curMallDistance: '',
    curIsChecked: true,
    mallList: [], 
    checkIndex: -1,
  },

  methods: {
    stopTouchMove: function () { return },
    getLocation () {
      if (!this.data.getLocationPromise) { 
        this.data.getLocationPromise = new Promise((resolve) => {
          common.getLocation({
            // type: 'gcj02',
            // isHighAccuracy: true,
            compFunc (res) {
              resolve(res)
            },
            failFunc () { 
              resolve(null)
            },
          })
        })
      }
      return this.data.getLocationPromise
    },
    getMallByMallID () {
      const {  mallId } = getApp().globalData
      Promise.all([getMall({
        ID: mallId,
      }), this.getLocation()]).then(([res, location]) => { 
        if (res.d) {
          let curMallDistance = location ? common.getDistance(location.latitude, location.longitude, res.d.Location.latitude, res.d.Location.longitude) : 0
          this.setData({
            curMallName: res.d.Name,
            curMallAddress: res.d.City + res.d.District + res.d.Address,
            curMallDistance: curMallDistance ?  Math.round(curMallDistance) : 0,
          })
        }
      })
    },
    async getMallList (val) {
      const location = await this.getLocation()
      const { mallId } = getApp().globalData
      const mallList =!location ? val : val.map((item) => {
        if (item.location) {
          const { latitude, longitude } = location
          const {  latitude:la, longitude : lo} = item.location
          let distance = common.getDistance(latitude, longitude, la, lo)
          return {
            ...item,
            distance: Math.round(distance),
          }
        }
        return {
          ...item,
        }
      })
      this.setData({
        mallList: mallList.sort((a,b) => a.distance - b.distance),
      })
    },
    selectMall (e) {
      const { index } = e.currentTarget.dataset
      let mallList = this.data.mallList
      this.setData({
        checkIndex: index,
        mallList: mallList,
        curIsChecked: mallList[index].mallID === getApp().globalData.mallId,
      })
    },
    selectCurrent () { 
      this.setData({
        curIsChecked: true,
        checkIndex: -1,
      })
    },
    submitMall (){ 
      this.setData({
        isShow: false,
      })
      const { checkIndex, mallList, curIsChecked} = this.data

      if (curIsChecked) { 
        return
      }

      let mid = mallList[checkIndex].mallID
    
      getApp().setMallId(mid)
      common.setCookie('selectMallId', mid)
      const pageUrl = `https://m.mallcoo.cn/a/custom/${mid}/pointsTransfer/index?isSelected=1`
      common.goAuthPage(pageUrl)
    },
    closeMalls (){
      this.setData({
        isShow:false,
      })
    },
  },
})

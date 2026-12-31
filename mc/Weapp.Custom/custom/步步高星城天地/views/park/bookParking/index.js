const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
var util = require("../utils/util.js");

const app = getApp()
Page(
  master.build({
    data: {
      dfPlateNo:'',
      parkInfo:{},
      TimeConfig:[],
      isClick:false,
      curTime:'',
      endtime:'',
      plateList:[]
    },
    onShow () {
        this._parkInfo();
        this.data.isClick = false
        const historyCardList = JSON.parse(wx.getStorageSync('historyCardList') || '[]')
        if (historyCardList) {
          this.setData({
            plateList:historyCardList.reverse().slice(0,3)
          })
        }
    },
    onLoad: function () {
      this.getBindCarInfo()
     
    },
    _parkInfo () {
      const postdata = {
        MallID:getApp().globalData.mallId,
        UID:common.getUid()
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Parking/ParkingReservationAreaInfo`,postdata,{
        successCallback:(res) => {
          this.setData({
            parkInfo:res.d,
          })
          if (res.d.TimeConfig) {
            const min = res.d.TimeConfig[0].Minute;
            const nowDate = new Date()
            const curTime = common.dateFormat(nowDate,'HH:mm')
            const addMinutes = new Date(nowDate.setMinutes(nowDate.getMinutes() + min))
            console.log('addMinutes',addMinutes)
            const endtime = common.dateFormat(addMinutes,'HH:mm')
            this.setData({
              curTime,
              endtime,
              TimeConfig:res.d.TimeConfig
            })
          }
        }
      })
    },
    orderPark () {
      const isClick = this.data.isClick;
      if (isClick) {
        wx.showToast({
          icon: 'none',
          title: '请勿重复提交',
        })
        return;
      }
      this.setData({
        isClick:true
      })
      const postdata = {
        MallID:getApp().globalData.mallId,
        UID:common.getUid(),
        ParkAreaCode:this.data.parkInfo.AreaCode,
        PlateNo:this.data.dfPlateNo,
        Minute:this.data.TimeConfig[0].Minute,
        PayMethod:2
      }
      wx.showLoading({
        title: '提交中',
      })
      const hisList = JSON.parse(wx.getStorageSync('historyCardList') || '[]')
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Parking/ParkingReservationCreateOrder`,postdata,{
        successCallback:(res) => {
          this.setPlateNo(hisList,this.data.dfPlateNo)
          wx.hideLoading()
          wx.showToast({
            title: '预约成功',
            duration: 1500,
          })
          setTimeout(() =>{
            const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/BBG/parkingRecord`
            common.goRoutePage(url)
          },1500)
        },
        errorCallback:(err) => {
          common.showToast(err.e)
          this.setData({
            isClick:false
          })
        }
      })
    },
    setPlateNo(origin,dfPlateNo) {
      const value = [...new Set([...origin, dfPlateNo])]
      wx.setStorageSync('historyCardList', JSON.stringify(value))
      // this.setData({
      //   plateList: value
      // })
    },
    getBindCarInfo () {
      const postdata = {
        MallID:getApp().globalData.mallId,

      }
      util.invokeAPI_Util(util.apiPrefix("/BindCar/GetBindCarInfo_min"), postdata).then(res => {
        console.log('绑定车辆',res)
        const BindCarInfo = res.d.BindCarInfo;
        if (BindCarInfo.length > 0) {
          const bindCardPlate = BindCarInfo[0].PlateNo
          this.setData({
            dfPlateNo:bindCardPlate
          })
        }
      })
    },
    _tapEvent (e) {
      console.log(e)
      this.setData({
        dfPlateNo: e.detail.plateNo
      })
    },
    history_tap (e) {
      this.setData({
        dfPlateNo: e.currentTarget.dataset.plateno,
      })
    },

    onReachBottom: function () {
    },

  })
)

const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const siteCommon = require('../../../utils/config/site.js')
const app = getApp()

Page(
  master.build({
    data: {
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
    },
    //
    onLoad: async function (options) {
      console.log("传入车牌：",options.plate)
      var parkHomePage = `${getApp().globalData.domain}/a/parking/${getApp().globalData.mallId}/home/index`
      var parkRes = await this.getParkId();
      if(parkRes.m!=1){
        common.showToast(plateInfoRes.e)
        return
      }
      if (parkRes.m!=1 || !options.plate) {
        common.goRoutePage(parkHomePage, 'redirectTo')
      }
      var parkId=parkRes.d
      var plateInfoRes=  await this.getUserInfoByPlateNo(options.plate)
      if(plateInfoRes.m!=1){
        common.showToast(plateInfoRes.e)
        return
      }
      var  plateInfo=plateInfoRes.d
      var addBindCarPage = `${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}/BindCar/AddBindCar?pid=${parkId}&plate=${plateInfo.PlateNo}`
      var parkFeePage = `${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}/ParkFee/FeeDetails?pid=${parkId}&plate=${plateInfo.PlateNo}&barcode=`
      console.log("!common.isLogin()",!common.isLogin())
      if(!common.isLogin()){
        common.goRoutePage(parkFeePage, 'redirectTo')
        return
      }
      if (plateInfo.UID > 0) {
        common.goRoutePage(parkFeePage, 'redirectTo')
      } else {
        common.goRoutePage(addBindCarPage, 'redirectTo')
      }
    },
    //显示
    onShow: function () {},
    //获取车场id
    getParkId: function (plateNo) {
      let _this = this
      let res = new Promise(function (resolve, reject) {
        var postData = {
          MallId: getApp().globalData.mallId,
          PlateNo: plateNo
        }
        common.invokeAPI(getApp().globalData.domain + 'api/park/Park/list', postData, {
          successCallback: function (res) {
            if (res.m == 1 && res.d && res.d.length > 0) {
              resolve({
                m: 1,
                d: res.d[0].ID
              })
            } else {
              resolve({
                m: 0,
                e: typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e
              })
            }
          },
          errorCallback: function (res) {
            resolve({
              m: 0,
              e: typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e
            })
          },
        })
      })
      return res
    },
    getUserInfoByPlateNo: function (plateNo) {
      let _this = this
      let res = new Promise(function (resolve, reject) {
        var postData = {
          MallID: getApp().globalData.mallId,
          PlateNo: decodeURIComponent(plateNo)
        }
        common.invokeAPI(getApp().globalData.domain + 'api/customv3/HJ/GetUserInfoByPlateNo', postData, {
          successCallback: function (res) {
            if (res.m == 1 && res.d && res.d) {
                if(res.d.bizCode==1){
                  resolve({
                    m: 1,
                    d:{...res.d.data},
                  })
                }else{
                  resolve({
                    m: 0,
                    e: typeof (res.d.msg) == 'undefined' ? "网络异常,请重试" : res.d.msg
                  })
                }
            } else {
              resolve({
                m: 0,
                e: typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e
              })
            }
          },
          errorCallback: function (res) {
            resolve({
              m: 0,
              e: typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e
            })
          },
        })
      })
      return res
    }
  }),
)
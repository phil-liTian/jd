const app = getApp()
const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
var siteCommon = require('../../utils/config/site.js');
Page(
    master.build({
        data:{
            defaultProvince: '',
            dfPlateNo: '', //京123456  默认车牌号
            plateNo:'',  //输入的车牌号
            PlateNoList:[],
            parkName:'',
            parkId:-1,
            parkList:[],
            btn_disabled:false,
            parkcode:'',
            ConfigValue:{}
        },
        onLoad (options) {
            this.getParkList()
        },
        bindPark (e) {
            console.log(e)
            const index = e.detail.value;
            const {parkList,ConfigValue} = this.data;
            const parkId = parkList[index].ID
            const parkcode = ConfigValue[parkId]
            this.setData({
                parkName:parkList[index].ParkName,
                parkId,
                parkcode
            })
            this._getData(parkId)
        },
        getParkList () {
            const params = {
                mallID: getApp().globalData.mallId
            }
            common.invokeAPI(`${getApp().globalData.domain}api/park/Park/IndexList`,params,{
                successCallback:res => {
                    console.log('车场列表',res)
                    const parkList = res.d || [];
                    this.setData({
                        parkList
                    })
                    if (parkList.length > 0) {
                        const parkName = parkList[0].ParkName;
                        const parkId = parkList[0].ID

                        this.setData({
                            parkName,
                            parkId
                        })
                        this.getConfig(parkId)
                        this._getData(parkId)
                    }
                }
            })
        },
        getConfig(parkId) {
              var postData = {
                MallID: getApp().globalData.mallId,
                ConfigKey: "TXSSJ_parkcode"
                }
                common.invokeAPI(getApp().globalData.domain+"api/custom/MallExtentionConfig/GetMallExtentionConfig", postData, {
                  successCallback:(res) => {
                    try {
                        var ConfigValue = JSON.parse(res.d.ConfigValue);
                        console.log('ConfigValue',ConfigValue)
                        const parkcode = ConfigValue[parkId]
                        console.log('parkCode',parkcode)
                        this.setData({
                            parkcode,
                            ConfigValue
                        })
                    } catch (error) {
                    }
                     
                  },
                  errorCallback: function (res) {
                    
                  }
              });
          },
        _getData (parkId) {
            const params = {
                MallID:getApp().globalData.mallId,
                OpenId:common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || "",
                UUID: common.getLigthUID(),
                PID: parkId,
                UID:common.getUid()
            }
            common.invokeAPI(`${getApp().globalData.domain}api/park/Park/SwitchPark`,params,{
                successCallback:res => {
                    const PlateNoList = res.d.PlateNoList;
                    this.setData({
                        PlateNoList
                    })
                }
            })
        },
        delPlate () {
            this.setData({
                PlateNoList:[]
            })
            const postData = {
                MallID: getApp().globalData.mallId,
                ParkID: this.data.parkId,
                UID:  common.getUid(),
                OpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
                UUID: common.getLigthUID()
              };
              common.invokeAPI(`${getApp().globalData.domain}api/park/ParkFee/DelCommonPlates`, postData,{
                successCallback:res => {

                }
              })
             
        },
        history_tap (e) {
            this.setData({
                dfPlateNo: e.currentTarget.dataset.plateno
              });
        },
        _tapEvent(e) {
            let plateNo = e.detail.plateNo;
            this.setData({
              plateNo: plateNo,
            });
          },
          bindInvoince:common.throttle(function (){
            const {plateNo} = this.data;
            if (!plateNo) {
                common.showToast('请先输入车牌号！')
                return;
            }
            this.setData({
                btn_disabled:true
            })
            const params = {
                MallID:getApp().globalData.mallId,
            }
            common.invokeAPI(`${getApp().globalData.domain}api/customv3/TXSSJ/platauthreceipt`,params,{
                successCallback:res => {
                    console.log('开票',res)
                    if (res.d.data) {
                        // const url = (`${res.d.data.url}?carno=${this.data.plateNo}&parkcode=${this.data.parkcode}&token=${res.d.data.token}`)
                        const url = (`https://wx-ebopark-com.mallcoo.co/App/Receipt/open/?carno=${this.data.plateNo}&parkcode=${this.data.parkcode}&token=${res.d.data.token}`)
                        
                        this.setData({
                            btn_disabled:false
                        })
                        common.goRoutePage(url)
                    } else {
                        common.showToast(res.e || '服务器错误')
                        this.setData({
                            btn_disabled:false
                        })
                    }
                },
                errorCallback:() => {
                    this.setData({
                        btn_disabled:false
                    })
                }
            })
          },500),
        
    })
)
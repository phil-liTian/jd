import master from '../../../utils/app/master'
import common from '../../../utils/common'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import {freeParkingByPlateNo, getBindCar, bindCar,changeBindCar, parkBaseInfoWithoutDesc} from '../../../extra/apis/park'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import lxBehaviors from '../BindCar_c/lxBehavior'
var util = require('../utils/util.js')
Page(
  master.build({
    behaviors: [lxBehaviors],
    data: {
      pid: 0,
      subscribeMessageConfig: [
        {
          msgkey: 301,
          template: null,
        },
      ],
      resultModal: {
        isShow: false,
        result: 'success',
      },
      selectedPlateNo: '',
      ...getPageUrl([
        { pre: 'custom', name: 'add', next: 'parking/addBindCar' },
        { pre: 'custom', name: 'manage', next: 'parking/bindCarManageV2' },
        { pre: 'parking', name: 'parkFee', next: 'ParkFee/PayByPlate?pid=' },
      ]),
    },
    parkBaseInfoWithoutDesc () {
      parkBaseInfoWithoutDesc().then(res => {
        if (res.d) {
          this.setData({
            dfPlateNo: res.d.DefaultProvince,
          })
        }
      })

    },
    onLoad (options) {
      this.setData({
        manageUrl: `${this.data.manageUrl}?${common.objToQueryString(options)}`,
      })
      this.getRuleConfig()
      this.parkBaseInfoWithoutDesc()
      if (this.data.env) {
        this._getMCOpenid()
      }
    },
    onShow () {
      this.setData({
        oMCOpendID: this.options.MCOpendID || '',
      })
      this.getBindCar()
      this._getData()
    },
  
    getBindCar () {
      getBindCar().then(res => {
        if (res.d.bizCode !== 1) {
          return
        }
        const {
          SurplusTimesOfMonthByMall,
          SurplusTimesOfMonthByGroup,
          BindCarCountByMall,
          BindCarCountByGroup,
          BindCarTotalByMall,
          BindCarTotalByGroup,
          MallPlateNo,
          GroupPlateNo,
        } = res.d.data || {}

        const isSurplusTimesOfMonthByMall = SurplusTimesOfMonthByMall > 0 || (!SurplusTimesOfMonthByMall && SurplusTimesOfMonthByMall !== 0)
        const isSurplusTimesOfMonthByGroup = SurplusTimesOfMonthByGroup > 0 || (!SurplusTimesOfMonthByGroup && SurplusTimesOfMonthByGroup !== 0)
        this.setData({
          canSync: isSurplusTimesOfMonthByMall && isSurplusTimesOfMonthByGroup && BindCarCountByMall < BindCarTotalByMall,
          canAdd: isSurplusTimesOfMonthByMall && isSurplusTimesOfMonthByGroup && BindCarCountByMall < BindCarTotalByMall && BindCarCountByGroup < BindCarTotalByGroup,
          selectedPlateNo: this.data.selectedPlateNo || MallPlateNo?.[0]?.PlateNo || '',
          groupList: GroupPlateNo?.filter(n => !MallPlateNo.some(m => m.PlateNo === n.PlateNo))?.map(n => ({
            ...n,
            plateNo1: n.PlateNo?.substring(0, 2),
            plateNo2: n.PlateNo?.substring(2),
          })),
          bindCarInfo: MallPlateNo?.map(n => ({
            ...n,
            plateNo1: n.PlateNo?.substring(0, 2),
            plateNo2: n.PlateNo?.substring(2),
          })),
        })
      })
    },
    addPlateHandler () {
      this.handleBindCar({
        currentTarget: {
          dataset: {
            item: {
              PlateNo: this.data.plateNo,
              OpenId: this.data.mCOpendID,
              CarInputType: 0,
            },
          },
        },
      })
    },
    changeBindCar () {
      if (this.data.isLoading) {
        return
      }
      this.data.isLoading = true
      const { currentItem: item } = this.data
      changeBindCar({
        CarInputType: item.CarInputType,
        PlateNo: item.PlateNo,
        OpenId: this.data.mCOpendID,
      }).then(res => { 
        this.data.isLoading = false
        if (res.d.bizCode === 1) {
          this.setData({
            plateNo: '',
            selectedPlateNo: item.PlateNo,
            showBindErrorModal: false,
            errorType: '',
          })
          this.getBindCar()
          this.selectComponent('#plateKB').setData({
            plateArr: [this.data.dfPlateNo, '', '', '', '', '', '', ''],
          })
        } else { 
          this.setData({
            showBindErrorModal: true,
            errorType: 'change',
          })
        }
      }).catch(() => { 
        this.data.isLoading = false
        this.setData({
          showBindErrorModal: true,
          errorType: 'change',
        })
      })
    },
    async handleBindCar ({ currentTarget: { dataset: { item } } }) {
      this.setData({
        errorType: '',
      })
      if (this.data.isLoading) { 
        return
      }
      this.data.isLoading = true
      this.data.currentItem = item
      // 请求订阅消息
      await this.requestSubscribeMessageByMsgkey(301)
      bindCar({
        CarInputType: item.CarInputType,
        PlateNo: item.PlateNo,
        OpenId: this.data.mCOpendID,
      }).then(res => {
        this.data.isLoading = false
        if (res.d.bizCode === 1) {
          this.setData({
            plateNo: '',
            selectedPlateNo: item.PlateNo,
          })
          this.getBindCar()
          this.selectComponent('#plateKB').setData({
            plateArr: [this.data.dfPlateNo, '', '', '', '', '', '', ''],
          })
        } else {
          const code = res.d.bizCode
          if (code === 1155 || code === 1162) {
            if (code === 1155) {
              this.setData({
                showBindErrorModal: true,
                hasBindMobile: res?.d?.data?.Mobile || '',
                serviceTel: res?.d?.data?.Tel || '',
              })
              console.log('%c ===>', 'font-size:20px;color:#5c5c;',res )
              return
            }
            if (code === 1162) {
              let content_modal = '您本月绑定车辆次数已达上限，请下月再绑定'
              this.setData({
                isShow_modal2: true,
                isShowTitle_modal: false,
                title_modal: '',
                content_modal: content_modal,
                bttype_modal: 1,
                confirmText_modal: '确认',
                ywtype_modal: 0,
              })
            }
          } else {
            this.setData({
              isShow_modal2: true,
              isShowTitle_modal: false,
              title_modal: '',
              content_modal: res.d.msg || '抱歉，绑定失败。返回后请在车辆管理中管理您的车牌',
              bttype_modal: 1,
              confirmText_modal: '确认',
              ywtype_modal: 0,
            })
          }
        }
      }).catch(res => {
        this.data.isLoading = false
        setTimeout(() => {
          this.setData({
            isOpre: false,
          })
        }, 200)
        const code = res.d.bizCode
        if (code === 1155 || code === 1162 || code === 1156) {
          if (code === 1155) {
            this.setData({
              showBindErrorModal: true,
              hasBindMobile: res.d.Mobile || '',
              serviceTel: res.d.Tel || '',
            })
            return
          }
          let content_modal = ''
          if (code === 1162) {
            content_modal = '您本月绑定车辆次数已达上限，请下月再绑定'
          } else if (code === 1156) {
            content_modal = '抱歉，您绑定的车牌已达到上限。返回后请在车辆管理中管理您的车牌'
          }
          this.setData({
            isShow_modal2: true,
            isShowTitle_modal: false,
            title_modal: '',
            content_modal: content_modal,
            bttype_modal: 1,
            confirmText_modal: '确认',
            ywtype_modal: 0,
          })
        } else {
          this.setData({
            isShow_modal2: true,
            isShowTitle_modal: false,
            title_modal: '',
            content_modal: res.d.msg || '抱歉，绑定失败。返回后请在车辆管理中管理您的车牌',
            bttype_modal: 1,
            confirmText_modal: '确认',
            ywtype_modal: 0,
          })

        }
      })
    },
    selectPlate ({currentTarget: {dataset: {item}}}) {
      this.setData({
        selectedPlateNo: item.PlateNo,
      })
    },
    tapEvent (e) {
      let plateNo = e.detail.plateNo
      this.setData({
        plateNo: plateNo,
      })
    },
    getRuleConfig () {
      getDataByTemplate('parkSMCouponConfig', 'smRule', ['rule', 'couponName']) .then(res => {
        if(!res.show){
          return
        }
        this.setData({
          rule: res.list[0]?.rule,
          couponName: res.list[0]?.couponName,
        })
      })
    },
    cancelHandler () {
      this.setData({
        isShow: false,
      })
    },
    confirmHandler () {
      const {selectedPlateNo} = this.data
      const {CarInputType, PlateNo} = this.data.bindCarInfo.find(n => n.PlateNo === selectedPlateNo) || {}
      this.GoToFee(PlateNo, CarInputType)
    },
    getCoupon () {
      const {selectedPlateNo} = this.data
      if(!selectedPlateNo) {
        common.showToast('请选择车牌')
        return
      }
      freeParkingByPlateNo({
        PlateNo: selectedPlateNo,
      }).then(res => {
        if(res.d?.data?.freeParking) {
          this.setData({
            resultModal: {
              isShow: true,
              result: 'success',
            },
          })
        }else {
          this.setData({
            resultModal: {
              isShow: true,
              result: 'error',
              error: res?.d?.data?.rejectReason || res?.d?.msg,
            },
          })
        }
      }).catch(error => {
        this.setData({
          resultModal: {
            isShow: true,
            result: 'error',
            error: error?.d?.msg,
          },
        })
      })
    },
    setMcOpenid (mCOpendID) {
      const curHandle = this
      curHandle.setData({
        mCOpendID: mCOpendID,
      })
    },
    _getMCOpenid () {
      const curHandle = this
      let mCOpendID = common.getCookie(curHandle.data.mFwsName) || curHandle.data.oMCOpendID || ''
      if (mCOpendID != '') {
        if (curHandle.data.oMCOpendID != '') {
          common.setCookie(curHandle.data.mFwsName, curHandle.data.oMCOpendID, curHandle.data.mFwsExp)
        }
        curHandle.setMcOpenid(mCOpendID)
        return
      }
      // 获取车场配置信息
      util.invokeAPI_Util(util.apiPrefix('/BindCar/GetParkAuthConfig'), {
        MallID: curHandle.data.mallID,
        ParkID: curHandle.data.pid,
      }).then(res => {
        curHandle._GetParkAuthConfig_Suc_Handle(res)
      })
    },
    _GetParkAuthConfig_Suc_Handle (res) {
      const curHandle = this
      if (res.m == 1) {
        let data = res.d

        if (data.IsSupportNoPwdPay && (data.AuthChannels != null && data.AuthChannels.length > 0 && (util.inArray(data.AuthChannels, 2) || util.inArray(data.AuthChannels, 7)))) {
          let mCOpendID = common.getCookie(curHandle.data.mFwsName) || curHandle.data.oMCOpendID || ''
          if (mCOpendID == '') {
            let curpage = util.getCurentPageUrlWithArgs()
            curHandle.data.mFWS = `${curHandle.data.mDomain}/${getApp().globalData.mallId}${curHandle.data.mFWS}${encodeURIComponent(curpage)}`
            wx['redirectTo']({
              url: `/pages/index/index?url=${encodeURIComponent(curHandle.data.mFWS)}&__direct=true`,
            })
            return
          } else {
            if (curHandle.data.oMCOpendID != '') {
              common.setCookie(curHandle.data.mFwsName, curHandle.data.oMCOpendID, curHandle.data.mFwsExp)
              curHandle.setMcOpenid(curHandle.data.oMCOpendID)
            }
          }
        }
      }
    },
  })
)




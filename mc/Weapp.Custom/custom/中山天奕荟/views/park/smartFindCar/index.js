import master from '../../../utils/app/master'
import util from '../utils/util'
import common from '../../../utils/common'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import {getCarLocation,parkBaseInfoWithoutDesc} from  '../../../extra/apis/park'
Page(
  master.build({
    data: {
      ua_page: 'park',
      headTitle: '智慧停车',
      toolsList: [],
    },
    onLoad (options) {
      this.parkBaseInfoWithoutDesc()

      this.getData()
      const {mallId} = getApp().globalData
      this.setData({
        pid: this.options.pid,
        payurl: options.payurl || '', 
        redicturl: `${this.data.siteDaomain_map_url}${mallId}/shop/p0#parkfn=findcar&payurl=`,
      })
    },
    parkBaseInfoWithoutDesc () {
      parkBaseInfoWithoutDesc().then(res => {
        if(res.d) {
          this.setData({
            dfPlateNo: res.d.DefaultProvince,
          })
        }
      })

    },
    tapEvent (e) {
      let plateNo = e.detail.plateNo, isDisabled = e.detail.isDisabled
      this.setData({
        noCar: false,
        carInfo: null,
        plateNo: plateNo,
        isDisable: isDisabled,
      })
    },
    getData () {
      getDataByTemplate('parkConfig', 'smartFindCardBanner', ['photo', 'tips']).then(res => {
        this.setData({
          bannerConfig: res.list[0],
        })
      })
    },
    onReady () {
      this.parkkeyborder = this.selectComponent('#plateKB')
    },
    findCar () {
      this.setData({
        noCar: false,
        carInfo: null,
      })
      if(this.data.plateNo.length < 7) {
        common.showToast('请输入正确的车牌')
        return
      }
      this.selectComponent('#plateKB').hidePanel_N()

      getCarLocation({
        PageIndex: 1,
        PageSize: 16,
        ParkID: this.options.pid,
        PlateNo: this.data.plateNo,
      }).then(res => {
        if(!res.d || res.m !== 1) {
          this.setData({
            noCar: true,
          })
          return
        }
        const {payurl, redicturl} = this.data
        const item = res.d[0]
        item.dataHref = `${redicturl + (payurl === '' ? '' : (encodeURIComponent(`${decodeURIComponent(payurl)}&plateNo=${item.PlateNo}`)))}&maid=${item.MapAreaID}&fid=${item.FloorID}&plateNo=${encodeURIComponent(item.PlateNo)}&spaceNo=${item.SpaceNo}`
        this.setData({
          carInfo: item,
        })
      })
    },
    payFee () {
      const plate = this.data.plateNo
      if (!plate) {
        return
      }
      // 关闭键盘
      this.parkkeyborder.hidePanel_N()
      this.goToFee(plate)
    },
    goToFee (plate, carInputType = '') {
      debugger
      const {mallId} = getApp().globalData
      let url = util.createWholeUrl(`/${mallId}/ParkFee/FeeDetails?pid=${this.options.pid}&plate=${encodeURIComponent(plate)}&barcode=&carInputType=${carInputType !== '' ? carInputType : this.data.carInputType}`)
      util.newGoToPage(url)
    },
  })
)

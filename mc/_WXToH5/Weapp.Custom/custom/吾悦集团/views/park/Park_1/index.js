var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      defaultProvince: '',
      isBtnDisWrapShow: true,
      headTitle: '智能寻车',
      searchTxt: '',
      curSearchTxt: '',
      hasContent: false,
      isDelIcon: false,
      tip: '请输入您的车牌号', //后台配置文案
      hisList: [], //["沪12", "沪55C88"],
      pageSize: 16, //显示数量
      pageIndex: 1, //页码
      isSearch: false, //防止请求重复
      searchList: [],
      searchList1: [
        {
          Area: '3区',
          CarImage: 'http://i1.mallcoo.cn/mc/549f005c-3440-4fd4-a852-7f39759da3ef_500x1_3_0_0.jpg',
          FloorID: 1,
          FloorName: 'B2',
          MapAreaID: 'B33001',
          PlateNo: '鲁LST232',
          SpaceNo: '3001',
          isNav: true,
        },
      ], //无图片的列表
      searchPicList: [], //有图片的列表
      ck_hisS_fc: 'carKeyList',
      keyListCount: 5,
      showList: false,
      sHeight: 300,
      focusInput: false,
      //埋点信息
      _st_data: {
        _cp: 'Find/findcar',
        _tit: '智能寻车',
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      const curHandle = this
      this.setData({
        mallID: app.globalData.mallId,
        pid: parseInt(options.pid || 0),
        payurl: options.payurl || '',
        redicturl: `${curHandle.data.siteDaomain_map_url}${app.globalData.mallId}/shop/p0#parkfn=findcar&payurl=`,
      })
      console.log(this.data)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      const curHandle = this
      curHandle.inputHandle(curHandle.data.searchTxt)
      curHandle.getCarKeyList(true)

      wx.createSelectorQuery()
        .select('#topWrap')
        .boundingClientRect(rect => {
          if (rect != null) {
            curHandle.setData({
              sHeight: curHandle.data.minHeight - (rect.height || 0) - curHandle.data.topPx - 49 - (curHandle.data.isIphoneX ? 34 : 0) - 20 - 32,
            })
          }
        })
        .exec()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        path: shareUrl,
      }
    },
    _tapEvent (e) {
      let plateNo = e.detail.plateNo, isDisabled = e.detail.isDisabled
      console.log(plateNo,plateNo,plateNo)
      this.setData({
        searchTxt: plateNo,
        hasContent: plateNo.length >= 3,
        isBtnDisWrapShow: plateNo.length < 3,
      })
    },
    enterInput (e) {
      this.inputHandle(e.detail.value)
      this.data.focusInput = false
    },
    inputHandle (val) {
      val = util.trim(val)
      this.setData({
        isDelIcon: val.length > 1,
        hasContent: val.length >= 3,
        searchTxt: val.toUpperCase(),
      })
    },
    icon_del (e) {
      this.setData({
        searchTxt: '',
        hasContent: false,
        focusInput: true,
        isDelIcon: false,
        showList: false,
      })
      this.getCarKeyList()
    },
    getCarLocation (e) {
      let curHandle = this
      if (!curHandle.data.hasContent || curHandle.data.isSearch) {
        return
      }
      curHandle.data.isSearch = true

      //添加历史搜索
      let ckVal = `${curHandle.data.searchTxt},${common.getCookie(this.data.ck_hisS_fc) || ''}`
      common.setCookie(this.data.ck_hisS_fc, ckVal)
      let postData = {
        MallID: curHandle.data.mallID,
        ParkID: curHandle.data.pid,
        PlateNo: curHandle.data.searchTxt,
        PageIndex: curHandle.data.pageIndex,
        PageSize: curHandle.data.pageSize,
      }
      util
        .invokeAPI(util.apiPrefix('/Park/GetCarLocation'), postData)
        .then(res => {
          if (res != null && res.data.m != null && res.data.m == 1) {
            let data = res.data.d || [],
              hasPic = res.data.ips
            //data = curHandle.data.searchList1.concat(curHandle.data.searchList1);
            if (data.length > 0) {
              data.forEach(item => {
                item.dataHref =
                  curHandle.data.redicturl +
                  (curHandle.data.payurl == ''
                    ? ''
                    : `${encodeURIComponent(`${decodeURIComponent(curHandle.data.payurl)}&plateNo=${item.PlateNo}`)}&maid=${item.MapAreaID}&fid=${item.FloorID}&plateNo=${encodeURIComponent(item.PlateNo)}&spaceNo=${item.SpaceNo}`)
                item.PlateNoR = item.PlateNo.replace(curHandle.data.searchTxt, `<span style="color:#F5A623">${curHandle.data.searchTxt}</span>`)
              })
            }
            let sl = hasPic ? [] : data,
              spl = !hasPic ? [] : data
            curHandle.setData({
              searchList: curHandle.data.pageIndex == 1 ? sl : curHandle.data.searchList.concat(sl),
              searchPicList: curHandle.data.pageIndex == 1 ? spl : curHandle.data.searchPicList.concat(spl),
              showList: true,
              hasPic: hasPic,
            })
            console.log(curHandle.data.searchPicList)
          }
          curHandle.data.isSearch = false
          curHandle.setData({
            curSearchTxt: curHandle.data.searchTxt,
          })
        })
        .catch(res => {
          curHandle.data.isSearch = false
          curHandle.setData({
            curSearchTxt: curHandle.data.searchTxt,
          })
        })
    },
    hist_tap (e) {
      console.log(e)
      // this.inputHandle(e.currentTarget.dataset.his)
      this.setData({
        dfPlateNo: e.currentTarget.dataset.his,
      })
      this.data.searchTxt = e.currentTarget.dataset.his
      this.getCarLocation()
    },
    delHis (e) {
      common.setCookie(this.data.ck_hisS_fc, '')
      this.setData({
        hisList: [],
      })
    },
    getCarKeyList (isDef) {
      let val = common.getCookie(this.data.ck_hisS_fc) || ''
      if (util.toNullTrim(val) != '') {
        let carKeyList = val.split(',').filter((x, index, self) => {
          return x != '' && self.indexOf(x) === index
        })
        if (carKeyList.length > 0) {
          this.setData({
            hisList: carKeyList,
          })
          //this.inputHandle(carKeyList[0]);
        }
      }
      isDef && this.parkBase()
    },
    parkBase () {
      const curHandle = this
      let postData = {
        ParkID: curHandle.data.pid,
      }
      util.invokeAPI(util.apiPrefix('/Park/ParkBaseInfoWithoutDesc'), postData).then(res => {
        if (util.isHasData(res)) {
          if (res.data.d.DefaultProvince != undefined && util.toNullTrim(res.data.d.DefaultProvince) != '') {
            curHandle.setData({
              defaultProvince: res.data.d.DefaultProvince,
              dfPlateNo: res.data.d.DefaultProvince,
              searchTxt: res.data.d.DefaultProvince,
            })
          }
        }
      })
    },
    scroll (e) {
      const curHandle = this
      let sH = e.detail.scrollHeight,
        sT = e.detail.scrollTop
      // if(curHandle.data.searchList.length > 30 || curHandle.data.searchPicList.length > 30){
      //   return;
      // }
      if (sH - curHandle.data.sHeight - sT < 268) {
        if (curHandle.data.isSearch) {
          return
        }
        curHandle.data.pageIndex++
        curHandle.getCarLocation()
      }
    },
  })
)

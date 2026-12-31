const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const privacyConfig = require('../../../utils/app/privacyAgreement.js')
Page(
  master.build({
    
    data: {
      isFirstIn: true, // 是否首次进入
      ua_page:'home',
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, // 会员消息相关
      syncErrCode: 0, // 开卡失败状态
      isNotFillFieldForReCreateMallCard: false, // 重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, // 跳转地址集合
      giftHide: false, // 礼包是否关闭
      giftMemerberHide: false, // 完善个人资料是否关闭
      countdown: '刷新', // 刷新倒计时
      intervalStarted: false, // 倒计时是否开始
      ref: true, // 是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      // 测试绑定手机号码
      isShowPhone: false,
      nearby: {}, // 距离最近的一个商场对象
      isShowModal: false, // 距离弹窗
      popShow: false, // 弹窗广告的切换
      longImgPageIndex: 1, // 长图的pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData:{},
      setListInterval:'',
      qrCodeShowLoading: false,
      isShowDistributionInfo:false,
      IsGrayTheme: '',
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },{
          msgkey: 204,
          template: null,
        },{
          msgkey: 503,
          template: null,
        },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'home',
    },

    onReady: function () { 
      
    },
    onShow: function () {
      this.getMallLogo()
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()

      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
      wx.onAppShow((result) => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
      clearInterval(this.data.setListInterval)
    },
    onHide: function () {
      clearInterval(this.data.setListInterval)
    },
    onLoad: function (options) {
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      let loadPageData = {
        PageType: 1,
        Platform:11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData()
    },

    menuTap () {
      const that = this
      var json = that.data.pageJson
      var mainClass = 'wrap wrap_v2'
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 5) {
          if (json[item].leftMenuState == 'left_menu') {
            // 模板4时
            if (json[item].SideBar == 4) {
              let mallInfoList= that.getSortListNow(json[item].SideBarContent)

              let malldata = that.data.malldata
              // 当前城市
              let curcityidx = mallInfoList.findIndex((mitem)=>{
                return malldata.City.includes(mitem.City)
              })
              malldata.currentCity = curcityidx

              // 当前商场
              let malllist = mallInfoList[curcityidx].Mall
              json[item].malllist=malllist
              let curmallidx = malllist.findIndex((mitem)=>{
                return mitem.MallId == malldata.ID
              })
              malldata.currentMall = curmallidx
              that.setData({
                malldata,
              })
            }
            json[item].leftMenuState = 'left_menu on'
            if (json[item].SideBar != 4) {
              mainClass = 'wrap wrap_v2 on'
            } else { }
            json[item].maskState = 'mask on'
            // }
          } else {
            json[item].leftMenuState = 'left_menu'
            mainClass = 'wrap wrap_v2'
            json[item].maskState = 'mask'
          }
        }
      }


      that.setData({
        pageJson: json,
        mainClass: mainClass,
      })
      console.log('-------json',json)
    },

    // 切换左侧城市
    checkmenu (event) {
      var cur = event.currentTarget.dataset.current
      let pageJson = this.data.pageJson
      let malldata = this.data.malldata || {}

      let fdata = pageJson.filter((item)=>{
        return item?.PageAsse == 5
      })


      let malllist =fdata[0].SideBarContent[cur].Mall
      if(malldata.currentCity!=cur){
        // 如果切换了不同的城市，则重置
        malldata.currentMall = null
      }

      malldata.currentCity = cur
      malldata.currentMall = null

      pageJson.map((item)=>{
        if(item?.PageAsse == 5){
          item.malllist = malllist
        }
      })
      this.setData({
        malldata,
        pageJson,
      })
    },

    // 获取商场定位城市
    getMallLogo () {
      let self = this
      let mallLogoUrl = `${getApp().globalData.domain}api/home/Mall/Get`
      common.invokeAPI(mallLogoUrl, {
        ID: getApp().globalData.mallId,
      }, {
        successCallback: function (res) {
          if (!common.isNullOrEmpty(res?.d)) {
            let result = res.d
            self.setData({
              malldata: result,
            })
            console.log('malldata',self.data.malldata)
          }
        },
      })
    },
    getSortListNow (arrT) {
      let arr = arrT || []
      let that = this
      let latitude = that.data.latitude || ''
      let longitude = that.data.longitude || ''
      if (latitude == '') {
        return arr
      }
      let selectMallId = common.getCookie('selectMallId') || ''
      let resultArr = []
      let curItem = null
      arr.map(item => {
        let canAdd = true
        item.Mall = item.Mall || []
        item.Mall.forEach((itemT, index) => {
          itemT.distance = common.getDistance(
            latitude,
            longitude,
            itemT.Location.Latitude,
            itemT.Location.Longitude
          )
          if (index == 0) {
            item.distance = itemT.distance
          }
          if (itemT.MallId == selectMallId) {
            curItem = item
            canAdd = false
          }
        })
        item.Mall.sort(that.SortAscending)
        if (canAdd){
          resultArr.push(item)
        }
      })
      resultArr.sort(that.SortAscending)
      if (curItem != null) {
        resultArr.unshift(curItem)
      }
      console.log('getSortList', arr, resultArr)
      return resultArr
    },
    // 切换商场
    changeMall (e) {
      getApp().globalData.setMallStatus = 1
      let mid = e.currentTarget.dataset.id
      getApp().setMallId(mid)
      common.setCookie('selectMallId', mid)
      common.switchMall( () => {
        this.onPullDownRefresh(true)
        privacyConfig.execute_switch(this) // 手动执行隐私协议判断
        this.getMallLogo()
      })
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },
    onReachBottom () {
      this.reachBottom()
    },
  })
)

// components/mc-half-screen/mc-half-screen.js

const common = require('../../utils/common')
const changeMall = require('../../utils/app/changeMall.js')

const apiHomeDomain = `${getApp().globalData.domain}api/home/`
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
      observer: async function (val) {
        if(val != null && val.isShowModal == true){
          await this.loadChangeMallData(val.nearByArr)
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _changeMallData: {},
    isShow:false,
    curMallName:'',
    curMallAddress:'',
    curMallDistance:'',
    curIsChecked:true,//当前选中的商场
    cliIsChecked:false,
    mallList: [], //商场列表
    checkIndex: 0,//选中的商场index
    mallData: {}, //选中的商场
  },

  // ready:function(){
  //   this.getMallByMallID();
  // },

  // pageLifetimes: {
  //   show: function () {
  //     this.getMallByMallID();
  //   }
  // },

  /**
   * 组件的方法列表
   */
  methods: {
    // 后端返回的 picture 是完整 https 链接, 但含 _undefinedxundefined_ 段,
    // CDN 会按此返回未压缩原图(数 MB), 导致 curMallImage 加载缓慢;
    // 替换为卡片实际所需的缩略尺寸(200rpx 高背景图), 显著减小体积
    formatMallPic (url) {
      if (!url) return ''
      return common.formatImgUrl(url, 750, 400, 4, 80, '_raw').replace('_undefinedxundefined_', '_750x400_')
    },
    stopTouchMove: function () { return },
    // 并行拉取商场图片配置与当前商场信息, 合并一次 setData, 缩短 curMallImage 出现时间
    async loadChangeMallData (nearByArr) {
      const app = getApp()
      const domain = app.globalData.domain
      const mallId = app.globalData.mallId
      const [imgRes, mallRes] = await Promise.all([
        common.invokeAPI(`${domain}api/paas-custom/CaseNameConfig/GetCaseNameConfigListByGroup`, { MallId: mallId }),
        common.invokeAPI(`${apiHomeDomain}/Mall/Get`, { ID: mallId }),
      ])

      const mallImageMap = {}
      const mallImages = []
      if (imgRes && imgRes.d && imgRes.d.bizCode === 1) {
        imgRes.d.data.forEach(i => {
          const picture = this.formatMallPic(i.picture)
          mallImageMap[i.mallId] = picture
          mallImages.push({ ...i, picture })
        })
      }

      const patch = { mallImages }

      //当前商场信息
      if (mallRes && mallRes.d !== null && mallRes.d !== undefined) {
        const d = mallRes.d
        const loc = app.globalData.location || {}
        const dist = common.getDistance(loc.latitude, loc.longitude, d.Location.latitude, d.Location.longitude)
        patch.curMallName = d.Name
        patch.curMallAddress = d.City + d.District + d.Address
        patch.curMallDistance = Math.round(dist * 1000)
        patch.curMallImage = mallImageMap[d.ID]
      }

      //推荐商场列表
      if (nearByArr && nearByArr.length) {
        patch.mallList = nearByArr.map(i => ({ ...i, picture: mallImageMap[i.MallId] }))
      }

      this.setData(patch)
    },
    selectMall: function (e) {
      var index = e.currentTarget.dataset.index
      let mallList = this.data.mallList
      var _mallData = {}
      for (var i in mallList) {
        if (index == i) {
          mallList[i].isChecked = true
          _mallData = mallList[i]
        } else {
          mallList[i].isChecked = false
        }
      }
      this.setData({
        checkIndex: index,
        mallList: mallList,
        mallData: _mallData,
        curIsChecked:false,
      })
      // if(mallData.Bonus == 0){
      //   this.setData({
      //     isExcess : true
      //   })
      // }
    },
    submitMall:function (){ 
      let that = this
      that.setData({
        isShow: false,
      })
      let mid = that.data.mallData.MallId || getApp().globalData.mallId
      getApp().setMallId(mid)
      common.setCookie('selectMallId', mid)
      common.goHomePage('reLaunch')
      //that.triggerEvent("AcceptLoacationCallBack")
    },
    closeMalls:function (){
      this.setData({
        isShow:false,
      })
    },
  },
})
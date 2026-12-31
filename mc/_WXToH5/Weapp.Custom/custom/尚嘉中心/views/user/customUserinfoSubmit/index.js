const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const $mid = getApp().globalData.mallId
// WebSite
const $DomainHomeAPI = api.ApiRootUrl_Home

// 顶部切换数据
const defaultNavData = [
  {
    type: 'floor',
    title: '楼层',
    defaultTitle: '楼层',
    iconName: 'Siconv2-floor',
    eventName: 'getFloorData',
    selected: false,
  },
  {
    type: 'cate',
    title: '分类',
    defaultTitle: '分类',
    iconName: 'Siconv2-allpos',
    eventName: 'getCateData',
    selected: false,
  },
  {
    type: 'sort',
    title: '默认排序',
    defaultTitle: '默认排序',
    iconName: 'Siconv2-sort',
    eventName: 'getSortData',
    selected: false,
  },
]
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
     scanType:3,
     imgUrl : '65/94/b3/e4-537c-49bf-986b-58524af67744.png',
     userData:{},// 用户积分资料
     maxnum : 1,
     isRetun : false,
     searchkey:'',// 商户搜索输入内容
     searchdata:[],// 商户搜索到的数据
    bonusDataList : [],
    bonusdata:{},
    sumdata:{isshow:false},
    inputsumtext:'',
    timedata: {isshow: false},
    shopNamedata: {isshow: false},
    posIddata: { isshow: false},
    inputposIdtext: '',
    dealdata: { isshow: false},
    inputdealtext: '',
    payTpyedata: { isshow: false},
    objectIndex: 0,
    objectTitle:'',
    payTpeycount: [{ id: '1', title: '现金' }, { id: '2', title: '支付宝' }, { id: '3', title: '微信' }, { id: '4', title: '银行卡' }],//
    inputpayTpyetext: '',
    add1data: { isshow: false},
    inputadd1text: '',
    add2data: { isshow: false},
    inputadd2text: '',
    bonusImgList : [],
    bounimagelength:'',
    issubmit : false,
    hiddenSearch: true,
    selectShopdata: {},
    inputfocus: false, // input是否自动获取焦点
    time:'',
    payType:'',
    initImgs: [],
	  isDealRequired: false, // 交易单号是否必填（全局）
    isDealShow: false, // 交易单号是否显示（全局）
    uploadConfig:{},
    certificates:[{
      title:'上传小票',
      subTitle:'请上传消费小票',
      isRuired:0,
      iconUrl:'https://i1.mallcoo.cn/sp_mall/76c61390-ffe0-4768-9548-228f8cd598c2.png',
      iconWidth:60,
      iconHeight:64,
      isSmallTicket:true,
      images: [],
      src: [],
    },{
      title:'上传凭证',
      subTitle:'请上传消费凭证',
      isRuired:0,
      iconUrl:'https://i1.mallcoo.cn/sp_mall/78c61d22-7654-4287-af66-edc886d80ffc.png',
      iconWidth:70,
      iconHeight:62,
      isVoucher:true,
      images: [],
      src: [],
    },{
      title:'上传发票/其他凭证',
      subTitle:'',
      isRuired:0,
      iconUrl:'https://i1.mallcoo.cn/sp_mall/7cc41913-81db-451d-98a4-e297185f85cc.png',
      iconWidth:64,
      iconHeight:69,
      isOther:true,
      images: [],
      src: [],
    }],
    consumeConfigData:{},
    blockID: null,
    floorID: null,
    categoryID: 0,
    key: '',
    orderField:1,
    pageIndex:1,
    pageSize: 200,
    navBarData: JSON.parse(JSON.stringify(defaultNavData)), // 顶部NavBar数据
    onlyFloorData: [], // 无街区数据
    firColData: [], // 楼层左侧数据
    secColData:[], // 楼层右侧数据
    cateData: [], // 分类数据
    sortData: [], // 默认排序数据
    hiddenFloorBox: true, // 是否隐藏楼层弹窗框
    hiddenCateBox: true, // 是否隐藏分类弹窗框
    hiddenSortBox: true, // 是否隐藏排序弹窗框
    hiddenMask: true, // 是否隐藏遮罩层
    NavtopHeight: getApp().globalData.statusBarHeight + 44 + 99,
    scrollTop: 0, // 滚动条置顶,
 
  },
   getConsumeConfig: function () {
    let self = this
    common.invokeAPI(`${api.ApiRootUrl_User}user/GetConsumeConfig`, {
      MallID: getApp().globalData.mallId,
    }, {
      successCallback: function (res) {
        if (!common.isNullOrEmpty(res.d)) {
          var data = res.d
          if (!common.isNullOrEmpty(res.d.ConsumeDesc)) {
            data.ConsumeDesc = data.ConsumeDesc
          } else {
            data.ConsumeDesc = ''
          }
          // 跳转到积分指南
          var selfintegralGuideUrl = `${self.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`
          var nomorlDes = `不知如何${getApp().globalData.jifen}？看看`
          var lightDes = `自助${getApp().globalData.jifen}指南`
          if (!common.isNullOrEmpty(res.d.ConsumeCenterDesc)) {
            var desc = res.d.ConsumeCenterDesc
            var subDesc = desc.substring(desc.indexOf('{') + 1, desc.lastIndexOf('}'))
            if (common.isNullOrEmpty(res.d.ConsumeCenterDescURL) || desc.indexOf('{') == -1 || desc.lastIndexOf('}') == -1 || subDesc == '' || subDesc.replace(/{/g, '').replace(/}/g, '') == '') {
              desc = desc.replace(/{/g, '').replace(/}/g, '')
              nomorlDes = desc
              lightDes = ''
              selfintegralGuideUrl = ''
            } else {
              var strDesc = subDesc.replace(/{/g, '').replace(/}/g, '')
              lightDes = strDesc
              nomorlDes = desc.substring(0, desc.indexOf('{'))
              selfintegralGuideUrl = res.d.ConsumeCenterDescURL
            }

          }
          data.nomorlDes = nomorlDes
          data.lightDes = lightDes
          data.url = selfintegralGuideUrl
          self.setData({
            consumeConfigData: data,
          })

        }
      },
    })
  },
  resetBoxStatus: function () {
    this.setData({
      hiddenFloorBox: true,
      hiddenCateBox: true,
      hiddenSortBox: true,
      hiddenMask: true,
    })
  },
     /**
     * 有街区时，切换左侧街区事件
     */
  selectedBlockMenu: function (e) {
    var that = this
    var key = e.currentTarget.dataset.key
    var name = e.currentTarget.dataset.name
    var data = [],
      data1 = []

    this.data.firColData.forEach(function (item, index) {
      if (item.ID === key && item.Name === name) {
        item.selected = true
        // 显示对应的2级菜单
        that.data.secColData.forEach(function (itemF, indexF) {
          if (index == indexF) {
            itemF.hasShow = true
          } else {
            itemF.hasShow = false
          }
        })
      } else {
        item.selected = false
      }
    })

    data = this.data.firColData
    data1 = this.data.secColData

    this.setData({
      firColData: data,
      secColData: data1,
    })
  },
      /**
     * 有街区时,选择右侧楼层事件
     */
      selectedFloorMenu: function (e) {
        var that = this
        var key = e.currentTarget.dataset.key
        var name = e.currentTarget.dataset.name
        var blockid = e.currentTarget.dataset.blockid
  
        var data = [],
          data1 = []
  
        this.data.secColData.forEach(function (item) {
          item.data.forEach(function (item2) {
            if ( item2.ID === key && item2.Name === name && item2.blockID === blockid ) {
              item2.selected = true
            } else {
              item2.selected = false
            }
          })
        })
  
        this.data.navBarData.forEach(function (item, index) {
          if (item.type == 'floor') {
            item.selected = true
            if (key === '') {
              var fitem = that.data.firColData.filter(function (d) {
                return d.selected == true
              })[0]
  
              if (fitem.ID != '') {
                name = fitem.Name
              } else {
                name = item.defaultTitle
                item.selected = false
              }
            }
            item.title = name
          }
        })
  
        data = this.data.secColData
        data1 = this.data.navBarData
  
        this.setData({
          floorID: key,
          blockID: blockid,
          secColData: data,
          navBarData: data1,
          hiddenFloorBox: true,
          hiddenMask: true,
        })
  
        this.resetDataStatus()
        this.getShopData()
      },

     /**
     * 无街区,有楼层时,选择楼层事件
     */
  selectedOnlyFloorMenu: function (e) {
    var key = e.currentTarget.dataset.key
    var name = e.currentTarget.dataset.name

    var data = [],
      data1 = []

    this.data.onlyFloorData.forEach(function (item) {
      if (item.ID === key && item.Name === name) {
        item.selected = true
      } else {
        item.selected = false
      }
    })

    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'floor') {
        item.selected = true
        if (key === '') {
          item.selected = false
          name = item.defaultTitle
        }
        item.title = name
      }
    })

    data = this.data.onlyFloorData
    data1 = this.data.navBarData

    this.setData({
      floorID: key,
      onlyFloorData: data,
      navBarData: data1,
      hiddenFloorBox: true,
      hiddenMask: true,
    })

    this.resetDataStatus()
    this.getShopData()
  },
  resetDataStatus: function () {
    this.setData({
      pageIndex: 1,
      searchdata: [],
    })
  },
   /**
     * 切换顶部选项卡
     */
   selectedNavMenu: function (e) {
    var data = []
    var type = e.currentTarget.dataset.type

    this.data.navBarData.forEach(function (item, index) {
      if (item.type == type) {
        item.selected = true
      } else if (item.title == item.defaultTitle) {
        item.selected = false
      }
    })
    data = this.data.navBarData
    this.setData({
      navBarData: data,
    })
  },
  getFloorData () {
    var that = this
    if (!this.data.firColData.length && !this.data.onlyFloorData.length) {
      var postData = {
        MallID: $mid,
      }

      common.invokeAPI(`${$DomainHomeAPI}shop/GetBlockAndFloor`, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var blockList = res.d.BlockList // 街区数据
            var floorList = res.d.FloorList // 楼层数据
            var allBFoorList = res.d.AllBFloorList // 全部楼层数据

            var blockData = []
            var floorData = []
            var hasAll = true

            // 全部街区选项（默认）
            var defaultBlockData = {
              ID: '',
              Name: '全部',
              Description: '',
              FloorList: [],
              selected: that.data.blockID == null,
            }

            // 全部楼层选项（默认）
            var defaultFloorData = {
              ID: '',
              Name: '全部',
              Tag: null,
            }

            if (blockList != null && blockList.length > 0) {
              // 有街区数据
              // 处理全部楼层数据
              if (allBFoorList != null && allBFoorList.length > 0) {
                if (hasAll) {
                  allBFoorList.unshift(defaultFloorData)
                }
                for (var item of allBFoorList) {
                  item.blockID = ''
                }
                floorData.push({ data: allBFoorList })
              }

              for (var item of blockList) {
                blockData.push(item)
                if (hasAll) {
                  item.FloorList.unshift({ ID: '', Name: '全部', Tag: null, blockID: item.ID })
                }
                for (var item2 of item.FloorList) {
                  item2.blockID = item.ID
                }

                floorData.push({ data: item.FloorList })
              }

              // 处理街区数据
              blockData.forEach(function (item) {
                if ( that.data.blockID != null && item.ID == that.data.blockID ) {
                  item.selected = true
                } else {
                  item.selected = false
                }
              })

              blockData.unshift(defaultBlockData)

              // 判断左侧算中了哪项，对应显示该项对应的2级楼层
              blockData.forEach(function (item, index) {
                if (item.selected == true) {
                  floorData.forEach(function (itemF, indexF) {
                    if (index == indexF) {
                      itemF.hasShow = true
                    } else {
                      itemF.hasShow = false
                    }
                  })
                }
              })

              that.setData({
                firColData: blockData,
                secColData: floorData,
              })
            } else if (floorList != null && floorList.length > 0) {
              // 无街区数据,有楼层数据
              var arr = []
              for (var item of floorList) {
                arr.push(item)
              }
              arr.unshift(defaultFloorData)
              that.setData({
                onlyFloorData: arr,
              })
            } else {
              // 无街区和楼层数据
              blockData.push(defaultBlockData)
              that.setData({
                firColData: blockData,
              })
            }
          }

          that.setData({
            hiddenFloorBox: false,
            hiddenSortBox: true,
            hiddenCateBox: true,
            hiddenMask: false,
            scrollTop: 0,
          })
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    } else {
      that.setData({
        hiddenFloorBox: false,
        hiddenSortBox: true,
        hiddenCateBox: true,
        hiddenMask: false,
        scrollTop: 0,
      })
    }
  },
  getCateData (callback) {
    var that = this
    if (!this.data.cateData.length) {
      var postData = {
        MallID: $mid,
      }

      common.invokeAPI( `${$DomainHomeAPI}shop/GetListMallCategory`, postData, {
          successCallback: function (res) {
            if (res == null || res.d == null) return
            var defCateUrl = 'https://i1.mallcoo.cn/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png'
            if (!common.isNullOrEmpty(res.d.Icon)) {
              defCateUrl = common.formatImgUrl(res.d.Icon, 64, 64, 2)
            }
            var result = res.d.List

            for (var i = 0; i < result.length; i++) {
              result[i].imgURL = common.formatImgUrl( result[i].Icon, 64, 64, 2 )
            }

            var defaultObj = {
              Code: 0,
              Name: '全部',
              imgURL: defCateUrl,
            }

            result.unshift(defaultObj)

            for (var j = 0; j < result.length; j++) {
              result[j].selected = false
              if (result[j].Code == that.data.categoryID) {
                result[j].selected = true
              }
            }

            if (typeof callback === 'function') {
              that.setData({
                cateData: result,
              })
              callback()
            } else {
              that.setData({
                cateData: result,
                hiddenFloorBox: true,
                hiddenSortBox: true,
                hiddenCateBox: false,
                hiddenMask: false,
                scrollTop: 0,
              })
            }
          },
          errorCallback: function (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        }
      )
    } else {
      that.setData({
        hiddenFloorBox: true,
        hiddenSortBox: true,
        hiddenCateBox: false,
        hiddenMask: false,
        scrollTop: 0,
      })
    }
  },

  // 
  selectedCateMenu (e) {
    var key = e.currentTarget.dataset.key
    this.filterCatekey(key)
  },
  filterCatekey: function (key) {
    var data = [],
      data1 = []
    var name

    this.data.cateData.forEach(function (item) {
      if (item.Code == key) {
        item.selected = true
        name = item.Name
      } else {
        item.selected = false
      }
    })

    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'cate') {
        item.selected = true
        if (key === 0) {
          item.selected = false
          name = item.defaultTitle
        }
        item.title = name
      }
    })

    data = this.data.cateData
    data1 = this.data.navBarData

    this.setData({
      categoryID: key,
      cateData: data,
      navBarData: data1,
      hiddenCateBox: true,
      hiddenMask: true,
    })

    this.resetDataStatus()
    this.getShopData()
  },
// 标准商户列表数据
 async getShopData () {
  wx.showLoading({
    title:'加载中',
  })
    let that = this
    const postData = {
      MallID: getApp().globalData.mallId,
      BlockID: this.data.blockID,
      FloorID: this.data.floorID,
      CategoryID: this.data.categoryID,
      Key: this.data.key,
      OrderField: this.data.orderField,
      pageIndex: this.data.pageIndex,
      pageSize: this.data.pageSize,
    }
      // 标准商户数据
       const res = await  common.invokeAPI(`${getApp().globalData.domain}api/home/shop/GetList`,postData)
       const result = res.d.ShopList 
      //  自助积分获取的商户数据
       const ret = await  common.invokeAPI(`${api.ApiRootUrl_User}user/GetShopList`, { MallID: getApp().globalData.mallId, ShopName: this.data.key })
       const selShopList = ret.d
       if (result != null && result.length > 0) {
          for (let i = 0; i < result.length; i++) {
          
            if (result[i].ShopMode == 2) {
              result[i].iconAddress = ''
            }
            if ( result[i].PromotionInfo && result[i].PromotionInfo.length > 0 ) {
              result[i].pInfo = result[i].PromotionInfo.split('<br />')
            }
            if (result[i].Logo) {
              result[i].logoURL = common.formatImgUrl(result[i].Logo, 160, 160)
            } else {
              result[i].logoURL = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
            }
            if(result[i].ResvDes && result[i].ResvDes.length > 0){
              result[i].ResvDesInfo = result[i].ResvDes.split('<br />')
            }
            for (let j = 0; j < selShopList.length; j++) {
              if (result[i].ID === selShopList[j].ID) {
                result[i].IsBonusShop = selShopList[j].IsBonusShop
                result[i].id = selShopList[j].ID
                result[i].name = selShopList[j].Name
                result[i].subCategory = selShopList[j].SubCommercialTypeName
              }
            }
          }
          that.setData({
            searchdata: result,
          })
          wx.hideLoading()
        } else {
          that.setData({
            searchdata: [],
          })
          wx.hideLoading()
        }
  },
  getAllShop () {
    let self = this
    common.invokeAPI(`${api.ApiRootUrl_User}user/GetShopList`, { MallID: getApp().globalData.mallId, ShopName: '' }, {
      successCallback: function (res) {
        var str = ''
        if (res.m == 1 && res != null && res.d != null && res.d.length > 0) {
          var shopdata = res.d
          for (var i = 0; i < res.d.length; i++) {
            var data = shopdata[i]
            var address = `${(!common.isNullOrEmpty(res.d[i].BlockName) ? res.d[i].BlockName : '') + (!common.isNullOrEmpty(res.d[i].FloorName) ? `${res.d[i].FloorName} ` : '')} ${!common.isNullOrEmpty(res.d[i].DoorNo) ? res.d[i].DoorNo : ''}`
            var id = res.d[i].ID
            var name = res.d[i].Name
            var subCategory = res.d[i].SubCommercialTypeName
            data.address = address
            data.id = id
            data.name = name
            data.subCategory = subCategory
            shopdata[i] = data
          }
          self.setData({
            searchdata : shopdata,
          })
        }
      },
      })
  },

  getSortData () {
    var that = this

    if (!this.data.sortData.length) {
      var postData = {
        MallID: $mid,
      }

      common.invokeAPI( `${$DomainHomeAPI}MallConfig/GetByMallID`, postData, {
          successCallback: function (res) {
            if (res == null || res.d == null) return
            var result = res.d.ShopCollateList
            for (var i = 0; i < result.length; i++) {
              result[i].selected = false
              if (result[i].ShopSort == that.data.orderField) {
                result[i].selected = true
              }
            }
            that.setData({
              sortData: result,
              hiddenFloorBox: true,
              hiddenCateBox: true,
              hiddenSortBox: false,
              hiddenMask: false,
              scrollTop: 0,
            })
            // 加载数据
            if (that.data.categoryID == 0) {
              that.getShopData()
            } else {
              that.getCateData(() => {
                // 加载指定分类数据
                that.filterCatekey(that.data.categoryID)
              })
            }
          },
          errorCallback: function (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        }
      )
    } else {
      that.setData({
        hiddenFloorBox: true,
        hiddenCateBox: true,
        hiddenSortBox: false,
        hiddenMask: false,
        scrollTop: 0,
      })
    }
  },
      /**
     * 选择排序-子项
     */
      selectedSortMenu: function (e) {
        var key = e.currentTarget.dataset.key
        var name
  
        var data = [],
          data1 = []
  
        this.data.sortData.forEach(function (item) {
          if (item.ShopSort === key) {
            item.selected = true
            name = item.Name
          } else {
            item.selected = false
          }
        })
  
        this.data.navBarData.forEach(function (item, index) {
          if (item.type == 'sort') {
            item.selected = true
            if (key === 1) {
              item.selected = false
              name = item.defaultTitle
            }
            item.title = name
          }
        })
  
        data = this.data.sortData
        data1 = this.data.navBarData
  
        this.setData({
          orderField: key,
          sortData: data,
          navBarData: data1,
          hiddenSortBox: true,
          hiddenMask: true,
        })
  
        this.resetDataStatus()
        this.getShopData()
      },
  // 搜索商户
  suggestJS: function (suggestStr){
    suggestStr =  decodeURI(suggestStr.trim())
    var self = this
    // var v = '';
    // if (typeof (suggestStr) != "undefined" && !common.isNullOrEmpty(suggestStr)) {
    //   v = decodeURI(suggestStr.trim());
    // }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetShopList`, { MallID: getApp().globalData.mallId, ShopName: suggestStr }, {
        successCallback: function (res) {
          var str = ''
          if (res.m == 1 && res != null && res.d != null && res.d.length > 0) {
            var shopdata = res.d
            for (var i = 0; i < res.d.length; i++) {
              var data = shopdata[i]
              var address = `${(!common.isNullOrEmpty(res.d[i].BlockName) ? res.d[i].BlockName : '') + (!common.isNullOrEmpty(res.d[i].FloorName) ? `${res.d[i].FloorName} ` : '')} ${!common.isNullOrEmpty(res.d[i].DoorNo) ? res.d[i].DoorNo : ''}`
              var id = res.d[i].ID
              var name = res.d[i].Name
              var subCategory = res.d[i].SubCommercialTypeName
              data.address = address
              data.id = id
              data.name = name
              data.subCategory = subCategory
              shopdata[i] = data
            }
            self.setData({
              searchdata : shopdata,
            })
          }
        },
        })
    // else{
    //   self.setData({
    //     searchdata: [],
    //   })
    // }
  },
  // 初始化用户积分资料
  initBonusData:function (){
    let self = this
    common.invokeAPI(`${api.ApiRootUrl_User}user/GetMallBonusConfig`, { MallID: getApp().globalData.mallId }, {
      successCallback: function (res) {
        if (res.m == 1 && res != null && res.d != null) {
          var alldata = res.d 
          if (res.d.IsManyPhoto) {
            self.setData({
              maxnum: res.d.PhotoNumber,
           })
          } 

          if (!common.isNullOrEmpty(res.d.PosTicketBonusBottomDesc)) {
            alldata.PosTicketBonusBottomDesc = res.d.PosTicketBonusBottomDesc
          }else{
            alldata.PosTicketBonusBottomDesc = ''
          }

          if (res.d.PosTicketBonusDataList != null && res.d.PosTicketBonusDataList.length > 0) {
            var bonusDatalist = res.d.PosTicketBonusDataList
            self.setData({
              bonusDataList: bonusDatalist,
            })
            for (var i = 0; i < res.d.PosTicketBonusDataList.length; i++) {
              var data = res.d.PosTicketBonusDataList[i]
              switch (data.Name) {
                case '消费金额':
                 self.setData({
                   sumdata: { isshow: data.IsShow, name:data.Name,title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填'},
                 })
                  break
                case '消费时间':
                  self.setData({
                    timedata: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                  })
                  break
                case '消费商户':
                  self.setData({
                    shopNamedata: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                  })
                  break
                case 'POS机号':
                  self.setData({
                    posIddata: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                  })
                  break
                case '交易单号':
                  self.setData({
                    dealdata: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                    isDealRequired: data.IsRequired,
                    isDealShow: data.IsShow,
                  })
                  break
                case '支付方式':
                  self.setData({
                    payTpyedata: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                  })
                  break
                case '附加1':
                  self.setData({
                    add1data: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                  })
                  
                  break
                case '附加2':
                  self.setData({
                    add2data: { isshow: data.IsShow, name: data.Name, title: data.ShowName, placeTitle: data.IsRequired ? '必填' : '选填' },
                  })
                  break
              }
            }
          }
          self.setData({
            bonusdata:alldata,
          })
        }
      },
      errorCallback: function (res) {
        common.showToast(common.errMsg(res?.e))
        // ui_ctrl.showError(errMsg(res.e));
      },
    })

  },
  sendpostData:function (){
    let self = this
    self.data.issubmit = true
    var infoData = {
      MallID: getApp().globalData.mallId,
      // PosTicketPhoto: self.info.img,
      ShopID: self.data.selectShopdata.id,
      ShopName: self.data.selectShopdata.name,
      Amount: self.data.inputsumtext,
      TradeTimeStr: self.data.time,
      DeviceID: self.data.inputposIdtext, 
      SerialNo: self.data.inputdealtext,
      PosTicketPhotoList: this.data.certificates?.reduce((res, item) => res.concat(item.src), []),
      Additional1: self.data.inputadd1text,
      Additional2: self.data.inputadd2text,
      PayType:self.data.payType,
    }
    common.invokeAPI(`${api.ApiRootUrl_User}user/RegisterPosTicket`, infoData, {
      successCallback: function (res) {
        if (res.m == 1) {
          common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/SelfIntegralOK?scanType=${self.data.scanType}`)
          
        } else {
          common.showToast(res.e)
        }
        setTimeout(function () {
          self.data.issubmit = false
        }, 10000)
      },
      errorCallback: function (res) {
        if (res.m == -1) {
          common.showToast(res.e)
        }
        // 如果没有会员卡的话，就跳转到开卡页面
        else if (res.m == 403) {
          self.gotoOBC(res.e)
        }
        else {
          ui_ctrl.showError(errMsg(res.e))
        }
        setTimeout(function () {
          self.data.issubmit = false
        }, 10000)
      },
      // showLoadingFun: function () { }
    })

  },
  // 数据提交
  sendData: common.throttle( function (){
   let self = this 
    const {certificates} = this.data
    for (const item of certificates) {
      if (item.isRuired && !item?.src?.length) {
        common.showToast(`请${item.title}`)
        return
      }
    }
    // if (!self.data.bonusImgList.length) {
    //   common.showToast("请上传小票图片");
    //   return false;
    // }
    
    // if (self.data.bonusdata.IsUserInfo == false) {
    //   return true;
    // }
		if (self.data.bonusdata.IsUserInfo &&self.data.bonusDataList != null && self.data.bonusDataList.length > 0  ) {
      for (var i = 0; i < self.data.bonusDataList.length; i++) {
        var data = self.data.bonusDataList[i]
        if (!data.IsRequired || !data.IsShow) {
          continue
        }
        var showName = ''
        switch (data.Name) {
          case '消费金额':
            if (self.data.inputsumtext == '') {
              common.showToast(`${data.ShowName}不能为空`)
              return false
            } else {
                var fix_amountTest = /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/
              if (fix_amountTest.test(self.data.inputsumtext) == false) {
                  common.showToast(`请输入有效的${data.ShowName}`)
                  return false
                }
                else if (self.data.inputsumtext <= 0) {
                  common.showToast(`${data.ShowName}必须大于0`)
                  return false
                }
              }
            break
          case '消费时间':
            showName = data.ShowName
            if (self.data.time == '') {
              common.showToast(`${showName}不能为空`)
              return false
            }
           
            break
          case '消费商户':
            showName = data.ShowName
            if (self.data.selectShopdata.name == '' || self.data.selectShopdata.id == '' || self.data.selectShopdata.id == null) {
              common.showToast(`${showName}不能为空`)
              return false
            }
            break
          case 'POS机号':
            showName = data.ShowName
            if (self.data.inputposIdtext == '') {
              common.showToast(`${showName}不能为空`)
              return false
            }
            break
          case '交易单号':
            showName = data.ShowName
            if (self.data.inputdealtext == '') {
              common.showToast(`${showName}不能为空`)
              return false
            }
            break
          case '支付方式':
            showName = data.ShowName
            if (self.data.objectTitle == '') {
              common.showToast(`${showName}不能为空`)
              return false
            }
            break
          case '附加1':
            showName = data.ShowName
            if (self.data.inputadd1text == '') {
              common.showToast(`${showName}不能为空`)
              return false
            }
            break
          case '附加2':
            showName = data.ShowName
            if (self.data.inputadd2text == '') {
              common.showToast(`${showName}不能为空`)
              return false
            }
            break
        }

      }
    }
    if (self.data.issubmit) {
      return
    }
    
    if (self.data.bonusImgList.length < self.data.maxnum) {
      common.showToast(`至少上传${self.data.maxnum}张图片`)
    } else {
      self.sendpostData()
     }
  },1500),
  gotoOBC: function (message) {
        const {domain,mallId} = getApp().globalData
    var url = `${self.domain}a/user/${getApp().globalData.mallId}/OBC?callbackUrl=${encodeURIComponent(`${domain}a/custom/${mallId}/sj/userinfoSubmit`)}`
    wx.showModal({
      title: '',
      content: 'message',
      showCancel: true,
      cancelText:'取消',
      confirmText: '去开卡',
      confirmColor: '',
      success: function (res) {
        if(res.confirm){
          common.goRoutePage(url)
        }
      },
      fail: function (res) { },
      complete: function (res) { },
    })

  },
  showImg (src){
    var all_src = common.formatImgUrl('sp_mall' + `/${src}`, 70, 70, 0)
    var g_src = '//i1.mallcoo.cn/' + 'sp_mall' + `/${src.replace(/\//g, '')}`
  },
  showShopWrap: function () {
    this.setData({
      hiddenSearch: true,
    })
  },
  pickerClick:function (){
    wx.hideKeyboard()
  },
  // 需要输入的内容
  inputtext:function (e){
    let self = this
     var titles = e.currentTarget.dataset.name
     var inputcontent = e.detail.value
    switch (titles) {
      case '消费金额':
        self.setData({
          inputsumtext: inputcontent,
        })
        break
      case '消费时间':
        
        break
      case '消费商户':
        
        break
      case 'POS机号':
        self.setData({
          inputposIdtext: inputcontent,
        })
        break
      case '交易单号':
        self.setData({
          inputdealtext: inputcontent,
        })
        break
      case '支付方式':
        break
      case '附加1':
        self.setData({
          inputadd1text: inputcontent,
        })

        break
      case '附加2':
        self.setData({
          inputadd2text: inputcontent,
        })
        break
    }
  },
    /**
   * 生命周期函数--监听页面初次渲染完成
   */
    onReady: function () {
        wx.createSelectorQuery().select('#topheadId').boundingClientRect(res => {
          console.log('height',res.height)
            this.setData({
              // NavtopHeight: res.height,
            })
          })
          .exec()
    },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
   
    this.getConsumeConfig()
    this.setData({ jifen: getApp().globalData.jifen })

    if (this.options.PosTicketPhoto) {
      let filePath = this.options.PosTicketPhoto
      let path = common.formatImgUrl(`${common.img_folder}/${filePath}`, 160, 160, 1, 100, '_raw')
      this.data.bonusImgList = [filePath]
      this.setData({
        initImgs: [{
          path,
          filePath,
        }], 
      })
    }

    this.initBonusData()
  },



  getUploadConfig (shopid) {
    const params = {
      MallID:getApp().globalData.mallId,
      id:shopid,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/ShangJia/getShopConfig`,params,{
      successCallback:res => {
        let {data} = res.d
        console.log('上传配置',data)
        this.setData({
          uploadConfig:data,
        })
        let {certificates} = this.data
        for (const item of certificates) {
          if (item.isSmallTicket) {
            item.isRuired = data.smallTicket
            item.imageCount = data.smallTicketLimt
          }
          if (item.isVoucher) {
            item.isRuired = data.voucher
            item.imageCount = data.voucherLimt
          }
          if (item.isOther) {
            item.isRuired = data.other
            item.imageCount = data.otherLimt
          }
        }
        certificates.sort((a,b) => {
          return b.isRuired - a.isRuired
        })
        console.log('certificates',certificates)
        this.setData({
          certificates,
        })
      },
    })
  },
  inputSearch:function (e){
    let self = this
    var msg = e.detail.value
    self.setData({
      searchkey: msg,
      key:msg,
    })
    self.getShopData()
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    // this.initBonusData()
  },
  bindPickerChange:function (e){
    let self = this
    var title = self.data.payTpeycount[e.detail.value].title
     this.setData({
       payType:self.data.payTpeycount[e.detail.value].id,
       objectTitle: title,
     })
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },
  delImg (e) {
    const {index, i} = e.currentTarget.dataset
    const {certificates} = this.data
    certificates[index]?.images?.splice(i, 1)
    certificates[index]?.src?.splice(i, 1)
    this.setData({
      certificates,
    })
  },
  // 上传图片，传微信地址
  getUploadImageData  (wxPath, filename = null, folder = 'sp_mall') {
    return new Promise(async (resolve, reject) => {
      let base64 = await common.setWxImageToBase64Url(wxPath)
      if (!base64) {
        reject({
          err: '图片不支持',
        })
        return
      }
      common.uploadBase64(filename, folder, base64, {
        successCallback: (res) => {
          if (res.err === '') {
            resolve(res)
          } else {
            const error = res.err || res.errMsg || ''
            reject(error)
          }
        },
        errorCallback: (res) => {
          const error = res.err || res.errMsg || ''
          reject(error)
        },
      })
    })
  },
  uploadImgs (e) {
    const {index, type, i} = e.currentTarget.dataset
    const {certificates,selectShopdata} = this.data
    const item = certificates[index]
    if (!selectShopdata.id) {
      common.showToast('请先选择商户')
      return
    }
    wx.chooseImage({
      count: type === 're-upload' ? 1 : item.imageCount || 1,
      sizeType: ['compressed'],
      sourceType: ['album', 'camera'],
      success: res => {
        const {tempFiles} = res
        const originLength = certificates[index]?.images?.length
        const images = tempFiles?.map(m => m.path)
        try {
          wx.showLoading({
            mask: true,
          })
          const promiseList = []
          images.forEach((n, j) => {
            let currentIndex = type === 're-upload' ? i : originLength + j
            promiseList.push(this.getUploadImageData(n).then(res => {
              const {certificates} = this.data
              /* 重新上传修改第i个，新增在第originLength + j项添加 */
              this.setData({
                [`certificates[${index}].src[${currentIndex}]`]: res.filePath,
              })
              if(certificates[index].src.length === images.length) {
                wx.hideLoading()
              }
              this.data.bonusImgList = certificates.reduce((res, item) => res.concat(item.src), [])
            }).catch(() => {
              this.setData({
                [`certificates[${index}].images[${currentIndex}]`]: '',
              })
            }))
          })
          if(type === 're-upload') {
            this.setData({
              [`certificates[${index}].images[${i}]`]: images[0],
            })
          }else {
            this.setData({
              [`certificates[${index}].images`]: certificates[index]?.images?.concat(images) || [],
            })
          }
          Promise.all(promiseList).then(() => {
            wx.hideLoading()
            const itemImages = this.data.certificates[index]?.images?.filter(n => n) || []
            this.setData({
              [`certificates[${index}].images`]: itemImages,
            })
            if(originLength + images.length > itemImages?.length) {
              setTimeout(() => {
                common.showToast('图片上传失败，请重新上传')
              }, 300)
            }
          })

        } catch (error) {
          
        }
      },
    })
  },
  // 显示商户搜索
  showShopSearch: function (){
    this.setData({
      hiddenSearch: false,
      inputfocus: true,
      searchkey:'',
      key:'',
      searchdata:[],
    })
    this.getShopData()
  },
  // 选择商户名称
  selectShopName: function (e){
    var shopdata = e.currentTarget.dataset.shopdata
    const shopId = shopdata.id
    if (shopdata.IsBonusShop){
      this.getUploadConfig(shopId)
      let bonusDataList = this.data.bonusDataList
      for(var i in bonusDataList) {
        if(bonusDataList[i].Name == '交易单号' && this.data.isDealShow) {
          bonusDataList[i].IsRequired = this.data.isDealRequired ? true : shopdata.IsStrongSerialNumberShop
        }
      }
      this.setData({
        selectShopdata: shopdata,
        hiddenSearch: true,
        inputfocus: false,
        dealdata: { 
          isshow: this.data.isDealShow, 
          name: this.data.dealdata.name, 
          title: this.data.dealdata.title, 
          placeTitle: this.data.isDealRequired ? '必填' : shopdata.IsStrongSerialNumberShop ? '必填' : '选填', 
        },
        bonusDataList,
      })
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', shopdata)
    }    
  },
  // 设置选取的时间
  setDataTime: function (e){
    this.setData({
      time: e.detail.value,
    })
  },
}))

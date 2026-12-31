const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()
let $mid = getApp().globalData.mallId
let $Domain_Home_WebSite = getApp().globalData.domain + 'a/home/' //home_website;

Page(
  master.build({
    data: {
      detaildata: {}, // 详情数据
      shoplistUrl: '',// 适用商家地址
      istransfer: false, //取消转赠按钮
      isShow: false, // 是否显示支付密码弹框
      giftcardurl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/giftcardIndex`,
      tabdata:['业态','楼层'],
      curtab:0,
      type:2,
      hiddenShopWrap: false, //是否隐藏内容主体
      hiddenHispanel: true, //是否隐藏搜索
      hiddenSeachRecording: true, //是否隐藏查询记录
      searchHistoryData: [], //历史记录数据
      searchListData: [], //搜索结果数据
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.data.cardActivityID = options?.cardActivityID
      this.data.cardNo = options?.cardNo
      this.data.cardLever = !common.isNullOrEmpty(options.cardLever)? options?.cardLever : 'S'
      this.data.cardName = options?.cardName
      this.data.cardBalance = options?.cardBalance
      this.data.cardExpiredDateStr = options?.cardExpiredDateStr
      //转赠中
      this.data.istransfer = options?.istransfer
      this.setData({
        istransfer: this.data.istransfer,
      })
      this.GetStoredCardDetail(this.data.cardLever)
    },

    // 点击支付码
    showpaypop (e) {
      let type = e.currentTarget.dataset.name || ''
      let level = e.currentTarget.dataset.level
      let activityId = level == "S" ? e.currentTarget.dataset.activityid : '0'
      let cardsigle = e.currentTarget.dataset.cardsigle
      let cardno = e.currentTarget.dataset.cardno
      this.setData({
        isShow: true,
        ctype: type,
        clevel: level,
        activityId,
        cardsigle,
        cardno,
      })
    },

    // 关闭支付弹框
    closepal: function () {
      this.setData({
        isShow: false,
      })
    },

    // 查询购物卡详情
    GetStoredCardDetail (level) {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardNo: this.data.cardNo,
        cardLever: level,
        cardName: this.data.cardName,
        cardActivityID: this.data.cardActivityID,
        cardBalance: this.data.cardBalance,
      }

      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetStoredCardDetail`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if(level=="S"){
              let shoplistUrl = this.data.shoplistUrl
              const reg = /(\d)(?=(?:\d{4})+$)/g;
              result.cardNonew = result.cardNo.toString().replace(reg, '$1 ')
              result.cardExpiredDateStr = this.data.cardExpiredDateStr
              result.cardDetailImage = common.formatImgUrl(result.cardDetailImage, 670, 375, 1, 100, '_raw')
              shoplistUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/suitshop?cardActivityID=${result.cardActivityID}`
              this.setData({
                detaildata: result,
                shoplistUrl,
              })
            }else{
              let detaildata = this.data.detaildata
              let img = 'https://i1.mallcoo.cn/sp_mall/76wfaf05-a112-4a40-abac-21f846134197.png'
              detaildata.cardDetailImage = img
              detaildata.usageRules = result.usageRules
              detaildata.cardNo = result.cardNo
              this.setData({
                detaildata,
              })
            }
          }
        },
      })
    },

    // 适用商家
    getshoplist (num) {
      let postData = {
        MallID: getApp().globalData.mallId,
        cardActivityID: this.data.cardActivityID,
        type:num,//1楼层 2业态
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetShopListV2`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result.shopModelList)) {
              result.shopModelList.map((item) => {
                item.shopList.map((sitem)=>{
                  sitem.logo = common.formatImgUrl(sitem.logo, 80, 80, 1, 100, '_raw')
                  sitem.dataHref = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + sitem.shopID
                })
              })
              if(num==1){
                //楼层
                this.setData({
                  shopdata1: result,
                })
              }else{
                //业态
                this.setData({
                  shopdata2: result,
                  shopdata:result,
                  showshoptip:result?.shopModelList.length>=2,
                  showup:result?.shopModelList.length>=2?true:false,
                })
              }
            }
          }
        },
      })
    },

    //展开所有适用商户
    toggleshops(){
      let showup = this.data.showup
      showup = !showup
      
      this.setData({
        showup,
      })
    },

    //点击取消转赠
    gotocharge (e) {
      let cardno = e.currentTarget.dataset.cardno
      this.setData({
        istransfer2: true,
        transfercardNo: cardno,
      })
    },

    //关闭取消转赠弹框
    closepal2: function () {
      this.setData({
        istransfer2: false,
      })
    },

    // 查询我的购物卡信息
    GetMyStoredCard () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetMyStoredCard`, postData, {
        successCallback: res => {
          if (res.d.bizCode == 1) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result)) {
              result.avatar = common.formatImgUrl(result.avatar, 62, 62, 1, 100, '_raw')
              if (!common.isNullOrEmpty(result.rechargeAdImageList)) {
                result.rechargeitem = common.formatImgUrl(result.rechargeAdImageList[0].image, 670, 140, 1, 100, '_raw')
                result.rechargeUrl = result.rechargeAdImageList[0].url
              }
              if (!common.isNullOrEmpty(result.openCardTopImage)) {
                result.openCardTopImage.image = common.formatImgUrl(result.openCardTopImage.image, 610, 320, 1, 100, '_raw')
              }
              if (!common.isNullOrEmpty(result.openCardImageList)) {
                result.openCardImageList.map(item => {
                  item.image = common.formatImgUrl(item.image, 336, 144, 1, 100, '_raw')
                })
              }
              if (!result.activate) {
                common.showToast('请开通储值卡')
                setTimeout(() => {
                  common.goRoutePage(this.data.giftcardurl, "reLaunch");
                }, 300)
              }

              this.setData({
                cuserdata: result,
              })
            }
          }
        },
      })
    },

    /**
 * 显示搜索内容
 */
    showHispanel: function () {
      this.setData({
        hiddenShopWrap: true,
        hiddenHispanel: false,
        focus: true,
      })
      this.searchHistoryList()
    },

    /**
     * 显示主体内容
     */
    showShopWrap: function () {
      this.setData({
        hiddenShopWrap: false,
        hiddenHispanel: true,
      })
    },

    /**
     * 查询搜索记录
     */
    searchHistoryList: function () {
      var that = this
      try {
        const value = wx.getStorageSync('shopSearch' + $mid)
        if (value) {
          that.setData({
            searchHistoryData: JSON.parse('[' + value + ']'),
          })
        } else {
          that.setData({
            searchHistoryData: [],
          })
        }
      } catch (e) {
        console.log(e)
      }
    },

    /**
     * 删除搜索记录
     */
    removeLocalShop: function () {
      var that = this
      wx.showModal({
        title: '提示',
        content: '确认要删除全部搜索记录么？',
        success (res) {
          if (res.confirm) {
            wx.removeStorage({
              key: 'shopSearch' + $mid,
              success: function (res) {
                that.searchHistoryList()
              },
            })
          } else if (res.cancel) {
            console.log('用户点击取消')
          }
        },
      })
    },
    inputSearch: function (e) {
      this.setData({
        key: e.detail.value,
      })
      this.suggestJS()
    },

    /**
     * 查询搜索结果
     */
    suggestJS: function (str) {
      var that = this

      if (typeof str != undefined && !common.isNullOrEmpty(str)) {
        var v = decodeURI(this.data.key.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
      } else {
        var v = this.data.key
      }

      if (v != '') {
        this.setData({
          hiddenSeachRecording: false,
        })
      } else {
        this.setData({
          hiddenSeachRecording: true,
        })
        this.searchHistoryList()
        return
      }

      var postData = {
        MallID: $mid,
        key: v,
        cardActivityID: Number(this.data.cardActivityID),
      }

      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/GetShopList`, postData, {
        successCallback: function (res) {
          that.setData({
            hiddenShopWrap: true, //是否隐藏内容主体
            hiddenHispanel: false, //是否隐藏搜索
          })
          if (res.d.bizCode == 1) {
            var result = res.d.data
            for (var i = 0; i < result.length; i++) {
              result[i].Address =
                (!common.isNullOrEmpty(result[i].BlockName) ? result[i].BlockName : '') +
                (!common.isNullOrEmpty(result[i].FloorName) ? result[i].FloorName : '') +
                ' ' +
                (!common.isNullOrEmpty(result[i].DoorNo) ? result[i].DoorNo : '')
              result[i].dataURL = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + result[i].shopID
              result[i].logo = common.formatImgUrl(result[i].logo, 72, 72, 1, 100, '_raw')
            }
            that.setData({
              searchListData: result,
            })
          } else {
            that.setData({
              searchListData: [],
            })
          }
        },
        errorCallback: function (res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    /**
     * 将搜索结果保存到本地
     */
    setLocalShopSearch: function (e) {
      try {
        let listOld = []
        const value = wx.getStorageSync('shopSearch' + $mid)
        if (value) {
          listOld = JSON.parse('[' + value + ']')
        }
        const { id, name, logo } = e.currentTarget.dataset
        const isHas = listOld.find(item => item.id == id)
        let url = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + id
        let itemStr = `{"id":"${id}","name":"${name}","url": "${url}","logo":"${logo}"}`
        if (!isHas) {
          if (listOld.length > 9) {
            listOld.pop()
          }
          listOld.unshift(JSON.parse(itemStr))
          var str = JSON.stringify(listOld)
          var targetStr = str.substr(1).substr(0, str.length - 2)
          wx.setStorage({
            key: 'shopSearch' + $mid,
            data: targetStr,
          })
        }
      } catch (e) {
        console.log(e)
      }
    },

    //切换tab
    changetab(e){
      let idx = e.currentTarget.dataset.index
      let type = this.data.type
      let shopdata = this.data.shopdata
      type = idx==0?2:1
      shopdata = idx==0?this.data.shopdata2:this.data.shopdata1
      this.setData({
        curtab:idx,
        type,
        shopdata,
        showshoptip:shopdata?.shopModelList.length>=2,
        showup:shopdata?.shopModelList.length>=2?true:false,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getshoplist(2)
      this.getshoplist(1)

      let shoplistUrl = this.data.shoplistUrl
      if (this.data.cardLever == 'P') {
        shoplistUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/suitshop?cardActivityID=0`
      } else {
        shoplistUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/suitshop?cardActivityID=${this.data.cardActivityID}`
      }
      this.setData({
        shoplistUrl,
      })

      if (!common.isLogin()) {
        let pageUrl = this.pageUrl
        common.goAuthPage(pageUrl, '', '', "redirectTo")
        return
      } else {
        this.GetMyStoredCard()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
  })
)

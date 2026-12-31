// views/user/right/privilege/index.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showPage: false,
      allShopList: [],
      styleOne: false,
      memberName: '',
      ShopListDisplayType: 1,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      if (options.memberName) {
        console.log('memberName', this.options.memberName)
        this.setData({
          memberName: options.memberName,
        })
      }
      this._getMallConfig()
      this.getCategray()
    },
    _getMallConfig() {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/home/MallConfig/GetByMallID`, params, {
        successCallback: res => {
          console.log('商户配置', res)
          const ShopListDisplayType = res.d.ShopConfigExt.ShopListDisplayType
          this.setData({
            ShopListDisplayType,
          })
        },
      })
    },
    getCategray() {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/home/shop/GetListMallCategory`, params, {
        successCallback: res => {
          const List = res.d.List
          List.map(ele => {
            ele.result = []
            return ele
          })
          this.setData({
            allShopList: List,
          })
          this._getShopList2()
        },
      })
    },
    queryShop(e) {
      const { index, item } = e.currentTarget.dataset
      const isShow = item.show
      const { allShopList } = this.data
      allShopList[index].show = !allShopList[index].show
      this.setData({ allShopList: this.data.allShopList })
      // this._getShopList(index, item)
    },
    formatPromotion(memberName, PromotionInfo) {
      const pArr = PromotionInfo.split(',') || PromotionInfo.split('，')
      let curCard = pArr.find(ele => ele.includes(memberName))
      if (curCard) {
        curCard = curCard.replace(/：/g, ':')
        const newcard = { cardName: curCard.split(':')[0], cardDis: curCard.split(':')[1] }
        return newcard
      } else {
        return ''
      }
    },
    _handleData(arr1, arr2) {
      console.log('arr2', arr2)
      const { memberName } = this.data
      for (let i = 0; i < arr2.length; i++) {
        for (let j = 0; j < arr1.length; j++) {
          if (arr2[i].CommercialTypeID === arr1[j].Code) {
            arr1[j].result.push(arr2[i])
            break
          }
        }
      }
      return arr1
    },
    _getShopList2() {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      const params = {
        BlockID: null,
        CategoryID: 0,
        FloorID: null,
        Key: '',
        MallID: getApp().globalData.mallId,
        OrderField: 1,
        pageIndex: 1,
        pageSize: 500,
      }
      const { allShopList, memberName } = this.data
      common.invokeAPI(`${this.domain}api/home/shop/GetList`, params, {
        successCallback: res => {
          const ShopList = res.d.ShopList.filter(ele => ele.PromotionInfo)
          console.log('有优惠的商户', ShopList)
          for (const item of ShopList) {
            // eslint-disable-next-line no-useless-escape
            item.PromotionInfo = item.PromotionInfo.replace(/<br \/\>/g, ',')
            item.Logo = common.formatImgUrl(item.Logo, 64, 64, 1, 100, 'png')
            item.PromotionInfo = this.formatPromotion(memberName, item.PromotionInfo)
          }
          const list = this._handleData(allShopList, ShopList)

          const proList = list.filter(ele => ele.result.length > 0)
          for (const item of proList) {
            item.show = true
          }
          console.log('proList', proList)
          for (const item of proList) {
            item.result = this.sameValueConcat(item.result)
          }
          for (const item of proList) {
            for (const ele of item.result) {
              if (ele.children.every(pro => pro.PromotionInfo == '')) {
                ele.PromotionInfo = 0
              } else {
                ele.PromotionInfo = 1
              }
            }
          }

          for (const item of proList) {
            if (item.result.find(ele => ele.PromotionInfo === 1)) {
              item.PromotionInfo = 1
            }
          }

          this.setData({
            allShopList: proList,
          })
          setTimeout(() => {
            this.setData({
              showPage: true,
            })
          }, 100)
          wx.hideLoading()
        },
      })
    },
    _getShopList(index, item) {
      const { allShopList, memberName } = this.data
      const CategoryID = item.Code
      // allShopList[index].show = !allShopList[index].show
      const params = {
        BlockID: null,
        CategoryID,
        FloorID: null,
        Key: '',
        MallID: getApp().globalData.mallId,
        OrderField: 1,
        pageIndex: 1,
        pageSize: 100,
      }

      common.invokeAPI(`${this.domain}api/home/shop/GetList`, params, {
        successCallback: res => {
          const ShopList = res.d.ShopList.filter(ele => ele.PromotionInfo)
          for (const item of ShopList) {
            // eslint-disable-next-line no-useless-escape
            item.PromotionInfo = item.PromotionInfo.replace(/<br \/\>/g, ',')
          }
          const newShopList = ShopList.filter(ele => ele.PromotionInfo.indexOf(memberName) > -1)
          console.log('newShopList', newShopList)
          for (const item of newShopList) {
            item.Logo = common.formatImgUrl(item.Logo, 64, 64, 1, 100, 'png')
            item.PromotionInfo = this.formatPromotion(memberName, item.PromotionInfo)
          }
          const newList = this.sameValueConcat(newShopList)
          console.log('newList', newList)
          allShopList[index].ShopList = newList
          this.setData({
            allShopList: this.data.allShopList,
          })
          try {
            const allList = this.data.allShopList.filter(ele => ele.ShopList.length > 0)
            this.setData({
              allShopList: allList,
            })
            setTimeout(() => {
              this.setData({
                showPage: true,
              })
            }, 100)
          } catch (error) {
            setTimeout(() => {
              this.setData({
                showPage: true,
              })
            }, 100)
          }
        },
      })
    },
    sameValueConcat(data) {
      const floors = [
        {
          FloorName: 'P1',
          sort: 1,
        },
        {
          FloorName: 'LG',
          sort: 2,
        },
        {
          FloorName: 'L1',
          sort: 3,
        },
        {
          FloorName: 'L2',
          sort: 4,
        },
        {
          FloorName: 'L3',
          sort: 5,
        },
        {
          FloorName: 'L4',
          sort: 6,
        },
      ]
      let dataInfo = {}
      data.forEach((item, index) => {
        let { FloorName } = item
        const idx = floors.findIndex(ele => ele.FloorName === FloorName)

        let floorSort = ''
        if (idx !== -1) {
          floorSort = floors[idx].sort
        } else {
          floorSort = 1
        }
        if (!dataInfo[FloorName]) {
          dataInfo[FloorName] = {
            // PromotionInfo: item.PromotionInfo,
            FloorName,
            floorSort,
            children: [],
          }
        }
        dataInfo[FloorName].children.push(item)
      })
      let list = Object.values(dataInfo)
      list.sort((a, b) => {
        return a.floorSort - b.floorSort
      }) //升序
      return list
    },

    onShow() {},
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      console.log('shareUrl', shareUrl)
      return {
        title: '精选购物优惠',
        path: shareUrl,
        // imageUrl: this.data.shareData.SharePhoto,
      }
    },
  }),
)

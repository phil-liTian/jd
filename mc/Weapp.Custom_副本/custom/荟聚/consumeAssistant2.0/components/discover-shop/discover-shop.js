const common = require('../../../../utils/common.js')

Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal) {
        if (newVal && newVal.ui && newVal.ui.mcObj && newVal.ui.mcObj.shops) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: {
      type: String,
      value: '',
    },
    // 静态 UI 资源
    iconParking: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/8ca3ibb0-3789-43ff-9ab4-751b0a191ce3.png',
    },
    iconParkTextImage: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/8cbafa50-f42f-4c49-ab09-fdcc087e2508.png',
    },
    arrowIconUrl: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/86acg003-0bc0-4ed9-a6dc-5537b91db387.png',
    },
    locationIconUrl: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/86a2gf96-e087-4899-9c3a-d0ece8e6fd31.png',
    },
    moreIconUrl: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/82a9g256-f8d4-4093-8089-f158131f797c.png',
    },
  },

  data: {
    shopList: [
      {
        merchantId: 'mock_1',
        name: '阿嬷手作',
        price: '¥ 28.00/人',
        logo: 'https://i1.mallcoo.cn/sp_mall/85abg4bb-657b-48d2-9982-c950d150f6b9.png',
        address: 'L1 01B01',
        expanded: true,
        hasMap: true,
        weworkQrCode: 'https://i1.mallcoo.cn/sp_mall/87a0g4b4-34d2-454c-811f-0ec2d9e500b7.png',
        actions: [
          {
            type: 'qywechat',
            text: '店铺企微',
            icon: 'https://i1.mallcoo.cn/sp_mall/8ba4g1f1-70d9-4ed5-90c3-4f223e338e4f.png',
          },
          {
            type: 'navigate',
            text: '导航',
            icon: 'https://i1.mallcoo.cn/sp_mall/86a8h933-62ef-429d-8fad-72f8112ceded.png',
          },
          {
            type: 'contact',
            text: '联系商家',
            icon: 'https://i1.mallcoo.cn/sp_mall/88aeg7b9-727e-424b-90cf-2d5b16b93f55.png',
            appId: 'wx123456789',
            path: 'pages/merchant/detail?id=mock_1',
          },
        ],
        discountTitle: '商户优惠',
        coupons: [
          {
            name: '大众点评优惠',
            icon: 'https://i1.mallcoo.cn/sp_mall/8ea7gcf9-1299-49eb-83f5-6d43a0f73bbc.png',
            isRound: false,
            btnText: '立即购买',
            type: 'thirdShop',
            appId: 'wx123456789',
            path: 'pages/index/index',
            url: '',
          },
          {
            name: '夏日限定满100减30',
            icon: 'https://i1.mallcoo.cn/sp_mall/85abg4bb-657b-48d2-9982-c950d150f6b9.png',
            isRound: false,
            btnText: '立即领取',
            currentPrice: '¥30',
            oldPrice: '',
            type: 'promotion',
            url: 'https://mock.mallcoo.cn/promo/1001',
          },
          {
            name: '买二送一特惠活动',
            icon: 'https://i1.mallcoo.cn/sp_mall/85abg4bb-657b-48d2-9982-c950d150f6b9.png',
            isRound: false,
            btnText: '立即领取',
            currentPrice: '',
            oldPrice: '',
            type: 'promotion',
            url: 'https://mock.mallcoo.cn/promo/1002',
          },
        ],
      },
      {
        merchantId: 'mock_2',
        name: '茶颜悦色',
        price: '¥ 35.00/人',
        logo: 'https://i1.mallcoo.cn/sp_mall/8ba4g1f1-70d9-4ed5-90c3-4f223e338e4f.png',
        address: 'B1 茶饮区 B1-22',
        expanded: true,
        hasMap: false,
        weworkQrCode: '',
        actions: [],
        discountTitle: '商户优惠',
        coupons: [],
      },
    ],
    expandedMap: {},
    couponExpandedMap: {},
  },

  methods: {
    handleMessageObj(message) {
      const mcObj = message.ui.mcObj
      const shops = (mcObj.shops || []).map(shop => {
        // 拼接地址
        const addressParts = [shop.floor, shop.buildingNo, shop.doorNo].filter(Boolean)
        const address = addressParts.join(' ')

        // 人均消费
        const price = shop.avgSpending > 0 ? `¥ ${shop.avgSpending.toFixed(2)}/人` : ''

        // 构造 actions
        const actions = []
        if (shop.weworkQrCode) {
          actions.push({
            type: 'qywechat',
            text: '店铺企微',
            icon: 'https://i1.mallcoo.cn/sp_mall/8ba4g1f1-70d9-4ed5-90c3-4f223e338e4f.png',
          })
        }
        if (shop.hasMap) {
          actions.push({
            type: 'navigate',
            text: '导航',
            icon: 'https://i1.mallcoo.cn/sp_mall/86a8h933-62ef-429d-8fad-72f8112ceded.png',
          })
        }
        if (shop.thirdShop && shop.thirdShop.appId) {
          actions.push({
            type: 'contact',
            text: '联系商家',
            icon: 'https://i1.mallcoo.cn/sp_mall/88aeg7b9-727e-424b-90cf-2d5b16b93f55.png',
            appId: shop.thirdShop.appId,
            path: shop.thirdShop.path || '',
          })
        }

        // 构造 coupons：thirdShop 优先排首位
        const coupons = []
        if (shop.thirdShop) {
          coupons.push({
            name: shop.thirdShop.title || '大众点评优惠',
            icon: 'https://i1.mallcoo.cn/sp_mall/8ea7gcf9-1299-49eb-83f5-6d43a0f73bbc.png',
            isRound: false,
            btnText: shop.thirdShop.buttonName || '立即购买',
            type: 'thirdShop',
            appId: shop.thirdShop.appId || '',
            path: shop.thirdShop.path || '',
            url: '',
          })
        }
        ;(shop.promotions || []).forEach(promo => {
          coupons.push({
            name: promo.name || '',
            icon: common.formatImgUrl(promo.photo),
            isRound: true,
            btnText: '立即领取',
            currentPrice: promo.payType === 2 || promo.payType === 3 ? `¥${promo.amount || 0}` : '',
            oldPrice: '',
            type: 'promotion',
            url: promo.url || '',
          })
        })
        return {
          merchantId: shop.merchantId,
          floorId: shop.floorId || '',
          name: shop.merchantName || '',
          price: price,
          logo: common.formatImgUrl(shop.logo),
          address: address,
          expanded: true,
          hasMap: shop.hasMap || false,
          weworkQrCode: common.formatImgUrl(shop.weworkQrCode) || '',
          actions: actions,
          discountTitle: '商户优惠',
          coupons: coupons,
          tags: shop.tags || [],
        }
      })

      const expandedMap = {}
      const couponExpandedMap = {}
      shops.forEach((item, index) => {
        expandedMap[index] = true
        couponExpandedMap[index] = false
      })

      this.setData({
        shopList: shops,
        expandedMap,
        couponExpandedMap,
      })
    },

    isExpanded(index) {
      return this.data.expandedMap[index] || false
    },

    toggleCard(e) {
      const index = e.currentTarget.dataset.index
      const key = `expandedMap.${index}`
      this.setData({ [key]: !this.isExpanded(index) })
    },

    gotoPage(e) {
      common.saAddEventArg({
        eventarg: '5b77b6',
        iconname: '租户卡片详情按钮',
        ua_type: 1,
      })
      const url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },

    toggleMoreCoupons(e) {
      const index = e.currentTarget.dataset.index
      const key = `couponExpandedMap.${index}`
      const current = this.data.couponExpandedMap[index] || false
      this.setData({ [key]: !current })
    },

    toggleTag(e) {
      const cardIndex = e.currentTarget.dataset.cardIndex
      const tagIndex = e.currentTarget.dataset.tagIndex
      const key = `shopList[${cardIndex}].tags[${tagIndex}].active`
      this.setData({
        [key]: !this.data.shopList[cardIndex].tags[tagIndex].active,
      })
    },

    onActionTap(e) {
      const actionType = e.currentTarget.dataset.actionType
      const shopLogo = e.currentTarget.dataset.shopLogo
      const shopName = e.currentTarget.dataset.shopName
      const weworkQrCode = e.currentTarget.dataset.weworkQrCode
      const contactAppId = e.currentTarget.dataset.contactAppId
      const contactPath = e.currentTarget.dataset.contactPath
      const merchantId = e.currentTarget.dataset.merchantId
      const floorId = e.currentTarget.dataset.floorId
      if (actionType === 'qywechat') {
        common.saAddEventArg({
          eventarg: '26ca8d',
          iconname: '店铺企微按钮',
          iconurl: shopLogo || '',
          ua_type: 1,
        })
        this.triggerEvent('qywechatshow', {
          logo: shopLogo || '',
          name: shopName || '',
          qrCode: weworkQrCode || '',
        })
        return
      }
      if (actionType === 'navigate') {
        const { domain, mallId } = this.data.message.ui
        common.goRoutePage(`${domain}a/map/${mallId}/shop/p0#p=p1&mode=shop&fid=${floorId}&searchType=3&searchVal=${merchantId}`)
        return
      }
      if (actionType === 'contact' && contactAppId) {
        wx.navigateToMiniProgram({
          appId: contactAppId,
          path: contactPath || '',
          fail(err) {
            console.error('跳转大众点评失败', err)
          },
        })
        return
      }
    },

    onCouponTap(e) {
      const cardIndex = e.currentTarget.dataset.cardIndex
      const couponIndex = e.currentTarget.dataset.couponIndex
      const coupon = this.data.shopList[cardIndex].coupons[couponIndex]
      if (coupon.type === 'thirdShop' && coupon.appId) {
        common.saAddEventArg({
          eventarg: '8ad22d',
          iconname: '点评优惠立即购买按钮',
          iconurl: coupon.icon || '',
          ua_type: 1,
        })
        // 跳转第三方小程序
        wx.navigateToMiniProgram({
          appId: coupon.appId,
          path: coupon.path || '',
          fail(err) {
            console.error('跳转第三方小程序失败', err)
          },
        })
        return
      }
      if (coupon.type === 'promotion' && coupon.url) {
        common.goRoutePage(coupon.url)
        return
      }
      this.triggerEvent('couponsptap', { cardIndex, couponIndex })
    },
  },
})

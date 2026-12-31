const common = require('../../../../utils/common.js')

const PAGE_SIZE = 5 // 每页展示的店铺数量，修改此处即可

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
      value: 'https://i1.mallcoo.cn/sp_mall/8aa4ic5d-70c1-4590-8d5e-c836816a07ff.png',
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
    currentPage: 0, // 当前页
    allShops: [
      {
        merchantId: 'mock_1',
        name: '阿嬷手作',
        logo: 'https://i1.mallcoo.cn/sp_mall/85abg4bb-657b-48d2-9982-c950d150f6b9.png',
        address: 'L1 01B01',
        expanded: false,
        shopStatusTags: ['即将开业', '餐饮'],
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
            name: '开业特惠满100减30',
            icon: 'https://i1.mallcoo.cn/sp_mall/85abg4bb-657b-48d2-9982-c950d150f6b9.png',
            isRound: false,
            btnText: '查看详情',
            currentPrice: '¥30',
            oldPrice: '',
            type: 'promotion',
            url: 'https://mock.mallcoo.cn/promo/1001',
          },
        ],
      },
      {
        merchantId: 'mock_2',
        name: '喜茶',
        logo: 'https://i1.mallcoo.cn/sp_mall/85abg4bb-657b-48d2-9982-c950d150f6b9.png',
        address: 'L2 03A05',
        expanded: false,
        shopStatusTags: ['筹备中', '茶饮'],
        hasMap: false,
        weworkQrCode: '',
        actions: [],
        discountTitle: '商户优惠',
        coupons: [],
      },
    ],
    shopList: [], // 当前页展示的数据，由 renderPage 切片填充
    expandedMap: {},
    couponExpandedMap: {},
    refreshAnimating: false,
  },

  attached() {
    // 用 mock allShops 初始化第一页（真实数据到来后 observer 会覆盖）
    this.renderPage(this.data.allShops, 0)
  },

  methods: {
    handleMessageObj(message) {
      const mcObj = message.ui.mcObj
      const shops = (mcObj.shops || []).map(shop => {
        // 拼接地址
        const addressParts = [shop.floor, shop.buildingNo, shop.doorNo].filter(Boolean)
        const address = addressParts.join(' ')

        // 状态标签：营业状态 + 业态分类
        const opStatusMap = {
          1: '营业中',
          2: '停止营业',
          3: '装修中',
          4: '即将开业',
        }
        const opStatusText = opStatusMap[shop.opStatus] || ''
        const shopStatusTags = [opStatusText, shop.category].filter(Boolean)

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
            icon: common.formatImgUrl(promo.thumbnail),
            isRound: true,
            btnText: '查看详情',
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
          logo: common.formatImgUrl(shop.logo) || '',
          address: address,
          expanded: false,
          shopStatusTags: shopStatusTags,
          hasMap: shop.hasMap || false,
          weworkQrCode: common.formatImgUrl(shop.weworkQrCode) || '',
          actions: actions,
          discountTitle: '商户优惠',
          coupons: coupons,
          tags: shop.tags || [],
        }
      })

      this.setData({ allShops: shops })
      this.renderPage(shops, 0)
    },

    // 根据页码切片，重置展开状态
    renderPage(allShops, page) {
      const total = allShops.length
      const start = (page * PAGE_SIZE) % (total || 1)
      const pageShops = allShops.slice(start, start + PAGE_SIZE)
      const expandedMap = {}
      const couponExpandedMap = {}
      pageShops.forEach((item, index) => {
        expandedMap[index] = true
        couponExpandedMap[index] = false
      })
      this.setData({
        shopList: pageShops,
        expandedMap,
        couponExpandedMap,
        currentPage: page,
        showRefresh: allShops.length > PAGE_SIZE,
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

    onActionTap(e) {
      const cardIndex = e.currentTarget.dataset.cardIndex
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
      this.triggerEvent('actiontap', { cardIndex, actionType })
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

    handleRefresh() {
      if (this.data.refreshAnimating) return
      const allShops = this.data.allShops
      if (allShops.length <= PAGE_SIZE) return
      const totalPages = Math.ceil(allShops.length / PAGE_SIZE)
      const nextPage = (this.data.currentPage + 1) % totalPages
      this.setData({ refreshAnimating: true })
      this.renderPage(allShops, nextPage)
      setTimeout(() => {
        this.setData({ refreshAnimating: false })
      }, 300)
    },
  },
})

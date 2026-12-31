const common = require('../../../../utils/common.js')
import getDoubleMemberUrl from '../../utils/hjutils.js'
Component({
  properties: {
    // ========== 头部装饰 ==========
    cardBg: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/80a7j7fa-25c6-43bd-826d-e05811b94da4.png',
    },
    avatarImg: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/89aajac8-4229-46c7-8b50-5a9b913299e9.png',
    },
    pointsIcon: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/82a7j7e6-747c-41d6-99f1-39e311bbf08a.png',
    },
    memberCardIcon: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/8eb3aa6b-a084-431f-a710-11d063c60a51.png',
    },

    // ========== 轮播装饰：新店入住 ==========
    store: {
      type: Object,
      value: {
        bgLayer1: 'https://i1.mallcoo.cn/sp_mall/87a3j3e1-f1b8-4c3c-8b7a-0fa636d9ac46.png',
        bgLayer2: 'https://i1.mallcoo.cn/sp_mall/8fa4ja24-7ac3-423e-9f15-15c471fa0e87.png',
        pinIcon: 'https://i1.mallcoo.cn/sp_mall/8aabj496-bf76-48e0-9560-b0c1c616bffd.png',
        headerBgDecor: 'https://i1.mallcoo.cn/sp_mall/85a4j3b6-4e32-43a4-9317-099163c56ed7.png',
        headerBgColor: 'https://i1.mallcoo.cn/sp_mall/80abje6f-1cd9-4600-84c7-8d4b8933fa62.png',
        headerBgImage: 'https://i1.mallcoo.cn/sp_mall/8ea1jae5-c11c-4a76-844a-e5e075800652.jpg',
        headerBgOverlay: 'https://i1.mallcoo.cn/sp_mall/80abje6f-1cd9-4600-84c7-8d4b8933fa62.png',
        quoteLeft: 'https://i1.mallcoo.cn/sp_mall/88afjd7d-d74e-4c90-9007-bcc97961173c.png',
        quoteRight: 'https://i1.mallcoo.cn/sp_mall/87a7j1e5-b280-443e-a9f6-93c6127ea81d.png',
        arrowIcon: 'https://i1.mallcoo.cn/sp_mall/87abwa1c-15bf-41f5-bcc8-8fbeb4595186.png',
        locationIcon: 'https://i1.mallcoo.cn/sp_mall/8facjabd-2894-484c-812f-3b4dc1e16e30.png',
      },
    },

    // ========== 轮播装饰：荟聚快讯 ==========
    news: {
      type: Object,
      value: {
        bgLayer1: 'https://i1.mallcoo.cn/sp_mall/88a5j1cc-5db8-4a7c-bf1f-47d7577ba50c.png',
        bgLayer2: 'https://i1.mallcoo.cn/sp_mall/8aa7j3e8-b45b-4472-a87c-513460a21198.png',
        pinIcon: 'https://i1.mallcoo.cn/sp_mall/8aabj496-bf76-48e0-9560-b0c1c616bffd.png',
        headerBg1: 'https://i1.mallcoo.cn/sp_mall/80abje6f-1cd9-4600-84c7-8d4b8933fa62.png',
        headerBg2: 'https://i1.mallcoo.cn/sp_mall/8eaajaca-a613-4fab-b00e-c3c2bb764889.jpg',
        headerBg3: 'https://i1.mallcoo.cn/sp_mall/80abje6f-1cd9-4600-84c7-8d4b8933fa62.png',
        headerStroke: 'https://i1.mallcoo.cn/sp_mall/8eabj6cf-6bdf-4c81-8c7d-0d72b0f36c10.png',
        titleIcon1: 'https://i1.mallcoo.cn/sp_mall/82a5j518-3198-4b3b-b8ee-5b0740dba522.png',
        titleIcon2: 'https://i1.mallcoo.cn/sp_mall/8ba3j027-ab57-4900-b6d5-3306e87aa9d5.png',
        arrowIcon: 'https://i1.mallcoo.cn/sp_mall/87abwa1c-15bf-41f5-bcc8-8fbeb4595186.png',
        dateIcon: 'https://i1.mallcoo.cn/sp_mall/81a8j903-da1d-47d0-af57-f747a7f639d2.png',
      },
    },

    // ========== 轮播装饰：荟聚活动 ==========
    activity: {
      type: Object,
      value: {
        bgLayer1: 'https://i1.mallcoo.cn/sp_mall/81a3j2e0-e269-42f1-ad33-e25ecfb50599.png',
        bgLayer2: 'https://i1.mallcoo.cn/sp_mall/86acj884-bff4-4104-b18a-e92f3f83196f.png',
        headerBg1: 'https://i1.mallcoo.cn/sp_mall/80abje6f-1cd9-4600-84c7-8d4b8933fa62.png',
        headerBg2: 'https://i1.mallcoo.cn/sp_mall/82adje3b-8c7a-428a-915c-0e39dcd203ff.jpg',
        headerBg3: 'https://i1.mallcoo.cn/sp_mall/80abje6f-1cd9-4600-84c7-8d4b8933fa62.png',
        headerDynamic: 'https://i1.mallcoo.cn/sp_mall/83aejac2-2967-496b-852d-d3e115f7d52e.png',
        titleIcon1: 'https://i1.mallcoo.cn/sp_mall/8da8j4aa-00bb-4442-a744-7a011837fd97.png',
        titleIcon2: 'https://i1.mallcoo.cn/sp_mall/81aej5aa-a3a3-485e-9500-6a9a702231c5.png',
        arrowIcon: 'https://i1.mallcoo.cn/sp_mall/87abwa1c-15bf-41f5-bcc8-8fbeb4595186.png',
        dateIcon: 'https://i1.mallcoo.cn/sp_mall/81a8j903-da1d-47d0-af57-f747a7f639d2.png',
      },
    },

    // ========== 业务数据（由父层传入）==========
    carouselData: {
      type: Object,
      value: null,
      observer(newVal) {
        if (!newVal) return
        if (newVal.welcome) {
          this.setData({ welcomeUi: { content: newVal.welcome } })
        }
        const opStatusMap = {
          1: '营业中',
          2: '停止营业',
          3: '装修中',
          4: '即将开业',
        }
        const newArrivalsList = ((newVal.newArrivals && newVal.newArrivals.list) || []).map(item => ({
          ...item,
          logo: common.formatImgUrl(item.logo),
          openingActive: false,
          opStatusText: opStatusMap[item.opStatus] || '',
        }))
        const newsList = ((newVal.news && newVal.news.list) || []).map(item => ({
          ...item,
          photo: common.formatImgUrl(item.photo),
          publishTime: item.publishTime ? item.publishTime.replace(/\//g, '.') : '',
        }))
        const domain = getApp().globalData.domain
        const mallId = getApp().globalData.mallId
        const activitiesList = ((newVal.activities && newVal.activities.list) || []).map(item => ({
          ...item,
          photo: common.formatImgUrl(item.photo),
          startTime: item.startTime ? item.startTime.slice(0, 10).replace(/-/g, '.') : '',
          endTime: item.endTime ? item.endTime.slice(0, 10).replace(/-/g, '.') : '',
          detailUrl: `${domain}a/hui/${mallId}/activity/detailV2?id=${item.actId}`,
        }))
        this.setData({
          newArrivalsList,
          newsList,
          activitiesList,
          logo: common.formatImgUrl(newVal.logo) || this.data.logo,
        })
      },
    },
  },

  data: {
    welcomeUi: null,
    newArrivalsList: [],
    newsList: [],
    activitiesList: [],
    currentIndex: 0,
    logo: 'https://i1.mallcoo.cn/sp_mall/89aajac8-4229-46c7-8b50-5a9b913299e9.png',
  },

  methods: {
    onSwiperChange(e) {
      this.setData({ currentIndex: e.detail.current })
    },
    onPromotionListTap() {
      common.saAddEventArg({
        eventarg: '65fb96',
        iconname: '荟聚活动卡片更多按钮',
        ua_type: 1,
      })
      const app = getApp()
      const mallId = app.globalData.mallId
      const domain = app.globalData.domain
      common.goRoutePage(`${domain}a/hui/${mallId}/promotion/index?t=1`)
    },
    gotoPage(e) {
      const url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
    onActivityItemTap(e) {
      const { url, item } = e.currentTarget.dataset
      common.saAddEventArg({
        eventarg: 'cc9089',
        iconname: '荟聚活动卡片明细',
        iconurl: (item && item.photo) || '',
        ua_type: 1,
      })
      common.goRoutePage(url)
    },
    onMemberTagTap() {
      this.triggerEvent('memberTap')
    },
    onStoreMoreTap() {
      common.saAddEventArg({
        eventarg: '3d8736',
        iconname: '新店入驻卡片更多按钮',
        ua_type: 1,
      })
      this.triggerEvent('sendMessageEvent', { value: '新店列表' })
    },
    onStoreItemTap(e) {
      const app = getApp()
      const mallId = app.globalData.mallId
      const domain = app.globalData.domain
      const id = e.currentTarget.dataset.id
      common.saAddEventArg({
        eventarg: '2a4a97',
        iconname: '新店入驻卡片明细',
        ua_type: 1,
      })
      common.goRoutePage(`${domain}a/home/${mallId}/shop/detail?id=${id}`)
    },
    onOpeningToggle(e) {
      const index = e.currentTarget.dataset.index
      const key = `newArrivalsList[${index}].openingActive`
      this.setData({
        [key]: !this.data.newArrivalsList[index].openingActive,
      })
    },
    onNewsMoreTap() {
      common.saAddEventArg({
        eventarg: '0f5ae0',
        iconname: '荟聚快讯卡片更多按钮',
        ua_type: 1,
      })
      this.triggerEvent('sendMessageEvent', { value: '快讯列表' })
    },
    onNewsItemTap(e) {
      const app = getApp()
      const mallId = app.globalData.mallId
      const domain = app.globalData.domain
      const id = e.currentTarget.dataset.id
      common.saAddEventArg({
        eventarg: '0adbe4',
        iconname: '荟聚快讯卡片明细',
        ua_type: 1,
      })
      common.goRoutePage(`${domain}a/content/${mallId}/article/detail?id=${id}`)
    },
    onActivityMoreTap() {
      this.triggerEvent('activityMoreTap')
    },
    onInviteTap() {
      // const app = getApp()
      // const mallId = app.globalData.mallId
      // const domain = app.globalData.domain
      // common.goRoutePage(`${domain}a/custom/${mallId}/member`)
      common.goRoutePage(getDoubleMemberUrl({}))
    },
  },
})

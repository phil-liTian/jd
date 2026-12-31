import master from '../../../utils/app/master.js'
import common from '../../../utils/common.js'
import api from '../../../utils/config/api.js'

const { statusBarHeight, windowHeight, windowWidth } = getApp().globalData
const ACTIVITY_ACTION_WIDTH = 137
const SHOP_ACTION_WIDTH = 137

function formatShopLocation (item) {
  var blockName = String(item.BlockName || '').trim()
  var floorName = String(item.FloorNameExt || item.FloorName || '').trim()
  var defaultDoorNo = String(item.DoorNoExt || item.DoorNo || '').trim()
  var addressText = String(item.AddressExt || item.DoorNoExt || item.DoorNo || '').trim()
  if (!addressText) return [blockName, floorName].filter(Boolean).join('-')

  var locations = []
  addressText.split(/[,，]/).forEach(function (address, addressIndex) {
    var parts = address.trim().replace(/[\/／]/g, '-').replace(/\s+/g, '-').split('-').filter(Boolean)
    if (!parts.length) return

    if (addressIndex === 0 && parts.length >= 3) {
      locations.push({
        block: parts[0],
        floor: parts[1],
        door: parts[2]
      })
      for (var partIndex = 3; partIndex + 1 < parts.length; partIndex += 2) {
        locations.push({
          block: parts[0],
          floor: parts[partIndex],
          door: parts[partIndex + 1]
        })
      }
      return
    }

    var previousLocation = locations[locations.length - 1] || {}
    if (addressIndex === 0 && parts.length === 2 && blockName && parts[0] === blockName) {
      locations.push({
        block: blockName,
        floor: parts[1],
        door: defaultDoorNo
      })
      return
    }
    locations.push({
      block: previousLocation.block || blockName,
      floor: parts.length > 1 ? parts[0] : (previousLocation.floor || floorName),
      door: parts.length > 1 ? parts[1] : parts[0]
    })
  })

  return locations.map(function (location, index) {
    var previousLocation = locations[index - 1]
    if (index === 0 || !previousLocation || location.block !== previousLocation.block) {
      return [location.block, location.floor, location.door].filter(Boolean).join('-')
    }
    if (location.floor !== previousLocation.floor) {
      return [location.floor, location.door].filter(Boolean).join('-')
    }
    return location.door
  }).filter(Boolean).join(', ')
}

Page(master.build({
  data: {
    navigationBarHeight: statusBarHeight + 44,
    scrollHeight: windowHeight - statusBarHeight - 44,
    tabHeight: Math.round(68 * windowWidth / 393),
    activeTab: 'shop',
    list: [],
    over: false,
    loading: false,
    pageIndex: 1,
    pageSize: 10,
    noData: false,
    shopFavoriteSubmitting: 0,
    activityList: [],
    activityOver: false,
    activityLoading: false,
    activityPageIndex: 1,
    activityPageSize: 10,
    activityNoData: false,
    activityFavoriteSubmitting: 0,
    cancelFavoriteDialogShow: false,
    cancelFavoriteType: '',
    cancelFavoriteShopId: 0,
    cancelFavoriteActivityId: 0,
  },

  handleTabChange (e) {
    const { tab } = e.currentTarget.dataset
    if (tab === this.data.activeTab) return

    this.setData({ activeTab: tab }, () => {
      if (tab === 'activity') {
        this.activityPullDownComponent = this.selectComponent('#activityPulldown')
        if (this.data.activityList.length === 0) this.getActivityList()
        return
      }

      this.pullDownComponent = this.selectComponent('#pulldown')
      if (this.data.list.length === 0) this.getList()
    })
  },

  getList () {
    const { loading, over, pageIndex, pageSize, list } = this.data
    if (loading || over) return

    this.setData({ loading: true })
    this.pullDownComponent && this.pullDownComponent.loadingStatus(1)

    const postData = {
      mallid: getApp().globalData.mallId,
      pageIndex,
      pageSize,
      orderField: 1
    }

    common.invokeAPI(`${api.ApiRootUrl_Home}shop/GetFavouriteList`, postData, {
      successCallback: res => {
        const data = res && res.d ? res.d : {}
        const result = Array.isArray(data.ShopList) ? data.ShopList : []
        const newList = list.concat(result.map(item => this.normalizeShop(item)))
        const hasMore = result.length === pageSize

        this.setData({
          list: newList,
          pageIndex: pageIndex + 1,
          over: !hasMore,
          loading: false,
          noData: newList.length === 0,
        })
        this.pullDownComponent && this.pullDownComponent.loadingStatus(
          result.length ? 2 : 0,
          hasMore
        )
      },
      errorCallback: () => {
        this.setData({ loading: false })
        this.pullDownComponent && this.pullDownComponent.loadingStatus(-1)
      },
    })
  },

  normalizeShop (item) {
    const tags = this.getShopTags(item)
    const locationText = formatShopLocation(item)
    const distance = item.DistanceText || item.DistanceDesc || item.Distance || ''

    return Object.assign({}, item, {
      imgUrl: common.formatImgUrl(item.Logo, 200, 200, 1, 100, '_raw'),
      locationText,
      distanceText: typeof distance === 'number' ? `${distance}m` : distance,
      shoptags: tags.slice(0, 1),
      swipeOffset: 0,
      dataHref: `${this.domain}a/home/${getApp().globalData.mallId}/shop/detail?id=${item.ID}`,
    })
  },

  handleShopTap (e) {
    const { index } = e.currentTarget.dataset
    const item = this.data.list[index]
    if (!item) return
    if (this.shopDidSwipe) {
      this.shopDidSwipe = false
      return
    }
    if (item.swipeOffset) {
      this.closeShopActions()
      return
    }
    common.goRoutePage(item.dataHref)
  },

  handleShopTouchStart (e) {
    const { index } = e.currentTarget.dataset
    const touch = e.touches && e.touches[0]
    const item = this.data.list[index]
    if (!touch || !item) return

    this.shopTouchState = {
      index,
      startX: touch.clientX,
      startY: touch.clientY,
      initialOffset: item.swipeOffset || 0,
      horizontal: false,
    }
    this.shopDidSwipe = false
  },

  handleShopTouchMove (e) {
    const state = this.shopTouchState
    const touch = e.touches && e.touches[0]
    if (!state || !touch) return

    const deltaX = touch.clientX - state.startX
    const deltaY = touch.clientY - state.startY
    if (!state.horizontal && Math.abs(deltaX) <= Math.abs(deltaY)) return
    if (Math.abs(deltaX) < 4) return

    state.horizontal = true
    this.shopDidSwipe = true
    const offset = state.initialOffset + deltaX * 750 / windowWidth
    const swipeOffset = Math.max(-SHOP_ACTION_WIDTH, Math.min(0, offset))
    this.setShopSwipeOffset(state.index, swipeOffset, true)
  },

  handleShopTouchEnd () {
    const state = this.shopTouchState
    this.shopTouchState = null
    if (!state || !state.horizontal) return

    const item = this.data.list[state.index]
    if (!item) return
    const swipeOffset = item.swipeOffset < -SHOP_ACTION_WIDTH / 2
      ? -SHOP_ACTION_WIDTH
      : 0
    this.setShopSwipeOffset(state.index, swipeOffset)
  },

  setShopSwipeOffset (index, swipeOffset, moving) {
    const list = this.data.list.map((item, itemIndex) => {
      if (itemIndex === index) {
        return Object.assign({}, item, { swipeOffset, swipeMoving: Boolean(moving) })
      }
      if (swipeOffset < 0 && item.swipeOffset) {
        return Object.assign({}, item, { swipeOffset: 0, swipeMoving: false })
      }
      return item
    })
    this.setData({ list })
  },

  closeShopActions () {
    const list = this.data.list.map(item => {
      if (!item.swipeOffset) return item
      return Object.assign({}, item, { swipeOffset: 0, swipeMoving: false })
    })
    this.setData({ list })
  },

  handleCancelShopFavorite (e) {
    const { index } = e.currentTarget.dataset
    const item = this.data.list[index]
    if (!item || this.data.shopFavoriteSubmitting) return

    this.setData({
      cancelFavoriteDialogShow: true,
      cancelFavoriteType: 'shop',
      cancelFavoriteShopId: item.ID,
    })
  },

  getShopTags (item) {
    if (Array.isArray(item.Tags) && item.Tags.length) {
      return item.Tags.map(tag => typeof tag === 'string' ? tag : tag.Name).filter(Boolean)
    }

    const tags = []
    if (item.Corner) tags.push(item.Corner)
    if (item.HasGroupon) tags.push('团购')
    if (item.HasActivity) tags.push('活动')
    if (item.HasPromotion) tags.push('优惠')
    return tags
  },

  getActivityList () {
    const {
      activityLoading,
      activityOver,
      activityPageIndex,
      activityPageSize,
      activityList,
    } = this.data
    if (activityLoading || activityOver) return

    this.setData({ activityLoading: true })
    this.activityPullDownComponent && this.activityPullDownComponent.loadingStatus(1)

    const postData = {
      MallID: getApp().globalData.mallId,
      UserToken: common.getAuthToken(),
      PageIndex: activityPageIndex,
      PageSize: activityPageSize,
    }

    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetxgzdFavoriteList`, postData, {
      successCallback: res => {
        const result = this.getActivityResult(res && res.d)
        const normalizedList = result.map(item => this.normalizeActivity(item))
        const newList = this.mergeActivityList(activityList, normalizedList)
        const hasMore = result.length === activityPageSize

        this.setData({
          activityList: newList,
          activityPageIndex: activityPageIndex + 1,
          activityOver: !hasMore,
          activityLoading: false,
          activityNoData: newList.length === 0,
        })
        this.activityPullDownComponent && this.activityPullDownComponent.loadingStatus(
          result.length ? 2 : 0,
          hasMore
        )
      },
      errorCallback: () => {
        this.setData({ activityLoading: false })
        this.activityPullDownComponent && this.activityPullDownComponent.loadingStatus(-1)
      },
    })
  },

  getActivityResult (data) {
    if (Array.isArray(data)) return data
    if (!data) return []

    const result = data.List || data.ActivityList || data.PromotionModelList || data.Data
    if (result && !Array.isArray(result)) return this.getActivityResult(result)
    return Array.isArray(result) ? result : []
  },

  mergeActivityList (currentList, appendList) {
    const idMap = {}
    currentList.forEach(item => {
      idMap[item.ID] = true
    })
    return currentList.concat(appendList.filter(item => {
      if (idMap[item.ID]) return false
      idMap[item.ID] = true
      return true
    }))
  },

  normalizeActivity (item) {
    const statusMap = {
      1: { text: '进行中', className: 'ongoing' },
      2: { text: '待开始', className: 'pending' },
      3: { text: '已结束', className: 'ended' },
    }
    const status = statusMap[item.Status] || { text: '', className: '' }
    const photo = item.PhotoSmall || item.Photo || item.HeadImage || ''
    const payAmount = Number(item.PayAmount) || 0
    const payBonus = Number(item.PayBonus) || 0
    const activityPeriodText = this.getActivityPeriod(item.StartTime, item.EndTime)

    return Object.assign({}, item, {
      activityPhoto: common.formatImgUrl(photo, 200, 200, 1, 100, '_raw'),
      activityPeriodText,
      favoriteTimeText: item.FavoriteTime
        ? common.dateFormat(item.FavoriteTime, 'yyyy.MM.dd HH:mm')
        : '',
      payAmount,
      payBonus,
      isFree: payAmount === 0 && payBonus === 0,
      statusText: item.IsOffShelf ? '已下架' : status.text,
      statusClass: item.IsOffShelf ? 'off-shelf' : status.className,
      isOffShelf: Boolean(item.IsOffShelf),
      swipeOffset: 0,
      dataHref: item.Version === 2
        ? `${this.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${item.ID}`
        : `${this.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${item.ID}`,
    })
  },

  getActivityPeriod (startTime, endTime) {
    if (!startTime || !endTime) return ''

    const start = common.dateFormat(startTime, 'yyyy年M月d日 HH:mm')
    const end = common.dateFormat(endTime, 'yyyy年M月d日 HH:mm')
    return `活动有效期: ${start} - ${end}`
  },

  handleActivityRefresh () {
    this.setData({
      activityList: [],
      activityPageIndex: 1,
      activityOver: false,
      activityLoading: false,
      activityNoData: false,
    })
    this.getActivityList()
  },

  handleActivityLoadMore () {
    this.getActivityList()
  },

  handleActivityTap (e) {
    const { index } = e.currentTarget.dataset
    const item = this.data.activityList[index]
    if (!item) return
    if (this.activityDidSwipe) {
      this.activityDidSwipe = false
      return
    }
    if (item.swipeOffset) {
      this.closeActivityActions()
      return
    }
    if (item.isOffShelf) {
      common.showToast('该活动已下架')
      return
    }
    common.goRoutePage(item.dataHref)
  },

  handleActivityTouchStart (e) {
    const { index } = e.currentTarget.dataset
    const touch = e.touches && e.touches[0]
    const item = this.data.activityList[index]
    if (!touch || !item) return

    this.activityTouchState = {
      index,
      startX: touch.clientX,
      startY: touch.clientY,
      initialOffset: item.swipeOffset || 0,
      horizontal: false,
    }
    this.activityDidSwipe = false
  },

  handleActivityTouchMove (e) {
    const state = this.activityTouchState
    const touch = e.touches && e.touches[0]
    if (!state || !touch) return

    const deltaX = touch.clientX - state.startX
    const deltaY = touch.clientY - state.startY
    if (!state.horizontal && Math.abs(deltaX) <= Math.abs(deltaY)) return
    if (Math.abs(deltaX) < 4) return

    state.horizontal = true
    this.activityDidSwipe = true
    const offset = state.initialOffset + deltaX * 750 / windowWidth
    const swipeOffset = Math.max(-ACTIVITY_ACTION_WIDTH, Math.min(0, offset))
    this.setActivitySwipeOffset(state.index, swipeOffset, true)
  },

  handleActivityTouchEnd () {
    const state = this.activityTouchState
    this.activityTouchState = null
    if (!state || !state.horizontal) return

    const item = this.data.activityList[state.index]
    if (!item) return
    const swipeOffset = item.swipeOffset < -ACTIVITY_ACTION_WIDTH / 2
      ? -ACTIVITY_ACTION_WIDTH
      : 0
    this.setActivitySwipeOffset(state.index, swipeOffset)
  },

  setActivitySwipeOffset (index, swipeOffset, moving) {
    const activityList = this.data.activityList.map((item, itemIndex) => {
      if (itemIndex === index) {
        return Object.assign({}, item, { swipeOffset, swipeMoving: Boolean(moving) })
      }
      if (swipeOffset < 0 && item.swipeOffset) {
        return Object.assign({}, item, { swipeOffset: 0, swipeMoving: false })
      }
      return item
    })
    this.setData({ activityList })
  },

  closeActivityActions () {
    const activityList = this.data.activityList.map(item => {
      if (!item.swipeOffset) return item
      return Object.assign({}, item, { swipeOffset: 0, swipeMoving: false })
    })
    this.setData({ activityList })
  },

  handleCancelActivityFavorite (e) {
    const { index } = e.currentTarget.dataset
    const item = this.data.activityList[index]
    if (!item || this.data.activityFavoriteSubmitting) return

    this.setData({
      cancelFavoriteDialogShow: true,
      cancelFavoriteType: 'activity',
      cancelFavoriteActivityId: item.ID,
    })
  },

  closeCancelFavoriteDialog () {
    this.setData({
      cancelFavoriteDialogShow: false,
      cancelFavoriteType: '',
      cancelFavoriteShopId: 0,
      cancelFavoriteActivityId: 0,
    })
  },

  preventCancelFavoriteDialogTap () {
    return false
  },

  confirmCancelFavorite () {
    if (this.data.cancelFavoriteType === 'shop') {
      this.confirmCancelShopFavorite()
      return
    }
    this.confirmCancelActivityFavorite()
  },

  confirmCancelShopFavorite () {
    const shopId = this.data.cancelFavoriteShopId
    if (!shopId || this.data.shopFavoriteSubmitting) return

    this.setData({
      cancelFavoriteDialogShow: false,
      shopFavoriteSubmitting: shopId,
    })
    common.invokeAPI(`${api.ApiRootUrl_Home}shop/Favourite`, {
      RID: shopId,
      MID: getApp().globalData.mallId,
      Type: 3,
      IsCancel: true,
    }, {
      successCallback: res => {
        if (res && !res.e && res.d === false) {
          this.setData({
            list: [],
            pageIndex: 1,
            over: false,
            loading: false,
            noData: false,
          }, () => {
            this.getList()
          })
          wx.showToast({
            icon: 'success',
            duration: 1500,
            title: '已取消收藏',
          })
          return
        }
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res && res.e ? res.e : '操作失败',
        })
      },
      errorCallback: res => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res && (res.e || res.errMsg) ? (res.e || res.errMsg) : '操作失败',
        })
      },
      completeCallback: () => {
        this.setData({
          shopFavoriteSubmitting: 0,
          cancelFavoriteType: '',
          cancelFavoriteShopId: 0,
        })
      },
    })
  },

  confirmCancelActivityFavorite () {
    const activityId = this.data.cancelFavoriteActivityId
    if (!activityId || this.data.activityFavoriteSubmitting) return

    this.setData({
      cancelFavoriteDialogShow: false,
      activityFavoriteSubmitting: activityId,
    })
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}CancelFavorite`, {
      MallID: getApp().globalData.mallId,
      ActivityID: activityId,
    }, {
      successCallback: res => {
        if (res && res.m === 1) {
          const activityList = this.data.activityList.filter(activity => activity.ID !== activityId)
          const activityPageIndex = Math.max(1, this.data.activityPageIndex - 1)
          this.setData({
            activityList,
            activityPageIndex,
            activityOver: false,
            activityNoData: activityList.length === 0,
          }, () => {
            this.getActivityList()
          })
          wx.showToast({
            icon: 'success',
            duration: 1500,
            title: '已取消收藏',
          })
          return
        }
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res && res.e ? res.e : '操作失败',
        })
      },
      errorCallback: res => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res && (res.e || res.errMsg) ? (res.e || res.errMsg) : '操作失败',
        })
      },
      completeCallback: () => {
        this.setData({
          activityFavoriteSubmitting: 0,
          cancelFavoriteActivityId: 0,
        })
      },
    })
  },

  handleRefresh () {
    this.setData({
      list: [],
      pageIndex: 1,
      over: false,
      loading: false,
      noData: false,
    })
    this.getList()
  },

  handleLoadMore () {
    this.getList()
  },

  onShow () {
    if (this.data.activeTab === 'activity') {
      this.setData({
        activityList: [],
        activityPageIndex: 1,
        activityOver: false,
        activityLoading: false,
        activityNoData: false,
      })
      this.activityPullDownComponent = this.selectComponent('#activityPulldown')
      this.getActivityList()
      return
    }

    this.setData({
      list: [],
      pageIndex: 1,
      over: false,
      loading: false,
      noData: false,
    })
    this.pullDownComponent = this.selectComponent('#pulldown')
    this.getList()
  },
}))

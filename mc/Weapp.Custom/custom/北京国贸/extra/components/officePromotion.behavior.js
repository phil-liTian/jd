/**
 * @describe: 办公楼层活动和优惠的分类请求及跳转
 * @user: Holmes
 * @date: 2026/11/23
 */
import common from '../../utils/common.js'

const offerFallback = 'https://res.mallcoo.net/custom_mini/10763/images/coupon-default.png'

function getHuiPageRoot (domain, mallId) {
  return `${domain}a/hui/${mallId}/`
}

function normalizeItem (item, isActivity, pageRoot) {
  const { ID, Name, Version, HeadImage, PhotoSmall, Photo, StartTime, EndTime, Status } = item
  const detailPath = isActivity
    ? (Number(Version) === 2 ? 'activity/detailV2' : 'activity/detail')
    : 'promotion/detail'
  const photo = isActivity ? (HeadImage || Photo) : (PhotoSmall || Photo)
  const cover = photo
    ? common.formatImgUrl(photo, isActivity ? 686 : 200, isActivity ? 310 : 200, 1, 100, '_raw')
    : (isActivity ? '' : offerFallback)
  const date = StartTime && EndTime
    ? `${common.dateFormat(StartTime, 'yyyy.MM.dd')}-${common.dateFormat(EndTime, 'yyyy.MM.dd')}`
    : ''

  return {
    id: ID,
    title: Name || '',
    cover,
    date,
    status: Number(Status),
    url: `${pageRoot}${detailPath}?id=${encodeURIComponent(ID)}`,
  }
}

export function createOfficePromotionBehavior (type, pageSize) {
  const isActivity = type === 1
  const logTag = isActivity ? '[officeSocialActivity]' : '[officeOffer]'

  function getPromotionContext (configuredCategoryId) {
    const { ApiRootUrl_Hui: huiApiRoot, domain, mallId } = getApp().globalData
    const isTest = mallId === 10296
    const testCategoryId = isActivity ? 946 : 3015

    return {
      domain,
      mallId: isTest ? 10296 : 12767,
      categoryId: isTest ? testCategoryId : configuredCategoryId,
      huiApiRoot: huiApiRoot,
    }
  }

  function getListParams (context, pageIndex, subCategoryId) {
    const { mallId, categoryId } = context
    return {
      MallID: mallId,
      Type: type,
      CategoryID: categoryId,
      ...(subCategoryId ? { SubCategoryID: subCategoryId } : {}),
      pageIndex,
      pageSize,
      dataType: 0,
      orderField: 6,
      shopID: null,
      timeType: 0,
      isNeedSign: null,
    }
  }

  return Behavior({
    properties: {
      categoryId: { type: Number, value: 0 },
    },

    data: {
      items: [],
      categories: [],
      activeCategoryId: 0,
      offerListState: '',
    },

    lifetimes: {
      attached () {
        this.isPromotionAttached = true
        const { categoryId } = this.data
        console.log(logTag, '组件已挂载', { categoryId })
        this.loadPromotionItems()
      },
      detached () {
        this.isPromotionAttached = false
        this.promotionRequest = null
      },
    },

    observers: {
      categoryId () {
        this.loadPromotionItems()
      },
    },

    methods: {
      loadPromotionItems () {
        if (!this.isPromotionAttached) return

        const { categoryId: configuredCategoryId } = this.data
        const context = getPromotionContext(configuredCategoryId)
        const { categoryId, domain, huiApiRoot, mallId } = context
        const request = {}
        this.promotionRequest = request
        if (isActivity) {
          this.setData({ items: [] })
        } else {
          this.setData({ items: [], categories: [], activeCategoryId: 0, offerListState: '' })
        }
        if (categoryId <= 0) {
          console.warn(logTag, '未配置有效分类，跳过请求', { mallId, categoryId })
          return
        }

        if (!isActivity) {
          this.loadOfferCategories(context, request)
          return
        }

        const endpoint = 'Promotion/GetList'
        const pageRoot = getHuiPageRoot(domain, mallId)
        const requestInfo = { endpoint, mallId, categoryId, type, pageSize, hasApiRoot: Boolean(huiApiRoot) }
        console.log(logTag, '发起列表请求', requestInfo)

        common.invokeAPI(huiApiRoot + endpoint, getListParams(context, 1), {
          successCallback: ({ d, m }) => {
            if (this.promotionRequest !== request) return

            const list = d && d.PromotionModelList
            if (!Array.isArray(list)) {
              console.warn(logTag, '响应缺少有效的 PromotionModelList', {
                ...requestInfo,
                resultCode: m,
                hasData: Boolean(d),
                dataKeys: d && typeof d === 'object' && !Array.isArray(d) ? Object.keys(d).slice(0, 10) : [],
              })
              return
            }

            const nextItems = list.filter(item => item && item.ID).slice(0, pageSize).map(item => normalizeItem(item, true, pageRoot))
            console.log(logTag, '列表处理完成', { ...requestInfo, receivedCount: list.length, itemCount: nextItems.length })
            this.setData({ items: nextItems })
          },
          errorCallback: (error) => {
            if (this.promotionRequest !== request) return
            console.warn(logTag, '列表请求失败', {
              ...requestInfo,
              resultCode: error?.m,
              statusCode: error?.statusCode,
            })
          },
        })
      },

      loadOfferCategories (context, request) {
        const { categoryId, huiApiRoot, mallId } = context
        common.invokeAPI(`${huiApiRoot}Promotion/GetActivityCategoryList`, {
          MallID: mallId,
          CategoryID: categoryId,
          CategoryType: type,
        }, {
          successCallback: ({ d }) => {
            if (this.promotionRequest !== request) return

            const list = d?.CategoryList
            const categories = (Array.isArray(list) ? list : [])
              .filter(item => item && Number(item.CategoryID) > 0)
              .map(({ CategoryID, CategoryName }) => ({ id: Number(CategoryID), name: CategoryName }))
            if (!categories.length) return

            this.setData({ categories })
            this.selectOfferCategory(categories[0].id, context)
          },
          errorCallback: (error) => {
            if (this.promotionRequest !== request) return
            console.warn(logTag, '分类请求失败', { mallId, categoryId, resultCode: error?.m })
          },
        })
      },

      onCategoryTap (e) {
        const { id } = e.currentTarget.dataset
        const { activeCategoryId, categories, categoryId, offerListState } = this.data
        if (!categories.some(category => category.id === id)) return
        if (id === activeCategoryId && offerListState !== 'error') return

        this.selectOfferCategory(id, getPromotionContext(categoryId))
      },

      selectOfferCategory (subCategoryId, context) {
        const request = { subCategoryId, items: [], seenIds: new Set() }
        this.promotionRequest = request
        this.setData({ activeCategoryId: subCategoryId, items: [], offerListState: 'loading' })
        this.loadOfferPage(context, request, 1)
      },

      loadOfferPage (context, request, pageIndex) {
        const { domain, huiApiRoot, mallId, categoryId } = context
        const { subCategoryId, items, seenIds } = request
        const pageRoot = getHuiPageRoot(domain, mallId)
        common.invokeAPI(`${huiApiRoot}Promotion/GetList?_type=3`, getListParams(context, pageIndex, subCategoryId), {
          successCallback: ({ d }) => {
            if (this.promotionRequest !== request) return

            const list = d?.PromotionModelList || []
            for (const item of list) {
              if (!item?.ID || seenIds.has(String(item.ID))) continue
              seenIds.add(String(item.ID))
              items.push(normalizeItem(item, false, pageRoot))
            }

            if (list.length >= pageSize) {
              this.loadOfferPage(context, request, pageIndex + 1)
              return
            }
            this.setData({ items, offerListState: items.length ? '' : 'empty' })
          },
          errorCallback: (error) => {
            if (this.promotionRequest !== request) return
            console.warn(logTag, '列表请求失败', { mallId, categoryId, subCategoryId, pageIndex, resultCode: error?.m })
            this.setData({ items, offerListState: 'error' })
          },
        })
      },

      onItemTap (e) {
        const { index } = e.currentTarget.dataset
        const { items } = this.data
        const item = items[index]
        if (item) common.goRoutePage(item.url)
      },

      onMoreTap () {
        const { categoryId: configuredCategoryId } = this.data
        const { categoryId, domain, mallId } = getPromotionContext(configuredCategoryId)
        if (categoryId <= 0) return

        const pageRoot = getHuiPageRoot(domain, mallId)
        const showCateOnlyParam = isActivity ? '&showCateOnly=1' : ''
        common.goRoutePage(`${pageRoot}promotion/list?t=${type}&cateID=${categoryId}&subCateID=-1${showCateOnlyParam}`)
      },
    },
  })
}

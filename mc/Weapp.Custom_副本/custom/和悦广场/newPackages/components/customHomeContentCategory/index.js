import commonBehavior from '../../../extra/components/commonBehavior'
import common from '../../../utils/common'
import { getActivityCategoryList, getActivityList } from '../../../extra/apis/activity'
import { getTuanCategoryList } from '../../../extra/apis/tuan'
import {getCouponCenterTags} from '../../../extra/apis/couponCenter'
import {getSpikeActivityList} from '../../../extra/apis/ecSpike'
import { getAllArticle, getRecommendArticle, getFollowArticle, getPlaceholderPicture, getChannel } from '../../../extra/apis/sns'
import getCouponList from '../../../extra/behaviors/getCouponList'
import getEcSpikeList from '../../../extra/behaviors/getEcSpikeList'
function setUrl () {
  const { domain, mallId } = getApp().globalData
  return {
    goodsDetailUrl: `${domain}a/shopping/${mallId}/product/detail?id=`,
    activityDetailUrl: `${domain}a/hui/${mallId}/activity/detailV2?id=`,
    couponDetailUrl: `${domain}a/hui/${mallId}/promotion/detail?id=`,
    tuanDetailUrl: `${domain}a/tuan/${mallId}/tuan/detail?id=`,
  }
}
Component({
  behaviors: [commonBehavior,getCouponList,getEcSpikeList],
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      value: false,
      observer () {
        this.primaryCategoryChange({
          currentTarget: {
            dataset: { index: 0 },
          },
        })
      },
    },
    isCategoryContainerSticky: {
      type: Boolean,
      value: false,
    },
    showSubMenu: {
      type: Boolean,
      value: false,

    },
  },
  data: {
    primaryCategoryList: [
      { label: '热帖', key: 'article' },
      { label: '活动', key: 'activity' },
      { label: '领券', key: 'coupon' },
      { label: '秒杀', key: 'ms' },
      { label: '团购', key: 'group' },
    ],
    statusBarHeight: getApp().globalData.statusBarHeight,
    subCategoryList: [],
    showAllSubCategory: false,
    primaryCategorySelected: '',
    subCategorySelected: 1,
    isLoadedAll: false,
    isLoadedLastAll: false,
    pageSize: 10,
    pageIndex: 1,
    lastPageIndex: 0,
    articleList: [{Pictures: [''],Title: ''},{Pictures: ['']},{Pictures: ['']},{Pictures: ['']},{Pictures: ['']},{Pictures: ['']}],
    activityList: [],
    activityLastList: [],
    groupList: [],
    ...setUrl(),
    getDataProcess: false,
    showSubCategoryMore: false,
    isSubCategory: true, // 是否显示二级导航
    startY: 0,
    endY: 0,
  },
  ready () {
    this.getPlaceholderPicture()
    this.setData({
      isSubCategory: true,
    })
  },
  methods: {
    toSnsSearch () {
      const { domain, mallId } = getApp().globalData
      common.goRoutePage(`${domain}a/custom/${mallId}/sns/search`)
    },
    removeItem (id) {
      const {articleList} = this.data
      const index = articleList.findIndex(n => n.Id === id)
      articleList.splice(index, 1)
      this.setData({
        articleList,
      })

    },
    updateList (data) {
      const index = this.data.articleList.findIndex(n => n.Id === data.Id)
      if (index === -1) {
        return
      }
      this.setData({
        [`articleList[${index}].hasCollection`]: data.hasCollection,
        [`articleList[${index}].hasLike`]: data.hasLike,
        [`articleList[${index}].LikeCount`]: data.LikeCount,
        [`articleList[${index}].CollectionCount`]: data.CollectionCount,
        [`articleList[${index}].CommentCount`]: data.CommentCount,
      })
    },
    addShareCount (id) {
      const { articleList } = this.data
      const fundIndex = articleList.findIndex(n => n.Id === id)
      if (fundIndex !== -1) {
        this.setData({
          [`articleList[${fundIndex}].ShareCount`]: articleList[fundIndex]?.ShareCount + 1,
        })
      }
    },
    getPlaceholderPicture () {
      getPlaceholderPicture().then(res => {
        if (!res.d.data) {
          return
        }
        this.setData({
          bgImages: res.d.data,
        })
      })
    },
    /* 一级分类点击 */
    primaryCategoryChange (e) {
      const { index } = e.currentTarget.dataset
      const { primaryCategoryList, primaryCategorySelected } = this.data
      if (index === primaryCategorySelected) {
        return
      }
      this.setData({
        isLoadedAll: false,
        isLoadedLastAll: false,
        // primaryCategorySelected: index,
        subCategorySelected: '',
        // isSubCategory: true,
      })
      this.data.subCategorySelected = ''
      this.data.primaryCategorySelected = index

      const key = primaryCategoryList[index]?.key
      this.resetCouponModal()
      this.data.pageIndex = 1
      this.data.lastPageIndex = 0
      if (key === 'article') {
        this.setData({
          primaryCategorySelected: index,
        })
        this.data.subCategorySelected = 1
        this.getArticleCategory(true)
      }
      if (key === 'activity') {
        this.getActivityCategory(true)
      }
      if ( key === 'coupon') {
        this.getCouponCategory(true)
      }
      if (key === 'group') {
        this.getGroupCategory(true)
      }
      if (key === 'ms') {
        this.getEcSpikeCategory(true)
      }
      this.triggerEvent('gotoTop')
    },
    /* 二级分类点击 */
    subCategoryChange (e) {
      const { index } = e.currentTarget.dataset
      const { subCategorySelected } = this.data
      if (index === subCategorySelected) {
        return
      }
      this.setData({
        isLoadedAll: false,
        isLoadedLastAll: false,
      })
      this.data.subCategorySelected = index
      this.setData({
        subCategorySelected: index,
      })
      this.data.pageIndex = 1
      this.data.lastPageIndex = 0
      this.getList(true)
      this.triggerEvent('gotoTop')
    },
    gotoRecommend () {
      this.subCategoryChange({
        currentTarget: {
          dataset: {
            index: 1,
          },
        },
      })
    },
    getList (clearList) {
      this.setData({
        getDataProcess: true,
      })
      if (clearList) {
        this.data.pageIndex = 1
      }
      const { primaryCategorySelected: index, primaryCategoryList } = this.data
      const key = primaryCategoryList[index]?.key
      if (key === 'activity') {
        this.getActivityList(clearList)
      } else if (key === 'group') {
        this.getGroupCategory(clearList, false)
      } else if (key === 'article') {
        this.getArticleList(clearList)
      }else if(key === 'ms') {
        this.getEcSpikeList(clearList)
      }else if(key === 'coupon') {
        this.getCouponList(clearList)
      }
    },
    getLogo (item) {
      const {cvrType,verification,mallLogo, joinShopList} = item
      let defaultLogoName = cvrType === 5 ? 'logo2' : 'logo'
      let defImg = `${getApp().globalData.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`
      if (cvrType !== 5) {
        if (verification === 2 || (verification === 3 && (!joinShopList|| joinShopList.length > 1))) {
         return mallLogo || defImg
        } else {
          return joinShopList?.length > 0 && joinShopList[0].logo || defImg
        }
      }
      return defaultLogoName
    },

    async getArticleList (clearList) {
      const { pageIndex, pageSize, articleList: list, subCategorySelected, subCategoryList } = this.data
      let recommendList = []
      if (pageIndex === 1 && subCategorySelected) {
        this.data.recommendList = []
        try {
          const res = await getRecommendArticle({
            ChannelId: subCategoryList[subCategorySelected]?.Id,
          })
          this.setGetDataProcess(false)
          recommendList =
            res.d.data?.map(n => ({
              ...n,
              Background: n.CircleBackground,
            })) || []
          this.data.recommendList = recommendList
        } catch (error) {
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', error)
        }
      }
      
      const api = !subCategorySelected ? getFollowArticle : getAllArticle
      api({
        ChannelId: subCategoryList[subCategorySelected]?.Id,
        pageIndex,
        pageSize,
        IgnoreIds: this.data.recommendList?.map(n => n.Id) || [],
      })
        .then(res => {
          if (res?.d?.bizCode) {
            const current = clearList ? recommendList : list
            const addList =
              res.d.data?.data?.map(n => ({
                ...n,
                Background: /sp_mall/.test(n.Pictures?.[0]) ? n.Pictures?.[0] : `sp_mall/${n.Pictures?.[0]}`,
              })) || []
            this.setData({
              isLoadedAll: addList?.length < pageSize,
              articleList: current.concat(addList || []),
            })
          }
          this.setGetDataProcess(false)
          this.setData({
            primaryCategorySelected: this.data.primaryCategorySelected,
          })
          wx.stopPullDownRefresh()
        })
        .catch(() => {
          wx.stopPullDownRefresh()
          this.setGetDataProcess(false)
        })
    },
    getArticleCategory () {
      getChannel({
        pageIndex: 1,
        pageSize: 100,
      }).then(res => {
        if (!res.d.bizCode) {
          return
        }
        this.setData(
          {
            subCategorySelected: 1,
            subCategoryList: [
              {
                Name: '关注',
                key: 'follow',
              },
              {
                Name: '推荐',
                key: 'recommend',
              },
            ].concat(res.d.data),
          },
          () => {
            this.calcSubCategoryHeight()
          }
        )
      })
      this.getList(true)
    },
    calcSubCategoryHeight () {
      this.createSelectorQuery()
        .select('.sub-list-inner-calc')
        ?.boundingClientRect()
        .exec(res => {
          if (!res[0]) {
            return
          }
          const { height } = res[0]
          this.setData({
            showSubCategoryMore: height > 50,
          })
        })
    },
    /* 团购分类 */
    async getGroupCategory (clearList, setCategory = true) {
      const { subCategorySelected: index, subCategoryList, pageSize, pageIndex, groupList } = this.data
      const res = await getTuanCategoryList({
        Count: pageSize,
        CategoryId: subCategoryList[index]?.Id,
        PageIndex: pageIndex - 1,
        QueryCategory: setCategory,
        QueryListType: false,
      })
      this.setGetDataProcess(false)
      if (res.d) {
        const { Categories, Tuans } = res.d || {}
        const resList = Tuans?.map(n => ({
          ...n,
          Price: Number(n?.Price)?.toFixed(2),
        }))
        const list = clearList ? [].concat(resList) : groupList.concat(resList)

        if (setCategory) {
          this.setData(
            {
              subCategoryList: Categories,
              isLoadedAll: resList?.length < pageSize,
            },
            this.calcSubCategoryHeight
          )
        }
        this.setData({
          groupList: list,
          primaryCategorySelected: this.data.primaryCategorySelected,
        })
      }
    },
    /* 领券分类列表 */
    getCouponCategory (clearList) {
      getCouponCenterTags().then(res => {
        if (res.d.bizCode) {
          this.setData(
            {
              subCategoryList: res.d?.data?.tagList?.map(n => ({
                label: n.name,
                id: n.id,
              })) || [],
            },
            this.calcSubCategoryHeight
          )
          this.data.couponList = []
          this.getList(clearList)
        }
      })
    },
    /* 获取电商秒杀分类 */
    getEcSpikeCategory (clearList) {
      getSpikeActivityList({
        Classify: 1,
      }).then(res => {
        if (res.d) {
          this.setData(
            {
              subCategoryList: res.d?.concat({
                Name: '店铺',
                Id: 'shop',
              }),
            },
            this.calcSubCategoryHeight
          )
          this.data.activityList = []
          this.getList(clearList)
        }
      })

    },
    /* 活动分类 */
    async getActivityCategory () {
      const { primaryCategorySelected } = this.data
      const res = await getActivityCategoryList({ Type: `${primaryCategorySelected}` })
      if (res.d) {
        const { FirstCategoryList } = res.d || {}
        this.setData(
          {
            subCategoryList: FirstCategoryList,
          },
          this.calcSubCategoryHeight
        )
        this.data.activityList = []
        this.getList(true)
      }
    },
    /* 获取活动列表 */
    getActivityList (clearList) {
      const {
        primaryCategorySelected,
        subCategorySelected: index,
        subCategoryList,
        pageSize,
        pageIndex,
        activityList,
        lastPageIndex,
        isLoadedAll,
        activityLastList,
      } = this.data
      getActivityList({
        Type: `${primaryCategorySelected}`,
        dataType: !isLoadedAll ? 0 : 1,
        orderField: 1,
        pageIndex: !isLoadedAll ? pageIndex : lastPageIndex,
        pageSize: pageSize,
        CategoryID: subCategoryList[index]?.ID || '-1',
      })
        .then(res => {

          if (res.d) {
            const resList =
              res.d?.PromotionModelList?.map(n => ({
                ...n,
                EndTimeDate: common.dateFormat(n.EndTime, 'yyyy.MM.dd'),
                StartTimeDate: common.dateFormat(n.StartTime, 'yyyy.MM.dd'),
              })) || []

            if (!isLoadedAll) {
              const list = clearList ? [].concat(resList) : activityList.concat(resList)
              this.setData({
                primaryCategorySelected: this.data.primaryCategorySelected,
                activityList: list,
                isLoadedAll: resList?.length < pageSize,
                activityLastList: [],
              })
              if (list.length < pageSize) {
                this.getActivityList(false)
              }
            } else {
              this.setData({
                primaryCategorySelected: this.data.primaryCategorySelected,
                activityLastList: activityLastList.concat(resList),
                isLoadedLastAll: resList?.length < pageSize,
              })
            }
          }
          this.setGetDataProcess(false)
          wx.stopPullDownRefresh()
        })
        .catch(() => {
          this.setGetDataProcess()
          this.setData({
            primaryCategorySelected: this.data.primaryCategorySelected,
          })
          wx.stopPullDownRefresh()
        })
    },
    setGetDataProcess () {
      clearTimeout(this.data.timerProcess)
      this.data.timerProcess = setTimeout(() => {
        this.setData({
          getDataProcess: false,
        })
      }, 300)
    },
    showMoreCategory () {
      this.setData({
        showAllSubCategory: !this.data.showAllSubCategory,
      })
    },
    closeMoreCategory () {
      this.setData({
        showAllSubCategory: false,
      })
    },
    reachBottom () {
      /* 下拉加载更多 */
      const { isLoadedAll, isLoadedLastAll, primaryCategorySelected: index } = this.data
      if (!isLoadedAll || (!isLoadedLastAll && [1, 2].includes(index))) {
        if (!isLoadedAll) {
          this.data.pageIndex += 1
        } else {
          this.data.lastPageIndex += 1
        }
        this.getList()
      }
    },

  },
})

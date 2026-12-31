import { dealWidthImage,dealWidthVideoSrc} from '../../../extra/extraUtils/extraUtils'
import commonBehavior from '../../../extra/components/commonBehavior'
import pageBehavior from '../../../extra/behaviors/pageBehaviors'
import { getShopAboutContent, getShopDetailProductList, getShopDetail } from '../../../extra/apis/shop'
import { getCircle, getAllArticle, updateArticleStatus, getAlbumsPage, joinCircle, shareArticle, getPlaceholderPicture } from '../../../extra/apis/sns'
import common from '../../../utils/common'
import getCouponList from '../../../extra/behaviors/getCouponList'
import getEcSpikeList from '../../../extra/behaviors/getEcSpikeList'
import getActivityList from '../../../extra/behaviors/getActivityList'
import {getSpikeActivityList} from '../../../extra/apis/ecSpike'
const master = require('../../../utils/app/master.js')

function setUrl () {
  const { domain, mallId } = getApp().globalData
  return {
    activityDetailUrl: `${domain}a/hui/${mallId}/activity/detailV2?id=`,
    discountDetailUrl: `${domain}a/hui/${mallId}/promotion/detail?id=`,
    tuanDetailUrl: `${domain}a/tuan/${mallId}/tuan/detail?id=`,
    goodsDetailUrl: `${domain}a/shopping/${mallId}/product/detail?id=`,
    userUrl: `${domain}a/custom/${mallId}/sns/user?userId=`,
    createCircle: `${domain}a/custom/${mallId}/sns/createCircle?id=`,
    publishArticle: `${domain}a/custom/${mallId}/sns/publishArticle?id=`,
  }
}

Page(
  master.build({
    behaviors: [commonBehavior, pageBehavior,getEcSpikeList,getCouponList,getActivityList],
    data: {
      ...setUrl(),
      showToolPanel: false,
      showConfirm: false,
      modalType: 'cancelRead',
      modal: {
        title: '是否取消关注', // 是否跳过关注
        cancelText: '是',
        confirmText: '否', // 继续查看
      },
      isShowPhoneModal: false,
      detail: {
        circleMain: true,
      },
      pageIndex: 1,
      pageSize: 10,
      typeIndex: 0,
      typeList: [
        { label: '帖子', key: 'article' },
        { label: '活动', isShopShow: true, key: 'activity' },
        { label: '相册', key: 'photo' },
        // { label: '好物', isShopShow: true, key: 'goods' },
        // { label: '团购', isShopShow: true, key: 'group' },
        // { label: '优惠', isShopShow: true, key: 'discount' },
        {label: '领券', isShopShow: true, key: 'coupon'},
        { label: '秒杀', isShopShow: true, key: 'ms'},
      ],
      productList: [],
      activityList: [],
      isFriendCircle: false,
    },

    openQwModal () {
      this.setData({
        showQwModal: true,
      })
    },
    closeQwModal () {
      this.setData({
        showQwModal: false,
      })
    },
    updateList (data) {
      const index = this.data.list.findIndex(n => n.Id === data.Id)
      if (index === -1) {
        return
      }
      const item = this.data.list[index]

      this.setData({
        [`list[${index}]`]: {
          ...item,
          ...(data || {}),

        },
      })
    },
    closePanel () {
      this.setData({
        showToolPanel: false,
      })
    },
    showToolPanelHandler (e) {
      const { item, index } = e.currentTarget.dataset
      this.setData({
        currentItem: item,
        currentIndex: index,
        showToolPanel: true,
      })
    },
    editContent () {
      const { currentItem, publishArticle } = this.data
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: `${publishArticle}${currentItem.Id}`,
          },
        },
      })
      this.setData({
        showToolPanel: false,
      })
    },
    cancelToTop () {
      const { currentItem: item, currentIndex: index } = this.data
      updateArticleStatus({
        Type: 0,
        ArticleId: item.Id,
      }).then(res => {
        if (res.d.bizCode) {
          this.setData({
            showToolPanel: false,
            [`list[${index}].Status`]: 1,
          })
        }
      })
    },
    readItem (e, confirm) {
      const {
        detail: { Id, HasJoin },
      } = this.data
      if (HasJoin && !confirm) {
        this.setData({
          showConfirm: true,
          modalType: 'cancelRead',
          modal: {
            title: '是否取消关注', // 是否跳过关注
            cancelText: '否',
            confirmText: '是', // 继续查看
          },
        })
        return
      }

      joinCircle({ Type: HasJoin ? 2 : 1, CircleId: Id }).then(res => {
        if (res.d?.bizCode) {
          wx.hideLoading()
          setTimeout(() => {
            common.showToast(!HasJoin ? '关注成功' : '取消成功')
          }, 200)
          this.setData({
            ['detail.HasJoin']: !HasJoin,
          })
        }
      })
    },
    confirmHandler () {
      const { modalType } = this.data
      if (modalType === 'cancelRead') {
        this.readItem(null, true)
      }
      if (modalType === 'removeArticle') {
        this.removeArticleSubmit()
      }
    },
    cancelHandler () {
      this.setData({
        showConfirm: false,
      })
    },
    /*  置顶 */
    refreshData (e) {
      const { index } = e.currentTarget.dataset
      const { list } = this.data
      const item = list.splice(index, 1)
      list.forEach(n => {
        if (n.Status === 2) {
          n.Status = 1
        }
      })
      list.unshift({
        ...item[0],
        Status: 2,
      })
      this.setData({
        list,
      })
      wx.pageScrollTo({
        scrollTop: 0,
      })
    },
    /* 获取塘详情 */
    getCircle () {
      getCircle({ Id: this.options.id }).then(res => {
        if (res?.d?.data) {
          const data = res.d.data || {}
          const { Background } = data
          this.setData({
            detail: {
              ...data,
              Background: /sp_mall/.test(Background) ? Background : `sp_mall/${Background}`,
            },
          })
          this.data.pageIndex = 1
          this.getList(true)
          if (!data.ShopId) {
            const { typeList } = this.data
            this.setData({
              typeList: [typeList[0], typeList[2]],
            })
          } else {
            this.getShopDetail()
            this.getShopAboutContent()
          }
        }
      })
    },
    removeArticle () {
      this.setData({
        showConfirm: true,
        modalType: 'removeArticle',
        modal: {
          title: '是否删除该帖子', // 是否跳过关注
          cancelText: '否',
          confirmText: '是', // 继续查看
        },
      })
      const { currentItem: item, currentIndex: index } = this.data
      this.data.removeArticleInfo = {
        item,
        index,
      }
      this.setData({
        showToolPanel: false,
      })
    },
    removeArticleSubmit () {
      const { item, index } = this.data.removeArticleInfo
      updateArticleStatus({
        Type: 2,
        ArticleId: item.Id,
      }).then(res => {
        if (res.d.bizCode) {
          common.showToast('删除成功')
          this.data.list.splice(index, 1)
          this.setData({
            list: this.data.list,
          })
        }
      })
    },
    removePhoto (e) {
      const { detail } = e
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', detail)
    },
    getList (clearList) {
      const { typeIndex: index, typeList, detail: { ShopId } } = this.data
      if (typeList[index].key === 'goods') {
        this.getShopDetailProductList(clearList)
      }
      if (typeList[index].key === 'article') {
        this.getArticleList(clearList)
      }
      if (typeList[index].key === 'photo') {
        this.getAlbumsPage(clearList)
      }
      if (typeList[index].key === 'ms') {
        this.getEcSpikeList(clearList, ShopId)
      }
      if (typeList[index].key === 'coupon') {
        this.getCouponList(clearList,ShopId)
      }
      if (typeList[index].key === 'activity') {
        this.getActivityList(clearList,ShopId)
      }
    },
    setGetDataProcess () {
      clearTimeout(this.data.timerProcess)
      this.data.timerProcess = setTimeout(() => {
        this.setData({
          getDataProcess: false,
        })
      }, 300)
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
    },
    showMoreCategory () {
      this.setData({
        showAllSubCategory: !this.data.showAllSubCategory,
      })
    },
    /* 获取电商秒杀分类 */
    getEcSpikeCategory () {
      const {detail: { ShopId } } = this.data
      getSpikeActivityList({
        Classify: 2,
        ShopId,
      }).then(res => {
        if (res.d) {
          this.setData(
            {
              subCategoryList: res.d,
            },
            this.calcSubCategoryHeight
          )
        }
      })

    },
    typeIndexChange (e) {
      this.data.pageIndex = 1
      this.data.isLoadedAll = false
      const {typeList} = this.data
      const {detail: index} = e
      const key = typeList[index]?.key
      this.setData({
        typeIndex: index,
        list: [],
      })
      this.setData({
        subCategoryList: [],
        subCategorySelected: '',
      })
      this.resetCouponModal()
      if (key === 'ms') {
        this.getEcSpikeCategory(true)
      }
      this.getList(true)

    },
    getAlbumsPage (clearList) {
      const { pageIndex, pageSize, list } = this.data
      if(clearList) {
        this.data.list = []
      }
      getAlbumsPage({
        CircleId: this.options.id,
        pageIndex,
        pageSize,
      }).then(res => {
        wx.stopPullDownRefresh()
        if (res?.d?.data) {
          const imgReg = /(\.png|\.jpg|\.jpeg)$/
          const current = clearList ? [] : list
          const addList = res.d.data?.data || []
          addList.forEach(n => {
            const { Content, ArticleTime } = n
            n.type = !imgReg.test(Content) ? 'video' : 'image'
            if (n.type === 'video') {
              n.Content = dealWidthVideoSrc(Content)
            } else {
              n.Content = /sp_mall/.test(Content) ? Content : `sp_mall/${Content}`
            }
            const nMonth = common.dateFormat(ArticleTime || new Date(), 'yyyy/MM')
            const listItem = current.find(m => {
              return nMonth === m.month
            })
            if (listItem) {
              listItem.child.push(n)
            } else {
              current.push({
                month: nMonth,
                monthStr: common.dateFormat(ArticleTime || new Date(), 'MM'),
                child: [n],
              })
            }
          })
          this.setData({
            isLoadedAll: addList?.length < pageSize,
            list: current,
          })
        }
      }).catch(() => {
        wx.stopPullDownRefresh()
      })
    },
    getArticleList (clearList) {
      const { pageIndex, pageSize, list } = this.data
      getAllArticle({
        CircleId: this.options.id,
        pageIndex,
        pageSize,
      }).then(res => {
        wx.stopPullDownRefresh()
        if (res?.d?.data) {
          const current = clearList ? [] : list
          const addList =
            res.d.data?.data?.map(n => ({
              ...n,
              Background: /sp_mall/.test(n.Pictures?.[0]) ? n.Pictures?.[0] : `sp_mall/${n.Pictures?.[0]}`,
            })) || []
          this.setData({
            isLoadedAll: addList?.length < pageSize,
            list: current.concat(addList),
          })
        }
      }).catch(() => {
        wx.stopPullDownRefresh()
      })
    },
    getShopDetailProductList (clearList) {
      const {
        pageIndex,
        pageSize,
        productList,
        detail: { ShopId },
      } = this.data
      getShopDetailProductList({
        _sid: ShopId,
        typeId: 1,
        pi: pageIndex,
        ps: pageSize,
        categoryId: null,
      }).then(res => {
        const list = clearList ? [] : productList
        wx.stopPullDownRefresh()
        if (res.d) {
          const { ProducList } = res.d
          this.setData({
            productList: list.concat(
              ProducList?.map(n => ({
                ...n,
                photo: n.PhotoDefault?.replace(/\/\/i1(-t)?.mallcoo.cn\/(mc|sp_mall)/, '$2'),
              })) || []
            ),
            isLoadedAll: ProducList?.length < pageSize,
          })
        }
      }).catch(() => {
        wx.stopPullDownRefresh()
      })
    },
    getShopDetail () {
      const { ShopId } = this.data.detail
      getShopDetail({
        ID: ShopId,
      }).then(res => {
        if (res.d) {
          const { TelphoneList } = res.d
          this.setData({
            shopDetail: {
              ...res.d,
              TelphoneString: TelphoneList.map(n => n.Phone)
                ?.filter(n => n)
                ?.join(''),
            },
          })
        }
      })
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
    onLoad () {
      const { scene } = wx.getLaunchOptionsSync()
      if (scene === 1154) {
        this.setData({
          isFriendCircle: true,
        })
      }
      this.getPlaceholderPicture()
      this.getCircle()
    },
    getShopAboutContent () {
      getShopAboutContent({
        ID: this.data.detail.ShopId,
      }).then(res => {
        if (res.d) {
          const { GModelList, PModelList, AModelList } = res.d
          this.setData({
            activityList: AModelList?.map(n => ({
              ...n,
              startTime: common.dateFormat(n.EndTime, 'yyyy.MM.dd'),
              endTime: common.dateFormat(n.EndTime, 'yyyy.MM.dd'),
            })) || [],
            discountList:
              PModelList?.map(n => ({
                ...n,
                EndTimeDate: common.dateFormat(n.EndTime, 'yyyy.MM.dd'),
                StartTimeDate: common.dateFormat(n.StartTime, 'yyyy.MM.dd'),
              })) || [],
            groupList:
              GModelList?.map(n => ({
                ...n,
                Id: n.ID,
              })) || [],
          })
        }
      })
    },
    openPhoneModal () {
      this.setData({
        isShowPhoneModal: true,
      })
    },
    closePhoneModal () {
      this.setData({
        isShowPhoneModal: false,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {
      this.data.shareObjItem = {}
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh () {
      this.data.pageIndex = 1
      this.getList(true)
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      if (!this.data.isLoadedAll) {
        this.data.pageIndex += 1
        this.getList()
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      const { shareObjItem, detail } = this.data
      if (shareObjItem?.Id) {
        shareArticle({ ArticleId: shareObjItem.Id })
        this.addShareCount(shareObjItem.Id)
      }
      return {
        title: shareObjItem?.Title || detail.Name,
        imageUrl: shareObjItem?.Pictures && shareObjItem?.Pictures[0] ? dealWidthImage(shareObjItem?.Pictures[0]) : dealWidthImage(detail.Background),
        path: shareObjItem.path ? common.getShareUrl(shareObjItem.path) : common.getShareUrl(decodeURIComponent(this.options.pageUrl)),
      }
    },
    onShareTimeline: function () {
      const { shareObjItem, detail } = this.data
      if (shareObjItem?.Id) {
        shareArticle({ ArticleId: shareObjItem.Id })
        this.addShareCount(shareObjItem.Id)
      }
      return {
        title: shareObjItem?.Title || detail.Name,
        imageUrl: shareObjItem?.Pictures && shareObjItem?.Pictures[0] ? dealWidthImage(shareObjItem?.Pictures[0]) : dealWidthImage(detail.Background),
        path: shareObjItem.path ? common.getShareUrl(shareObjItem.path) : common.getShareUrl(decodeURIComponent(this.options.pageUrl)),
      }
    },
    addShareCount (id) {
      const { list } = this.data
      const fundIndex = list.findIndex(n => n.Id === id)
      if (fundIndex !== -1) {
        this.setData({
          [`list[${fundIndex}].ShareCount`]: list[fundIndex]?.ShareCount + 1,
        })
      }
    },
    setShare (item) {
      this.data.shareObjItem = item
    },
  })
)

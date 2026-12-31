import { getForMemberCard } from '../../../extra/apis/user'
import pageBehavior from '../../../extra/behaviors/pageBehaviors'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
import commonBehavior from '../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getAllArticle, getPublishArticle, getAlbums, getAlbumsPage, updateArticleStatus } from '../../../extra/apis/sns'
import { setUrl } from '../components/config'
import { dealWidthVideoSrc } from '../../../extra/extraUtils/extraUtils'
const tabList = [
  {
    label: '帖子',
    key: 'article',
  },
  {
    label: '相册',
    key: 'photo',
  },
  {
    label: '档案',
    key: 'info',
  },
]
Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors, pageBehavior],
    data: {
      containerStyle:
        // eslint-disable-next-line max-len
        'line-height: 32rpx;text-overflow: ellipsis;overflow: hidden;display: -webkit-box;-webkit-line-clamp: 3;-webkit-box-orient: vertical;text-align: justify;word-break: break-all;',
      showToolPanel: false,
      tabIndex: 0,
      isSelf: true,
      tabList: [],
      url: {
        ...setUrl(),
      },
      showConfirm: false,
      modalType: 'cancelRead',
      modal: {
        title: '是否取消订阅', // 是否跳过订阅
        cancelText: '是',
        confirmText: '否', // 继续查看
      },
      isShowPhoneModal: false,
      isFriendCircle: false,
      typeTabs: [{
        label: '按发布时间排序',
        key: 1,
      }, {
        label: '按浏览量排序',
        key: 2,
      }],
      sortType: 1,
    },
    onLoad (options) {
      const { userId, type } = options
      const { scene } = wx.getLaunchOptionsSync()
      const isSelf = !userId || String(common.getUid()) === String(userId)
      this.setData({
        isSelf,
        tabList,
        userId,
        isMyInfo: type === 'my',
        scene,
      })
      this.getList(true)
      if (isSelf && scene !== 1154) {
        this.getForMemberCard()
      }
      if (scene === 1154) {
        this.setData({
          isFriendCircle: true,
        })
      }
    },
    getForMemberCard () {
      const { type, isSelf } = this.properties
      if (type !== 'userCenter' && isSelf) {
        getForMemberCard().then(res => {
          if (res.d) {
            this.setData({
              infoList:
                res.d?.RequiredFieldsList?.map(n => {
                  if (n?.OptionsRelationsCModel?.length) {
                    n.Value = n.OptionsRelationsCModel?.findIndex(m => +m.ID === +n.Value)
                  }
                  return n
                }) || [],
            })
          }
        })
      }
    },
    getUser (e) {
      this.setData({
        userInfo: e.detail,
      })
    },
    changeTab (e) {
      this.setData({
        tabIndex: e.detail,
      })
      this.data.pageIndex = 1
      this.getList(true)
    },
    async getArticleApiRes (params) {
      const { isSelf, sortType } = this.data
      const res = !isSelf
        ? await getAllArticle({
            UserId: this.options.userId,
            ...params,
          SortType:sortType,
          })
        : await getPublishArticle({
            ...params,
          SortType:sortType,
          })
      const imgReg = /(\.png|\.jpg|\.jpeg)$/
      return (
        res?.d.data?.data?.map(n => {
          const { Pictures } = n
          const firstImage = Pictures?.[0] || ''
          n.type = imgReg.test(firstImage) || !firstImage ? 'image' : 'video'
          if (n.type === 'video') {
            n.VideoSrc = dealWidthVideoSrc(firstImage)
          } else {
            n.VideoSrc = /sp_mall/.test(firstImage) ? firstImage : `sp_mall/${firstImage}`
          }
          return {
            ...n,
            Background: /sp_mall/.test(firstImage) ? firstImage : `sp_mall/${firstImage}`,
          }
        }) || []
      )
    },
    async getPhotoApiRes (params, clearList) {
      const { isSelf, list, isFriendCircle } = this.data
      const res =
        !isSelf || isFriendCircle
          ? await getAlbumsPage({
              UserId: this.options.userId,
              ...params,
            })
          : await getAlbums({
              ...params,
            })
      const current = clearList ? [] : list
      const addList = res.d.data?.data || []
      const imgReg = /(\.png|\.jpg|\.jpeg)$/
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
        isAll: addList?.length < params.pageSize,
        list: current,
      })
    },

    async getList (clearList) {
      const { tabIndex, tabList, pageSize, pageIndex, list } = this.data
      const currentList = clearList ? [] : list
      /* 不是自己 */
      if (tabList[tabIndex].key === 'article') {
        const nextList = await this.getArticleApiRes({ pageSize, pageIndex })
        this.setData({
          list: currentList.concat(nextList),
          isAll: nextList?.length < pageSize,
        })
        return
      }
      if (tabList[tabIndex].key === 'photo') {
        this.getPhotoApiRes({ pageSize, pageIndex })
        return
      }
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
      const {
        currentItem,
        url: { publishArticle },
      } = this.data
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
    removeArticle () {
      this.setData({
        showConfirm: true,
        modalType: 'removeArticle',
        modal: {
          title: '是否删除该帖子', // 是否跳过订阅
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
    confirmHandler () {
      const { modalType } = this.data

      if (modalType === 'removeArticle') {
        this.removeArticleSubmit()
      }
    },
    cancelHandler () {
      this.setData({
        showConfirm: false,
      })
    },
    closePanel () {
      this.setData({
        showToolPanel: false,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {},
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
    onPullDownRefresh () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(decodeURIComponent(this.options.pageUrl)),
      }
    },
    onShareTimeline: function () {
      return {
        path: common.getShareUrl(decodeURIComponent(this.options.pageUrl)),
      }
    },
    changeType (e) {
      const {type} = e.currentTarget.dataset
      this.setData({
        [type]: e.detail,
      })
      this.data.pageIndex = 1
      this.getList(true)
    },
  })
)

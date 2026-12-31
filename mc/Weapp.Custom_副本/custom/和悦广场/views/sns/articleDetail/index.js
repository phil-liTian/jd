import { msgSecCheck } from '../../../extra/apis/common'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
import {
  getArticle,
  getCircle,
  getCommentArticlePage,
  commentArticle,
  likeComment,
  shareArticle,
  updateCommentStatus,
  ReadArticle,
  articleDuration
} from '../../../extra/apis/sns'
import commonBehavior from '../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { dealWidthImage, getRect } from '../../../extra/extraUtils/extraUtils'
import { setUrl } from '../components/config'
Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    data: {
      showConfirm: false,
      circleDetail: {},
      detail: {},
      pageIndex: 1,
      pageSize: 999,
      comment: '',
      isFocus: false,
      homeUrl: getApp().globalData.homePageUrl,
      commentRemake: '',
      list: [],
      isFriendCircle: false,
      ...setUrl(),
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
    onLoad () {
      const { scene } = wx.getLaunchOptionsSync()
      if (scene === 1154) {
        this.setData({
          isFriendCircle: true,
        })
      }
      this.getArticle()
    },
    inputHandler (e) {
      const { value } = e.detail
      const { commentIndex } = this.data
      if (commentIndex !== -1) {
        this.setData({
          comment: value,
          [`list[${commentIndex}].comment`]: value,
        })
        return
      }
      this.setData({
        commentRemake: value,
        comment: value,
      })
    },
    /* 评论某个 */
    commentItem (e) {
      const { index, item } = e.currentTarget.dataset
      this.setData({
        isFocus: true,
        comment: item?.comment || this.data.commentRemake || '',
        commentIndex: index,
        currentItem: item || null,
      })
    },
    commentBlur () {
      this.setData({
        isFocus: false,
        comment: '',
        commentIndex: -1,
        currentItem: null,
      })
    },

    /* 评论 */
    commentArticle () {
      const {
        comment,
        currentItem: commentItem,
        detail: { CommentCount },
      } = this.data
      msgSecCheck({
        MsgContent: comment,
      })
      if (!comment) {
        this.setData({
          isFocus: false,
        })
        return
      }
      commentArticle({
        ArticleId: this.options.id,
        Content: comment,
        CommentId: commentItem?.Id,
      }).then(res => {
        if (!res.d.bizCode) {
          return
        }
        this.setData({
          isFocus: false,
          comment: '',
          commentRemake: '',
          ['detail.CommentCount']: CommentCount + 1,
        })
        this.changeDetail({ detail: this.data.detail }, false)

        this.getList(true)
      })
    },
    getList (clearList, ps = 999, pi) {
      const { pageSize, pageIndex, list } = this.data
      getCommentArticlePage({
        ArticleId: this.options.id,
        pageSize: ps || pageSize,
        pageIndex: pi || pageIndex,
      }).then(res => {
        if (res.d.data) {
          const currentList = clearList ? [] : list
          const now = Date.now()
          const dayTimeNumber = 1000 * 60 * 60 * 24
          const hourTimeNumber = 1000 * 60 * 60
          const nextList = res.d.data?.data?.map(n => {
            const timeNumber = new Date(n.CreateTime?.replace(/-/g, '/')).getTime()
            const temp = now - timeNumber
            const lastThanOnDay = temp < dayTimeNumber
            return {
              timeStr: `${Math.ceil(temp / (lastThanOnDay ? hourTimeNumber : dayTimeNumber))}${lastThanOnDay ? '小时' : '天前'}`,
              ...n,
              // time: common.dateFormat(n.CreateTime, 'MM月dd日 HH:mm'),
            }
          })
          const resultList = currentList.concat(nextList)

          this.setData({
            list: resultList,
            isAll: nextList?.length < pageSize,
          })
        }
      })
    },
    getCircle (id) {
      getCircle({
        Id: id,
      }).then(res => {
        if (res?.d?.data) {
          const data = res?.d?.data
          const { Background } = data
          this.setData({
            circleDetail: {
              ...data,
              Background: /sp_mall/.test(Background) ? Background : `sp_mall/${Background}`,
            },
          })
        }
      })
    },
    getArticle () {
      getArticle({
        Id: this.options.id,
      }).then(res => {
        if (res?.d?.data) {
          const data = res?.d?.data
          if (data?.Status < 0) {
            this.setData({ showConfirm: true })
            return
          }
          this.getList()
          let videoSrc = data?.Pictures?.[0]?.replace(/\//g, '')?.replace(/sp_mall/, 'sp_mall/') || ''
          const isVideo = videoSrc && !/(\.png|\.jpg|\.jpeg)/.test(videoSrc)

          this.setData(
            {
              detail: data,
              isVideo,
            },
            () => {
              this.isReadHandler()
              if (!+this.options.toComment) {
                return
              }
              getRect(this, '.comment-container').then(res => {
                const { top } = res
                wx.pageScrollTo({
                  scrollTop: top,
                  duration: 1000,
                })
              })
            }
          )
          this.getCircle(data?.CircleId)
        } else {
          this.setData({
            detail: null,
          })
        }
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
      if(common.isLogin()) {
        articleDuration({
          ArticleId:  this.options.id,
          Type: 1,
        }).then(res => {
          if(res.d.data) {
            this.data.recordId = res.d.data
          }
        })
      }
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {

      articleDuration({
        ArticleId:  this.options.id,
        Type: 2,
        RecordId: this.data.recordId,
      })
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      articleDuration({
        ArticleId:  this.options.id,
        Type: 2,
        RecordId: this.data.recordId,
      })
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh () {},
    addShareCount () {
      this.setData({
        'detail.ShareCount': this.data.detail?.ShareCount + 1,
      })
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      const { detail, shareObjItem } = this.data
      /* 标记分享 */
      shareArticle({ ArticleId: detail.Id })
      this.addShareCount()

      return {
        title: detail?.Title,
        imageUrl: shareObjItem?.Pictures?.[0] ? dealWidthImage(shareObjItem?.Pictures[0]) : dealWidthImage(detail?.Pictures[0]),
      }
    },
    onShareTimeline: function () {
      const { detail } = this.data
      /* 标记分享 */
      shareArticle({ ArticleId: detail.Id })
      this.addShareCount()
      return {
        title: detail?.Title,
        imageUrl: dealWidthImage(detail?.Pictures[0]),
      }
    },
    setShare (item) {
      this.data.shareObjItem = item
    },
    confirmHandler () {
      this.setData({ showConfirm: false })
      if (getCurrentPages().length === 1) {
        // 说明当前是第一页
        common.goRoutePage(this.data.homeUrl, 'reLaunch')
      } else {
        wx.navigateBack()
      }
    },
    likeHandler (e) {
      const { type: Type, index } = e.currentTarget.dataset
      const { list } = this.data
      const item = list[index]
      likeComment({
        CommentId: item.Id,
        Type,
      }).then(res => {
        if (res.d.bizCode) {
          this.setData({
            [`list[${index}].hasLike`]: +Type === 1,
            [`list[${index}].LikeCount`]: item.LikeCount + (+Type === 1 ? 1 : -1),
          })
        }
      })
    },
    changeCommentStatus (e) {
      const { index, type } = e.currentTarget.dataset
      let { list } = this.data
      const item = list[index]
      updateCommentStatus({ CommentId: item.Id, Type: type }).then(res => {
        if (res.d.bizCode) {
          this.getList(true)
          // list = list.map(n => ({
          //   ...n,
          //   Status: 1,
          // }))
          // list.unshift({
          //   ...item,
          //   Status: 2,
          // })
          // this.setData({
          //   list,
          // })
        }
      })
    },
    onPageScroll () {
      if (!this.data.isRead) {
        this.isReadHandler()
      }
    },
    isReadHandler () {
      getRect(this, '.comment-container').then(res => {
        const { top } = res
        const { screenHeight } = wx.getSystemInfoSync()
        if (top >= 0 && top <= screenHeight) {
          this.readHandler()
        }
      })
    },
    readHandler () {
      const { isRead, isVideo } = this.data
      if (!isRead && !isVideo && common.isLogin()) {
        this.data.isRead = true
        ReadArticle({ ArticleId: this.options.id })
      }
    },
    videoPlayed () {
      if (!this.data.isRead && common.isLogin()) {
        this.data.isRead = true
        ReadArticle({ ArticleId: this.options.id })
      }
    },
    changeDetail (e, needChange = true) {
      const {noNeedChange,...detail} = this.data.detail
      if (needChange && !noNeedChange) {
        this.setData({
          detail: {
            ...detail,
            ...e.detail,
          },
        })
      }

      const pageList = getCurrentPages()
      const lastPage = pageList[pageList.length - 2]
      lastPage?.updateList?.({ ...detail, ...e.detail })
    },
  })
)

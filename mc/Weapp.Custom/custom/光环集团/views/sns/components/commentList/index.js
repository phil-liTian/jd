import {msgSecCheck} from '../../../../extra/apis/liteApp'
import {
  canvas2ImageSrc,
  checkSaveImage,
  loadImages,
  saveImage,
  drawText,
  drawRoundedRect,
  circleImg, drawTextMulti
} from '../../../../extra/extraUtils/poster'
import {addComment} from '../../apis/index'
import commonBehavior from '../../config/commonBehavior'
import common from '../../../../utils/common'

Component({
  behaviors: [commonBehavior],
  properties: {
    list: {
      type: Array,
    },
    contentId: {
      type: String,
    },
    showShare: {
      type: Boolean,
      value: true,
    },
    showLike: {
      type: Boolean,
      value: true,
    },
    detail: {
      type: Object,
    },

  },
  data: {
    isShowShareList: false,
    showMoreList: [],
    shareList: [
      {
        name: '发送给朋友',
        icon: 'https://i1.mallcoo.cn/sp_mall/79t2c90a-e597-4353-90db-2166313a752b.png',
        key: 'share',
      }, {
        name: '生成海报',
        icon: 'https://i1.mallcoo.cn/sp_mall/74t9ce44-2b62-49c3-9b41-3f5d6673754f.png',
        key: 'poster',
      }, {
        key: 'cancel',
        name: '取消',
        icon: 'https://i1.mallcoo.cn/sp_mall/76t3ca41-b6d0-43a6-be58-c88461bfddd9.png',
      },
    ],
  },
  methods: {
    shareHandler ({currentTarget: {dataset: {type}}}) {
      if (type === 'cancel') {
        this.setData({
          isShowShareList: false,
        })
      } else {
        this.setData({
          isShowSharePopup: true,
          isShowShareList: false,
        })
        if (!this.data.posterImgUrl) {
          wx.showLoading()
          this.createPoster()
        }
      }

    },
    closePoster () {
      this.setData({
        isShowSharePopup: false,
      })
    },
    showShareList () {
      this.setData({
        isShowShareList: true,
      })
    },
    getQrCode () {
      const {domain, mallId, appId} = getApp().globalData
      const url = `${domain}a/custom/${mallId}/drawing/index`
      return `${domain}a/liteapp/api/WxMiniAppCode/GetWxaShortCode?appId=${appId}&path=${encodeURIComponent(url)}&mallId=${mallId}`
    },
    async savaPoster () {
      await checkSaveImage()
      await saveImage(this.data.posterImgUrl)
      this.closePoster()
      wx.showToast({
        icon: 'none',
        duration: 2000,
        title: '保存成功',
      })
    },
    createPoster () {
      wx.createSelectorQuery()
        .in(this)
        .select('#myCanvas')
        .fields({node: true, size: true})
        .exec(res => {
          const {width, height, node: canvas} = res[0]
          const ctx = canvas.getContext('2d')
          const dpr = wx.getSystemInfoSync().pixelRatio
          canvas.width = width * dpr
          canvas.height = height * dpr
          ctx.scale(canvas.width / 520, canvas.width / 520)
          this.render(canvas, ctx, dpr)
        })
    },
    async render (canvas, ctx) {
      const {
        detail: {OriginalPhoto: image, Title: title, UserAvatar, NickName},
      } = this.data
      this.data.isRendered = true
      try {
        const [bgImage, qrCode, avatar] = await loadImages(
          [image, this.getQrCode(), UserAvatar],
          canvas
        )
        ctx.save()
        drawRoundedRect(ctx, 0, 0, 520, 740, 20, '#f8f8f8')
        ctx.drawImage(bgImage, 16, 16, 488, 504)
        circleImg(ctx, qrCode, 365, 554, 54)
        circleImg(ctx, avatar, 48, 656, 27)
        drawText(ctx, '长按识别小程序', 356, 693, '400 18px Yahei', '#000000')
        drawTextMulti(ctx, title, 48, 549, 216, 40, 2, '400 28px Yahei', '#000000')
        drawText(ctx, NickName, 118, 691,  '400 24px Yahei', '#C1C1C1')
        const posterImgUrl = await canvas2ImageSrc(canvas, {
          destWidth: canvas.width,
          destHeight: canvas.height,
          fileType: 'png',
        })
        this.setData({
          posterImgUrl,
        })
        wx.hideLoading()
      } catch (e) {
        console.error(e)
        common.showToast('图片加载失败')
        wx.hideLoading()
      }
    },

    commentBlur () {
      this.setData({
        isFocus: false,
        comment: '',
        commentIndex: -1,
        currentItem: null,
        main: null,
      })
    },
    inputHandler (e) {
      const {value} = e.detail
      const {commentIndex} = this.data
      if (commentIndex !== -1) {
        this.setData({
          comment: value,
        })
        return
      }
      this.setData({
        commentRemake: value,
        comment: value,
      })
    },
    /* 评论 */
    async commentArticle () {
      const {
        contentId,
        comment,
        main,
        list,
        currentItem: commentItem,
      } = this.data
      if (!comment) {
        common.showToast('评论不可为空')
        return
      }
      const checkRes = await msgSecCheck({
        MsgContent: comment,
      })
      if (checkRes.m !== 1) {
        return
      }
      addComment({
        ContentID: contentId,
        Comment: comment,
        CommentID: commentItem?.ID,
        MainCommentId: main?.ID || 0,
      }).then(res => {
        if (res.m !== 1) {
          return
        }
        common.showToast(`${main?.ID ? '回复' : '评论'}成功`)

        this.setData({
          isFocus: false,
          comment: '',
          commentRemake: '',
          main: null,
        })
        if (main) {
          const mainIndex = list.findIndex(n => n.ID === main.ID)
          if (mainIndex !== -1 && this.data.showMoreList[mainIndex]) {
            this.triggerEvent('addChild', {
              index: mainIndex,
              child: this.formatComment(res.d),
            })
          } else {
            // this.triggerEvent('comment')
          }
        } else {
          // this.triggerEvent('comment')
        }
      })
    },
    commentItem (e) {
      const {index, item, main} = e.currentTarget.dataset
      this.setData({
        isFocus: true,
        comment: item?.comment || this.data.commentRemake || '',
        commentIndex: index,
        currentItem: item || null,
        main: main || null,
      })
    },
    changeLikeCount (e) {
      this.triggerEvent('LikeCount', e.detail)
    },
    showMoreComment ({currentTarget: {dataset: {index}}}) {
      this.setData({
        [`showMoreList[${index}]`]: !this.data.showMoreList[index],
      })
      this.triggerEvent('getChild', index)
    },
  },
})

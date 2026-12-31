const app = getApp()
const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
let { domain, statusBarHeight } = app.globalData
import { getConfig } from '../../../../extra/apis/community/index'
import { getShopDetail } from '../../../../extra/apis/home'
import pageBehaviors from '../../../../extra/behaviors/pageBehaviors'
Page(
  master.build({
    behaviors: [pageBehaviors],
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      showCommentSuccessPopup: false,
      loadAll: false,
      commentInputFocus: false,
      indicatorDots: false,
      autoplay: true,
      interval: 5000,
      duration: 1000,
      curMcwxSwiperIdx: 0,
      backgroundValue: 'unset',
      backdeltaNum: 1,
      statusBarHeight: 0,
      isShowDeleteBtn: false,
      isShowDelConfirm: false,
      isShowShare: false,
      isPosterShow: false,
      colorArr: ['', '#fff', '#96694c'],
      colorValue: '',
      IsLike: false,
      contentlist: [],
      IsJoinCircle: true, //是否已加入当前话题
      loading: false,
      hasLoadingText: false,
      hasNoDataText: false,
      pageIndex: 1,
      pageSize: 5,
      isFocus: false,
      isSubmiting: false, //是否在提交评论中
      over: false, //内容是否已加载完
      positionValue: '',
      formBottom: 0, //评论文本框距底距离
      isDisabled: true, //评论文本框是否禁止
      isReplyComment: false,
      isShowArea: false,
      isShowAni: false, //是否显示点赞大动画
      isGoBackAha: true,
      projectNameArr: {},
      canvasImg: [
        { name: 'ahaImg', url: '' },
        { name: 'addImg', url: 'https://i1.mallcoo.cn/sp_mall/63tcu89e-b199-48e8-94bd-27c415855f33.png' },
        { name: 'quImg', url: '' },
      ],
      //埋点数据
      statisticsData: {
        title: '',
        signid: '',
      },

      isShowNoUser: false,
    },
    //轮播
    mcwxSwiperChage: function(e) {
      this.setData({
        curMcwxSwiperIdx: e.detail.current,
      })
    },
    getShopDetail(id) {
      if (!id) {
        return
      }
      getShopDetail({
        ID: id,
      }).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          shopDetail: res.d,
        })
      })
    },

    onLoad: function(options) {
      let { fromRelease } = options
      if (fromRelease) {
        this.setData({
          fromRelease,
          backdeltaNum: 1,
        })
      }
      this.setData({
        statisticsData: {
          title: '文章详情',
          signid: options.ID,
        },
      })
      const { domain, mallId } = getApp().globalData
      this.setData({
        indexurl: `${domain}a/custom/${mallId}/circle/index`,
        publishPageUrl: `${domain}a/custom/${mallId}/topic/choosetopic?id=`,
      })

      this.getContent(options)
      this.getQrCode(options)
      this.getShareContent()
      this.getConfig()
    },
    getConfig() {
      getConfig().then(res => {
        if (res.d) {
          this.setData({
            IsNeedAuditComment: res.d.IsNeedAuditComment,
          })
        }
      })
    },
    //监控手势返回到aha入口
    onUnload: function() {
      let { fromRelease, isGoBackAha } = this.data
      this.setData({
        backurl: '',
      })
      if (fromRelease && isGoBackAha) {
        wx.navigateBack({
          delta: 1,
        })
      }
    },
    onHide: function() {
      this.setData({
        backurl: '',
      })
    },
    onReady: function() {
      this.setData({
        statusBarHeight,
      })
    },
    //验证用户
    checkUser: function() {
      return new Promise((resolve, rejected) => {
        let postData = {
          Mallid: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/custom/Community/CheckUser', postData, {
          successCallback: function(res) {
            if (res.d) {
              let IsUser = res.d.IsUser
              resolve({ IsUser })
            }
          },
          errorCallback: function(res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            rejected(res)
          },
        })
      })
    },
    //取消用户违规弹框
    cancelIsUser: function() {
      this.setData({
        isShowNoUser: false,
      })
    },
    //用户违规弹框去反馈跳转
    gotoFeedback: function() {
      this.setData({
        isShowNoUser: false,
      })
      let mallid = getApp().globalData.mallId
      let url = getApp().globalData.domain + 'a/home/' + mallid + '/Feedback/List'
      common.goRoutePage(url)
    },
    pageHandle: function() {
      this.setData({
        isShowDeleteBtn: false,
      })
    },
    //跳到话题详情页
    gotoCircleDetail: function() {
      let { CircleID, TopicID } = this.data
      // if (CircleID == 0) {
      //   return;
      // }
      common.goRoutePage(domain + 'a/custom/' + getApp().globalData.mallId + '/circle/detail?ID=' + CircleID, 'reLaunch')
    },
    //单击话题
    goTopic: function() {
      let { CircleID, TopicID } = this.data
      common.goRoutePage(domain + 'a/custom/' + getApp().globalData.mallId + '/topic/index?CircleID=' + CircleID + '&TopicID=' + TopicID, 'reLaunch')
    },
    //获取二维码图片路径
    getQrCode: function(options) {
      let { ID } = options,
        url =
          domain +
          'a/liteapp/api/WxMiniAppCode/GetWxaCodeUnlimit2?appid=' +
          getApp().globalData.appId +
          '&path=' +
          encodeURIComponent('/' + getApp().globalData.mallId + '/topic/aha?ID=' + ID)
      this.setData({
        miniQrcode: url,
      })
    },
    //删除文章
    deleteArticle: function() {
      let { ID } = this.data,
        data = { MallID: getApp().globalData.mallId, ID }
      common.invokeAPI(domain + 'api/custom/Community/DelCommunityContent', data, {
        successCallback: res => {
          if (res && res.m == 1) {
            wx.navigateBack()
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    //查看店铺详情
    viewShopDetail: function() {
      let { ShopID } = this.data,
        pageUrl = domain + 'a/home/' + getApp().globalData.mallId + '/shop/detail?id=' + ShopID
      common.goRoutePage(pageUrl, '', false, true)
    },
    //给评论点赞
    giveUpComment: function(e) {
      let _this = this
      this.checkUser().then(
        res => {
          let isUser = res.IsUser
          if (!isUser) {
            _this.setData({
              isShowNoUser: true,
            })
          } else {
            let { islike, id } = e.currentTarget.dataset,
              data = { MallID: getApp().globalData.mallId, CommentID: id, IsLike: !islike }
            common.invokeAPI(domain + 'api/custom/Community/LaudComment', data, {
              successCallback: res => {
                if (res && res.m == 1) {
                  this.getComments()
                }
              },
              errorCallback: function(res) {
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: res.e ? res.e : res.errMsg,
                })
              },
            })
          }
        },
        err => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: err.e ? err.e : err.errMsg,
          })
        },
      )
    },
    //提交评论
    submitComment: function() {
      let { ID, commentText: Comment, replyCommentId, isSubmiting } = this.data,
        data = { ContentID: ID, Comment, MallID: getApp().globalData.mallId, CommentID: replyCommentId }

      if (!Comment) {
        this.setData({
          isFocus: false,
        })
        return
      }

      if (isSubmiting) {
        return
      }
      this.setData({
        isSubmiting: true,
      })
      common.invokeAPI(domain + 'api/custom/Community/AddComment', data, {
        successCallback: res => {
          if (res && res.m == 1) {
            this.setData(
              {
                isShowArea: false,
                formBottom: 0,
                commentText: '',
                isSubmiting: false,
              },
              () => {
                this.setData({
                  isFocus: false,
                })
                if (!this.data.IsNeedAuditComment) {
                  this.getComments()
                } else {
                  this.setData({
                    showCommentSuccessPopup: true,
                  })
                }
              },
            )
          }
        },
        errorCallback: res => {
          this.setData({
            isSubmiting: false,
          })
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    closePopup() {
      this.setData({
        showCommentSuccessPopup: false,
      })
    },
    //获取提交之后的评论
    getComments: function() {
      let { ID, loadAll } = this.data,
        data = { ContentID: ID, UID: common.getUid(), MallID: getApp().globalData.mallId, PageIndex: 1, PageSize: 9999 }
      common.invokeAPI(domain + 'api/custom/Community/GetCommentsByContentId', data, {
        successCallback: res => {
          if (res && res.m == 1) {
            let Comments = res.d,
              CommentCount = res.c
            Comments.forEach(function(item, index, arr) {
              arr[index].UserAvatar = item && common.formatImgUrl(item.UserAvatar)
            })
            this.setData({
              allComments: Comments,
              Comments: loadAll ? Comments : Comments.slice(0, 2),
              CommentCount,
            })
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    relReplayCommentHandle(e) {
      this.debounce(this.replayComment.bind(this, e), 700)
    },
    //ugc回复评论
    replayComment: function(e) {
      let { id } = e.currentTarget.dataset,
        { IsPublish } = this.data

      //是否是自己发布的
      if (!IsPublish) {
        return
      }

      if (!common.isLogin()) {
        common.goAuthPage(encodeURIComponent(this.pageUrl))
        return
      }

      this.setData(
        {
          replyCommentId: id,
          commentText: '',
          isShowArea: true,
        },
        () => {
          setTimeout(() => {
            this.setData({
              isFocus: true,
            })
          }, 50)
        },
      )
    },
    //输入评论
    inputHandle: function(e) {
      this.setData({
        commentText: e.detail.value,
      })
    },
    closeComment: function() {
      this.setData({
        isShowArea: false,
      })
    },
    debounce: function(fn, wait) {
      let timer = null
      timer && clearTimeout(timer)
      timer = setTimeout(fn, wait)
    },
    //评论内容
    relCommentHandle: function() {
      let _this = this
      this.checkUser().then(
        res => {
          let isUser = res.IsUser
          if (!isUser) {
            _this.setData({
              isShowNoUser: true,
            })
          } else {
            this.debounce(this.commentHandle, 700)
          }
        },
        err => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: err.e ? err.e : err.errMsg,
          })
        },
      )
    },
    //评论内容
    commentHandle: function() {
      if (!common.isLogin()) {
        common.goAuthPage(encodeURIComponent(this.pageUrl))
        return
      }

      this.setData(
        {
          replyCommentId: '',
          commentText: '',
          isShowArea: true,
        },
        () => {
          setTimeout(() => {
            this.setData({
              isFocus: true,
            })
          }, 50)
        },
      )
    },
    stopMp: function(e) {
      return false
    },
    focusHandle: function(e) {
      this.setData(
        {
          isShowArea: true,
          formBottom: e.detail.height,
        },
        () => {
          this.setData({
            isFocus: true,
          })
        },
      )
    },
    //失焦
    blurHandle: function() {
      this.setData({
        commentInputFocus: false,
      })
    },
    //跳到UGC详情页
    viewDetail: function(e) {
      let { id } = e.currentTarget.dataset,
        { fromRelease } = this.data,
        url = domain + 'a/custom/' + getApp().globalData.mallId + '/topic/aha?ID=' + id
      if (fromRelease) {
        url = domain + 'a/custom/' + getApp().globalData.mallId + '/topic/aha?ID=' + id + '&fromRelease=' + fromRelease
      }
      this.setData(
        {
          isGoBackAha: false,
        },
        () => {
          common.goRoutePage(url, 'redirectTo', false, true)
        },
      )
    },
    //查看全部评论
    viewAllComments: function() {
      let { ID, IsPublish } = this.data,
        url = domain + 'a/custom/' + getApp().globalData.mallId + '/topic/comments?ContentID=' + ID + '&IsPublish=' + IsPublish
      common.goRoutePage(url, '', false, true)
    },
    //加入话题
    joinCircle: function() {
      let { CircleID } = this.data,
        data = { UID: common.getUid(), MallID: getApp().globalData.mallId, CircleID }
      common.invokeAPI(domain + 'api/custom/Community/JoinCircle', data, {
        successCallback: res => {
          if (res && res.m == 1) {
            this.setData(
              {
                IsJoinCircle: true,
              },
              () => {
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '加入成功',
                })
              },
            )
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    //获取内容详情
    getContent: function(options) {
      let { ID } = options,
        data = { UID: common.getUid(), MallID: getApp().globalData.mallId, ID }

      common.invokeAPI(domain + 'api/custom/Community/GetCommunityContent', data, {
        successCallback: res => {
          if (res && res.m == 1) {
            let { UserAvatar = '', Pictures = [], ShopPhoto = '', JoinCircleUserAvatars, CreateTime, logoColor, Comments } = res.d,
              { colorArr, canvasImg } = this.data,
              fullPictures = []
            this.data.originPictures = [...Pictures]
            for (let i in Pictures) {
              fullPictures.push(common.formatImgUrl(Pictures[i]))
              Pictures[i] = common.formatImgUrl(Pictures[i], 750, 750, 1, 100, '_raw')
            }
            canvasImg[0].url = Pictures[0]
            if (res.d?.AuditStatus !== 1) {
              wx.hideShareMenu({
                menus: ['shareAppMessage', 'shareTimeline'],
              })
            }
            JoinCircleUserAvatars.forEach(function(item, index, arr) {
              arr[index] = item && common.formatImgUrl(item)
            })
            Comments.forEach(function(item, index, arr) {
              arr[index].UserAvatar = item && common.formatImgUrl(item.UserAvatar)
            })
            let data = {
              ...res.d,
              UserAvatar: UserAvatar && common.formatImgUrl(UserAvatar),
              Pictures,
              fullPictures,
              ShopPhoto: ShopPhoto && common.formatImgUrl(ShopPhoto, 340, 0, 3, 100, '_raw'),
              JoinCircleUserAvatars,
              colorValue: colorArr[logoColor],
            }
            /* 获取店铺详情 */
            this.getShopDetail(res.d.ShopID)

            this.setData(
              {
                ...data,
              },
              () => {
                this.getContentList()
              },
            )
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    imagePreview: function(e) {
      let { urls } = e.currentTarget.dataset

      wx.previewImage({
        current: urls[0], // 当前显示图片的http链接
        urls: urls, // 需要预览的图片http链接列表
      })
    },
    //显示删除按钮
    showDeleteBtn: function() {
      let { isShowDeleteBtn } = this.data
      this.setData({
        isShowDeleteBtn: !isShowDeleteBtn,
      })
    },
    //显示删除确认
    showDelConfirm: function() {
      this.setData({
        isShowDeleteBtn: false,
        isShowDelConfirm: true,
      })
    },
    //取消删除aha
    cancelDelAha: function() {
      this.setData({
        isShowDeleteBtn: false,
        isShowDelConfirm: false,
      })
    },
    //点赞
    giveUp: function() {
      let _this = this
      this.checkUser().then(
        res => {
          let isUser = res.IsUser
          if (!isUser) {
            _this.setData({
              isShowNoUser: true,
            })
          } else {
            if (!common.isLogin()) {
              common.goAuthPage(encodeURIComponent(this.pageUrl))
              return
            }

            let { IsLike, ID, LikeCount } = this.data,
              data = { UID: common.getUid(), MallID: getApp().globalData.mallId, ContentID: ID, IsLike: !IsLike }

            if (!IsLike) {
              this.setData({
                isShowAni: true,
              })
            }

            common.invokeAPI(domain + 'api/custom/Community/LaudContent', data, {
              successCallback: res => {
                if (res && res.m == 1) {
                  // let timer = null;
                  if (IsLike) {
                    this.setData({
                      IsLike: !IsLike,
                      LikeCount: !IsLike ? ++LikeCount : --LikeCount,
                    })
                    return
                  }
                  // timer && clearTimeout(timer);
                  // timer = setTimeout(() => {
                  //   this.setData({
                  //     isShowAni: false
                  //   }, () => {
                  this.setData({
                    IsLike: !IsLike,
                    LikeCount: !IsLike ? ++LikeCount : --LikeCount,
                  })
                  //   });
                  // }, 700)
                }
              },
              errorCallback: function(res) {
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: res.e ? res.e : res.errMsg,
                })
              },
            })
          }
        },
        err => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: err.e ? err.e : err.errMsg,
          })
        },
      )
    },
    //点击分享
    showShare: function() {
      this.setData({
        isShowShare: true,
      })
    },
    //关闭分享
    closeShare: function() {
      this.setData({
        isShowShare: false,
      })
    },
    //关闭生成海报
    closePoster: function() {
      this.setData({
        isPosterShow: false,
      })
    },
    //生成海报
    generatePoster: function() {
      this.closeShare()
      this.createPoster()
    },
    //获取话题内容列表
    getContentList: function() {
      let { pageIndex, pageSize, CircleID, TopicID, over, contentlist } = this.data,
        data = { MallID: getApp().globalData.mallId, UID: common.getUid(), PageIndex: pageIndex, PageSize: pageSize, CircleID, TopicID }
      if (over) return

      this.setData({
        loading: true,
        loadText: '正在加载中..',
        hasLoadingText: true,
      })
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })

      common.invokeAPI(domain + 'api/custom/Community/GetCommunityContentList', data, {
        successCallback: res => {
          if (res && res.d) {
            let data = res.d

            //如果没有数据
            if (!data.length && pageIndex == 1) {
              this.setData({
                loading: false,
                hasNoDataText: true,
                hasLoadingText: false,
              })
              wx.hideLoading()
              return
            }

            data.forEach((item, index, arr) => {
              arr[index].UserAvatar = item.UserAvatar && common.formatImgUrl(item.UserAvatar)
              arr[index].OriginalPhoto = item.OriginalPhoto && common.formatImgUrl(item.OriginalPhoto, 332, 360, 1, 100, '_raw')
            })

            //数据已加载完
            if (data.length < pageSize) {
              contentlist.push(...data)
              this.setData({
                loading: false,
                contentlist,
                over: true,
                loadText: '以上为全部',
              })
              wx.hideLoading()
              return
            }

            pageIndex++

            contentlist.push(...data)
            this.setData({
              contentlist,
              pageIndex,
              loading: false,
            })
            wx.hideLoading()
          }
        },
        errorCallback: function(res) {
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      let { loading } = this.data
      if (loading) return
      this.getContentList()
    },
    //生成海报
    createPoster: function(res) {
      let that = this
      wx.createSelectorQuery()
        .select('#myCanvas')
        .fields({ node: true, size: true }, res => {
          const width = res.width || 332,
            height = res.height || 470,
            canvas = res.node,
            ctx = canvas.getContext('2d')
          const dpr = wx.getSystemInfoSync().pixelRatio
          canvas.width = width * dpr
          canvas.height = height * dpr
          ctx.setTransform(dpr, 0, 0, dpr, 0, 0)
          let { canvasImg, miniQrcode, logoColor } = that.data

          wx.downloadFile({
            url: miniQrcode,
            fail(res) {
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: '获取二维码图片失败',
              })
            },
            success(res) {
              let codeFilePath = res.tempFilePath

              if (codeFilePath) {
                canvasImg[2].url = codeFilePath

                canvasImg.splice(3)
                if (logoColor == 1) {
                  canvasImg.push({ name: 'logoImg', url: 'https://i1.mallcoo.cn/sp_mall/6amaqb83-7efd-4c60-a846-02743525ca44.png' })
                } else if (logoColor == 2) {
                  canvasImg.push({ name: 'logoImg', url: 'https://i1.mallcoo.cn/sp_mall/69m0q365-05f1-43e8-9c5e-ab9166ba9e65.png' })
                }

                wx.showLoading({
                  title: '海报生成中',
                })
                that.drawCanvasImg(canvas, ctx, dpr)
              } else {
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '获取二维码图片失败',
                })
              }
            },
          })
        })
        .exec()
    },

    savaPoster: function() {
      let that = this

      //判断用户是否授权"保存到相册"
      wx.getSetting({
        success(res) {
          //没有权限，发起授权
          if (!res.authSetting['scope.writePhotosAlbum']) {
            wx.authorize({
              scope: 'scope.writePhotosAlbum',
              success() {
                //用户允许授权，保存图片到相册
                that.saveImage()
              },
              fail() {
                wx.showModal({
                  title: '提示',
                  content: '您未开启保存图片到相册的权限，请点击确定去开启权限.',
                  success: res => {
                    res.confirm && //用户点击拒绝授权，跳转到设置页，引导用户授权
                      wx.openSetting({
                        success() {
                          wx.authorize({
                            scope: 'scope.writePhotosAlbum',
                            success() {
                              that.saveImage()
                            },
                          })
                        },
                      })
                  },
                })
              },
            })
          } else {
            //用户已授权，保存到相册
            that.saveImage()
          }
        },
      })
    },
    //保存图片
    saveImage: function() {
      let that = this

      wx.getImageInfo({
        src: that.data.posterImgUrl,
        fail(err) {
          console.log(err)
        },
        success(res) {
          wx.saveImageToPhotosAlbum({
            filePath: res.path,
            success: function(data) {
              that.setData(
                {
                  isPosterShow: false,
                  isShowSavePosterSuccess: true,
                },
                () => {
                  wx.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: '保存成功',
                  })
                },
              )
            },
          })
        },
      })
    },
    //画图
    drawCanvasImg: function(canvas, ctx, dpr) {
      let { colorValue: themeColor, canvasImg, TopicName: topicContext = '', ShopID: shopId, ShopName: shopName = '', projectNameArr } = this.data,
        that = this,
        width = canvas.width,
        height = canvas.height
      canvasImg.forEach(item => {
        this.data[item.name] = new Promise((resolve, reject) => {
          let img = canvas.createImage()
          img.onload = () => {
            resolve(img)
          }
          img.onerror = e => {
            let src = e.path && e.path[0].src
            console.log(src + 'canvas图片加载失败')
            reject({ e: '图片加载失败' })
          }
          img.src = item.url
        })
      })

      let { ahaImg, addImg, quImg, logoImg, logoColor } = this.data,
        eventArr = [ahaImg, addImg, quImg]

      // if (logoColor == 1 || logoColor == 2) {
      //   eventArr = [ahaImg, addImg, quImg, logoImg];
      // }

      Promise.all(eventArr)
        .then(function(res) {
          ctx.font = '24px sans-serif'
          let { firststr: topicContext1, secstr: topicContext2 } = that.handleStr(topicContext, ctx)
          ctx.font = '13px sans-serif'
          let projectName = projectNameArr[getApp().globalData.mallId] || '',
            realName = shopId ? shopName : projectName,
            shopNameWidth = 0,
            middleName = that.handleStr(realName, ctx, 140),
            { firststr, secstr } = middleName

          realName = secstr ? firststr + ' ...' : firststr
          shopNameWidth = ctx.measureText(realName).width

          ctx.fillStyle = '#fff'
          ctx.fillRect(0, 0, width, height)

          ctx.drawImage(res[0], 0, 0, 332, 332) //大图
          // res[3] && ctx.drawImage(res[3], 116, 26, 100, 32);//logo
          ctx.drawImage(res[2], 220, 355, 92, 92) //二维码

          ctx.font = '15px sans-serif'
          ctx.fillStyle = themeColor
          ctx.textAlign = 'center'

          ctx.font = '16px PingFangSC-Regular,sans-serif'
          ctx.fillStyle = '#606266'
          that.lettterSpacingText(canvas, ctx, '“扫一扫”查看文章详情', 98, shopId || projectName ? 425 : 410, 1)

          ctx.font = '24px sans-serif'
          ctx.fillStyle = '#fff'

          if (shopId || projectName) {
            ctx.strokeStyle = '#E3CFAD'
            ctx.fillStyle = '#F5A623'
            ctx.globalAlpha = 0.3
            ctx.setLineDash([1, 2])
            ctx.lineJoin = 'round'
            that.roundRectPath(ctx, 13, 372, shopNameWidth + 32, 26, 13)
            ctx.fill()
            ctx.stroke()
          }
          ctx.globalAlpha = 1
          ctx.font = '13px sans-serif'
          ctx.textAlign = 'left'
          ctx.fillStyle = '#FA6400'

          if (shopId || projectName) {
            that.lettterSpacingText(canvas, ctx, realName, 36, 389, 1)
          }
          if (shopId || projectName) {
            ctx.drawImage(res[1], 22, 377, 11, 14)
          }
          wx.canvasToTempFilePath({
            canvas,
            width: width,
            height: height,
            destWidth: 1125,
            fileType: 'jpg',
            destHeight: 1806,
            canvasId: 'myCanvas',
            success(res) {
              that.setData({
                posterImgUrl: res.tempFilePath,
                isPosterShow: true,
              })
            },
            complete(res) {
              wx.hideLoading()
            },
            fail(err) {
              console.log(err)
            },
          })
        })
        .catch(res => {
          wx.hideLoading()
          if (res.e || res.errMsg) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          } else {
            console.log(res)
          }
        })
    },
    //画圆角长方形
    roundRectPath: function(ctx, x, y, w, h, r) {
      ctx.beginPath()
      ctx.moveTo(x + r, y)
      ctx.arcTo(x + w, y, x + w, y + h, r)
      ctx.arcTo(x + w, y + h, x, y + h, r)
      ctx.arcTo(x, y + h, x, y, r)
      ctx.arcTo(x, y, x + w, y, r)
      ctx.closePath()
    },
    lettterSpacingText: function(canvas, ctx, text, x, y, letterSpacing) {
      if (letterSpacing != '' && canvas) {
        letterSpacing = 1
      }
      if (letterSpacing != '') {
        return ctx.fillText(text, x, y)
      }
      if (!text) {
        return
      }

      let arrText = text.split(''),
        align = ctx.textAlign || 'left',
        originWidth = ctx.measureText(text).width,
        actualWidth = originWidth + letterSpacing * (arrText.length - 1)

      if (align == 'center') {
        x = x - actualWidth / 2
      } else if (align == 'right') {
        x = x - actualWidth
      }

      ctx.textAlign = 'left'

      arrText.forEach(function(letter) {
        let letterWidth = ctx.measureText(letter).width
        ctx.fillText(letter, x, y)
        // 确定下一个字符的横坐标
        x = x + letterWidth + letterSpacing
      })
      // 对齐方式还原
      ctx.textAlign = align
    },
    handleStr(str, ctx, limitwidth = 260) {
      if (!str) {
        return { firststr: '', secstr: '' }
      }
      let arr = str.split(''),
        secarr = [],
        firststr = '',
        secstr = ''

      for (let i = 0; i < arr.length; i++) {
        if (ctx.measureText(firststr).width < limitwidth) {
          firststr += arr[i]
        } else {
          secarr = arr.slice(i)
          break
        }
      }
      for (let i = 0; i < secarr.length; i++) {
        if (ctx.measureText(secstr).width < limitwidth) {
          secstr += secarr[i]
        } else {
          secstr += '...'
          break
        }
      }
      return {
        firststr,
        secstr,
      }
    },
    stopPageScroll() {
      return
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl,
        { TopicName, OriginalPhoto } = this.data
      let shareData = this.data.shareData
      if (shareData) {
        return {
          title: shareData.Title,
          path: shareUrl,
          // imageUrl: shareData.Photo || OriginalPhoto,
        }
      }
      return {
        title: TopicName,
        path: shareUrl,
        // imageUrl: OriginalPhoto,
      }
    },
    //获取分享信息
    getShareContent: function() {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      let _this = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/community/GetShareContent', postData, {
        successCallback: function(res) {
          let shareData = { Title: '', Photo: '', NickName: '', UserName: '' }
          //分享相关
          if (res.d) {
            shareData = { ...shareData, ...res.d }
            if (!common.isNullOrEmpty(res.d.Photo)) {
              shareData.Photo = common.formatImgUrl(res.d.Photo, undefined, undefined, 3, 100, '_raw')
            }
          }
          _this.setData({
            shareData,
          })
        },
        errorCallback: function(res) {},
      })
    },
    goToComment() {
      this.setData({
        commentInputFocus: true,
      })
    },
    loadMoreComment() {
      this.data.loadAll = true
      this.getComments()
    },
    gotoEdit() {},
    editHandler() {
      const { ID, publishPageUrl, originPictures: Pictures, ShopID, ShopName, CircleID, CircleName, Title, Content } = this.data
      const relation = {
        circle: {
          id: CircleID,
          name: CircleName,
        },
        shop: {
          id: ShopID,
          name: ShopName,
        },
      }
      const url = `${publishPageUrl}${ID}&img=${JSON.stringify(Pictures)}&relation=${JSON.stringify(relation)}&Title=${Title}&Content=${Content}`
      common.goRoutePage(url)
    },
  }),
)

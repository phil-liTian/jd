const app = getApp();
const common = require('../../../../utils/common.js');
const master = require('../../../../utils/app/master.js');
let { domain, statusBarHeight } = app.globalData;

Page(master.build({
  data: {
    PageIndex: 1,
    PageSize: 16,
    isComment: false,
    loading: false,
    over: false,
    isSubmiting: false,
    Comments: [],
    isShowNoUser: false,
    textDisabled: false
  },
  onLoad: function (options) {
    this.setData({
      statusBarHeight,
      IsPublish: options.IsPublish,
      ContentID: options.ContentID
    }, () => {
      this.getComments();
    });
  },
  checkUser: function () {
    return new Promise((resolve, rejected) => {
      let postData = {
        Mallid: getApp().globalData.mallId
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Community/CheckUser', postData, {
        successCallback: function (res) {
          if (res.d) {
            let IsUser = res.d.IsUser;
            resolve({ IsUser })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          rejected(res);
        }
      })
    })
  },
  cancelIsUser: function () {
    this.setData({
      isShowNoUser: false
    })
  },
  gotoFeedback: function () {
    this.setData({
      isShowNoUser: false
    })
    let mallid = getApp().globalData.mallId;
    let url = getApp().globalData.domain + "a/home/" + mallid + "/Feedback/List";
    common.goRoutePage(url);
  },
  //获取评论
  getComments: function () {
    let { PageIndex, PageSize, over, Comments, ContentID } = this.data,
      data = { ContentID, MallID: getApp().globalData.mallId, UID: common.getUid(), PageIndex, PageSize };

    if (over) return;
    this.setData({
      loading: true,
      loadText: "正在加载中..",
      hasLoadingText: true
    });

    common.invokeAPI(domain + "api/custom/Community/GetCommentsByContentId", data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
          let data = res.d;

          //如果没有数据
          if (!data.length && PageIndex == 1) {
            this.setData({
              hasLoadingText: false
            })
            return;
          }

          data.forEach(function (item, index, arr) {
            arr[index].UserAvatar = item && common.formatImgUrl(item.UserAvatar);
          });

          //数据已加载完
          if (data.length < PageSize) {
            Comments.push(...data);
            this.setData({
              over: true,
              Comments: [...Comments],
              hasLoadingText: true,
              loadText: '以上为全部'
            });
            return;
          }
          PageIndex++;
          Comments.push(...data);

          this.setData({
            Comments: [...Comments],
            PageIndex,
            loading: false,
            hasLoadingText: false

          });
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
  },
  //给评论点赞
  giveUpComment: function (e) {
    let _this = this;
    this.checkUser().then((res) => {
      let isUser = res.IsUser;
      if (!isUser) {
        _this.setData({
          isShowNoUser: true
        })
      } else {
        let { islike, id, index } = e.currentTarget.dataset,
          data = { MallID: getApp().globalData.mallId, CommentID: id, IsLike: !islike };
        common.invokeAPI(domain + "api/custom/Community/LaudComment", data, {
          successCallback: (res) => {
            if (res && res.m == 1) {
              let { Comments } = this.data,
                LikeCount = Comments[index].LikeCount;
              Comments[index].IsLike = !islike;
              Comments[index].LikeCount = !islike ? ++LikeCount : --LikeCount;
              this.setData({
                Comments
              })
              //this.getComments();
            }
          },
          errorCallback: function (res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg
            });
          }
        });
      }
    },
      (err) => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: err.e ? err.e : err.errMsg,
        })
      }
    )

  },
  //ugc回复评论
  replayComment: function (e) {
    let { id } = e.currentTarget.dataset,
      { IsPublish } = this.data;

    //是否是自己发布的
    if (!IsPublish) {
      return;
    }

    if (!common.isLogin()) {
      common.goAuthPage(encodeURIComponent(this.pageUrl));
      return;
    }

    this.setData({
      isComment: true,
      replyCommentId: id
    }, () => {
      this.setData({
        isFocus: true
      })
    });
  },
  //评论内容
  commentHandle: function () {
    let _this = this;
    this.checkUser().then((res) => {
      let isUser = res.IsUser;
      if (!isUser) {
        _this.setData({
          textDisabled: true,
          isShowNoUser: true
        })
      } else {
        this.setData({
          isComment: true,
          replyCommentId: ''
        }, () => {
          setTimeout(() => {
            this.setData({
              isFocus: true
            })
          }, 300)
        })
      }
    },
      (err) => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: err.e ? err.e : err.errMsg,
        })
      }
    )
  },
  //输入评论
  inputHandle: function (e) {
    this.setData({
      Comment: e.detail.value
    })
  },
  //聚焦评论
  focusHandle: function (e) {
    if (!common.isLogin()) {
      common.goAuthPage(encodeURIComponent(this.pageUrl));
      return;
    }
    this.setData({
      formBottom: e.detail.height
    });
  },
  //失焦
  blurHandle: function () {
    this.setData({
      formBottom: 0
    })
  },
  //提交评论
  submitComment: function () {
    let { ContentID, Comment, replyCommentId, isSubmiting } = this.data,
      data = { ContentID, Comment, MallID: getApp().globalData.mallId, CommentID: replyCommentId };

    if (!Comment) {
      return;
    }

    if (isSubmiting) {
      return;
    }
    this.setData(
      { isSubmiting: true }
    )
    common.invokeAPI(domain + "api/custom/Community/AddComment", data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
          this.setData({
            isComment: false,
            formBottom: 0,
            Comment: '',
            Comments: [],
            over: false,
            PageIndex: 1,
            isSubmiting: false
          }, () => {
            this.setData({
              isFocus: false
            })
            this.getComments();
          });
        }
      },
      errorCallback: (res) => {
        this.setData({
          isSubmiting: false
        });
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
  },
  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    let { loading } = this.data;
    if (loading) return;
    this.getComments();
  },
}))
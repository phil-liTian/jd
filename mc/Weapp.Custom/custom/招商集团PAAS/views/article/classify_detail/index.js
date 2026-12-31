// views/article/classify_detail/index.js
var $mid = 0
var $num = 2
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
const app = getApp();
// const common = require('../../../utils/common.js')

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    _sid: '', //商铺id,
    detailData: {},
    commentListData: [], //评论列表数据
    pi: 1,
    ps: 10,
    over: false,
    loading: false,
    isComment: false, //是否在写评论页写过评论判断是否刷新评论列表
    beginreply: false,
    placeholderTxt: "",
    inputValue: "",
    input: "",
    inputFocus: "false",
    html: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let id = options.id;
    let t = options.t;
    let ispreview = options.ispreview;
    if (!common.isNullOrEmpty(id)) {
      this.setData({
        id: id
      })
    }
    if (!common.isNullOrEmpty(t)) {
      this.setData({
        t: t
      })
    }
    if (!common.isNullOrEmpty(ispreview)) {
      this.setData({
        ispreview: ispreview
      })
    }
    this.getDetail();
  },

  getDetail: function () {
    var _that = this;
    let detailData = this.data.detailData;
    var postData = {
      mallid: getApp().globalData.mallId,
      id: this.data.id,
      ir: 0,
      ispreview: this.data.ispreview
    };
    postData.ir = 1;

    common.invokeAPI(api.ApiRootUrl_Content + 'article/getdetail', postData, {
      successCallback: (res) => {
        detailData = res.d;
        if (detailData.iol) {
          common.goRoutePage(detailData.olu, 'redirectTo');
          return
        }
        detailData.p = common.formatImgUrl(detailData.p, 750, 480, 3, 100, '_raw');
        detailData.sp = common.formatImgUrl(detailData.sp, 300, 240, 2, 100, '_raw');
        //封装直接赋值
        this.setData({
          html: detailData.c,
        })

        //原生赋值
        //detailData.p = "http://cms-bucket.nosdn.127.net/catchpic/f/f1/f1dc63449d34365a0c69ec6ab3641c4e.jpg?imageView&thumbnail=550x0"

        //底部阅读，评论等
        if (!detailData.isndb) {

          //是否可以点赞
          var canLike = _that.canLikeArticle();
          if (canLike) {
            detailData.likeCur = "";
          } else {
            detailData.likeCur = "cur";
          }
          //是否可以评论
          if (detailData.ec) {
            _that.getCommentList();
          }
        }
        _that.setData({
          detailData: detailData
        })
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

  canLikeArticle: function () {
    return common.getCookie(this.data.id + "_AT_" + this.getUid()) != 1;
  },

  getUid: function () {
    return common.getCookie("_uid") || "";
  },

  canLikeComment: function (id) {
    return common.getCookie(id + "_CO_" + this.getUid()) != 1;
  },

  imgPreview: function (e) {
    common.imgPreview(e);
  },

  like: function () {
    let detailData = this.data.detailData;
    if (detailData.likeCur == "cur") {
      return
    }
    var _that = this;
    var postData = {
      mallid: getApp().globalData.mallId,
      id: this.data.id
    };

    common.invokeAPI(api.ApiRootUrl_Content + 'article/like', postData, {
      successCallback: function (res) {
        detailData.lc += 1;
        detailData.likeCur = "cur";
        common.setCookie(_that.data.id + "_AT_" + _that.getUid(), 1);
        _that.setData({
          detailData: detailData
        })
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

  checkMore: function (e) {
    let id = e.currentTarget.dataset.id;
    let url = this.domain + "a/content/" + getApp().globalData.mallId + "/comment/detail?aid=" + this.data.id + "&id=" + id;
    common.goRoutePage(url);
  },

  comment: function (e) {
    let isLogin = common.isLogin();
    if (!isLogin) {
      let url = this.pageUrl;
      common.goAuthPage(url);
      return;
    }
    let uid = e.currentTarget.dataset.uid;
    if (uid == this.getUid()) {
      return
    }
    let id = e.currentTarget.dataset.id;
    if (common.isNullOrEmpty(id)) {
      id = 0;
    }
    let tn = e.currentTarget.dataset.tn;
    if (common.isNullOrEmpty(tn)) {
      tn = "";
    }
    if (id == 0 && tn == "") {
      wx.navigateTo({
        url: '/views/article/comment/detail?aid=' + this.data.id + "&id=" + id + "&tn=" + tn
      })
    } else {
      let name = e.currentTarget.dataset.name;
      this.setData({
        placeholderTxt: "回复" + name,
        pid: id,
        tn: tn,
        beginreply: true,
        inputFocus: true
      })
    }
  },

  bindKeyInput: function (e) {
    this.setData({
      inputValue: e.detail.value
    })
  },

  hidemask: function (e) {
    this.setData({
      beginreply: false,
      inputFocus: false
    })
  },

  msgSecCheck: function () {
    var that = this;
    let value = this.data.inputValue;
    var postData = {
      MallID: getApp().globalData.mallId,
      MsgContent: value
    }

    common.invokeAPI(api.ApiRootUrl_LiteApp + 'SecCheck/MsgSecCheck', postData, {
      successCallback: function (res) {
        if (res != null && res.m == 1) {
          that.sendReply();
        }
      },
      errorCallback: function (res) {
        //common.showToast(res.e)
        that.setData({
          placeholderTxt: "",
          beginreply: false,
          inputFocus: false,
          input: ""
        })
      }
    });
  },

  sendReply: function () {
    let value = this.data.inputValue;
    if (common.isNullOrEmpty(value)) {
      return;
    }
    var that = this;
    var postData = {
      mallid: getApp().globalData.mallId,
      c: value,
      pl: [],
      aid: this.data.id,
      pid: this.data.pid,
      tn: this.data.tn
    }
    common.invokeAPI(api.ApiRootUrl_Content + 'comment/AddComment', postData, {
      successCallback: function (res) {
        if (res != null && res.m == 1) {
          let commentListData = that.data.commentListData;
          for (var i in commentListData) {
            if (that.data.pid == commentListData[i].ID) {
              if (commentListData[i].RevertCount >= 2) {
                commentListData[i].RevertCount++;
                that.setData({
                  commentListData: commentListData,
                })
              } else {
                that.getRevertList();
              }
            }
          }
          that.setData({
            placeholderTxt: "",
            beginreply: false,
            inputFocus: false,
            input: ""
          })
        }
      },
      errorCallback: function (res) {
        console.log("errorCallback = " + JSON.stringify(res));
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
  },

  getRevertList: function () {
    let commentListData = this.data.commentListData;
    var _that = this;
    var postData = {
      mallid: getApp().globalData.mallId,
      aid: this.data.id,
      pid: this.data.pid,
      pi: 1,
      ps: 10
    };
    common.invokeAPI(api.ApiRootUrl_Content + 'comment/GetRevertList', postData, {
      successCallback: function (res) {
        let list = res.d;
        if (list && list.length > 0) {
          for (var i in commentListData) {
            if (_that.data.pid == commentListData[i].ID) {
              commentListData[i].RevertCount++;
              commentListData[i].Revert = list;
            }
          }
          _that.setData({
            commentListData: commentListData
          })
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

  getCommentList: function () {
    let detailData = this.data.detailData;
    let pi = this.data.pi;
    let ps = this.data.ps;
    let over = this.data.over;
    let loading = this.data.loading;
    let commentListData = this.data.commentListData;
    if (over || loading) {
      return;
    }
    var _that = this;
    var postData = {
      mallid: getApp().globalData.mallId,
      aid: this.data.id,
      pi: pi,
      ps: ps
    };
    this.setData({
      loading: true
    })
    common.invokeAPI(api.ApiRootUrl_Content + 'comment/GetCommentList', postData, {
      successCallback: function (res) {
        let commentList = res.d;
        if (commentList && commentList.length > 0) {
          if (commentList.length < ps) {
            over = true;
          }
          for (var i in commentList) {
            commentList[i].cTime = _that.revertTime(commentList[i].CreateTime);
            let likeClass = "Siconv2-assist";
            if (_that.canLikeComment(commentList[i].ID)) {
              likeClass = "Siconv2-assist-o";
            }
            commentList[i].likeClass = likeClass;
            if (common.isNullOrEmpty(commentList[i].Avatar)) {
              commentList[i].Avatar = "https://i1-bms.cmsk1979.com/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png";
            } else {
              if (commentList[i].Avatar.toLowerCase().indexOf("http") > -1) {
                commentList[i].Avatar = commentList[i].Avatar.substr(commentList[i].Avatar.indexOf("//"));
              } else {
                commentList[i].Avatar = common.formatImgUrl(commentList[i].Avatar, 85, 85, 1, 100, '_raw');
              }
            }

            if (commentList[i].PhotoList != null && commentList[i].PhotoList.length > 0) {
              commentList[i].PhotoListBig = [];
              for (var n in commentList[i].PhotoList) {
                commentList[i].PhotoListBig.push(common.formatImgUrl(commentList[i].PhotoList[n]));
                commentList[i].PhotoList[n] = common.formatImgUrl(commentList[i].PhotoList[n], 88, 88, 1, 100, '_raw');
              }
            }
            commentListData.push(commentList[i]);
          }
          loading = false;
          pi++;
          _that.setData({
            commentListData: commentListData,
            over: over,
            loading: loading,
            pi: pi
          })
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
  commentLike: function (e) {
    // let isLogin = common.isLogin();
    // if (!isLogin) {
    //   let url = this.pageUrl;
    //   common.goAuthPage(url);
    //   return;
    // }
    let id = e.currentTarget.dataset.id;
    let commentListData = this.data.commentListData;
    for (var i in commentListData) {
      if (id == commentListData[i].ID) {
        if (commentListData[i].likeClass != "Siconv2-assist") {
          var _that = this;
          var postData = {
            mallid: getApp().globalData.mallId,
            aid: this.data.id,
            id: id
          };
          common.invokeAPI(api.ApiRootUrl_Content + 'comment/like', postData, {
            successCallback: function (res) {
              commentListData[i].LikeCount += 1;
              commentListData[i].likeClass = "Siconv2-assist";
              common.setCookie(id + "_CO_" + _that.getUid(), 1);
              _that.setData({
                commentListData: commentListData
              })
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
        return;
      }
    }
  },
  //回复时间
  revertTime: function (time) {
    var seconds = (new Date().getTime() - new Date(time.replace(/-/g, "/")).getTime()) / 1000;
    if (seconds < 60) {
      return "刚刚";
    }
    if (seconds > 60 && seconds <= 3600) {
      return parseInt(seconds / 60) + "分钟前";
    }
    if (seconds > 3600 && seconds <= 864e2) {
      return parseInt(seconds / 3600) + "小时前";
    }
    if (seconds > 864e2 && seconds <= 2592e3) {
      return parseInt(seconds / 864e2) + "天前";
    }
    if (seconds > 2592e3 && seconds <= 31104e4) {
      return parseInt(seconds / 2592e3) + "个月前";
    }

    return "N年前";
  },


  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    let isComment = this.data.isComment;
    if (isComment) {
      let detailData = this.data.detailData;
      if (detailData.ec) {
        this.setData({
          commentListData: [],
          over: false,
          loading: false,
          pi: 1
        })
        this.getCommentList();
      }
      isComment = false;
    }
    this.setData({
      isComment: isComment
    })
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () { },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () { },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    let detailData = this.data.detailData;
    if (detailData.ec) {
      this.getCommentList();
    }
  },

  //点击分享操作
  shareThis: function () {
    if (Object.keys(this.data.detailData).length == 0) return;
    this.setData({
      beginShare: true
    });
  },

  closepal: function () {
    this.setData({
      beginShare: false
    });
  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    this.closepal();
    var that = this;
    var shareTitle = "";
    var sharePhoto = "";
    if (!common.isNullOrEmpty(this.data.detailData.st)) {
      shareTitle = this.data.detailData.st
    } else {
      shareTitle = this.data.detailData.t
    }

    if (!common.isNullOrEmpty(this.data.detailData.sp)) {
      sharePhoto = this.data.detailData.sp
    } else {
      sharePhoto = this.data.detailData.p
    }
    let shareUrl = this.shareUrl;
    common.saAddEventArg({
      eventarg: 'dde311',
    });
    return {
      title: shareTitle,
      path: shareUrl, //"/views/shop/detail/detail?id=" + this.data.shopDetailData.ID + "&mallId=" + $mid,
      imageUrl: sharePhoto,
    }
  },
  onShareTimeline: function () {
    this.closepal();
    var shareTitle = "";
    var query = "changeMid=" + getApp().globalData.mallId
    if (!common.isNullOrEmpty(this.data.detailData.st)) {
      shareTitle = this.data.detailData.st
    } else {
      shareTitle = this.data.detailData.t
    }
    if (this.data.id) {
      query += '&id=' + this.data.id
    }
    if (this.data.t) {
      query += '&t=' + this.data.t
    }
    if (this.data.ispreview) {
      query += '&ispreview=' + this.data.ispreview
    }
    var pageUrl = encodeURIComponent(this.pageUrl);
    query += '&pageUrl=' + pageUrl
    common.saAddEventArg({
      eventarg: 'dde311',
    });
    return {
      title: shareTitle,
      query: query
    }
  }

}))
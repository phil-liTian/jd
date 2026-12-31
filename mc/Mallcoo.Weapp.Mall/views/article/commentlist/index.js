// views/article/commentlist/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

const app = getApp();

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    commentDetail: {},
    revertList: [],
    pi: 1,
    ps: 30,
    over: false,
    loading: false,
    isComment: false, //是否在写评论页写过评论判断是否刷新评论列表
    beginreply: false,
    placeholderTxt: "",
    inputValue: "",
    input: "",
    inputFocus: "false"
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    let aid = options.aid;
    let id = options.id;
    this.setData({
      aid: aid,
      id: id
    })
    this.getDetail()
  },
  getDetail: function() {
    var _that = this;
    let detailData = this.data.detailData;
    var postData = {
      mallid: getApp().globalData.mallId,
      id: this.data.id,
      aid: this.data.aid
    };

    common.invokeAPI(api.ApiRootUrl_Content +  'comment/GetCommentDetail', postData, {
      successCallback: function(res) {
        detailData = res.d;
        if (common.isNullOrEmpty(detailData.Avatar)) {
          detailData.Avatar = "https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png";
        } else {
          if (detailData.Avatar.indexOf("http") > -1) {
            detailData.Avatar = detailData.Avatar.substr(detailData.Avatar.indexOf("//"));
          } else {
            detailData.Avatar = common.formatImgUrl(detailData.Avatar, 85, 85, 1, 80);
          }
        }
        if (detailData.PhotoList != null && detailData.PhotoList.length > 0) {
          detailData.PhotoListBig = [];
          for (var i in detailData.PhotoList) {
            detailData.PhotoListBig.push(common.formatImgUrl(detailData.PhotoList[i]));
            detailData.PhotoList[i] = common.formatImgUrl(detailData.PhotoList[i], 88, 88, 1, 80);
          }
        }
        detailData.cTime = _that.revertTime(detailData.CreateTime);
        let likeClass = "Siconv2-assist";
        if (_that.canLikeComment(detailData.ID)) {
          likeClass = "Siconv2-assist-o";
        }
        detailData.likeClass = likeClass;
        _that.setData({
          detailData: detailData
        })
        //加载回复
        _that.getRevertList();
      },
      errorCallback: function(res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
  },

  imgPreview: function (e) {
    common.imgPreview(e);
  },

  getRevertList: function () {
    let pi = this.data.pi;
    let ps = this.data.ps;
    let over = this.data.over;
    let loading = this.data.loading;
    let revertList = this.data.revertList;
    if (over || loading) {
      return;
    }
    var _that = this;
    var postData = {
      mallid: getApp().globalData.mallId,
      aid: this.data.aid,
      pid: this.data.id,
      pi: pi,
      ps: ps
    };
    this.setData({
      loading: true
    })
    common.invokeAPI(api.ApiRootUrl_Content +  'comment/GetRevertList', postData, {
      successCallback: function (res) {
        let list = res.d;
        if (list && list.length > 0) {
          if (list.length < ps) {
            over = true;
          }
          if(pi == 1){
            revertList = []
          }
          for (var i in list) {
            revertList.push(list[i]);
          }
          loading = false;
          pi++;
          _that.setData({
            revertList: revertList,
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

  //回复时间
  revertTime: function(time) {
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
  getUid: function() {
    return common.getCookie("_uid") || "";
  },

  canLikeComment: function(id) {
    return common.getCookie(id + "_CO_" + this.getUid()) != 1;
  },
  commentLike: function(e) {
    let isLogin = common.isLogin();
    if (!isLogin) {
      let url = this.pageUrl;
      common.goAuthPage(url);
      return;
    }
    let id = e.currentTarget.dataset.id;
    let detailData = this.data.detailData;
    if (detailData.likeClass != "Siconv2-assist") {
      var _that = this;
      var postData = {
        mallid: getApp().globalData.mallId,
        aid: this.data.aid,
        id: id
      };
      common.invokeAPI(api.ApiRootUrl_Content +  'comment/like', postData, {
        successCallback: function(res) {
          detailData.LikeCount += 1;
          detailData.likeClass = "Siconv2-assist";
          common.setCookie(id + "_CO_" + _that.getUid(), 1);
          _that.setData({
            detailData: detailData
          })
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    }
  },

  getUid: function () {
    return common.getCookie("_uid") || "";
  },

  comment: function (e) {
    let isLogin = common.isLogin();
    if (!isLogin) {
      let url = this.pageUrl;
      common.goAuthPage(url);
      return;
    }
    let uid = e.currentTarget.dataset.uid;
    if(uid == this.getUid()){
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
    let name = e.currentTarget.dataset.name;
    this.setData({
      placeholderTxt: "回复" + name,
      pid: id,
      tn: tn,
      beginreply: true,
      inputFocus: true
    })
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
      aid: this.data.aid,
      pid: this.data.pid,
      tn: this.data.tn
    }
    common.invokeAPI(api.ApiRootUrl_Content +  'comment/AddComment', postData, {
      successCallback: function (res) {
        if (res != null && res.m == 1) {
          
          that.setData({
            placeholderTxt: "",
            beginreply: false,
            inputFocus: false,
            input: "",
            pi: 1,
            over: false,
            loading: false,
          })
          that.getRevertList();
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

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {},

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {
    let isComment = this.data.isComment;
    if (isComment){
      this.setData({
        revertList: [],
        pi: 1,
        over: false,
        loading: false,
        isComment: false
      })
      this.getRevertList()
    }
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {},

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {},

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {},

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {
    this.getRevertList();
  },

}))
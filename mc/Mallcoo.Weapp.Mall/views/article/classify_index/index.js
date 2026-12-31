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
    pi: 1,
    ps: 20,
    over: false,
    loading: false,
    hasLoadingText: true,
    hasNoDataText: false,
    articleData: {}
    },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    let cid = options.cid;
    if (!common.isNullOrEmpty(cid)) {
      this.setData({
        cid: cid
      })
    }
    let scid = options.scid;
    if (!common.isNullOrEmpty(scid)) {
      this.setData({
        scid: scid
      })
    }
    let showArt = options.showart;
    if (!common.isNullOrEmpty(showArt)) {
      this.setData({
        showArt: showArt
      })
    }
    this.getArticleList();
  },

  /**
 * 获取文章列表数据
 */
  getArticleList: function () {
    let that = this;
    let over = this.data.over;
    let loading = this.data.loading;
    if (over || loading) {
      return;
    }
    let articleData = this.data.articleData;
    let cid = this.data.cid;
    let scid = this.data.scid;
    let pi = this.data.pi;
    let ps = this.data.ps;
    let showArt = this.data.showArt;
    let postData = {};
    postData.mallid = getApp().globalData.mallId;
    postData.cid = cid;
    postData.scid = scid;
    postData.pi = pi;
    postData.ps = ps;
    postData.showArt = showArt;
    loading = true;
    this.setData({
      loadText: "加载中"
    })
    common.invokeAPI(api.ApiRootUrl_Content + 'article/GetList', postData, {
      successCallback: function (res) {
        let list = res.d.l;
        let length = res.d.l.length;
        let c = res.d.c;
        if (common.isNullOrEmpty(articleData.l)) {
          articleData.l = []
        }
        articleData.c = c;
        articleData.c.p = common.formatImgUrl(articleData.c.p, 750, 380, 1, 80, 'jpg');
        for (var i in list) {
          if (c.com == 0 || c.com == 1) {
            list[i].img = common.formatImgUrl(list[i].p, 684, 347, 1, 80, 'jpg');
          } else if (c.com == 2) {
            if (common.isNullOrEmpty(list[i].ps)) {
              list[i].img = common.formatImgUrl(list[i].p, 150, 150, 1, 80, 'jpg');
            } else {
              list[i].img = common.formatImgUrl(list[i].ps, 150, 150, 1, 80, 'jpg');
            }
          } else if (c.com == 3) {
            if (common.isNullOrEmpty(list[i].pm)) {
              list[i].img = common.formatImgUrl(list[i].p, 330, 205, 1, 80, 'jpg');
            } else {
              list[i].img = common.formatImgUrl(list[i].pm, 330, 205, 1, 80, 'jpg');
            }
          }
          articleData.l.push(list[i]);
        }
        if (c.com == 3) {
          articleData.ltemp = articleData.l;
        }    
        if (length < ps) {
          over = true;
          if (articleData.l.length == 0 && pi==1) {
            that.setData({
              hasNoDataText: true,
              hasLoadingText: false
            })
          }
          that.setData({
            loadText: "以上为全部"
          })
        }
        pi++;
        loading = false;
        that.setData({
          articleData: articleData,
          loading: loading,
          over: over,
          pi: pi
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

  splitArr(array) {
    var result = new Array(2);
    result[0] = [];
    result[1] = [];
    for (var i in array) {
      if (i % 2 == 0) {
        result[0].push(array[i])
      } else {
        result[1].push(array[i])
      }
    }
    return result
  },


  gotoDetail: function (e) {
    let id = e.currentTarget.dataset.id;
    let olu = e.currentTarget.dataset.olu;
    let iol = e.currentTarget.dataset.iol;
    let url;
    if (iol) {
      url = olu;
    } else {
      url = this.domain + "a/content/" + getApp().globalData.mallId + "/article/detail?id=" + id + "&t=" + this.data.title;
    }
    common.goRoutePage(url);
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {},

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {},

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
    this.getArticleList();
  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function() {
    let shareUrl = this.shareUrl;
    return {
      title: this.data.articleData.c.t,
      path: shareUrl,
    }
  },
  onShareTimeline: function () {
    return {
      title: this.data.articleData.c.t,
    }
  }

}))

// pages/article/index.js
import gmstools from '../../gmstools.js';
const app = getApp();
Page({
  tag_id: '',
  data: {
    show_content: false,
    isBack: true,
    isHome: false,
    x: 0,
    y: 0,
    html: ""
  },
  onLoad(options) {
    var that = this;
    this.tag_id = options.tag;
    if (options.hasOwnProperty('tag')) {
      wx.showLoading({
        title: '加载中...',
      });
      gmstools.getArticle(this.tag_id, {
        success(res) {
          that.setData({
            title: res.title,
            html: res.desc.replace(/<img/g, '<img style="width:100%" ')
          });
          wx.hideLoading();
        },
        fail(res) {
          console.log(res);
          wx.hideLoading();
        }
      });
    } else {
      wx.navigateBack();
    }
  }
})
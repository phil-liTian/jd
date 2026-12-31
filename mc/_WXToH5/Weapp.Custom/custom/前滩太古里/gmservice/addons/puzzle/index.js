const Puzzle = require("./puzzle.js");
import gmstools from '../../gmstools.js';
const app = getApp();
Page({
  tag: '',
  content: null,
  url: '',
   data: {
    show_content: false,
    isBack: true,
    isHome: false,
    imgPoints: [],
    imgUrl: '',
    WIDTH: 0,
    HEIGHT: 0,
    width: 0,
    height: 0,
    status: false,
    trans: 0,
    currentX: 0,
    currentY: 0,
    currentPX: 0,
    currentPY: 0,
    type0: 4
  },
  onLoad(options) {
    var that = this;
    if (!options.hasOwnProperty('tag')) {
      wx.navigateBack();
      return;
    }
    this.tag = options.tag;
    wx.showLoading({
      title: '加载中',
    });
    gmstools.init(app, {
      success(res) {
        console.log('GMS inited.');
        that.getContent();
      },
      fail(res) {
        gmstools.showMessage(res.msg, '');
      }
    });
  },
  getContent() {
    var that = this;
    gmstools.getContent(this.tag, {
      success(res) {
        that.content = JSON.parse(res.content.data);
        that.title = res.content.title;
        that.url = res.content.url;
        wx.hideLoading();
        that.setData({
          show_content: true,
          imgUrl: res.content.image,
        });
        new Puzzle(that, that.content.grids, 80);
      },
      fail(res) {
        gmstools.showMessage(res.msg, '');
      }
    });
  },
})
// 兼容async
// eslint-disable-next-line no-unused-vars
const regeneratorRuntime = getApp().globalData.regeneratorRuntime
const common = require('../../../../utils/common.js');
const master = require("../../../../utils/app/master.js");
const app = getApp();
const util = require("../../utils/util.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    pageTitle:'影院详情',
    cinemaData: {
      showPrdMsgCon: false,
      showPrdMsgBtn: false,
      dropDown: '',
      prdMsg: '展开阅读全文',

      commentListData: {}, //评论列表数据
    },
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options){
    
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {
    
    let that = this;
    that.getData()
    that.getCommentListData()
  },
  //获取电影院信息
  getData: async function() {
    let that = this;

    that.setPrdBtnStatus()
  },

  //设置查看商户简介按钮初始状态
  setPrdBtnStatus: function() {
    wx.createSelectorQuery()
      .select('#shopDesc')
      .boundingClientRect(rect => {
        if (rect && rect.height && rect.height > 330) {
          this.setData({
            showPrdMsgCon: true,
            showPrdMsgBtn: true,
            prdMsg: '展开阅读全文',
          })
        }
      })
      .exec()
  },

  //查看商户简介详情
  showPrdMsg: function() {
    if (this.data.showPrdMsgCon) {
      this.setData({
        showPrdMsgCon: false,
        prdMsg: '收起',
      })
    } else {
      this.setData({
        showPrdMsgCon: true,
        prdMsg: '展开阅读全文',
      })
    }
  },
  //获取评论列表
  getCommentListData: async function() {
    let that = this
  },
}))

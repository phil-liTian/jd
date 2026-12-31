const common = require("../../../utils/common.js");
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    list:{
      type:Array,
      value:{}
    },
    articleInfo:{
      type:Object,
      value:{}
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    
  },
  ready() {},
  /**
   * 组件的方法列表
   */
  methods: {
    gotoDetail(e) {
      let id = e.currentTarget.dataset.id;
      let olu = e.currentTarget.dataset.olu;
      let iol = e.currentTarget.dataset.iol;
      let url;
      if (iol) {
        url = olu;
      } else {
        url = getApp().globalData.domain + "a/content/" + getApp().globalData.mallId + "/article/detail?id=" + id + "&t=" + this.data.articleInfo.t;
      }
      common.goRoutePage(url);
    }
  },
})

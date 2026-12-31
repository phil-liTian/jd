// components/mc-statistics/mc-statistics.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    //wsk
    curentpage: {
      type: String,
      value: ''
    },

    // 是否有关联属性
    hasRef: {
      type: Boolean,
      value: false,
    },

    //团购ID等等相关ID
    signid: {
      type: Number,
      value: '',
    },

    //标题
    title: {
      type: String,
      value: '',
      observer: function(val1) {}
    },

    //商户id(电商详情使用，可不填)
    shopid: {
      type: Number,
      value: '',
    },
  },
  observers: {
    'curentpage': function (curentpage) {
      if (curentpage) {
        if (!this.data.hasRef) {
          this.data.pageDataReady = true
          const pageData = {
            curentpage,
            // signId: this.data.signid,
            // title: this.data.title,
            sid: this.data.shopid ? this.data.shopid : 0
          }
          this.pageDataIsReady(pageData)
        }
      }
    },
    'title': function (title) {
      if (title !== null && title !== undefined && title !== '') {
        if (this.data.hasRef) {
          if (this.data.signid !== null && this.data.signid !== undefined && this.data.signid !== '') { // 确保数据完整性：保证singid同时存在才进行数据埋点
            this.data.pageDataReady = true
            const pageData = {
              curentpage: this.data.curentpage,
              signId: this.data.signid,
              title,
              sid: this.data.shopid ? this.data.shopid : 0
            }
            this.pageDataIsReady(pageData)
          }
        }
      }
    },
  },

  pageLifetimes: {
    show: function() {
      this.data.hasSend = false;
      this.data.componentShow = true;
      var pageData = {
        curentpage: this.data.curentpage,
        signId: this.data.signid,
        title: this.data.title,
        sid: this.data.shopid ? this.data.shopid : 0
      };
      this.pageDataIsReady(pageData);
    },

  },

  /**
   * 组件的初始数据
   */
  data: {
    hasSend: false,
    pageDataReady: false,
    componentShow:false
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //执行pageData准备好的通知
    pageDataIsReady: function(data) {
      if (!this.data.pageDataReady || !this.data.componentShow || this.data.hasSend ) {
        return;
      }
      this.data.hasSend = true;
      setTimeout(function() {
        var common = require("../../utils/common.js");
        var pageData = data;
        common.saSetPageData(pageData);
      }, 100);
    },
  }
})
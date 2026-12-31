const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      // navigationBarHeight: app.globalData.statusBarHeight + 44,
      // windowHeight: app.globalData.windowHeight,
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      isShow: true,
      istaped: '0',
      loadText: '', //加载提醒文案
      loading: false, //是否开启加载
      ConsumeList: [],
      configValue: '',
      pageIndex: 1,
      pageSize: 10,
      over: false, //是否加载完成  true表示加载全部
      dataNone:"none",
      detailshref:app.globalData.domain + 'a/custom/'+app.globalData.mallId+'/Point/QueryConsumeDetails?tradeID='
    },
    // onPullDownRefresh: function() {
    //   var that = this
    //   that.getIntelligentToiletList()
    //   //需要对下拉高度进行判断
    //   wx.stopPullDownRefresh()
    // },

    //tab切换
    // tabexchange: function(e) {
    //   var that = this
    //   that.setData({
    //     istaped: e.currentTarget.dataset.index,
    //   })
    //   setTimeout(function() {
    //     that.setData({
    //       isShow: true,
    //     })
    //     that.getConsumeList()
    //   }, 800)
    // },
    onLoad: function() {
      var that = this;
      that.getConsumeList(true)
    },
    onReady: function () {
      // this.getConsumeList(true);
    },
    loadMore: function() {
        this.getConsumeList(false);   
    },

    //获取 消费记录
    getConsumeList: function(first) {//first:是否初次加载
      var that = this;
      if (that.data.loading) {
         return;
      }
      if (that.data.over) {
        return;
      } 
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      this.setData({
        loading: true,
        loadText: '正在加载中...'
      })
      if (first) //如果重新加载则初始化pageIndex=1；items=[]
      {
        that.setData({
          pageIndex: 1,
          ConsumeList: [],
          over: false,
          dataNone: "none"
        })
      }
      let postData = {
        MallID: app.globalData.mallId,
        UserID: common.getUid(),
        PageIndex: that.data.pageIndex,
        PageSize: that.data.pageSize,
      };

      common.invokeAPI(app.globalData.domain + 'api/custom/Point/QueryConsumeList', postData, {
        successCallback(res) {
          wx.hideLoading();

          let result=res.d.consumeHistoryList;
          let datalist=that.data.ConsumeList;
          that.data.dataNone='none';
          if (result==null||result.length==0) {
            if (that.data.pageIndex==1) {
              that.data.loadText='';
              that.data.dataNone='display';
            } else {
              that.data.loadText='空空如也哦...'
            }
            that.data.over=true;
          } else {
            datalist=datalist.concat(result);
            that.data.loadText='';
            if (result.length<that.data.pageSize) {
              that.data.loadText='以上为全部';
              that.data.over=true;
            }
          }
          // let resList = res.d.consumeHistoryList;         
          that.setData({
            pageIndex: that.data.pageIndex + 1,
            ConsumeList: datalist,
            over: that.data.over,
            loadText: that.data.loadText,
            loading: false,
            dataNone: that.data.dataNone
          })
          console.log(that.data.ConsumeList);
        },
        errorCallback() {
          that.setData({
            loading: false,
            over:true,
            loadText:'',
            dataNone:'display'
          })
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        }
      })
    }
  })
)

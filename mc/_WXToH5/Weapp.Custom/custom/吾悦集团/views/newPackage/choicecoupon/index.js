const master = require('../../../utils/app/master.js');
const common = require('../../../utils/common.js');
const app = getApp(), { domain, statusBarHeight, windowHeight } = app.globalData;


Page(master.build({
  data: {
    statusBarHeight: "",
    couponPostData:
    {
      // CategoryId: "2",
      Count: 10,
      MallId: getApp().globalData.mallId,
      PageIndex: 0,
      QueryCategory: false,
      QueryListType: false,
      DataSource: 10,
      TuanType:1
    },
    couponList: [],
    lastPage: false,
    loading: false, //加载状态   true表示加载中
    loadText: "",
    over: false
  },
  onLoad(options) {
    if(options&&options.cid){
      let couponPostData=this.data.couponPostData;
      couponPostData.CategoryId=options.cid
      this.setData({
        statusBarHeight,
        windowHeight,
        couponPostData:couponPostData
      });
      this.getCoupon()
    }else{
      this.setData({
        statusBarHeight,
        windowHeight,
        loading: false,
        loadText: '暂无数据',
        over:true
      })
    }
  },
  getCoupon: function () {
    let that = this
    if (that.data.loading || that.data.over) { //加载完成
      return;
    }
    that.setData({
      loading: true,
      loadText: '正在加载中...'
    })
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })
    common.invokeAPI(domain + 'api/tuan/Tuan/List', that.data.couponPostData, {
      successCallback: (res) => {
        wx.hideLoading();
        if (res && res.m == 1) {
          let resData = res.d;
          let tuans = res.d.Tuans;
          let couponList = that.data.couponList
          let couponPostData = that.data.couponPostData
          // let lastPage=that.data.lastPage
          if (tuans.length == 0) {
            if (couponPostData.PageIndex == 0) {
              that.setData({
                loading: false,
                loadText: '暂无数据',
                over:true
              })
            } else {
              that.setData({
                loading: false,
                loadText: "以上为全部",
                over:true
              })
            }
          } else {
            couponPostData.PageIndex += 1
            tuans.forEach(element => {
              element.img = common.formatImgUrl(element.BigImage, 160, 160, 0, 80)
              couponList.push(element)
            });
            if (tuans.length < couponPostData.Count) {
              that.setData({
                loading: false,
                loadText: "以上为全部",
                over:true
              })
            }
            that.setData({
              couponList: couponList,
              couponPostData: couponPostData,
              loading: false,
            })
          }
        }
      },
      errorCallback(err) {
      }
    }
    )
  },
  onReachBottom: function () {
    //if(!this.data.lastPage){
    this.getCoupon()
    //}
  },
  TuanDetail: function (e) {
    let tid = e.currentTarget.dataset.tid;
    let url = this.domain + "a/tuan/" + getApp().globalData.mallId + "/tuan/detail?tid=" + tid; //跳转链接;
    common.goRoutePage(url)
  }
}));
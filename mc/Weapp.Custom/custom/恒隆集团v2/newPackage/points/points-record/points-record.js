const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var $mid = getApp().globalData.mallId
const toThousands = require('../../../extra/utils.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight:  getApp().globalData.statusBarHeight + 44,
      obj: {},
      url: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/hl/pointshop?t=1',
      status: 0,
      PageIndex: 0,
      arr: [],
      isShow: false
    },
    getList() {
      let BeginDate = this.getDate()
      let that = this
      let data = {
        MallID: getApp().globalData.mallId,
        BeginDate: BeginDate,
        EndDate: '',
        OrderField: "PointDate",
        OrderType: "DESC",
        PageIndex: ++this.data.PageIndex,
        PageSize: 12,
        UID: common.getCookie('_uid'),
      }
      wx.showLoading({
        title: '加载中',
      })
      common.invokeAPI(getApp().globalData.domain + 'api/custom/hl/GetPointHistory', data, {
        successCallback(res)   {
          wx.hideLoading()
          if(res.d){
           that.setData({
             arr: that.data.arr.concat(that.handleData(res.d.PointRecords)),
             isShow: true,
           })
          }
        },
        errorCallback(err) {
          wx.hideLoading()
        }
      })
    },
    handleData(data) {
      data.map(item => {
        switch(item.OperationType){
          case 100000000: 
          item.name = '行为获赠';
          break;
          case 100000001: 
          item.name = '退单积分';
          break;
          case 100000002: 
          if(getApp().globalData.domain == 10208 || getApp().globalData.mallId == 10209 || getApp().globalData.mallId == 10232){
            item.name = '基础积分';
          }else{
            item.name = '购物积分';
          }
          break;
          case 100000003: 
          item.name = '促销积分';
          break;
          case 100000004: 
          item.name = '积分换礼';
          break;
          case 100000005: 
          item.name = '积分调整';
          break;
          case 100000006: 
          item.name = '取消换礼';
          break;
          case 100000007: 
          item.name = '积分过期';
          break;
          case 100000008: 
          item.name = '宽限期积分';
          break;
          case 100000009: 
          item.name = '宽限期积分过期';
          break;
          case 100000010: 
          item.name = '待审批';
          break;
          case 100000011: 
          item.name = '审批不通过';
          break;
          case 100000012: 
          item.name = '退单不同意返还';
          break;
          case 100000013: 
          item.name = '促销换礼(优惠分换礼)';
          break;
          case 100000014: 
          item.name = '促销换礼';
          break;
        }
        item.ChangePoint = toThousands.toThousands(item.ChangePoint)
        if(common.isNullOrEmpty(item.PointDate)){
          item.NewPointDate = ''
        }else{
          item.NewPointDate = common.dateFormat(item.PointDate, 'yyyy-MM-dd HH:mm:ss')
        }
      })
      console.log(data)
      return data
    },
    getDate() {
      var nowdate = new Date()
      nowdate.setMonth(nowdate.getMonth() - this.data.status);
      var y = nowdate.getFullYear();
      var m = nowdate.getMonth() + 1 < 9 ? '0' + (nowdate.getMonth() + 1) : nowdate.getMonth() + 1;
      var d = nowdate.getDate();
      var formatwdate = this.data.status == 0 ? '' : y+'-'+m+'-'+d;
      return formatwdate
    },
    
    changeStatus(e) {
      let status = e.currentTarget.dataset.index
      this.data.PageIndex = 0
      this.data.arr = []
      this.setData({
        status: status
      })
      this.getList()
    },
    onReachBottom() {
      this.getList()
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.getList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
    
  })
)

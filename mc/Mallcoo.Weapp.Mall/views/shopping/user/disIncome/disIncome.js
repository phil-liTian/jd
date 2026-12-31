const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js');
const api = require('../../../../utils/config/api.js');

Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      endtime: '',
      timedata: {},
      listdata: [],
      pi: 1,
      ps: 10,
      loadmsg: "加载中",
      loading: false,//加载状态
      dataNone: "none",
      _loadlist: true, //是否加载列表，如果列表已到达尾部，不需要再加载
      totalIncome: 0,//总收入
      allIncome:0,//总收入
      windowHeight: getApp().globalData.windowHeight ,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let nowdata = new Date()
      let months = nowdata.getMonth() + 1;
      this.setData({
        timedata: {
          year: nowdata.getFullYear(),
          month: months,
          timeDesName: `${nowdata.getFullYear()}年${months}月`,
          timeDes: `${nowdata.getFullYear()}-${months}`
        }
      })
      this.data.endtime = this.data.timedata.timeDesName
      this.getlist(true)
      this.getListHeight();
    },
    changedate(e) {
      let self = this;
      let value = e.detail.value
      let years = value.split('-')[0]
      let months = value.split('-')[1]
      self.data.timedata.timeDesName = `${years}年${months}月`
      self.data.timedata.timeDes = `${years}-${months}`
      self.data.timedata.year = years
      self.data.timedata.month = months;
      if (!common.isNullOrEmpty(value)) {
        self.setData({
          pi: 1,
          listdata: [],
          loadmsg: "加载中",
          loading: false,//加载状态
          dataNone: "none",
          _loadlist: true, 
          timedata: self.data.timedata
        })
        //self.getListHeight()
        self.getlist(true)
      }
    },
    getListHeight() {
      let self = this
      wx.createSelectorQuery()
        .in(self)
        .select('#box')
        .boundingClientRect(rect => {
          self.setData({
            windowHeight : getApp().globalData.windowHeight - ( rect.top + rect.height)
          })
         
        }).exec()
      
     
    },
    getlist: function (first) { //first:是否初次加载
      let self = this;
      if (!this.data._loadlist) {
        return
      }
      var postData = {
        _mid: getApp().globalData.mallId,
        pi: self.data.pi,
        ps: self.data.ps,
        year: self.data.timedata.year,
        month: self.data.timedata.month,
      };
      this.setData({
        loading: true
      });

      var url = `${api.ApiRootUrl_Shopping}Distribution/DOrderDetailList?_mid=${getApp().globalData.mallId}&pi=${self.data.pi}&ps=${self.data.ps}&year=${self.data.timedata.year}&month=${self.data.timedata.month}` ;
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          var list = null;//订单List
          if (res != null && res.d != null)
            list = res.d.DisOrderDetails;
          self.setData({
            totalIncome: res.d.PeriodTotalIncome,
            allIncome: res.d.TotalIncome
           })
          if (list == null || list.length <1) {
            let loadmsg;
            let dataNone = "none";
            if (first) {
              loadmsg = "";
              dataNone = "display";
            } else {
              loadmsg = "以上为全部";
            }
            self.setData({
              _loadlist: false,
              loadmsg: loadmsg,
              dataNone: dataNone
            })
          } else {
            let loadmsg;
            let dataNone = "none";
            if (list.length == 0) {
              if (first) {
                loadmsg = "";
                dataNone = "display";
              } else {
                loadmsg = "以上为全部";
              }
              self.setData({
                loadmsg: loadmsg,
                dataNone: dataNone,
              })
            } else {
              if (list.length < self.data.ps) {
                self.setData({
                  _loadlist: false,
                  loadmsg: "以上为全部",
                })
              }
              self.data.pi += 1;
              self.handel(list);
              
            }
          }
          
          self.setData({
            loading: false,
            pi: self.data.pi
          })
        },
        errorCallback: function (err) {
          common.showToast(err.e);
          self.setData({
            loadmsg: "",
            dataNone: "display",
            _loadlist: false,
          })
        }
      })

    },
    handel(data) {
      let self = this;
      // var bindButton = false;
      var list = self.data.listdata;
      var itemlist = data;
      itemlist.forEach((item) => {
        item.CreateTime = common.isNullOrEmpty(item.CreateTime) ? '' : item.CreateTime.substring(0, 18)
        item.CreateTimeNew = common.dateFormat(item.CreateTime, 'MM月dd日 HH:mm')
        list.push(item);
      })

      self.setData({
        listdata: list
      })

    },
    loadMore: function () {
      this.getlist(false);
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {

    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {

    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {

    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {

    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {

    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return {
        path: this.shareUrl
      }
    }
  }))
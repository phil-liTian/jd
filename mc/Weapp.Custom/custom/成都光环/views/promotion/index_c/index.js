// views/integral/index/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');


Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    PageIndex:0,
    PageSize:10,
    hdpic: '',//头图
    monthlist: [
      {
        txt1: '一月',
        txt2: 'Jan',
        txt3: '1',
      },
      {
        txt1: '二月',
        txt2: 'Feb',
        txt3: '2',
      },
      {
        txt1: '三月',
        txt2: 'Mar',
        txt3: '3',
      },
      {
        txt1: '四月',
        txt2: 'Apr',
        txt3: '4',
      },
      {
        txt1: '五月',
        txt2: 'May',
        txt3: '5',
      },
      {
        txt1: '六月',
        txt2: 'Jun',
        txt3: '6',
      }
    ],
    localData: {
      //一级分类ID
      oneID: -1,
      //二级分类ID
      twoID: -1,
      //活动时间：0：全部时间 1：今天 2：明天 3：后台 4：本周六 5：本周日
      timeType: 0,
      //是否需要报名 null：不限制 true:需要 false：不需要
      isNeedSign: null,
      //排序 1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;
      orderField: 1,
    },
    isOver: false, //是否结束加载数据（正常）
    loading: false, //加载状态
    activityListJson: {
      PromotionModelList: [] //列表数据
    }, //活动列表
    isshowtime:true,
    startDate:'',
    endDate:'',
    IsUseTimePeriod:false,
    curtab:null,
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

  },

  // 获取头图
  gethdpic () {
    var postData = {
      MallID: getApp().globalData.mallId,
      configNo: '210',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
      successCallback: (res) => {
        if (res?.d) {
          let hdpic = this.data.hdpic
          let result = res.d.data[0].elementList
          let pic = result[0].property.module1ele0.value
          hdpic = common.formatImgUrl(pic, 750, 446, 1, 100)
          this.setData({
            hdpic,
          })
        }
      },
      errorCallback: (res) => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },

  /**
   * 获取活动列表数据
   */
  getActivList (isFirst) {
    let that = this;
    let isLookBackShow = this.data.isLookBackShow;
    let isOver = this.data.isOver;
    if (isOver) {
      return
    } ////有效期数据加载完
    let PageIndex = this.data.PageIndex;
    PageIndex++;
    this.setData({
      loading: true,
      PageIndex: PageIndex,
      hasNoDataText: false,
      hasLoadingText: true,
      loadText: "正在加载中..."
    })
    let postData = {};
    postData.MallID = getApp().globalData.mallId;
    postData.Type = 1;
    postData.shopID = null;
    postData.CategoryID = this.data.localData.oneID;
    postData.SubCategoryID = this.data.localData.twoID == 0 ? null : this.data.localData.twoID;
    postData.PageIndex = this.data.PageIndex;
    postData.PageSize = this.data.PageSize;
    postData.OrderField = this.data.localData.orderField;
    postData.timeType = this.data.localData.timeType;
    postData.isNeedSign = this.data.localData.isNeedSign;
    postData.dataType = 0;
    postData.KeyWord = this.data.txtInput;
    postData.SearchType = 0;
    postData.IsUseTimePeriod = this.data.IsUseTimePeriod;
    postData.StartTime = this.data.startDate;
    postData.EndTime = this.data.endDate;

    console.log('postData',postData)
    common.invokeAPI('https://huiapi.mallcoo.cn/Customized/GetActList', postData, {
      successCallback: (res)=> {
        let result = res.d;
        var proList = result.GHGetActivityItems ? result.GHGetActivityItems : [];
        let activityListJson = that.data.activityListJson;
        if (isFirst) {
          activityListJson.PromotionModelList = [];
        }
        
        if (proList.length == 0) {
          if (!isLookBackShow) {
            activityListJson.PromotionModelList = [];
            that.setData({
              hasNoDataText: true,
              hasLoadingText: false,
              activityListJson:activityListJson,
            })
            return;
          }
        }
        if (proList && proList.length > 0) {
          for (var i in proList) {
            let version = proList[i].Version;
            proList[i].href = that.domain + "a/hui/" + getApp().globalData.mallId + "/activity/detailV2?id=" + proList[i].ID;
            proList[i].Img = common.formatImgUrl(proList[i].Img, 270, 278, 1, 100, '_raw');

            proList[i].captiontime = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd');
            let status = proList[i].Status;
            if (status == 1) {
              proList[i].flag = 'flag2';
            } else if (status == 2) {
              proList[i].flag = 'flag1';
            } else if (status == 3) {
              proList[i].flag = 'flag3';
            }
            activityListJson.PromotionModelList.push(proList[i]);
          }
        }
        if (proList.length < that.data.PageSize) {
          that.setData({
            isOver: true
          })
          if (!isLookBackShow) {
            that.setData({
              hasNoDataText: false,
              hasLoadingText: true,
              loadText: "以上为全部"
            })
          }
        }
        that.setData({
          loading: false,
          activityListJson: activityListJson,
          triggred: false
        })
        // 需加载往期 + 有效期活动数据 + 往期未加载完
        if (isLookBackShow && that.data.isOver && !that.data.isOldOver) {
          that.setData({
            PageIndex: 1,
          })
          that.getActivOldList(isFirst);
        }
      },
      errorCallback: (res)=> {
        that.setData({
          triggred: false
        })
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
  },

  //点击所有活动
  resetlist(){
    this.setData({
      PageIndex:0,
      isOver: false,
      startDate:'',
      endDate:'',
      IsUseTimePeriod:false,
    })
    this.getActivList(true)
  },

  //切换月份
  changemonth(e){
    let idx = e.currentTarget.dataset.index
    let startDate = this.data.startDate
    let endDate = this.data.startDate
    const year = new Date().getFullYear();
    const month = this.data.monthlist[idx].txt3;
    const daysInMonth = this.getDaysInMonth(year, month);
    console.log(`Year: ${year}, Month: ${month}, Days in Month: ${daysInMonth}`);
    if(idx<9){
      startDate = `${year}-0${month}-01T00:00:00`
    }else{
      startDate = `${year}-${month}-01T00:00:00`
    }
    endDate = `${year}-${month}-${daysInMonth}T00:00:00`
    
    
    console.log('startDate',startDate,'endDate',endDate)
    this.setData({
      startDate,
      endDate,
      IsUseTimePeriod:true,
      curtab:idx,
      PageIndex:0,
      isOver: false,
    })
    this.getActivList(true)
  },

  getDaysInMonth(year, month) {
    // 利用 Date 对象来获取下一个月的第一天的日期，减去一天就是当前月的最后一天
    return new Date(year, month, 0).getDate();
  },

  //查看更多日期
  showmore () {
    let monthlist = this.data.monthlist
    let arr = [{
      txt1: '七月',
      txt2: 'Jul',
      txt3: '7',
    },
    {
      txt1: '八月',
      txt2: 'Aug',
      txt3: '8',
    },
    {
      txt1: '九月',
      txt2: 'Sep',
      txt3: '9',
    },
    {
      txt1: '十月',
      txt2: 'Oct',
      txt3: '10',
    },
    {
      txt1: '十一月',
      txt2: 'Nov',
      txt3: '11',
    },
    {
      txt1: '十二月',
      txt2: 'Dec',
      txt3: '12',
    },]
    monthlist.push(...arr)
    this.setData({
      monthlist,
      isshowtime:false,
    })
  },
  // 键盘输入触发
  bindinput(e) {
    var txtInput = e.detail.value
    let ishow = true
    var cancleName = '取消'
    if (txtInput) {
      ;(ishow = false), (cancleName = '搜索')
    }
    this.setData({
      txtInput: txtInput,
      cancleName: cancleName,
    })
  },

  //清空搜索内容
  clearSearch: function() {
    this.setData({
      txtInput: '',
      "activityListJson.PromotionModelList": [],
      PageIndex: 0,
      isOver: false,
    })
    this.getActivList(true)
  },

  //查询关键字
  searchlist(){
    this.setData({
      "activityListJson.PromotionModelList": [],
      PageIndex: 0,
      isOver: false,
    })
    this.getActivList(true)
  },

  /**
   * 页面上拉触底事件的处理函数
   */
  loadMore: function() {
    let loading = this.data.loading;
    if (!loading){
      this.getActivList(false);
    }
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.gethdpic()
    this.getActivList(true)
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
}))
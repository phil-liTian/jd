const master = require('../../../utils/app/master.js');
const common = require('../../../utils/common.js');
const app = getApp(),
  { statusBarHeight, windowHeight,domain } = app.globalData;
//默认数据类型
const dataAttrObj = {
  statusBarHeight: "",
  windowHeight:"",
  tabIndex:0,
  levelList:[],
  tabsData:[{
    name:'获得幸福成长值'
  },{
    name:"幸福成长值明细"
  }],
  hapDetailsHeight:'',
  persent:'',
  levelIndex:'',
  pageInfo:{
    pageIndex:1,
    pageSize:10
  },
  ruleInfo:{},
  pointList:[],
  isLastPage:false,
  dataNone:'none',
  loadMsg:'加载中',
  maxvalue:'',
  levelS:[{min:1,max:200,level:1},{min:201,max:600,level:2},{min:601,max:1200,level:3},{min:1201,max:2000,level:4},{min:2001,max:10000,level:5}],
}

Page(master.build({
  data: JSON.parse(JSON.stringify(dataAttrObj)),

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      statusBarHeight,
      windowHeight
    });
    this._queryRuleDesc()
    this._queryPointList()
  },
  _queryRuleDesc () {
    const data = {
			MallId: getApp().globalData.mallId
		};
    common.invokeAPI(`${domain}api/customv2/WuYue/RuleDesc`,data,{
      successCallback:(res) => {
        if (res != null && res.d != null ) {
          const levelList = res.d.happinesses.filter(item => item.isUpAndDownGrade)
          this.setData({
            ruleInfo:res.d,
            levelList
          })
          const happinessValue = res.d.happinessValue;
          const maxvalue =  levelList[levelList.length-1].maxHappinessValue;
          let persent = happinessValue / levelList[levelList.length-1].minHappinessValue
          console.log('persent',persent)
            if (persent>=1) {
              persent = '100%'
            } else {
              persent = persent * 100 + '%'
            }
           this.setData({
            persent,
            maxvalue
           })
           let index = levelList.findIndex(item => item.maxHappinessValue>=happinessValue)
           console.log('index111',index)
           if (index == -1) {
            this.setData({
              levelIndex:levelList.length-1
            })
           } else {
            this.setData({
              levelIndex:index
            })
           }
        }

      },
      errorCallback:(err) => {
        common.showToast(err.e);
      } 
    })
  },


  _queryPointList () {
    const data = {
      pageInfo:this.data.pageInfo,
      MallId: getApp().globalData.mallId
    }
    common.invokeAPI(`${domain}api/customv2//WuYue/GetHappinessRecord`,data,{
      successCallback:(res) => {
        if (res != null && res.d != null ) {
          const list = res.d;
          if (list.length == 0) {
            this.setData({
              loadMsg:'',
              dataNone: "block"
            })
          } else {
            const isLastPage = res.last;  
            if (isLastPage) {
              this.setData({
                loadMsg:'以上为全部'
              })
            } else {
              this.setData({
                loadMsg:'加载中'
              })
            }
            this.setData({
              pointList:[...this.data.pointList,...list],
              isLastPage,
              dataNone:'none'
            })
          }
        }  else {
          this.setData({
            loadMsg:'',
            dataNone: "block"
          })
        }
      },
      errorCallback:(err) => {
        common.showToast(err.e);
      }
    })

  },
  _loadMore () {
    const {isLastPage} = this.data;
    console.log('isLastPage',isLastPage)
    if (isLastPage) {
      return
    } else {
      this.data.pageInfo.pageIndex++
      this._queryPointList()
    }
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    let self = this;
    wx.createSelectorQuery()
    .select('.topWrap')
    .boundingClientRect(res1 => {
     
      wx.createSelectorQuery()
        .select('.tabs')
        .boundingClientRect(res => {
          self.setData({
            hapDetailsHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44) - res1.height - res.height-53,
          })
        })
        .exec()
    })
    .exec()
    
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
  handleTap (e) {
    const index = e.currentTarget.dataset.index;
    this.setData({
      tabIndex:index
    })
  }


}));
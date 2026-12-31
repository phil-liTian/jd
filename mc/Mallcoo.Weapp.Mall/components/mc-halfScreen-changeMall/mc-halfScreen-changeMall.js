// components/mc-half-screen/mc-half-screen.js

const common = require("../../utils/common")
const changeMall = require('../../utils/app/changeMall.js')

const apiHomeDomain = `${getApp().globalData.domain}api/home/`
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
    },
    changeMallData: {
      type: Object,
      value: {},
      observer: function (val) {
        if(val!=null&&val.isShowModal==true){
          this.getMallByMallID();
          this.getMallList(val.nearByArr);
        }
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _changeMallData: {},
    isShow:false,
    curMallName:'',
    curMallAddress:'',
    curMallDistance:'',
    curIsChecked:true,//当前选中的商场
    cliIsChecked:false,
    mallList: [], //商场列表
    checkIndex: 0,//选中的商场index
    mallData: {}, //选中的商场
  },

  // ready:function(){
  //   this.getMallByMallID();
  // },

  // pageLifetimes: {
  //   show: function () {
  //     this.getMallByMallID();
  //   }
  // },

  /**
   * 组件的方法列表
   */
  methods: {
    stopTouchMove: function () { return },
    //获取当前商场的相关信息
    getMallByMallID(){
      let that = this
      let postData = {
        ID: getApp().globalData.mallId,
      }
      common.invokeAPI(apiHomeDomain+"/Mall/Get",postData,{
        successCallback:res=>{
          if(res.d!=null){
            let loc_res=getApp().globalData.location;
            const latitude = loc_res.latitude;
            const longitude = loc_res.longitude;
            let _curMallDistance = common.getDistance(latitude, longitude, res.d.Location.latitude, res.d.Location.longitude);
            that.setData({
              curMallName:res.d.Name,
              curMallAddress:res.d.City+res.d.District+res.d.Address,
              curMallDistance:Math.round(_curMallDistance*1000)
              //curMallDistance:Math.round(changeMall.params.nearBy.minDistance)
            })
          }
        }
      })
    },
    //获取距离最近的三个集团商场
    getMallList(val){
      let that = this
      that.setData({
        mallList:val
      })
    },
    selectMall: function (e) {
      var index = e.currentTarget.dataset.index;
      let mallList = this.data.mallList;
      var _mallData = {};
      for (var i in mallList) {
        if (index == i) {
          mallList[i].isChecked = true
          _mallData = mallList[i]
        } else {
          mallList[i].isChecked = false
        }
      }
      this.setData({
        checkIndex: index,
        mallList: mallList,
        mallData: _mallData,
        curIsChecked:false,
      })
      // if(mallData.Bonus == 0){
      //   this.setData({
      //     isExcess : true
      //   })
      // }
    },
    submitMall:function(){ 
      let that = this;
      that.setData({
        isShow: false,
      })
      let mid = that.data.mallData.MallId || getApp().globalData.mallId;
      getApp().setMallId(mid)
      common.setCookie('selectMallId', mid)
      common.goHomePage('reLaunch')
      //that.triggerEvent("AcceptLoacationCallBack")
    },
    closeMalls:function(){
      this.setData({
        isShow:false
      })
    }
  }
})
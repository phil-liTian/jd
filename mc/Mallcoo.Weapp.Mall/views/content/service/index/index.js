// views/content/service/index/index.js
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');
const { slice, find } = require("../../../../utils/route/shop.js");

const app = getApp();

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    svLists: [],//业态列表
    svData: [],//详细信息
    svDataFloorList: [],//初始化的具体地理信息
    scrollLeft: 0,
    itemID: 0,//业态id
    hasNoDataText: false,//暂无数据
    allTopFloorListChecked: true,//楼层全部高亮
    curBlockID: 0, //当前显示的街区id
    sidebarHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
    topValue: getApp().globalData.statusBarHeight + 44
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    //获取页面高度用于scroll分页加载
    let self = this;
    this.setData({
      svLists: [],
      itemID: options.convenienceId ? options.convenienceId : 0
    })
   
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getList();
  },

  //获取左边类别列表
  getList: function () {
    let self = this;
    common.invokeAPI(api.ApiRootUrl_Content + "Common/GetMallServiceModules", { "MallID": getApp().globalData.mallId }, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var list = res.d;
          var curItemIdIndex = 0
          if(list && Array.isArray(list)) {
            list.forEach((item, index) => {
              let arrdata = item;
              let img = common.formatImgUrl(arrdata.Icon, 106, 106, 3, 100, 'png');
              arrdata.Icon = img;
              console.log(arrdata.ItemID, self.data.itemID)
              if (index == 0 && self.data.itemID == 0) {
                curItemIdIndex = index
                arrdata.isChecked = true;
              } else if(arrdata.ItemID == self.data.itemID) {
                curItemIdIndex = index
                arrdata.isChecked = true;
              }else {
                arrdata.isChecked = false;
              }
              list[index] = arrdata;
            })
          }
          self.setData({
            svLists: list,
            itemID: list.length > 0 ? list[curItemIdIndex].ItemID : 0
          })
          
          self.gotoDetail();
        }
      }, errorCallback: function (res) {
        if (res.Code == 320) { common.goAuthPage(this.pageUrl); return false; }
        common.showToast(res.e);
      },

    })
  },
  //显示服务详情
  gotoDetail: function (e) {
    let self = this;
    let itemID = 0;
    if (typeof e === 'undefined') {
      itemID = self.data.itemID;
    } else {
      itemID = e.currentTarget.dataset.svid;
    }
    
    //修改左侧类别选中项的属性值
    let svLists = self.data.svLists;
    for (let i = 0; i < svLists.length; i++) {
      var arrdata = svLists[i];
      if (itemID == arrdata.ItemID) {
        arrdata.isChecked = true;
      } else {
        arrdata.isChecked = false;
      }
      svLists[i] = arrdata;
    }
    self.setData({
      svLists: svLists,
      allTopFloorListChecked: true
    })
    //获取当前业态下的所有楼层信息
    common.invokeAPI(api.ApiRootUrl_Content + "Common/GetMallModuleItem", { "MallID": getApp().globalData.mallId, "ItemID": itemID }, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          let item = res.d;
          //修改选中街区的属性
          let bindex = 0;
          let bid = 0;
          let topBlockModels = item.BlockModels;
          for (let i = 0; i < topBlockModels.length; i++) {
            if (bindex == i) {
              bid = topBlockModels[i].ID
              topBlockModels[i].isChecked = true;
              item.FloorItems = topBlockModels[i].FloorItems;
              // self.setData({
              //   curBlockIndex: bindex
              // })
            } else {
              topBlockModels[i].isChecked = false;
            }
          }
          item.BlockModels = topBlockModels;
          if (item.IsUseBlock) {
          }
          //拼接电话号码
          let strPhoneArr = item.ServiceLineItems.map(item => {
            // 移除CallNum中的所有连字符
            return item.CallNum.replace(/-/g, '');
          }).join(',');
          item.strPhoneArr = strPhoneArr;
          let floorList = item.IsUseFloor ? item.LocationItems.sort((a, b) => a.FloorID - b.FloorID) : [];
          floorList = self.dealFloorListData(floorList);
          item.floorList = floorList.length > 0 ? floorList.filter(a => a.BlockID == bid) : [];
          item.Photo = !common.isNullOrEmpty(item.Photo) ? common.formatImgUrl(item.Photo, 640, 300, 1) : '';
          item.Icon = common.formatImgUrl(item.Icon, 106, 106, 3, 100, 'png')
          item.RelatedServiceContent = item.RelatedServiceType == 2 ? common.formatImgUrl(item.RelatedServiceContent, 640, 300, 1) : item.RelatedServiceContent;
          self.setData({
            curBlockID:bid,
            svData: item,
            itemID: itemID,
            svDataFloorList: floorList
          })
          console.log(item)
        }
      }, errorCallback: function (res) {
        if (res.Code == 320) { common.goAuthPage(this.pageUrl); return false; }
        common.showToast(res.e);
      },

    })
  },
  //处理公共设施地理位置数据
  dealFloorListData: function (locations) {
    // 辅助对象，用于跟踪每个FloorID的出现次数
    const floorIDCount = {};
    // 遍历数组，为具有相同FloorID的第二条数据添加isHideFloorID属性
    if (!!locations) {
      return locations.map(item => {
        //地图的URL
        if (item.IsHasLocationInfo) {
          item.mapUrl = getApp().globalData.domain + 'a/map/' + getApp().globalData.mallId + '/shop/p0#p=p1&mode=shop&fid=' + item.FloorID + '&searchType=3&searchVal=' + item.ShopID
        }else if(item.ShopID == 0) {
          item.mapUrl = getApp().globalData.domain + 'a/map/' + getApp().globalData.mallId + '/shop/p0#p=p1&mode=shop&fid=' + item.FloorID + '&searchType=0&searchVal=' + item.Facility
        }
        // 如果当前FloorID未出现过，初始化计数为1 ShopID
        if (!floorIDCount[`${item.BlockID}-${item.FloorID}`]) {
          floorIDCount[`${item.BlockID}-${item.FloorID}`] = 1;
          return item;
        } else {
          // 如果FloorID已出现过，增加计数
          floorIDCount[`${item.BlockID}-${item.FloorID}`] += 1;
          // 当计数为2时，表示这是第二次出现，添加isHideFloorID属性
          if (floorIDCount[`${item.BlockID}-${item.FloorID}`] >= 2) {
            return { ...item, isHideFloorID: true };
          } else {
            return item;
          }
        }
      });
    } else {
      return null;
    }
  },
  //点击街区显示该街区所有楼层及设施
  gotoBlockDetail: function (e) {
    let self = this;
    let bindex = 0;//街区index
    let bid = 0;
    let fid = 0;
    let curData = self.data.svData;
    let curFloorList = self.data.svDataFloorList;
    if (typeof e === 'undefined') {

    } else {
      bindex = e.currentTarget.dataset.bindex;
      bid = e.currentTarget.dataset.bid;
    }
    self.setData({
      allTopFloorListChecked: true
    })
    //修改街区选中心的属性值
    let topBlockModels = self.data.svData.BlockModels;
    curFloorList=curFloorList.filter(item => item.BlockID == bid);
    for (let i = 0; i < topBlockModels.length; i++) {
      if (bindex == i) {
        topBlockModels[i].isChecked = true;
        curData.FloorItems = topBlockModels[i].FloorItems.length>0?topBlockModels[i].FloorItems.map(item => {
          // 返回一个新的对象，其中isChecked属性被设置为false
          return { ...item, isChecked: false };
        }):[];
        curData.floorList = curData.floorList.length > 0 ? curData.floorList.filter(item => item.BlockID == topBlockModels[i].ID) : curFloorList;
      } else {
        topBlockModels[i].isChecked = false;
        curData.floorList = curFloorList;
      }
    }
    //初始化楼层的数据
    let thisFloorList = curData.floorList.map((item, index) => {
      // 给第一条数据添加属性isCheck: true
      if (index === 0) {
        return { ...item, isCheck: true };
      } else {
        // 给其他数据添加属性isCheck: false
        return { ...item, isCheck: false };
      }
    });
    curData.floorList = thisFloorList;

    curData.BlockModels = topBlockModels;
    self.setData({
      curBlockID: bid,
      svData: curData
    })
  },
  //点击楼层显示该楼层所有设施
  gotoFloorDetail: function (e) {
    let self = this;
    let findex = 0;//楼层id
    let fid = 0;
    let bid = self.data.curBlockID;
    let curData = self.data.svData;
    let curFloorList = self.data.svDataFloorList;
    if (typeof e === 'undefined') {

    } else {
      fid = e.currentTarget.dataset.flid;
      findex = e.currentTarget.dataset.flindex;
      bid = self.data.curBlockID;
      // bindex = self.data.curBlockIndex;
    }
    //修改选中楼层的属性
    let topFloorList = self.data.svData.FloorItems;
    for (let i = 0; i < topFloorList.length; i++) {
      if (findex === i) {
        topFloorList[i].isChecked = true;
        self.setData({
          allTopFloorListChecked: false
        })
      } else {
        topFloorList[i].isChecked = false;
      }
    }
    //当点击全部楼层时，高亮显示全部
    if (common.isNullOrEmpty(findex)) {
      self.setData({
        allTopFloorListChecked: true
      })
    }

    curData.FloorItems = topFloorList;

    // //修改街区选中心的属性值
    // let topBlockModels = self.data.svData.BlockModels;
    // for (let i = 0; i < topBlockModels.length; i++) {
    //   if (bindex == topBlockModels[i].ID) {
    //     topBlockModels[i].isChecked = true;
    //   } else {
    //     topBlockModels[i].isChecked = false;
    //   }
    // }
    // curData.BlockModels = topBlockModels;
    curFloorList=curFloorList.filter(item => item.BlockID == bid);
    let floorList = !common.isNullOrEmpty(fid) ? curFloorList.filter(item => item.FloorID == fid) : curFloorList;
    curData.floorList = floorList;
    self.setData({
      svData: curData
    })
  },
  // 打开电话弹窗
  openPhoneModal: function () {
    this.setData({
      isShowPhoneModal: true,
    })
  },
  // 关闭电话弹窗
  closePhoneModal: function () {
    this.setData({
      isShowPhoneModal: false
    })
  },

}))
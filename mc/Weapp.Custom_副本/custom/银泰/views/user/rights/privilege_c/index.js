const common = require('../../../../utils/common.js');
const master = require("../../../../utils/app/master.js")
const app = getApp();
Page(master.build({
  data: {
    memberRights: null, //会员权益列表
    CategoryList:null,
    contentAPIDomain: getApp().globalData.domain + "api/content/", //api域名
    customAPIDomain: getApp().globalData.domain + "api/custom/", //web域名
    MallExtentionConfigId:null,
    categoryId:null,
    categoryName:null,
    RulesUrl:null,
  },
  GetMallExtentionConfig:function(){
    let _this=this;
    let postData = {
        MallID: app.globalData.mallId,
        ConfigKey: "YTC_Rights_Config"
    }
    common.invokeAPI(_this.data.customAPIDomain + "MallExtentionConfig/GetMallExtentionConfig", postData, {
        successCallback: function (res) {
            let ConfigValue=JSON.parse(res.d.ConfigValue);
            if(ConfigValue.length!=3){
              wx.showToast({
                title: typeof (err.e) == 'undefined' ? "访问异常,请重试" : err.e,
                icon: 'none',
                duration: 2000
              })
            }else{
              _this.setData({
                MallExtentionConfigId: ConfigValue[0],
                RulesUrl:ConfigValue[2]
              })
            }
            if(ConfigValue[1].length>0)
            {
              _this.getCategoryList(ConfigValue[1]);
            }
            
        },
        errorCallback: function (err) {
          wx.showToast({
            title: typeof (err.e) == 'undefined' ? "访问异常,请重试" : err.e,
            icon: 'none',
            duration: 2000
          })
        }
    });
  },
  getCategoryList:function(categoryList){
    let _this = this;
    let pid = _this.data.MallExtentionConfigId || '193';
    let CategoryList=categoryList;
    var postData = {
        MallID: app.globalData.mallId,
        PID: pid
    }
    common.invokeAPI(_this.data.contentAPIDomain  + "category/getList", postData, {
        successCallback: function (res) {
             console.log(res.d); 
            var count = res.d.l.length;
            let newList=[];
            if (count > 0) {
              let dataList=res.d.l
              CategoryList.forEach(function(item) {
                  let dItem=dataList.find(function(subItem) {return subItem.ID ==item.ID});
                  if(dItem){
                      item.t=dItem.t;
                      newList.push(item);
                  }
              })
              if(newList.length>0){
                _this.setData({
                  CategoryList: newList,
                  categoryId:newList[0].ID,
                  categoryName:newList[0].t
                })
                if(newList[0].Type=="SVIP")
                {
                  _this.getMemberPlus();
                }else{
                  _this.getArticleList();
                }
              }
            }
        },
        errorCallback: function (err) {
          wx.showToast({
            title: typeof (err.e) == 'undefined' ? "访问异常,请重试" : err.e,
            icon: 'none',
            duration: 2000
          })
        }
    });
  },
  getArticleList:function(){
    var _this = this;
    var scid = _this.data.categoryId;
    var pid = _this.data.MallExtentionConfigId;
    let CategoryList=this.data.CategoryList;
    var postData = {
        MallID: app.globalData.mallId,
        CID: pid,
        SCID: scid,
        PS:100
    }
    common.invokeAPI(_this.data.contentAPIDomain + "Article/GetList", postData, {
        successCallback: function (res) {
            let dItem=CategoryList.find(function(item) {return item.ID ==scid});
            let count = res.d.l.length;
            let cateDatas=[];
            if (count > 0) {
              let result=res.d.l;
              for (let i = 0; i < result.length; i++) {
                if (result[i].ID == 0) {
                  continue;
                }
                var imgps = result[i].ps;
                if (imgps == null || imgps == '') {
                    imgps = result[i].p;
                }
                var imgurl = common.formatImgUrl(imgps, 88, 88, 4, 100, 'png');
                var detailUrl="";
                if(result[i].iol){
                  detailUrl=result[i].olu;
                }else{
                  detailUrl=getApp().globalData.domain + "a/content/"+app.globalData.mallId+"/Article/detail?t="+result[i].t+"&id="+result[i].ID ;
                }
                cateDatas.push({
                  detailUrl:detailUrl,
                  imgurl: imgurl,
                  Title:result[i].t
                })
              }
              dItem.memberRights=cateDatas;
             _this.setData({
                memberRights:cateDatas,
                CategoryList:CategoryList,
             })
            }
        },
        errorCallback: function (err) {
          wx.showToast({
            title: typeof (err.e) == 'undefined' ? "访问异常,请重试" : err.e,
            icon: 'none',
            duration: 2000
          })
        },

    });
  },
  getMemberPlus:function(){
    let _this = this;
    let CategoryList=_this.data.CategoryList;
    var postData = {
        MallID: app.globalData.mallId
    }
    common.invokeAPI(_this.domain  + "a/vip/API/MemberPlus/Get", postData, {
        successCallback: function (res) {
            let dItem=CategoryList.find(function(item) {return item.Type =="SVIP"});
            var data=res.d;
            let cateDatas=[];
            if(data!=null&&data.MemberPlusPrivilegeList!=null&&data.MemberPlusPrivilegeList.length>0)
            {
              for (let i = 0; i < data.MemberPlusPrivilegeList.length; i++) 
              {
                 let item=data.MemberPlusPrivilegeList[i];
                 cateDatas.push({
                     detailUrl:common.isNullOrEmpty(item.ThirdPageUrl)?getApp().globalData.domain + "a/vip/"+app.globalData.mallId+"/Privilege/Detail?id="+item.ID:item.ThirdPageUrl,
                     imgurl:common.formatImgUrl(item.Photo, 88, 88, 4, 100, 'png'),
                     Title:item.Name
                 });
              }
              dItem.memberRights=cateDatas;
             _this.setData({
                memberRights:cateDatas,
                CategoryList:CategoryList
             })
            }
        },
        errorCallback: function (err) {
          wx.showToast({
            title: typeof (err.e) == 'undefined' ? "访问异常,请重试" : err.e,
            icon: 'none',
            duration: 2000
          })
        }
    });
  },
  onshow:function(){
    $mid = app.globalData.mallId;
  },
  onLoad: function() {
    this.GetMallExtentionConfig();
  },
  checkRights: function(e) {

    let CategoryList=this.data.CategoryList;
    let id=e.currentTarget.dataset.idx;
    if(this.data.categoryId!=id){
      this.setData({
        categoryId: id,
        categoryName: e.currentTarget.dataset.name,
        memberRights:[]
      })
      let type=e.currentTarget.dataset.type;
      if(type=="SVIP")
      {
        let dItem=CategoryList.find(function(item) {return item.Type =="SVIP"});
        if(dItem.memberRights==null)
        {
          this.getMemberPlus();
        }else{
           this.setData({
            memberRights:dItem.memberRights
           })
        }
      }else{
        let dItem=CategoryList.find(function(item) {return item.ID ==id});
        if(dItem.memberRights==null)
        {
          this.getArticleList();
        }else{
          this.setData({
            memberRights:dItem.memberRights
           })
        }
      }
    }
  },
}))

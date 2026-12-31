// views/user/obc/index/index.js
const master = require("../../../../utils/app/master.js");
const api = require('../../../../utils/config/api.js');
const common = require('../../../../utils/common.js');
const siteCommon = require('../../../../utils/config/site.js')
const user_global = require('../../../../utils/userInfo/global.js');
const app = getApp();
import initAreaPicker, {
  getSelectedAreaData,
  showAreaPicker
} from '../../../../template/AreaPicker/index';

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    // navigationBarHeight: (app.globalData.statusBarHeight + 44),
    title:'开卡',
    mobile: '',
    haveBindCardFieldsList: false,
    bindCardFieldsList: {},
    isShowPWD: false,
    btnName: '提交',
    btnDisabled: false,
    date: '1985-01-01',
    arrSelector: {
      range: {}, //[{ Gender: [{ id: 1, name: '男' }, { id: 2, name: '女' }] }, { Education: [{ id: 1, name: '1111' }, { id: 2, name: '2222' }] }]
      selectVal: {
        // Gender:1,
        // Education:2
      }
    },
    arrSelectorIndex: 0,
    arrText: {},
    arrDate: {},
    multiSelector: {
      range: {},
      selectVal: {}
    },
    arrRadioBtn: {
      range: {},
      selectVal: {}
    },
    arrCheckBox: {
      range: {},
      selectVal: {}
    },
    arrRegion: {
      range: {},
      selectVal: {},
      customItem: '全部'
    },
    arrPlateNo: {},
    arrPhoto: {
      Photo: {},
    },
    arrMultiDropdown:{
      range:{},
      selectVal: {},
      selectFinal: {}
    },
    settings: '',
    isDisabled: true,
    disabled: false,
    redirectUrl: '',
    type:'',
    paramBtoA:1111,
    afterThirdCard:0,
		businessSourceID: 0,//业务来源ID
		businessSourceData: null,//业务来源自定义数据
  },

  textareaCopyTap(e) {
    let id = e.target.id;
    let d = this.data.bindCardFieldsList;
    for (let i in d) {
      var item = d[i];
      if (item.Type == 2 && item.Name == id) {
        item.Hidden = false;
      }
    }
    this.setData({
      bindCardFieldsList: d
    })
  },
  textareaTap(e) {
    let id = e.target.id;
    let d = this.data.bindCardFieldsList;
    for (let i in d) {
      var item = d[i];
      if (item.Type == 2 && item.Name == id) {
        item.Hidden = true;
      }
    }
    this.setData({
      bindCardFieldsList: d
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    
    // this.submitBtn()
    console.log("------> /obc/index/index")
    wx.showLoading({
      title: '加载中',
    })
    console.log(options.redirectUrl || '')
    var redirectUrl = options.redirectUrl || '';
    redirectUrl = decodeURIComponent(redirectUrl);
		var opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl,options);
    var cookieRedirectUrl = common.getCookie(siteCommon.Cookie_User_Login_BackUrl);
    if (!redirectUrl && !!cookieRedirectUrl) {
      redirectUrl = cookieRedirectUrl;
    }
    
    this.setData({
      redirectUrl: redirectUrl,
      type:options._type||'',
      afterThirdCard: options._afterThirdCard||0,
			businessSourceID: opsdata.ops_id || 0,
			businessSourceData: opsdata.ops_data || ''
    })
    if (this.data.type == 'choosecard'){
      this.setData({
        title:'换卡'
      })
    }
    common.setCookie(siteCommon.Cookie_User_Login_BackUrl, redirectUrl);
    this.checkUserByMobile();
  },

  //根据手机号查该用户是否存在
  checkUserByMobile: function() {
    var self = this;
    var mobile = !common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_Mobile)) && common.getCookie(siteCommon.Cookie_Mobile) != 'null' ? common.getCookie(siteCommon.Cookie_Mobile) : '';
    self.setData({
      mobile: mobile
    });
    var paramD = {
      MallID: app.globalData.mallId,
      Mobile: mobile
    }
    common.invokeAPI(api.LiteAppCheckUserByMobileForOBC, paramD, {
      isShowLoading:true,
      successCallback: function(res) {
        console.log("LiteAppCheckUserByMobileForOBC: " +res)
        self.setData({
          haveBindCardFieldsList: res.d.HaveBindCardFieldsList
        });
        if(!self.data.type=='choosecard'){
          //已是本商场会员，返回上一页
          if (!!res.d.IsMallCard) {
            common.showToast('您已是会员');
            setTimeout(function() {
              common.goRoutePage(self.data.redirectUrl, "reLaunch");
            }, 2000)
            return false;
          }
          //跳至选卡页
          console.log("跳转choosecard")
          if (!!res.d.IsChooseCard) {
            var urlnew = '/views/user/obc/choosecard/choosecard' + '?redirectUrl=' + encodeURIComponent(self.data.redirectUrl);
            if(self.data.businessSourceID !=0){
              urlnew += "&_ops_id=" + self.data.businessSourceID;
            }
            if(!common.isNullOrEmpty(self.data.businessSourceData)){
              urlnew += "&_ops_data=" + self.data.businessSourceData;
            }
            wx.redirectTo({
              url: urlnew
            });
            return false;
          }
        }
        self.bindCardFieldsList();
        self.setData({
          btnDisabled: true
        });
        // //开卡、展示开卡字段
        // if (!!res.d.IsOpenCard || !!res.d.HaveBindCardFieldsList){
        //   self.bindCardFieldsList();
        // }
      },
      errorCallback: function(res) {
        if (res.m == 327) {
          wx.redirectTo({
            url: '/views/user/user/bindmobile/bindmobile?_type=obc',
          })
          //common.showToast('请先完善您的手机号！');
          // setTimeout(function(){
          //   wx.navigateBack({
          //     delta: 1
          //   });
          // },2000)
          return false;
        }
        common.showToast(res.e);
      }
    })
  },

  checkBindCard:function(){

  },

  //展示开卡字段
  bindCardFieldsList: function() {
    var self = this;
    common.invokeAPI(api.UserGetMallCardSetting, {
      MallID: app.globalData.mallId
    }, {
      isShowLoading:true,
      successCallback: function(res) {
        var openCardList;
        if (self.data.afterThirdCard == 0 && !!res.d.IsBindCard) {
          var urlnew = '/views/user/obc/choosecard/choosecard?_type=bindCard' + '&redirectUrl=' + encodeURIComponent(self.data.redirectUrl);
          if(self.data.businessSourceID !=0){
            urlnew += "&_ops_id=" + self.data.businessSourceID;
          }
          if(!common.isNullOrEmpty(self.data.businessSourceData)){
            urlnew += "&_ops_data=" + self.data.businessSourceData;
          }
          wx.redirectTo({
            url: urlnew
          });
          return false;
        }
        if (!!self.data.haveBindCardFieldsList) {
          openCardList = res.d.BindCardFieldsList;
        } else {
          openCardList = res.d.RequiredFieldsList;

          //如果开卡字段为空，则直接走下一步流程
          if (!!openCardList && openCardList.length == 0) {
            let hasPwd = res.d.HaveAppPassword;
            self.setData({
              isShowPWD: hasPwd
            })
            self.checkMallCard();
          }
        }
        var radioBtnList = [];
        var selectorList = [];
        var multiSelectorList = [];
        var checkBoxList = [];
        var dateList = [];
        var multiDropdownList=[];
        for (let i in openCardList) {
          var item = openCardList[i];
          switch (item.Type) {
            case 2:
              let Hidden = item.name + 'Hidden';
              item.Hidden = true;
              break;
              //单选框RadioBtn
            case 4:
              radioBtnList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'))
              break;
              //日期控件
            case 6:
              dateList.push(JSON.parse('{"' + item.Name + '":""}'))
              break;
              //下拉框
            case 7:
              selectorList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'));
              break;
              //多选框
            case 5:
              multiSelectorList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'));
              break;
              //多选类 checkbox
            case 14:
              checkBoxList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'));
              break;
              //多级联动下拉框
            case 15:
              multiDropdownList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel)+'}'));
              break;
            case 16:
              selectorList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'));
              break;
          }
        }
        //日期 start
        var dateObj = {};
        for (var item of dateList) {
          for (var i in item) {
            dateObj[i] = item[i];
          }
        }
        //日期 end

        //下拉框 start
        var selectorObj = {};
        for (var item of selectorList) {
          for (var i in item) {
            selectorObj[i] = item[i];
          }
        }
        //下拉框 end

        //多选框 start
        var multiSelector = {};
        for (let item of multiSelectorList) {
          for (var i in item) {
            multiSelector[i] = item[i];
          }
        }
        //多选框 end

        //单选类Radio button start
        var radioBtnObj = {};
        for (var item of radioBtnList) {
          for (var i in item) {
            radioBtnObj[i] = item[i];
          }
        }
        //单选类Radio button end

        //多选类 checkbox start
        var checkboxObj = {};
        for (var item of checkBoxList) {
          for (var i in item) {
            checkboxObj[i] = item[i];
          }
        }
        //多选类 checkbox end

        //多级联动下拉框 start
        var multiDropdownObj = {};
        for (var item of multiDropdownList){
          for(var i in item){
            multiDropdownObj[i]=JSON.parse(item[i][0].Name);
          }
        }
        //多级联动下拉框 end

        self.setData({
          'arrDate': dateObj,
          ['arrSelector.range']: selectorObj,
          'multiSelector.range': multiSelector,
          'arrRadioBtn.range': radioBtnObj,
          'arrCheckBox.range': checkboxObj,
          'arrMultiDropdown.range': multiDropdownObj,
        })

        let hasPwd = res.d.HaveAppPassword;
        self.setData({
          bindCardFieldsList: openCardList,
          isShowPWD: hasPwd,
          btnName: hasPwd ? '下一步' : '提交'
        })
        wx.hideLoading();
      }
    })
  },

  //绑定多级下拉框的选项值
  bindMultiDropdownRange:function(e){
    let id = e.currentTarget.dataset.id;
    this.selectComponent('#' + id).showMultiDropDown();
  },
  
  //多级下拉框选中值
  confirmMultiDropdownPicker: function (e) {
    if (!e) {
      return false;
    }
    let name = e.currentTarget.dataset.name;
    this.setData({
      ['arrMultiDropdown.selectVal.'+name+'.address']: e.detail.address,
      ['arrMultiDropdown.selectVal.'+name+'.selected']: e.detail.selected,
    })
  },

  //绑定下拉框的选项值
  bindSelectorRange: function(e) {
    console.log(e)
    var self = this;
    var targetName = e.currentTarget.dataset.name;
    for (let i in self.data.arrSelector.range) {

    }
    self.setData({
      arrSelectorIndex: 1
    })
    console.log(arr)


    // let tarName = e.target.id;
    // var res=[];
    // let strR ='[';
    // for(let i in arr){
    //   console.log(arr[i].Name)
    //   res.push(arr[i]);
    //   strR =strR+ '{ "id": '+i+', "'+tarName+'":"'+arr[i].Name+'"},';
    //   //res.push(e.target.id+':'+arr[i].Name)
    // }
    // strR=strR.substr(0,strR.lastIndexOf(','));
    // strR = strR+']';
    // console.log(strR);
    // let jsonR = JSON.parse(strR);
    // console.log(jsonR) 
    // self.setData({
    //   'arrSelector.range': jsonR
    // });
  },

  //多选类
  bindMultiSelectorTap: function(e) {
    var self = this;
    var target = e.currentTarget.dataset.boxname;
    // user_global.setStepList(siteCommon.Cookie_User_OBC_MultiSelector, e.currentTarget.dataset.id);
    // let idList = common.getCookie(siteCommon.Cookie_User_OBC_MultiSelector);
    // e.currentTarget.dataset.val=idList;

    // console.log(e.currentTarget.dataset.val)

    var multiIDs = [];

    var dataList = self.data.multiSelector.range[target];
    let idList = self.data.multiSelector.selectVal[target] || [];
    var resArr = [];
    for (let item of dataList) {
      if (item.ID == e.currentTarget.dataset.id) {
        if (item.Status == 0) {
          item.Status = 1;
          idList.push(item.ID);
          idList = [...new Set(idList)]
        } else {
          item.Status = 0;
          if (idList.indexOf(item.ID) >= 0) {
            idList.splice(idList.indexOf(item.ID), 1);
          }
        }
        if (item.Status == 1) {} else {}
      }
      resArr.push(item);
      console.log(idList)
    }
    self.setData({
      ['multiSelector.range.' + target]: resArr,
      ['multiSelector.selectVal.' + target]: idList
    })
  },

  //修改下拉框选值
  changeSelectorRange: function(e) {
    var self = this;
    let tarName = e.currentTarget.dataset.name;

    self.setData({
      ['arrSelector.selectVal.' + tarName]: e.detail.value
    });
  },

  //单行文本
  bindText: function(e) {
    var self = this;
    let tarName = e.currentTarget.id;

    self.setData({
      ['arrText.' + tarName]: e.detail.value
    })
  },

  //日期控件
  bindDateChange: function(e) {
    var self = this;
    let tarName = e.currentTarget.dataset.name;
    this.setData({
      ['arrDate.' + tarName]: e.detail.value
    })
  },

  //车牌号 
  _tapEvent: function(e) {
    let tarName = e.currentTarget.dataset.name;
    let plateNo = e.detail.plateNo;
    this.setData({
      ['arrPlateNo.' + tarName]: plateNo
    });
  },

  //单选类 radio button
  bindRadioBtnTap: function(e) {
    var self = this;
    var target = e.currentTarget.dataset.boxname;
    var multiIDs = [];

    var dataList = self.data.arrRadioBtn.range[target];

    var resArr = [];
    for (let item of dataList) {
      if (item.ID == e.currentTarget.dataset.id) {
        let idList = [];
        if (item.Status == 0) {
          item.Status = 1;
          idList.push(item.ID);
          idList = [...new Set(idList)]
        } else {
          item.Status = 0;
          if (idList.indexOf(item.ID) >= 0) {
            idList.splice(idList.indexOf(item.ID), 1);
          }
        }

        self.setData({
          ['arrRadioBtn.selectVal.' + target]: idList
        })
      }
      resArr.push(item);
    }
    self.setData({
      ['arrRadioBtn.range.' + target]: resArr
    })
  },

  //多选类 checkbox
  bindCheckboxTap: function(e) {
    var self = this;
    var target = e.currentTarget.dataset.boxname;
    var multiIDs = [];

    var dataList = self.data.arrCheckBox.range[target];
    let idList = [];

    for(let item of dataList){
      if(item.Status==1){
        idList.push(item.ID);
      }
    }

    var resArr = [];
    for (let item of dataList) {
      if (item.ID == e.currentTarget.dataset.id) {
        if (item.Status == 0) {
          item.Status = 1;
          idList.push(item.ID);
          idList = [...new Set(idList)]
        } else {
          item.Status = 0;
          if (idList.indexOf(item.ID) >= 0) {
            idList.splice(idList.indexOf(item.ID), 1);
          }
        }
      }
      resArr.push(item);
    }
    self.setData({
      ['arrCheckBox.selectVal.' + target]: idList,
      ['arrCheckBox.range.' + target]: resArr
    })
  },

  //省市区
  hideAreaPicker: function(evet) {
    console.log(evet);
    if (evet.target.id == "provincialAreas") {
      return;
    }
    if (evet.target.id == "multiDropdown") {
      return;
    }
    this.cfmbtap();
    this.confirmMultiDropdownPicker();
  },

  //注册即开卡，验证卡信息
  checkMallCard: function() {
    var self = this;
    //判断是否是绑卡字段
    if (!!self.data.haveBindCardFieldsList) {
      let paramD = {
        MallID: app.globalData.mallId,
        Mobile: self.data.mobile,
        BindSearchType: 1
      };
      common.invokeAPI(api.UserGetThirdCardList, paramD, {
        isShowLoading:true,
        successCallback: function(res) {
          var cardList = res.d.ThirdCardList;
          self.setData({
            disabled: false
          })
          if (res.d.OVList && cardList) {
            var urlnew = '/views/user/obc/choosecard/choosecard' + '?redirectUrl=' + encodeURIComponent(self.data.redirectUrl);
            if(self.data.businessSourceID !=0){
              urlnew += "&_ops_id=" + self.data.businessSourceID;
            }
            if(!common.isNullOrEmpty(self.data.businessSourceData)){
              urlnew += "&_ops_data=" + self.data.businessSourceData;
            }
            wx.navigateTo({
              url: urlnew
            });
            return false;
          } else {
            self.setData({
              haveBindCardFieldsList: false,
            });
            self.bindCardFieldsList();
            self.setData({
              disabled: false
            });
            return false;
          }
        }
      })
    } else {
      var settings = self.data.settings;
      if (!common.isNullOrEmpty(settings) && !settings) {
        return false;
      }

      var url = api.UserCheckMallCard;

      var postData = {
        MallID: app.globalData.mallId,
        Mobile: self.data.mobile,
        mcSetting: settings
      };
      common.invokeAPI(url, postData, {
        isShowLoading:true,
        successCallback: function(res) {
          //如果需要设置密码
          console.log("isShowPWD = " + self.data.isShowPWD)
          console.log("!!isShowPWD = " + !!self.data.isShowPWD)
          if (!!self.data.isShowPWD) {
            self.setData({
              disabled: false
            })
            common.setCookie(siteCommon.Cookie_User_OBC_Settings, settings);
            var urlnew = '/views/user/obc/password/password?redirectUrl=' + encodeURIComponent(self.data.redirectUrl);
            if(self.data.businessSourceID !=0){
              urlnew += "&_ops_id=" + self.data.businessSourceID;
            }
            if(!common.isNullOrEmpty(self.data.businessSourceData)){
              urlnew += "&_ops_data=" + self.data.businessSourceData;
            }
            wx.redirectTo({
							url:urlnew ,
            })
            // wx.redirectTo({
            //   url: '/views/user/obc/password/password',
            // })
            return false;
          } else {
            console.log("self.openOrBindCard(settings) ")
            self.openOrBindCard(settings);
          }
        },
        errorCallback: function(res) {
          self.setData({
            disabled: false
          })
          common.showToast(res.e);
        }
      })
    }

  },

  //开卡 绑卡
  openOrBindCard: function(settings) {
    var self = this;
    var url = api.UserOpenOrBindCard;
    var postData = {
      MallID: app.globalData.mallId,
      Mobile: common.getCookie(siteCommon.Cookie_Mobile),
      mcSetting: settings,
      SNSType: 8,
      DataSource: 11,
      InvitedUID: common.getCookie(siteCommon.Cookie_InviterID),
      UnionID: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
			BusinessSourceID: self.data.businessSourceID,
			BusinessSourceData: self.data.businessSourceData,
      OauthID: common.getWxOpenId(),
      MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    };

    // var paramD = {
    //   MallID: app.globalData.mallId,
    //   Mobile: common.getCookie(siteCommon.Cookie_Mobile),
    //   mcSetting: settings,
    //   IsHavePwd: true,
    //   Pwd: pwd,
    //   SNSType: 8,
    //   RefID: refID,
    //   DataSource: 11
    // };

    common.invokeAPI(url, postData, {
      isShowLoading:true,
      successCallback: function(res) {
        common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
        common.setCookie(siteCommon.Cookie_UidName, res.d.UID);
        user_global.setStepList(siteCommon.Cookie_User_OBC_Steps, 'openorbindcard');
        self.setData({
          disabled: false
        })
        //console.log("跳转success")
        common.goRoutePage(self.data.redirectUrl, "reLaunch")
        // wx.navigateTo({
        //   url: '/views/user/obc/success/success',
        // })
      },
      errorCallback: function(res) {
        self.setData({
          disabled: false
        })
        if (res.m == 307) {
          common.showToast('已是本商场会员');
          common.goRoutePage(self.data.redirectUrl, "reLaunch");

          // wx.navigateBack({
          // delta: user_global.getStepCount()
          // });
        } else {
          common.showToast(res.e);
        }
      }
    });
  },

  //上传图片和删除图片时判断提交按钮状态，以及留言状态
  uploadStatus: function(e) {
    let tarName = e.currentTarget.dataset.name;
    if (e.detail.hasOwnProperty('folderFilePaths')) {
      let value = e.detail.folderFilePaths.length?e.detail.folderFilePaths.join(','):'';
      this.setData({
        ['arrPhoto.Photo.' + tarName]: value
      })
    }
  },
  /**
   * 点击地址选择框的确定按钮
   */
  cfmbtap: function() {
    console.log(111111111111111111)
    this.data.areaPicker._bottom = '-100%'
    this.setData({
      areaPicker: this.data.areaPicker,
    })
  },
  /**
   * 点击地址选择框的取消按钮
   */
  canceltap: function() {
    this.setData({
      "areaPicker._bottom": '-100%',
    })
  },
  /**
   * 点击选择地区
   */
  getSelecedData: function(e) {
    var tarName = e.currentTarget.dataset.name;
    if (this.data.areaPicker._bottom == '0px') {
      return;
    }
    showAreaPicker({
      defaultValue: this.data.areaPicker.address
    });
    this.data.areaPicker._bottom = '0px';
    this.setData({
      areaPicker: this.data.areaPicker
    })
  },

  submitBtn() {
    this.setData({
      disabled: 'disabled',
    });

    this.submitData();
  },

  submitData: function() {
    var self = this;
    var cardFieldsList = self.data.bindCardFieldsList;
    var arrText = self.data.arrText;
    var arrDate = self.data.arrDate;
    var arrSelector = self.data.arrSelector;
    var arrSelectorVal = self.data.arrSelector.selectVal;
    var arrPhoto = self.data.arrPhoto;
    var arrPlateNo = self.data.arrPlateNo;
    var arrRadioBtn = self.data.arrRadioBtn.selectVal;
    var arrMultiSelector = self.data.multiSelector.selectVal;
    var arrCheckbox = self.data.arrCheckBox.selectVal;


    var settings = '{';
    if(cardFieldsList instanceof Array){
      for (let item of cardFieldsList) {
        var val = '';
        if (item.IsMust) {
          switch (item.Type) {
            case 1:
            case 2:
            case 3:
              //数字
            case 9:
              val = arrText[item.Name];
              if (!val) {
                self.setData({
                  disabled: false
                });
                common.showToast('请输入' + item.Desc);
                return false;
              }
              break;
              //单选类 radiobutton
            case 4:
              val = arrRadioBtn[item.Name];
              if (common.isNullOrEmpty(val)) {
                self.setData({
                  disabled: false
                });
                common.showToast('请选择' + item.Desc);
                return false;
              }
              break;
              //日期
            case 6:
              val = arrDate[item.Name];
              if (!val) {
                self.setData({
                  disabled: false
                });
                common.showToast('请输入' + item.Desc);
                return false;
              }
              break;
              //单选类 Dropdownbox下拉框
            case 7:
              //val = arrSelectorVal[item.Name];
              var arrSel = arrSelector.range[item.Name];
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  val = arrSel[i].ID
                }
              }
              // if(val){
              //   if (item.Name == 'Gender') {
              //     if (val == 0) {
              //       val = 1;
              //     } else if (val == 1) {
              //       val = 2;
              //     }
              //   }
              // }
              if (!val) {
                self.setData({
                  disabled: false
                });
                common.showToast('请选择' + item.Desc);
                return false;
              }
              break;
              //图片
            case 10:
              val = arrPhoto.Photo[item.Name];
              if (!val) {
                self.setData({
                  disabled: false
                });
                common.showToast('请选择' + item.Desc);
                return false;
              }
              break;
              //省市区
            case 12: 
              var arrRegionArea = self.data.areaPicker.selected;
              if (!arrRegionArea) {
                self.setData({
                  disabled: false
                });
                common.showToast('请选择' + item.Desc);
                return false;
              };
              var strArea = '{';
              for (let i in arrRegionArea) {
                if (i == 0) {
                  strArea += '"ProvinceID":' + arrRegionArea[i].code + ',';
                } else if (i == 1) {
                  strArea += '"CityID":' + arrRegionArea[i].code + ',';
                } else if (i == 2) {
                  strArea += '"DistrictsID":' + arrRegionArea[i].code + ',';
                }
              }
              for (let i in arrRegionArea) {
                if (i == 0) {
                  strArea += '"Province":"' + arrRegionArea[i].name + '",';
                } else if (i == 1) {
                  strArea += '"City":"' + arrRegionArea[i].name + '",';
                } else if (i == 2) {
                  strArea += '"Districts":"' + arrRegionArea[i].name + '",';
                }
              }
              strArea = strArea.substring(0, strArea.lastIndexOf(","));
              strArea += '}';
              this.setData({
                ['arrRegion.selectVal.' + item.Name]: strArea
              })
              val = strArea;
              break;
              //车牌号
            case 13:
              val = arrPlateNo[item.Name];
              if (common.isNullOrEmpty(val) || (val && val.length < 7)) {
                self.setData({
                  disabled: false
                });
                common.showToast('请输入' + item.Desc);
                return false;
              }
              break;
            case 5:
              val = arrMultiSelector[item.Name];
              if (common.isNullOrEmpty(val)) {
                self.setData({
                  disabled: false
                });
                common.showToast('请选择' + item.Desc);
                return false;
              }
              break;
            case 14:
              val = arrCheckbox[item.Name];
              if (common.isNullOrEmpty(val)) {
                self.setData({
                  disabled: false
                });
                common.showToast('请选择' + item.Desc);
                return false;
              }
              break;
              //多级联动下拉框
            case 15:
              var multiDropdownList = self.data.arrMultiDropdown.selectVal;
              if (multiDropdownList == null || !multiDropdownList.hasOwnProperty(item.Name)){
                self.setData({
                  disabled: false
                });
                common.showToast('请选择' + item.Desc);
                return false;
              }
              for (var key in multiDropdownList){
                if(key==item.Name){
                  var arrRegionArea = multiDropdownList[key].selected;
                  if (!arrRegionArea) {
                    self.setData({
                      disabled: false
                    });
                    common.showToast('请选择' + item.Desc);
                    return false;
                  };
                  var strArea = '{';
                  for (let i in arrRegionArea) {
                    if (i == 0) {
                      strArea += '"ProvinceID":' + arrRegionArea[i].code + ',';
                    } else if (i == 1) {
                      strArea += '"CityID":' + arrRegionArea[i].code + ',';
                    } else if (i == 2) {
                      strArea += '"DistrictsID":' + arrRegionArea[i].code + ',';
                    }
                  }
                  for (let i in arrRegionArea) {
                    if (i == 0) {
                      strArea += '"Province":"' + arrRegionArea[i].name + '",';
                    } else if (i == 1) {
                      strArea += '"City":"' + arrRegionArea[i].name + '",';
                    } else if (i == 2) {
                      strArea += '"Districts":"' + arrRegionArea[i].name + '",';
                    }
                  }
                  strArea = strArea.substring(0, strArea.lastIndexOf(","));
                  strArea += '}';
                  this.setData({
                    ['arrMultiDropdown.selectFinal.' + item.Name]: strArea
                  })
                  val = strArea;
                }
                console.log(key, multiDropdownList[key])
              }
              break;
            case 16:
              var arrSel = arrSelector.range[item.Name];
              // var selectIDName = '';
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  val = arrSel[i].ID;
                  // selectIDName = arrSel[i].Name
                }
              }
              if (common.isNullOrEmpty(val)) {
                self.setData({
                  disabled: false
                });
                common.showToast('请选择证件类型');
                return false;
                break;
              }
              var val1 = arrText[item.Name];
              if (common.isNullOrEmpty(val1)) {
                self.setData({
                  disabled: false
                });
                common.showToast('请输入' + item.Desc);
                return false;
                break;
              }
              val = val + "," + val1;
              break;
          }
        } else {
          switch (item.Type) {
            case 1:
            case 2:
            case 3:
              //数字
            case 9:
              val = arrText[item.Name] || '';
              break;
              //单选类 radiobutton
            case 4:
              val = arrRadioBtn[item.Name] || '';
              break;
              //日期
            case 6:
              val = arrDate[item.Name] || '';
              break;
              //单选类 Dropdownbox下拉框
            case 7:
              //val = arrSelectorVal[item.Name] || '';
              var arrSel = arrSelector.range[item.Name];
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  val = arrSel[i].ID
                }
              }
              // if (val) {
              //   if (item.Name == 'Gender') {
              //     if (val == 0) {
              //       val = 1;
              //     } else if (val == 1) {
              //       val = 2;
              //     }
              //   }
              // }
              break;
              //图片
            case 10:
              val = arrPhoto.Photo[item.Name] || '';
              break;
              //省市区
            case 12:
              var arrRegionArea = this.data.areaPicker.selected;
              var strArea = '{';
              for (let i in arrRegionArea) {
                if (i == 0) {
                  strArea += '"ProvinceID":' + arrRegionArea[i].code + ',"Province":"' + arrRegionArea[i].name + '",';
                } else if (i == 1) {
                  strArea += '"CityID":' + arrRegionArea[i].code + ',"City":"' + arrRegionArea[i].name + '",';
                } else if (i == 2) {
                  strArea += '"DistrictsID":' + arrRegionArea[i].code + ',"Districts":"' + arrRegionArea[i].name + '",';
                }
              }

              strArea = strArea.substring(0, strArea.lastIndexOf(","));
              strArea += '}';
              this.setData({
                ['arrRegion.selectVal.' + item.Name]: strArea
              })
              val = strArea;
              break;
              //车牌号
            case 13:
              val = arrPlateNo[item.Name] || '';
              break;
            case 5:
              val = arrMultiSelector[item.Name] || '';
              break;
            case 14:
              val = arrCheckbox[item.Name] || '';
              break;
            //多级联动下拉框
            case 15:
              var multiDropdownList = self.data.arrMultiDropdown.selectVal;
              for (var key in multiDropdownList) {
                if (key == item.Name) {
                  var arrRegionArea = multiDropdownList[key].selected;
                  var strArea = '{';
                  for (let i in arrRegionArea) {
                    if (i == 0) {
                      strArea += '"ProvinceID":' + arrRegionArea[i].code + ',"Province":"' + arrRegionArea[i].name + '",';
                    } else if (i == 1) {
                      strArea += '"CityID":' + arrRegionArea[i].code + ',"City":"' + arrRegionArea[i].name + '",';
                    } else if (i == 2) {
                      strArea += '"DistrictsID":' + arrRegionArea[i].code + ',"Districts":"' + arrRegionArea[i].name + '",';
                    }
                  }

                  strArea = strArea.substring(0, strArea.lastIndexOf(","));
                  strArea += '}';
                  this.setData({
                    ['arrMultiDropdown.selectFinal.' + item.Name]: strArea
                  })
                  val = strArea;
                }
              }
              
              break;
            case 16:
              var arrSel = arrSelector.range[item.Name];
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  val = arrSel[i].ID;
                  //selectIDName = arrSel[i].Name
                }
              }
              var val1 = arrText[item.Name];
              if(common.isNullOrEmpty(val1) ){
                val1 = '';
              }
              val = val + "," + val1;
              break;
          }
        }

        switch (item.Type) {
          case 1:
          case 2:
          case 3:
          case 9:
            val = arrText[item.Name] || '';
            if (!val && common.isSpecialChars(val)) {
              self.setData({
                disabled: false
              });
              common.showToast('不能输入含有特殊字符的' + item.Desc);
              return false;
            }
            break;
        }

        if (!(item.MaxLength == 0 && item.MinLength == 0)) {
          if (!common.isNullOrEmpty(val)) {
            val += '';
            if (item.Type == 10 || item.Type == 4 || item.Type == 5 || item.Type == 7 || item.Type == 14 || item.Type == 15) {

            } else if (val.length >= item.MinLength && val.length <= item.MaxLength) {

            } else {
              self.setData({
                disabled: false
              });
              common.showToast(item.Desc + '的指定长度为' + item.MinLength + '至' + item.MaxLength);
              return false;
              break;
            }
          }
        }

        switch (item.OpenMallCardField) {
          //如果是邮箱，判断邮箱的正确性
          case 9:
            if (val && !common.isEmail(val)) {
              self.setData({
                disabled: false
              });
              common.showToast('您的电子邮件格式不正确');
              return false;
            }
            break;
            //判断 身份证 的正确性
          case 3:
            if (!common.isNullOrEmpty(val)) {
              if (common.isCardNo(val)) {} else {
                if (val.length == 8 && !common.isCardNoForHK(val)) {
                  self.setData({
                    disabled: false
                  });
                  common.showToast('您的身份证格式不正确');
                  return false;
                  break;
                }
                if (val.length != 8) {
                  self.setData({
                    disabled: false
                  });
                  common.showToast('您的身份证格式不正确');
                  return false;
                  break;
                }
              }
            }
            break;
          case 48:
            if (!common.isNullOrEmpty(val)) {
              var cType;
              var cTValue = arrText[item.Name];
              var arrSel = arrSelector.range[item.Name];
              for (let i in arrSel) {
                if (i == arrSelectorVal[item.Name]) {
                  cType = arrSel[i].ID;
                }
              }
              if(item.IsMust ||  !common.isNullOrEmpty(cTValue)){
                if (cType == "1") {
                  if (common.isCardNo(cTValue)) {
                  }
                  else {
                    if (cTValue.length == 8 && !common.isCardNoForHK(cTValue)) {
                      self.setData({
                        disabled: false
                      });
                      common.showToast('您的身份证格式不正确');
                      return false;
                      break;
                    }
                    if (!(cTValue.length == 8 || cTValue.length == 10)) {
                      self.setData({
                        disabled: false
                      });
                      common.showToast('您的身份证格式不正确');
                      return false;
                      break;
                    }
                  }
                } else if (cType == "2" && !common.isOfficerCard(cTValue)) {
                  self.setData({
                    disabled: false
                  });
                  common.showToast('您的军官证格式不正确');
                  return false;
                  break;
                } else if (cType == "3" && !common.isPassPortCard(cTValue)) {
                  self.setData({
                    disabled: false
                  });
                  common.showToast('您的护照格式不正确');
                  return false;
                  break;
                } else if (cType == "4" && !common.isHKMacaoCard(cTValue)) {
                  self.setData({
                    disabled: false
                  });
                  common.showToast('您的港澳居民通行证格式不正确');
                  return false;
                  break;
                } else if (cType == "5" && !common.isTaiwanCard(cTValue)) {
                  self.setData({
                    disabled: false
                  });
                  common.showToast('您的台湾居民通行证格式不正确');
                  return false;
                  break;
                }
              }

            }
            break;
        }


        //单选类 radio button 


        var each = '';
        switch (item.Type) {
          case 12:
          case 15:
            each = '"' + item.Name + '":\'' + val + '\',';
            break;
          case 5:
          case 14:
            if (item.Name.indexOf('Remark') == 0) {
              each = '"' + item.Name + '":\'' + val + '\',';
            } else {
              each = '"' + item.Name + 'List":\'' + val + '\',';
            }
            break;
          case 16:
            var cType;
            var cTValue = arrText[item.Name];
            var arrSel = arrSelector.range[item.Name];
            for (let i in arrSel) {
              if (i == arrSelectorVal[item.Name]) {
                cType = arrSel[i].ID;
              }
            }
          
            if(!common.isNullOrEmpty(cType)){
              each = '"CredentialsType":"' + cType + '",';
            }

            if(!common.isNullOrEmpty(cTValue)){
              each += '"Credentials":"' + cTValue + '",';
            }
            break;
          default:
            each = '"' + item.Name + '":"' + val + '",';
            break;
        }
        settings += each;
        // switch(item.Type){
        //   //文本类
        //   case 1:
        //   //文本类（多行）
        //   case 2:
        //   //Suggest输入框
        //   case 3:
        //   //Number数字类型
        //   case 9:
        //   //Datepicker日期类型
        //   case 6:
        //     break;
        // }

        console.log(item);
      }
    }
    settings = settings.lastIndexOf(",") > -1 ? settings.substring(0, settings.lastIndexOf(",")) + "}" : '{ }';

    self.setData({
      settings: settings
    });
    console.log(settings);
    common.setCookie(siteCommon.Cookie_User_OBC_BindCard_Settings,settings);
    if(self.data.type=='choosecard'){
      let s = encodeURIComponent(self.data.redirectUrl);
      var urlnew = '/views/user/obc/choosecard/choosecard?_type=choosecarded' + '&redirectUrl=' + encodeURIComponent(self.data.redirectUrl);
      if(self.data.businessSourceID !=0){
        urlnew += "&_ops_id=" + self.data.businessSourceID;
      }
      if(!common.isNullOrEmpty(self.data.businessSourceData)){
        urlnew += "&_ops_data=" + self.data.businessSourceData;
      }
      wx.redirectTo({
				url:urlnew,
      })
      return;
    }
    self.checkMallCard();

    // wx.createSelectorQuery().selectAll('.sm-input,.pick-group--bar .pick-item,#platekeyBoard').boundingClientRect(function (rects) {
    //   rects.forEach(function (rect) {
    //     rect.id // 节点的ID
    //     rect.dataset // 节点的dataset
    //     console.log(rect)
    //   })
    // }).exec()  
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {
    var self = this;
    setTimeout(function() {



      // wx.createSelectorQuery().selectAll('.selector_single').context(function (res) {
      //   console.log(res[0].context) // 节点对应的 Context 对象。如：选中的节点是 <video> 组件，那么此处即返回 VideoContext 对象
      // }).exec()

      // wx.createSelectorQuery().select('#selector_Gender').boundingClientRect(function (rect) {
      //   rect.id // 节点的ID
      //   rect.dataset // 节点的dataset
      //   rect.left // 节点的左边界坐标
      //   rect.right // 节点的右边界坐标
      //   rect.top // 节点的上边界坐标
      //   rect.bottom // 节点的下边界坐标
      //   rect.width // 节点的宽度
      //   rect.height // 节点的高度
      // }).exec()



      // wx.createSelectorQuery().selectAll('.selector_single').boundingClientRect(function (rects) {
      //   rects.forEach(function (rect) {
      //     rect.id // 节点的ID
      //     rect.dataset // 节点的dataset
      //     rect.left // 节点的左边界坐标
      //     rect.right // 节点的右边界坐标
      //     rect.top // 节点的上边界坐标
      //     rect.bottom // 节点的下边界坐标
      //     rect.width // 节点的宽度
      //     rect.height // 节点的高度
      //   })
      // }).exec()





      //self.getFields();
    }, 800)


   // console.log('onLoad')
    //this.getFields();
  },
  getFields() {
    wx.createSelectorQuery().selectAll('#selector_Gender').fields({
      dataset: true,
      size: true,
      scrollOffset: true,
      properties: ['scrollX', 'scrollY'],
      computedStyle: ['margin', 'backgroundColor'],
      context: true,
    }, function(res) {
      res.dataset // 节点的dataset
      res.width // 节点的宽度
      res.height // 节点的高度
      res.scrollLeft // 节点的水平滚动位置
      res.scrollTop // 节点的竖直滚动位置
      res.scrollX // 节点 scroll-x 属性的当前值
      res.scrollY // 节点 scroll-y 属性的当前值
      // 此处返回指定要返回的样式名
      res.margin
      res.backgroundColor
      res.context // 节点对应的 Context 对象
    }).exec()
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {
    initAreaPicker({
      //   //hideDistrict: true, // 是否隐藏区县选择栏，默认显示
    });
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {

  },
}))
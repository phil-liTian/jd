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
    title: '成为会员',
    backgroundValue: 'rgba(255, 255, 255, 0)',
    mobile: '',//手机信息
    haveBindCardFieldsList: false,//是否绑定卡
    bindCardFieldsList: {},//绑卡信息
    isShowPWD: false,
    btnName: '提交',
    btnDisabled: false,
    date: '1985-01-01',
    selectOpen: {//是否开卡选择
      range: {
        "selectOpen": [{ ID: "1", Name: "是", Status: 1 }, { ID: "2", Name: "否", Status: 0 }]
      },
      selectVal: {}
    },
    selectHaveBaby: {//是否有宝宝
      range: {
        "selectHaveBaby": [{ ID: "1", Name: "是", Status: 1 }, { ID: "2", Name: "否", Status: 0 }]
      },
      selectVal: {
        "selectHaveBaby":1
      }
    },
    selectOpenValue: 1,//是否开通储值卡 1：是；2：否 //2021-10-22 默认开通 //2021-11-12,再次修改开通
    selectHaveBabyValue: false,// true,//是否有宝宝
    arrSelector: {
      range: {}, //[{ Gender: [{ id: 1, name: '男' }, { id: 2, name: '女' }] }, { Education: [{ id: 1, name: '1111' }, { id: 2, name: '2222' }] }]
      selectVal: {
        // Gender:1,
        // Education:2
      }
    },
    arrSelectorDefined: {
      range: { Gender: [{ ID: 1, Name: '男' }, { ID: 2, Name: '女' }], Credentials: [{ ID: "1", Name: "身份证", Status: 0 }] },// { Education: [{ id: 1, Name: '1111' }, { id: 2, Name: '2222' }] },
      selectVal: {
        // Gender:1,
        // Education:2
      }
    },
    arrSelectorIndex: 0,
    //自定义储值卡内容信息存储
    arrTextDefined: {},
    arrDateDefined: {},
    multiSelectorDefined: {
      range: {},
      selectVal: {}
    },
    arrRadioBtnDefined: {
      range: { Gender: [{ ID: 1, Name: '男', Status: 0 }, { ID: 2, Name: '女', Status: 0 }] },
      selectVal: {}
    },
    arrCheckBoxDefined: {
      range: {},
      selectVal: {}
    },
    arrRegionDefined: {
      range: {},
      selectVal: {},
      customItem: '全部'
    },
    arrPlateNoDefined: {},
    arrPhotoDefined: {
      uploadImgLength: {},
      Photo: {},
      flagSubmit: false
    },
    arrMultiDropdownDefined: {
      range: {},
      selectVal: {},
      selectFinal: {}
    },
    defindedRangeData: {},//自定义数据range
    requireRanageData: {},//后台请求数据range
    multipleRangeData: [],//宝宝信息数据range(多重数据)
    //后台读取储值卡内容信息存储
    arrText: {},//文字框
    arrDate: {},//选择日期框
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
    arrMultiDropdown: {
      range: {},
      selectVal: {},
      selectFinal: {}
    },
    settings: '',
    isDisabled: true,
    disabled: 'disabled',
    redirectUrl: '',
    type: '',
    paramBtoA: 1111,
    afterThirdCard: 0,
    businessSourceID: 0,//业务来源ID
    businessSourceData: null,//业务来源自定义数据
    chooseBindCardFieldsList: [
      {
        DefaultValue: "",
        Desc: "开通储值账户",
        Field: null,
        ID: 1,
        Icon: "sp_mall/af/f0/60/52-cf7e-45e7-bddf-94828d7777c5.png",
        IsCard: true,
        IsDefaultValue: false,
        IsDisplay: true,
        IsModify: true,
        IsMust: false,
        IsPre: true,
        MaxLength: 10,
        MinLength: 2,
        Name: "selectOpen",
        OpenMallCardField: 0,
        OptionsRelationsCModel: [{ ID: "1", Name: "是", Status: 1 }, { ID: "2", Name: "否", Status: 0 }],
        PlaceHolder: "请选择",
        Sort: 1,
        Type: 7,
        Value: null
      }
    ],
    babyInfoFieldsList: [
      {
        DefaultValue: "",
        Desc: "是否有宝宝",
        Field: null,
        ID: 1,
        Icon: "sp_mall/af/f0/60/52-cf7e-45e7-bddf-94828d7777c5.png",
        IsCard: true,
        IsDefaultValue: false,
        IsDisplay: true,
        IsModify: true,
        IsMust: true,
        IsPre: true,
        MaxLength: 10,
        MinLength: 2,
        Name: "selectHaveBaby",
        OpenMallCardField: 0,
        OptionsRelationsCModel: [{ ID: "1", Name: "是", Status: 1 }, { ID: "2", Name: "否", Status: 0 }],
        PlaceHolder: "请选择",
        Sort: 1,
        Type: 7,
        Value: null
      }
    ],
    recomondInfoList: [
      {
        DefaultValue: "",
        Desc: "推荐人编号",
        Field: null,
        ID: 1,
        Icon: "sp_mall/af/f0/60/52-cf7e-45e7-bddf-94828d7777c5.png",
        IsCard: true,
        IsDefaultValue: false,
        IsDisplay: true,
        IsModify: true,
        IsMust: false,
        IsPre: true,
        MaxLength: 10,
        MinLength: 2,
        Name: "RecommenderNo",
        OpenMallCardField: 0,
        OptionsRelationsCModel: [],
        PlaceHolder: "请输入编号",
        Sort: 1,
        Type: 1,
        Value: null
      }
    ],
    babyInfoList: [

    ],
    //基本信息填写
    basicRequiredFieldsList: [
      {
        "ID": 1,
        "Field": null,
        "OptionsRelationsCModel": [],
        "OpenMallCardField": 0,
        "Name": "UserName",
        "Desc": "姓名",
        "Icon": "sp_mall/af/f0/60/52-cf7e-45e7-bddf-94828d7777c5.png",
        "PlaceHolder": "请输入姓名",
        "Value": null,
        "Type": 1,
        "MinLength": 2,
        "MaxLength": 10,
        "IsCard": true,
        "IsMust": false,
        "IsModify": false,
        "Sort": 1,
        "IsPre": true,
        "IsDisplay": true,
        "IsDefaultValue": false,
        "DefaultValue": ""
      },
      {
        "ID": 2,
        "Field": null,
        "OptionsRelationsCModel": [{
          "ID": "1",
          "Name": "男",
          "Status": 0
        }, {
          "ID": "2",
          "Name": "女",
          "Status": 0
        }],
        "OpenMallCardField": 2,
        "Name": "Gender",
        "Desc": "性别",
        "Icon": "sp_mall/f5/bf/11/d8-4a8d-41f9-a3b7-16255b66453d.png",
        "PlaceHolder": "请选择(必填)",
        "Value": null,
        "Type": 4,
        "MinLength": 0,
        "MaxLength": 0,
        "IsCard": true,
        "IsMust": true,
        "IsModify": true,
        "Sort": 2,
        "IsPre": true,
        "IsDisplay": true,
        "IsDefaultValue": false,
        "DefaultValue": ""
      },
      {
        "ID": 3,
        "Field": null,
        "OptionsRelationsCModel": [],
        "OpenMallCardField": 4,
        "Name": "Birthday",
        "Desc": "出生年月",
        "Icon": "sp_mall/46/59/34/be-bce7-403a-bb21-fecdb5c1d0dd.png",
        "PlaceHolder": "请选择(必填)",
        "Value": null,
        "Type": 6,
        "MinLength": 0,
        "MaxLength": 0,
        "IsCard": true,
        "IsMust": true,
        "IsModify": true,
        "Sort": 3,
        "IsPre": true,
        "IsDisplay": true,
        "IsDefaultValue": false,
        "DefaultValue": ""
      },
      {
        "ID": 4,
        "Field": null,
        "OptionsRelationsCModel": [],
        "OpenMallCardField": 0,
        "Name": "phone",
        "Desc": "手机号码",
        "Icon": "sp_mall/28/6c/ac/83-8234-42ee-9ffb-07f64a532bee.png",
        "PlaceHolder": "请输入手机号码",
        "Value": null,
        "Type": 1,
        "MinLength": 8,
        "MaxLength": 18,
        "IsCard": true,
        "IsMust": true,
        "IsModify": true,
        "Sort": 5,
        "IsPre": true,
        "IsDisplay": true,
        "IsDefaultValue": true,
        "DefaultValue": ""
      },//删除证件类型、证件号码、地区、地址 2021-11-12
    ],
    //宝宝信息填写
    babyRequiredFieldsList: [
      {
        "ID": 1,
        "Field": null,
        "OptionsRelationsCModel": [],
        "OpenMallCardField": 0,
        "Name": "UserName",
        "Desc": "宝宝姓名",
        "Icon": "sp_mall/af/f0/60/52-cf7e-45e7-bddf-94828d7777c5.png",
        "PlaceHolder": "请输入姓名(必填)",
        "Value": null,
        "Type": 1,
        "MinLength": 2,
        "MaxLength": 10,
        "IsCard": true,
        "IsMust": true,
        "IsModify": true,
        "Sort": 1,
        "IsPre": true,
        "IsDisplay": true,
        "IsDefaultValue": false,
        "DefaultValue": ""
      },{
        "ID": 2,
        "Field": null,
        "OptionsRelationsCModel": [],
        "OpenMallCardField": 4,
        "Name": "Birthday",
        "Desc": "宝宝生日",
        "Icon": "sp_mall/46/59/34/be-bce7-403a-bb21-fecdb5c1d0dd.png",
        "PlaceHolder": "请选择出生日期",
        "Value": null,
        "Type": 6,
        "MinLength": 0,
        "MaxLength": 0,
        "IsCard": true,
        "IsMust": false,
        "IsModify": true,
        "Sort": 3,
        "IsPre": true,
        "IsDisplay": true,
        "IsDefaultValue": false,
        "DefaultValue": ""
      }, //宝宝信息去除学校2021-11-12
    ],
    definedSettings: {},
    multipleSettings: [],
    detailAddress: "",
    bindCardSettings: {},
    checkRightBox: true,
    depositConfig: "",
    remmandPhone: ""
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
  getParams: function (fixurl) {
    var options = {}
    var paramsArr = []
    if (fixurl.indexOf('?') > 0) {
      paramsArr = fixurl.substring(fixurl.indexOf('?') + 1).split('&')
      if (paramsArr.length > 0) {
        for (var i in paramsArr) {
          options[paramsArr[i].split('=')[0]] = paramsArr[i].split('=')[1]
        }
      }
    }
    return options
  },
  getUserInfoByUID: function (qrResult, callback) {
    ;
    let url = getApp().globalData.domain + "api/custom/common/GetUserMobileByParam";
    let uid = qrResult.toString();
    common.invokeAPI(url, {
      MallID: getApp().globalData.mallId,
      UID: uid
    }, {
      successCallback: (res) => {
        if (res.d && res.m == 1) {
          
          callback(res.d)
        }
      },
      errorCallback: (res) => {
        
        console.log(res + "getUserInfoByUID");
        if (common.isNullOrEmpty(res.e)) {
          common.showToast(res.e);
        }
      }
    })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    console.log("------> /obc/index/index")
    wx.showLoading({
      title: '加载中',
    })
    
    console.log(options.redirectUrl || '')
    var redirectUrl = options.redirectUrl || '';
    redirectUrl = decodeURIComponent(redirectUrl);

    //处理redirectUrl中带的shareUID参数
    if (!common.isNullOrEmpty(redirectUrl)) {
      var params = this.getParams(redirectUrl)
      
      if (!common.isNullOrEmpty(params.ShareUID)) {
        // common.setCookie(siteCommon.Cookie_InviterID, params.ShareUID)
        this.setData({
          ShareUID: params.ShareUID
        })
        this.getUserInfoByUID(params.ShareUID, (res1) => {
          ;
          let phone = res1;
          var nPhone = phone.substr(0, 3) + '****' + phone.substring(7, 11);
          this.setData({
            ['arrTextDefined.RecommenderNo']: phone,
            remmandPhone: nPhone
          })
        });
      }
    }
    //.....

    var opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl, options);
    var cookieRedirectUrl = common.getCookie(siteCommon.Cookie_User_Login_BackUrl);
    if (!redirectUrl && !!cookieRedirectUrl) {
      redirectUrl = cookieRedirectUrl;
    }

    this.setData({
      redirectUrl: redirectUrl,
      type: options._type || '',
      afterThirdCard: options._afterThirdCard || 0,
      businessSourceID: opsdata.ops_id || 0,
      businessSourceData: opsdata.ops_data || ''
    })
    if (this.data.type == 'choosecard') {
      this.setData({
        title: '换卡'
      })
    }
    common.setCookie(siteCommon.Cookie_User_Login_BackUrl, encodeURIComponent(redirectUrl));
    common.setCookie("selectOpenValue", 1);
    this.checkUserByMobile();
    this.getDepositConfig();
    //初始化添加一个宝宝
    let selectHaveBabyValue = this.data.selectHaveBabyValue;
    if (selectHaveBabyValue) {
      let l = this.data.babyInfoList.length;
      if (l == 0) {
        this.addBabyInfo();
      }
    } else {
      this.setData({
        babyInfoList: [],
        multipleRangeData: []
      })
    }
  },

  //根据手机号查该用户是否存在
  checkUserByMobile: function () {
    var self = this;
    var mobile = !common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_Mobile)) && common.getCookie(siteCommon.Cookie_Mobile) != 'null' ? common.getCookie(siteCommon.Cookie_Mobile) : '';
    self.setData({
      mobile: mobile,
      ['arrTextDefined.phone']: mobile
    });

    var paramD = {
      MallID: app.globalData.mallId,
      Mobile: mobile
    }
    common.invokeAPI(api.LiteAppCheckUserByMobileForOBC, paramD, {
      successCallback: function (res) {
        console.log("LiteAppCheckUserByMobileForOBC: " + res)
        self.setData({
          haveBindCardFieldsList: res.d.HaveBindCardFieldsList
        });
        if (!self.data.type == 'choosecard') {
          //已是本商场会员，返回上一页
          if (!!res.d.IsMallCard) {
            common.showToast('您已是会员');
            setTimeout(function () {
              common.goRoutePage(self.data.redirectUrl, "reLaunch");
            }, 2000)
            return false;
          }
          //跳至选卡页
          console.log("跳转choosecard")
          if (!!res.d.IsChooseCard) {
            var urlnew = '/views/user/obc/choosecard_c/choosecard' + '?redirectUrl=' + encodeURIComponent(self.data.redirectUrl);
            if (self.data.businessSourceID != 0) {
              urlnew += "&_ops_id=" + self.data.businessSourceID;
            }
            if (!common.isNullOrEmpty(self.data.businessSourceData)) {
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
      },
      errorCallback: function (res) {
        if (res.m == 327) {
          wx.redirectTo({
            url: '/views/user/user/bindmobile/bindmobile?_type=obc',
          })
          return false;
        }
        common.showToast(res.e);
      }
    })
  },

  /**
   * 根据不同的信息模块设置range数据
   * @param {*} openCardList 
   */
  setRangeData: function (openCardList, source) {
    
    let self = this;
    let radioBtnList = [];
    let selectorList = [];
    let multiSelectorList = [];
    let checkBoxList = [];
    let dateList = [];
    let multiDropdownList = [];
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
          multiDropdownList.push(JSON.parse('{"' + item.Name + '":' + JSON.stringify(item.OptionsRelationsCModel) + '}'));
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
    for (var item of multiDropdownList) {
      for (var i in item) {
        multiDropdownObj[i] = JSON.parse(item[i][0].Name);
      }
    }
    //后台读取储值卡内容信息存储
    let rangeData = {
      arrSelector: {
        range: selectorObj,
        selectVal: {
        }
      },
      arrText: {},//文字框
      arrDate: dateObj,//选择日期框
      multiSelector: {
        range: multiSelector,
        selectVal: {}
      },
      arrRadioBtn: {
        range: radioBtnObj,
        selectVal: {}
      },
      arrCheckBox: {
        range: checkboxObj,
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
      arrMultiDropdown: {
        range: multiDropdownObj,
        selectVal: {},
        selectFinal: {}
      }
    };
    if (source == "multiple") {  //多重数据展示

      let rangeDataList = this.data.multipleRangeData;
      rangeDataList.push(rangeData);
      // this.data.multipleRangeData.join(rangeDataList);
      this.setData({
        multipleRangeData: rangeDataList
      })
    } else {
      //多级联动下拉框 end
      self.setData({
        'arrDate': dateObj, //日期
        ['arrSelector.range']: selectorObj, //选择框
        'multiSelector.range': multiSelector,  //多选
        'arrRadioBtn.range': radioBtnObj,
        'arrCheckBox.range': checkboxObj,
        'arrMultiDropdown.range': multiDropdownObj,
      })
    }
  },
  //展示开卡字段
  bindCardFieldsList: function () {
    
    var self = this;
    common.invokeAPI(api.UserGetMallCardSetting, {
      MallID: app.globalData.mallId
    }, {
      successCallback: function (res) {
        wx.hideLoading();
        var openCardList;
        if (self.data.afterThirdCard == 0 && !!res.d.IsBindCard) {
          var urlnew = '/views/user/obc/choosecard_c/choosecard?_type=bindCard' + '&redirectUrl=' + encodeURIComponent(self.data.redirectUrl);
          if (self.data.businessSourceID != 0) {
            urlnew += "&_ops_id=" + self.data.businessSourceID;
          }
          if (!common.isNullOrEmpty(self.data.businessSourceData)) {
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
        //根据返回数据设置range数据
        self.setRangeData(openCardList);

        let hasPwd = res.d.HaveAppPassword;
        self.setData({
          disabled: false,
          bindCardFieldsList: openCardList,
          isShowPWD: hasPwd,
          btnName: hasPwd ? '下一步' : '提交'
        })

      }
    })
  },

  //绑定多级下拉框的选项值
  bindMultiDropdownRange: function (e) {
    let id = e.currentTarget.dataset.id;
    this.selectComponent('#' + id).showMultiDropDown();
  },

  addBabyInfo: function () {
    let babyInfoArray = this.data.babyRequiredFieldsList;
    this.setRangeData(babyInfoArray, "multiple");
    let newArray = this.data.babyInfoList;
    newArray.push(babyInfoArray);
    this.setData({
      babyInfoList: newArray
    })
    this.setData({
      ['selectHaveBaby.selectVal.selectHaveBaby']: 0,
      selectHaveBabyValue: true
    });
  },
  deleteBabyInfo: function (e) {
    let index = e.currentTarget.dataset.index;
    let newArray = this.data.babyInfoList;
    let newArrayRange = this.data.multipleRangeData;
    newArray.splice(index, 1);
    newArrayRange.splice(index, 1);
    this.setData({
      babyInfoList: newArray,
      multipleRangeData: newArrayRange
    })
    if (this.data.babyInfoList.length == 0) {
      this.setData({
        ['selectHaveBaby.selectVal.selectHaveBaby']: 1,
        selectHaveBabyValue: false
      });
    }
  },
  //多级下拉框选中值
  confirmMultiDropdownPicker: function (e) {
    if (!e) {
      return false;
    }
    let name = e.currentTarget.dataset.name;
    this.setData({
      ['arrMultiDropdown.selectVal.' + name + '.address']: e.detail.address,
      ['arrMultiDropdown.selectVal.' + name + '.selected']: e.detail.selected,
    })
  },


  //绑定下拉框的选项值
  bindSelectorRange: function (e) {
    console.log(e)
    var self = this;
    var targetName = e.currentTarget.dataset.name;
    for (let i in self.data.arrSelector.range) {

    }
    self.setData({
      arrSelectorIndex: 1
    })
    console.log(arr)
  },

  //多选类
  bindMultiSelectorTap: function (e) {
    var self = this;
    var target = e.currentTarget.dataset.boxname;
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
        if (item.Status == 1) { } else { }
      }
      resArr.push(item);
      console.log(idList)
    }
    self.setData({
      ['multiSelector.range.' + target]: resArr,
      ['multiSelector.selectVal.' + target]: idList
    })
  },
  //是否有宝宝
  changeSelectHaveBabyRange: function (e) {
    let tarName = e.currentTarget.dataset.name;
    let value = e.detail.value;
    console.log('tarName：' + tarName+",value:"+value);
    this.setData({
      ['selectHaveBaby.selectVal.' + tarName]: value,
      selectHaveBabyValue: value == 0 ? true : false
    });
    let selectHaveBabyValue = this.data.selectHaveBabyValue;
    if (selectHaveBabyValue) {
      let l = this.data.babyInfoList.length;
      if (l == 0) {
        this.addBabyInfo();
      }
    } else {
      this.setData({
        babyInfoList: [],
        multipleRangeData: []
      })
    }
  },
  //是否开通储值卡显示
  changeSelectOpenRange: function (e) {
    var self = this;
    let tarName = e.currentTarget.dataset.name;
    let value = e.detail.value;
    let selectOpenValue = (value == 0) ? 1 : 2;
    self.setData({
      ['selectOpen.selectVal.' + tarName]: value,
      selectOpenValue,
      ['areaPicker.address']: ""
    });
    common.setCookie("selectOpenValue", selectOpenValue);
  },
  //修改下拉框选值
  changeSelectorRange: function (e) {
    var self = this;
    let tarName = e.currentTarget.dataset.name;

    let from = e.currentTarget.dataset.from ? e.currentTarget.dataset.from : "";
    let index = e.currentTarget.dataset.index;
    if (from == "defined") {
      self.setData({
        ['arrSelectorDefined.selectVal.' + tarName]: e.detail.value
      });
    } else if (from == "multiple") {
      self.setData({
        [`multipleRangeData[${index}].arrSelector.selectVal.` + tarName]: e.detail.value
      });
    } else {
      self.setData({
        ['arrSelector.selectVal.' + tarName]: e.detail.value
      });
    }

  },
  changeSelectorRangeDefined: function (e) {
    var self = this;
    let tarName = e.currentTarget.dataset.name;

    self.setData({
      ['arrSelector.selectVal.' + tarName]: e.detail.value
    });
  },
  pickerinput: function () {
    wx.hideKeyboard();
    if (!!this.selectComponent("#platekeyBoard")) {
      this.selectComponent("#platekeyBoard").hidePanel_N();
    }
  },
  //获取输入框焦点
  inputFocus: function (e) {
    var self = this;
    if (!!self.selectComponent("#platekeyBoard")) {
      self.selectComponent("#platekeyBoard").hidePanel_N();
    }
  },
  //单行文本
  bindText: function (e) {
    var self = this;
    let tarName = e.currentTarget.id;
    let from = e.currentTarget.dataset.from;
    let index = e.currentTarget.dataset.index;
    if (from == "defined") {
      self.setData({
        ['arrTextDefined.' + tarName]: e.detail.value
      })
    } else if (from == "multiple") {
      self.setData({
        [`multipleRangeData[${index}].arrText.` + tarName]: e.detail.value
      })
    } else {
      self.setData({
        ['arrText.' + tarName]: e.detail.value
      })
    }

  },
  bindTextDetailAddress: function (e) {
    let value = e.detail.value;
    this.setData({
      detailAddress: value
    })
  },

  //日期控件
  bindDateChange: function (e) {
    var self = this;
    let tarName = e.currentTarget.dataset.name;
    let from = e.currentTarget.dataset.from;
    let index = e.currentTarget.dataset.index;
    if (from == 'defined') {
      this.setData({
        ['arrDateDefined.' + tarName]: e.detail.value
      })
    } else if (from == "multiple") {
      self.setData({
        [`multipleRangeData[${index}].arrDate.` + tarName]: e.detail.value
      });
    } else {
      this.setData({
        ['arrDate.' + tarName]: e.detail.value
      })
    }

  },

  //车牌号 
  _tapEvent: function (e) {
    let tarName = e.currentTarget.dataset.name;
    let plateNo = e.detail.plateNo;
    this.setData({
      ['arrPlateNo.' + tarName]: plateNo
    });
  },

  //单选类 radio button
  bindRadioBtnTap: function(e) {
    
    var self = this;
    wx.hideKeyboard();
    var target = e.currentTarget.dataset.boxname;
    let from = e.currentTarget.dataset.from;
    let index = e.currentTarget.dataset.index;
    var multiIDs = [];
    var dataList = [];
    if (from == 'defined') {
      dataList = self.data.arrRadioBtnDefined.range[target];
    } else if (from == "multiple") {
      dataList = self.data.multipleRangeData[index].range[target];
    } else {
      dataList = self.data.arrRadioBtn.range[target];
    }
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
        if (from == 'defined') {
          self.setData({
            ['arrRadioBtnDefined.selectVal.' + target]: idList
          })
        } else if (from == "multiple") {
          self.setData({
            [`multipleRangeData[${index}].arrRadioBtn.selectVal.` + tarName]: idList
          });
        } else {
          self.setData({
            ['arrRadioBtn.selectVal.' + target]: idList
          })
        }
  
      }else{
        let idList = [];
        item.Status = 0;
        if (idList.indexOf(item.ID) >= 0) {
          idList.splice(idList.indexOf(item.ID), 1);
        }
      }
      resArr.push(item);
    }
    if (from == 'defined') {
      self.setData({
        ['arrRadioBtnDefined.range.' + target]: resArr
      })
    } else if (from == "multiple") {
      self.setData({
        [`multipleRangeData[${index}].arrRadioBtnDefined.range.` + tarName]: resArr
      });
    } else {
      self.setData({
        ['arrRadioBtn.range.' + target]: resArr
      })
    }
  },

  //多选类 checkbox
  bindCheckboxTap: function (e) {
    var self = this;
    var target = e.currentTarget.dataset.boxname;
    var multiIDs = [];

    var dataList = self.data.arrCheckBox.range[target];
    let idList = [];

    for (let item of dataList) {
      if (item.Status == 1) {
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
  hideAreaPicker: function (evet) {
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
  checkMallCard: function () {
    var self = this;
    //判断是否是绑卡字段
    if (!!self.data.haveBindCardFieldsList) {
      let paramD = {
        MallID: app.globalData.mallId,
        Mobile: self.data.mobile,
        BindSearchType: 1
      };
      common.invokeAPI(api.UserGetThirdCardList, paramD, {
        successCallback: function (res) {
          var cardList = res.d.ThirdCardList;
          self.setData({
            disabled: false
          })
          if (res.d.OVList && cardList) {
            var urlnew = '/views/user/obc/choosecard_c/choosecard' + '?redirectUrl=' + encodeURIComponent(self.data.redirectUrl);
            if (self.data.businessSourceID != 0) {
              urlnew += "&_ops_id=" + self.data.businessSourceID;
            }
            if (!common.isNullOrEmpty(self.data.businessSourceData)) {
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
        successCallback: function (res) {
          //如果需要设置密码
          console.log("isShowPWD = " + self.data.isShowPWD)
          console.log("!!isShowPWD = " + !!self.data.isShowPWD)
          if (!!self.data.isShowPWD) {
            self.setData({
              disabled: false
            })
            common.setCookie(siteCommon.Cookie_User_OBC_Settings, settings);
            var urlnew = '/views/user/obc/password_c/password?redirectUrl=' + encodeURIComponent(self.data.redirectUrl);
            if (self.data.businessSourceID != 0) {
              urlnew += "&_ops_id=" + self.data.businessSourceID;
            }
            if (!common.isNullOrEmpty(self.data.businessSourceData)) {
              urlnew += "&_ops_data=" + self.data.businessSourceData;
            }
            wx.redirectTo({
              url: urlnew,
            })
            return false;
          } else {
            console.log("self.openOrBindCard(settings) ")
            self.openOrBindCard(settings);
          }
        },
        errorCallback: function (res) {
          self.setData({
            disabled: false
          })
          common.showToast(res.e);
        }
      })
    }

  },

  //开卡 绑卡
  openOrBindCard: function (settings) {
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

    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
        common.setCookie(siteCommon.Cookie_UidName, res.d.UID);
        user_global.setStepList(siteCommon.Cookie_User_OBC_Steps, 'openorbindcard');
        self.setData({
          disabled: false
        })
        wx.navigateTo({
          url: '/views/user/obc/success_c/success',
        })
      },
      errorCallback: function (res) {
        self.setData({
          disabled: false
        })
        if (res.m == 307) {
          common.showToast('已是本商场会员');
          common.goRoutePage(self.data.redirectUrl, "reLaunch");
        } else {
          common.showToast(res.e);
        }
      }
    });
  },

  //上传图片和删除图片时判断提交按钮状态，以及留言状态
  uploadStatus: function (e) {
    let tarName = e.currentTarget.dataset.name;
    if (e.detail.hasOwnProperty('folderFilePaths')) {
      let value = e.detail.folderFilePaths.length ? e.detail.folderFilePaths.join(',') : '';
      this.setData({
        ['arrPhoto.Photo.' + tarName]: value
      })
    }
  },
  /**
   * 点击地址选择框的确定按钮
   */
  cfmbtap: function () {
    this.data.areaPicker._bottom = '-100%'
    this.setData({
      areaPicker: this.data.areaPicker,
    })
  },
  /**
   * 点击地址选择框的取消按钮
   */
  canceltap: function () {
    this.setData({
      "areaPicker._bottom": '-100%',
    })
  },
  /**
   * 点击选择地区
   */
  getSelecedData: function (e) {
    var tarName = e.currentTarget.dataset.name;
    ;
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
  //按钮提交信息
  submitBtn() {
    this.setData({
      disabled: 'disabled',
    });

    this.submitData();
  },
  //自定义验证信息
  submitDataDefined: function () {
    if (this.data.selectOpenValue == 1) {
      //定制版验证
      let cardFieldsList = this.data.basicRequiredFieldsList;
      let arrText = this.data.arrTextDefined;
      let arrDate = this.data.arrDateDefined;
      let arrSelector = this.data.arrSelectorDefined;
      let arrSelectorVal = this.data.arrSelectorDefined.selectVal;
      let arrPhoto = this.data.arrPhoto;
      let arrPlateNo = this.data.arrPlateNo;
      var arrRadioBtn = this.data.arrRadioBtnDefined.selectVal;
      let arrMultiSelector = this.data.multiSelectorDefined.selectVal;
      let arrCheckbox = this.data.arrCheckBoxDefined.selectVal;
      let babyInfoList = this.data.babyInfoList;
      let selectHaveBabyValue = this.data.selectHaveBabyValue;

      if (!selectHaveBabyValue) {
        if (this.submitData({
          cardFieldsList, arrText, arrDate, arrSelector, arrSelectorVal, arrPhoto, arrPlateNo, arrRadioBtn, arrMultiSelector, arrCheckbox
        }, "defined")) {


          this.setDefinedSettings();
          this.checkMallCard();

        };
      } else if (selectHaveBabyValue == "请选择") {
        if (this.submitData({
          cardFieldsList, arrText, arrDate, arrSelector, arrSelectorVal, arrPhoto, arrPlateNo, arrRadioBtn, arrMultiSelector, arrCheckbox
        }, "defined")) {
          common.showToast('请选择是否有宝宝');
        }
      } else if (selectHaveBabyValue) {
        if (this.submitData({
          cardFieldsList, arrText, arrDate, arrSelector, arrSelectorVal, arrPhoto, arrPlateNo, arrRadioBtn, arrMultiSelector, arrCheckbox
        }, "defined")) {
          //验证宝宝信息
          let multipleRangeData = this.data.multipleRangeData;
          let b = false;
          multipleRangeData.forEach((element, index) => {
            let cardFieldsList = babyInfoList[index];
            let arrText = element.arrText;
            let arrDate = element.arrDate;
            let arrSelector = element.arrSelector;
            let arrSelectorVal = element.arrSelector.selectVal;
            let arrPhoto = element.arrPhoto;
            let arrPlateNo = element.arrPlateNo;
            let arrRadioBtn = element.arrRadioBtn.selectVal;
            let arrMultiSelector = element.multiSelector.selectVal;
            let arrCheckbox = element.arrCheckBox.selectVal;
            b = this.submitData({
              cardFieldsList, arrText, arrDate, arrSelector, arrSelectorVal, arrPhoto, arrPlateNo, arrRadioBtn, arrMultiSelector, arrCheckbox
            }, "multiple");
          })
          if (b) {

            this.setDefinedSettings();//设置自定义字段
            this.checkMallCard();

          }
        }
      }
    } else {
      //标准版验证
      var cardFieldsList = this.data.bindCardFieldsList;
      var arrText = this.data.arrText;
      var arrDate = this.data.arrDate;
      var arrSelector = this.data.arrSelector;
      var arrSelectorVal = this.data.arrSelector.selectVal;
      var arrPhoto = this.data.arrPhoto;
      var arrPlateNo = this.data.arrPlateNo;
      var arrRadioBtn = this.data.arrRadioBtn.selectVal;
      var arrMultiSelector = this.data.multiSelector.selectVal;
      var arrCheckbox = this.data.arrCheckBox.selectVal;
      if (this.submitData({
        cardFieldsList, arrText, arrDate, arrSelector, arrSelectorVal, arrPhoto, arrPlateNo, arrRadioBtn, arrMultiSelector, arrCheckbox
      }, "standard")) {
        this.checkMallCard();
      };
    }

  },
  /**
   * 推荐人编号验证
   */
  checkRecommenderNo: function () {
    let RecommenderNo = this.data.arrTextDefined.RecommenderNo ? this.data.arrTextDefined.RecommenderNo : '';
    let reg = /^[0-9]*\d{10}$/g;
    let t = reg.test(RecommenderNo);
    return t;
  },
  /**
   * 
   * @param {w} param0 
   * @param {*} source 
   * 
   */
  setDefinedSettings: function () {
    console.log("definedSettings" + this.data.definedSettings);
    let str = this.data.definedSettings.replace(/'/g, '');
    let ds = JSON.parse(str);
    let ms = this.data.multipleSettings;

    let arr = new Array();
    if (ms.length > 0) {
      ms.forEach((e, i) => {
        let p = JSON.parse(e);
        let o = {
          "CName": p.UserName,
          "CGender": p.Gender ? p.Gender : '0',
          "CBirthday": p.Birthday,
          "CSchool": p.school
        }
        arr.push(o);
      })
    }
    // let Province = ds.ProvincialAreas.Province ? ds.ProvincialAreas.Province : ""
    // let City = ds.ProvincialAreas.City ? ds.ProvincialAreas.City : "";
    // let Districts = ds.ProvincialAreas.Districts ? ds.ProvincialAreas.Districts : "";
    // let cityAddress = Province ? (Province + " " + City + " " + Districts) : "";
    // let ProvinceID = ds.ProvincialAreas.ProvinceID ? ds.ProvincialAreas.ProvinceID : "";
    // let CityID = ds.ProvincialAreas.CityID ? ds.ProvincialAreas.CityID : "";
    // let DistrictsID = ds.ProvincialAreas.DistrictsID ? ds.ProvincialAreas.DistrictsID : "";
    // let CityCodes = ProvinceID ? (ProvinceID + "," + CityID + "," + DistrictsID) : "";
    let RecommenderNo = this.data.arrTextDefined.RecommenderNo ? this.data.arrTextDefined.RecommenderNo : "";
    let example = {
      "MallID": app.globalData.mallId,
      "Name": ds.UserName ? ds.UserName : "",
      "Gender": ds.Gender ? ds.Gender : "",
      "Birthday": ds.Birthday ? ds.Birthday : "",
      "Mobile": ds.phone ? ds.phone : "",
      "CertificateType": "",
      "IdentificationNumber": "",
      "City": "",//"北京 北京市 东城区",
      "CityCodes": "",
      "Address": "",
      "HadChild": ms.length,
      "RecommenderNo": RecommenderNo,
      "checkBox": "on",
      "Children": arr
    }

    common.setCookie("Cookie_Custom_OBC_BindCard_Settings", JSON.stringify(example));
    this.setData({
      bindCardSettings: JSON.stringify(example)
    })
  },

  /**
   * 标准版验证信息
   * */
  submitData: function ({
    cardFieldsList, arrText, arrDate, arrSelector, arrSelectorVal, arrPhoto, arrPlateNo, arrRadioBtn, arrMultiSelector, arrCheckbox
  }, source) {
    var self = this;
    var settings = '{';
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

            strArea = strArea.lastIndexOf(",") != -1 ? strArea.substring(0, strArea.lastIndexOf(",")) : "{";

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
            if (multiDropdownList == null || !multiDropdownList.hasOwnProperty(item.Name)) {
              self.setData({
                disabled: false
              });
              common.showToast('请选择' + item.Desc);
              return false;
            }
            for (var key in multiDropdownList) {
              if (key == item.Name) {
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
                strArea = strArea.lastIndexOf(",") != -1 ? strArea.substring(0, strArea.lastIndexOf(",")) : "{";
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
            for (let i in arrSel) {
              if (i == arrSelectorVal[item.Name]) {
                val = arrSel[i].ID;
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

            strArea = strArea.lastIndexOf(",") != -1 ? strArea.substring(0, strArea.lastIndexOf(",")) : "{";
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

                strArea = strArea.lastIndexOf(",") != -1 ? strArea.substring(0, strArea.lastIndexOf(",")) : "{";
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
            if (common.isNullOrEmpty(val1)) {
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
        //判断she 身份证 的正确性
        case 3:

          if (!common.isNullOrEmpty(val)) {
            if (common.isCardNo(val)) { } else {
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
            if (item.IsMust || !common.isNullOrEmpty(cTValue)) {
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

          if (!common.isNullOrEmpty(cType)) {
            each = '"CredentialsType":"' + cType + '",';
          }

          if (!common.isNullOrEmpty(cTValue)) {
            each += '"Credentials":"' + cTValue + '",';
          }
          break;
        default:
          each = '"' + item.Name + '":"' + val + '",';
          break;
      }
      settings += each;
      console.log(item);
    }
    settings = settings.lastIndexOf(",") > -1 ? settings.substring(0, settings.lastIndexOf(",")) + "}" : '{ }';


    console.log("settings" + settings);
    //识别source来源标准版的就直接写cookie
    if (source == "standard") {
      self.setData({
        settings: settings
      });
      common.setCookie(siteCommon.Cookie_User_OBC_BindCard_Settings, settings);
    } else if (source == "defined") {
      common.setCookie(siteCommon.Cookie_User_OBC_BindCard_Settings, settings);
      //自定义页面的基本信息写入
      this.setData({
        settings: settings,
        definedSettings: settings
      })
    } else if (source == "multiple") { //多重数据（宝宝信息）的数据写入
      let newArr = this.data.multipleSettings;
      newArr.push(settings);
      this.setData({
        multipleSettings: newArr
      })
    }
    if (self.data.type == 'choosecard') {
      let s = encodeURIComponent(self.data.redirectUrl);
      var urlnew = '/views/user/obc/choosecard_c/choosecard?_type=choosecarded' + '&redirectUrl=' + encodeURIComponent(self.data.redirectUrl);
      if (self.data.businessSourceID != 0) {
        urlnew += "&_ops_id=" + self.data.businessSourceID;
      }
      if (!common.isNullOrEmpty(self.data.businessSourceData)) {
        urlnew += "&_ops_data=" + self.data.businessSourceData;
      }
      wx.redirectTo({
        url: urlnew,
      })
      return;
    }
    return true
  },
  //扫描二维码
  scanQRCode: function (e) {
    let self = this;
    common.scanQRCode((res) => {
      let qrResult = res.result;
      self.getUserInfoByCardNo(qrResult, (res1) => {
        let phone = res1;
        var nPhone = phone.substr(0, 3) + '****' + phone.substring(7, 11);
        this.setData({
          remmandPhone: nPhone
        })
        e.detail.value = phone;
        self.bindText(e);
      });
    });
  },
  getUserInfoByCardNo: function (qrResult, callback) {
    let url = getApp().globalData.domain + "api/custom/common/GetUserMobileByParam";
    let cardNo = qrResult.toString();
    common.invokeAPI(url, {
      MallID: getApp().globalData.mallId,
      CardNo: cardNo
    }, {
      successCallback: (res) => {
        if (res.d && res.m == 1) {
          callback(res.d)
        }
      },
      errorCallback: (res) => {
        console.log(res + "errorRes");
        common.showToast("获取用户信息失败");
      }
    })

  },
  bindCheckout: function () {
    let t = this.data.checkRightBox;
    this.setData({
      checkRightBox: !t,
      disabled: !t ? 'false' : 'disabled'
    })
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    var self = this;
    setTimeout(function () {
    }, 800)
  },
  getFields() {
    wx.createSelectorQuery().selectAll('#selector_Gender').fields({
      dataset: true,
      size: true,
      scrollOffset: true,
      properties: ['scrollX', 'scrollY'],
      computedStyle: ['margin', 'backgroundColor'],
      context: true,
    }, function (res) {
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
   * 获取储值卡协议
   */
  getDepositConfig: function () {
    let url = app.globalData.domain + "/api/custom/Deposit/GetDepositConfig";
    common.invokeAPI(url, {
      MallID: app.globalData.mallId
    }, {
      successCallback: (res) => {
        if (res.d && res.m == 1) {
          this.setData({
            depositConfig: res.d.Agreement
          })
        }
      }
    })
  },
  openDepositConfig: function () {
    this.setData({
      showPop: true
    })
  },
  handlePopEnable: function () {
    this.setData({
      showPop: false
    })
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    initAreaPicker({
      //   //hideDistrict: true, // 是否隐藏区县选择栏，默认显示
    });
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
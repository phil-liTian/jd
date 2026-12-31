const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Component({

  /**
   * 组件的属性列表
   */
  properties: {
    porpdata: {
      type: String,
      value: '',
      observer: function (val) {
        if (!common.isNullOrEmpty(val)) {
          this.getData(val)
        }
      },
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    listdata: [],
    price: '',
    inputData: {},
    arrMultiDropdown: {
      range: {},
      selectVal: {},
      selectFinal: {},
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    getData(val) {
      let proid = val.split('-')[0]
      let t = val.split('-')[1]
      if (common.isNullOrEmpty(t)) {
        return
      }
      this.setData({
        price: t
      })
      common.invokeAPI(`${api.ApiRootUrl_Shopping}/ProductTemplate/GetProductTplData`,
        {
          MallID: getApp().globalData.mallId,
          ProductID: proid,
        }, {
        successCallback: res => {
          if (res.m === 1) {
            let arr = this.data.arrMultiDropdown
            arr.range.info = res.d?.GameTplPreviewList?.map((gameTpl, index) => {
              return {
                "code": (index + 1).toString(), // 使用索引作为编号
                "name": gameTpl.ChargeGame,
                "sub": gameTpl.GameList.ChargeRegion.map((region, subIndex) => {
                  return {
                    "code": (index + 1).toString() + (subIndex + 1).toString(), // 使用组合索引作为编号
                    "name": region.Name,
                    "sub": region.ChargeServer.map((server, serverIndex) => {
                      return {
                        "code": (index + 1).toString() + (subIndex + 1).toString() + (serverIndex + 1).toString(), // 使用组合索引作为编号
                        "name": server.Name
                      };
                    })
                  };
                })
              }
              // arr.range[gameTpl.ChargeGame] =
              //   gameTpl.GameList.ChargeRegion.map((region, subIndex) => {
              //     return {
              //       "code": (index + 1).toString() + (subIndex + 1).toString(), // 使用组合索引作为编号
              //       "name": region.Name,
              //       "sub": region.ChargeServer.map((server, serverIndex) => {
              //         return {
              //           "code": (index + 1).toString() + (subIndex + 1).toString() + (serverIndex + 1).toString(), // 使用组合索引作为编号
              //           "name": server.Name
              //         };
              //       })
              //     };
              //   })
            })
            let newinput = { inputinfo: { name: '充值金额', value: t } }
            res.d.Inputs.forEach(item => {
              newinput[item.Id] = { name: item.Name, value: '' }
            })
            this.setData({
              listdata: res.d,
              arrMultiDropdown: arr,
              inputData: newinput
            })
          }
        }
        ,
        errorCallback: () => { },
      })
    },

    inputStockMobile(e) {
      let tarObj = e.currentTarget.dataset.item
      this.setData({
        ['inputData.' + tarObj.Id]: { value: e.detail.value, name: tarObj.Name }
      })
    },
    //绑定多级下拉框的选项值
    bindMultiDropdownRange: function (e) {
      // wx.hideKeyboard();
      let id = e.currentTarget.dataset.id
      this.selectComponent('#' + id).showMultiDropDown()
    },
    //多级下拉框选中值
    confirmMultiDropdownPicker: function (e) {
      // wx.hideKeyboard();
      // if (!e) {
      //   return false
      // }

      let name = 'info'
      this.setData({
        ['arrMultiDropdown.selectVal.' + name + '.address']: e.detail.address,
        ['arrMultiDropdown.selectVal.' + name + '.codes']: e.detail.codes,
        ['arrMultiDropdown.selectVal.' + name + '.selected']: e.detail.selected,
      })
    },
  }
})
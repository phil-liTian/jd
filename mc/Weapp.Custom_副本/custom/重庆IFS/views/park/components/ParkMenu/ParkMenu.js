// components/ParkMenu/ParkMenu.js
const util = require('../../utils/util.js')
const common = require('../../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    buttonList: {
      type: Array,
      value: [],
      observer: function (newVal) {
        this.setData({
          // _buttonList: newVal
        })
      },
    },
    highLightIndex: {
      type: Number,
      value: -1,
      observer: function (newVal) {
        this.setData({
          _highLightIndex: newVal,
        })
      },
    },
    parkId: {
      type: Number,
      value: -1,
      observer: function (newVal) {
        if (newVal == -1) {
          return
        }
        this.setData({
          _pid: newVal,
        })
        this.getMenu()
      },
    },
    highBtnId: {
      type: Number,
      value: 0,
      observer: function (newVal) {
        this.setData({
          _btnId: newVal,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _highLightIndex: 0,
    _buttonList: [],
    _pid: -1,
    _btnId: 0,
    buttonFactory: [
      'mc/59/q8/x6/e4-2d57-4b57-aa8f-2695c3ed900d.png,mc/63/08/h8/e8-7e66-46b1-a1f2-f0b13479497b.png,mc/6b/04/ha/5e-8d6a-4339-87eb-b14af7117613.png', // 0车牌缴费|扫码缴费
      'mc/58/q6/x6/41-bac2-495b-b418-1d004b980637.png,mc/6a/03/ha/91-4c80-4aa4-923d-3cb43663edce.png', // 1记车位
      'mc/5a/q8/x0/8d-b559-4060-b6a2-8b472d49c865.png,mc/62/02/h1/57-aee9-4afb-a9b4-70780a488e86.png', // 2车位寻车|视频寻车
      'mc/35/ca/b8/7c-dd16-4cca-8890-1d3f12ccd7f8.jpg,mc/6b/00/hf/ed-9a5e-4b58-8666-018def3fed3c.png', // 3自定义链接
      'mc/52/ta/u2/09-c28f-44c9-9685-13d7e94ad73b.png,mc/69/03/hd/32-0ca4-4162-8960-ac01f8d8ddec.png', // 4车辆管理
      '', // 5预定车位
      'mc/6d/0b/fe/7a-457b-4be9-a6bf-163be22b8c0d.png,mc/6d/0b/fe/7a-457b-4be9-a6bf-163be22b8c0d.png', // 6缴费记录
    ],
    buttonFactoryCustom: [
      {
        ParkingButtonType: 0,
        ButtonIcon: 'mc/78/40/qf/a9-d0f7-48f2-b820-2f703c3cf690.png',
        ButtonIconNormal: 'mc/70/4f/qb/81-aeab-47f1-841e-05041b58e897.png',
        SubFunction: { Name: '车牌缴费' },
      },
      {
        ParkingButtonType: 2,
        ButtonIcon: 'mc/75/40/q4/0d-2be3-4eef-996f-b59960078cdf.png',
        ButtonIconNormal: 'mc/71/46/q5/04-d8ce-4e34-8cf6-e8919304fe14.png',
        SubFunction: { Name: '车位寻车' },
      },
      {
        ParkingButtonType: 2,
        ButtonIcon: 'mc/75/40/q4/0d-2be3-4eef-996f-b59960078cdf.png',
        ButtonIconNormal: 'mc/71/46/q5/04-d8ce-4e34-8cf6-e8919304fe14.png',
        SubFunction: { Name: '视频寻车' },
      },
      {
        ParkingButtonType: 3,
        ButtonIcon: 'mc/7f/ae/ob/79-5b51-438e-b7bf-da10a748cf84.png',
        ButtonIconNormal: 'mc/70/a7/oa/a9-6e46-4ad0-94c1-240a3f1d125b.png',
        SubFunction: { Name: '智能充电' },
      },
      {
        ParkingButtonType: 0,
        ButtonIcon: 'mc/7d/4e/qf/d7-45f2-4873-b830-3481cbf86e3c.png',
        ButtonIconNormal: 'mc/7e/48/q3/eb-161e-4b23-bbc2-a31f1fca81be.png',
        SubFunction: { Name: '扫码缴费' },
      },
      {
        ParkingButtonType: 6,
        ButtonIcon: 'mc/79/46/q7/02-35e2-4547-a2b3-4c516cbab1a8.png',
        ButtonIconNormal: 'mc/74/4b/q3/d4-bdc7-4968-80ae-86f608c2e2fe.png',
        SubFunction: { Name: '缴费记录' },
      },
      {
        ParkingButtonType: 4,
        ButtonIcon: 'mc/7a/4c/q3/80-5338-4abc-a889-bb8474c4194a.png',
        ButtonIconNormal: 'mc/7c/41/q6/c7-983b-484d-9914-0c1383e44068.png',
        SubFunction: { Name: '车辆管理' },
      },
    ],
    _sadata_my_cars: {
      _btnEvent: 'my_cars',
      event_type: 'click',
    },
    _sadata_pay_record: {
      _btnEvent: 'pay_record',
      event_type: 'click',
    },
  },
  lifetimes: {
    created () {
      var app = getApp()
      this.app = app

      // this.getMenu();
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    getMenu () {
      const curhandle = this

      if (curhandle.data._pid == 0) {
        // 如果外面传进来的Pid=0，则取第一个车场的PID

        util
          .invokeAPI_Util(util.apiPrefix('/Park/IndexList'), {
            MallID: curhandle.app.globalData.mallId,
          })
          .then(res => {
            if (util.isHasData(res)) {
              curhandle.setData({
                _pid: res.d[0].ID,
              })
              curhandle.getButtonList()
            } else {
              curhandle.setData({
                _buttonList: [],
              })
              this.triggerEvent('load', { bottom: 0 })
              return
            }
          })
      } else {
        curhandle.getButtonList()
      }
    },
    getButtonList: function () {
      const curhandle = this
      util
        .invokeAPI_Util(util.apiPrefix('/Park/ParkBaseInfoWithoutDesc'), {
          ParkID: curhandle.data._pid,
        })
        .then(res => {
          if (util.isHasData(res) && res.d.ParkingButtonList != null && Array.isArray(res.d.ParkingButtonList)) {
            let list = res.d.ParkingButtonList
            list.forEach(buttonItem => {
              buttonItem.className = curhandle.getMenuIconCss(
                buttonItem.ParkingButtonType,
                buttonItem.ButtonIcon,
                buttonItem.SubFunction.ID,
                buttonItem.ButtonUrl
              )

              buttonItem.isNormal = false // curhandle.data.buttonFactory[buttonItem.ParkingButtonType].indexOf(buttonItem.ButtonIcon) > -1
              if (!buttonItem.isNormal) {
                const item = curhandle.data.buttonFactoryCustom.find(itemSub => {
                  if(buttonItem.SubFunction.Name !== '自定义链接') {
                    return itemSub.SubFunction.Name === buttonItem.SubFunction.Name
                  } else {
                    return itemSub.SubFunction.Name === buttonItem.ButtonShowName
                  }
                })
                if (item) {
                  buttonItem.ButtonIcon = common.formatImgUrl(buttonItem.ButtonIcon, 60, 60, 1, 90, '_raw')
                  buttonItem.ButtonIconNormal = common.formatImgUrl(item.ButtonIconNormal, 60, 60, 1, 90, '_raw')
                } else {
                  buttonItem.ButtonIcon = common.formatImgUrl(buttonItem.ButtonIcon, 60, 60, 1, 90, '_raw')
                  buttonItem.ButtonIconNormal = ''
                }
              }
              let url = buttonItem.ButtonUrl,
                hash = url.split('#')[1],
                urlNow = url.split('#')[0],
                suffix = `_ops_id=5&_ops_data=${encodeURIComponent(buttonItem.ButtonShowName)}`,
                gotourl = !common.isNullOrEmpty(urlNow.match(/\?.*/)) ? `${urlNow}&${suffix}` : `${urlNow}?${suffix}`
              gotourl = hash ? `${gotourl}#${hash}` : gotourl
              buttonItem.ButtonUrl = gotourl
            })

            list = list.filter(item => item.IsUsed)
            if (list.length) {
              curhandle.setData(
                {
                  _buttonList: list,
                },
                () => {
                  wx.createSelectorQuery()
                    .in(this)
                    .select('#parkMenu')
                    .boundingClientRect(rect => {
                      if (rect != null) {
                        this.triggerEvent('load', { bottom: rect.height })
                      } else {
                        this.triggerEvent('load', { bottom: 0 })
                      }
                    })
                    .exec()
                }
              )
            } else {
              curhandle.setData({
                _buttonList: [],
              })
              this.triggerEvent('load', { bottom: 0 })
            }
          } else {
            curhandle.setData({
              _buttonList: [],
            })
            this.triggerEvent('load', { bottom: 0 })
          }
        })
    },
    gotoPage: function gotoPage (e) {
      let dataset = e.currentTarget.dataset
      let url = dataset.url
      let id = dataset.id
      // this.triggerEvent('tapProxy', {url: url, type: id, sadata: this.data.sadata})
      if (id == 54) {
        common.saAddEventArg(this.data._sadata_my_cars)
      } else if (id == 57) {
        common.saAddEventArg(this.data._sadata_pay_record)
      }
      if (common.isNullOrEmpty(url)) {
        return
      }
      common.goRoutePage(url, 'redirectTo', false, true)
    },
    getMenuIconCss: function (index, buttonIcon, subFunctionID, buttonUrl) {
      switch (index) {
      case 0:
        if (this.data.buttonFactory[index].indexOf(buttonIcon) >= 0) {
          if (subFunctionID == 6) {
            return 'Sicon-picon1' // 车牌缴费
          } else if (subFunctionID == 7) {
            return 'Sicon-picon5' // 扫码缴费
          }
        } else {
          return common.formatImgUrl(buttonUrl) // 如果是定制上传的，则直接返回button地址
        }
        return ''
        break
      case 1:
        if (this.data.buttonFactory[index].indexOf(buttonIcon) >= 0) {
          return 'Sicon-picon6' // 车牌缴费
        } else {
          return common.formatImgUrl(buttonUrl) // 如果是定制上传的，则直接返回button地址
        }
        return ''
        break
      case 2:
        if (this.data.buttonFactory[index].indexOf(buttonIcon) >= 0) {
          return 'Sicon-picon2' // 车位寻车|视频寻车
        } else {
          return buttonUrl // 如果是定制上传的，则直接返回button地址
        }
        return ''
        break
      case 3:
        if (this.data.buttonFactory[index].indexOf(buttonIcon) >= 0) {
          return 'Sicon-picon7' // 自定义链接
        } else {
          return common.formatImgUrl(buttonUrl) // 如果是定制上传的，则直接返回button地址
        }
        return ''
        break
      case 4:
        if (this.data.buttonFactory[index].indexOf(buttonIcon) >= 0) {
          return 'Sicon-picon4' // 车辆管理
        } else {
          return common.formatImgUrl(buttonUrl) // 如果是定制上传的，则直接返回button地址
        }
        return ''
        break
      case 5:
        if (this.data.buttonFactory[index].indexOf(buttonIcon) >= 0) {
          return 'Sicon-picon6' // 预定车位
        } else {
          return common.formatImgUrl(buttonUrl) // 如果是定制上传的，则直接返回button地址
        }
        return ''
        break
      case 6:
        if (this.data.buttonFactory[index].indexOf(buttonIcon) >= 0) {
          return 'Sicon-picon3' // 缴费记录
        } else {
          return common.formatImgUrl(buttonUrl) // 如果是定制上传的，则直接返回button地址
        }
        return ''
        break
      }
    },
  },
})

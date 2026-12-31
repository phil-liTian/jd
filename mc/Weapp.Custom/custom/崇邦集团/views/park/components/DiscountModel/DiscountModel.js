import { encryptJson } from '../../../../utils/util/util'
const trustdecision = require('../../../../utils/util/trustdecision.js')
const app = getApp()
const util = app.require('/utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    mallID: {
      type: Number,
      value: 0,
      observer: function(newVal, oldVal) {
        this._setMallID(newVal)
        // if (newVal != oldVal) {
        //   this.getDiscount()
        // }
      },
    },
    busiType: {
      type: Number,
      value: 0,
      observer: function(newVal) {
        this._setBusiType(newVal)
      },
    },
    title: {
      type: String,
      value: '商场优惠',
      observer: function(newVal) {
        this._setTitle(newVal)
      },
    },
    extraData: {
      type: Object,
      value: {},
      observer: function(newVal, oldVal) {
        if (Object.keys(newVal).length > 0) {
          this._setExtraData(newVal, newVal.MallID != oldVal.MallID)
          if (newVal.MallID != oldVal.MallID && newVal.mType == 0) {
            this.getDiscount()
          }
        }
      },
    },
    dType: {
      type: Number,
      value: -1,
      observer: function(newVal, oldVal) {
        if (newVal == -1) {
          return
        }
        this._dtypeChange(newVal)
      },
    },
    refreshData: {
      type: Object,
      value: {},
      observer: function(newVal) {
        this._setRefreshData(newVal)
      },
    },
    needFresh: {
      type: Boolean,
      value: false,
      observer: function(newVal) {
        if (newVal) {
          this.fresh()
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    //debug开关，用于测试数据
    _isDebug: false,

    _isShowHeadTitle: false,
    _title: '商场优惠',
    _mallID: 0, // 商场ID
    _type: 0, // 业务类型，,0（车场）,1（电影）,2（团购）
    _extraData: { NeedPayAmount: 0, canUse: true }, // 额外数据,NeedPayAmount应付金额
    infoItem: {}, //
    RightsRuleModelList: [], // 优惠项集合
    discountData: [], // 优惠数据信息集合
    _mappingData: [], // 映射关系
    _needRefresh: false, // 是否需要刷新
    _curItem: '',
    _discountLimitModel: {
      MutexList: [], // 互斥
      UpperList: [], // 上限
    }, // 优惠限制实体

    _isHasZero: false, //是否含有0元

    _isFinished_ic: false, //是否已智选
    IntelligentChoice: [], //智选列表

    _isShow: false, // 弹框相关参数
    _isShowTitle: true,
    _content: '',
    _hasCancel: true,
    cancelText: '取消',
    confirmText: '确定',
    //分类
    NumType: {
      queryNum: 0,
      deductNum: 1,
      rollbackNum: 2,
    },

    //请求前缀
    _urlPrifx: `${getApp().globalData.domain}api/discount/`, // 'http://localhost:56913/',
  },
  lifetimes: {
    attached() {
      // this.getDiscount()
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    async getDiscount() {
      let that = this
      let postData = {
        MallID: that.data.extraData.MallID,
        BusiType: that.data._type,
        BusiID: that.data.extraData.BusiID,
        NeedPayAmount: that.data._extraData.NeedPayAmount,
        ParkingMinutes: that.data._extraData.ParkingMinutes,
        ExtendFields: JSON.stringify(that.data._extraData),
        Platform: 1,
      }
      const encryptData = await encryptJson(postData)
      const blackBox = await trustdecision(this)
      //获取相关优惠规则信息
      util.invokeAPI(
        `${that.data._urlPrifx}DiscountCore/TDQueryEn`,
        {
          Data: encryptData,
          Channel: 1,
        },
        {
          header: {
            'TD-Requested-BlackBox': blackBox,
          },
          successCallback: function(res) {
            console.log('获取相关优惠核心信息', res)
            if (res != null && res.d != null) {
              that.initData(res.d)
            } else {
              that.endRuleHandle()
            }
          },
          errorCallback: function(res) {
            that.endRuleHandle()
          },
        }
      )
    },
    initDiscountDefaultData() {
      let that = this
      that.data._isHasZero = false
      that.data._isFinished_ic = false
      that.data.IntelligentChoice = []
    },
    initData(res) {
      const that = this
      that.initDiscountDefaultData()

      let list = that.initDiscount(res.RightsRuleModelList, that.data._extraData.canUse)
      // 规则赋值
      let discountLimitModel = {}
      discountLimitModel.MutexList = res.DiscountLimit.MutexList || []
      discountLimitModel.UpperList = res.DiscountLimit.UpperList || []
      if (that.data._isDebug) {
        // discountLimitModel.MutexList = [{OrderRecordList:['1', '5']}, {OrderRecordList:['2', '20', '3']}]
        // discountLimitModel.UpperList = [{OrderRecordList:['1', '2', '3', '4'],UpperAmount: 100}, {OrderRecordList:['20', '3'],UpperAmount: 3000}]
      }
      console.log('discountModel', list)

      that.setData(
        {
          _isShowHeadTitle: list.filter(x => x.IsShow).length > 0,
          infoItem: { IsUseRights: that.data._extraData.canUse },
          RightsRuleModelList: list,
          _discountLimitModel: discountLimitModel,
        },
        function() {
          if (!that.data._extraData.canUse) {
            that.endRuleHandle()
            return
          }
          if (that.data._isHasZero) {
            that.ZeroHandle()
          }
          if (!that.data._isFinished_ic && that.data.IntelligentChoice.length > 0) {
            that.Intelligent()
          } else {
            that.data._isFinished_ic = true
          }
          that.endRuleHandle()
          // if (that.data._needRefresh) {
          //   that.data._needRefresh = false
          //   that.RefreshPrice()
          // }

          // if (that.data._isHasZero) {
          //   that.ZeroHandle()
          // }
        }
      )
    },
    // 智选
    Intelligent() {
      let that = this
      let len = that.data.IntelligentChoice.length
      if (len == 0) {
        that.data._isFinished_ic = true
        return
      }
      let item = that.data.IntelligentChoice.shift()
      //没有被选中，没有被禁用，没有被零元限制
      if (!item.Checked && !item.disabled && !(item.zeroDis && item.ShowType == 0)) {
        that.data._curItem = that.data.RightsRuleModelList[item.IndexA].RightsList[0].OrderRecord
        if (item.ShowType == 0) {
          that.RefreshPrice()
        } else if (item.ShowType == 1) {
          //单选，暂时选中可选项的第一个
          let lenTemp = that.data.RightsRuleModelList[item.IndexA].RightsList.length
          for (let i = 0; i < lenTemp; i++) {
            let itemTemp = that.data.RightsRuleModelList[item.IndexA].RightsList[i]
            if (!itemTemp.IsShowItem) {
              that.data.RightsRuleModelList[item.IndexA].RightsList[i].CheckedM = true
              break
            }
          }
          that.RefreshPrice()
        } else if (item.ShowType == 2) {
          let curItem = that.data.RightsRuleModelList[item.IndexA]
          let len = curItem.RightsList.length
          // 1=选择第一个优惠项 2=倒序单选列表优选 3=列表多选贪婪算法优选
          let IntellegentType = curItem.IntellegentType || 3
          if (IntellegentType == 1) {
            let itemindex = 0
            if (!(!curItem.RightsList[itemindex].CheckedM && curItem.SelectedMaxCount > 0 && curItem.SelectedMaxCountShow == 0)) {
              curItem.RightsList[itemindex].CheckedM = !curItem.RightsList[itemindex].CheckedM
              let filterRes = curItem.RightsList.filter(function(i) {
                return i.CheckedM
              })
              if (curItem.SelectedMaxCount > 0) {
                //设置限制时，进行选项更新
                curItem.SelectedMaxCountShow = curItem.SelectedMaxCount - filterRes.length
                if (curItem.SelectedMaxCountShow == 0) {
                  curItem.RightsList.forEach(i => {
                    i.Disabled = !i.CheckedM
                  })
                } else if (curItem.SelectedMaxCountShow == 1) {
                  curItem.RightsList.forEach(i => {
                    i.Disabled = false
                  })
                }
              }
              that.setData({
                [`RightsRuleModelList[${item.IndexA}]`]: curItem,
              })
              that.RefreshPrice()
            }
          } else if (IntellegentType == 2) {
            //根据选项逐步处理，需要已优惠后应付金额
            let needPay = that.data._extraData.NeedPayAmount
            let tempTotal = 0,
              needR = false
            for (let itemindex = 0; itemindex < len; itemindex++) {
              if (!(!curItem.RightsList[itemindex].CheckedM && curItem.SelectedMaxCount > 0 && curItem.SelectedMaxCountShow == 0 && tempTotal < needPay)) {
                tempTotal += curItem.RightsList[itemindex].Amount
                curItem.RightsList[itemindex].CheckedM = !curItem.RightsList[itemindex].CheckedM
                needR = true
                let filterRes = curItem.RightsList.filter(function(i) {
                  return i.CheckedM
                })
                if (curItem.SelectedMaxCount > 0) {
                  //设置限制时，进行选项更新
                  curItem.SelectedMaxCountShow = curItem.SelectedMaxCount - filterRes.length
                  if (curItem.SelectedMaxCountShow == 0) {
                    curItem.RightsList.forEach(i => {
                      i.Disabled = !i.CheckedM
                    })
                  } else if (curItem.SelectedMaxCountShow == 1) {
                    curItem.RightsList.forEach(i => {
                      i.Disabled = false
                    })
                  }
                }
              }
              if (tempTotal >= needPay) {
                break
              }
            }
            if (needR) {
              that.RefreshPrice()
            }
          } else if (IntellegentType == 3) {
            let needPay = that.data._extraData.NeedPayAmount
            let tempRes = that.getGreedyArr(curItem.RightsList, needPay)
            let tempTotal = 0,
              needR = false
            for (let i = 0, len = tempRes.length; i < len; i++) {
              let itemindex = tempRes[i]
              if (!(!curItem.RightsList[itemindex].CheckedM && curItem.SelectedMaxCount > 0 && curItem.SelectedMaxCountShow == 0 && tempTotal < needPay)) {
                tempTotal += curItem.RightsList[itemindex].Amount
                curItem.RightsList[itemindex].CheckedM = !curItem.RightsList[itemindex].CheckedM
                needR = true
                let filterRes = curItem.RightsList.filter(function(i) {
                  return i.CheckedM
                })
                if (curItem.SelectedMaxCount > 0) {
                  //设置限制时，进行选项更新
                  curItem.SelectedMaxCountShow = curItem.SelectedMaxCount - filterRes.length
                  if (curItem.SelectedMaxCountShow == 0) {
                    curItem.RightsList.forEach(i => {
                      i.Disabled = !i.CheckedM
                    })
                  } else if (curItem.SelectedMaxCountShow == 1) {
                    curItem.RightsList.forEach(i => {
                      i.Disabled = false
                    })
                  }
                }
              }
            }
            if (needR) {
              that.RefreshPrice()
            }
          }
        }
      } else {
        that.data._isFinished_ic = that.data.IntelligentChoice.length == 0
        if (that.data.IntelligentChoice.length > 0) {
          that.Intelligent()
        }
      }
    },
    initDiscount(dataArray) {
      const curHandle = this
      let list = [],
        StandOrderRecordList = ['1', '2', '3', '4', '5']
      if (dataArray != null) {
        for (let i = 0, len = dataArray.length; i < len; i++) {
          if (dataArray[i] != null && dataArray[i].IsShow) {
            var count = Object.keys(curHandle.data.discountData).length + 1,
              key = 'key_' + count
            dataArray[i].BindID = key
            dataArray[i].Checked = dataArray[i].Status && dataArray[i].Checked // isUseRights && dataArray[i].Status && dataArray[i].Checked;

            //将以前标准优惠默认选中更新到智选中
            if (dataArray[i].RightsList.length > 0 && StandOrderRecordList.indexOf(dataArray[i].RightsList[0].OrderRecord) > -1 && dataArray[i].Checked) {
              dataArray[i].IsIntellegent = true
              dataArray[i].IntellegentType = 1
            }

            dataArray[i].Checked = false

            //仅支持”勾选“默认
            // if (dataArray[i].ShowType == 0 && dataArray[i].Checked) {
            //   curHandle.data._needRefresh = true
            // }

            dataArray[i].SelectedMaxCountShow = dataArray[i].SelectedMaxCount || 0
            dataArray[i].isNotU = true
            dataArray[i].isShowModal = false
            dataArray[i].isShowMove = false
            dataArray[i].isShowModal_M = false
            dataArray[i].isShowModal_M_S = false
            curHandle.data.discountData[key] = dataArray[i]
            list.push(dataArray[i])

            if (dataArray[i].RightsList.length > 0) {
              curHandle.data._mappingData['OrderRecord' + dataArray[i].RightsList[0].OrderRecord] = list.length - 1
            }

            if (dataArray[i].IsIntellegent) {
              let temp = dataArray[i]
              temp.IndexA = list.length - 1
              curHandle.data.IntelligentChoice.push(temp)
            }

            //测试数据开始

            if (curHandle.data._isDebug && !dataArray[i].IsIntellegent && (i == 3 || i == 4)) {
              let temp = dataArray[i]
              temp.IndexA = list.length - 1
              curHandle.data.IntelligentChoice.push(temp)

              dataArray[i].IsZeroLimit = true
            }

            if (curHandle.data._isDebug && dataArray[i].ShowType == 1) {
              //dataArray[i].IsZeroLimit = true
            }

            //测试数据结束

            if (!curHandle.data._isHasZero) {
              curHandle.data._isHasZero = dataArray[i].IsZeroLimit || false
            }
          }
        }

        return list
        //console.log(list);
        // curHandle.setData({
        //   RightsRuleModelList: list
        // });
      }
    },
    itemtap(e) {
      const curHandle = this
      let type = e.currentTarget.dataset.showtype,
        disabled = e.currentTarget.dataset.disabled,
        itemindex = e.currentTarget.dataset.itemindex,
        curItem = curHandle.data.RightsRuleModelList[itemindex]
      if (disabled || curItem.disabled) {
        return
      }
      if (curItem.IsZeroLimit && curItem.zeroDis) {
        return
      }
      curHandle.data._curItem = curItem.RightsList[0].OrderRecord
      if (type == 0) {
        // if (!curItem.Checked && curHandle.data.needPay == 0 && !curHandle.data.discountClick){
        //   curHandle.showDiscount();
        //   return;
        // }

        // curHandle.setData({
        //   [`RightsRuleModelList[${itemindex}].Checked`]: !curItem.Checked
        // })
        // curHandle.data._curItem = curItem.RightsList[0].OrderRecord
        curHandle.RefreshPrice()
      } else if (type == 1 || type == 2) {
        // if (curHandle.data.needPay == 0 && !curItem.Checked && !curHandle.data.discountClick){
        //   curHandle.showDiscount();
        //   return;
        // }

        // curItem.isShowMove = true;
        // curItem.isShowModal = true;
        // curItem.isShowModal_M = true;
        // curItem.isShowModal_M_S = true;
        // curHandle.setData({
        //   RightsRuleModelList: curHandle.data.RightsRuleModelList
        // });
        if (type == 2 && curItem.SelectedMaxCount > 0) {
          //设置限制时，进行选项更新
          curItem.SelectedMaxCountShow = curItem.SelectedMaxCount - tempSelected.length
          if (curItem.SelectedMaxCountShow == 0) {
            curItem.RightsList.forEach(i => {
              i.Disabled = !i.CheckedM
            })
          } else if (curItem.SelectedMaxCountShow == 1) {
            curItem.RightsList.forEach(i => {
              i.Disabled = false
            })
          }

          curHandle.setData({
            [`RightsRuleModelList[${itemindex}].isShowMove`]: true,
            [`RightsRuleModelList[${itemindex}].isShowModal`]: true,
            [`RightsRuleModelList[${itemindex}].isShowModal_M`]: true,
            [`RightsRuleModelList[${itemindex}].isShowModal_M_S`]: true,
            [`RightsRuleModelList[${itemindex}]`]: curItem,
          })
        } else {
          curHandle.setData({
            [`RightsRuleModelList[${itemindex}].isShowMove`]: true,
            [`RightsRuleModelList[${itemindex}].isShowModal`]: true,
            [`RightsRuleModelList[${itemindex}].isShowModal_M`]: true,
            [`RightsRuleModelList[${itemindex}].isShowModal_M_S`]: true,
          })
        }
      }
    },
    getIndex(key) {
      return this.data._mappingData[`OrderRecord${key}`]
    },
    getValue(index, needCheck = true) {
      // needCheck区分是否只返回选中项的值，未选中直接返回0
      const that = this
      let curItem = that.data.RightsRuleModelList[index]
      if (curItem == undefined) {
        return 0
      }
      let type = curItem.ShowType
      if (type == 0) {
        if (!needCheck || (needCheck && curItem.Checked)) {
          return curItem.RightsList[0].Amount
        } else {
          return 0
        }
      } else {
        let res = 0
        curItem.RightsList.forEach(item => {
          if (type == 1) {
            if (item.CheckedM) {
              res += item.Amount
            }
          } else {
            if (item.CheckedM || item.Checked) {
              res += item.Amount
            }
          }
        })
        return res
      }
    },
    getRuleName(key) {
      const that = this
      let curItem = that.data.RightsRuleModelList[that.getIndex(key)]
      if (curItem == undefined) {
        return ''
      }
      return curItem.RuleName || ''
    },
    showModel(option) {
      const that = this
      let opt = option || { _isShow: true }
      that.setData({
        _isShow: opt._isShow,
        _content: opt._content || '',
        _hasCancel: opt._hasCancel || false,
      })
    },
    hideModel(e) {
      const that = this
      that.setData({
        _isShow: false,
      })
    },
    //helper method start
    signFigures(num, rank) {
      rank = rank || 10
      if (!num) return 0
      var sign = num / Math.abs(num)
      var number = num * sign
      var temp = rank - 1 - Math.floor(Math.log10(number))
      var ans = 0.0
      if (temp > 0) {
        ans = parseFloat(number.toFixed(temp))
      } else if (temp < 0) {
        ans = Math.round(number / Math.pow(10, temp)) * temp
      } else {
        ans = Math.round(number)
      }
      return ans * sign
    },
    getGreedyArr(origin, needPay) {
      const n = origin.length
      let totalTemp = 0,
        resArr = []
      for (let i = 0; i < n && totalTemp < needPay; i++) {
        if (totalTemp + origin[i].Amount <= needPay && origin[i].Amount > 0) {
          totalTemp += origin[i].Amount
          resArr.push(i)
        }
        if (i == n - 1 && totalTemp < needPay) {
          let resIndex = resArr.length > 0 ? resArr[resArr.length - 1] : 0
          if (resIndex == n - 1) {
            if (resArr.length > 1) {
              let resIndexPlus = resArr[resArr.length - 2]
              let tempA = origin[resIndex].Amount
              let totalTempPlus = totalTemp - tempA
              resArr.pop()
              for (let j = n - 2; j > resIndexPlus; j++) {
                if (origin[j].Amount > 0) {
                  totalTempPlus += origin[j].Amount
                  resArr.push(j)
                  break
                }
              }
              if (totalTempPlus < totalTemp && totalTempPlus != totalTemp - tempA) {
                resArr.push(resIndex)
              }
            }
          } else {
            for (let j = n - 1; j > resIndex; j--) {
              if (origin[j].Amount > 0) {
                resArr.push(j)
                break
              }
            }
          }
        }
      }
      return resArr
    },
    //helper method end
    showTips(upperItem) {
      const that = this
      let item = upperItem || { OrderRecordList: [] }
      let len = item.OrderRecordList.length
      if (len == 0) {
        return
      }
      let txt = ''
      item.OrderRecordList.forEach((itemX, i) => {
        if (that.getRuleName(itemX) != '') {
          txt += `${that.getRuleName(itemX)},`
        }
      })
      txt = txt.substring(0, txt.length - 1)
      txt += `使用上限为${that.signFigures(item.UpperAmount / 100.0)}元`
      console.log('showTips', txt)
      that.showModel({
        _isShow: true,
        _content: txt,
      })
    },
    UpperHandle() {
      const that = this,
        data = that.data
      let res = false
      if (data._discountLimitModel.UpperList && data._discountLimitModel.UpperList.length > 0) {
        data._discountLimitModel.UpperList.forEach((item, index) => {
          if (item.OrderRecordList.indexOf(that.data._curItem) > -1) {
            let val = that.getValue(that.getIndex(that.data._curItem), false)
            item.OrderRecordList.forEach(itemL => {
              if (that.data._curItem != itemL) {
                val += that.getValue(that.getIndex(itemL))
              }
            })
            if (val > item.UpperAmount) {
              if (that.data._isFinished_ic) {
                that.showTips(item)
              }
              that.handleSelect()
              res = true
            }
          }
        })
      }
      return res
    },
    handleSelect() {
      const that = this
      let item = that.data._curItem,
        index = that.getIndex(item),
        curItem = that.data.RightsRuleModelList[index]
      if (curItem == undefined || curItem.ShowType == 0) {
        return
      }
      curItem.RightsList.forEach(item => {
        item.CheckedM = false
      })
      that.setData({
        [`RightsRuleModelList[${index}].RightsList`]: curItem.RightsList,
      })
    },
    MutexHandle() {
      const that = this,
        data = that.data
      let curItem = data.RightsRuleModelList[that.getIndex(that.data._curItem)]
      if (data._discountLimitModel.MutexList && data._discountLimitModel.MutexList.length > 0) {
        data._discountLimitModel.MutexList.forEach((item, index) => {
          if (item.OrderRecordList.indexOf(that.data._curItem) > -1) {
            let needRecover = item.OrderRecordList.slice(0)
            item.OrderRecordList.forEach(itemL => {
              if (that.data._curItem != itemL) {
                if (curItem.Checked && that.getIndex(itemL) != undefined) {
                  that.setData({
                    [`RightsRuleModelList[${that.getIndex(itemL)}].disabled`]: curItem.Checked,
                  })
                } else {
                  let temp = false
                  // 当前项清除选中
                  for (let i = 0; i < data._discountLimitModel.MutexList.length; i++) {
                    let oldItemList = data._discountLimitModel.MutexList[i]
                    if (oldItemList.OrderRecordList.indexOf(that.data._curItem) == -1 && oldItemList.OrderRecordList.indexOf(itemL) > -1) {
                      for (let j = 0; j < oldItemList.OrderRecordList.length; j++) {
                        if (oldItemList.OrderRecordList[j] != itemL) {
                          let indexOld = that.getIndex(oldItemList.OrderRecordList[j])
                          if (
                            indexOld != undefined &&
                            indexOld > -1 &&
                            that.data.RightsRuleModelList[indexOld] != undefined &&
                            that.data.RightsRuleModelList[indexOld].Checked
                          ) {
                            temp = true
                            needRecover.splice(needRecover.indexOf(itemL), 1)
                            break
                          }
                        }
                      }
                    }
                    if (temp) {
                      break
                    }
                  }
                  if (that.getIndex(itemL) != undefined) {
                    that.setData({
                      [`RightsRuleModelList[${that.getIndex(itemL)}].disabled`]: temp,
                    })
                  }
                }
              }
            })
            if (!curItem.Checked) {
              needRecover.forEach(item => {
                if (that.getIndex(item) != undefined) {
                  that.setData({
                    [`RightsRuleModelList[${that.getIndex(item)}].disabled`]: false,
                  })
                }
              })
            }
          }
        })
      }
    },
    HandleTap() {
      const that = this
      let index = that.getIndex(that.data._curItem)
      let curItem = that.data.RightsRuleModelList[index]
      let type = curItem.ShowType
      if (type == 0) {
        that.setData({
          [`RightsRuleModelList[${index}].Checked`]: !curItem.Checked,
        })
      } else if (type == 1) {
        let filterRes = curItem.RightsList.filter(function(i) {
          return i.CheckedM
        })
        curItem.isNotU = !filterRes.length
        curItem.Checked = filterRes.length > 0
        curItem.RightsList.forEach(function(i) {
          i.Checked = i.CheckedM
          i.CheckedM = false
        })
        curItem.isShowModal_M = false
        curItem.isShowMove = false

        that.setData(
          {
            [`RightsRuleModelList[${index}]`]: that.data.RightsRuleModelList[index],
          },
          function() {
            that.setData({
              [`RightsRuleModelList[${index}].isShowModal`]: false,
            })
          }
        )
      } else if (type == 2) {
        let filterRes = []
        if (type == 1) {
          filterRes = curItem.RightsList.filter(function(i) {
            return i.Checked
          })
        } else if (type == 2) {
          filterRes = curItem.RightsList.filter(function(i) {
            return i.CheckedM
          })
        }
        curItem.isNotU = !filterRes.length
        curItem.Checked = filterRes.length > 0
        curItem.RightsList.forEach(function(i) {
          i.Checked = i.CheckedM
        })
        curItem.isShowModal_M = false
        curItem.isShowMove = false

        that.setData(
          {
            [`RightsRuleModelList[${index}]`]: that.data.RightsRuleModelList[index],
          },
          function() {
            that.setData({
              [`RightsRuleModelList[${index}].isShowModal`]: false,
            })
          }
        )
      }
    },
    ZeroHandle() {
      let that = this,
        data = that.data.RightsRuleModelList,
        NeedPayAmount = that.data._extraData.NeedPayAmount
      for (let i = 0, len = that.data.RightsRuleModelList.length; i < len; i++) {
        let curItem = that.data.RightsRuleModelList[i]
        //处理0元限制前，先判断该项是否可选，是否被选中过，再看是否支持0元限制
        if (!curItem.disabled && curItem.Status && !curItem.Checked && curItem.IsZeroLimit) {
          if (curItem.ShowType == 0) {
            that.setData({
              [`RightsRuleModelList[${i}].zeroDis`]: NeedPayAmount > 0,
            })
          } else {
            if (NeedPayAmount <= 0) {
              that.setData({
                [`RightsRuleModelList[${i}].zeroDis`]: true,
              })
            } else {
              let count = 0,
                len = curItem.RightsList.length
              for (let j = 0; j < len; j++) {
                if (curItem.RightsList[j].Amount > 0) {
                  let isTrue = !(NeedPayAmount - curItem.RightsList[j].Amount >= 0)
                  curItem.RightsList[j].IsShowItem = isTrue
                  if (isTrue) {
                    count += 1
                  }
                }
              }
              if (count == len) {
                curItem.RightsList[len - 1].IsShowItem = false
              }
              that.setData({
                [`RightsRuleModelList[${i}].zeroDis`]: false,
                [`RightsRuleModelList[${i}].RightsList`]: curItem.RightsList,
              })
              console.log('curItem.RightsList', curItem.RightsList)
            }
          }
        }
      }
    },
    ItemStatus() {
      let res = false
      const that = this
      let index = that.getIndex(that.data._curItem)
      let curItem = that.data.RightsRuleModelList[index]
      if (curItem.ShowType == 0) {
        res = !curItem.Checked
      } else if (curItem.ShowType == 1) {
        let filterRes = curItem.RightsList.filter(function(i) {
          return i.CheckedM
        })
        res = filterRes.length > 0
      } else if (curItem.ShowType == 2) {
        let filterRes = curItem.RightsList.filter(function(i) {
          return i.CheckedM
        })
        res = filterRes.length > 0
      }
      return res
    },
    RuleHandle() {
      // 上限处理
      if (this.ItemStatus() && this.UpperHandle()) {
        return true
      }
      this.HandleTap()
      // 互斥处理
      this.MutexHandle()

      return false
    },
    _getFreeInfo() {
      let data = {
        Minutes: 0,
        Amount: 0,
      }
      this.data.RightsRuleModelList.forEach(function(i, v) {
        if (i.ShowType == 0) {
          if (i.Checked) {
            if (i.RightsList[0].RightsType == 0) {
              data.Amount += parseFloat(i.RightsList[0].Amount)
            } else {
              data.Minutes += parseFloat(i.RightsList[0].Minutes)
            }
          }
        } else {
          i.RightsList.forEach(function(item) {
            if (item.Checked) {
              if (item.RightsType == 0) {
                data.Amount += parseFloat(item.Amount)
              } else {
                data.Minutes += parseFloat(item.Minutes)
              }
            }
          })
        }
      })
      return data
    },
    RefreshPrice() {
      // 刷新前，进行限制规则处理
      if (this.RuleHandle()) {
        if (!this.data._isFinished_ic) {
          this.Intelligent()
        }
        return
      }

      let data = this._getFreeInfo()

      //0元限制
      // this.ZeroHandle(data)

      console.log('RefreshData', data)
      this._triggerFun(data, this.data.NumType.queryNum)
      // //直接触发，逻辑留给调用方处理
      // const myEventDetail = {
      //   data: data,
      //   type: this.data.NumType.queryNum
      // } // detail对象，提供给事件监听函数
      // const myEventOption = {} // 触发事件的选项
      // this.triggerEvent("RefreshEvent", myEventDetail, myEventOption);
    },
    _setTitle(val) {
      this.setData({
        _title: val,
      })
    },
    _setRefreshData(val) {
      let that = this
      let objData = val || {}
      if (Object.prototype.toString.call(objData) !== '[object Object]' || Object.keys(objData).length == 0) {
        return
      }
      // 根据传入的objData中的data值进行规则内容更新 || !objData.needFresh
      if (that.data._isHasZero) {
        that.data._extraData.NeedPayAmount = objData.data || 0
        // that.test()
        that.ZeroHandle()
      }
      if (!that.data._isFinished_ic) {
        that.Intelligent()
      }
    },
    singleTap(e) {
      //console.log(e);
      const curHandle = this
      let type = e.currentTarget.dataset.showtype,
        disabled = e.currentTarget.dataset.disabled,
        itemindex = e.currentTarget.dataset.itemindex,
        itemindex_fir = e.currentTarget.dataset.itemindex_fir,
        curItem = curHandle.data.RightsRuleModelList[itemindex_fir]
      if (disabled) {
        return
      }

      if (itemindex == -1) {
        curItem.RightsList.forEach(function(i, v) {
          i.Checked = false
        })

        curItem.Checked = false
        curItem.isNotU = true
        curItem.isShowModal_M = false
        curHandle.setData(
          {
            [`RightsRuleModelList[${itemindex_fir}]`]: curHandle.data.RightsRuleModelList[itemindex_fir],
          },
          function() {
            setTimeout(function() {
              curHandle.setData({
                [`RightsRuleModelList[${itemindex_fir}].isShowModal`]: false,
              })
            }, 400)
          }
        )
        curHandle.RefreshPrice()
        return
      }

      if (curItem.RightsList[itemindex].Checked) {
        curHandle.setData(
          {
            [`RightsRuleModelList[${itemindex_fir}].isShowModal_M`]: false,
          },
          function() {
            setTimeout(function() {
              curHandle.setData({
                [`RightsRuleModelList[${itemindex_fir}].isShowModal`]: false,
              })
            }, 400)
          }
        )
        //curHandle.RefreshPrice();
        return
      }

      curItem.RightsList[itemindex].CheckedM = true
      curHandle.RefreshPrice()
    },
    multiTap(e) {
      //console.log(e);
      const curHandle = this
      let type = e.currentTarget.dataset.showtype,
        disabled = e.currentTarget.dataset.disabled,
        itemindex = e.currentTarget.dataset.itemindex,
        itemindex_fir = e.currentTarget.dataset.itemindex_fir,
        curItem = curHandle.data.RightsRuleModelList[itemindex_fir]
      if (disabled) {
        return
      }

      if (!curItem.RightsList[itemindex].CheckedM && curItem.SelectedMaxCount > 0 && curItem.SelectedMaxCountShow == 0) {
        return
      }
      curItem.RightsList[itemindex].CheckedM = !curItem.RightsList[itemindex].CheckedM
      let filterRes = curItem.RightsList.filter(function(i) {
        return i.CheckedM
      })
      //console.log(filterRes);
      //curItem.isNotU = !filterRes.length;
      if (curItem.SelectedMaxCount > 0) {
        //设置限制时，进行选项更新
        curItem.SelectedMaxCountShow = curItem.SelectedMaxCount - filterRes.length
        if (curItem.SelectedMaxCountShow == 0) {
          curItem.RightsList.forEach(i => {
            i.Disabled = !i.CheckedM
          })
        } else if (curItem.SelectedMaxCountShow == 1) {
          curItem.RightsList.forEach(i => {
            i.Disabled = false
          })
        }
      }

      curHandle.setData({
        [`RightsRuleModelList[${itemindex_fir}]`]: curItem,
      })

      // curHandle.setData({
      //   RightsRuleModelList: curHandle.data.RightsRuleModelList
      // });
      //curHandle.RefreshPrice();
    },
    tapHandle(e) {
      const curHandle = this
      let itemindex = e.currentTarget.dataset.itemindex,
        curItem = curHandle.data.RightsRuleModelList[itemindex]
      curHandle.setData(
        {
          [`RightsRuleModelList[${itemindex}].isShowModal_M`]: false,
          [`RightsRuleModelList[${itemindex}].isShowMove`]: false,
        },
        function() {
          setTimeout(function() {
            curHandle.setData({
              [`RightsRuleModelList[${itemindex}].isShowModal`]: false,
              [`RightsRuleModelList[${itemindex}].isShowModal_M_S`]: false,
            })
          }, 400)
        }
      )
      // curItem.isShowModal_M = false;
      // curItem.isShowMove = false;
      // curHandle.setData({
      //   RightsRuleModelList: curHandle.data.RightsRuleModelList
      // });
      // curItem.isShowModal = false;
      // curItem.isShowModal_M_S = false;
      // setTimeout(function () {
      //   curHandle.setData({
      //     RightsRuleModelList: curHandle.data.RightsRuleModelList
      //   });
      // }, 400);
    },
    tapHandle_m(e) {
      //多选,中间状态页面调整
      const curHandle = this
      let itemindex = e.currentTarget.dataset.itemindex,
        curItem = curHandle.data.RightsRuleModelList[itemindex],
        filterRes = curItem.RightsList.filter(function(i) {
          return i.Checked
        })
      curItem.isNotU = !filterRes.length
      curItem.Checked = filterRes.length

      curItem.RightsList.forEach(function(i) {
        i.CheckedM = i.Checked || false
      })
      let filterResM = curItem.RightsList.filter(function(i) {
        return i.CheckedM
      })
      if (curItem.SelectedMaxCount > 0) {
        //设置限制时，进行选项更新
        if (curItem.SelectedMaxCountShow == 0) {
          curItem.RightsList.forEach(i => {
            i.Disabled = false
          })
        }
        curItem.SelectedMaxCountShow = curItem.SelectedMaxCount - filterResM.length
      }

      curItem.isShowModal_M = false
      curItem.isShowMove = false
      curHandle.setData({
        RightsRuleModelList: curHandle.data.RightsRuleModelList,
      })
      curItem.isShowModal = false
      curItem.isShowModal_M_S = false
      setTimeout(function() {
        curHandle.setData({
          RightsRuleModelList: curHandle.data.RightsRuleModelList,
        })
      }, 400)
      // curHandle.RefreshPrice();
    },
    multiConfirm(e) {
      const curHandle = this
      curHandle.RefreshPrice()
    },
    fresh() {},
    _setMallID(val) {
      this.data._mallID = val
    },
    _setBusiType(val) {
      this.data._type = val
    },
    //获取优惠项明细
    getRightsModelList() {
      const curHandle = this
      let result = {},
        list = [],
        resData = { Minutes: 0, Amount: 0 },
        temp = {}
      curHandle.data.RightsRuleModelList.forEach(function(i) {
        temp = {}
        if (i.Checked) {
          temp.RuleShowType = i.RuleShowType || 0
          temp.RightsName = i.RuleName
          temp.DiscountDetailType = i.DiscountDetailType || 0
          if (i.ShowType == 0) {
            temp.OrderRecord = i.RightsList[0].OrderRecord
            temp.Minutes = i.RightsList[0].Minutes
            temp.Amount = i.RightsList[0].Amount
            temp.RightsID = i.RightsList[0].RightsID
            temp.RightsType = i.RightsList[0].RightsType
            if (temp.RightsType == 0) {
              resData.Amount += parseFloat(temp.Amount)
            } else {
              resData.Minutes += parseFloat(temp.Minutes)
            }
          } else if (i.ShowType == 1 || i.ShowType == 2) {
            let data = {
                Minutes: 0,
                Amount: 0,
              },
              ids = []
            i.RightsList.filter(item => {
              return item.Checked
            }).forEach(item => {
              temp.OrderRecord = item.OrderRecord
              temp.RightsType = item.RightsType
              ids.push(item.RightsID)
              if (item.RightsType == 0) {
                data.Amount += parseFloat(item.Amount)
                resData.Amount += parseFloat(item.Amount)
              } else {
                data.Minutes += parseFloat(item.Minutes)
                resData.Minutes += parseFloat(item.Minutes)
              }
            })
            temp.Minutes = data.Minutes
            temp.Amount = data.Amount
            temp.RightsID = ids.join(',')
          }

          list.push(temp)
        }
      })
      result.list = list
      result.freeData = resData
      return result
    },
    _triggerFun(data, _type) {
      let that = this
      //直接触发，逻辑留给调用方处理,needUpdate用于通知外部在查费后需要更新一下组件（当存在0元限制的时候）
      const myEventDetail = {
        data: data || {},
        type: _type,
        needUpdate: that.data._isHasZero,
      } // detail对象，提供给事件监听函数
      const myEventOption = {} // 触发事件的选项
      this.triggerEvent('RefreshEvent', myEventDetail, myEventOption)
    },
    _dedcutHandle(res, _type) {
      const that = this
      that._triggerFun(res, _type)
    },
    deductDiscount() {
      const that = this
      // that._dedcutHandle({}, that.data.NumType.deductNum)
      // return
      let resulst = that.getRightsModelList()
      let postData = {
        MallID: that.data.extraData.MallID,
        BusiType: that.data.busiType,
        BusiID: that.data.extraData.BusiID,
        BusinessID: that.data.extraData.BusinessID || '',
        rightsList: resulst.list,
      }
      //核销权益
      util.invokeAPI(`${that.data._urlPrifx}/DiscountCore/Deduct`, postData, {
        successCallback: function(res) {
          that._dedcutHandle(res, that.data.NumType.deductNum)
        },
        errorCallback: function(res) {
          that._dedcutHandle(res, that.data.NumType.deductNum)
        },
      })
    },
    rollBackDiscount() {
      let that = this
      let data = that.data.extraData,
        BusinessID = data.BusinessID || ''
      if (BusinessID == '') {
        return
      }
      let postData = {
        MallID: data.MallID,
        BusiID: data.BusiID,
        BusiType: that.data._type,
        BusinessID: BusinessID,
      }
      //回滚权益
      util.invokeAPI(`${that.data._urlPrifx}/DiscountCore/RollBack`, postData, {
        successCallback: function(res) {
          that._rollBackHandle(res, that.data.NumType.rollbackNum)
        },
        errorCallback: function(res) {
          that._rollBackHandle(res, that.data.NumType.rollbackNum)
        },
      })
    },
    _rollBackHandle(res, _type) {
      const that = this
      that._triggerFun(res, _type)
    },
    _setExtraData(val, isMallIDChange) {
      Object.assign(this.data._extraData, val)
      if (!isMallIDChange) {
        if (val.mType == 0) {
          this.getDiscount()
        } else if (val.mType == 1) {
          this.deductDiscount()
        } else if (val.mType == 2) {
          this.rollBackDiscount()
        }
      }
    },
    _dtypeChange(val) {
      if (val == 0) {
        this.getDiscount()
      } else if (val == 1) {
        this.deductDiscount()
      } else if (val == 2) {
        this.rollBackDiscount()
      }
    },
    endRuleHandle() {
      this.triggerEvent('end')
    },
  },
})

import { encryptJson } from '../../utils/util/util'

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
      observer: function (newVal) {
        this._setMallID(newVal)
      },
    },
    busiType: {
      type: Number,
      value: 0,
      observer: function (newVal) {
        this._setBusiType(newVal)
      },
    },
    title: {
      type: String,
      value: '商场优惠',
      observer: function (newVal) {
        this._setTitle(newVal)
      },
    },
    title_shop: {
      type: String,
      value: '商户优惠',
      observer: function (newVal) {
        this._setTitleShop(newVal)
      },
    },
    extraData: {
      type: Object,
      value: {},
      observer: function (newVal) {
        if (Object.keys(newVal).length > 0) {
          this._setExtraData(newVal)
        }
      },
    },
    dType: {
      type: Number,
      value: -1,
      observer: function (newVal) {
        if (newVal == -1) {
          return
        }
        this._dtypeChange(newVal)
      },
    },
    refreshData: {
      type: Object,
      value: {},
      observer: function (newVal) {
        this._setRefreshData(newVal)
      },
    },
    needFresh: {
      type: Boolean,
      value: false,
      observer: function (newVal) {
        if (newVal) {
          this.fresh()
        }
      },
    },
    zeroTip: {
      type: Boolean,
      value: true,
      observer: function (newVal) {
        this._setZeroTip(newVal)
      },
    },
    isDisabled: {
      type: Boolean,
      value: false,
    },
    topHeight: {
      type: Number,
      value: 0,
    },
    headerActionText: {
      type: String,
      value: '',
    },
    headerActionUrl: {
      type: String,
      value: '',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    //debug开关，用于测试数据
    _isDebug: false,

    _discountClick: false,
    _isShowHeadTitle: false,
    _title: '商场优惠',
    _title_shop: '商户优惠',
    _OfflineDeduction: '', // 线下优惠描述文案
    _mallID: 0, // 商场ID
    _type: 0, // 业务类型，,0（车场）,1（电影）,2（团购）
    _extraData: { NeedPayAmount: 0, canUse: true }, // 额外数据,NeedPayAmount应付金额
    infoItem: {}, //
    RightsRuleModelList: [], // 优惠项集合
    RightsRuleModelList1: [], // 其他费用集合
    discountData: [], // 优惠数据信息集合
    _mappingData: [], // 映射关系
    _needRefresh: false, // 是否需要刷新
    _curItem: '',
    _discountLimitModel: {
      MutexList: [], // 互斥
      UpperList: [], // 上限
    }, // 优惠限制实体
    _isZreoTip: true, //是否需要0元弹框
    _isHasZero: false, //是否含有0元

    _isFinished_ic: false, //是否已智选
    IntelligentChoice: [], //智选列表

    _isShow: false, // 弹框相关参数
    _isShowTitle: true,
    _titleModal: '提示',
    _content: '',
    _hasCancel: true,
    // 记录本次操作新增选中的差异项，用于取消选中
    selectedDiffList: [],
    //分类
    NumType: {
      queryNum: 0,
      deductNum: 1,
      rollbackNum: 2,
    },
    hasHighLight: false, // 其他费用是否有高亮项
  },
  methods: {
    headerActionTap () {
      if (!this.data.headerActionUrl) return
      this.triggerEvent('HeaderActionEvent', {
        url: this.data.headerActionUrl,
      })
    },
    async getDiscount () {
      let that = this
      let postData = {
        MallID: that.data.extraData.MallID,
        BusiType: that.data._type,
        BusiID: that.data.extraData.BusiID || '',
        NeedPayAmount: that.data._extraData.NeedPayAmount,
        ParkingMinutes: that.data._extraData.ParkingMinutes || 0,
        // ExtendFields: JSON.stringify(that.data._extraData),
        ExtendFields: that.data._extraData.ExtendFields || '',
      }
      const encryptData = await encryptJson(postData)
      //获取相关优惠规则信息
      util.invokeAPI(
        `${getApp().globalData.domain}api/discount/DiscountCore/QueryEn`,
        {
          Data: encryptData,
          Channel: 1,
        },
        {
          successCallback: function (res) {
            if (res != null && res.d != null) {
              that.initData(res.d)
            } else {
              that.endRuleHandle()
            }
          },
          errorCallback: function () {
            that.endRuleHandle()
          },
        }
      )
    },
    initDiscountDefaultData () {
      let that = this
      that.data._discountClick = false
      that.data._isHasZero = false
      that.data._isFinished_ic = false
      that.data.IntelligentChoice = []
      that.data.selectedDiffList = [] // 清空差异项列表
    },
    initData (res) {
      const that = this
      that.initDiscountDefaultData()

      const list0 = res.RightsRuleModelList.filter(item => item.DiscountType === 0)
      const list1 = res.RightsRuleModelList.filter(item => item.DiscountType === 1 && item.IsShow)

      list0.forEach(item => {
        item.RightsList?.forEach(rightItem => {
          const pointsMatch = String(rightItem.RightsName || '').match(/^\s*(\d+(?:\.\d+)?)\s*积分\s*(.+?)\s*$/)
          if (pointsMatch) {
            rightItem.BenefitTitle = pointsMatch[2]
            rightItem.PointsCostText = `−${pointsMatch[1]}积分`
          }
        })
      })

      let list = that.initDiscount(list0, that.data._extraData.canUse)
      // 规则赋值
      let discountLimitModel = {}
      discountLimitModel.MutexList = res.DiscountLimit.MutexList || []
      discountLimitModel.UpperList = res.DiscountLimit.UpperList || []
      if (that.data._isDebug) {
        // discountLimitModel.MutexList = [{OrderRecordList:['1', '5']}, {OrderRecordList:['2', '20', '3']}]
        // discountLimitModel.UpperList = [{OrderRecordList:['1', '2', '3', '4'],UpperAmount: 100}, {OrderRecordList:['20', '3'],UpperAmount: 3000}]
      }

      // 处理标题显示
      list.forEach((item, index, arr) => {
        if (item.RuleShowType === 0) {
          let hasOneTitleShow = arr.filter(item2 => item2.RuleShowType === 0).some(item3 => item3.ShowClassifyTitle)
          item.ShowClassifyTitle = !hasOneTitleShow
        } else if (item.RuleShowType === 1) {
          let hasOneTitleShow = arr.filter(item2 => item2.RuleShowType === 1).some(item3 => item3.ShowClassifyTitle)
          item.ShowClassifyTitle = !hasOneTitleShow
        }
        try {
          const intellegentParams = JSON.parse(item.IntellegentParams || '{}')
          if (intellegentParams?.rightTips) {
            item.IntellegentRightTips = intellegentParams.rightTips
          }
        } catch (e) {}
      })

      // 其他费用
      list1.forEach(item => {
        if (item.RuleShowType === 2 && item.RightsList?.length) {
          item.RightsList.forEach(item2 => {
            item2.AmountDisplay = util.priceToYuan(item2.Amount)
          })
        }
        // 禁用
        if (!that.data._extraData.canUse) {
          item.disabled = true
        }
      })

      // 是否有默认高亮的 有的话则显示在前面
      const hasHighLight = list1.some(item => item.IsHighLight)

      that.setData(
        {
          _isShowHeadTitle: list.filter(x => x.IsShow).length > 0,
          ['infoItem.IsUseRights']: that.data._extraData.canUse,
          RightsRuleModelList: list,
          RightsRuleModelList1: list1,
          _discountLimitModel: discountLimitModel,
          hasHighLight,
        },
        function () {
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
          // 加购智选
          setTimeout(() => {
            list1.forEach(item => {
              if (item.RuleShowType === 2 && item.RightsList?.length && item.IsIntellegent) {
                item.Checked = true
              }
            })
            that.setData(
              {
                RightsRuleModelList1: list1,
              },
              () => {
                if (list1.some(item => item.RuleShowType === 2 && item.IsIntellegent && item.Checked)) {
                  // 刷新金额
                  const data = that._getFreeInfo()
                  that._triggerFun(data, that.data.NumType.queryNum)
                }
              }
            )
          }, 200)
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
    //获取上限值
    GetHandleSelect () {
      let that = this
      var UpperList = that.data._discountLimitModel.UpperList || []
      var UpperAmount = Number.MAX_VALUE
      var _curItem = that.data._curItem
      if (UpperList.length > 0) {
        UpperList.forEach(function (item, index) {
          if (item.OrderRecordList.indexOf(_curItem) > -1) {
            var val = 0
            item.OrderRecordList.forEach(function (itemL) {
              if (_curItem != itemL) {
                val += that.getValue(that.getIndex(itemL), true, false)
              }
            })
            var tempU = item.UpperAmount - val
            if (tempU < UpperAmount) {
              UpperAmount = tempU
            }
          }
        })
      }
      return UpperAmount
    },
    // 智选
    Intelligent () {
      let that = this
      let len = that.data.IntelligentChoice.length
      let needPay = that.data._extraData.NeedPayAmount
      if (len == 0 || needPay == 0) {
        that.data._isFinished_ic = true
        return
      }
      let item = that.data.IntelligentChoice.shift()
      //没有被选中，没有被禁用，没有被零元限制
      if (!item.Checked && !item.disabled && !(item.zeroDis && item.ShowType == 0)) {
        that.data._curItem = that.data.RightsRuleModelList[item.IndexA].RightsList[0].OrderRecord
        if (item.ShowType == 0) {
          if (item.RightsList[0] && item.RightsList[0].Amount > 0) {
            //获取上限值
            var tempNeedPay = that.GetHandleSelect()
            if (item.RightsList[0].Amount <= tempNeedPay) {
              that.RefreshPrice()
            } else {
              that.data._isFinished_ic = that.data.IntelligentChoice.length == 0
              if (that.data.IntelligentChoice.length > 0) {
                that.Intelligent()
                return false
              }
            }
          } else {
            that.RefreshPrice()
          }
        } else if (item.ShowType == 1) {
          //单选，暂时选中可选项的第一个
          let lenTemp = that.data.RightsRuleModelList[item.IndexA].RightsList.length
          let IntellegentType = item.IntellegentType || 1
          if (IntellegentType == 1) {
            var needCheck = true
            //获取上限值
            var tempNeedPay = that.GetHandleSelect()
            for (let i = 0; i < lenTemp; i++) {
              let itemTemp = that.data.RightsRuleModelList[item.IndexA].RightsList[i]
              if (!itemTemp.IsShowItem && itemTemp.Amount > 0 && itemTemp.Amount < tempNeedPay) {
                needCheck = false
                itemTemp.CheckedM = true
                break
              }
            }
            if (needCheck) {
              that.data._isFinished_ic = that.data.IntelligentChoice.length == 0
              if (that.data.IntelligentChoice.length > 0) {
                that.Intelligent()
                return false
              }
            } else {
              that.RefreshPrice()
            }
          } else if (IntellegentType == 2) {
            var needCheck = true
            let temoRightList = [].concat(item.RightsList)
            temoRightList.filter(function (model, index) {
              model.index = index
            })
            let defaultI = 0,
              defaultTag = false,
              defaultAmount = Number.MAX_VALUE,
              defaultAmountMin = Number.MIN_VALUE
            temoRightList.sort(that.AmountSort)
            //获取上限值
            var tempNeedPay = that.GetHandleSelect()
            var _getUpAmount = tempNeedPay < needPay
            var needPayTemp = tempNeedPay < needPay ? tempNeedPay : needPay
            for (let i = 0; i < temoRightList.length; i++) {
              let itemTemp = that.data.RightsRuleModelList[item.IndexA].RightsList[temoRightList[i].index]
              if (!itemTemp.IsShowItem && itemTemp.Amount > 0) {
                if (itemTemp.Amount == needPayTemp) {
                  defaultTag = false
                  itemTemp.CheckedM = true
                  needCheck = false
                  defaultAmount = itemTemp.Amount
                  break
                } else if (!_getUpAmount && itemTemp.Amount > needPayTemp && itemTemp.Amount < defaultAmount) {
                  defaultTag = true
                  defaultAmount = itemTemp.Amount
                  defaultI = i
                } else if (_getUpAmount && itemTemp.Amount < needPayTemp && itemTemp.Amount > defaultAmountMin) {
                  defaultTag = true
                  defaultAmountMin = itemTemp.Amount
                  defaultI = i
                }
              }
            }
            if (needCheck && (defaultTag || (!_getUpAmount && defaultAmount == Number.MAX_VALUE) || (_getUpAmount && defaultAmountMin == Number.MIN_VALUE))) {
              let itemTemp = that.data.RightsRuleModelList[item.IndexA].RightsList[temoRightList[defaultI].index]
              if (itemTemp.Amount > 0) {
                needCheck = false
                itemTemp.CheckedM = true
              }
            }
          }
          if (needCheck) {
            that.data._isFinished_ic = that.data.IntelligentChoice.length == 0
            if (that.data.IntelligentChoice.length > 0) {
              that.Intelligent()
              return false
            }
          } else {
            that.RefreshPrice()
          }
        } else if (item.ShowType == 2) {
          let curItem = that.data.RightsRuleModelList[item.IndexA]
          let len = curItem.RightsList.length
          // 1=选择第一个优惠项 2=倒序单选列表优选 3=列表多选贪婪算法优选 4=顺序多选列表优惠项
          let IntellegentType = curItem.IntellegentType || 3
          if (IntellegentType == 1) {
            let itemindex = 0
            if (!(!curItem.RightsList[itemindex].CheckedM && curItem.SelectedMaxCount > 0 && curItem.SelectedMaxCountShow == 0)) {
              curItem.RightsList[itemindex].CheckedM = !curItem.RightsList[itemindex].CheckedM
              let filterRes = curItem.RightsList.filter(function (i) {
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
            } else {
              that.data._isFinished_ic = that.data.IntelligentChoice.length == 0
              if (that.data.IntelligentChoice.length > 0) {
                that.Intelligent()
                return false
              }
            }
          } else if (IntellegentType == 2) {
            //根据选项逐步处理，需要已优惠后应付金额
            let needPay = that.data._extraData.NeedPayAmount
            //获取上限值
            var tempNeedPay = that.GetHandleSelect()
            var needPayTemp = tempNeedPay < needPay ? tempNeedPay : needPay
            let tempTotal = 0,
              needR = false
            for (let itemindex = 0; itemindex < len; itemindex++) {
              if (!(!curItem.RightsList[itemindex].CheckedM && curItem.SelectedMaxCount > 0 && curItem.SelectedMaxCountShow == 0 && tempTotal < needPayTemp)) {
                tempTotal += curItem.RightsList[itemindex].Amount
                curItem.RightsList[itemindex].CheckedM = !curItem.RightsList[itemindex].CheckedM
                needR = true
                let filterRes = curItem.RightsList.filter(function (i) {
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
              if (tempTotal >= needPayTemp || (curItem.SelectedMaxCount > 0 && curItem.SelectedMaxCountShow == 0)) {
                break
              }
            }
            if (needR) {
              that.RefreshPrice()
            } else {
              that.data._isFinished_ic = that.data.IntelligentChoice.length == 0
              if (that.data.IntelligentChoice.length > 0) {
                that.Intelligent()
                return false
              }
            }
          } else if (IntellegentType == 3) {
            let needPay = that.data._extraData.NeedPayAmount
            //获取上限值
            var tempNeedPay = that.GetHandleSelect()
            var _getUpAmount = tempNeedPay <= needPay
            var needPayTemp = tempNeedPay < needPay ? tempNeedPay : needPay
            let IntellegentParams = JSON.parse(item.IntellegentParams || '{}')
            let canExceed = IntellegentParams.canExceed || false
            let weightList = IntellegentParams.weightList || []
            if (_getUpAmount) {
              canExceed = false
            }
            let tempRes = that.getGreedyArr(
              curItem.RightsList,
              needPayTemp,
              weightList,
              canExceed,
              item.SelectedMaxCount,
              tempNeedPay != Number.MAX_VALUE,
              tempNeedPay
            )
            let tempTotal = 0,
              needR = false
            for (let i = 0, len = tempRes.length; i < len; i++) {
              let itemindex = tempRes[i]
              if (!(!curItem.RightsList[itemindex].CheckedM && curItem.SelectedMaxCount > 0 && curItem.SelectedMaxCountShow == 0 && tempTotal < needPayTemp)) {
                tempTotal += curItem.RightsList[itemindex].Amount
                curItem.RightsList[itemindex].CheckedM = !curItem.RightsList[itemindex].CheckedM
                needR = true
                let filterRes = curItem.RightsList.filter(function (i) {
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
            } else {
              that.data._isFinished_ic = that.data.IntelligentChoice.length == 0
              if (that.data.IntelligentChoice.length > 0) {
                that.Intelligent()
                return false
              }
            }
          } else if (IntellegentType == 4) {
            //根据选项逐步处理，需要已优惠后应付金额
            let needPay = that.data._extraData.NeedPayAmount
            //获取上限值
            var tempNeedPay = that.GetHandleSelect()
            var _getUpAmount = tempNeedPay <= needPay
            var needPayTemp = tempNeedPay < needPay ? tempNeedPay : needPay
            let IntellegentParams = JSON.parse(item.IntellegentParams || '{}')
            let canExceed = IntellegentParams.canExceed || false
            if (_getUpAmount) {
              canExceed = false
            }
            let tempTotal = 0,
              needR = false
            for (let itemindex = 0; itemindex < len; itemindex++) {
              const currentRight = curItem.RightsList[itemindex]
              // 只智选金额大于0的项
              if (currentRight.Amount <= 0) {
                continue
              }
              if (!(!currentRight.CheckedM && curItem.SelectedMaxCount > 0 && curItem.SelectedMaxCountShow == 0 && tempTotal < needPayTemp)) {
                tempTotal += currentRight.Amount
                if (tempTotal > needPayTemp && !canExceed) {
                  // 智选金额超过了实付金额，如果后台关闭了允许超过实付金额按钮，则终止智选
                  needR = true
                  break
                }
                currentRight.CheckedM = !currentRight.CheckedM
                needR = true
                let filterRes = curItem.RightsList.filter(function (i) {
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
              if (tempTotal >= needPayTemp || (curItem.SelectedMaxCount > 0 && curItem.SelectedMaxCountShow == 0)) {
                break
              }
            }
            if (needR) {
              that.RefreshPrice()
            } else {
              that.data._isFinished_ic = that.data.IntelligentChoice.length == 0
              if (that.data.IntelligentChoice.length > 0) {
                that.Intelligent()
                return false
              }
            }
          }
        }
      } else {
        that.data._isFinished_ic = that.data.IntelligentChoice.length == 0
        if (that.data.IntelligentChoice.length > 0) {
          that.Intelligent()
          return false
        }
      }
    },
    initDiscount (dataArray) {
      const curHandle = this
      let list = []
      // , StandOrderRecordList = ['1', '2', '3', '4', '5'] && StandOrderRecordList.indexOf(dataArray[i].RightsList[0].OrderRecord) > -1
      // 标准优惠规则，去除原有Check
      var StandOrderRecordList = ['1', '2', '3', '4', '5']
      if (dataArray != null) {
        for (let i = 0, len = dataArray.length; i < len; i++) {
          if (dataArray[i] != null && dataArray[i].IsShow) {
            var count = Object.keys(curHandle.data.discountData).length + 1,
              key = `key_${count}`
            dataArray[i].BindID = key

            dataArray[i].Checked = dataArray[i].Status && dataArray[i].Checked // isUseRights && dataArray[i].Status && dataArray[i].Checked;

            //将以前标准优惠默认选中更新到智选中
            if (
              dataArray[i].RightsList.length > 0 &&
              dataArray[i].Checked &&
              dataArray[i].Status &&
              StandOrderRecordList.indexOf(dataArray[i].RightsList[0].OrderRecord) == -1
            ) {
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
            dataArray[i].isShowModal_M = false
            curHandle.data.discountData[key] = dataArray[i]
            list.push(dataArray[i])

            if (dataArray[i].RightsList.length > 0) {
              curHandle.data._mappingData[`OrderRecord${dataArray[i].RightsList[0].OrderRecord}`] = list.length - 1
            }

            if (dataArray[i].IsIntellegent && dataArray[i].Status) {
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
      }
    },
    itemtap (e) {
      const curHandle = this
      let type = e.currentTarget.dataset.showtype,
        disabled = e.currentTarget.dataset.disabled,
        itemindex = e.currentTarget.dataset.itemindex,
        curItem = curHandle.data.RightsRuleModelList[itemindex]
      if (this.data.isDisabled) {
        this.triggerEvent('DisabledEvent')
        return
      }
      if (disabled || curItem.disabled) {
        return
      }
      if (curItem.IsZeroLimit && curItem.zeroDis) {
        return
      }
      if ((type == 1 || type == 2) && curItem.isShowModal) {
        if (type == 1) {
          curHandle.tapHandle(e)
        } else {
          curHandle.tapHandle_m(e)
        }
        return
      }
      curHandle.data._curItem = curItem.RightsList[0].OrderRecord
      if (type == 0) {
        // 手动点击勾选型，清空差异项列表
        curHandle.data.selectedDiffList = []
        if (curHandle.data._isZreoTip && !curItem.Checked && curHandle.data._extraData.NeedPayAmount == 0 && !curHandle.data._discountClick) {
          curHandle.showDiscount()
          return
        }
        curHandle.RefreshPrice()
      } else if (type == 1 || type == 2) {
        let tempSelected = curItem.RightsList.filter(function (i) {
          return i.Checked
        })
        if (
          curHandle.data._isZreoTip &&
          curHandle.data._extraData.NeedPayAmount == 0 &&
          !curItem.Checked &&
          !curHandle.data._discountClick &&
          tempSelected.length == 0
        ) {
          curHandle.showDiscount()
          return
        }
        // 展开单选或多选列表时触发事件
        this._tapTriggerFun({ type: type, open: true })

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
            [`RightsRuleModelList[${itemindex}]`]: curItem,
          })
        }

        curHandle.setData({
          [`RightsRuleModelList[${itemindex}].isShowModal`]: true,
          [`RightsRuleModelList[${itemindex}].isShowModal_M`]: true,
        })
      }
    },
    itemtap1 (e) {
      const { itemindex, showtype, disabled } = e.currentTarget.dataset
      if (disabled) return
      if (showtype == 0) {
        this.setData(
          {
            [`RightsRuleModelList1[${itemindex}].Checked`]: !this.data.RightsRuleModelList1[itemindex].Checked,
          },
          () => {
            // 刷新金额
            const data = this._getFreeInfo()
            this._triggerFun(data, this.data.NumType.queryNum)
          }
        )
      }
    },
    _tapTriggerFun (data, _type) {
      //直接触发，逻辑留给调用方处理,needUpdate用于通知外部在查费后需要更新一下组件（当存在0元限制的时候）
      const myEventDetail = {
        data: data || {},
      } // detail对象，提供给事件监听函数
      const myEventOption = {} // 触发事件的选项
      this.triggerEvent('ClickPopEvent', myEventDetail, myEventOption)
    },
    getIndex (key) {
      return this.data._mappingData[`OrderRecord${key}`]
    },
    getValue (index, needCheck = true, needS = false) {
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
          // 当前选择单选项是本身的时候，区分，只看CheckedM。
          if ((!needS && item.CheckedM) || (needS && (item.CheckedM || item.Checked))) {
            res += item.Amount
          }
        })
        return res
      }
    },
    getRuleName (key) {
      const that = this
      let curItem = that.data.RightsRuleModelList[that.getIndex(key)]
      if (curItem == undefined) {
        return ''
      }
      return curItem.RuleName || ''
    },
    showDiscount () {
      let that = this
      that.data._discountClick = true
      that.showModel({
        _isShow: true,
        _content: '当前选择的优惠内容已足够抵扣应付费用，不必再选择额外的优惠',
      })
    },
    showModel (option) {
      const that = this
      let opt = option || { _isShow: true }
      that.setData({
        _isShow: opt._isShow,
        _content: opt._content || '',
        _hasCancel: opt._hasCancel || false,
      })
    },
    hideModel (e) {
      const that = this
      that.setData({
        _isShow: false,
      })
    },
    signFigures (num, rank) {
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
    AmountSortAscending (a, b) {
      return a.Amount - b.Amount
    },
    AmountSort (a, b) {
      return b.Amount - a.Amount
    },
    getGreedyArr (origin, needPay, weightListParam, canExceedParam, SelectedMaxCountParam, isUserUpper, UpperAmount) {
      const n = origin.length
      let canExceed = canExceedParam || false
      let weightList = weightListParam || []
      let SelectedMaxCount = SelectedMaxCountParam || 0
      if (weightList.length == 0) {
        for (let i = 0; i < n; i++) {
          weightList.push(i)
        }
      }
      let totalTemp = 0,
        resArr = []
      for (let i = 0; i < n && totalTemp < needPay; i++) {
        if (origin[weightList[i]].Amount > 0) {
          if (totalTemp + origin[weightList[i]].Amount <= needPay && (resArr.length < SelectedMaxCount || SelectedMaxCount == 0)) {
            totalTemp += origin[weightList[i]].Amount
            resArr.push(weightList[i])
          }
        }
        if (resArr.length == SelectedMaxCount && SelectedMaxCount != 0) {
          break
        }
      }
      var length = resArr.length
      if (length > 0 && length != n && totalTemp < needPay && canExceed) {
        var lastIndex = resArr[length - 1]
        var tempItem = origin[lastIndex]
        var waitSelect = []
        for (var i = 0; i < n; i++) {
          if (resArr.indexOf(weightList[i]) == -1 && totalTemp + origin[weightList[i]].Amount >= needPay) {
            if (isUserUpper) {
              if (totalTemp + origin[weightList[i]].Amount <= UpperAmount) {
                waitSelect.push({
                  index: weightList[i],
                  Amount: origin[weightList[i]].Amount,
                })
              }
            } else {
              waitSelect.push({
                index: weightList[i],
                Amount: origin[weightList[i]].Amount,
              })
            }
          }
        }
        var waitSelectLen = waitSelect.length
        if (waitSelectLen > 0) {
          waitSelect.sort(this.AmountSortAscending)
          for (var j = 0; j < waitSelectLen; j++) {
            var tempT = waitSelect[j].Amount + totalTemp
            if (tempT >= needPay) {
              for (var k = length - 1; k >= 0; k--) {
                if (tempT - origin[weightList[resArr[k]]].Amount >= needPay) {
                  resArr.splice(k, 1)
                }
              }
              if ((SelectedMaxCount != 0 && resArr.length < SelectedMaxCount) || SelectedMaxCount == 0) {
                resArr.push(waitSelect[j].index)
                break
              } else {
                tempT = tempT - waitSelect[j].Amount
              }
            }
          }
        }
      } else if (length == 0 && canExceed) {
        var waitSelect = []
        var tempNeedPay = Number.MAX_VALUE,
          tempIndex = -1,
          tempAmount = 0
        for (var i = 0; i < n; i++) {
          if (resArr.indexOf(weightList[i]) == -1 && origin[weightList[i]].Amount > 0 && origin[weightList[i]].Amount < tempNeedPay) {
            if (!isUserUpper || (isUserUpper && origin[weightList[i]].Amount <= UpperAmount)) {
              tempIndex = weightList[i]
              tempAmount = origin[weightList[i]].Amount
              tempNeedPay = tempAmount
            }
          }
        }
        if (tempIndex > -1) {
          waitSelect.push({
            index: tempIndex,
            Amount: tempAmount,
          })
          resArr.push(tempIndex)
        }
      }
      return resArr
    },
    //helper method end
    showTips (upperItem) {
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
      that.showModel({
        _isShow: true,
        _content: txt,
      })
    },
    UpperHandle () {
      const that = this,
        data = that.data
      let res = false
      if (data._discountLimitModel.UpperList && data._discountLimitModel.UpperList.length > 0) {
        data._discountLimitModel.UpperList.forEach((item, index) => {
          if (item.OrderRecordList.indexOf(that.data._curItem) > -1) {
            let val = that.getValue(that.getIndex(that.data._curItem), false, false)
            item.OrderRecordList.forEach(itemL => {
              if (that.data._curItem != itemL) {
                val += that.getValue(that.getIndex(itemL), true, true)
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
    handleSelect () {
      const that = this
      let item = that.data._curItem,
        index = that.getIndex(item),
        curItem = that.data.RightsRuleModelList[index]
      if (curItem == undefined || curItem.ShowType == 0) {
        return
      }
      curItem.RightsList.forEach(item => {
        item.CheckedM = false
        item.Disabled = false
      })
      if (curItem.ShowType == 2) {
        curItem.SelectedMaxCountShow = curItem.SelectedMaxCount
      }
      that.setData({
        [`RightsRuleModelList[${index}].RightsList`]: curItem.RightsList,
      })
    },
    MutexHandle () {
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
    HandleTap () {
      const that = this
      let index = that.getIndex(that.data._curItem)
      let curItem = that.data.RightsRuleModelList[index]
      let type = curItem.ShowType

      // 注意：差异项列表在调用入口处清空，智选时累积记录
      if (type == 0) {
        // 勾选型
        const willBeChecked = !curItem.Checked
        if (willBeChecked) {
          // 记录新增选中的差异项
          that.data.selectedDiffList.push({
            type: 0,
            index: index,
            orderRecord: curItem.RightsList[0].OrderRecord,
          })
        }
        that.setData({
          [`RightsRuleModelList[${index}].Checked`]: !curItem.Checked,
        })
      } else if (type == 1) {
        // 单选型
        let filterRes = curItem.RightsList.filter(function (i) {
          return i.CheckedM
        })

        // 找出之前选中的项
        let prevSelected = curItem.RightsList.find(function (i) {
          return i.Checked
        })

        // 找出当前选中的项
        let curSelected = filterRes.length > 0 ? filterRes[0] : null

        // 记录差异项：只有新增选中才记录（取消选中不记录）
        if (curSelected && (!prevSelected || prevSelected.RightsID !== curSelected.RightsID)) {
          that.data.selectedDiffList.push({
            type: 1,
            index: index,
            rightsID: curSelected.RightsID,
            orderRecord: curSelected.OrderRecord,
          })
        }

        curItem.isNotU = !filterRes.length
        curItem.Checked = filterRes.length > 0
        curItem.RightsList.forEach(function (i) {
          i.Checked = i.CheckedM
          i.CheckedM = false
        })
        curItem.isShowModal_M = false

        that.setData(
          {
            [`RightsRuleModelList[${index}]`]: that.data.RightsRuleModelList[index],
          },
          function () {
            that.setData({
              [`RightsRuleModelList[${index}].isShowModal`]: false,
            })
          }
        )
      } else if (type == 2) {
        // 多选型
        let filterRes = curItem.RightsList.filter(function (i) {
          return i.CheckedM
        })

        // 找出之前已选中的项的RightsID集合
        let prevSelectedIDs = new Set()
        curItem.RightsList.forEach(function (i) {
          if (i.Checked) {
            prevSelectedIDs.add(i.RightsID)
          }
        })

        // 找出新增选中的项（差异项）
        filterRes.forEach(function (i) {
          if (!prevSelectedIDs.has(i.RightsID)) {
            that.data.selectedDiffList.push({
              type: 2,
              index: index,
              rightsID: i.RightsID,
              orderRecord: i.OrderRecord,
            })
          }
        })

        curItem.isNotU = !filterRes.length
        curItem.Checked = filterRes.length > 0
        curItem.RightsList.forEach(function (i) {
          i.Checked = i.CheckedM
        })
        curItem.isShowModal_M = false

        that.setData(
          {
            [`RightsRuleModelList[${index}]`]: that.data.RightsRuleModelList[index],
          },
          function () {
            that.setData({
              [`RightsRuleModelList[${index}].isShowModal`]: false,
            })
          }
        )
      }
    },
    ZeroHandle () {
      let that = this,
        data = that.data.RightsRuleModelList,
        NeedPayAmount = that.data._extraData.NeedPayAmount
      for (let i = 0, len = that.data.RightsRuleModelList.length; i < len; i++) {
        let curItem = that.data.RightsRuleModelList[i]
        //处理0元限制前，先判断该项是否可选，是否被选中过，再看是否支持0元限制
        if (!curItem.disabled && curItem.Status && !curItem.Checked && curItem.IsZeroLimit) {
          if (curItem.ShowType == 0) {
            that.setData(
              {
                [`RightsRuleModelList[${i}].zeroDis`]: NeedPayAmount <= 0,
              },
              function () {
              }
            )
          } else {
            if (NeedPayAmount <= 0) {
              that.setData({
                [`RightsRuleModelList[${i}].zeroDis`]: true,
              })
            } else {
              let count = 0,
                len = curItem.RightsList.length,
                curRightIndex = 0,
                curRightAmount = Number.MAX_VALUE
              for (let j = 0; j < len; j++) {
                if (curItem.RightsList[j].Amount > 0) {
                  let isTrue = NeedPayAmount - curItem.RightsList[j].Amount <= 0
                  curItem.RightsList[j].IsShowItem = isTrue
                  if (isTrue) {
                    count += 1
                    if (curRightAmount >= curItem.RightsList[j].Amount) {
                      curRightAmount = curItem.RightsList[j].Amount
                      curRightIndex = j
                    }
                  }
                }
              }
              if (count == len) {
                curItem.RightsList[len - 1].IsShowItem = false
              } else {
                curItem.RightsList[curRightIndex].IsShowItem = false
              }
              that.setData({
                [`RightsRuleModelList[${i}].zeroDis`]: false,
                [`RightsRuleModelList[${i}].RightsList`]: curItem.RightsList,
              })
            }
          }
        } else if (!curItem.disabled && curItem.Status && curItem.Checked && curItem.IsZeroLimit) {
          let indexT = that.getIndex(that.data._curItem)
          let curItemT = that.data.RightsRuleModelList[indexT]
          if ((curItem.ShowType == 1 || curItem.ShowType == 2) && curItemT.BindID != curItem.BindID) {
            let AmountSelectedItem = curItem.RightsList.filter(x => x.Checked)
            let AmountSelected = 0
            if (AmountSelectedItem.length > 0) {
              for (var m = 0; m < AmountSelectedItem.length; m++) {
                AmountSelected = AmountSelectedItem[m].Amount
              }
            }
            let count = 0,
              len = curItem.RightsList.length,
              curRightIndex = 0
            for (let j = 0; j < len; j++) {
              if (curItem.RightsList[j].Amount > 0) {
                let isTrue = NeedPayAmount + AmountSelected - curItem.RightsList[j].Amount <= 0
                curItem.RightsList[j].IsShowItem = isTrue
                if (isTrue) {
                  count += 1
                  curRightIndex = j
                }
              }
            }
            if (count == len) {
              curItem.RightsList[len - 1].IsShowItem = false
            } else {
              curItem.RightsList[curRightIndex].IsShowItem = false
            }
            that.setData({
              [`RightsRuleModelList[${i}].zeroDis`]: false,
              [`RightsRuleModelList[${i}].RightsList`]: curItem.RightsList,
            })
          }
        }
      }
    },
    ItemStatus () {
      let res = false
      const that = this
      let index = that.getIndex(that.data._curItem)
      let curItem = that.data.RightsRuleModelList[index]
      if (curItem.ShowType == 0) {
        res = !curItem.Checked
      } else if (curItem.ShowType == 1) {
        let filterRes = curItem.RightsList.filter(function (i) {
          return i.CheckedM
        })
        res = filterRes.length > 0
      } else if (curItem.ShowType == 2) {
        let filterRes = curItem.RightsList.filter(function (i) {
          return i.CheckedM
        })
        res = filterRes.length > 0
      }
      return res
    },
    RuleHandle () {
      // 上限处理
      if (this.ItemStatus() && this.UpperHandle()) {
        return true
      }
      this.HandleTap()
      // 互斥处理
      this.MutexHandle()

      return false
    },
    _getFreeInfo () {
      let data = {
        Minutes: 0,
        Amount: 0,
        AllowanceAmount: 0,
        ChargeAmount: 0,
      }

      // 优惠
      this.data.RightsRuleModelList.forEach(function (i, v) {
        if (i.ShowType == 0) {
          if (i.Checked) {
            if (i.RightsList[0].RightsType == 0) {
              data.Amount += parseFloat(i.RightsList[0].Amount)
              data.AllowanceAmount += parseFloat(i.RightsList[0].AllowanceAmount)
            } else {
              data.Minutes += parseFloat(i.RightsList[0].Minutes)
            }
          }
        } else {
          i.RightsList.forEach(function (item) {
            if (item.Checked) {
              if (item.RightsType == 0) {
                data.Amount += parseFloat(item.Amount)
                data.AllowanceAmount += parseFloat(item.AllowanceAmount)
              } else {
                data.Minutes += parseFloat(item.Minutes)
              }
            }
          })
        }
      })

      // 其他费用
      this.data.RightsRuleModelList1.forEach(function (i, v) {
        if (i.ShowType == 0) {
          if (i.Checked) {
            if (i.RightsList[0].RightsType == 0) {
              data.ChargeAmount += parseFloat(i.RightsList[0].Amount)
            }
          }
        } else {
          i.RightsList.forEach(function (item) {
            if (item.Checked) {
              if (item.RightsType == 0) {
                data.ChargeAmount += parseFloat(i.RightsList[0].Amount)
              }
            }
          })
        }
      })

      return data
    },
    RefreshPrice () {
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
      this._triggerFun(data, this.data.NumType.queryNum)
    },
    _setTitle (val) {
      this.setData({
        _title: val,
      })
    },
    _setTitleShop (val) {
      this.setData({
        _title_shop: val,
      })
    },
    _setRefreshData (val) {
      let that = this
      let objData = val || {}
      if (Object.prototype.toString.call(objData) !== '[object Object]' || Object.keys(objData).length == 0) {
        return
      }
      // 根据传入的objData中的data值进行规则内容更新 || !objData.needFresh
      that.data._extraData.NeedPayAmount = objData.data || 0
      if (that.data._isHasZero) {
        // that.test()
        that.ZeroHandle()
      }
      if (!that.data._isFinished_ic) {
        that.Intelligent()
      }
    },
    singleTap (e) {
      const curHandle = this
      let disabled = e.currentTarget.dataset.disabled,
        itemindex = e.currentTarget.dataset.itemindex,
        itemindex_fir = e.currentTarget.dataset.itemindex_fir,
        curItem = curHandle.data.RightsRuleModelList[itemindex_fir]

      if (disabled) return

      if (itemindex == -1 && curItem.isNotU) {
        curHandle.setData({
          [`RightsRuleModelList[${itemindex_fir}].isShowModal`]: false,
          [`RightsRuleModelList[${itemindex_fir}].isShowModal_M`]: false,
        })
        curHandle._tapTriggerFun({ type: 1, open: false })
        return
      }

      // 手动点击单选型，清空差异项列表
      curHandle.data.selectedDiffList = []

      if (itemindex == -1) {
        curItem.RightsList.forEach(function (i, v) {
          i.Checked = false
          i.CheckedM = false
        })

        curItem.Checked = false
        curItem.isNotU = true
        curItem.isShowModal_M = false

        curHandle.setData(
          {
            [`RightsRuleModelList[${itemindex_fir}]`]: curItem,
          },
          function () {
            curHandle.RefreshPrice()
            curHandle._tapTriggerFun({ type: 1, open: false })
          }
        )
        return
      }

      if (curItem.RightsList[itemindex].Checked) {
        curHandle.setData({
          [`RightsRuleModelList[${itemindex_fir}].isShowModal`]: false,
          [`RightsRuleModelList[${itemindex_fir}].isShowModal_M`]: false,
        })
        curHandle._tapTriggerFun({ type: 1, open: false })
        return
      }

      curItem.RightsList.forEach(function (i, index) {
        i.CheckedM = index == itemindex
      })
      curItem.isShowModal = false
      curItem.isShowModal_M = false
      curHandle.setData(
        {
          [`RightsRuleModelList[${itemindex_fir}]`]: curItem,
        },
        function () {
          curHandle.RefreshPrice()
          curHandle._tapTriggerFun({ type: 1, open: false })
        }
      )
    },
    multiTap (e) {
      const curHandle = this
      let disabled = e.currentTarget.dataset.disabled,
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
      let filterRes = curItem.RightsList.filter(function (i) {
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

      curHandle.setData({
        [`RightsRuleModelList[${itemindex_fir}]`]: curItem,
      })
      // 点击展开项时触发事件
      curHandle._tapTriggerFun({ type: 2, open: false })
    },
    multiSingleTap (e) {
      const { itemindex, itemindex_fir } = e.currentTarget.dataset
      const curItem = this.data.RightsRuleModelList[itemindex_fir]
      if (!curItem) {
        return
      }

      const selectedItem = itemindex == -1 ? null : curItem.RightsList[itemindex]
      if (itemindex != -1 && !selectedItem) {
        return
      }
      if (itemindex == -1 && curItem.isNotU) {
        this.setData({
          [`RightsRuleModelList[${itemindex_fir}].isShowModal`]: false,
          [`RightsRuleModelList[${itemindex_fir}].isShowModal_M`]: false,
        })
        this._tapTriggerFun({ type: 2, open: false })
        return
      }
      const checkedCount = curItem.RightsList.filter(item => item.Checked).length
      if (selectedItem && selectedItem.Checked && checkedCount === 1) {
        this.setData({
          [`RightsRuleModelList[${itemindex_fir}].isShowModal`]: false,
          [`RightsRuleModelList[${itemindex_fir}].isShowModal_M`]: false,
        })
        this._tapTriggerFun({ type: 2, open: false })
        return
      }

      curItem.RightsList.forEach(item => {
        item.CheckedM = false
        item.Disabled = false
      })
      if (curItem.SelectedMaxCount > 0) {
        curItem.SelectedMaxCountShow = curItem.SelectedMaxCount
      }

      if (itemindex == -1) {
        curItem.RightsList.forEach(item => {
          item.Checked = false
        })
        curItem.Checked = false
        curItem.isNotU = true
        curItem.isShowModal = false
        curItem.isShowModal_M = false
        this.setData(
          {
            [`RightsRuleModelList[${itemindex_fir}]`]: curItem,
          },
          () => {
            this.multiConfirm()
            this._tapTriggerFun({ type: 2, open: false })
          }
        )
        return
      }

      if (!curItem.RightsList[itemindex]) {
        return
      }
      curItem.isNotU = false
      this.multiTap(e)
      this.multiConfirm()
    },
    tapHandle (e) {
      const curHandle = this
      let itemindex = e.currentTarget.dataset.itemindex
      // 收起单选列表时触发事件
      this._tapTriggerFun({ type: 1, open: false })
      curHandle.setData({
        [`RightsRuleModelList[${itemindex}].isShowModal`]: false,
        [`RightsRuleModelList[${itemindex}].isShowModal_M`]: false,
      })
    },
    tapHandle_m (e) {
      //多选,中间状态页面调整
      const curHandle = this
      let itemindex = e.currentTarget.dataset.itemindex,
        curItem = curHandle.data.RightsRuleModelList[itemindex],
        filterRes = curItem.RightsList.filter(function (i) {
          return i.Checked
        })
      curItem.isNotU = !filterRes.length
      curItem.Checked = filterRes.length
      // 收起多选列表时触发事件
      this._tapTriggerFun({ type: 2, open: false })
      curItem.RightsList.forEach(function (i) {
        i.CheckedM = i.Checked || false
      })
      let filterResM = curItem.RightsList.filter(function (i) {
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
      curItem.isShowModal = false
      curHandle.setData({
        [`RightsRuleModelList[${itemindex}]`]: curItem,
      })
    },
    multiConfirm (e) {
      // 手动点击多选型确认，清空差异项列表
      this.data.selectedDiffList = []
      this.RefreshPrice()
    },
    fresh () {},
    _setMallID (val) {
      this.data._mallID = val
    },
    _setBusiType (val) {
      this.data._type = val
    },
    //获取优惠项明细
    getRightsModelList () {
      let result = {},
        list = [],
        resData = { Minutes: 0, Amount: 0, ChargeAmount: 0 },
        temp = {},
        hasDiscount = false

      // 优惠
      this.data.RightsRuleModelList.forEach(i => {
        temp = {}
        if (i.Checked) {
          temp.RuleShowType = i.RuleShowType || 0
          temp.RightsName = i.RuleName
          if (i.ShowType == 0) {
            let RightsItemModelList = []
            temp.OrderRecord = i.RightsList[0].OrderRecord
            temp.Minutes = i.RightsList[0].Minutes
            temp.Amount = i.RightsList[0].Amount
            temp.RightsID = i.RightsList[0].RightsID
            temp.RightsType = i.RightsList[0].RightsType
            temp.AllowanceAmount = i.RightsList[0].AllowanceAmount
            if (temp.RightsType == 0) {
              resData.Amount += parseFloat(temp.Amount)
              resData.AllowanceAmount += parseFloat(temp.AllowanceAmount)
            } else {
              resData.Minutes += parseFloat(temp.Minutes)
            }
            RightsItemModelList = [JSON.parse(JSON.stringify(temp))]
            temp.RightsItemModelList = RightsItemModelList
          } else if (i.ShowType == 1 || i.ShowType == 2) {
            let data = {
                Minutes: 0,
                Amount: 0,
                AllowanceAmount: 0,
              },
              ids = [],
              RightsItemModelList = []
            i.RightsList.filter(item => {
              return item.Checked
            }).forEach(item => {
              temp.OrderRecord = item.OrderRecord
              temp.RightsType = item.RightsType
              ids.push(item.RightsID)
              if (item.RightsType == 0) {
                data.Amount += parseFloat(item.Amount)
                data.AllowanceAmount += parseFloat(item.AllowanceAmount)
                resData.Amount += parseFloat(item.Amount)
                resData.AllowanceAmount += parseFloat(item.AllowanceAmount)
              } else {
                data.Minutes += parseFloat(item.Minutes)
                resData.Minutes += parseFloat(item.Minutes)
              }
              RightsItemModelList.push({
                OrderRecord: item.OrderRecord,
                Amount: item.Amount,
                AllowanceAmount: item.AllowanceAmount,
                RightsID: item.RightsID,
                RightsName: item.RightsName,
                RightsType: item.RightsType,
              })
            })
            temp.Minutes = data.Minutes
            temp.Amount = data.Amount
            temp.AllowanceAmount = data.AllowanceAmount
            temp.RightsID = ids.join(',')
            temp.RightsItemModelList = RightsItemModelList
          }
          list.push(temp)
        }
        const canUse = this.data.infoItem.IsUseRights && i.Status && i.IsShow
        const validate1 = i.ShowType == 0 && i.RightsList.length > 0 && (i.RightsList[0].Minutes > 0 || i.RightsList[0].Amount > 0)
        const validate2 = (i.ShowType == 1 || i.ShowType == 2) && i.RightsList.filter(item => item.Amount > 0 || item.Minutes > 0).length > 0
        hasDiscount = hasDiscount || (canUse && (validate1 || validate2))
      })

      // 其他费用
      this.data.RightsRuleModelList1.forEach(i => {
        temp = {}
        if (i.Checked) {
          temp.RuleShowType = i.RuleShowType || 0
          temp.RightsName = i.RuleName
          if (i.ShowType == 0) {
            let RightsItemModelList = []
            temp.OrderRecord = i.RightsList[0].OrderRecord
            temp.Minutes = i.RightsList[0].Minutes
            temp.Amount = i.RightsList[0].Amount
            temp.RightsID = i.RightsList[0].RightsID
            temp.RightsType = i.RightsList[0].RightsType
            temp.AllowanceAmount = i.RightsList[0].AllowanceAmount
            if (temp.RightsType == 0) {
              // 其他费用
              resData.ChargeAmount += parseFloat(i.RightsList[0].Amount)
            }
            RightsItemModelList = [JSON.parse(JSON.stringify(temp))]
            temp.RightsItemModelList = RightsItemModelList
          }
          list.push(temp)
        }
      })

      result.hasDiscount = hasDiscount
      result.list = list
      result.freeData = resData
      return result
    },
    _triggerFun (data, _type) {
      //直接触发，逻辑留给调用方处理,needUpdate用于通知外部在查费后需要更新一下组件（当存在0元限制的时候）
      const myEventDetail = {
        data: data || {},
        type: _type,
        needUpdate: this.data._isHasZero,
      } // detail对象，提供给事件监听函数
      const myEventOption = {} // 触发事件的选项
      this.triggerEvent('RefreshEvent', myEventDetail, myEventOption)
    },
    _dedcutHandle (res, _type) {
      const that = this
      that._triggerFun(res, _type)
    },
    deductDiscount () {
      const that = this
      let resulst = that.getRightsModelList()
      let postData = {
        MallID: that.data.extraData.MallID,
        BusiType: that.data.busiType,
        BusiID: that.data.extraData.BusiID,
        BusinessID: that.data.extraData.BusinessID || '',
        rightsList: resulst.list,
      }
      //核销权益
      util.invokeAPI(`${getApp().globalData.domain}api/discount/DiscountCore/Deduct`, postData, {
        successCallback: function (res) {
          that._dedcutHandle(res, that.data.NumType.deductNum)
        },
        errorCallback: function (res) {
          that._dedcutHandle(res, that.data.NumType.deductNum)
        },
      })
    },
    rollBackDiscount () {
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
      util.invokeAPI(`${getApp().globalData.domain}api/discount/DiscountCore/RollBack`, postData, {
        successCallback: function (res) {
          that._rollBackHandle(res, that.data.NumType.rollbackNum)
        },
        errorCallback: function (res) {
          that._rollBackHandle(res, that.data.NumType.rollbackNum)
        },
      })
    },
    _rollBackHandle (res, _type) {
      const that = this
      that._triggerFun(res, _type)
    },
    _setExtraData (val) {
      let tempDesc = val._OfflineDeduction || ''
      if (tempDesc != '') {
        this.setData({
          _OfflineDeduction: tempDesc,
        })
      }
      Object.assign(this.data._extraData, val)
      if (val.mType == 0) {
        this.getDiscount()
      } else if (val.mType == 1) {
        this.deductDiscount()
      } else if (val.mType == 2) {
        this.rollBackDiscount()
      }
    },
    _dtypeChange (val) {
      if (val == 0) {
        this.getDiscount()
      } else if (val == 1) {
        this.deductDiscount()
      } else if (val == 2) {
        this.rollBackDiscount()
      }
    },
    _setZeroTip (val) {
      this.data._isZreoTip = val
    },
    /**
     * 取消本次操作新增选中的差异项
     * @returns {boolean} 是否成功取消
     */
    cancelLastSelection () {
      const that = this
      const diffList = that.data.selectedDiffList

      if (!diffList || diffList.length === 0) {
        return false
      }

      let needRefresh = false
      const affectedIndexes = new Set()

      // 遍历所有差异项，逐一取消选中
      diffList.forEach(diffItem => {
        const curItem = that.data.RightsRuleModelList[diffItem.index]
        if (!curItem) return

        affectedIndexes.add(diffItem.index)

        if (diffItem.type === 0) {
          // 勾选型：取消 Checked
          if (curItem.Checked) {
            curItem.Checked = false
            that.setData({
              [`RightsRuleModelList[${diffItem.index}].Checked`]: false,
            })
            needRefresh = true
          }
        } else if (diffItem.type === 1) {
          // 单选型：清除指定项的选中状态
          let hasChange = false
          curItem.RightsList.forEach(item => {
            if (item.Checked && item.RightsID === diffItem.rightsID) {
              item.Checked = false
              hasChange = true
            }
          })
          if (hasChange) {
            const filterRes = curItem.RightsList.filter(i => i.Checked)
            curItem.isNotU = !filterRes.length
            curItem.Checked = filterRes.length > 0
            that.setData({
              [`RightsRuleModelList[${diffItem.index}]`]: curItem,
            })
            needRefresh = true
          }
        } else if (diffItem.type === 2) {
          // 多选型：取消指定项的选中状态
          let hasChange = false
          curItem.RightsList.forEach(item => {
            if (item.Checked && item.RightsID === diffItem.rightsID) {
              item.Checked = false
              item.CheckedM = false
              hasChange = true
            }
          })
          if (hasChange) {
            const filterRes = curItem.RightsList.filter(i => i.Checked)
            curItem.isNotU = !filterRes.length
            curItem.Checked = filterRes.length > 0

            // 更新可选数量
            if (curItem.SelectedMaxCount > 0) {
              curItem.SelectedMaxCountShow = curItem.SelectedMaxCount - filterRes.length
              curItem.RightsList.forEach(i => {
                i.Disabled = false
              })
            }

            that.setData({
              [`RightsRuleModelList[${diffItem.index}]`]: curItem,
            })
            needRefresh = true
          }
        }
      })

      // 对所有受影响的项进行互斥处理
      affectedIndexes.forEach(idx => {
        that.MutexHandleForCancel(idx)
      })

      // 清除差异项记录
      that.data.selectedDiffList = []

      // 如果有变更，触发刷新
      if (needRefresh) {
        let data = that._getFreeInfo()
        that._triggerFun(data, that.data.NumType.queryNum)
      }

      return needRefresh
    },
    /**
     * 取消选中后的互斥处理，恢复被禁用的优惠项
     */
    MutexHandleForCancel (cancelledIndex) {
      const that = this
      const cancelledItem = that.data.RightsRuleModelList[cancelledIndex]
      if (!cancelledItem) return

      const orderRecord = cancelledItem.RightsList[0]?.OrderRecord
      if (!orderRecord) return

      const mutexList = that.data._discountLimitModel.MutexList || []

      mutexList.forEach(mutexItem => {
        if (mutexItem.OrderRecordList.indexOf(orderRecord) > -1) {
          // 找到包含该优惠项的互斥组，恢复同组其他项的可用状态
          mutexItem.OrderRecordList.forEach(itemL => {
            if (itemL !== orderRecord) {
              const idx = that.getIndex(itemL)
              if (idx !== undefined && idx > -1) {
                that.setData({
                  [`RightsRuleModelList[${idx}].disabled`]: false,
                })
              }
            }
          })
        }
      })
    },
    endRuleHandle () {
      this.triggerEvent('end')
    },
  },
})

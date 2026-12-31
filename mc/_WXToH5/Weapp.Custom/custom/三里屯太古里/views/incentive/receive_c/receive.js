const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const IncentiveDesc = require('../utils/IncentiveDesc')
const Calc = require('../utils/Calc')
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    // 表格对象
    dataTableObj: {
      pageNum: 1,
      pageSize: 10,
      total: 0,
      list: [],
    },
    // 列表滚动loading
    listLoading: false,
    // 列表是否加载完
    listFinished: false,

    // 满赠ID
    incentiveId: '',
    // 规则ID
    ruleId: '',
    // 规则名称
    ruleName: '',
    // 用户积分
    userBonus: 0,
    // 规则信息
    ruleInfo: {},
    // 控制主控部分&选择小票部分显示/隐藏
    showMainControl: true,
    // 消费记录区域高度
    useRecordAreaHeight: 0,
    // 当前选择的小票相关信息
    smtTotal: {
      idArray: [], // 当前选择的小票ID数组
      curnum: 0, // 当前选择的小票总条数
      sumAmount: 0, // 当前选择的小票总金额
      sumBonus: 0, // 当前选择的小票总积分
      maxcount: 0, // 当前最多可领取次数（默认是0）
      v: 1, // 当前选择的领取数量（默认是1）
      dayString: '', // 当前选择的小票的日期（yyyyMMdd），如果是每日累计，则此列有值，否则为""
    },
    // 是否是第一次点击选择消费记录
    isFirstClickSelectUseRecord: true,
    // 提交按钮禁用
    submitBtnDisabled: false,
    // 提交按钮名称
    submitBtnName: '确认参与',
    // 提交弹窗是否显示1
    submitPopIsShow1: false,
    // 提交弹窗标题1
    submitPopTitle1: '',
    // 提交弹窗内容1
    submitPopContent1: '',
    // 提交弹窗是否显示2
    submitPopIsShow2: false,
    // 提交弹窗标题2
    submitPopTitle2: '',
    // 提交弹窗内容2
    submitPopContent2: '',
    // 提交弹窗是否显示3
    submitPopIsShow3: false,
    // 提交弹窗标题3
    submitPopTitle3: '',
    // 提交弹窗内容3
    submitPopContent3: '',
    // 弹窗3出现时前缓存下后台返回的错误信息
    submitPop3ErrorInfo: {},

    domain: getApp().globalData.domain,
    mid: getApp().globalData.mallId,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad (options) {
    const incentiveId = options.ibrID
    const ruleId = options.iarID
    const ruleName = decodeURIComponent(options.ruleName)
    const userBonus = options.userBonus
    this.setData({
      incentiveId,
      ruleId,
      ruleName,
      userBonus,
    })
    this.getRuleInfo()
  },

  // 上拉加载
  onReachBottom () {
    if (!this.data.listFinished) {
      this.setData({
        listLoading: true,
      })
      this.searchList()
    }
  },

  // 查询规则信息
  getRuleInfo () {
    const that = this
    const para = {
      MallID: getApp().globalData.mallId,
      IBRID: this.data.incentiveId,
      IARID: this.data.ruleId,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/order/GetIARInfoByID?_type=3`, para, {
      successCallback: function (res) {
        if (res.d) {
          res.d.joinCondition = IncentiveDesc.JoinConditionDesc(res.d)
          res.d.joinTimes = IncentiveDesc.JoinCountLimitDesc(res.d.JoinCountLimit, res.d.JoinLimitCount)
          that.setData({
            ruleInfo: res.d,
          })
          // 关联埋点
          const _sa = that.data._sa
          that.setData({
            '_sa': {
              ..._sa,
              tit: that.data.ruleName,
              id: that.data.ruleId,
            },
          })
        }
      },
    })
  },

  // 打开额外参与机会弹窗
  handleExtraModal () {
    wx.showModal({
      title: '额外参与机会说明',
      content: this.data.ruleInfo.ExtraChanceExplain,
      showCancel: false,
      confirmText: '好的',
    })
  },

  // 选择领取数量控件callback
  mcCountCallback (e) {
    this.setData({
      ['smtTotal.v']: e.detail.count,
    })
  },

  // 选择消费记录
  handleSelectUseRecord () {
    const that = this
    this.setData({
      showMainControl: false, // 显示选择小票部分
    })
    if (this.data.isFirstClickSelectUseRecord) {
      this.setData({
        isFirstClickSelectUseRecord: false,
      })
      wx.nextTick(async () => {
        const ruleHeight = (await common.queryElementInfoSync('#rule', that)).height
        const titleHeight = (await common.queryElementInfoSync('#title', that)).height
        this.setData({
          useRecordAreaHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44 - ruleHeight - titleHeight,
        })
      })
      this.searchList()
    }
  },

  // 查询消费记录
  searchList () {
    const that = this
    const para = {
      MallID: getApp().globalData.mallId,
      IBRID: this.data.incentiveId,
      IARID: this.data.ruleId,
      IncentiveType: 0, // 所有数据
      PageIndex: this.data.dataTableObj.pageNum++,
      PageSize: this.data.dataTableObj.pageSize,
    }
    this.setData({
      ['dataTableObj.pageNum']: this.data.dataTableObj.pageNum,
    })
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/order/GetCBHByPage?_type=3`, para, {
      successCallback: function (res) {
        that.setData({
          listLoading: false,
        })
        if (res.d && res.d.length) {
          res.d = res.d.map((item) => {
            item.ID = `${item.ID}`
            item.tradeTime = common.dateFormat(item.TradeTime, 'yyyy.MM.dd HH:mm:ss')
            // 非正常可用的小票都置灰（比如：已参加、不满足）
            item.disabled = item.CBHState != 1
            // 若计算规则是每日累计消费，则选择某一天的小票后，将其它天都置灰
            // 若计算规则是单笔消费，则选择某一张小票后，将其它所有小票都置灰
            if ((that.data.ruleInfo.IsEverydayHeapConsume || that.data.ruleInfo.IsSingleConsume) && !common.isNullOrEmpty(that.data.smtTotal.dayString)) {
              if (item.DayString !== that.data.smtTotal.dayString) {
                item.disabled = true
              } else {
                item.disabled = false
              }
            }
            item.checked = false
            return item
          })
          let list = []
          if (that.data.dataTableObj.pageNum === 2) {
            list = res.d
          } else {
            list = that.data.dataTableObj.list.concat(res.d)
          }
          that.setData({
            ['dataTableObj.list']: list,
          })
        } else {
          // 数据全部加载完成
          that.setData({
            listFinished: true,
          })
        }
      },
      errorCallback: function (res) {
        console.log(res)
        that.setData({
          listLoading: false,
        })
      },
    })
  },

  // 消费记录上拉加载
  useRecordLoadMore () {
    if (!this.data.listFinished) {
      this.setData({
        listLoading: true,
      })
      this.searchList()
    }
  },

  // 勾选消费记录
  handleUseRecordChange (e) {
    const values = e.detail.value

    this.data.smtTotal.idArray = []
    this.data.smtTotal.sumAmount = 0
    this.data.smtTotal.sumBonus = 0
    this.data.smtTotal.curnum = values.length
    if (this.data.ruleInfo.IsSingleConsume && this.data.smtTotal.curnum === 1) { // 单笔消费
      this.data.smtTotal.dayString = 'one'
    } else { // 每日或累计消费
      this.data.smtTotal.dayString = ''
    }

    // 求总和
    this.data.dataTableObj.list.forEach((item) => {
      if (values.includes(item.ID)) {
        this.data.smtTotal.sumAmount = Calc.Add(this.data.smtTotal.sumAmount, parseFloat(item.RealAmount))
        this.data.smtTotal.sumBonus += parseInt(item.RealBonus)
        this.data.smtTotal.idArray.push(item.ID)
        // 单笔消费
        if (this.data.smtTotal.dayString !== 'one') {
          this.data.smtTotal.dayString = item.DayString // 每日或累计消费
        }
      }
    })
    this.setData({
      smtTotal: this.data.smtTotal,
    })

    // 选中某张小票后，置灰其它互斥的小票
    this.data.dataTableObj.list = this.data.dataTableObj.list.map((item) => {
      // 更新checked
      if (values.includes(item.ID)) {
        item.checked = true
      } else {
        item.checked = false
      }
      // 直接将此小票解除置灰
      if (item.disabled && item.CBHState == 1) {
        item.disabled = false
      }
      // 要至少选择了一张小票后才可能有置灰操作
      if (this.data.smtTotal.idArray.length === 0) return item
      // 已经置灰或已经被选中的小票不能再置灰
      if (item.disabled || item.checked) return item
      // 每日累计消费，置灰其它不同日期的小票
      // 如果是设置的每日累计消费 或 单笔消费，则需要对小票做互斥
      if (this.data.ruleInfo.IsEverydayHeapConsume || this.data.ruleInfo.IsSingleConsume) {
        // 当前小票与已选择的小票的日期不一致，需要置灰
        if (item.DayString !== this.data.smtTotal.dayString) {
          item.disabled = true
        }
      }
      // 设置了最大的消费限制，选择到最大后，置灰其它所有小票
      // 按消费笔数
      if (this.data.ruleInfo.IsConsumeNumber) {
        // 设置了最大笔数，且当前选择到了最大笔数限制
        if (this.data.ruleInfo.ConsumeNumberMax > 0 && this.data.smtTotal.idArray.length >= this.data.ruleInfo.ConsumeNumberMax) {
          if (this.data.smtTotal.idArray.indexOf(item.ID) === -1) {
            item.disabled = true
          }
        }
      }
      // 按消费额度
      if (this.data.ruleInfo.IsConsumeQuota) {
        // 按消费金额 且 设置了最大消费金额限制
        if (this.data.ruleInfo.IsConsumeMoney && this.data.ruleInfo.ConsumeMoneyMax > 0) {
          // 当前选择的小票金额 + 选择的小票总金额 不能超过设置的最大金额
          const smtAmount = parseFloat(item.RealAmount)
          if (smtAmount + this.data.smtTotal.sumAmount > this.data.ruleInfo.ConsumeMoneyMax) {
            item.disabled = true
          }
        }
        // 按消费积分 且 设置了最大消费积分限制
        if (this.data.ruleInfo.IsConsumeScore && this.data.ruleInfo.ConsumeScoreMax > 0) {
          // 当前选择的小票积分 + 选择的小票总积分 不能超过设置的最大积分
          const smtAmount = parseFloat(item.RealBonus)
          if (smtAmount + this.data.smtTotal.sumBonus > this.data.ruleInfo.ConsumeScoreMax) {
            item.disabled = true
          }
        }
      }
      return item
    })
    this.setData({
      dataTableObj: this.data.dataTableObj,
    })
  },

  // 选好了按钮
  handleSelectOk () {
    this.setData({
      showMainControl: true, // 显示主控部分
    })

    // 当用户选择小票后，计算其最多可以领取多少次赠品
    if (this.data.smtTotal.idArray && this.data.smtTotal.idArray.length > 0) {
      // 注：
      // 1. 假设用户选中的都是正常且可用的小票（单笔消费、每日累计消费、活动期间累计消费）
      // 2. 选择时有js控制，若单笔时则不会选择到多笔，若每日累计消费时，则不会选择到不同天的小票
      const amount1 = parseFloat(this.data.ruleInfo.ConsumeMoney)
      const amount2 = parseFloat(this.data.smtTotal.sumAmount)
      const bonus1 = parseFloat(this.data.ruleInfo.ConsumeScore)
      const bonus2 = parseFloat(this.data.smtTotal.sumBonus)
      const count1 = parseFloat(this.data.ruleInfo.ConsumeNumber)
      const count2 = parseFloat(this.data.smtTotal.curnum)
      // 注：最多领取数量的计算规则描述如下：
      // 1. 如果既按消费额度又按消费笔数，则最多可领取数量为两者与用户选择的相关数量比值的最小值（金额除以用户金额，笔数除以用户笔数，取最小倍数）
      // 2. 如果只有消费额度或只有消费笔数，则分别按照其自己的数值计算最多可领取数量
      // 按消费额度
      if (this.data.ruleInfo.IsConsumeQuota) {
        // 按消费金额
        if (this.data.ruleInfo.IsConsumeMoney) {
          // 舍去小数的整数
          this.data.smtTotal.maxcount = Math.round((amount2 / amount1) - 0.5)
        }
        // 按消费积分
        if (this.data.ruleInfo.IsConsumeScore) {
          // 舍去小数的整数
          this.data.smtTotal.maxcount = Math.round((bonus2 / bonus1) - 0.5)
        }
      }
      // 按消费笔数
      if (this.data.ruleInfo.IsConsumeNumber) {
        // 舍去小数的整数
        const count = Math.round((count2 / count1) - 0.5)
        if (!this.data.ruleInfo.IsConsumeQuota) {
          this.data.smtTotal.maxcount = count
        } else {
          if (count < this.data.smtTotal.maxcount) {
            this.data.smtTotal.maxcount = count
          }
        }
      }
    } else {
      this.data.smtTotal.maxcount = 0
    }

    if (this.data.smtTotal.maxcount < 0) {
      this.data.smtTotal.maxcount = 0
    }

    // 最多可领取数量不能超过剩余参与名额
    if (this.data.smtTotal.maxcount > this.data.ruleInfo.StoreOverJoinCount) {
      this.data.smtTotal.maxcount = this.data.ruleInfo.StoreOverJoinCount
    }

    if (this.data.ruleInfo.ReceiveLimit == 2 && this.data.smtTotal.maxcount > 1) { // 最多可领取数量不能超过领取限制（每人每次只可领一个）
      this.data.smtTotal.maxcount = 1
    } else if (this.data.ruleInfo.ReceiveLimit == 3 && this.data.smtTotal.maxcount > this.data.ruleInfo.ReceiveLimitCount) { // 最多可领取数量不能超过领取限制（每人每次领取份数限制）
      this.data.smtTotal.maxcount = this.data.ruleInfo.ReceiveLimitCount
    }

    // 将当前领取数量初始化为：1
    this.data.smtTotal.v = 1

    this.setData({
      smtTotal: this.data.smtTotal,
    })
  },

  // 确认参与
  handleSubmit () {
    if (this.data.submitBtnDisabled) {
      return
    }
    // 基本数据验证 Start
    // 未选择小票
    if (!this.data.smtTotal.idArray || this.data.smtTotal.idArray.length === 0) {
      this.setData({
        submitPopIsShow1: true,
        submitPopTitle1: '提示',
        submitPopContent1: '请先选择小票',
      })
      return
    }
    // 选择的参与数量为0
    if (this.data.smtTotal.v <= 0) {
      this.setData({
        submitPopIsShow1: true,
        submitPopTitle1: '提示',
        submitPopContent1: '请至少领取一份（参与数量不能为0）',
      })
      return
    }
    // 最多可领取数量不能超过剩余参与名额
    if (this.data.ruleInfo.StoreOverJoinCount <= 0) {
      this.setData({
        submitBtnDisabled: true,
        submitBtnName: '已抢光',
        submitPopIsShow1: true,
        submitPopTitle1: '参与失败',
        submitPopContent1: '活动太火爆，已经被领光光啦，下次再来吧！',
      })
      return
    }
    // 当前选择的小票连领取一份都不够
    if (this.data.smtTotal.maxcount == 0) {
      this.setData({
        submitPopIsShow1: true,
        submitPopTitle1: '提示',
        submitPopContent1: '抱歉，您当前选择的小票还差一点才能领取一份满赠',
      })
      return
    }
    // 验证积分是否足够
    if (this.data.ruleInfo.IsSubtractScore) {
      if (this.data.userBonus < (this.data.ruleInfo.SubtractScore * this.data.smtTotal.v)) {
        this.setData({
          submitPopIsShow1: true,
          submitPopTitle1: '提示',
          submitPopContent1: '抱歉，您当前积分不足，无法参与此活动',
        })
        return
      }
    }
    // 基本数据验证 End

    // 参与提示 Start
    let joinMsg = '活动一旦参与后不可取消，是否确认参与？'
    if (this.data.ruleInfo.IsSubtractScore) {
      joinMsg = `参与此活动将会消耗${this.data.ruleInfo.SubtractScore * this.data.smtTotal.v}积分，且活动一旦参与后不可取消，是否确认参与？`
    }
    this.setData({
      submitPopIsShow2: true,
      submitPopTitle2: '提示',
      submitPopContent2: joinMsg,
    })
    // 参与提示 End
  },

  // 确认参与提交数据
  submitMain () {
    this.setData({
      submitBtnDisabled: true,
      submitBtnName: '提交数据中……',
    })
    const that = this
    const para = {
      MallID: getApp().globalData.mallId,
      IBRID: this.data.incentiveId,
      IARID: this.data.ruleId,
      SendIARCount: this.data.smtTotal.v,
      SmallTicketIDList: this.data.smtTotal.idArray,
      DataSource: 3,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/order/SubmitOrder?_type=3`, para, {
      successCallback: function (res) {
        const url = `${getApp().globalData.domain}a/incentive/${getApp().globalData.mallId}/order/info?id=${res.d.OrderID}&isSuccess=${res.d.IsSuccess ? 1 : 0}`
        common.goRoutePage(url)
      },
      errorCallback: function (res) {
        console.log(res)
        switch (res.m) {
          case 6018:
            that.setData({
              submitBtnDisabled: true,
              submitBtnName: '已抢光',
              submitPopIsShow1: true,
              submitPopTitle1: '参与失败',
              submitPopContent1: '活动太火爆，已经被领光光啦，下次再来吧！',
            })
            break
          case 6009:
            that.setData({
              submitBtnDisabled: true,
              submitBtnName: '会员等级不满足',
              submitPopIsShow1: true,
              submitPopTitle1: '参与失败',
              submitPopContent1: `本次活动${that.data.ruleInfo.JoinCardTypeDesc}参与哦`,
            })
            break
          case 6020:
            that.setData({
              submitBtnDisabled: true,
              submitBtnName: '未开始',
              submitPopIsShow1: true,
              submitPopTitle1: '参与失败',
              submitPopContent1: '抱歉，本次活动还未开始',
            })
            break
          case 6021:
            that.setData({
              submitBtnDisabled: true,
              submitBtnName: '已结束',
              submitPopIsShow1: true,
              submitPopTitle1: '参与失败',
              submitPopContent1: '抱歉，本次活动已结束',
            })
            break
          case 6030:
            that.setData({
              submitBtnDisabled: true,
              submitBtnName: '没有参与机会了',
              submitPopIsShow1: true,
              submitPopTitle1: '参与失败',
              submitPopContent1: '你没有参与机会了',
            })
            break
          case 6019:
            that.setData({
              submitPopIsShow3: true,
              submitPopTitle3: '提示',
              submitPopContent3: `当前只有${res.d.StoreOverJoinCount}个名额咯，最多只能领取${res.d.StoreOverJoinCount}个了，依然确认参与吗？${that.data.ruleInfo.IsSubtractScore ? `确认参与只扣减${res.d.StoreOverJoinCount}个名额所需积分值` : ''}`,
              submitPop3ErrorInfo: res.d,
            })
            break
          default:
            that.setData({
              submitBtnDisabled: true,
              submitBtnName: '参与失败',
              submitPopIsShow1: true,
              submitPopTitle1: '参与失败',
              submitPopContent1: res.e,
            })
            break
        }
      },
    })
  },

  // 二次弹窗 确认
  dubblePopConfim () {
    this.data.smtTotal.v = this.data.submitPop3ErrorInfo.StoreOverJoinCount
    this.setData({
      smtTotal: this.data.smtTotal,
    }, () => {
      // 提交订单数据
      this.submitMain()
    })
  },

  // 二次弹窗 取消
  dubblePopCancel () {
    this.setData({
      submitBtnDisabled: true,
      submitBtnName: '参与失败',
    })
  },
}))
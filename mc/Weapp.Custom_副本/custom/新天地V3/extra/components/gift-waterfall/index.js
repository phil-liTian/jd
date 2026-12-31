// components/gift-waterfall/index.js
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const extraCommon = require('../../utilsv3/common.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 当前分类ID
    categoryId: {
      type: String,
      value: '',
    },
    // 排序类型: ''=默认, 1=最新, 2=最热
    sortType: {
      type: String,
      value: '',
    },
    // 积分排序: ''=默认, '0'=升序, '1'=降序
    bonusSort: {
      type: String,
      value: '',
    },
    // 专享筛选: 数组，如 ['业主专享']
    exclusiveFilter: {
      type: Array,
      value: [],
    },
    // 最新上架: 0=全部, 1=只查近三个月
    isNew: {
      type: Number,
      value: 0,
    },
    // 我可兑换: 0=全部, 1=仅可兑换
    canExchange: {
      type: Number,
      value: 0,
    },
    // 当前用户积分（用于判断"立即兑换"/"积分不足"）
    userBonus: {
      type: Number,
      value: 0,
    },
    // 积分单位文案（如"积分"）
    jifenText: {
      type: String,
      value: '积分',
    },
    // 每页条数
    pageSize: {
      type: Number,
      value: 10,
    },
    // 是否自动加载（组件attached时自动加载第一页）
    autoLoad: {
      type: Boolean,
      value: true,
    },
    showBottomTips: {
      type: Boolean,
      value: true,
    },
    // 不分页：仅加载第一页，禁用加载更多
    noPaging: {
      type: Boolean,
      value: false,
    },
    // 两段式分页：本业态叶子分类ID数组（与 categoryId 互斥，非空时启用两段式）
    phaseCids: {
      type: Array,
      value: [],
    },
    // 两段式顺序：'include-first'=先含后排除(office/life)，'exclude-first'=先排除后含(social)
    phaseOrder: {
      type: String,
      value: 'include-first',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    items: [], // 列表数据
    pageIndex: 1,
    loading: false,
    loadText: '',
    over: false,
    dataNone: 'none',
    giftAPIDomain: api.ApiRootUrl_Gift,
    giftWebDomain: `${getApp().globalData.domain}a/gift/`,
    dateNow: 0, // 服务器当前时间
    timeDiff: 0, // 服务器当前时间与手机当前时间差
    intervalStarted: false,
    setTimeInterval: '',
    isShowCountdown: false,
  },

  /**
   * 组件生命周期
   */
  lifetimes: {
    attached: function () {
      this._isReady = true
      if (this.properties.autoLoad) {
        this.loadData(true)
      }
    },
    detached: function () {
      this._clearInterval()
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * 重新加载（从第一页开始）
     */
    reload: function () {
      this._clearInterval()
      this.loadData(true)
    },

    /**
     * 加载更多（下一页）
     */
    loadMore: function () {
      this.loadData(false)
    },

    /**
     * 加载数据
     * @param {boolean} first - 是否从第一页重新加载
     */
    loadData: function (first) {
      let _this = this
      if (_this.data.loading) return
      if (_this.data.over && !first) return

      if (first) {
        _this._phase = 1
        _this.setData({
          pageIndex: 1,
          items: [],
          over: false,
          dataNone: 'none',
        })
      }

      const phaseCids = _this.properties.phaseCids || []
      const categoryId = _this.properties.categoryId
      // 两段式：未指定单分类且配了 phaseCids 时启用；指定了 categoryId 则走单分类
      const hasSpecificCid = categoryId && categoryId !== '0'
      const isTwoPhase = !hasSpecificCid && phaseCids.length > 0

      let postData = {
        mid: getApp().globalData.mallId,
        pi: _this.data.pageIndex,
        ps: _this.data.pageSize,
        bs: _this.properties.bonusSort,
        ce: _this.properties.canExchange,
        st: _this.properties.sortType,
        excl: _this.properties.exclusiveFilter,
        isnew: _this.properties.isNew,
      }

      if (isTwoPhase) {
        // phase1: include-first→cids / exclude-first→ecids；phase2 取反
        const phase1Include = _this.properties.phaseOrder !== 'exclude-first'
        const useInclude = (_this._phase === 1) === phase1Include
        if (useInclude) {
          postData.cids = phaseCids
        } else {
          postData.ecids = phaseCids
        }
      } else {
        postData.cid = categoryId
      }

      _this.setData({
        loading: true,
        loadText: '正在加载中...',
      })

      common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/GetGiftInfoList`, postData, {
        successCallback: function (res) {
          let result = res.d
          let list = _this.data.items
          let dateNow = 0
          let timeDiff = 0
          let isShowCountdown = false

          if (result == null || result.length == 0) {
            // 两段式 phase1 无数据 → 切换 phase2 继续
            if (isTwoPhase && _this._phase === 1) {
              _this._phase = 2
              // 必须先重置 loading，否则下方 loadData 的防重入判断(if loading return)会直接返回，phase2 永远不会发起请求
              _this.setData({ pageIndex: 1, loading: false })
              _this.loadData(false)
              return
            }
            // 空状态判断以已有列表为准（而非 pageIndex==1）：两段式 phase1 有数据、phase2 无数据时 pageIndex 也是 1，但列表非空，不应显示空状态
            if (list.length == 0) {
              _this.setData({
                loadText: '',
                dataNone: 'block',
                over: true,
                loading: false,
              })
              _this.triggerEvent('emptychange', { empty: true })
            } else {
              _this.setData({
                loadText: '以上为全部',
                over: true,
                loading: false,
              })
            }
            return
          }

          for (let i = 0; i < result.length; i++) {
            isShowCountdown = result[i].IsShowCountdown
            let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4, 80, 'jpg')
            if (result[i].iht) {
              imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4, 80, 'jpg')
            }

            let integral = result[i].IsVipPrice ? result[i].DiscountBonus : result[i].b
            let payMoney = result[i].IsVipPrice ? result[i].DiscountPayMoney : result[i].PayMoney
            let marketPrice = result[i].MarketPrice

            let startTime = new Date(result[i].ExchangeStartTime.replace(/-/g, '/')).getTime()
            let endTime = new Date(result[i].ExchangeEndTime.replace(/-/g, '/')).getTime()
            dateNow = new Date(result[i].CurrentTime.replace(/-/g, '/')).getTime()
            timeDiff = Date.now() - dateNow

            list.push({
              id: result[i].id,
              img: imgUrl,
              title: result[i].n,
              integralOrg: integral,
              integral: common.numSeparateFormat(integral),
              href: `${_this.data.giftWebDomain + getApp().globalData.mallId}/detail?gid=${result[i].id}`,
              stock: result[i].sc,
              payType: result[i].PayType,
              payMoneyOrg: payMoney,
              payMoney: common.numSeparateFormat(payMoney),
              IsVipPrice: result[i].IsVipPrice,
              marketPrice: marketPrice,
              IsAboutBegin: result[i].IsAboutBegin,
              LimitStockType: result[i].LimitStockType,
              LimitStockCount: result[i].LimitStockCount,
              isInStock: result[i].sc > 0 && (result[i].LimitStockType == 0 || result[i].LimitStockCount > 0),
              Labels: _this._formatLabels(result[i].Labels),
              startTime,
              endTime,
            })
          }

          const isLastPage = _this.data.noPaging || result.length < _this.data.pageSize

          // 两段式 phase1 到末页 → 追加结果后切换 phase2 自动加载
          if (isTwoPhase && _this._phase === 1 && result.length < _this.data.pageSize) {
            _this._phase = 2
            _this.setData({
              timeDiff,
              dateNow,
              isShowCountdown,
              items: list,
              pageIndex: 1,
              loading: false,
              dataNone: 'none',
            })
            if (first) {
              _this.triggerEvent('emptychange', { empty: false })
            }
            if (isShowCountdown) {
              _this._handleInterval()
            }
            _this.loadData(false)
            return
          }

          _this.setData({
            timeDiff,
            dateNow,
            isShowCountdown,
            items: list,
            pageIndex: _this.data.pageIndex + 1,
            loading: false,
            loadText: isLastPage ? '以上为全部' : '',
            over: isLastPage,
            dataNone: 'none',
          })

          if (first) {
            _this.triggerEvent('emptychange', { empty: false })
          }

          if (isShowCountdown) {
            _this._handleInterval()
          }
        },
        errorCallback: function (res) {
          _this.setData({
            loading: false,
            loadText: '',
          })
          wx.showToast({
            title: typeof (res.e) === 'undefined' ? '访问异常,请重试' : res.e,
            icon: 'none',
            duration: 2000,
          })
        },
      }, 1)
    },

    /**
     * 格式化Labels
     * 规则(与 activity-item 保持一致):
     *   命中特殊前缀(业主/办公/黑金/白金/金卡)的标签显示图标,不参与 3 色循环;
     *   其余普通标签按从左到右的顺序独立做 3 色循环(F7BF89 / F7D0A9 / FEE8D3)
     * @returns {Array<{text:string, icon:string, typeIndex:number}>}
     */
    _formatLabels: function (labels) {
      return extraCommon.formatLabels(labels)
    },

    /**
     * 处理定时器
     */
    _handleInterval: function () {
      if (this.data.items == null || this.data.items.length == 0) return
      if (this.data.intervalStarted) return
      this.setData({ intervalStarted: true })
      this._startInterval()
    },

    /**
     * 开启倒计时定时器
     */
    _startInterval: function () {
      var self = this
      var setTimeInterval = setInterval(function () {
        self._countDown()
      }, 1000)
      self.setData({ setTimeInterval: setTimeInterval })
    },

    /**
     * 清除定时器
     */
    _clearInterval: function () {
      this.setData({ intervalStarted: false })
      if (this.data.setTimeInterval) {
        clearInterval(this.data.setTimeInterval)
      }
    },

    /**
     * 倒计时计算
     */
    _countDown: function () {
      let items = this.data.items
      let dateNow = this.data.dateNow
      if (items.length == 0) return

      for (var i in items) {
        var gift = items[i]
        if (dateNow < gift.startTime) {
          var leftTime = parseInt((gift.startTime - dateNow) / 1000)
          var day = parseInt(leftTime / 3600 / 24)
          if (day == 0) {
            gift.time = this._formatTime(leftTime)
          }
          gift.day = day
        } else if (dateNow < gift.endTime) {
          var endTime = parseInt((gift.endTime - dateNow) / 1000)
          var endday = parseInt(endTime / 3600 / 24)
          if (endday == 0) {
            gift.time = this._formatTime(endTime)
          }
          gift.endday = endday
        }
        items[i] = gift
      }

      dateNow += 1000
      this.setData({
        items: items,
        dateNow: dateNow,
      })
    },

    /**
     * 格式化剩余时间为时分秒对象
     */
    _formatTime: function (leftTime) {
      let s = leftTime % 60
      let m = parseInt(leftTime / 60 % 60)
      let h = parseInt(leftTime / 3600 % 24)

      let ss = s < 10 ? (`0${s}`) : s
      let mm = m < 10 ? (`0${m}`) : m
      let hh = h < 10 ? (`0${h}`) : h

      return {
        hour: hh,
        minute: mm,
        second: ss,
      }
    },

    /**
     * 点击礼品项
     */
    onItemTap: function (e) {
      let index = e.currentTarget.dataset.index
      let item = this.data.items[index]
      if (!item) return

      // 触发父组件事件
      this.triggerEvent('itemtap', {
        item: item,
        index: index,
      })
    },
  },
})
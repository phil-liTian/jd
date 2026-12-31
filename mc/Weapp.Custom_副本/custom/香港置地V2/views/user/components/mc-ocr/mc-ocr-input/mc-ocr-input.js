const common = require('../../../../../utils/common.js')

Component({
  properties: {
    // 香港置地V2 主题米色样式：订单截图提交·录入消费信息弹框使用
    beigeTheme: {
      type: Boolean,
      value: false,
    },
    // 控制显示哪些字段：1=消费商户，2=消费时间，3=消费金额
    userInputFields: {
      type: Array,
      value: [],
    observer(val) {
        this.setData({
          showShop: val.includes(1),
          showTime: val.includes(2),
          showMoney: val.includes(3),
          showAny: val.length > 0,
        })
        if (val.includes(1)) {
          this.loadShops()
        }
      }
    }
  },

  data: {
    showAny: false,
    showShop: false,
    showTime: false,
    showMoney: false,
    // 表单值
    selectShopdata: { shopId: '', shopName: '' },
    amount: '',
    tradeTime: '',
    // 商户搜索
    showSearch: false,
    searchFocus: false,
    searchKey: '',
    shopsData: [],
    searchList: [],
  },

  methods: {
    loadShops() {
      const self = this
      common.invokeAPI(
        getApp().globalData.domain + 'api/photobonus/config/simpleShops',
        { mallId: getApp().globalData.mallId },
        {
          successCallback(res) {
            if (res.m == 1 && res.d && res.d.data) {
              self.setData({ shopsData: res.d.data })
            }
          }
        }
      )
    },

    showShopSearch() {
      this.setData({ showSearch: true, searchFocus: true, searchKey: '', searchList: [] })
    },

    hideShopSearch() {
      this.setData({ showSearch: false, searchFocus: false })
    },

    noop() {},

    onSearchInput(e) {
      const key = e.detail.value
      const lowerKey = key.toLowerCase()
      const list = key
        ? this.data.shopsData.filter(item => item.shopName.toLowerCase().indexOf(lowerKey) > -1)
        : []
      this.setData({ searchKey: key, searchList: list })
    },

    onSelectShop(e) {
      const item = e.currentTarget.dataset.item
      this.setData({
        selectShopdata: item,
        showSearch: false,
        searchFocus: false,
      })
    },

    onMoneyInput(e) {
      this.setData({ amount: e.detail.value })
    },

    onTimeChange(e) {
      this.setData({ tradeTime: e.detail.time })
    },

    /**
     * 对外方法：获取 simpleOtherInfo，校验不通过返回 null
     */
    getSimpleOtherInfo() {
      const { showShop, showMoney, showTime, selectShopdata, amount, tradeTime } = this.data

      if (showShop && (!selectShopdata.shopId || !selectShopdata.shopName)) {
        common.showToast('消费商户不能为空')
        return null
      }

      if (showMoney) {
        if (!amount) {
          common.showToast('消费金额不能为空')
          return null
        }
        const amountReg = /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/
        if (!amountReg.test(amount)) {
          common.showToast('请输入有效的消费金额')
          return null
        }
        if (Number(amount) <= 0) {
          common.showToast('消费金额必须大于0')
          return null
        }
      }

      if (showTime && !tradeTime) {
        common.showToast('消费时间不能为空')
        return null
      }

      return {
        amount: amount,
        shopId: selectShopdata.shopId,
        shopName: selectShopdata.shopName,
        tradeTime: tradeTime,
      }
    },
  },
})

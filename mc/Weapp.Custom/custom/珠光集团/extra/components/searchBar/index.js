import behavior from '../commonBehavior.js'
import common from '../../../utils/common'
Component({
  behaviors: [behavior],

  properties: {
    // 占位文案
    placeholder: {
      type: String,
      value: '输入店铺名称',
    },
    // 左侧搜索图标
    searchIcon: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/87ac5f8e-ed52-4ab1-a9c0-6b9379c5e7f4.png',
    },
    // 右侧扫码图标
    scanIcon: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/88af57f6-efaa-4951-8552-f435283d37cb.png',
    },
  },

  data: {
    searchValue: '',
  },

  methods: {
    // 输入内容
    onSearchInput (e) {
      this.setData({ searchValue: e.detail.value })
    },
    // 键盘确认搜索 - 跳转店铺列表页
    onSearchConfirm () {
      const keyword = this.data.searchValue.trim()
      const domain = getApp().globalData.domain
      const mallId = getApp().globalData.mallId
      const url = `${domain}a/home/${mallId}/shop/list?key=${encodeURIComponent(keyword)}`
      common.goRoutePage(url)
    },
    // 点击搜索栏 - 聚焦输入框
    onSearchTap () {
      this.triggerEvent('search')
    },
    // 点击扫码图标
    onScanTap () {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', 111)
      common.scanQRCode(function (res) {
        common.checkIntegral(res.result, common)
      })
      this.triggerEvent('scan')
    },

  },
})
/*
 * @Author: your name
 * @Date: 2022-02-08 15:02:41
 * @LastEditTime: 2022-02-25 14:56:12
 * @LastEditors: lqiao
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\billing-list\index.ts
 */
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const headBarHeight = getApp().globalData.statusBarHeight + 44
const scrollHeight = getApp().globalData.windowHeight
import { payOrderList } from '../../extra/apis/pay/index'
import { invoicing } from '../../extra/apis/invoicing/index'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/wyyzc/billingList',
        _signid: 0,
        _tit: '申请开票',
      },
      scrollHeight: scrollHeight,
      headBarHeight: headBarHeight,
      triggered: false,
      pageModel: {
        pageIndex: 1,
        pageSize: 8,
      },
      totalCount: 0,
      list: [],
      selOrder: null,
    },
    onLoad: function(option) {
      this.payOrderList()
    },
    onReady: function() {},
    radioChange(e) {
      const index = e.currentTarget.dataset.index
      const list = this.data.list
      this.setData({
        selOrder: list[index],
      })
    },
    // 触底加载
    loadMore() {
      if (!this.data.triggered && this.data.totalCount > this.data.list.length) {
        this.payOrderList(false)
      }
    },
    // 下拉刷新
    onRefresh() {
      if (this.data.triggered) return
      this.payOrderList()
    },
    async payOrderList(refresh = true) {
      if(refresh) {
        this.setData({
          selOrder: null,
        })
      }
      const data = {
        pageModel: {
          pageIndex: refresh ? 1 : this.data.pageModel.pageIndex + 1,
          pageSize: this.data.pageModel.pageSize,
        },
        status: 1,
      }
      const res = await payOrderList(data).finally(() => {
        this.setData({
          triggered: false,
        })
      })
      this.setData({
        totalCount: res.totalCount,
        list: refresh ? res.data : this.data.list.concat(res.data),
        'pageModel.pageIndex': data.pageModel.pageIndex,
      })
    },
    async invoicing() {
      if(!this.data.selOrder?.id) return
      const data = {
        MallID: getApp().globalData.mallId,
        orderIds: [this.data.selOrder.id],
        returnUrl: ``,
      }
      const res = await invoicing(data)
      const url = `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/apply?orderno=${res.invoiceOrderNo}`
      common.goRoutePage(url)
    }
  }),
)

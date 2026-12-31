import common from '../common'
import { getReserveOrderList } from '../../apis/park/index'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    
  },
  lifetimes: {
    attached() {
      this.getReserveOrderList()
    }
  },
  /**
   * 组件的初始数据
   */
  data: {
    tabs: [{
      title: '历史订单',
      value: 1,
    },
    {
      title: '未履约订单',
      value: 2,
    }],
    selTab: 1,
    list: [],
    pageInfo: {
      PageIndex: 1,
      PageSize: 8,
    },
    loadMore: true,
    triggered: false,
  },
  /**
   * 组件的方法列表
   */
  methods: {
    ...common.methods,
    changeTab(e) {
      console.log(e)
      this.setData({
        selTab: parseInt(e.currentTarget.dataset.seltab),
      })
      this.getReserveOrderList()
    },
    // 下拉刷新
    onRefresh() {
      if (this.data.triggered) return
      this.setData({
        list: [],
      })
      this.getReserveOrderList()
    },
    // 触底加载
    loadMore() {
      if (this.data.loadMore) {
        this.getReserveOrderList(false)
      }
    },
    async getReserveOrderList(refresh = true) {
      wx.showLoading({
        title: '内容加载',
        mask: true,
      })
      const data = {
        NeedPage: true,
        SearchType: this.data.selTab,
        pageInfo: {
          PageIndex: refresh ? 1 : this.data.pageInfo.PageIndex + 1, // 加载更多 PageIndex + 1
          PageSize: this.data.pageInfo.PageSize,
        },
      }
      const res:any = await getReserveOrderList(data).finally(() => {
        this.setData({
          triggered: false,
        })
        wx.hideLoading()
      })
      if (Array.isArray(res?.d)) {
        res.d.forEach(order => {
          order.link = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/njjywy/reservationDetail?id=${order.id}`
        })
        this.setData({
          list: refresh ? res.d : this.data.list.concat(res.d),
          'pageInfo.PageIndex': res.d.length ? data.pageInfo.PageIndex : data.pageInfo.PageIndex - 1,
        })
      }
      this.setData({
        loadMore: !res.last,
      })
    },
  },
})

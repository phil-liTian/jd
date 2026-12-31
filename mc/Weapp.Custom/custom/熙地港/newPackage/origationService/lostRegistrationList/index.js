const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
import { getLostArticleRegistrationRecordList, getServiceRegisterConfig } from '../../../extra/apis/lost/index'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      // 埋点信息
      _st_data: {
        _cp: 'wsk_custom/lostregistrationlist',
        _signid: 0,
        _tit: '招领登记列表',
      },
      scrollHeight: getApp().globalData.windowHeight,
      headBarHeight: getApp().globalData.statusBarHeight + 44,
      serviceInfo: {},
      triggered: false,
      Page: {
        PageIndex: 0,
        PageSize: 8,
      },
      totalCount: 0,
      list: [],
    },
    onLoad: function () {
      this.getLostArticleRegistrationRecordList()
      this.getServiceRegisterConfig()
    },
      gotoRoute (e) {
        // const { id } = e.currentTarget.dataset
        // const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/orderDetail?id=${id}&type=4`
        // common.goRoutePage(url)
    },
    onReady: function () {},
    // 触底加载
    loadMore () {
      if (!this.data.triggered && this.data.totalCount > this.data.list.length) {
        this.getLostArticleRegistrationRecordList(false)
      }
    },
    // 下拉刷新
    onRefresh () {
      if (this.data.triggered) return
      this.getLostArticleRegistrationRecordList()
    },
    async getLostArticleRegistrationRecordList (refresh=true) {
      this.setData({
        triggered: true,
      })
      const data = {
        ProjectType: 1,
        Page: {
          PageIndex: refresh ? 1 : this.data.Page.PageIndex + 1,
          PageSize: this.data.Page.PageSize,
        },
      }
      const res = await getLostArticleRegistrationRecordList(data).finally(() => {
        this.setData({
          triggered: false,
        })
      })
      const resInfo = res?.d || {}
      this.setData({
        totalCount: resInfo.totalCount || 0,
        list: refresh ? (resInfo.data || []) : this.data.list.concat(resInfo.data || []),
        'Page.PageIndex': data.Page.PageIndex,
      })
    },
    async getServiceRegisterConfig () {
      const resD = await getServiceRegisterConfig({ Type: 4 })
      const res = resD.d
      if (Array.isArray(res?.data?.Categories)) {
        res.data.Categories.forEach(categorie => {
          categorie.label = categorie.Name
          categorie.value = categorie.ID
        })
      }
      this.setData({
        serviceInfo: res?.data||{},
      })
    },
  })
)

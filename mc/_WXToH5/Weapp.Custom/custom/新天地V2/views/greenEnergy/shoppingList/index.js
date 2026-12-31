const master = require('../../../utils/app/master.js')
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getGreenConventionShopList, GetGreenConventionShopPageConfig } from '../../../extra/apis/greenEnergy/greenEnergy'
import { setUrl } from '../index/config'
import pageBehaviors from '../../../extra/behaviors/pageBehaviors'
Page(
  master.build({
    behaviors: [paginationBehaviors, pageBehaviors],
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      list: [],
      ...setUrl(),
    },
    onLoad() {
      this.init()
      this.getConfig()
    },
    async init() {
      this.data.pageIndex = 1
      return await this.getList(true)
    },
    async getListApi(params) {
      const res = await getGreenConventionShopList({
        ...params,
        ShopName: this.data.shopName,
      })
      return res?.d?.data?.data || []
    },
    searchValueInput(e) {
      this.data.shopName = e.detail.value
      this.search()
    },
    search() {
      this.data.pageIndex = 1
      this.getList(true)
    },
    getConfig() {
      GetGreenConventionShopPageConfig().then(res => {
        this.setData({
          bannerImage: res?.d?.data?.Recommend?.picture,
          bannerUrl: res?.d?.data?.Recommend?.url,
        })
      })
    },
  }),
)

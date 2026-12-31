const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
import { getDonationCertificateList, getGreenUserInfo } from '../../../extra/apis/greenEnergy/greenEnergy'
import pageBehaviors from '../../../extra/behaviors/pageBehaviors'
Page(
  master.build({
    behaviors: [pageBehaviors],
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      tabActiveIndex: 0,
      pageIndex: 1,
      pageSize: 10,
      list: [],
      showPopup: false,
    },
    onLoad() {
      this.init()
    },
    async init() {
      this.data.pageIndex = 1
      return await Promise.all([this.getList(true), this.getGreenUserInfo()])
    },
    async getGreenUserInfo() {
      return await getGreenUserInfo().then(res => {
        if (res.d) {
          this.setData({
            userInfo: res.d.data,
          })
        }
      })
    },
    changeTab(e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        tabActiveIndex: +index,
        pageIndex: 1,
        pageSize: 10,
        list: [],
      })
      this.getList(true)
    },
    async getList(clearList) {
      const { pageSize, pageIndex, list } = this.data
      return await getDonationCertificateList({
        Type: this.data.tabActiveIndex,// Type 绿心0 活动1
        pageSize,
        pageIndex,
      }).then(res => {
        if (!res.d.data) {
          return
        }
        const { totalCount, data } = res.d.data
        const currentList = clearList ? [] : list
        this.setData({
          list: currentList.concat(
            data?.map(n => ({
              ...n,
              CreateTimeFormat: common.dateFormat(n?.CreateTime || '', 'yyyy年MM月dd日'),
            })),
          ),
          totalCount,
        })
      })
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() {
      const { totalCount, list } = this.data
      if (totalCount > list.length) {
        this.data.pageIndex += 1
        this.getList()
      }
    },
    showCertificate(e) {
      const { item } = e.currentTarget.dataset
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', item)
      this.setData({
        showItem: item,
        showPopup: true,
      })
    },
    closePopupHandler() {
      this.setData({
        showPopup: false,
      })
    },
  }),
)

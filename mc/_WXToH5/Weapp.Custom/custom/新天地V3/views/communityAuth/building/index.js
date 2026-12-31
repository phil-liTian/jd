import { build } from '../../../utils/app/master.js'
import common from '../../../utils/common.js'
import { getBuildingList } from '../api'

// 后端已按字母分组返回（res.d.data.groups），这里仅做字段归一化，
// 容忍 PascalCase 兜底，确保 WXML 的 group.letter / item.name 都能取到值。
const normalizeGroup = (g) => ({
  letter: g.letter || g.Letter || '#',
  items: (g.items || g.Items || []).map((item) => ({
    name: item.name || item.Name || '',
  })),
})

Page(
  build({
    data: {
      navbarHeight: 0,
      buildingGroups: [],
      letters: [],
      activeLetter: '',
      selectedBuilding: '',
      scrollTop: 0,
      loading: true,
    },

    onLoad () {
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const navbarHeight = statusBarHeight + 44
      this.setData({ navbarHeight })
      this.fetchBuildingList()
    },

    async fetchBuildingList () {
      this.setData({ loading: true })
      try {
        const res = await getBuildingList()
        // CustomV3 接口业务数据在 res.d.data；后端已按字母分组返回 groups
        const data = (res && res.d && res.d.data) || {}
        const groups = (data.groups || []).map(normalizeGroup)
        const letters = groups.map((g) => g.letter)
        this.setData({
          buildingGroups: groups,
          letters,
          activeLetter: letters[0] || '',
          loading: false,
        })
      } catch (e) {
        this.setData({
          buildingGroups: [],
          letters: [],
          activeLetter: '',
          loading: false,
        })
      }
    },

    onBuildingTap (e) {
      const { name } = e.currentTarget.dataset
      // action 埋点：选择楼宇
      common.saAddEventArg({
        eventarg: 'efedb7',
        refid: '',
        reftit: name,
      })
      // 获取上一个页面实例，回传选中的楼宇
      const pages = getCurrentPages()
      const prevPage = pages[pages.length - 2]
      if (prevPage) {
        prevPage.setData({
          'formData.building': name,
        })
      }
      wx.navigateBack({
        delta: 1,
      })
    },

    onLetterTap (e) {
      const { letter } = e.currentTarget.dataset
      this.setData({ activeLetter: letter })
      // 滚动到对应分组（通过 scroll-into-view 实现）
    },
  })
)

import master from '../../../utils/app/master'
import styleBehavior from '../behavirs/style'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getEnergyRankList, getMyEnergyRank,getOfficeMember } from '../apis/index'
Page(master.build({
  behaviors: [styleBehavior, paginationBehaviors],
  data: {
    ...(function () {
      return {
        isOfficeMember: false,
        currentType: 1,
        typeList: [
          {
            label: '所有排行',
            value: 1,
          },
          {
            label: '荟聚办公楼排行',
            value: 2,
          },
          {
            label: '荟聚办公楼季度排行',
            value: 3,
          },
        ],
        rankIcons: ['https://i1.mallcoo.cn/sp_mall/7brc77e6-ed57-4e10-840b-3b0919517061.png', 'https://i1.mallcoo.cn/sp_mall/7dr87386-e648-4e47-a5f7-58aa63bccd2a.png', 'https://i1.mallcoo.cn/sp_mall/7dre7a5d-9a32-41ab-8890-4b8ec677cccd.png'],
      }
    }()),
  },
  onLoad () {
    this.getThemeConfig(1)
    this.getList()
    this.getMyEnergyRank()
    this.getConfig()
    this.getOfficeMember()
  },
  selectType ({ detail }) {
    this.setData({
      currentType: detail,
    })
    this.initList()
  },
  initList () { 
    this.data.list = []
    this.data.pageIndex = 1
    this.getList()
    this.getMyEnergyRank()
  },
  getOfficeMember () {
    getOfficeMember().then(res => {
      if(res.bizCode !== 1) {
        return
      }
      if (res.data) {
        this.setData({
          isOfficeMember: true,
        })
      }
    })
  },
  getMyEnergyRank () {
    getMyEnergyRank({
      officeMember: this.data.currentType !== 1,
      officeMemberQuarterly: this.data.currentType === 3,
    }).then(res => {
      if(res.bizCode !== 1) {
        return
      }
      this.setData({
        rankData: res.data,
      })
    })
  },
  async getListApi (params) {
    const res = await getEnergyRankList({
      ...params,
      officeMember: this.data.currentType !== 1,
      officeMemberQuarterly: this.data.currentType === 3,
    })
    if(res.bizCode !== 1){
      return 
    }
    return res.data.data
  },
}))

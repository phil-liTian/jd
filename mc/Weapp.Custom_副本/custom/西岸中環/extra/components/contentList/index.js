import paginationBehaviors from '../../behaviors/paginationBehaviors'
Component({
  behaviors: [paginationBehaviors],
  properties: {},
  data: {
    pageSize: 6,
  },
  ready () {
    this.initList()
  },
  methods: {
    initList () {
      this.data.pageIndex = 1
      this.getList()
    },
    initContentList () {
      this.data.pageIndex = 1
      this.getContentList()
    },
    async getListApi ({pageIndex:PageIndex, pageSize:PageSize}) {
      const apis = await require.async('../../../views/sns/apis/index')
      const res = await apis.getCommunityContentList({
        PageIndex,
        PageSize,
      }, {
        noShowLoading: true,
      })
      return res.d
    },
  },
})

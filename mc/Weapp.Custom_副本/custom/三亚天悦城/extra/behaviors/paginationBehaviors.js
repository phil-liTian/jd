export default Behavior({
  data: {
    pageIndex: 1,
    pageSize: 10,
    list: [],
  },
  methods: {
    onPullDownRefresh () {
      this.data.pageIndex = 1
      this.getList(true)
    },
    getListApi (params) {
      return new Promise(resolve => {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', params)
        resolve()
      })
    },
    async getList (clearList) {
      const { pageSize, pageIndex, list } = this.data
      const nextList = await this.getListApi({ pageSize, pageIndex }, clearList)
      const currentList = clearList ? [] : list
      this.setData({
        list: currentList.concat(nextList),
        isAll: nextList?.length < pageSize,
      })
      return this.data.list
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom () {
      const { isAll } = this.data
      if (!isAll) {
        this.data.pageIndex += 1
        this.getList(false)
      }
    },
  },
})

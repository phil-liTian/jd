export default Behavior({
  data: {
    pageIndex: 1,
    pageSize: 10,
    isAll: false,
    isLoading: false,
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
    getList (clearList) {
      this.setData({
        isLoading: true,
      })
      const {pageSize, pageIndex, list} = this.data
      this.getListApi({pageSize, pageIndex}, clearList).then(nextList => {
        const currentList = clearList ? [] : list
        this.setData({
          list: currentList.concat(nextList),
          isAll: nextList?.length < pageSize,
        })
        this.setData({
          isLoading: false,
        })
      }).catch(() => {
        this.setData({
          isLoading: false,
        })
      })
    },
    getListInit () {
      this.data.pageIndex = 1
      this.getList(true)
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom () {
      const {isAll} = this.data
      if (!isAll) {
        this.data.pageIndex += 1
        this.getList(false)
      }
    },
  },
})

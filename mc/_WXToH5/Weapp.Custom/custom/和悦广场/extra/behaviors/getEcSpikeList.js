import {getActivitySpikeGoodsList, getSpikeGoodsList} from '../apis/ecSpike'

export default Behavior({
  methods: {
    /* 秒杀列表 */
    getEcSpikeList (clearList, shopId) {
      if(clearList) {
        this.data.ecSpikeList = []
      }
      const { pageIndex, pageSize, subCategorySelected, subCategoryList,ecSpikeList } = this.data
      const id = subCategoryList?.[subCategorySelected]?.Id
      const api = subCategorySelected === '' || id === 'shop' ? getSpikeGoodsList: getActivitySpikeGoodsList
      api({
        SeckillID: subCategorySelected !== '' ? id : '',
        Page: pageIndex,
        Size: pageSize,
        Type: id === 'shop' ? 2: 1,
        ShopId: shopId,
      }).then(res => {
        const {Products, ...rest} = res.d || {}
        const addList = (Products || res.d)?.map(n => ({
          ...n,
          PhotoDefault: n.PhotoDefault.replace('//i1.mallcoo.cn', ''),
        }))
        this.setData({
          isLoadedAll: addList?.length < pageSize,
          ecSpikeDetail: rest,
          ecSpikeList: ecSpikeList.concat(addList),
          primaryCategorySelected: this.data.primaryCategorySelected,
        })
        this.setGetDataProcess(false)
        wx.stopPullDownRefresh()
      }).catch(() => {
        wx.stopPullDownRefresh()
        this.setGetDataProcess(false)
      })
    },
  },
})

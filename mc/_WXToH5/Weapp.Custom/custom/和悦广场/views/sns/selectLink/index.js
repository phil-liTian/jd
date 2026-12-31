const master = require('../../../utils/app/master.js')
import commonBehavior from '../../../extra/components/commonBehavior'
import common from '../../../utils/common'
import { getTuanListByKeyWord } from '../../../extra/apis/tuan'
import { getActivityList } from '../../../extra/apis/activity'
import { getGoodsBySearch } from '../../../extra/apis/shop'
import { getCommunityExternalLinks } from '../../../extra/apis/sns'
// 类型（0.第三方链接；1.电商；2.活动；3.优惠；4.团购）
const tabList = [
  {
    label: '活动',
    key: 'activity',
    id: 2,
  },
  {
    label: '优惠',
    key: 'discount',
    id: 3,
  },
  {
    label: '团购',
    key: 'group',
    id: 4,
  },
  {
    label: '商品',
    key: 'goods',
    id: 1,
  },
  {
    label: '其他',
    key: 'other',
    id: 0,
  },
]
Page(
  master.build({
    behaviors: [commonBehavior],
    data: {
      typeName: ['其他', '商品', '活动', '优惠', '团购'],
      tabIndex: 0,
      tabList,
      showPanel: false,
      pageIndex: 1,
      pageSize: 10,
      list: [],
      selectedList: [],
      key: '',
    },
    onLoad() {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', JSON.parse(this.options.list || '[]'))
      this.setData({
        selectedList: JSON.parse(this.options.list || '[]'),
      })
      this.getList()
    },
    keyChange(e) {
      this.setData({
        key: e.detail.value,
      })
    },
    changeTab(e) {
      const { detail: index } = e
      this.setData({
        tabIndex: index,
      })
      this.searchHandler()
    },
    searchHandler() {
      this.data.pageIndex = 1
      this.getList(true)
    },
    getList(clearList) {
      const { tabIndex, tabList } = this.data
      const type = tabList[tabIndex]?.key
      if (type === 'activity') {
        this.getActivityList(clearList, 1)
      }
      if (type === 'discount') {
        this.getActivityList(clearList, 2)
      }
      if (type === 'group') {
        this.getTuanListByKeyWord(clearList)
      }
      if (type === 'goods') {
        this.getGoodsBySearch(clearList)
      }
      if (type === 'other') {
        this.getCommunityExternalLinks(clearList)
      }
    },
    /* 第三方链接 */
    getCommunityExternalLinks(clearList) {
      const { pageIndex, pageSize, key: Title } = this.data
      getCommunityExternalLinks({
        pageIndex,
        pageSize,
        Title,
        CircleId: this.options.id,
      }).then(res => {
        if (res.d.bizCode) {
          const { list } = this.data
          const resultList = clearList ? [] : list
          const pusList = this.setList(res.d.data)
          this.setData({
            isLoadedAll: pusList?.length < pageSize,
            list: resultList.concat(pusList),
          })
        }
      })
    },
    /* 获取商品 */
    getGoodsBySearch(clearList) {
      const { pageIndex: pi, pageSize: ps, key: pNameLike } = this.data
      getGoodsBySearch({
        pNameLike,
        pi,
        ps,
        _sid: this.options.shopId,
      }).then(res => {
        if (res.d) {
          const { list } = this.data
          const resultList = clearList ? [] : list
          const pusList = this.setList(
            res?.d?.ProducList?.map(n => ({
              ...n,
              Photo: n.PhotoDefault?.replace(/\/\/i1(-t)?.mallcoo.cn\/(mc|sp_mall)/, '$2'),
            })),
          )
          this.setData({
            isLoadedAll: pusList?.length < ps,
            list: resultList.concat(pusList),
          })
        }
      })
    },
    /* 获取团购 */
    getTuanListByKeyWord(clearList) {
      const { pageIndex, pageSize, key: KeyWord } = this.data
      getTuanListByKeyWord({
        KeyWord,
        ShowLimit: false,
        pageIndex,
        pageSize,
      }).then(res => {
        if (res.d) {
          const { list } = this.data
          const resultList = clearList ? [] : list
          const pusList = this.setList(res.d?.TuanList || [])
          this.setData({
            isLoadedAll: pusList?.length < pageSize,
            list: resultList.concat(pusList),
          })
        }
      })
    },
    /* 获取活动列表 */
    getActivityList(clearList, Type) {
      const { pageIndex, pageSize, key: KeyWord } = this.data
      getActivityList({
        CategoryID: -2,
        KeyWord,
        Type,
        dataType: 0,
        OrderField: 1,
        pageIndex,
        pageSize,
      }).then(res => {
        if (res.d) {
          const { list } = this.data
          const resultList = clearList ? [] : list
          const pusList = this.setList(res.d?.PromotionModelList || [])
          this.setData({
            isLoadedAll: pusList?.length < pageSize,
            list: resultList.concat(pusList),
          })
        }
      })
    },
    /* 设置list选中状态 */
    setList(list = []) {
      const { selectedList } = this.data
      return list?.map(n => {
        const isFund = selectedList?.find(m => (+m.id || +m.Id) === (+n.Id || +n.ID))
        if (isFund) {
          n.selected = true
          n = {
            ...n,
            ...isFund,
          }
        }
        return n
      })
    },
    selectItem(e) {
      const { item, index } = e.currentTarget.dataset
      const { tabIndex, selectedList } = this.data
      if (item.selected) {
        const findIndex = selectedList.findIndex(n => (n.ID || n.Id) === (item.id || item.Id))
        selectedList.splice(findIndex, 1)
        common.showToast('删除成功')
      } else {
        const typeItem = tabList[tabIndex]
        selectedList.push({
          ...item,
          id: item.Id || item.ID,
          typeName: typeItem.label,
          typeId: typeItem.id,
          selected: true,
        })
        common.showToast('选择成功')
      }
      this.setData({
        [`list[${index}].selected`]: !item.selected,
        selectedList: selectedList,
      })
    },
    removeSelected(e) {
      const { selectedList, list } = this.data
      const { index, item } = e.currentTarget.dataset
      selectedList.splice(index, 1)
      common.showToast('删除成功')
      const fundIndex = list.findIndex(n => (n.Id || n.ID) === (item.Id || item.id))
      if (fundIndex !== -1) {
        this.setData({
          [`list[${fundIndex}].selected`]: !item.selected,
        })
      }
      this.setData({
        selectedList,
      })
    },
    closePanel() {
      this.setData({ showPanel: false })
    },
    showPanel() {
      this.setData({ showPanel: true })
    },
    /* 确定按钮 */
    sureHandler() {
      const { selectedList } = this.data
      const pageList = getCurrentPages()
      const lastPage = pageList[pageList.length - 2]
      lastPage.setData({
        linkList: selectedList?.map(n => ({
          Type: n.typeId,
          Id: n.id || n.Id || n.ID,
          Name: n.Name || n.Title,
          id: n.id || n.Id || n.ID,
          Photo: n.Photo || n.BImage || n.PhotoDefault || n.Thumbnail,
        })),
      })
      wx.navigateBack()
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    getMore: function() {
      if (!this.data.isLoadedAll) {
        this.data.pageIndex += 1
        this.getList()
      }
    },
  }),
)

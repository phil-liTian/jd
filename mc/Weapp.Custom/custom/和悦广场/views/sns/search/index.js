import { dealWidthImage } from '../../../extra/extraUtils/extraUtils'
import common from '../../../utils/common'
const master = require('../../../utils/app/master.js')
import commonBehavior from '../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getAllArticle, getAllCircle, shareArticle } from '../../../extra/apis/sns'
import { setUrl } from '../components/config'
Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    data: {
      ...setUrl(),
      noSearch: true,
      searchValue: '',
      searchHistoryList: [],
      currentType: 2,
      tabList: [
        { label: '帖子', type: 3 },
        { label: '塘', type: 4 },
      ],
      tabIndex: 0,
      tabList2: [
        { label: '最新', type: 3 },
        { label: '最热', type: 4 },
      ],
      tabIndex2: 0,
    },
    updateList(data) {
      const index = this.data.list.findIndex(n => n.Id === data.Id)

      if (index === -1) {
        return
      }
      this.setData({
        [`list[${index}].hasCollection`]: data.hasCollection,
        [`list[${index}].hasLike`]: data.hasLike,
        [`list[${index}].LikeCount`]: data.LikeCount,
        [`list[${index}].CollectionCount`]: data.CollectionCount,
        [`list[${index}].CommentCount`]: data.CommentCount,
      })
    },
    onLoad() {
      const searchHistoryList = wx.getStorageSync('snsSearchHistoryList') || []
      this.setData({
        searchHistoryList,
      })
      const { type } = this.options
      if (type === 'circle') {
        this.setData({
          tabIndex: 1,
          noSearch: false,
        })
        this.data.pageIndex = 1
        this.getList(true)
      }
      if (type === 'article') {
        this.setData({
          tabIndex: 0,
          noSearch: false,
          searchValue: this.options.key || '',
        })
        this.data.pageIndex = 1
        this.getList(true)
      }
    },
    changeTab(e) {
      this.setData({
        tabIndex: e.detail,
      })
      this.data.pageIndex = 1
      this.data.currentType = 2
      this.getList(true)
    },
    changeTab2(e) {
      this.setData({
        tabIndex2: e.detail,
      })
      this.data.pageIndex = 1
      this.getList(true)
    },
    async getList(clearList) {
      const { pageSize, pageIndex, list, tabIndex } = this.data
      this.getListApi({ pageSize, pageIndex }, clearList).then(nextList => {
        const currentList = clearList ? [] : list
        if (tabIndex === 0) {
          this.setData({
            list: currentList.concat(nextList),
            isAll: nextList?.length < pageSize,
          })
        } else {
          nextList?.forEach(n => {
            /* 店铺2->店铺分糖3->玩家塘1 */
            const listIndex = n.Type === 3 ? 0 : n.Type === 2 ? 1 : 2
            if (currentList[listIndex]?.children) {
              currentList[listIndex].children.push(n)
            } else {
              currentList[listIndex] = {
                typeName: n.Type === 3 ? '店铺塘' : n.Type === 2 ? '店铺分塘' : '玩家塘',
                children: [n],
              }
            }
          })
          this.setData({
            list: currentList,
            isAll: nextList?.length < pageSize,
          })
        }
      })
    },
    async getListApi(params) {
      let { tabIndex, searchValue, tabIndex2, tabList2, currentType } = this.data
      const api = tabIndex === 0 ? getAllArticle : getAllCircle
      const data = {
        ...params,
      }
      if (tabIndex === 0) {
        data.Title = searchValue
        data.SortType = tabList2[tabIndex2]?.type
      } else {
        data.Type = currentType
        data.Name = searchValue
      }
      const res = await api(data)
      let list = res?.d?.data?.data || []
      list = await this.deepGetList(list, currentType, params, searchValue, tabIndex)

      return list
    },
    async deepGetList(list, currentType, params, searchValue, tabIndex) {
      if (tabIndex === 1 && list.length < params.pageSize && currentType !== 1) {
        currentType = currentType === 2 ? 3 : 1
        const res2 = await getAllCircle({
          ...params,
          pageIndex: 1,
          Name: searchValue,
          Type: currentType,
        })
        this.data.pageIndex = 1
        this.data.currentType = currentType
        list = list.concat(res2?.d?.data?.data || [])
        list = await this.deepGetList(list, currentType, params, searchValue, tabIndex)
      }
      return list
    },
    getMore() {
      const { isAll } = this.data
      if (!isAll) {
        this.data.pageIndex += 1
        this.getList(false)
      }
    },
    searchHandler() {
      const searchHistoryList = wx.getStorageSync('snsSearchHistoryList') || []
      const { searchValue } = this.data
      wx.setStorage({
        key: 'snsSearchHistoryList',
        data: [...new Set([...searchHistoryList, searchValue]?.filter(n => n))],
      })
      this.setData({
        noSearch: false,
      })
      this.data.pageIndex = 1
      this.data.currentType = 2
      this.getList(true)
    },
    setSearchValue(e) {
      const { value } = e.currentTarget.dataset
      this.setData({ searchValue: value, noSearch: false })
      this.data.pageIndex = 1
      this.getList(true)
    },
    inputHandler(e) {
      this.setData({
        searchValue: e.detail.value,
      })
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

    addShareCount(id) {
      const { list } = this.data
      const fundIndex = list.findIndex(n => n.Id === id)
      if (fundIndex !== -1) {
        this.setData({
          [`list[${fundIndex}].ShareCount`]: list[fundIndex]?.ShareCount + 1,
        })
      }
    },
    onShareAppMessage: function() {
      const { shareObjItem } = this.data
      if (shareObjItem?.Id) {
        shareArticle({ ArticleId: shareObjItem?.Id })
        this.addShareCount(shareObjItem?.Id)
      }
      return {
        title: shareObjItem?.Title,
        imageUrl: shareObjItem?.Pictures?.[0] ? dealWidthImage(shareObjItem?.Pictures[0]) : '',
        path: shareObjItem.path ? common.getShareUrl(shareObjItem.path) : common.getShareUrl(this.domain + 'a/home/' + getApp().globalData.mallId),
      }
    },
  }),
)

const master = require('../../../utils/app/master.js')
import common from '../../../utils/common'
import commonBehavior from '../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getCreatedCircle, getJoinCircle, getCircleRecommend } from '../../../extra/apis/sns'
Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    data: {
      tabIndex: 0,
      tabIndex2: 0,
      tabList: [{ label: '我加入的塘' }, { label: '我创建的塘' }],
      tabList2: [
        { label: '红塘榜', list: [] },
        { label: '白塘榜', list: [] },
      ],
      userCircleList: [],
      pageSize: 999,
      pagination2: {
        pageSize: 10,
        pageIndex: 1,
      },
    },
    autologinCallback () {
      this.setData({
        isLogin: common.isLogin(),
      })
    },
    onLoad () {
      const { domain, mallId } = getApp().globalData
      this.setData({
        circleDetailUrl: `${domain}a/custom/${mallId}/sns/circleDetail?id=`,
        circleListUrl: `${domain}a/custom/${mallId}/sns/circleList`,
        createCircleUrl: `${domain}a/custom/${mallId}/sns/createCircle`,
        allCircleListUrl: `${domain}a/custom/${mallId}/sns/allCircleListUrl`,
        creatCircleUrl: `${domain}a/custom/${mallId}/sns/createCircle?id=`,
        searchUrl: `${domain}a/custom/${mallId}/sns/search?type=circle`,
      })

      // this.changeTab2({ detail: 0 })
      this.getCircleRecommend()
    },
    getCircleRecommend () {
      getCircleRecommend().then(res => {
        if (!res.d.bizCode) {
          return
        }
        const { data } = res.d
        const { tabList2 } = this.data
        this.setData({
          allData: data,
          'tabList2[0].label': data.RedCircleListTitle || tabList2[0]?.label,
          'tabList2[1].label': data.WhiteCircleListTitle || tabList2[1]?.label,
        })
      })
    },
    // async getListApi() {
    //   const res = await getMallRecommendCircle({})
    //   return (
    //     res?.d?.data?.map(n => ({
    //       ...n,
    //       Background: /sp_mall/.test(n.Background) ? n.Background : `sp_mall/${n.Background}`,
    //     })) || []
    //   )
    // },
    /* 用户塘 */
    getUserCircleList (clearList) {
      const {
        tabIndex,
        userCircleList,
        creatCircleUrl,
        circleDetailUrl,
        pagination2: { pageIndex, pageSize },
      } = this.data
      const api = tabIndex === 1 ? getCreatedCircle : getJoinCircle
      api({ pageSize, pageIndex }).then(res => {
        if (res?.d?.data) {
          const currentList = clearList ? [] : userCircleList
          const addList = res.d.data?.map(n => ({
            ...n,
            url: n.AuditStatus !== 1 ? `${creatCircleUrl}${n.Id}&status=${n.AuditStatus}`: `${circleDetailUrl}${n.Id}`,
            Background: /sp_mall/.test(n.Background) ? n.Background : `sp_mall/${n.Background}`,
          }))
          this.setData({
            isUserCircleAllLoaded: addList.length < pageSize,
            userCircleList: currentList.concat(addList),
          })
        }
      })
    },
    getMoreUserCircleList () {
      if (!this.data.isUserCircleAllLoaded) {
        this.data.pagination2.pageIndex += 1
        this.getUserCircleList()
      }
    },
    changeTab (e) {
      this.setData({
        tabIndex: e.detail,
      })
      this.data.pagination2.pageIndex = 1
      this.getUserCircleList(true)
    },
    changeTab2 (e) {
      const { detail: index } = e
      this.setData({
        tabIndex2: index,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {
      this.data.pagination2.pageIndex = 1
      this.data.pageIndex = 1
      this.getUserCircleList(true)
      // this.getList(true)
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {},
    gotoLogin () {
      let url = this.pageUrl
      common.goAuthPage(url)
    },
  })
)

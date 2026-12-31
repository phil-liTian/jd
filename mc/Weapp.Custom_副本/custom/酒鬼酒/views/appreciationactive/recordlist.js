// views/activity/jonin.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 120,
      pageIndex: 1,
      pageSize: 10,
      isloading: false,
      list: null,
      confimrObj: {
        show: false,
        isShowTitle: false,
        content: '确认删除这条记录么？',
      },
      deletId: '',// 删除记录id
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad () {
      this.getList()
    },

    // 获取申请列表
    getList () {
      let pageIndex = this.data.pageIndex
      let pageSize = this.data.pageSize
      this.setData({
        isLoading: true,
      })
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var postData = {
        MallID: getApp().globalData.mallId,
        PageIndex: pageIndex,
        PageSzie: pageSize,
      }
      var url = `${api.ApiRootUrl_Shopping}WineTasteActivity/GetList`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          wx.hideLoading()
          if (!common.isNullOrEmpty(res.d)) {
            let list = this.data.list || []
            let result = res.d
            pageIndex += 1
            list.push(...result)
            this.setData({
              list,
              pageIndex: pageIndex,
              isLoading: false,
            })
          } else {
            if (this.data.pageIndex === 1) {
              this.setData({
                list: [],
                isLoading: true,
              })
            }
          }
        },
        errorCallback: err => {
          wx.hideLoading()
          common.showToast(err?.e || '请求失败')
        },
      })
    },

    // 删除申请记录
    deleRecord (num, callback) {
      var postData = {
        MallID: getApp().globalData.mallId,
        ActID: num,
      }
      var url = `${api.ApiRootUrl_Shopping}WineTasteActivity/DeleteAct`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1) {
            common.showToast('删除成功')
          }
          callback && callback()
        },
        errorCallback: err => {
          common.showToast(err?.e || '请求失败')
          callback && callback()
        },
      })
    },

    // 显示是否删除弹框
    deleteclick (e) {
      let id = e.currentTarget.dataset.actid
      this.setData({
        ['confimrObj.show']: true,
        deletId: id,
      })
    },

    // 确认删除
    showConModal () {
      this.deleRecord(this.data.deletId, () => {
        this.handleRefresh()
      })

    },

    // 关闭删除弹框
    hideRefuseConModal () {
      this.setData({
        ['confimrObj.show']: false,
      })
    },

    // 编辑跳转申请页
    editclick (e) {
      let id = e.currentTarget.dataset.actid
      let url = `${this.domain}a/custom/${getApp().globalData.mallId}/appreciationactive/join?ActID=${id}`
      common.goRoutePage(url)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady () {

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {

    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide () {

    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload () {

    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {
      this.handleRefresh()
      setTimeout(function () {
        // 不加这个方法真机下拉会一直处于刷新状态，无法复位
        wx.stopPullDownRefresh()
      }, 1000)
    },

    handleRefresh () {
      this.setData({
        pageIndex: 1,
        list: null,
        isloading: false,
      })
      this.getList()
    },

    handleLoadMore () {
      if (this.data.isLoading) return
      this.getList()
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom () {
      this.handleLoadMore()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage () {

    },
  }))
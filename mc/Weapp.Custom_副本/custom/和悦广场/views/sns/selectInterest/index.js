const master = require('../../../utils/app/master.js')
import commonBehavior from '../../../extra/components/commonBehavior'
import common from '../../../utils/common'
import { getCommunityTags, selectTag, getRecommendCircle, joinCircle } from '../../../extra/apis/sns'
Page(
  master.build({
    behaviors: [commonBehavior],
    data: {
      step: 1,
      showConfirm: false,
      list1: [],
      list2: [],
      pagination1: {
        pageSize: 20,
        pageIndex: 1,
      },
      modal: {
        title: '是否取消订阅', // 是否跳过订阅
        cancelText: '是',
        confirmText: '继续选择', // 继续查看
      },
    },
    async onLoad() {
      const { mallId, domain } = getApp().globalData
      this.setData({
        successBackUrl: this.options.successBackUrl || `${domain}a/home/${mallId}`,
      })
      await this.getCommunityTags()
      this.getRecommendCircle()
    },
    getRecommendCircle() {
      getRecommendCircle().then(res => {
        if (res?.d?.data) {
          this.setData({
            list2: res.d.data || [],
          })
        }
      })
    },
    /* 选择塘 */
    selectCircle() {},
    /* 获取兴趣列表 */
    getCommunityTags() {
      const {
        pagination1: { pageSize, pageIndex },
        list1,
      } = this.data
      getCommunityTags({
        pageIndex,
        pageSize,
      }).then(res => {
        if (res?.d?.data) {
          this.setData({
            list1: list1.concat(res.d.data),
          })
        }
      })
    },
    /* 选择某个兴趣 */
    selectInterest(e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        [`list1[${index}].selected`]: !this.data.list1[index].selected,
      })
    },
    /* 提交星期 */
    submitInterest() {
      const { list1 } = this.data
      const selectedList = list1.filter(n => n.selected)
      if (!selectedList?.length) {
        common.showToast('请选择兴趣')
        return
      }
      selectTag({ TagIds: selectedList?.map(n => n.Id) }).then(res => {
        if (res.d?.bizCode) {
          this.setData({
            step: 2,
          })
        }
      })
    },
    /* 订阅 */
    readItem(e) {
      const { type, index } = e.currentTarget.dataset
      this.data.readItem = { type, index }
      const item = this.data.list2[index]
      if (item.selected) {
        this.setData({
          showConfirm: true,
          confirmType: 'read',
          modal: {
            title: '是否取消订阅',
            cancelText: '是',
            confirmText: '继续查看',
          },
        })
        return
      }
      this.joinCircleHandler()
    },
    joinCircleHandler() {
      const { type, index } = this.data.readItem
      const item = this.data.list2[index]
      joinCircle({ Type: type, CircleId: item.Id }).then(res => {
        if (res.d?.bizCode) {
          wx.hideLoading()
          setTimeout(() => {
            common.showToast(+type === 1 ? '订阅成功' : '取消成功')
          }, 200)
          this.setData({
            [`list2[${index}].selected`]: !item.selected,
          })
        }
      })
    },

    /* 跳过 */
    jumpStep() {
      const { step } = this.data
      if (step === 1) {
        this.setData({
          step: 2,
        })
      } else {
        this.setData({
          showConfirm: true,
          confirmType: 'jump',
          modal: {
            title: '是否跳过订阅',
            cancelText: '是',
            confirmText: '继续选择',
          },
        })
      }
    },
    confirmHandler() {
      this.setData({
        showConfirm: false,
      })
    },
    cancelHandler() {
      const { step, successBackUrl: url, confirmType } = this.data

      if (confirmType === 'read') {
        this.joinCircleHandler()
        return
      }

      if (step === 1) {
        this.setData({
          step: 2,
        })
      } else {
        this.gotoPage({
          currentTarget: {
            dataset: {
              url,
              type: 'reLaunch',
            },
          },
        })
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
    /*  初始化 */
    getList() {},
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
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)

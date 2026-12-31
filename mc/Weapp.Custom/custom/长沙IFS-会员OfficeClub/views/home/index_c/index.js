const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import { getRegistorStatus, getPageData, getFocusPhotoApi } from '../../../extra/apis/home/index'

Page(
  master.build({
    data: {
      remainingDays: 0,
      updateStatus: '',
      autoplay: false,
      isShowAddClubModal: false,
      isLogin: common.isLogin(),
      // 埋点信息
      _st_data: {
        _cp: 'wsk_custom/views/home/index_c',
        _signid: 0,
        _tit: '',
      },
      swiperData: [],
      toolsList: [],
      pageJson: [],
      loaded: false,
    },
    onLoad () {
      getPageData({
        PageType: 1,
        Platform: 11,
        AppId: getApp().globalData.appId,
      }).then(res => {
        if (res.d && res.m) {
          const pageJson = JSON.parse(res.d || {}).ExItemList
          // MenuItemList
          this.setData({
            pageJson,
            loaded: true,
            toolsList: this.getComponentJson(pageJson, 2, 'MenuItemList'),
          })
        }
      })

      getFocusPhotoApi({
        Code: 'IFS_OfficeClub_PhoneList',
      }).then(res => {
        if (res.d && res.m) {
          this.setData({
            swiperData: res.d.map(n => {
              n.Photo = common.formatImgUrl(n.Photo, null, null, null, null, '_raw')
              return n
            }),
          })
        }
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onHide () {
      this.setData({
        autoplay: false,
      })
    },
    onShow: function () {
      const { domain, mallId } = getApp().globalData
      this.setData({
        autoplay: true,
        pageUrl: `${domain}a/home/${mallId}`,
      })
      if (common.isLogin()) {
        getRegistorStatus({})
          .then(res => {
            // updateStatus 更新状态 0 未更新 1已经更新 2已更新审核通过 3已更新审核未通过
            const isShow = wx.getStorageSync('RegisterWellComeStatus')
            if (res.d) {
              const { status, updateStatus, remaining: remainingDays } = res.d
              this.setData({
                remainingDays,
                updateStatus: status === -1 ? '' : updateStatus,
                isShowModal: updateStatus === 3 || (status !== 0 && (!isShow || (isShow && status !== 1))),
                showModalType: status === -1 ? 2 : 1,
              })
              if (status !== 1) {
                wx.setStorageSync('RegisterWellComeStatus', false)
              }
            }
          })
          .catch(res => {
            wx.setStorageSync('RegisterWellComeStatus', false)
            if (!res.d) {
              this.setData({
                isShowAddClubModal: true,
              })
            }
          })
      }
    },
    addOfficeClub () {
      const { mallId, domain } = getApp().globalData
      common.goRoutePage(`${domain}a/custom/${mallId}/ifs-officeClub/user/info_c`)
      // wx.navigateTo({
      //   url: '/views/user/info_c/index',
      // })
    },
    iKnowHandler () {
      wx.setStorageSync('RegisterWellComeStatus', true)
      this.closeModalHandler()
    },
    closeModalHandler () {
      this.setData({
        isShowAddClubModal: false,
        isShowModal: false,
      })
    },
    dealWidthImage (src) {
      if (src?.indexOf('http') < 0) {
        return (
          getApp().globalData.domain_dynamicImagePath +
          src
            .replace(/\//g, '')
            .replace(/sp_mall/g, 'sp_mall/')
            .replace(/mc/g, 'mc/')
        )
      }
      return src
    },
    getComponentJson (pageJson, template, listName) {
      let i = 0
      while (i < pageJson.length) {
        var item = pageJson[i]
        if (item.PageAsse === template) {
          return item[listName]?.map(n => {
            n.Photo = this.dealWidthImage(n.Photo)
            return n
          })
        }
        i++
      }
      return []
    },
    /**
     * 生命周期函数--监听页面隐藏
     */

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {},
  })
)

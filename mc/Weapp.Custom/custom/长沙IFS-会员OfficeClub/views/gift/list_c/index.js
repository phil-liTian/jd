const master = require('../../../utils/app/master.js')
const { getCouponList, receiveCoupon } = require('../../../extra/apis/coupon/index')
Page(
  master.build({
    data: {
      toastMessage: {
        icon: 'iconsuc',
        message: '已领取，请前往券包使用～',
        isShow: false,
      },
      couponCount: 0,
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/views/gift/list_c',
        _signid: 0,
        _tit: '精美礼券',
      },
      couponList: [],
    },
    getCoupon(e) {
      const { item, index } = e.currentTarget.dataset
      this.setData({
        loading: true,
      })
      receiveCoupon({
        CouponId: item.couponId,
      })
        .then(res => {
          setTimeout(() => {
            this.setData({
              loading: false,
            })
           }, 1000)
          if (res.d && res.m) {
            this.setData(
              {
                couponCount: this.data.couponCount + 1,
                [`couponList[${index}].status`]: 1,
                toastMessage: {
                  ...this.data.toastMessage,
                  isShow: true,
                },
              },
              () => {
                setTimeout(() => {
                  this.setData({
                    toastMessage: {
                      ...this.data.toastMessage,
                      isShow: false,
                    },
                  })
                }, 2000)
              },
            )
          }
        })
        .catch(() => {
         setTimeout(() => {
          this.setData({
            loading: false,
          })
         }, 1000)
        })
    },
    dealWidthImage(src = '') {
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
    getCouponList() {
      getCouponList().then(res => {
        if (res.d && res.m) {
          let count = 0
          const d = res.d
          const list = d?.map(n => {
            count += Number(n.status === 1)
            const mall = n.joinShopList && n.joinShopList[0]
            const mallList = n.joinShopList?.reduce((list, v) => {
              const fundItem = list.find(c => c.id === v.id)
              if (!fundItem) {
                list.push(v)
              }
              return list
            }, [])
            return {
              ...n,
              desc: n.subtitle,
              icon: this.dealWidthImage(mallList.length > 1 || mallList.length === 0 ? n.mallLogo : mall?.logo),
              title: n.name,
              content: n?.exchangeInfo || '',
              tips: n.useDesc,
              html: n.useDesc,
            }
          })
          this.setData({
            couponCount: count,
            couponList: list,
          })
        }
      })
    },
    onLoad: function() {
      this.getCouponList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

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
    onPullDownRefresh: function() {},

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

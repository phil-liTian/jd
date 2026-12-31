const master = require('../../../utils/app/master.js')
const userApis = require('../../../extra/apis/user')
const common = require('../../../utils/common.js')
Page(
  master.build({
    data: {
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/views/user/upgradeCard',
        _signid: 0,
        _tit: '升级会员卡',
      },
      list: [],
      selectedCard: '',
      levelInfo: null,
      ruleId: '',
    },
    selectCardHandle(e) {
      this.setData({
        selectedCard: e?.currentTarget?.dataset?.index,
      })
    },
    onLoad: function() {
      userApis
        .getUpGradeCardList({
          mobile: common.getCookie('_mobile'),
        })
        .then(res => {
          if (res.d) {
            this.setData({
              list:
                res.d?.levelInfo?.discountList.map(n => {
                  n.photo = common.formatImgUrl(n?.photo, null, null, null, null, '_raw')
                  n.cardName = n?.vipclsName.split(' ')[0]
                  n.cardSubName = n?.vipclsName.split(' ')[1]
                  return n
                }) || [],
            })
            this.data.levelInfo = res.d?.levelInfo
            this.data.ruleId = res.d?.ruleId
          }
        })
    },
    /**
     * @describe:
     * @user: holmes
     * @date: 2021/9/17
     * @params:
     * @return
     */
    modifyGradeHandler() {
      if (!this.data.selectedCard) {
        common.showToast('请选择升级卡片')
        return
      }
      const { ruleId, selectedCard } = this.data
      userApis
        .modifyGrade({
          mobile: common.getCookie('_mobile'),
          afterlevelId: selectedCard,
          ruleId,
        })
        .then(res => {
          if (res.d && res.m === 1) {
            common.showToast('升级成功')
            wx.navigateBack()
          }
        })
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

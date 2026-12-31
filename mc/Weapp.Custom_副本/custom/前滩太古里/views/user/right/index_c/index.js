const master = require('../../../../utils/app/master.js')
const { getCustomMemberRights, getMemberCardConfig, getUserAndMallCard } = require('../../../../extra/apis/user/index')
const { getMallExtentionConfig } = require('../../../../extra/apis/common')
Page(
  master.build({
    data: {
      detailUrl: '',
      cardList: [],
      showRightList: [],
      // 会员章程列表
      memberArticlesLink: '',
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/qttgl/user/memberRights',
        _signid: 0,
        _tit: '会员权益',
      },
    },
    async init() {
      /* 用户信息、分类列表、卡列表 */
      const { getUserAndMallCard, getMemberCardConfig, getRightsCate, getArticleList } = this
      await Promise.all([getUserAndMallCard(), getMemberCardConfig(), getRightsCate()]).then(res => {
        /* res1用户信息 res2卡列表 res3权益分类 */
        const [res1, res2, res3] = res
        const { CardLevel } = res1?.d || {}
        const cardList = res2?.d || []
        const ConfigValue = res3?.d?.ConfigValue
        const cateList = JSON.parse(ConfigValue)
        const cardIndex = cardList.findIndex(n => n.CardLevel === CardLevel)
        getArticleList(cateList, cardList)
        this.setData({
          cardIndex,
        })
      })
    },
    onLoad() {
      const { domain, mallId } = getApp().globalData
      /* 会员章程 */
      this.init()
      this.getMemberArticle()

      this.setData({
        upIntroDictionUrl: `${domain}a/user/${mallId}/right/raiders`,
      })
    },
    getRightsCate() {
      return getMallExtentionConfig({
        ConfigKey: 'QTTGL_CustomRights',
      })
    },
    async getUserAndMallCard() {
      return await getUserAndMallCard()
    },
    /* 权益分类 */
    /* [193,[{"scid":194,"CardLevel":1},{"scid":195,"CardLevel":2},{"scid":196,"CardLevel":3}]]  */
    getArticleList(index, cardList) {
      if (index.length !== 2) {
        return
      }
      const pid = index[0]
      const scids = index[1]
      getCustomMemberRights({
        CategoryID: pid,
      }).then(res => {
        if (res.d) {
          const rights = res.d
          /* 配置的 */
          scids.forEach(n => {
            const cardRights = []
            const index = cardList.findIndex(card => n.cardLevel === card.CardLevel)
            if (index === -1) {
              return
            }
            rights.forEach(right => {
              if (right.SubCategoryIDs.includes(n.scid)) {
                cardRights.push(right)
              }
            })
            if (cardList[index]) {
              const { domain, mallId } = getApp().globalData

              cardList[index].rights = cardRights.map(n => ({
                ...n,
                detailUrl: `${domain}a/custom/${mallId}/QTTGL/Right/detail?id=${n.ID}&scid=${n.SubCategoryID}&pid=${pid}&index=`,
              }))
            }
          })
          this.setData({
            cardList,
          })
        }
      })
    },
    getMemberArticle() {
      return getMallExtentionConfig({
        ConfigKey: 'QTTGL_MemberArticles',
      }).then(res => {
        if (res.d) {
          this.setData({
            memberArticlesLink: res.d.ConfigValue,
          })
        }
      })
    },
    /* 获取卡列表 */
    async getMemberCardConfig() {
      return await getMemberCardConfig()
    },
    cardChange(e) {
      this.setData({
        cardIndex: e.detail,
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
  }),
)

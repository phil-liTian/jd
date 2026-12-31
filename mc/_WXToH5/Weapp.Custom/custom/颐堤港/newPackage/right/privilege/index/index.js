// views/user/right/privilege/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      MemberCardConfigs: [],
      privilegeData: {},
      MemberCardConfigId: '',
      curIndex: 0,
      MemberCardName: '',
      current: 0,
      CardLevel: 1,
      swipLevel: 1,
      swipMemberName: '',
      MemberPrivilegeList: [],

      setinervalUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegral`,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.getMemberRaidersCard()
    },

    swipChnage(e) {
      const current = e.detail.current
      const { MemberCardConfigs } = this.data
      const swipLevel = MemberCardConfigs[current].CardLevel
      const swipMemberName = MemberCardConfigs[current].Title

      const MemberCardConfigId = MemberCardConfigs[current].ID
      this.setData({
        swipLevel,
        curIndex: current,
        swipMemberName,
      })
      this.getUserPrivilege(MemberCardConfigId)
    },
    goPriviDetail(e) {
      // let id = e.currentTarget.dataset.index
      // let MemberCardConfigID = e.currentTarget.dataset.memberid ? e.currentTarget.dataset.memberid : '0'
      // let prividetailUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ydg/shoplist?memberName=${swipMemberName}`
      // console.log('prividetailUrl', prividetailUrl)
      const { url } = e.currentTarget.dataset
      const { swipMemberName } = this.data

      if (url) {
        common.goRoutePage(`${url}?memberName=${swipMemberName}`)
      }
    },
    //获取会员等级
    getMemberRaidersCard() {
      common.invokeAPI(
        getApp().globalData.domain + 'api/memberight/user/getMemberCardConfigsAndPrivilegeStyle',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res.m === 1 && res.d.bizCode === 1) {
              let result = res.d.data
              if (result.MemberCardConfigId != null) {
                //该用户已开卡
                const MemberCardConfigs = result.MemberCardConfigs
                const MemberCardConfigId = result.MemberCardConfigId
                const curIndex = MemberCardConfigs.findIndex(ele => ele.ID === MemberCardConfigId)
                console.log('curIndex', curIndex)
                const CardLevel = MemberCardConfigs[curIndex].CardLevel
                this.setData({
                  swipLevel: CardLevel,
                  curIndex,
                  current: curIndex,
                  CardLevel,
                })
                const MemberCardName = result.MemberCardName
                this.setData({
                  swipMemberName: MemberCardName,
                  MemberCardName,
                  MemberCardConfigs,
                  MemberCardConfigId,
                })
                this.getUserPrivilege(result.MemberCardConfigId)
              }
            }
          },
        },
      )
    },

    //获取会员权益列表
    getUserPrivilege(MemberCardConfigID) {
      let self = this
      let postData = {
        MallID: getApp().globalData.mallId,
        MemberCardConfigID: MemberCardConfigID,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/memberight/user/getAvailablePrivileges', postData, {
        successCallback: function(res) {
          if (res.m == 1) {
            let privilegeData = self.data.privilegeData
            //已开卡才有权益数据
            if (res.d.bizCode == 1) {
              let result = res.d.data
              if (result.length > 0) {
                result.map(item => {
                  item.IconUrl = item.IconUrl
                    ? common.formatImgUrl(item.IconUrl, 200, 200, 1, 100, '_raw')
                    : 'https://i1.mallcoo.cn/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png'
                  item.MemberId = MemberCardConfigID
                })
                privilegeData.specialMemberPriList = result.slice(0, 1)
                const MemberPrivilegeList = result.slice(1, result.length)
                for (const item of MemberPrivilegeList) {
                  item.Content = item.Content.replace(/<span/g, '<span class="rich-spans" ')
                }

                self.setData({
                  MemberPrivilegeList,
                })
              } else {
                self.setData({
                  MemberPrivilegeList: [],
                })
                privilegeData.specialMemberPriList = []
              }
            }
            self.setData({
              privilegeData,
            })
          }
        },
      })
    },

    onShow() {},
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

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

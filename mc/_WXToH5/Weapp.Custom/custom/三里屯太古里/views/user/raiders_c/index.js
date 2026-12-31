const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      mallinfo: {}, // 卡样信息
      raidersdata: {
        lastValue: '',
      }, // 进度条
      condition: {}, // 下一个等级升级规则
      newrulelist: {}, // 升级规则
      isshow: false,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getUserAndMallCard()
      this.getMemberRaidersCard()
      this.getMallCardUpCondition()
      this.getGradeChangeRuleList()
      this.getDemotionRuleList() // 保级规则
    },
    // 获取卡样信息
    getUserAndMallCard () {
      let Data = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetMallCard`, Data, {
        successCallback: (res) => {
          let result = res.d
          // 根据等级展示不同卡样
          if (result.CardLevel == 1) {
            result.cardImgUrl = 'https://i1.mallcoo.cn/sp_mall/7cg5qe0b-4c92-4dc0-ad78-21e727e20c62.png'
          } else if (result.CardLevel == 2) {
            result.cardImgUrl = 'https://i1.mallcoo.cn/sp_mall/78g0q6c0-7a63-4152-9dd3-c44e6be41a8b.png'
          } else if (result.CardLevel == 3) {
            result.cardImgUrl = 'https://i1.mallcoo.cn/sp_mall/7cgfq50d-bcf9-440e-8096-b3a55d1468d7.png'
          } else if (result.CardLevel == 4) {
            result.cardImgUrl = 'https://i1.mallcoo.cn/sp_mall/72g9qd67-78b1-4c05-b44c-1814d70b949b.png'
          } else if (result.CardLevel == 5) {
            result.cardImgUrl = 'https://i1.mallcoo.cn/sp_mall/7ag7q8b3-8495-4a97-9f3a-e097c279f0d4.png'
          } else if (result.CardLevel == 6) {
            result.cardImgUrl = 'https://i1.mallcoo.cn/sp_mall/84db75b2-6ff3-4d3d-97df-59000342a83b.jpg'
          }
          this.setData({
            mallinfo: result,
          })
        },
      })
    },

    // 获取进度条信息
    getMemberRaidersCard: function () {
      let self = this
      let Data = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${api.ApiRootUrl_User}User/GetMemberRaidersCard`, Data, {
        successCallback: function (res) {
          let raidersdata = self.data.raidersdata
          raidersdata = res.d
          raidersdata.MemberCardConfigList = res.d.MemberCardConfigList
          self.setData({
            raidersdata: raidersdata,
          })
        },
      })
    },

    // 下一个等级
    getMallCardUpCondition: function () {
      let self = this
      let Data = { MallID: getApp().globalData.mallId }
      // `${getApp().globalData.domain}api/custom/common/GetMallCardUpConditionV3`
      common.invokeAPI(`${api.ApiRootUrl_User}User/GetMallCardUpCondition`, Data, {
        successCallback: function (res) {
          let condition = res.d
          let mallinfo = self.data.mallinfo
          var arr = []
          if (!common.isNullOrEmpty(condition.GradeConditionList)) {
            if (mallinfo.CardLevel == 1) {
              arr = [
                { ConditionTitle: '今日消费', ConditionValue: '任意消费' },
                { ConditionTitle: '最近30天消费', ConditionValue: '任意消费' },
              ]
            } else {
              condition.GradeConditionList.forEach(item => {
                if (item.ConditionTitle == '今日消费') {
                  arr.unshift(item)
                } else {
                  arr.push(item)
                }
              })
            }
            condition.GradeConditionList = arr // 修改数组顺序，今日在前
            self.setData({
              condition: condition,
            })
          }
        },
      })
    },

    // 升级规则
    getGradeChangeRuleList: function () {
      let self = this
      let Data = { MallID: getApp().globalData.mallId }
      //  `${getApp().globalData.domain}api/custom/common/GetGradeChangeRuleListV3`
      common.invokeAPI(`${api.ApiRootUrl_User}User/GetGradeChangeRuleListV2`, Data, {
        successCallback: function (res) {
          let ruleList = res.d

          // 用ui上的图片不用接口里的
          var piclist = [
            // 'https://i1.mallcoo.cn/sp_mall/7cg5qe0b-4c92-4dc0-ad78-21e727e20c62.png',
            'https://i1.mallcoo.cn/sp_mall/78g0q6c0-7a63-4152-9dd3-c44e6be41a8b.png',
            'https://i1.mallcoo.cn/sp_mall/7cgfq50d-bcf9-440e-8096-b3a55d1468d7.png',
            'https://i1.mallcoo.cn/sp_mall/72g9qd67-78b1-4c05-b44c-1814d70b949b.png',
            'https://i1.mallcoo.cn/sp_mall/7ag7q8b3-8495-4a97-9f3a-e097c279f0d4.png',
            'https://i1.mallcoo.cn/sp_mall/84db75b2-6ff3-4d3d-97df-59000342a83b.jpg',
          ]
          var MCGradeChangeRuleList = ruleList.MCGradeChangeRuleList
          if (!common.isNullOrEmpty(MCGradeChangeRuleList)) {
            MCGradeChangeRuleList.map((item, i) => {
              item.imgUrl = piclist[i]

              // 处理升级规则数据
              let narr = []
              if (item.UpgradeList.length > 0) {
                if (i == 0) {
                  narr.push('任意消费', '任意消费')
                } else {
                  var nlist = item.UpgradeList[0].split('，') || ''
                  nlist.forEach((nitem, i) => {
                    if (nitem.indexOf('当天消费') != -1 || nitem.indexOf('最近30天消费') != -1) {
                      // 至少得有一个符合条件的值
                      const lg = nitem.indexOf('满')
                      narr.push(nitem.substring(lg, nitem.length))
                    }
                  })
                }
              }
              item.nlist = narr

              // 处理保级规则数据
              let darr = []
              if (i == 0) {
                darr.push('任意消费')
              } else {
                if (item.DownGradeList.length > 0) {
                  var dlist = item.DownGradeList
                  dlist.forEach(ditem => {
                    if (ditem.indexOf('内') != -1) {
                      const dg = ditem.indexOf('满')
                      const eg = ditem.indexOf('元')
                      darr.push(ditem.substring(dg, eg + 1))
                    }
                  })
                }
              }
              item.dlist = darr
            })

            let newrulelist = MCGradeChangeRuleList.map(item => {
              return {
                MemberCardName: item.MemberCardName,
                curcost: item.UpgradeList[0],
                monthcost: item.UpgradeList[1],
                imgUrl: item.imgUrl,
                curcost1: item.nlist[0],
                monthcost1: item.nlist[1],
                yearcost1: item.dlist,
              }
            })
            self.setData({
              newrulelist: newrulelist,
            })
          }
        },
      })
    },

    // 保级规则
    getDemotionRuleList: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      // `${getApp().globalData.domain}api/custom/common/GetMallCardPreDeConditionV3`
      common.invokeAPI(`${api.ApiRootUrl_User}User/GetMallCardUpCondition`, postData, {
        successCallback: function (res) {
          let result = res.d
          let raidersdata = self.data.raidersdata
          // if (!common.isNullOrEmpty(result) && !common.isNullOrEmpty(result.ConditionValue) && !common.isNullOrEmpty(result.MallCardConditionValue)) {
          //   raidersdata.lastValue =
          //     result.ConditionValue - result.MallCardConditionValue > 0 ? (result.ConditionValue * 100 - result.MallCardConditionValue * 100) / 100 : 0
          //   self.setData({
          //     raidersdata: raidersdata,
          //   })
          // }
          if (!common.isNullOrEmpty(result.GradingGradeConditionList)) {
            let condition = result.GradingGradeConditionList[0]
            raidersdata.lastValue = (Number(condition.ConditionNumberValue) - Number(condition.CurrentValue)) > 0 ? (Number(condition.ConditionNumberValue) - Number(condition.CurrentValue)) : 0
            self.setData({
              raidersdata,
            })
          }
        },
        errorCallback: function (res) { },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    /**
  * 用户点击右上角分享
  */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        title: this.data.title,
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.title,
      }
    },
  })
)

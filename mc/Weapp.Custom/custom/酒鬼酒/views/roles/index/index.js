// views/ddddd/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      tabdata: [],

      ulist: [],
      roleText: '', // 角色名称
      userdata: { userRemark: { name: '' } },
      showInviteModel: false,
      canInvite: false,
      minnerWh: '',
      isPoster: false,
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 64,
      isShowApplyConfrim: false,
    },
    handleRefresh() {
      this.setData({
        ulist: [],
        minnerWh: '',
      })
      this.getuserbasic()
      this.getNewest()
    },
    minnerWidth() {
      const query = wx.createSelectorQuery()
      query
        .select('.minner')
        .boundingClientRect(data => {
          const w = data.width || 0
          this.setData({
            minnerWidth: w,
          })
        })
        .exec()
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.setData({
        isShowApplyConfrim: options?.applystatus === 'success',
      })
      this.getuserbasic()
    },
    handleInviteBtn() {
      debugger
      let url = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}` // `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/mywallet/index`
      common.goRoutePage(url)
      this.handleConfirm()

      // 邀请用户
      // this.tabclick({ e: { currentTarget: { dataset: { class: 'icon3' } } } })
    },
    handleConfirm() {
      this.setData({
        isShowApplyConfrim: false,
      })
    },
    getuserbasic() {
      this.pullDownComponent?.loadingStatus(0, this.data.pageIndex === 1)
      let url = `${getApp().globalData.domain}api/distribution/user/basic`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data) {
              this.setData({
                userdata: res.d.data,
              })
              this.handleTab(res.d.data)
            }
          },
        },
      )
    },
    handleTab(result) {
      let tabdata = []
      let roleText = ''
      let mywalletURL = `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/mywallet/index`
      let myusers = `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/mycustomers/index`

      if (result.type === 2 || (result.type === 7 && result.secType === 2)) {
        // 分享官
        roleText = '分享官'
        tabdata = [
          { icoClass: 'ico2', name: '我的钱包', url: mywalletURL },
          { icoClass: 'ico3', name: '邀请用户', url: `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/invite/index?type=1` },
          { icoClass: 'ico7', name: '我的用户', url: myusers },
          { icoClass: 'ico14', name: '经营报表', url: `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/report/index` },
        ]
        if (result.level === 1 || (result.type === 7 && result.secType === 2)) {
          tabdata.splice(
            2,
            0,
            { icoClass: 'ico9', name: '邀请分享官', url: `${getApp().globalData.domain}a/roles/${getApp().globalData.mallId}/invite/index?type=2` },
            { icoClass: 'ico8', name: '我的分享官', url: `${getApp().globalData.domain}a/distributor/${getApp().globalData.mallId}/sindex/index` },
          )
        }
      }
      this.setData({
        tabdata,
        roleText,
      })
    },
    tabclick(e) {
      let cname = e.currentTarget.dataset.class
      let curl = e.currentTarget.dataset.url
      common.goRoutePage(curl)
      // if (cname === 'ico3') {
      //   // 点击出邀请用户弹框
      //   this.creatposter()
      // } else {
      //   common.goRoutePage(curl)
      // }
    },
    creatposter() {
      this.setData({
        isPoster: true,
      })
    },
    inviteModalClose() {
      this.setData({
        isPoster: false,
      })
    },
    getNewest() {
      let url = `${getApp().globalData.domain}api/distribution/user/newest`
      common.invokeAPI(
        url,
        { projectId: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res?.d?.bizCode === 1 && res?.d?.data?.length) {
              const result = res.d.data
              result.forEach(item => {
                item.tips = `恭喜 ${item.name} 成为 ${item.typeName}`
              })
              this.setData({
                ulist: result,
                animateTime: result.length * 4,
              })
              if (result.length) {
                wx.nextTick(() => {
                  setTimeout(() => {
                    this.minnerWidth()
                  }, 150)
                })
              }
            }
          },
        },
      )
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.handleRefresh()
    },
    // 分享
    onShareTimeline: function() {
      let url = this.pageUrl
    },
  }),
)

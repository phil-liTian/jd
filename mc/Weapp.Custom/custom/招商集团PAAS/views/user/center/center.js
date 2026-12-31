const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const {getCustomConfig} = require('../../../extra/apis/common')
const { config: cardConfig } = require('./cardConfig.js')
const { getUserTagList } = require('../../../extra/apis/custom3')
const api = require('../../../utils/config/api.js')
const {
  getQuestionnaireRecordEntry,
  normalizeQuestionnaireRecordEntry,
  buildQuestionnairePluginUrl,
  QUESTIONNAIRE_PLUGIN,
} = require('../../../extra/apis/questionnaire')
const removeImgSize =  (url)=> {
  if (!url || typeof url !== 'string') return url
  return url.replace(/(\|\d+)+$/, '')
}

const customDataKey = {
  //电话配置项的key
  customerPhone: 'phone',
  customerTime:'time',
  customerTitle:'title',
  orderPhone:'phone',
  orderTitle:'title',
}
Page(
  master.build({

    data: {
      showHotlinePopup:false,
      orderClass:[],
      isLogin: false, //是否已登录，控制头部未登录态展示
      userInfo: { Avatar: 'https://i1.mallcoo.cn/sp_mall/88ba9415-6de3-421d-a89c-b9f97bf95131.png' },
      currentCardInfo: cardConfig['优享卡'],
      isFirstIn: true, //是否首次进入
      showCenter: false, //主题(卡样)数据加载完成后再渲染,避免默认卡样与实际卡样主题色闪烁
      showTagIcon: false, //是否展示业主标签图标(CRM:业主)
      pageJson: [],
      ua_page: 'center',
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, //会员消息相关
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', //会员卡条形码
        qrCodeUrl: '', //会员卡二维码
        cardNo: '', //卡号
        cardTitle: '', //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, //跳转地址集合
      giftHide: false, //礼包是否关闭
      giftMemerberHide: false, //完善个人资料是否关闭
      countdown: '刷新', //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      ref: true, //是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      //测试绑定手机号码
      isShowPhone: false,
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      popShow: false, //弹窗广告的切换
      longImgPageIndex: 1, //长图的pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData: {},
      pageUrl: '',
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        }, {
          msgkey: 204,
          template: null,
        }, {
          msgkey: 503,
          template: null,
        },
      ],
      IsGrayTheme: '',
      needRenderLoginTemps: false,
      checkInUrl:`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/checkin/detail`, //签到地址
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'user',
      btnList: [{
        icon: 'https://i1.mallcoo.cn/sp_mall/8b94x96a-b224-43c6-8cdb-229b11b4df67.png',
        name: '首页',
        url: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`,
      },
      {
        icon: 'https://i1.mallcoo.cn/sp_mall/879ex4d6-2922-4e7d-b2f5-7c5010615510.png',
        name: '品牌',
        url: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/list`,
      },
      {
        icon: 'https://i1.mallcoo.cn/sp_mall/8c95xd16-a93b-4184-a3e0-2b73e9dd1e73.png',
        name: '',
        url: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`,
      },
      {
        icon: 'https://i1.mallcoo.cn/sp_mall/8796x1aa-9cd5-4a69-a8c4-8a0be34899cd.png',
        name: '服务',
        url: `${getApp().globalData.domain}a/service/${getApp().globalData.mallId}/service/index`,
      },
      {
        icon: 'https://i1.mallcoo.cn/sp_mall/8898x902-b89b-40d4-85f0-b6dfec03d3f1.png',
        name: '我的',
        url: '',
      }],
      oneUrls: [
        `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/cardinfo`, // 第一排
        `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Rightdetail/PrivilegeDetail`, //动态配置
        `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/list`,
        `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`, //动态配置
      ],
      orderServer: [ //其他服务 跳转地址
        `${getApp().globalData.domain}v/coupon/mycoupon/index?mid=${getApp().globalData.mallId}`,
        `${getApp().globalData.domain}a/newPoints/${getApp().globalData.mallId}/newPoints/index`,
        `${getApp().globalData.domain}a/service/${getApp().globalData.mallId}/service/index?showHotlinePopup=true`,// ??联系客服
        `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/Feedback/List`,
        `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/cardinfo`,
      ],
      orderUrl: [ //订单
        `${getApp().globalData.domain}a/myOrder/${getApp().globalData.mallId}/myOrder/index?curIdx=0`,
        `${getApp().globalData.domain}a/myOrder/${getApp().globalData.mallId}/myOrder/index?curIdx=2`,
        `${getApp().globalData.domain}a/myOrder/${getApp().globalData.mallId}/myOrder/index?curIdx=1`,
        `${getApp().globalData.domain}a/myOrder/${getApp().globalData.mallId}/myOrder/index?curIdx=3`,
        `${getApp().globalData.domain}a/myOrder/${getApp().globalData.mallId}/myOrder/index`, //全部订单
      ],
      checkinCount: 0,
      // 弹框背景图，请替换为实际 CDN 地址
      hotlineBgImg: 'https://i1.mallcoo.cn/sp_mall/8d9au31d-5edc-41a1-99f6-aee4bfb684b4.png',
    },

    onReady: function () {
    },
    // 静默登录成功后回调（由 auth.js 触发）：登录态切换后补刷头部卡信息
    autologinCallback () {
      if (this.data.needRenderLoginTemps && common.isLogin()) {
        this.setData({ isLogin: true })
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
        this.getCardInfo()
        this.getCardInfo2()
        this.getCards()
        this.getMallCardUpCondition()
        this.getUserTagList()
      }
    },
    //获取会员信息
    async getCardInfo2 () {
      if (!common.isLogin()) return
      const { d, m } = await common.invokeAPI(`${getApp().globalData.domain}api/user/User/GetMallCardUpConditionZsskCustomization`, { MallId: getApp().globalData.mallId })
      if (m === 1) {
        const { GradeConditionList, GradeConditionListAnd } = d
        // 查找年度消费条件（自升级之日起一年内消费），用于 upgradeInfo
        const arr = GradeConditionList?.length > 0 ? GradeConditionList : GradeConditionListAnd?.length > 0 ? GradeConditionListAnd : []
        const item = arr.find(n => n.ConditionTitle === '自升级之日起一年内消费')
        if (item) {
          let needValue = parseFloat((item.ConditionNumberValue - item.CurrentValue).toFixed(2))
          if (needValue < 0) needValue = 0
          this.setData({
            upgradeInfo: {
              currentValue: item.CurrentValue || 0, //当前消费
              needValue: needValue, //再消费
            },
          })
        }
        this.setData({ cardUpV2: d })
        this.renderCardCondition()
      }
    },
    getMallCardUpCondition () {
      if (!common.isLogin()) return
      let self = this
      const handleRes = (res) => {
        self.setData({ cardUpDegrade: res.d })
        self.renderCardCondition()
      }
      common.invokeAPI(`${api.ApiRootUrl_User}User/GetMallCardUpConditionZsskCustomization`, { MallID: getApp().globalData.mallId }, {
        successCallback: handleRes,
      })
    },
    // 获取用户标签：tag_name 为 '业主'或‘家属’ 时展示业主图标
    getUserTagList () {
      if (!common.isLogin()) return
      getUserTagList({ group: true}).then(res => {
        const { bizCode, data } = res.d || {}
        if (bizCode !== 1) return
        const isOwner = (data || []).some(tag =>
          tag.tag_group === 'CRM'
          && (tag.tag_name === '角色：业主' || tag.tag_name === '角色：家属')
        )
        this.setData({ showTagIcon: isOwner })
      }).catch(() => { /* 标签接口失败不影响主流程 */ })
    },
    // 文案对齐 privilege consumeProgress: 升级用今日/本财年"再消费"(门槛-当前,封顶0); 保级按 IsGraded 分支
    renderCardCondition () {
      const { isMaxCard, cardUpV2, cardUpDegrade } = this.data
      const gradeList = cardUpV2?.GradeConditionList?.length
        ? cardUpV2.GradeConditionList
        : cardUpV2?.GradeConditionListAnd || []
      const gradingList = cardUpDegrade?.GradingGradeConditionList || []
      const hasGradingCondition = gradingList.length > 0
      const isGraded = cardUpDegrade?.IsGraded
      const nextCardName = cardUpV2?.NextMemberCardName || ''
      // 保级条件取进度最低(最不满足)的一项作为展示
      const condItem = hasGradingCondition
        ? gradingList.reduce((min, cur) => (cur.ProgressRate || 0) < (min.ProgressRate || 0) ? cur : min, gradingList[0])
        : null
      const currentValue = condItem ? (condItem.CurrentValue || '0') : '0'
      let needValue = 0
      if (condItem) {
        needValue = parseFloat(this.preciseSub(condItem.ConditionNumberValue || 0, condItem.CurrentValue || 0))
        if (needValue < 0) needValue = 0
      }
      // 升级条件: 今日/本财年 "再消费X元" = 门槛 ConditionNumberValue - 当前 CurrentValue, 封顶 0
      const todayCond = gradeList.find(i => i.ConditionTitle.includes('今日') || i.ConditionTitle.includes('当天') || i.ConditionTitle.includes('当日'))
      const yearCond = gradeList.find(i => i.ConditionTitle.includes('财年') || i.ConditionTitle.includes('年度'))
      const todayValue = todayCond ? this.clampNeed(todayCond) : ''
      const yearValue = yearCond ? this.clampNeed(yearCond) : ''

      let text = ''
      let progress = 0
      if (!isMaxCard && (todayCond || yearCond)) {
        // 非最高卡: 升级文案 + 追加保级文案 (对齐 consumeProgress)
        text = `今日再消费${todayValue}元或本财年再消费${yearValue}元，即可升级`
        progress = Math.min(yearCond?.ProgressRate || 0, 100)
      } else if (isMaxCard) {
        // 最高卡: 无升级规则, 进度条满格, 展示保级数据 (对齐 privilege 保级文案)
        progress = 100
        if (hasGradingCondition) {
          if (isGraded) {
            text = `本财年已消费${currentValue}元，已达标保级`
          } else {
            text = `本财年已消费${currentValue}元`
          }
        } else {
          text = '已达最高卡级'
        }
      }
      this.setData({ cond: { text, progress } })
    },
    // 精确减法, 避免浮点误差
    preciseSub (num1, num2) {
      var r1, r2, m, n
      try { r1 = num1.toString().split('.')[1].length } catch (e) { r1 = 0 }
      try { r2 = num2.toString().split('.')[1].length } catch (e) { r2 = 0 }
      m = Math.pow(10, Math.max(r1, r2))
      n = (r1 >= r2) ? r1 : r2
      return ((num1 * m - num2 * m) / m).toFixed(n)
    },
    // 升级"再消费X元" = 门槛 ConditionNumberValue - 当前 CurrentValue, 封顶 0
    clampNeed (condItem) {
      let need = parseFloat(this.preciseSub(condItem.ConditionNumberValue || 0, condItem.CurrentValue || 0))
      if (need < 0) need = 0
      return need
    },
    getPageJsonData (){
      const arr = this.data.pageJson
      if (arr.length > 0) {
        const data = arr.find(i => i.template === 'userInfoCCode')
        this.setData({
          checkinCount: data?.NoticeInfo?.checkinCount || 0,
        })
      }else{
        let time = setInterval(() => {
          const arrNew = this.data.pageJson
          if (arrNew.length > 0) {
            const data = arrNew.find(i => i.template === 'userInfoCCode')
            if(data.NoticeInfo){
              clearInterval(time)
              this.setData({
                checkinCount: data?.NoticeInfo?.checkinCount || 0,
              })
            }
          }
        }, 500)
      }

    },
    onShow: function () {
      this.getPageJsonData()
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this)
      const isLogin = common.isLogin()
      this.setData({ isLogin })
      if (isLogin) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
        this.getCardInfo()
        this.getCardInfo2()
        this.getCards()
        this.getMallCardUpCondition()
        this.getUserTagList()
      }
    },
    /**
    * 生命周期函数--监听页面卸载
    */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
    },


    onHide: function () { },
    //
    //获取卡样
    async getCards (){
      if (!common.isLogin()) return
      const {m,d} = await common.invokeAPI(`${getApp().globalData.domain}api/user/User/GetMemberRaidersCard`, { MallID: getApp().globalData.mallId })
      if(m == 1){
        const levelArr = d.MemberCardConfigList.map(i=>i.CardLevel)
        const max = Math.max(...levelArr)
        const curItem = d.MemberCardConfigList.find(i=>i.ID == d.MenberCardConfigID) || {}
        this.setData({
          isMaxCard: max == curItem.CardLevel, //是否是最高卡级
        })
        this.renderCardCondition()
      }
    },
    onLoad:async function (options) {
      let id = options.id
      initPageData.setPage(this)
      this.setData({ isLogin: common.isLogin() })
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      let loadPageData = {
        // MallID: getApp().globalData.mallId,
        PageType: 2,
        Platform: 11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.getCardInfo()
      this.getCards()
      this.loadPageData()
      this.getCardInfo2()
      this.getHomeData()
      this.getMallCardUpCondition()
      this.getUserTagList()
    },
    // 获取首页主题数据
    async getHomeThemeData (type){
      const {d} = await getCustomConfig({key: 'zsThemeMap',MallID:12080})
      const {bizCode, data} = d || {}
      if(bizCode == 1){
        const res = JSON.parse(data?.configValuesJson || '{}')
        const currentTheme = {}
        for(const k in  res){
          if(k.endsWith(`_${type}`)){
            const key = k.replace(`_${type}`,'')
            currentTheme[key] = res[k]
          }
        }
        currentTheme.bottomBarThreeIcon = common.formatImgUrl(removeImgSize(currentTheme.bottomBarThreeIcon), 111, 153, 4, 100, '_raw')
        currentTheme.bottomBarFiveIcon = common.formatImgUrl(removeImgSize(currentTheme.bottomBarFiveIcon), 111, 153, 4, 100, '_raw')
        return {...currentTheme}
      }
      return {}
    },
    //获取首页配置数据
    async getHomeData (){
      const {d} = await getCustomConfig({key: 'zsHomeConfig'})
      const {bizCode, data} = d || {}
      if(bizCode == 1){
        const config = JSON.parse(data?.configValuesJson || '{}')
        const { skinType,userPark,userRules,orderClass } = config
        const currentHomeConfig = await this.getHomeThemeData(skinType)
        console.log(currentHomeConfig,'currentHomeConfig')
        const btnList = this.data.btnList
        btnList[2].icon = currentHomeConfig.bottomBarThreeIcon
        btnList[4].icon = currentHomeConfig.bottomBarFiveIcon
        const oneUrls = this.data.oneUrls
        oneUrls[1] = userPark.Url
        oneUrls[3] = userRules.Url

        //收集 客服电话  和 其他电话信息 
        const obj1 = {}
        const obj2 = {}
        for(let k in config){
          const str = k.charAt(k.length - 1)
          const key = k.slice(0, -1) // 做映射用 统一数据的key值
          if(k.startsWith('customer')){
            (obj1[str] ??= {})[customDataKey[key]] = config[k]
          }
          if(k.startsWith('order')){
            (obj2[str] ??= {})[customDataKey[key]] = config[k]
          }
        }
        const customers = Object.values(obj1).map(i=>{
          return {
            ...i,
            isCall:true,
            icon:'https://i1.mallcoo.cn/sp_mall/8fadc931-9487-4097-a99a-4b5fe22598ce.png',
          }
        }).filter(i=>i.phone)
        const order = Object.values(obj2).map(i=>({...i,icon:'https://i1.mallcoo.cn/sp_mall/82aac80d-8e6e-470b-b436-ae8eb82129c4.png'})).filter(i=>i.phone)
        const arr = [...customers,...order] // 过滤掉没有电话的数据
        const isLogin = common.isLogin()
        // 问卷记录项依赖登录态（memberId 来自登录态），未登录时过滤掉，避免点了才跳授权页
        const orderClassFiltered = isLogin
          ? orderClass
          : orderClass.filter(i => !(i.href && i.href.Url && i.href.Url.indexOf('/v/user/wenjuanfun') > -1))
        this.setData({
          btnList,
          oneUrls,
          orderClass: orderClassFiltered.map(i=>{
            i.icon = common.formatImgUrl(i.icon, 'undefined', 'undefined', 4, 100, '_raw')
            return {...i,href: i.href.Url}
          }),
          phonesList: arr,
        })
      }
    },
    //会员卡信息
    async getCardInfo (){
      if (!common.isLogin()) {
        // 未登录用默认卡样,无需等待,直接渲染
        this.setData({ showCenter: true })
        return
      }
      const { m, d } = await common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, { MallId: getApp().globalData.mallId })
      if(m === 1){
        const avatar = common.formatImgUrl(removeImgSize(d.Avatar), 100, 100, 4, 100, '_raw')
        this.setData({ cardInfo: d, userInfo: { ...d, Avatar: avatar }, currentCardInfo: cardConfig[d.CardTitle], showCenter: true })
      } else {
        // 接口异常时用默认卡样兜底渲染,避免页面一直空白
        this.setData({ showCenter: true })
      }
    },
    onReachBottom () {
      this.reachBottom()
    },
    // 重写混入的 changeCodeStatus：脱离 pageJson/PageAsse==19，
    // 直接用页面级 codeJson 驱动 userQRCCode 弹窗（getMallCard 的 type=1 分支）
    changeCodeStatus (e) {
      const { codeJson } = this.data
      if (!codeJson.codeHide) {
        this.codeClose()    // 展开中 → 关闭
      } else {
        this.getMallCard(e) // 隐藏中 → 拉会员卡并展开
      }
    },
    stopPropagation () { return false },
    closeHotlinePopup () {
      this.setData({ showHotlinePopup: false })
    },
    callPhone (e) {
      const {phone,iscall} = e.currentTarget.dataset
      if(!phone) return 
      if(iscall){
        wx.makePhoneCall({ phoneNumber: phone })
      }else{
        this.copyContent(phone)
      }
    },
    copyContent (content) {
      if (!content && content !== 0) {
        wx.showToast({ title: '复制内容不能为空', icon: 'none' })
        return
      }
      wx.setClipboardData({
        data: String(content),
        success () {
          wx.showToast({ title: '复制成功', icon: 'success' })
        },
        fail () {
          wx.showToast({ title: '复制失败，请重试', icon: 'none' })
        },
      })
    },
    openHotlinePopup () {
      this.setData({ showHotlinePopup: true })
    },
    // orderClass 列表统一点击入口：问卷记录(href 含 /v/user/wenjuanfun)走 gotoQuestionnaireRecord，其余走通用 gotoPage
    onOrderClassTap (e) {
      const url = e.currentTarget.dataset.url || ''
      if (url.indexOf('/v/user/wenjuanfun') > -1) {
        this.gotoQuestionnaireRecord()
        return
      }
      this.gotoPage(e)
    },
    // 问卷记录（入口 B）：跳第三方插件 my-questionnaires-page 看当前会员已提交的答卷
    // 该入口只消费 baseUrl / temporaryToken / memberId（不展示问卷列表），
    // 故调后端「仅令牌」接口 GetQuestionnaireRecordEntry，不再传触点类型 Type / ProjectId。
    // 未登录时入口已在 wxml 上按 isLogin 隐藏（入口数据 memberId 只能来自登录态），
    // 这里的判断只兜「渲染后登录态掉了」这种情况
    async gotoQuestionnaireRecord () {
      if (!common.isLogin()) {
        // 掉线兜底：走本工程统一的授权页
        common.goAuthPage(this.data.pageUrl)
        return
      }
      try {
        const entry = normalizeQuestionnaireRecordEntry(await getQuestionnaireRecordEntry())
        if (!entry.baseUrl || !entry.temporaryToken || !entry.memberId) {
          throw new Error('问卷入口参数不完整')
        }
        wx.navigateTo({
          url: buildQuestionnairePluginUrl(QUESTIONNAIRE_PLUGIN.RECORD_PAGE, {
            baseUrl: entry.baseUrl,
            temporaryToken: entry.temporaryToken,
            memberId: entry.memberId,
          }),
          fail () {
            common.showToast('问卷记录暂不可用')
          },
        })
      } catch (e) {
        // 只打失败原因，不打完整 token / 插件页 URL
        console.warn('[center] 打开问卷记录失败', (e && e.message) || '')
        common.showToast('问卷记录暂不可用')
      }
    },
  })
)

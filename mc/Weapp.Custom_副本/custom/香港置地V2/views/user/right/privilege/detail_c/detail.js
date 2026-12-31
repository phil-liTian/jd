// views/user/right/privilege/detail/detail.js
import { getDynamicMallCard, getMemberPrivilegesByCardConfig } from '../../../../../extra/apis/user'
import { PRIVILEGE_IMAGES } from '../index_c/index.config'

const master = require('../../../../../utils/app/master.js')
const common = require('../../../../../utils/common.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    privilegeData: {
      //权益列表数据
      MemberPrivilegeList: [],
      //当前权益副标题
      curRightName: '',
      //当前权益索引
      curRight: '',
      //当前权益详情字段
      Content: '',
      //当前权益是否拥有（本人当前卡级下配置了该权益），未拥有时置灰并禁用底部按钮
      Accessible: true,
    },

    //用户信息
    userData: {},

    //没有权益
    isEmpty: false,
    emptyText: '暂无权益，敬请期待！',
    emptyImage: PRIVILEGE_IMAGES.rightsEmpty,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    // 本页只会从权益列表页（已登录）进入，无需处理未登录态
    let { id, MemberCardConfigID } = options
    let userData = this.data.userData
    userData.ID = id
    userData.MemberCardConfigID = MemberCardConfigID
    this.setData({
      userData,
    })

    this.getUserPrivilege(MemberCardConfigID)
  },

  //权益swiper
  swiperChange (e) {
    const curidx = e.detail.current
    const privilegeData = this.data.privilegeData

    privilegeData.curRight = curidx
    privilegeData.curRightName = privilegeData.MemberPrivilegeList[curidx].SubTitle
    privilegeData.Content = privilegeData.MemberPrivilegeList[curidx].Content
    privilegeData.PrivilegeType = privilegeData.MemberPrivilegeList[curidx].PrivilegeType
    privilegeData.LinkUrl = privilegeData.MemberPrivilegeList[curidx].ThirdPrivilegeUrl
    privilegeData.Accessible = privilegeData.MemberPrivilegeList[curidx].Accessible !== false

    this.setData({
      privilegeData,
    })
  },

  //拉取该等级下的权益列表
  fetchAvailablePrivileges (MemberCardConfigID) {
    // 不传回调时 invokeAPI 返回 Promise（m==1 resolve，其余 reject），失败一律按 null 静默处理
    return common.invokeAPI(`${getApp().globalData.domain}api/memberight/user/getAvailablePrivileges`, {
      MallID: getApp().globalData.mallId,
      MemberCardConfigID: MemberCardConfigID,
    }).catch(() => null)
  },

  //卡级配置（按 CardLevel 升序），口径同 index_c getPrivilegeGroups
  getLevelGroups (privilegeRes) {
    const data = privilegeRes && privilegeRes.d
    return (!privilegeRes || privilegeRes.m !== 1 || !data || data.bizCode !== 1 || !Array.isArray(data.data))
      ? []
      : data.data
        .filter(item => item && Number.isFinite(Number(item.CardLevel)))
        .sort((a, b) => Number(a.CardLevel) - Number(b.CardLevel))
  },

  /**
   * 汇总所有卡级配置的权益（按 ID/标题去重，低等级优先），与 index_c getAllPrivileges 完全一致，
   * 保证详情页顶部权益的展示顺序与列表页相同；同时记录每项权益配置所在的全部等级序号 levelIndexes
   */
  // 权益排序值：取 SortNo，缺失或非数字按 0 处理（同 index_c）
  getPrivilegeSortNo (item) {
    const value = Number(item && item.SortNo)
    return Number.isFinite(value) ? value : 0
  },

  // 权益排序（同 index_c）：SortNo 大的在前，SortNo 相同时 ID 大的在前
  comparePrivilege (a, b) {
    const sortDiff = this.getPrivilegeSortNo(b) - this.getPrivilegeSortNo(a)
    if (sortDiff !== 0) return sortDiff
    return (Number(b.ID) || 0) - (Number(a.ID) || 0)
  },

  getAllPrivileges (groups) {
    const result = []
    const seen = Object.create(null)
    const allGroups = Array.isArray(groups) ? groups : []
    allGroups.forEach((config, levelIndex) => {
      const privileges = Array.isArray(config.Privileges) ? config.Privileges : []
      privileges.forEach(item => {
        if (!item) return
        const key = item.ID ? `id_${item.ID}` : `title_${item.Title || ''}`
        if (!key) return
        // 同一权益配置在多个卡级下时，记录全部所在等级
        if (seen[key]) {
          seen[key].levelIndexes.push(levelIndex)
          return
        }
        const privilege = Object.assign({}, item, { levelIndexes: [levelIndex] })
        seen[key] = privilege
        result.push(privilege)
      })
    })
    // 汇总完成后统一排序（见 comparePrivilege）
    return result.sort((a, b) => this.comparePrivilege(a, b))
  },

  //获取权益列表：展示全部卡级权益（顺序同 index_c），按本人当前卡级是否配置了该权益判断是否拥有（未拥有则置灰）
  async getUserPrivilege (MemberCardConfigID) {
    const [privilegeRes, cardRes, groupRes] = await Promise.all([
      this.fetchAvailablePrivileges(MemberCardConfigID),
      getDynamicMallCard().catch(() => null),
      getMemberPrivilegesByCardConfig().catch(() => null),
    ])
    const detailList = (!privilegeRes || privilegeRes.m !== 1 || !privilegeRes.d || privilegeRes.d.bizCode !== 1)
      ? []
      : (privilegeRes.d.data || []).filter(item => item && item.ID !== null && item.ID !== undefined)
    const groups = this.getLevelGroups(groupRes)
    // 全部卡级权益（顺序同 index_c）
    let result = this.getAllPrivileges(groups)
    // 详情接口返回的权益按 ID 合并覆盖，Content / PrivilegeType / 链接等以详情接口为准
    const detailMap = Object.create(null)
    detailList.forEach(item => { detailMap[String(item.ID)] = item })
    result = result.map(item => Object.assign({}, item, detailMap[String(item.ID)] || {}))
    // 详情接口中有、但卡级配置里没有的权益，追加在末尾，避免丢失
    const mergedIds = new Set(result.map(item => String(item.ID)))
    const selectedIndex = groups.findIndex(item => String(item.MemberCardConfigID) === String(MemberCardConfigID))
    result = result.concat(detailList
      .filter(item => !mergedIds.has(String(item.ID)))
      .map(item => Object.assign({}, item, {
        // 卡级配置中找不到来源等级时，按所选等级处理
        levelIndexes: selectedIndex > -1 ? [selectedIndex] : [],
      })))

    if (!result.length) {
      this.setData({
        isEmpty: true,
        privilegeData: { MemberPrivilegeList: [], curRightName: '', curRight: '', Content: '', PrivilegeType: '', LinkUrl: '', Accessible: true },
      })
      return
    }

    const cardLevel = Number(cardRes && cardRes.d && cardRes.d.CardLevel) || 0
    // 本人卡级序号；未匹配到当前卡级（接口失败等）为 -1，此时全部按不适用处理
    const userLevelIndex = groups.findIndex(item => Number(item.CardLevel) === cardLevel)
    result = result.map(item => {
      return Object.assign({}, item, {
        // 是否拥有 = 本人当前卡级下配置了该权益（仅更低等级配置了该权益时不算拥有）
        Accessible: userLevelIndex > -1
          && Array.isArray(item.levelIndexes)
          && item.levelIndexes.indexOf(userLevelIndex) > -1,
        IconUrl: item.IconUrl ? common.formatImgUrl(item.IconUrl, 200, 200, 1, 100, '_raw') : 'https://i1.mallcoo.cn/sp_mall/7727s390-febe-4648-b597-e2f09b3c9f96.png',
      })
    })
    //自动跳转至相应的权益
    const userData = this.data.userData
    let idx = result.findIndex(item => String(item.ID) === String(userData.ID))
    if (idx === -1) idx = 0
    const current = result[idx]
    this.setData({
      isEmpty: false,
      privilegeData: {
        MemberPrivilegeList: result,
        curRightName: current.SubTitle,
        curRight: idx,
        Content: current.Content,
        PrivilegeType: current.PrivilegeType,
        LinkUrl: current.ThirdPrivilegeUrl,
        Accessible: current.Accessible !== false,
      },
    })
  },

  //底部“去查看”：当前权益不适用时按钮禁用，不跳转
  gotoPage (e) {
    if (!this.data.privilegeData.Accessible) return
    common.goRoutePage(e.currentTarget.dataset.url)
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  },
}))
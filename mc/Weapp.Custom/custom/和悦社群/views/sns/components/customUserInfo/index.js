import commonBehavior from '../commonBehavior'
import common from '../../../../utils/common'
import { wxMinLoginOut } from '../../apis/common'
import { getCreatedCircle, getJoinCircle, getCommunityUser } from '../../apis/sns'
const siteCommon = require('../../../../utils/config/site.js')

function setUrl() {
  const { domain, mallId } = getApp().globalData
  return {
    userInfoUrl: `${domain}a/user/${mallId}/cardinfo`,
    userSetUrl: `${domain}a/user/${mallId}/info`,
    changeNickNameUrl: `${domain}a/user/${mallId}/nickname`,
    circleDetailUrl: `${domain}a/custom/${mallId}/sns/circleDetail?id=`,
    creatCircleUrl: `${domain}a/custom/${mallId}/sns/createCircle?id=`,
    circleListUrl: `${domain}a/custom/${mallId}/sns/circleList`,
    createCircleUrl: `${domain}a/custom/${mallId}/sns/createCircle`,
    mySubscribed: `${domain}a/custom/${mallId}/sns/my?type=subscribed`,
    myLiked: `${domain}a/custom/${mallId}/sns/my?type=liked`,
    myCollected: `${domain}a/custom/${mallId}/sns/my?type=collected`,
  }
}
Component({
  behaviors: [commonBehavior],
  pageLifetimes: {
    show() {
      this.init()
    },
  },
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      observer: 'init',
    },
    showLoginBtn: {
      type: Boolean,
      value: true,
    },
    userInfo: {
      type: Object,
    },
    userId: {
      type: String,
    },
    type: {
      type: String,
    },
    isSelf: {
      type: Boolean,
    },
  },
  data: {
    tabIndex: 0,
    tabList: [{ label: '创建的塘' }, { label: '加入的塘' }],
    userCircleList: [],
    pagination2: {
      pageSize: 10,
      pageIndex: 1,
    },
    localUserInfo: {},
    ...setUrl(),
  },
  methods: {
    init() {
      const isLogin = common.isLogin()
      this.setData({
        isLogin: !this.properties.isSelf || isLogin,
      })
      const { isSelf } = this.properties
      if (isSelf && !isLogin) {
        return
      }
      this.initCircleList()
      this.getCommunityUser()
    },
    getCommunityUser() {
      const { userId, isSelf, type } = this.properties
      getCommunityUser({
        UserId: userId,
      }).then(res => {
        if (res.d.bizCode) {
          this.setData({
            localUserInfo: res.d.data,
          })
          if (isSelf || type === 'userCenter') {
            const { CollectionCount, LikeCount, SubscriptionCount } = res.d.data

            const lastUserCount = wx.getStorageSync('currentUserCount')
            this.setData({
              addCount: {
                CollectionCount: Math.max(CollectionCount - lastUserCount.CollectionCount, 0),
                LikeCount: Math.max(LikeCount - lastUserCount.LikeCount, 0),
                SubscriptionCount: Math.max(SubscriptionCount - lastUserCount.SubscriptionCount, 0),
              },
            })
            wx.setStorage({
              key: 'currentUserCount',
              data: { CollectionCount, LikeCount, SubscriptionCount },
            })
          }
          this.triggerEvent('getUser', res.d.data)
        }
      })
    },
    initCircleList() {
      this.data.pagination2.pageIndex = 1
      this.getUserCircleList(true)
    },
    /* 用户塘*/
    getUserCircleList(clearList) {
      const { userId } = this.properties
      const {
        tabIndex,
        userCircleList,
        pagination2: { pageIndex, pageSize },
        creatCircleUrl,
        circleDetailUrl,
      } = this.data
      const api = tabIndex === 0 ? getCreatedCircle : getJoinCircle
      api({ pageSize, pageIndex, UserId: userId }).then(res => {
        if (res?.d?.data) {
          const currentList = clearList ? [] : userCircleList
          const addList = res.d.data?.map(n => ({
            ...n,
            url: n.AuditStatus !== 1 ? `${creatCircleUrl}${n.Id}&status=${n.AuditStatus}` : `${circleDetailUrl}${n.Id}`,
            Background: /sp_mall/.test(n?.Background) ? n?.Background : `sp_mall/${n?.Background}`,
          }))
          this.setData({
            isUserCircleAllLoaded: addList.length < pageSize,
            userCircleList: currentList.concat(addList),
          })
        }
      })
    },
    getMoreUserCircleList() {
      if (!this.data.isUserCircleAllLoaded) {
        this.data.pagination2.pageIndex += 1
        this.getUserCircleList()
      }
    },
    changeTab(e) {
      this.setData({
        tabIndex: e.detail,
      })
      this.data.pagination2.pageIndex = 1
      this.getUserCircleList(true)
    },
    gotoLoginPage() {
      wxMinLoginOut({}).then(res => {
        if (res.m === 1) {
          common.removeCookie(siteCommon.Cookie_TokenName)
          common.removeCookie(siteCommon.Cookie_UidName)
          common.removeCookie(siteCommon.Cookie_WxOpenIDName) //清除所有的wxopenid
          common.removeCookie(siteCommon.Cookie_Mobile)
          common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
          common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
          common.goAuthPage('')
        }
      })
    },
  },
})

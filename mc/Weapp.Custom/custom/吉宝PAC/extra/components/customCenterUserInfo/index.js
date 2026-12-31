import { getUserAndMallCard2 } from '../../apis/common.js'
import { getMyCouponCount, getMemberTagByUserID, getUserTagList} from '../../apis/user'
import baseBehavior from '../../../utils/behavior/baseBehavior' 
import commonBehavior from '../commonBehavior'
import {getPageUrl} from '../../extraUtils/extraUtils'
import common from '../../../utils/common.js'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
Component({
  behaviors: [baseBehavior, commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    isLogin: {
      type: Boolean,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    ...getPageUrl([
      {
        pre: 'user',
        next: 'Point/List',
        name: 'pointList',
      },
      {
        pre: 'user',
        next: 'info',
        name: 'info',
      },
      {
        pre: 'coupon',
        next: '',
        name: 'coupon',
      },
    ]),
    userInfo:{},
    // 微信模板消息数据配置
    subscribeMessageConfig: [
      {
        msgkey: 503,
        template: null,
      },
    ],
    
  },
  observers: {
    isLogin (value) {
      if(value) {
        this.getUserMallAndCard()
        this.getMyCouponCount()
        this.getMemberTagByUserID()
      }
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    getMemberTagByUserID () {
      Promise.all([getDataByTemplate( 'userCenterConfig', 'neighborhoodtag',  ['icon', 'tagId'],  true), getMemberTagByUserID()]).then(async ([res, tagRes]) => {
        const {MemberTagList} = tagRes.d.data
        const {list} = res || {}
        const tagList = list.filter(item => {
          return MemberTagList.some(tag => tag.ID === +item.tagId)
        })
        if(tagList?.length > 0 ) {
          this.setData({
            tagList,
          })
          return
        }
        const biTagRes = await getUserTagList({group:false})
        const {data: biTagList} = biTagRes.d
        const biTagFilterList  = list.filter(item => {
          return biTagList.some(tag => tag.tag_name === item.tagId)
        })
        if(biTagFilterList?.length > 0 ) {
          this.setData({
            tagList: biTagFilterList,
          })
        }

      })
    },
    getMyCouponCount () {
      getMyCouponCount({
        SearchType: 1,
      }).then(res => {
        if (res.m !== 1) {
          return
        }
        this.setData({
          couponCount: String(res.d),
        })
      })
    },
    getUserMallAndCard () {
      getUserAndMallCard2().then(res => {
        if(res.d){
          this.setData({
            userInfo: res.d,
          })
        }
      })
    },
    gotoUserInfo () {
      if (common.isLogin()) {
        const { domain, mallId } = getApp().globalData
        const url = `${domain}a/user/${mallId}/Info`
        common.goRoutePage(url)
      } else {
        common.goAuthPage(this.pageUrl)
      }
    },
  
  },
})

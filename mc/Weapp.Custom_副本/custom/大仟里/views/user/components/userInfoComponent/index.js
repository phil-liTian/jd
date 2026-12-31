import {getNoticeFavoriteAndCheckinCount, getUserAndMallCard} from '../../../../extra/apis/user'
import common from '../../../../utils/common'
import commonBehavior from '../../../../extra/components/commonBehavior'
import {thousandSeparator} from '../../../../extra/extraUtils/extraUtils'
import getDataByTemplate from '../../../../extra/extraUtils/getDataByTemplate2'
import {getUserTagList } from  '../../../../extra/apis/customV3'
import {getDetail } from  '../../../../extra/apis/article'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  observers: {
    isLogin (value) {
      if(value) {
        this.init()
        this.getTag()
      }
    },
  },
  data: {
    ...(function (){
      const {domain,mallId} = getApp().globalData
      return {
        showTag: false,
        infoUrl: `${domain}a/user/${mallId}/Info`,
        pointListUrl: `${domain}a/user/${mallId}/Point/List`,
      }
    }()),
  },
  methods: {
    closePopup () {
      this.setData({
        showTag: false,
      })
    },
    showTagHandler ({currentTarget: {dataset: {item}}}){
      this.setData({
        currentTag: item,
        showTag: true,
      })
      this.getArticleContent(item.articleId)
    },
    getArticleContent (articleId) {
      getDetail({id: articleId}).then(res => {
        this.setData({
          content: res.d.c,
        })
      })
    },
    getTag () {
      Promise.all([getDataByTemplate( 'userTagConfig', 'tagListConfig',  ['color', 'articleId', 'textColor'],  true), getUserTagList({group:false})]).then( ([res, tagRes]) => {
        const {data: biTagList} = tagRes.d
        const tagList = res?.list?.filter(item => {
          return biTagList.some(tag => tag.tag_name === item.name)
        })
        this.setData({
          tagList,
        })
      })
    },
    openQrCode () {
      this.triggerEvent('openQrCode')

    },
    gotoLogin () {
      this.triggerEvent('login')
    },
    checkIn () {
      this.triggerEvent('checkIn')

    },
    getNoticeFavoriteAndCheckinCount () {
      getNoticeFavoriteAndCheckinCount().then(res => {
        if(!res.d) {
          return
        }
        const {checkinCount} = res.d
        this.setData({
          checkinCount,
        })
      })
    },
    init (){
      this.getNoticeFavoriteAndCheckinCount()
      getUserAndMallCard().then(res => {
        if(!res.d) {
          return
        }
        const {CardPhoto, Bonus, ...rest} = res.d
        this.setData({
          userInfo: {
            ...rest,
            Bonus: Bonus ? thousandSeparator(Bonus): 0,
            CardPhoto: common.formatImgUrl(CardPhoto,614,62),
          },
        })
      })
    },
  },
})

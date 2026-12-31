import {getUserAndMallCard2} from '../../apis/common'
import {getUnReadMessageCount} from '../../apis/user'
import common from '../../../utils/common'
import {getPageObj,getPageUrl} from '../../extraUtils/extraUtils'
import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  pageLifetimes: {
    show (){
      if(common.isLogin()) {
        this.init()
      }
    },
  },
  observers: {
    isLogin (value){
      if(value){
        this.init()
      }
    },
  },
  data: {
    ...getPageUrl([
      {
        pre: 'user',
        next: 'center',
        name: 'center',
      },  {
        pre: 'user',
        next: 'Notice/List',
        name: 'noticeList',
      }, {
        pre: 'user',
        next: 'Point/List',
        name: 'pointList',
      },
    ]),
  },
  methods: {
    init () {
      this.getUserAndMallCard()
      this.getUnReadMessageCount()
    },
    getUnReadMessageCount () {
      getUnReadMessageCount().then(res => {
        this.setData({
          messageCount: res.d?.count,
        })
      })
    },
    goAuthPage () {
      common.goAuthPage(getPageObj(0).pageUrl)
    },
    getUserAndMallCard (){
      getUserAndMallCard2().then(res => {
        if(res.d){
          this.setData({
            userInfo: res.d,
          })
        }
      })
    },
  },
})

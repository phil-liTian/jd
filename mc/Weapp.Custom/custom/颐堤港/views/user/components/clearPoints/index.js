import baseBehavior from'../../../../utils/behavior/baseBehavior.js'
import {getSubscribeMessageAuth, isLogin,dateFormat} from '../../../../utils/common'
import {getRect, thousandSeparator} from '../../../../extra/extraUtils/extraUtils'
import {queryCleanupBonus} from './api'
import commonBehavior from '../../../../extra/components/commonBehavior'
import {bindActivityTicketIDList} from '../../../../extra/apis/activity'
Component({
  behaviors: [baseBehavior,commonBehavior],
  properties: {
    config: {
      type: Object,
      observer (value) {
        if(value?.show && isLogin()) {
          this.setData({
            isLogin: true,
          })
          this.init()
        }else {
          this.setData({
            isLogin: false,
          })
        }
      },
    },
  },
  data: {
    needScroll: true,
    subscribeMessageConfig: [
      {
        msgkey: 601,
        template: null,
      },
    ],
  },

  methods: {
    init (){
      this.getAuth()
      queryCleanupBonus().then(res => {
        if(res.d) {
          const {ExpiredBounsTips} = res.d
          if(!ExpiredBounsTips) {
            return
          }
          const { jifen } = getApp().globalData
          const pointReg = `\\d+${jifen}`
          const timeReg = /\d+年\d+月\d+日/
          const point = ExpiredBounsTips?.match(new RegExp(pointReg))?.[0]?.match(/\d+/)?.[0]
          const time = ExpiredBounsTips?.match(timeReg)?.[0]
          // const expiredTime = new Date(time?.replace(/-|年|月|日/g, '/'))
          this.setData({
            point: thousandSeparator(`${point}`),
            expiredTime: time,
          }, () => {
            this.scrollValidate()
          })
        }

      })
    },
    scrollValidate (){
      Promise.all([getRect(this, '.text'), getRect(this, '.text-inner')]).then(([text, textInner]) => {
        if(!textInner || !text){
          return
        }
        this.setData({
          needScroll: text.width < textInner.width,
        })
      })
    },
    getAuth () {
      getSubscribeMessageAuth({
        msgkey: 601,
      }).then(res => {
        this.setData({
          needAuth: res,
        })
      })
    },
    loop (){
      setTimeout(() => {
        this.getAuth()
      },500)
    },
  },
})

import styleBehavior from '../../behavirs/style'
import common from '../../../../utils/common'
import getDoubleMemberUrl from '../../../../extra/extraUtils/getDoubleMemberUrl'
import commonBehaviors from '../../../../extra/components/commonBehavior'
import { getMallExtentionConfig } from '../../../../extra/apis/common'
import { bingYJMemberCard } from '../../../../extra/apis/user/index'
Component({
  behaviors: [styleBehavior, commonBehaviors],
  properties: {
    level: Number,
  },
  data: { 
    isShow: false,
    isShowProtocol: false,
  },
  observers: {
    isShow (value) {
      if(value) {
        this.getThemeConfig(1)
        this.getRights()
      }
      this.triggerEvent('changeShow', value)
    },
  },
  ready () {
    const {domain, mallId} = getApp().globalData
    this.setData({
      doubleMemberUrl: getDoubleMemberUrl({ opsId: 20048, origin: '820e61', routeType: 'back', callbackUrl: `${domain}a/custom/${mallId}/greenEnergyIndex` ,appName: '绿色能量'}),
    })
  },
  methods: {
    getRights () {
      getMallExtentionConfig({
        ConfigKey: 'YJHJDoubleAgreement',
      }).then(res => {
        if (res.d && res.d.ConfigValue) {
          const configValue = JSON.parse(res.d.ConfigValue)
          const { HJMenberRule, YJMenberRule } = configValue // 宜家协议
          this.getAgree(YJMenberRule, 'yj')
          this.getAgree(HJMenberRule, 'hj')
        } 
      })
    },
    getAgree (id, type) {
      const postData = {
        mallid: getApp().globalData.mallId,
        id,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/content/article/getdetail?_type=3`, postData, {
        successCallback: res => {
          if (type === 'yj') {
            this.setData({
              yjRules: res.d.c,
            })
          } else if (type === 'hj') {
            this.setData({
              hjRules: res.d.c,
            })
          }
        },
      })
    },
    show (){
      this.setData({
        isShow: true,
      })
    },
    close () {
      this.setData({
        isShow: false,
      })
    },
    closeProtocol () {
      this.setData({
        isShowProtocol: false,
      })
    },
    showProtocol ({currentTarget: {dataset: {iconname,key}}}) {
      this.setData({
        modalName: iconname,
        modalContent: this.data[key],
        isShowProtocol: true,
      })
    },
    radioChange ({ currentTarget: { dataset: { name } } }) {
      this.setData({
        [name]: !this.data[name],
      })
    },
    upLevelHandler () {
      bingYJMemberCard({
        AppID: getApp().globalData.mallId,
        AppName: '绿色能量',
      }).then(res => {
        if(res.m === 1){
          setTimeout(() => {
            common.showToast('欢迎加入\n荟聚x宜家联名会员')
          }, 0)
          this.close()
          this.triggerEvent('success')
        }
      })
   
    },
  },

  
})

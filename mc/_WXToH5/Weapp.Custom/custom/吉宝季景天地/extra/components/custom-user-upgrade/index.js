const common = require('../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
   
  },

  /**
   * 组件的初始数据
   */
  data: {
    MemberCardConfigs:[],
    userInfo:{},
    Avatar:'',
    validate:'',
    persent:0,
    Mobile:'',
    isLogin:false,
    MallCardConditionValue:0
  },
  ready() {
    const isLogin =common.isLogin()
    this.setData({
      isLogin
    })
    if (common.isLogin()) {
      this.getUserInfo()
      this.getMemberConfig()
      this.getCardUpCondition()
    }
  },
  /**
   * 组件的方法列表
   */
  methods: {
    gotoUserInfo () {
      if (common.isLogin()) {
         const url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info`
         common.goRoutePage(url)
      } else {
        const pageUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
        common.goAuthPage(this.pageUrl)
      }
    },
    gotoPoints () {
      const url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`
      common.goRoutePage(url)
    },
    getUserInfo () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/GetUserAndMallCard`,postData,{
        successCallback: res => {
          let reg = /^(\d{3})\d{4}(\d{4})$/
          let Mobile = res.d.Mobile;

          Mobile =  Mobile.replace(reg, "$1****$2");
          const Avatar = common.formatImgUrl(res.d.Avatar,112,112,1,100,'png')
         this.setData({
          userInfo:res.d,
          Avatar,
          Mobile
         })
        }
      })
    },
    getMemberConfig () {
      const params = {
        MallId:getApp().globalData.mallId
      }
      common.invokeAPI(`${getApp().globalData.domain}api/memberight/user/getMemberCardConfigsAndPrivilegeStyle`,params,{
        successCallback: res => {
          const MemberCardConfigs = res.d.data.MemberCardConfigs;
          for (const item of MemberCardConfigs) {
            item.Photo = common.formatImgUrl(item.Photo,80,48,1,100,'png')
          }
          console.log('MemberCardConfigs',MemberCardConfigs)
          this.setData({
            MemberCardConfigs
          })
        }
      })
    },
    _addYear (t) {
      console.log('t',t)
      const date = new Date(t)
      const year = date.getFullYear() + 1
      const month = date.getMonth() + 1
      const day = date.getDate()-1
      return year + '.' + month + '.' + day
    },
    getCardUpCondition () {
      const params = {
        MallID:getApp().globalData.mallId
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/User/GetMallCardUpCondition`,params,{
        successCallback: res => {
          const GradeChangeTime = res.d.GradeChangeTime;
          if (GradeChangeTime) {
            let validate = common.dateFormat(GradeChangeTime,'yyyy.MM.dd')
            console.log('validate',validate)
            const validates = this._addYear(GradeChangeTime.replace(/\./g,'/'))
            this.setData({
              validate:validates
            })
          }
          const GradeConditionList = res.d.GradeConditionList;
          if (GradeConditionList && GradeConditionList.length > 0) {
            const max = Math.max.apply(
              Math,
              GradeConditionList.map(function(o) {
                return o.ConditionNumberValue
              }),
            )
            console.log('max', max)
            const index = GradeConditionList.findIndex(ele => ele.ConditionNumberValue == max)
            console.log('index', index)

            const ConditionValue = GradeConditionList[index].ConditionNumberValue //条件金额
            const MallCardConditionValue = GradeConditionList[index].CurrentValue //消费金额
            let persent = (MallCardConditionValue / ConditionValue) * 100
            console.log('persent',persent)
            this.setData({
              MallCardConditionValue,
              persent
            })
          }
        }
      })
    }
  },
})

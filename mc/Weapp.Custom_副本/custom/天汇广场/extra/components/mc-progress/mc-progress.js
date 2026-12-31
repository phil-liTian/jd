// components/mc-canlender_xtd/mc-canlender_xtd.js
const common = require('../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    condition:{},
    deGradeConditionValue:0,
    deGradeConsumeValue:0,
    deNeedConsume:0,
    deProgress:0,
    upProgress:0, //升级进度
    upNeedConsume:0, //升级还需要消费
    upGradeConditionValue:0,   //升级需要的条件金额
    upGradeConsumeValue:0,    //升级已经消费的金额
    showSaveCondition:false  //是否显示保级条件
  },

  /**
   * 组件的方法列表
   */
  methods: {
    _addYear (t) {
      const date = new Date(t)
      const year = date.getFullYear() + 1
      const month = date.getMonth() + 1
      const day = date.getDate()
      return year + '年' + month + '月' + day +'日'
    },
    async getCardupCondition() {
      var data = {
        MallID: getApp().globalData.mallId,
      }
      var params = {
        MallId: getApp().globalData.mallId,
      }
      const res = await common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetUserAndMallCard`, params)
      let RegisterTime = common.dateFormat(res.d.RegisterTime, 'yyyy/M/d')
      const regiTime = this._addYear(RegisterTime)
      console.log('regiTime',regiTime)

      common.invokeAPI(getApp().globalData.domain + 'api/user/User/GetMallCardUpConditionV2', data, {
        successCallback:(res) => {
          let condition = res.d;
        
          let GradeConditionList = condition.GradeConditionList
          let GradingGradeConditionList = condition.GradingGradeConditionList
          if (GradingGradeConditionList && GradingGradeConditionList.length > 0) {
            this.setData({
              showSaveCondition:true
            })
          } else {
            this.setData({
              showSaveCondition:false
            })
          }

          if (!common.isNullOrEmpty(condition)) {
            if (condition.GradeChangeTime) {
              const GradeChangeTime = this._addYear(condition.GradeChangeTime.replace(/-/g,'/'))
              condition.GradeChangeTime = GradeChangeTime;
            } else {
              condition.GradeChangeTime  = regiTime
            }
          }
          // 升级需要的条件金额
          if (GradeConditionList && GradeConditionList.length > 0) {
            const max = Math.max.apply(
              Math,
              GradeConditionList.map(function(o) {
                return o.ConditionNumberValue
              }),
            )
            const upGradeindex = GradeConditionList.findIndex(ele => ele.ConditionNumberValue == max)
            const upGradeConditionValue = GradeConditionList[upGradeindex].ConditionNumberValue
            const upGradeConsumeValue = GradeConditionList[upGradeindex].CurrentValue
            const upNeedConsume = (upGradeConditionValue - upGradeConsumeValue).toFixed(2)
            const upProgress = (upGradeConsumeValue / upGradeConditionValue) * 100
            this.setData({
              upProgress,
              upGradeConditionValue,
              upGradeConsumeValue,
              upNeedConsume,
            })
          }
        
          // 保级需要条件
            if (GradingGradeConditionList && GradingGradeConditionList.length > 0) {
              const max2 =  Math.max.apply(
                Math,
                GradingGradeConditionList.map(function(o) {
                  return o.ConditionNumberValue
                }),
              )
              const deGradeindex = GradingGradeConditionList.findIndex(ele => ele.ConditionNumberValue == max2)
              
              console.log('deGradeindex',deGradeindex)
    
              const deGradeConditionValue = GradingGradeConditionList[deGradeindex].ConditionNumberValue
              const deGradeConsumeValue = GradingGradeConditionList[deGradeindex].CurrentValue
              const deNeedConsume = (deGradeConditionValue - deGradeConsumeValue).toFixed(2)
              const deProgress = (deGradeConsumeValue / deGradeConditionValue) * 100
              this.setData({
                deGradeConditionValue,
                deGradeConsumeValue,
                deNeedConsume,
                deProgress,
              })
            }
          this.setData({
            condition,
          })
        },
        errorCallback(err) {},
      })
    },

    queryGradeConditions: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/QueryMcMemberDemotionCondition', postData, {
        successCallback: function(res) {
          let result = res.d
          if (res.d != null) {
            console.log('有数据')
            const MallCardPreDeDetailList = result.MallCardPreDeDetailList
            const max = Math.max.apply(
              Math,
              MallCardPreDeDetailList.map(function(o) {
                return o.ConditionValue
              }),
            )
            const index = MallCardPreDeDetailList.findIndex(ele => ele.ConditionValue == max)
            console.log('index', index)

            const deGradeConditionValue = MallCardPreDeDetailList[index].ConditionValue //条件金额
            const deGradeConsumeValue = MallCardPreDeDetailList[index].MallCardConditionValue //消费金额
          
            const deNeedConsume = (deGradeConditionValue - deGradeConsumeValue).toFixed(2)
            const deProgress = (deGradeConsumeValue / deGradeConditionValue) * 100
            self.setData({
              deGradeConditionValue,
              deGradeConsumeValue,
              deNeedConsume,
              deProgress
            })
          } else {
            console.log('无保级数据')
            self.setData({
              hasSaveCondition:false
            })
          }
        },
        errorCallback: function(res) {
          self.setData({
            hasSaveCondition:false
          })
        },
      })
    },
  },
  ready() {
    this.getCardupCondition()
    // this.queryGradeConditions()
  },
})

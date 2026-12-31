// views/consumeAssistant/components/raiders/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js');

Component({
  properties: {
    mallId: {
      type: String,
      value: ''
    },
    message:{
       type: Object,
       value:{
         ui:{
          mcObj:{

          }
         }
       },
       observer (newVal, oldVal) {
        if(newVal.ui){
          this.handleMessageObj(newVal.ui?.mcObj?.ruleConfig)
        }
      }
    }
  },

  data: {
    //切换tab
    curtab: 0,
    tabs: ['升级', '保级'],
    relegation: {
      //当前卡等级
      CardTitle: '',
      //升降级规则
      ruleList: [],
    },
    //升级条件
    condition: {},
    //是否显示tab
    isshowtab: false,
    //swiper
    currentIndex: 0,
    //升级条件个数
    laynum: null,
    //是否第一次绘制
    isfirst: true,
    //是否展示升级圆环和规则
    isshowcondition:true,
  },

  lifetimes: {
    attached: function() {
      // 在组件实例进入页面节点树时执行
      // this.getUserAndMallCard();
    },
    detached: function() {
      // 在组件实例被从页面节点树移除时执行
    },
  },

  methods: {
    handleMessageObj(ruleConfig) {
      let relegation = this.data.relegation
      relegation.CardTitle = this.data.message.ui.mcObj.cardTitle
      this.setData({
        relegation
      })
      this.getMallCardUpCondition({ d: ruleConfig.gradeMarginConditionCModel })
    },
    //判断用户是否开卡
    getUserAndMallCard() {
      let self = this;
      var postData = {
        MallId: this.data.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetUserAndMallCard', postData, {
        successCallback: function (res) {
          if (res.d !== null) {
            let info = res.d;
            if (info.SyncState != 2) {
              var redirect = this.pageUrl;
              var obcUrl = this.domain + "a/user/" + this.data.mallId + "/obc?redirectUrl=" + encodeURIComponent(redirect);
              common.goRoutePage(obcUrl, "redirectTo");
            } else {
              let relegation = self.data.relegation
              relegation.CardTitle = res.d.CardTitle
              // self.getGradeChangeRuleList()
              self.getMallCardUpCondition()

              self.setData({
                relegation
              })
            }

          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    },

    // 绘制圆形进度条方法
    run(id, c, w, h, gradient1, gradient2, idx, pageidx) {
      let that = this;
      var num = (2 * Math.PI / 100 * c) - 0.5 * Math.PI;

      // 设置渐变
      let ctx2 = that.data.ctx2
      var gradient = ctx2.createLinearGradient(200, 100, 100, 200);
      gradient.addColorStop("0", gradient1);
      gradient.addColorStop("1", gradient2);

      //会员圆环进度条
      ctx2.setLineWidth(8.1);
      ctx2.setStrokeStyle(gradient);
      ctx2.setLineCap('round')
      ctx2.beginPath();
      ctx2.arc(w, h, w - 4, -0.5 * Math.PI, num);
      ctx2.stroke();

      //将canvas转为img
      ctx2.draw(false, () => {
        wx.canvasToTempFilePath({
          canvasId: id,
          success: (res) => {
            const cnum = idx % 6
            const cpage = pageidx
            that.setData({
              ['condition.LayerConditionList[' + cpage + '][' + cnum + '].canvasUrl']: res.tempFilePath,
            })
            console.log('---------------tempFilePath', res.tempFilePath)
          },
        })
      })
    },

    /**
     * id----------------canvas画板id
     * time--------------画图动画执行的时间  
     */
    draw(id, percent, animTime, gradient1, gradient2, i, pageidx) {
      var that = this;
      const ctx2 = wx.createCanvasContext(id, that);
      if (percent == 0) return
      that.setData({
        ctx2
      });
      var time = animTime / percent;
      wx.createSelectorQuery().in(this).select('#' + id).boundingClientRect((rect) => { //监听canvas的宽高
        var w = parseInt(rect.width / 2); //获取canvas宽的的一半
        var h = parseInt(rect.height / 2); //获取canvas高的一半，
        that.run(id, percent, w, h, gradient1, gradient2, i, pageidx);
      }).exec();
    },

    //切换tab
    changetab(e) {
      let curidx = e.currentTarget.dataset.index
      let condition = this.data.condition
      let currentIndex = this.data.currentIndex
      let laynum = this.data.laynum
      let assortArr = []
      let sortedArr = []
      wx.showLoading({
        title: '加载中...',
        mask: true,
      })

      //保级tab时获取降级规则
      if (curidx == 0) {
        if (!common.isNullOrEmpty(condition.GradeConditionList) && common.isNullOrEmpty(condition.GradeConditionListAnd)) {
          //只有或关系
          condition.ConditionList = condition.GradeConditionList
          condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
          laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
        } else if (common.isNullOrEmpty(condition.GradeConditionList) && !common.isNullOrEmpty(condition.GradeConditionListAnd)) {
          //只有且关系
          condition.GradeConditionListAnd.map((citem) => {
            this.docondition(citem)
          })

          condition.GradeConditionListAnd.forEach((item) => {
            assortArr.push(...item)
          })
          condition.ConditionList = []
          condition.LayerConditionList = this.grouparr(assortArr, 6)
          laynum = assortArr.length >= 6 ? 5 : (assortArr.length - 1)
        } else if (!common.isNullOrEmpty(condition.GradeConditionList) && !common.isNullOrEmpty(condition.GradeConditionListAnd)) {
          //或关系&且关系
          condition.GradeConditionListAnd.map((citem) => {
            this.docondition(citem)
          })

          condition.GradeConditionListAnd.forEach((item) => {
            assortArr.push(...item)
          })
          sortedArr.push(...condition.GradeConditionList, ...assortArr)
          condition.ConditionList = condition.GradeConditionList
          condition.LayerConditionList = this.grouparr(sortedArr, 6)
          laynum = sortedArr.length >= 6 ? 5 : (sortedArr.length - 1)
        }

      } else {
        if (condition.GradingGradeConditionList && condition.GradingGradeConditionList.length > 0) {
          condition.ConditionList = condition.GradingGradeConditionList
          laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
          this.docondition(condition.ConditionList);
          condition.LayerConditionList = []
          this.drawcircle(condition.ConditionList, 0);
          condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
          
          currentIndex = 0
        } else {
          condition.ConditionList = []
          condition.LayerConditionList = []
        }
      }

      this.setData({
        curtab: curidx,
        condition,
        currentIndex,
        laynum
      })
      wx.hideLoading()
    },

    //升降级规则
    getGradeChangeRuleList() {
      
    },

    //数组分组适配滚屏数据/6个一组
    grouparr(data, num) {
      let result = []
      for (let i = 0; i < data.length; i += num) {
        result.push(data.slice(i, i + num))
      }
      return result
    },

    //滚图
    swiperChange: function (e) {
      let currentIndex = e.detail.current
      let condition = this.data.condition
      let LayerConditionList = condition.LayerConditionList
      let laynum = this.data.laynum
      let isfirst = this.data.isfirst

      //避免重复绘制canvas
      if (isfirst) {
        this.drawcircle(LayerConditionList[currentIndex], currentIndex)
        isfirst = false
      }

      //升级条件个数来显示最内层圆环
      laynum = LayerConditionList[currentIndex].length >= 6 ? 5 : (LayerConditionList[currentIndex].length - 1)

      this.setData({
        currentIndex,
        condition,
        laynum,
        isfirst
      })
    },

    //升级到下一个等级条件
    getMallCardUpCondition(res) {
      let self = this
//       common.invokeAPI(api.ApiRootUrl_User + 'User/GetMallCardUpCondition', { MallID: this.data.mallId }, {
//         successCallback: function (res) {
//           let condition = res.d;
//           let LayerConditionList = []
//           let GradeConditionList = condition.GradeConditionList
//           let GradeConditionListAnd = condition.GradeConditionListAnd
//           let GradingGradeConditionList = condition.GradingGradeConditionList
//           let isshowcondition = self.data.isshowcondition
//           let curtab = self.data.curtab
//           let currentIndex = self.data.currentIndex
//           let laynum = self.data.laynum
//           let assortArr = []
//           let sortedArr = []
//           //默认优先展示升级数
//           if (GradeConditionList && GradeConditionList.length > 0 || GradeConditionListAnd && GradeConditionListAnd.length > 0) {
//             //升级规则中的或关系
//             if (GradeConditionList && GradeConditionList.length > 0) {
//               self.docondition(GradeConditionList);
//               condition.ConditionList = GradeConditionList
//             }

//             //升级规则中的且关系（数据是双层数组嵌套）
//             if (GradeConditionListAnd && GradeConditionListAnd.length > 0) {
//               condition.ConditionListAnd = GradeConditionListAnd
//               GradeConditionListAnd.map((citem) => {
//                 self.docondition(citem)
//               })

//               GradeConditionListAnd.forEach((item) => {
//                 assortArr.push(...item)
//               })
//             }

//             //绘制圆环
//             if (GradeConditionList && GradeConditionList.length > 0 && common.isNullOrEmpty(GradeConditionListAnd)) {
//               self.drawcircle(GradeConditionList, currentIndex);
//               condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
//             } else if (GradeConditionListAnd && GradeConditionListAnd.length > 0 && common.isNullOrEmpty(GradeConditionList)) {
//               self.drawcircle(assortArr, currentIndex)
//               condition.LayerConditionList = self.grouparr(assortArr, 6)
//             } else if (GradeConditionList && GradeConditionList.length > 0 && GradeConditionListAnd && GradeConditionListAnd.length > 0) {
//               //展示圆环的数据是或关系和且关系的组合
//               sortedArr.push(...condition.ConditionList, ...assortArr)
//               condition.LayerConditionList = self.grouparr(sortedArr, 6)
//               self.drawcircle(sortedArr, currentIndex)
//             }
//           } else {
//             //如果只有降级规则时,降级开关关闭则即使有降级数据都不展示
//             if (GradingGradeConditionList && GradingGradeConditionList.length > 0) {
//               self.docondition(GradingGradeConditionList);
//               self.drawcircle(GradingGradeConditionList, currentIndex);
// condition.ConditionList = GradingGradeConditionList
//               condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
//               curtab = 1
//               isshowcondition=condition.IsCardAutoDegrade
//             }
//           }

//           //升级条件数据或降级条件数据有一个有数据 不显示tab；只有都有数据时才显示tab
//           let isshowtab = self.data.isshowtab
//           if ((GradeConditionList && GradeConditionList.length > 0 || GradeConditionListAnd && GradeConditionListAnd.length > 0) && (GradingGradeConditionList && GradingGradeConditionList.length > 0)) {
//             isshowtab = true
//           } else {
//             isshowtab = false
//           }

//           //卡等级变更时间
//           if (!common.isNullOrEmpty(condition)) {
//             if (condition.GradeChangeTime) {
//               condition.GradeChangeTime = common.dateFormat(condition.GradeChangeTime, 'yyyy年MM月dd日');
//             }
//           }

//           //升级条件个数来显示最内层圆环
//           if (condition.ConditionList && common.isNullOrEmpty(condition.ConditionListAnd)) {
//             laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
//           } else if (condition.ConditionListAnd && common.isNullOrEmpty(condition.ConditionList)) {
//             laynum = assortArr.length >= 6 ? 5 : (assortArr.length - 1)
//           } else if (condition.ConditionList && condition.ConditionListAnd) {
//             laynum = sortedArr.length >= 6 ? 5 : (sortedArr.length - 1)
//           }
//           self.setData({
//             isshowcondition,
//             condition,
//             isshowtab,
//             curtab,
//             laynum
//           })
//         },
//       })

            let condition = res.d;
            let LayerConditionList = []
            let GradeConditionList = condition.GradeConditionList
            let GradeConditionListAnd = condition.GradeConditionListAnd
            let GradingGradeConditionList = condition.GradingGradeConditionList
            let isshowcondition = self.data.isshowcondition
            let curtab = self.data.curtab
            let currentIndex = self.data.currentIndex
            let laynum = self.data.laynum
            let assortArr = []
            let sortedArr = []
            //默认优先展示升级数
            if (GradeConditionList && GradeConditionList.length > 0 || GradeConditionListAnd && GradeConditionListAnd.length > 0) {
              //升级规则中的或关系
              if (GradeConditionList && GradeConditionList.length > 0) {
                self.docondition(GradeConditionList);
                condition.ConditionList = GradeConditionList
              }
  
              //升级规则中的且关系（数据是双层数组嵌套）
              if (GradeConditionListAnd && GradeConditionListAnd.length > 0) {
                condition.ConditionListAnd = GradeConditionListAnd
                GradeConditionListAnd.map((citem) => {
                  self.docondition(citem)
                })
  
                GradeConditionListAnd.forEach((item) => {
                  assortArr.push(...item)
                })
              }
  
              //绘制圆环
              if (GradeConditionList && GradeConditionList.length > 0 && common.isNullOrEmpty(GradeConditionListAnd)) {
                self.drawcircle(GradeConditionList, currentIndex);
                condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
              } else if (GradeConditionListAnd && GradeConditionListAnd.length > 0 && common.isNullOrEmpty(GradeConditionList)) {
                self.drawcircle(assortArr, currentIndex)
                condition.LayerConditionList = self.grouparr(assortArr, 6)
              } else if (GradeConditionList && GradeConditionList.length > 0 && GradeConditionListAnd && GradeConditionListAnd.length > 0) {
                //展示圆环的数据是或关系和且关系的组合
                sortedArr.push(...condition.ConditionList, ...assortArr)
                condition.LayerConditionList = self.grouparr(sortedArr, 6)
                self.drawcircle(sortedArr, currentIndex)
              }
            } else {
              //如果只有降级规则时,降级开关关闭则即使有降级数据都不展示
              if (GradingGradeConditionList && GradingGradeConditionList.length > 0) {
                self.docondition(GradingGradeConditionList);
                self.drawcircle(GradingGradeConditionList, currentIndex);
  condition.ConditionList = GradingGradeConditionList
                condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
                curtab = 1
                isshowcondition=condition.IsCardAutoDegrade
              }
            }
  
            //升级条件数据或降级条件数据有一个有数据 不显示tab；只有都有数据时才显示tab
            let isshowtab = self.data.isshowtab
            if ((GradeConditionList && GradeConditionList.length > 0 || GradeConditionListAnd && GradeConditionListAnd.length > 0) && (GradingGradeConditionList && GradingGradeConditionList.length > 0)) {
              isshowtab = true
            } else {
              isshowtab = false
            }
  
            //卡等级变更时间
            if (!common.isNullOrEmpty(condition)) {
              if (condition.GradeChangeTime) {
                condition.GradeChangeTime = common.dateFormat(condition.GradeChangeTime, 'yyyy年MM月dd日');
              }
            }
  
            //升级条件个数来显示最内层圆环
            if (condition.ConditionList && common.isNullOrEmpty(condition.ConditionListAnd)) {
              laynum = condition.ConditionList.length >= 6 ? 5 : (condition.ConditionList.length - 1)
            } else if (condition.ConditionListAnd && common.isNullOrEmpty(condition.ConditionList)) {
              laynum = assortArr.length >= 6 ? 5 : (assortArr.length - 1)
            } else if (condition.ConditionList && condition.ConditionListAnd) {
              laynum = sortedArr.length >= 6 ? 5 : (sortedArr.length - 1)
            }
            self.setData({
              isshowcondition,
              condition,
              isshowtab,
              curtab,
              laynum
            })

    },

    //处理升降级数据
    docondition(data) {
      data.forEach((item, i) => {
        //截取数字部分
        let m = item.ConditionValue.match(/\d+(.\d+)?/g)
        item.number = m[0]

        let a = item.ConditionValue.indexOf(m[0])
        let b = m[0].length

        //截取单位
        let start = a + b
        let u = item.ConditionValue.substring(start)
        item.unit = u

        //进度太小了画不出来
        let l = (item.ProgressRate / 360) * 100
        item.ProgressRatenew = (2 > l && l != 0) ? 1.5 : l
      })
    },

    //初始化圆环进度条
    drawcircle(data, pageidx) {
      data.forEach((item, i) => {
        switch (i) {
          case 0:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f6a424', '#fd7c29', i, pageidx);
            }, 300)
            break;
          case 1:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f6b446', '#fc8a4b', i, pageidx);
            }, 600)
            break;
          case 2:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f8c471', '#fda575', i, pageidx);
            }, 900)
            break;
          case 3:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#fad69c', '#fdc69f', i, pageidx);
            }, 1200)
            break;
          case 4:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#fbe0b3', '#fed1b4', i, pageidx);
            }, 1500)
            break;
          case 5:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f9ebd1', '#fde0ce', i, pageidx);
            }, 1800)
            break;
        }
      })
    },
  }
})

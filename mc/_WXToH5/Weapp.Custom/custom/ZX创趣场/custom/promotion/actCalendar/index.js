const master = require("../../../utils/app/master.js")
const common = require("../../../utils/common.js")
const api = require("../../../utils/config/api.js")
const dateFormat = require("../../../utils/dateFormat.js")
const $SiteDomain = "a/hui/"

Page(
  master.build({
    data: {
      currentData: [],
      timeType: 0,
      mallId: getApp().globalData.mallId,
      type: 1,
      pageIndex: 1,
      pageSize: 10,
      dateList: [],
      curDate: dateFormat.formatDate(new Date(), "YYYY-M-DD"),
    },

    onLoad() {
      this.initDateList()
      this.getCurrentData()
    },

    loadMore() {
      if (this.data.finished) {
        return false
      }
      this.setData(
        {
          pageIndex: ++this.data.pageIndex,
        },
        () => {
          this.getCurrentData()
        },
      )
    },

    /**
     * 获取当前正常活动优惠数据
     */
    getCurrentData: function() {
      var that = this
      const { activeValue, curDate } = this.data
      var postData = {
        MallID: that.data.mallId,
        Type: that.data.type,
        pageIndex: that.data.pageIndex,
        pageSize: that.data.pageSize,
        dataType: activeValue,
        orderField: 1,
      }

      if (curDate) {
        postData.StartDate = curDate
        postData.EndDate = curDate
      }

      let timeType = this.data.timeType
      if (timeType == 6) {
        postData.timeType = timeType
        postData.StartDate = this.data.startDate
        postData.EndDate = this.data.endDate
      }

      // if (!that.data.hasCurrentData) {
      //   that.getLastData()
      //   return false
      // }

      that.setData({
        loading: false,
      })
      wx.showLoading({
        mask: true,
        title: "加载中...",
      })

      // common.invokeAPI(
      //   api.ApiRootUrl_Hui_Promotion + "GetProIndexList",
      //   postData,
      //   {
      // getApp().globalData.domain_hui
        common.invokeAPI( 'https://huiapi.mallcoo.cn/' + 'Customized/GetZXActList', postData, {
          successCallback: function(res) {
            wx.hideLoading()
            let _PromotionModelList = res.d.PromotionModelList
            if (res.d.ActItems) {
              _PromotionModelList = res.d.ActItems
            }

            if (_PromotionModelList) {
              const result = _PromotionModelList
              var type = res.d.PromotionDisplayStyle
              var list = that.data.currentData.concat(
                that.formatResultData(result, type),
              )
              if (_PromotionModelList.length < that.data.pageSize) {
                that.setData({
                  finished: true,
                })
              }
              that.setData({
                currentData: list,
              })
            }

            // if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            //   var result = res.d.PromotionModelList //数据
            //   var type = res.d.PromotionDisplayStyle //列表类型
            //   var displayClassName = that.typeToClassName(type)
            //   var list = that.data.currentData.concat(that.formatResultData(result, type))
            //   var flag, loadTips

            //   if (result.length < that.data.pageSize) {
            //     flag = false
            //     loadTips = '以上为全部'
            //     that.setData({
            //       hasCurrentData: false,
            //     })

            //     // 需要加载往期数据
            //     if (that.data.hasShowLastData) {
            //       flag = true
            //       loadTips = '正在加载中'
            //     }
            //   } else {
            //     flag = true
            //     loadTips = '正在加载中'
            //   }

            //   if (that.data.hasCurrentData) {
            //     var pageIndex = ++that.data.pageIndex
            //   } else {
            //     var pageIndex = 1
            //     that.setData({
            //       pageIndex: pageIndex,
            //     })

            //     if (that.data.hasShowLastData) {
            //       that.getCurrentData()
            //     }
            //   }

            //   that.setData({
            //     listStyleType: type,
            //     listClassName: displayClassName,
            //     currentData: list,
            //     pageIndex: pageIndex,
            //     loading: flag,
            //     loadText: loadTips,
            //     triggred: false,
            //   })
            // } else {
            //   that.setData({
            //     hasCurrentData: false,
            //     triggred: false,
            //   })
            //   //需要展示往期数据
            //   if (that.data.hasShowLastData) {
            //     that.getCurrentData()
            //   } else {
            //     that.setData({
            //       hasLoadingText: false,
            //     })
            //   }
            // }
          },
          errorCallback: function(res) {
            wx.hideLoading()
            console.log("errorCallback = " + JSON.stringify(res))
            that.setData({
              triggred: false,
            })
          },
          completeCallback: function(res) {
            wx.hideLoading()
          },
        },
      )
    },

    /**
     * formatResultData
     */

    formatResultData: function(result, type) {
      var that = this
      result.forEach(function(item) {
        // 调整跳转链接
        if (that.data.type == 1) {
          if (item.Version == 2) {
            item.hrefUrl =
              that.domain +
              $SiteDomain +
              that.data.mallId +
              "/activity/detailV2?id=" +
              item.ID
          } else {
            item.hrefUrl =
              that.domain +
              $SiteDomain +
              that.data.mallId +
              "/activity/detail?id=" +
              item.ID
          }
        } else {
          item.hrefUrl =
            that.domain +
            $SiteDomain +
            that.data.mallId +
            "/promotion/detail?id=" +
            item.ID
        }
        if (item.Avatars && item.Avatars.length > 0) {
          for (var n in item.Avatars) {
            if (common.isNullOrEmpty(item.Avatars[n])) {
              item.Avatars[n] =
                "https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png"
            } else {
              if (item.Avatars[n].indexOf("http") == -1) {
                item.Avatars[n] = common.formatImgUrl(
                  item.Avatars[n],
                  32,
                  32,
                  1,
                  80,
                )
              }
            }
          }
        }

        //状态
        switch (item.Status) {
          case 1:
            item.tagName = "正在进行"
            item.tagClassName = "flag2"
            break
          case 2:
            item.tagName = "即将开始"
            item.tagClassName = "flag1"
            break
          case 3:
            item.tagName = "已结束"
            item.tagClassName = "flag3"
            break
          default:
            break
        }

        //图片大小
        switch (type) {
          case 1:
            item.imgUrl = common.formatImgUrl(
              item.Photo,
              176,
              175,
              1,
              80,
              "jpg",
            )
            break
          case 2:
          case 3:
          case 4:
          case 6:
            item.imgUrl = common.formatImgUrl(
              item.Photo,
              750,
              340,
              1,
              80,
              "jpg",
            )
            break
          case 5:
            item.imgUrl = common.formatImgUrl(
              item.Photo,
              370,
              230,
              1,
              80,
              "jpg",
            )
            break
          default:
            break
        }

        //活动时间
        item.Time =
          common.dateFormat(item.StartTime, "yyyy.MM.dd") +
          "-" +
          common.dateFormat(item.EndTime, "yyyy.MM.dd")
      })
      return result
    },

    initDateList: function() {
      let list = []
      for (let i = 0; i < 7; i++) {
        // dateFormat.formatDate(date, i)
        const _date = dateFormat.calcDate(new Date(), { days: i })

        list.push({
          fullDate: dateFormat.formatDate(_date, "YYYY-M-DD"),
          date: dateFormat.formatDate(_date, "M.D"),
          text:
            ["今天", "明天", "后天"][i] || dateFormat.formatDate(_date, "ddd"),
        })
      }
      this.setData({
        dateList: list,
      })
    },

    handleChangeDate(e) {
      const { date } = e.currentTarget.dataset
      this.setData(
        {
          curDate: date,
          currentData: [],
        },
        () => {
          this.getCurrentData()
        },
      )
    },
    openCalendar() {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      this.setData({
        hiddenFilterBox: true,
        hiddenMask: true,
      })
      this.selectComponent("#canlender").showCalendar()
    },

    handleSelect(e) {
      const { date } = e.detail
      this.setData(
        {
          curDate: date,
          currentData: [],
        },
        () => {
          this.getCurrentData()
        },
      )
    },
  }),
)

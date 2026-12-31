const common = require('../../../../../utils/common.js')
const api = require('../../../../../utils/config/api.js')
const baseBehavior = require('../../../../../utils/behavior/baseBehavior.js')

Component({
  properties: {},
  behaviors: [baseBehavior],
  data: {
    list: [],
    loading: false,
    isOver: false,
    loadingText: '加载中',
    PageSize: 10,
    pageIndex: 0,
    jifen: getApp().globalData.jifen,
  },

  methods: {
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getList (first = true) {
      if (first) {
        this.data.pageIndex = 0
        this.setData({
          isOver: false,
        })
      }

      if (this.data.loading || this.data.isOver) return

      this.setData({
        loading: true,
        loadingText: '加载中',
      })

      var postData = {
        MallId: getApp().globalData.mallId,
        CategoryId: 0,
        PageIndex: this.data.pageIndex,
        PageSize: this.data.pageSize,
        DataSource: 10,
        QueryCategory: false,
        QueryListType: false,
        SearchType: 2, // 进行中
        ShowType: 1, // 团购类型1
      }

      if (first) { // 初次加载
        postData.QueryCategory = true
        postData.QueryListType = true
      }

      common.invokeAPI(`${api.ApiRootUrl_Tuan}Customization/GetTuanList`, postData, {
        successCallback: (res) => {
          let result = res.d
          let tuanData = result.TuanListModelItems

          if (!tuanData?.length) {
            let loadingText = ''
            if (!first) {
              loadingText = '以上为全部'
            }
            this.setData({
              loadingText,
            })
          } else {
            this.data.pageIndex++
            if (tuanData.length < this.data.PageSize) {
              this.setData({
                isOver: true,
                loadingText: '以上为全部',
              })
            }
            var list = this.data.list
            for (let i = 0; i < tuanData.length; i++) {
              let smallImg = ''
              // 小图模式
              if (!common.isNullOrEmpty(tuanData[i].SmallImage)) {
                smallImg = common.formatImgUrl(tuanData[i].SmallImage, 360, 360, 1, 100, '_raw')
              } else {
                smallImg = common.formatImgUrl(tuanData[i].BigImage, 360, 360, 1, 100, '_raw')
              }
              tuanData[i].smallImg = smallImg
              tuanData[i].href = `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/detail?tid=${tuanData[i].Id}` // 跳转链接
              tuanData[i].showPriceOnly = true
              if (tuanData[i].IsAllowScoreDeduct) {
                let json = {}
                json.Text = `支持${this.data.jifen}抵扣`
                json.Order = 0
                json.Color = null
                tuanData[i].Remarks.push(json)
              }
              if (tuanData[i].IsCompatFullScore) {
                tuanData[i].showPriceOnly = false
                // if (tuanData[i].Type == 2) {
                //   if (!tuanData[i].IsAllowScoreDeduct) {
                //     tuanData[i].payAmount = tuanData[i].GroupPrice
                //   } else {
                //     tuanData[i].payScore = tuanData[i].GroupPayScore
                //     tuanData[i].payAmount = tuanData[i].GroupPayAmount
                //     if (tuanData[i].IsAllowDynamicDeduct) {
                //       tuanData[i].payAmount = tuanData[i].GroupPrice
                //       tuanData[i].payScore = 0
                //     }
                //   }
                // } else {
                if (!tuanData[i].IsAllowDynamicDeduct && tuanData[i].IsAllowScoreDeduct) {
                  tuanData[i].payScore = tuanData[i].TuanPayScore
                  tuanData[i].payAmount = tuanData[i].TuanPayAmount
                } else {
                  tuanData[i].showPriceOnly = true
                }
                // }
                if (tuanData[i].payAmount > 0) {
                  tuanData[i].payment = `￥${tuanData[i].payAmount}`
                  if (tuanData[i].payScore > 0) {
                    tuanData[i].payment += `+${tuanData[i].payScore}${this.data.jifen}`
                  }
                } else {
                  if (tuanData[i].payScore > 0) {
                    tuanData[i].payment = tuanData[i].payScore + this.data.jifen
                  }
                }
              }
              list.push(tuanData[i])
            }

            this.setData({
              list: list,
            })
          }
          this.setData({
            loading: false,
          })
        },
        errorCallback: () => {
          this.setData({
            loading: false,
          })
        },
      })
    },
    // 加载更多
    loadMore () {
      this.getList(false)
    },
  },
  lifetimes: {
    ready () {
      this.getList()
    },
  },
})

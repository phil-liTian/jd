const common = require('../../../../../utils/common.js')
const baseBehavior = require('../../../../../utils/behavior/baseBehavior.js')

Component({
  properties: {},
  behaviors: [baseBehavior],
  data: {
    list: [],
    pageIndex: 1,
    pageSize: 10,
    loading: false,
    isOver: false,
    loadingText: '加载中',
  },

  methods: {
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getList (first = true) {
      if (first) {
        this.setData({
          pageIndex: 1,
          isOver: false,
        })
      }

      if (this.data.loading || this.data.isOver) return

      this.setData({
        loading: true,
        loadingText: '加载中',
      })

      let postData = {
        mid: getApp().globalData.mallId,
        pi: this.data.pageIndex,
        ps: this.data.pageSize,
        cid: 0,
        bs: '',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/gift/giftmanager/GetGiftInfoList`, postData, {
        successCallback: (res) => {
          let result = res.d
          let list = []

          for (let i = 0; i < result.length; i++) {
            let imgUrl = common.formatImgUrl(result[i].p, 375, 375, 1)
            if (result[i].iht) {
              imgUrl = common.formatImgUrl(result[i].tn, 375, 375, 1)
            }
            let price = result[i].b
            let priceRmb = ''
            if (result[i].PayType == 1) {
              priceRmb = result[i].PayMoney
            }
            var IsBegin = false
            var NowDate = new Date()
            var OnlineData = Date.parse(
              result[i].OnlineTime.replace(/\-/g, '/')
            )
            var ExchangeStartData = common.isNullOrEmpty(
              result[i].ExchangeStartTime
            ) ?
              result[i].ExchangeStartTime :
              Date.parse(result[i].ExchangeStartTime.replace(/\-/g, '/'))
            if (OnlineData > NowDate || ExchangeStartData > NowDate) {
              IsBegin = true
            }
            list.push({
              img: imgUrl,
              title: result[i].n,
              price: price,
              stock: result[i].sc,
              href: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/detail?gid=${result[i].id}`,
              IsBegin: IsBegin,
              priceRmb: priceRmb,
            })
          }

          this.setData({
            list: this.data.list.concat(list),
            loading: false,
          })

          if (list.length < this.data.pageSize) {
            this.setData({
              isOver: true,
              loadingText: first ? '' : '以上为全部',
            })
          } else {
            this.data.pageIndex++
          }
        },
        errorCallback: () => {
          this.setData({
            loading: false,
            loadingText: '',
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

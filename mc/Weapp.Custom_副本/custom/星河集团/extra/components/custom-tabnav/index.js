const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    domain: getApp().globalData.domain,
    tabList: [],
    defaultTabList: [],
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    activeIndex: 0,
    tabHeight: 0,
    isLoading: true,
    isClickTab: false,
    toView: '',
    listType: 0,
    dateNow2: 0,
    timeDiff2: 0,
    dateNow5: 0,
    timeDiff5: 0,
    pageIndex: 0,
    pageSize: 4,
    loading: true,
    loadText: '',
    isOver: false,
    jifen: getApp().globalData.jifen,
    localData: {
      //一级分类ID
      oneID: -1,
      //二级分类ID
      twoID: -1,
      //活动时间：0：全部时间 1：今天 2：明天 3：后台 4：本周六 5：本周日
      timeType: 0,
      //是否需要报名 null：不限制 true:需要 false：不需要
      isNeedSign: null,
      //排序 1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;
      orderField: 1,
    },
  },
  detached () {
    this.destroySectionObservers()
  },
  async ready () {
    this.data.isLoading = true

    // 获取后台配置的tabList
    const tabList = await this.getDefaultTabList()
    this.data.defaultTabList = tabList
    if (this.data.defaultTabList.length) {
      let promiseArr = []

      this.data.defaultTabList.forEach(item => {
        let func = null
        if (item.categoryId == 5) {
          func = this.getListTypeFunc(item.categoryId, item.TuanCategoryId)
        } else {
          func = this.getListTypeFunc(item.categoryId, item.subCategoryId)
        }

        if (func) {
          promiseArr.push(func)
        }
      })

      Promise.all(promiseArr).then(res => {
        // res 按id升序排列
        res.sort((a, b) => a.categoryId - b.categoryId)

        // 处理data
        const data = JSON.parse(JSON.stringify(this.data.defaultTabList))
        data.forEach(item => {
          const target = res.find(resItem => {
            if (resItem.categoryId == 5) {
              return (
                resItem.categoryId === item.categoryId &&
                resItem.TuanCategoryId === item.TuanCategoryId
              )
            } else {
              return resItem.categoryId === item.categoryId
            }
          })

          item.data = target?.data || []
        })

        // 获取过滤后的tabList
        const tabList = data
          .filter(item => item.data?.length)
          .map(item => {
            return {
              top: 0,
              categoryId: item.categoryId,
              categoryName: item.categoryName,
              categoryEnglishName: item.categoryEnglishName,
              subCategoryId: item.subCategoryId,
              TuanCategoryId: item.TuanCategoryId,
              data: item.data,
              Photo: item.Photo,
            }
          })
        this.setData(
          {
            tabList,
          },
          async () => {
            if (this.data.tabList.length) {
              // 计算tabList元素top值
              await this.getEleTop()
              this.data.isLoading = false
              // 初始化 IntersectionObserver 监听
              this.initSectionObservers()
            }
          }
        )
      })
    }
  },

  /**
   * 组件的方法列表
   */
  methods: {
    getEleTop () {
      return new Promise(async resolve => {
        const tabHeight = await this.getEle('.xc-home-tabs', 'height')
        this.data.tabHeight = tabHeight
        resolve()
      })
    },
    getDefaultTabList () {
      return new Promise(resolve => {
        common.invokeAPI(
          `${getApp().globalData.domain}api/customv3/XingHeAPI/GetComponent`,
          {
            MallID: getApp().globalData.mallId,
            Code: 'XingHe_Home_DataStream',
          },
          {
            successCallback: res => {
              if (res.m === 1 && res.d) {
                const defaultConfig = [
                  {
                    categoryId: 1,
                    categoryName: '口碑榜单',
                    categoryEnglishName: 'Top List',
                  },
                  {
                    categoryId: 2,
                    categoryName: '限时秒杀',
                    categoryEnglishName: 'Hot Buy',
                  },
                  {
                    categoryId: 3,
                    categoryName: '大牌试用',
                    categoryEnglishName: 'Beauty',
                  },
                  {
                    categoryId: 4,
                    categoryName: '幸运星兑礼',
                    categoryEnglishName: 'Points',
                  },
                  {
                    categoryId: 5,
                    categoryName: '氧气生活',
                    categoryEnglishName: 'Oxygen Life',
                  },
                  {
                    categoryId: 6,
                    categoryName: '种草',
                    categoryEnglishName: 'Recommend',
                  },
                  {
                    categoryId: 7,
                    categoryName: '商场活动',
                    categoryEnglishName: 'What\'s New',
                  },
                ]

                const result = res.d.map(item => {
                  return {
                    categoryId: item.CategoryId,
                    categoryName: item.CategoryName,
                    categoryEnglishName:
                      item.CategoryEnglishName ||
                      defaultConfig.find(
                        item2 => item2.categoryId === item.CategoryId
                      )?.categoryEnglishName ||
                      '',
                    subCategoryId: item.ShoppingCategoryId || '',
                    TuanCategoryId: item.TuanCategoryId || '',
                    Photo:
                      common.formatImgUrl(item.Photo, 750, 200, 1, 80, 'jpg') ||
                      '',
                  }
                })

                resolve(result)
              } else {
                resolve([])
              }
            },
            errorCallback: () => {
              resolve([])
            },
          }
        )
      })
    },
    getStepBodyScrollHeight (activeIndex) {
      return new Promise((resolve, reject) => {
        const query = wx.createSelectorQuery().in(this)
        query.select(`.xc-home-step-body-${activeIndex}`).boundingClientRect()
        query.selectViewport().scrollOffset()
        query.exec(res => {
          // res[0] 包含了目标元素的位置信息，其中 .top 是元素顶部相对于视口顶部的距离
          const elementRect = res[0]
          const scrollOffset = res[1] // 当前滚动位置
          if (elementRect && scrollOffset) {
            // 目标元素的绝对滚动位置 = 当前滚动位置 + 元素相对视口的top值
            const absoluteScrollTop = scrollOffset.scrollTop + elementRect.top
            resolve(absoluteScrollTop)
          } else {
            reject()
          }
        })
      })
    },
    async handleClickTabItem (e) {
      const { index: activeIndex } = e.currentTarget.dataset
      this.data.isClickTab = true
      this.setData({
        activeIndex,
        toView: `xc-tab-${activeIndex}`,
      })
      try {
        const stepScrollheight = await this.getStepBodyScrollHeight(activeIndex)
        const defaultEleHeight =
          this.data.navigationBarHeight + this.data.tabHeight
        wx.pageScrollTo({
          scrollTop: stepScrollheight - defaultEleHeight,
          duration: 300,
        })
        // 等 pageScrollTo 动画完成后再解锁，并延迟解锁以跳过滚动惯性
        setTimeout(() => {
          this.data.isClickTab = false
        }, 400)
      } catch (e) {
        this.data.isClickTab = false
      }
    },
    initSectionObservers () {
      this.destroySectionObservers()

      const tabList = this.data.tabList
      const threshold = this.data.navigationBarHeight + this.data.tabHeight
      this._sectionObservers = []

      tabList.forEach((_, i) => {
        const observer = wx.createIntersectionObserver(this, {
          thresholds: [0],
          initialRatio: 0,
          observeAll: false,
        })
        // 监听区块顶部是否到达 tab 栏底部位置
        // relativeToViewport({ top: -threshold }) 表示视口顶部向下偏移 threshold 处为触发线
        observer
          .relativeToViewport({ top: -threshold })
          .observe(`.xc-home-step-body-${i}`, res => {
            if (this.data.isClickTab) return

            if (res.intersectionRatio > 0) {
              // 区块顶部已滚过 tab 栏底部
              // 记录该区块可见，只有是当前最靠后的可见区块才激活
              if (i > this.data.activeIndex) {
                this.setData({
                  activeIndex: i,
                  toView: `xc-tab-${i}`,
                })
              }
            } else {
              // 区块顶部滚出了 tab 栏底部以下，需要回退到前一个区块
              if (i === this.data.activeIndex && i > 0) {
                this.setData({
                  activeIndex: i - 1,
                  toView: `xc-tab-${i - 1}`,
                })
              }
            }
          })
        this._sectionObservers.push(observer)
      })
    },

    destroySectionObservers () {
      if (this._sectionObservers) {
        this._sectionObservers.forEach(observer => observer.disconnect())
        this._sectionObservers = null
      }
    },
    getEle (el, type) {
      return new Promise(resolve => {
        wx.createSelectorQuery()
          .in(this)
          .select(el)
          .boundingClientRect()
          .exec(res => {
            if (res[0]) {
              if (type === 'top') {
                resolve(res[0].top)
              } else {
                resolve(res[0].height)
              }
            } else {
              resolve(0)
            }
          })
      })
    },
    getEle2 (el, type) {
      return new Promise(resolve => {
        wx.createSelectorQuery()
          .select(el)
          .boundingClientRect()
          .exec(res => {
            if (res[0]) {
              if (type === 'top') {
                resolve(res[0].top)
              } else {
                resolve(res[0].height)
              }
            } else {
              resolve(0)
            }
          })
      })
    },
    getListTypeFunc (categoryId, subSategoryId = '') {
      let func = null
      switch (categoryId) {
      case 1:
        func = this.getList1()
        break
      case 2:
        func = this.getList2()
        break
      case 3:
        func = this.getList3(subSategoryId)
        break
      case 4:
        func = this.getList4()
        break
      case 5:
        func = this.getList5(categoryId, subSategoryId)
        break
      case 6:
        func = this.getList6()
        break
      case 7:
        func = this.getList7()
        break
      default:
        break
      }

      return func
    },
    getList1 () {
      return new Promise(resolve => {
        common.invokeAPI(
          `${getApp().globalData.domain}api/customv3/XingHeAPI/GetComponent`,
          {
            MallID: getApp().globalData.mallId,
            Code: 'XingHe_Home_Top',
          },
          {
            successCallback: res => {
              if (res.m === 1 && res.d) {
                const d = res.d.map(item => {
                  return {
                    imgUrl: common.formatImgUrl(
                      item.Photo,
                      304,
                      368,
                      1,
                      100,
                      '_raw'
                    ),
                    linkUrl: item.Url,
                  }
                })
                resolve({ data: d, categoryId: 1 })
              }
            },
            errorCallback: () => {
              resolve({ data: [], categoryId: 1 })
            },
          }
        )
      })
    },
    getList2 () {
      return new Promise(resolve => {
        common.invokeAPI(
          `${api.ApiRootUrl_Tuan}Tuan/List`,
          {
            MallId: getApp().globalData.mallId,
            CategoryId: 0,
            PageIndex: 0,
            Count: 30,
            DataSource: 10,
            TuanType: 3,
            QueryCategory: true,
            QueryListType: true,
          },
          {
            successCallback: res => {
              let result = res.d
              let list = []

              let dateNow = +new Date(result.ServerTime * 1000)
              this.setData({
                timeDiff2: Date.now() - dateNow,
                dateNow2: dateNow,
              })

              if (result?.Tuans?.length) {
                list = result.Tuans.map(item => {
                  // 格式图片
                  let imgUrl = ''

                  if (!common.isNullOrEmpty(item.SmallImage)) {
                    imgUrl = common.formatImgUrl(
                      item.SmallImage,
                      175,
                      175,
                      1,
                      100,
                      '_raw'
                    )
                  } else {
                    imgUrl = common.formatImgUrl(
                      item.BigImage,
                      175,
                      175,
                      1,
                      100,
                      '_raw'
                    )
                  }

                  // 计算金额
                  let price = 0
                  let score = 0

                  let pprice = 0
                  let pscore = 0

                  let showPriceOnly = true

                  // 是否是团购混合支付
                  if (item.IsCompatFullScore) {
                    showPriceOnly = false
                    if (!item.IsAllowDynamicDeduct && item.IsAllowScoreDeduct) {
                      if (item.TuanPayAmount > 0) {
                        pprice = item.TuanPayAmount
                      }
                      if (item.TuanPayScore > 0) {
                        pscore = item.TuanPayScore
                      }
                    } else {
                      showPriceOnly = true
                    }
                  }

                  if (showPriceOnly) {
                    price = item.Price
                  } else {
                    price = pprice
                    score = pscore
                  }

                  return {
                    imgUrl,
                    href: `${getApp().globalData.domain}a/tuan/${
                      getApp().globalData.mallId
                    }/tuan/detail?tid=${item.Id}`,
                    name: item.Name,
                    totalSaled: item.TotalSaled,
                    precent:
                      item.Stock > 0
                        ? `${(item.TotalSaled /
                            (item.TotalSaled + item.Stock)) *
                            100}%`
                        : '100%',
                    price,
                    score,
                    start: +new Date(item.BeginTime * 1000), // 团购开始时间
                    end: +new Date(item.EndTime * 1000), // 团购结束时间
                    marketPrice: item.MarketPrice,
                    showPriceOnly: showPriceOnly,
                    stock: item.Stock || 0,
                  }
                })

                // 只显示正在进行中的秒杀,取前6条
                list = list.filter(item => dateNow < item.end).slice(0, 6)
              }

              resolve({ data: list, categoryId: 2 })
            },
            errorCallback: () => {
              resolve({ data: [], categoryId: 2 })
            },
          }
        )
      })
    },
    getList3 (subCategoryId) {
      return new Promise(resolve => {
        common.invokeAPI(
          `${
            getApp().globalData.domain
          }api/shopping/Product/GetProductList?_mid=${
            getApp().globalData.mallId
          }&pi=1&ps=6&categoryType=2&parentCategoryID=${subCategoryId}`,
          {
            _mid: getApp().globalData.mallId,
            pi: 1,
            ps: 100,
            categoryType: 2, // 1： 精选分类 2：一级分类
            parentCategoryID: subCategoryId, // 一级分类ID
          },
          {
            successCallback: res => {
              // 最多展示8条
              let result = (res.d?.ProducList || []).slice(0, 8)
              let goodsIds = result.map(item => item.ID)
              let list = []

              result.forEach(item => {
                item.ProductId = item.ID
              })

              if (result.length) {
                common
                  .handleOrignalData(
                    {
                      goodsMark: 'imageLabal',
                      goodsIds: goodsIds,
                      dataType: '',
                    },
                    result
                  )
                  .then(res => {
                    if (res?.length) {
                      list = res
                        .filter(
                          item =>
                            !item.showExtSaleOut && item.OnSaleStatus === 1
                        )
                        .map(item => {
                          let img = ''
                          if (!common.isNullOrEmpty(item.PhotoDefault)) {
                            img = common.formatImgUrl(
                              item.PhotoDefault.replace(
                                /\/\/i1.mallcoo.cn/g,
                                ''
                              ),
                              330,
                              330,
                              3,
                              100,
                              '_raw'
                            )
                          }
                          return {
                            id: item.ID,
                            title: item.Name,
                            img,
                            price: item.Price,
                            marketPrice: item.MarketPrice,
                            bonus: item.Bonus,
                            integral: common.numSeparateFormat(item.Bonus),
                            newPrice: common.numSeparateFormat(item.Price),
                            oldMarketPrice: common.numSeparateFormat(
                              item.MarketPrice
                            ),
                            href: `${getApp().globalData.domain}a/shopping/${
                              getApp().globalData.mallId
                            }/product/detail?id=${item.ID}`,
                          }
                        })
                    }

                    resolve({ data: list, categoryId: 3 })
                  })
              } else {
                resolve({ data: [], categoryId: 3 })
              }
            },
            errorCallback: () => {
              resolve({ data: [], categoryId: 3 })
            },
          },
          1
        )
      })
    },
    getList4 (giftCategoryId = '', ps = 8) {
      return new Promise(resolve => {
        common.invokeAPI(
          `${getApp().globalData.domain}api/gift/giftmanager/GetGiftInfoList`,
          {
            mid: getApp().globalData.mallId,
            pi: 1,
            bs: '',
            ce: 0,
            ps,
            cid: giftCategoryId,
          },
          {
            successCallback: res => {
              let result = res.d
              let list = []

              if (result.length) {
                for (let i = 0; i < result.length; i++) {
                  let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4)
                  if (result[i].iht) {
                    imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4)
                  }
                  var integral = result[i].IsVipPrice
                    ? result[i].DiscountBonus
                    : result[i].b
                  var payMoney = result[i].IsVipPrice
                    ? result[i].DiscountPayMoney
                    : result[i].PayMoney

                  var exchangeEndTime = common.isNullOrEmpty(
                    result[i].ExchangeEndTime
                  )
                    ? ''
                    : Date.parse(result[i].ExchangeEndTime.replace(/\-/g, '/'))
                  var nowTime = Date.now()

                  list.push({
                    id: result[i].id,
                    img: imgUrl,
                    title: result[i].n,
                    integralOrg: integral,
                    integral: common.numSeparateFormat(integral),
                    href: `${getApp().globalData.domain}a/gift/${
                      getApp().globalData.mallId
                    }/detail?gid=${result[i].id}`,
                    payType: result[i].PayType,
                    payMoney: common.numSeparateFormat(payMoney),
                    stock: result[i].sc,
                    isEnd: exchangeEndTime ? nowTime >= exchangeEndTime : false,
                  })
                }
              }

              resolve({ data: list, categoryId: 4 })
            },
            errorCallback: () => {
              resolve({ data: [], categoryId: 4 })
            },
          },
          1
        )
      })
    },
    getList5 (categoryId, TuanCategoryId) {
      return new Promise(resolve => {
        common.invokeAPI(
          `${api.ApiRootUrl_Tuan}Tuan/List`,
          {
            MallId: getApp().globalData.mallId,
            CategoryId: TuanCategoryId,
            PageIndex: 0,
            Count: 100,
            DataSource: 10,
            QueryCategory: false,
            QueryListType: false,
          },
          {
            successCallback: res => {
              let result = res.d || {}
              let showSoldout = result.ShowSoldout

              let dateNow = +new Date(result.ServerTime * 1000)
              this.setData({
                timeDiff5: Date.now() - dateNow,
                dateNow5: dateNow,
              })

              let list = []

              // 只展示拼团和普通团购
              result.Tuans = result.Tuans.filter(
                item => item.Type === 1 || item.Type === 2
              )

              // 最多展示12条
              if (result.Tuans.length > 6) {
                result.Tuans = result.Tuans.slice(0, 6)
              }

              for (let i = 0; i < result.Tuans.length; i++) {
                let start = +new Date(result.Tuans[i].BeginTime * 1000) // 团购开始时间
                let end = +new Date(result.Tuans[i].EndTime * 1000) // 团购结束时间
                let type = result.Tuans[i].Type // 团购类型

                // 有小图默认展示小图
                if (!common.isNullOrEmpty(result.Tuans[i].SmallImage)) {
                  result.Tuans[i].bigImg = common.formatImgUrl(
                    result.Tuans[i].SmallImage,
                    360,
                    360,
                    1,
                    100,
                    '_raw'
                  )
                } else {
                  result.Tuans[i].bigImg = common.formatImgUrl(
                    result.Tuans[i].BigImage,
                    360,
                    360,
                    1,
                    100,
                    '_raw'
                  )
                }

                result.Tuans[i].href = `${getApp().globalData.domain}a/tuan/${
                  getApp().globalData.mallId
                }/tuan/detail?tid=${result.Tuans[i].Id}` // 跳转链接
                result.Tuans[i].start = start
                result.Tuans[i].end = end

                // 拼团头像
                if (type === 2 && result.Tuans[i].GroupMasterInfos.length > 0) {
                  for (var n in result.Tuans[i].GroupMasterInfos) {
                    if (
                      common.isNullOrEmpty(result.Tuans[i].GroupMasterInfos)
                    ) {
                      result.Tuans[i].GroupMasterInfos[n] =
                        'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                    } else {
                      if (
                        result.Tuans[i].GroupMasterInfos[n].indexOf('http') ===
                        -1
                      ) {
                        result.Tuans[i].GroupMasterInfos[
                          n
                        ] = common.formatImgUrl(
                          result.Tuans[i].GroupMasterInfos[n],
                          40,
                          40,
                          1,
                          80
                        )
                      }
                    }
                  }
                }

                result.Tuans[i].showPriceOnly = true

                if (result.Tuans[i].IsAllowScoreDeduct) {
                  let json = {}
                  json.Text = `支持${getApp().globalData.jifen}抵扣`
                  json.Order = 0
                  json.Color = null
                  result.Tuans[i].Remarks.push(json)
                }
                if (result.Tuans[i].IsCompatFullScore) {
                  result.Tuans[i].showPriceOnly = false
                  if (result.Tuans[i].Type === 2) {
                    if (!result.Tuans[i].IsAllowScoreDeduct) {
                      result.Tuans[i].payAmount = result.Tuans[i].GroupPrice
                    } else {
                      result.Tuans[i].payScore = result.Tuans[i].GroupPayScore
                      result.Tuans[i].payAmount = result.Tuans[i].GroupPayAmount
                      if (result.Tuans[i].IsAllowDynamicDeduct) {
                        result.Tuans[i].payAmount = result.Tuans[i].GroupPrice
                        result.Tuans[i].payScore = 0
                      }
                    }
                  } else {
                    if (
                      !result.Tuans[i].IsAllowDynamicDeduct &&
                      result.Tuans[i].IsAllowScoreDeduct
                    ) {
                      result.Tuans[i].payScore = result.Tuans[i].TuanPayScore
                      result.Tuans[i].payAmount = result.Tuans[i].TuanPayAmount
                    } else {
                      result.Tuans[i].showPriceOnly = true
                    }
                  }
                  if (result.Tuans[i].payAmount > 0) {
                    result.Tuans[i].payment = `￥${result.Tuans[i].payAmount}`
                    if (result.Tuans[i].payScore > 0) {
                      result.Tuans[i].payment += `+${result.Tuans[i].payScore}${
                        getApp().globalData.jifen
                      }`
                    }
                  } else {
                    if (result.Tuans[i].payScore > 0) {
                      result.Tuans[i].payment =
                        result.Tuans[i].payScore + getApp().globalData.jifen
                    }
                  }
                }
                let activityDetails =
                  result.Tuans[i].ActivityInfo.activityDetails
                if (activityDetails.length > 0) {
                  activityDetails.forEach(element => {
                    if (element.ActivityTagName.length >= 6) {
                      element.ActivityTagName = element.ActivityTagName.substring(
                        0,
                        6
                      )
                    }
                  })
                }

                result.Tuans[i].showSoldout = showSoldout
                list.push(result.Tuans[i])
              }

              //计算折扣
              list.map(item => {
                if (item.showPriceOnly) {
                  if (item.Type == 2) {
                    item.discountrate = (
                      (item.GroupPrice / item.MarketPrice) *
                      10
                    ).toFixed(1)
                  } else {
                    item.discountrate = item.MarketPrice
                      ? ((item.Price / item.MarketPrice) * 10).toFixed(1)
                      : 0
                  }
                } else {
                  item.discountrate = item.MarketPrice
                    ? ((item.payAmount / item.MarketPrice) * 10).toFixed(1)
                    : 0
                }
              })
              resolve({
                data: list,
                categoryId: 5,
                TuanCategoryId: TuanCategoryId,
              })
            },
            errorCallback: () => {
              resolve({ data: [], categoryId: 5 })
            },
          }
        )
      })
    },
    getCommunityContentList (cb) {
      this.data.loading = true
      this.setData({
        loadText: '正在加载中...',
      })

      let postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
        PageIndex: this.data.pageIndex,
        PageSize: this.data.pageSize,
      }

      common.invokeAPI(
        `${
          getApp().globalData.domain
        }api/custom/Community/GetCommunityContentList`,
        postData,
        {
          successCallback: res => {
            if (res && res.m === 1) {
              let result = res.d || []

              result.forEach(item => {
                item.UserAvatar = common.formatImgUrl(item.UserAvatar)
                item.OriginalPhoto = common.formatImgUrl(
                  item.OriginalPhoto,
                  332,
                  352,
                  1,
                  100,
                  '_raw'
                )
              })

              this.data.loading = false

              // 暂无数据
              if (!result.length && this.data.pageIndex === 1) {
                this.data.isOver = true
                this.setData({
                  loadText: '',
                })
                cb(result)
                return
              }

              // 数据加载完成
              if (result.length < this.data.pageSize) {
                this.data.isOver = true
                this.setData({
                  loadText: '以上为全部',
                })
                cb(result)
                return
              }

              // 继续加载
              cb(result)
              this.data.pageIndex++
            }
          },
          errorCallback: () => {
            this.data.loading = false
            this.setData({
              loadText: '',
            })
            cb([])
          },
        }
      )
    },
    getList6 () {
      // 首次加载
      this.data.pageIndex = 1
      this.data.isOver = false
      this.data.loading = false

      return new Promise(resolve => {
        this.getCommunityContentList(result => {
          resolve({ data: result, categoryId: 6 })
        })
      })
    },
    getList7 () {
      return new Promise(resolve => {
        const postData = {}
        postData.MallID = getApp().globalData.mallId
        postData.Type = 1
        postData.shopID = null
        postData.CategoryID = this.data.localData.oneID
        postData.SubCategoryID =
          this.data.localData.twoID == 0 ? null : this.data.localData.twoID
        postData.pageIndex = this.data.pageIndex
        postData.pageSize = this.data.pageSize
        postData.orderField = this.data.localData.orderField
        postData.timeType = this.data.localData.timeType
        postData.isNeedSign = this.data.localData.isNeedSign
        postData.dataType = 0
        let timeType = this.data.localData.timeType
        if (timeType == 6) {
          postData.StartDate = this.data.startDate
          postData.EndDate = this.data.endDate
        }
        common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetList`, postData, {
          successCallback: res => {
            let result = res.d
            let promotionDisplayStyle = result.PromotionDisplayStyle
            var proList = result.PromotionModelList
              ? result.PromotionModelList.length > 10
                ? result.PromotionModelList.slice(0, 10)
                : result.PromotionModelList
              : []
            console.log(this.data.domain, 'this.domain')
            if (proList && proList.length > 0) {
              for (var i in proList) {
                let version = proList[i].Version
                if (version === 2) {
                  proList[i].href = `${this.data.domain}a/hui/${
                    getApp().globalData.mallId
                  }/activity/detailV2?id=${proList[i].ID}`
                } else {
                  proList[i].href = `${this.data.domain}a/hui/${
                    getApp().globalData.mallId
                  }/activity/detail?id=${proList[i].ID}`
                }
                if (promotionDisplayStyle === 1) {
                  proList[i].Photo = common.formatImgUrl(
                    proList[i].Photo,
                    686,
                    288,
                    1,
                    80,
                    'jpg'
                  )
                } else if (
                  promotionDisplayStyle === 2 ||
                  promotionDisplayStyle == 3 ||
                  promotionDisplayStyle == 4 ||
                  promotionDisplayStyle == 6
                ) {
                  proList[i].Photo = common.formatImgUrl(
                    proList[i].Photo,
                    750,
                    340,
                    1,
                    80,
                    'jpg'
                  )
                } else if (promotionDisplayStyle === 5) {
                  proList[i].Photo = common.formatImgUrl(
                    proList[i].Photo,
                    370,
                    230,
                    1,
                    80,
                    'jpg'
                  )
                }

                proList[i].captiontime = `${common.dateFormat(
                  proList[i].StartTime,
                  'yyyy.MM.dd'
                )}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
                let status = proList[i].Status
                if (status == 1) {
                  proList[i].flag = 'flag2'
                } else if (status == 2) {
                  proList[i].flag = 'flag1'
                } else if (status == 3) {
                  proList[i].flag = 'flag3'
                }
                if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                  for (var n in proList[i].Avatars) {
                    if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                      proList[i].Avatars[n] =
                        'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                    } else {
                      if (proList[i].Avatars[n].indexOf('http') == -1) {
                        proList[i].Avatars[n] = common.formatImgUrl(
                          proList[i].Avatars[n],
                          32,
                          32,
                          1,
                          80
                        )
                      }
                    }
                  }
                }
                proList[i].activityUrl = `${getApp().globalData.domain}a/hui/${
                  getApp().globalData.mallId
                }/promotion/index?t=1`
              }
            }
            resolve({ data: proList || [], categoryId: 7 })
          },
        })
      })
    },
    onReachBottom () {
      const index = this.data.tabList.findIndex(item => item.categoryId === 6)
      // 如果配置了种草模块且配置在最后一个才执行触底加载
      if (index !== -1 && index === this.data.tabList.length - 1) {
        if (this.data.loading || this.data.isOver) return
        const d = this.data.tabList[index].data
        this.getCommunityContentList(result => {
          if (result.length) {
            d.push(...result)
            this.setData({
              [`tabList[${index}].data`]: d,
            })
          }
        })
      }
    },
  },
})

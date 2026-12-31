const common = require('../../../utils/common.js')

import { getZssjHomeConfig } from '../../apis/config'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    tabs: {
      type: Array,
      observer: function(val) {
        this.initTabs(val)
      },
    }
  },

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
    tabTop: 0,
    tabFixed: false,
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
      homeEl: null
    },
  },
  detached () {
    this.destroySectionObservers()
  },
  async ready () {
    
  },

  /**
   * 组件的方法列表
   */
  methods: {
    initel(homeEl) {
      console.log(homeEl)
      this.setData({
        homeEl: homeEl
      })
    },
    initTabs(val) {
      this.data.isLoading = true

      // 防御：下拉刷新期间 tabs 可能短暂为 undefined/空数组，需重置 tabList 让 wx:if 正常隐藏
      const tabList = Array.isArray(val) ? val : []
      this.data.defaultTabList = tabList
      if (this.data.defaultTabList.length) {
        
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

      } else {
        // tabs 为空：清空 tabList 并销毁旧的 IntersectionObserver，避免残留监听
        this.destroySectionObservers()
        this.setData({
          tabList: [],
          activeIndex: 0,
          tabFixed: false,
        })
      }
    },
    async handleScroll(e) {
      if(e.scrollTop >= this.data.tabTop-this.data.navigationBarHeight) {
        this.setData({
          tabFixed: true
        })
      }else {
        this.setData({
          tabFixed: false
        })
      }
    },
    getEleTop () {
      return new Promise(async resolve => {
        const tabHeight = await this.getEle('.xc-home-tabs', 'height')
        const tabTop = await this.getEle('.xc-tabs-h', 'top')
        this.data.tabHeight = tabHeight
        this.data.tabTop = tabTop
        resolve()
      })
    },
    getDefaultTabList () {
      return new Promise(resolve => {
        getZssjHomeConfig().then(cfg => {
          const cfgTabs = cfg && cfg['tabs']
          let tabs = []
          console.log(cfgTabs)
          if (Array.isArray(cfgTabs) && cfgTabs.length > 0) {
            tabs = cfgTabs
          }
          if (tabs.length === 0) {
            console.warn('后台未配置 tabs,组件无内容')
            return
          }
          const defaultConfig = [
            {
              categoryId: 1,
              categoryName: '商场活动',
              categoryEnglishName: 'Activity',
            },
            {
              categoryId: 2,
              categoryName: '积分换礼',
              categoryEnglishName: 'Points',
            },
            {
              categoryId: 3,
              categoryName: '优惠',
              categoryEnglishName: 'Discount',
            },
            {
              categoryId: 4,
              categoryName: '团购',
              categoryEnglishName: 'Group Buy',
            },
          ]

          const result = tabs.map(item => {
            return {
              categoryId: item.id,
              categoryName: item.label,
              categoryEnglishName:
                item.enLabel ||
                defaultConfig.find(
                  item2 => item2.categoryId === item.id
                )?.categoryEnglishName ||
                '',
              Photo:
                common.formatImgUrl(item.photo, 750, 200, 1, 80, 'jpg') ||
                '',
            }
          })

          resolve(result)
        }).catch(err => {
          console.warn('[activity] tabs 配置读取失败,组件无内容', err)
        })
      })
    },
    getStepBodyScrollHeight (activeIndex) {
      return new Promise((resolve, reject) => {
        const query = wx.createSelectorQuery()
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
        const observer = wx.createIntersectionObserver(this.data.homeEl || this, {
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
        wx.createSelectorQuery().in(this)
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
  },
})

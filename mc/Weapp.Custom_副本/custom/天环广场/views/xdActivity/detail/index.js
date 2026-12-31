import master from '../../../utils/app/master'
import {skinConfigs} from './theme'
import {skinConfigs as listSkinConfigs} from '../list/theme'
import {getActivity, getCategoryListByActivityAndLevel, receiveCoupon, getRightsByCategory} from '../../../extra/apis/xdActivity'
import {levelBehavior} from '../list/level-behavior'
import { getTicket } from '../../../extra/apis/qmCoupon'
import common from '../../../utils/common'
import {getUserAndMallCard2} from '../../../extra/apis/common'
import siteCommon from '../../../utils/config/site'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
Page(
  master.build({
    behaviors: [levelBehavior],
    data: {
      ...getPageUrl([
        {
          pre: 'coupon',
          next: '',
          name: 'coupon',
        },
      ]),

      // swiper相关
      currentSwiperIndex: 0, // 当前swiper索引
      levelIndex: -1, // 从list页传入的等级索引
      activityLevels: [], // 活动等级数据
      activityData: null,
      categories: [], // 分类列表
      type: '',
      errorMsg: '',
      showSuccess: false,
      currentItem: {
        Type: '',
      },
      
      // 业态弹窗
      showCategoryModal: false,

    },

    // 显示业态弹窗
    showCategoryPopup () {
      this.setData({
        showCategoryModal: true,
      })
    },
    closeCategoryModal () {
      this.setData({
        showCategoryModal: false,
      })
    },

    onLoad () {
      this.getUserAndMallCard2()
      // 获取活动ID和勋章ID
      const activityId = this.options.id || 1
      const medalId = this.options.medalId
      // 获取tab索引参数
      const tabIndex = this.options.tabIndex ? parseInt(this.options.tabIndex) : 0
      // 获取等级索引参数
      const levelIndex = this.options.levelIndex !== undefined ? parseInt(this.options.levelIndex) : -1
      
      // 保存tab索引和等级索引
      this.setData({ tabIndex, levelIndex })
      
      // 初始化页面数据
      this.initPageData(activityId, medalId)
    },

    // swiper切换事件
    /**
     * 加载等级数据并初始化权益（detail页面专用）
     * detail页面需要加载：
     * 1. 勋章详情
     * 2. 权益分类列表（activityContent）- 格式化为tabs格式
     * 3. 根据初始tab加载权益列表（rightsList）
     * @param {number} levelIndex - 等级索引
     * @param {number} medalId - 勋章ID
     */
    async loadLevelData (levelIndex, medalId) {
      try {
        const levels = this.data.activityLevels
        if (levels && levels[levelIndex] && levels[levelIndex].hasData) {
          return
        }
        
        // 并行执行异步操作：获取勋章详情和权益分类
        const [medalDetail, activityContent] = await Promise.all([
          this.loadLevelDetail(medalId, false), // 不更新页面数据，只返回
          this.fetchActivityContent(levelIndex, true), // 格式化为tabs格式
        ])
        
        // 处理初始tab的权益
        let targetIndex = 0
        let targetCategoryId = ''
        
        if (activityContent && activityContent.length > 0) {
          const tabIndex = this.data.tabIndex
          targetIndex = tabIndex < activityContent.length ? tabIndex : 0
          targetCategoryId = activityContent[targetIndex] && activityContent[targetIndex].id
          
          // 加载对应tab的权益列表
          if (targetCategoryId) {
            await this.loadRightsList(levelIndex, targetCategoryId, true)
          }
        }
        
        // 更新对应的等级数据
        if (levels && levels[levelIndex]) {
          this.setData({
            [`activityLevels[${levelIndex}].medalDetail`]: medalDetail,
            [`activityLevels[${levelIndex}].activityContent`]: activityContent || [],
            [`activityLevels[${levelIndex}].currentBenefitIndex`]: targetIndex,
            [`activityLevels[${levelIndex}].currentCategoryId`]: targetCategoryId,
            [`activityLevels[${levelIndex}].hasData`]: true,
          })
        }
        
        console.log('等级数据加载完成:', { levelIndex, medalId, medalDetail, activityContent, targetCategoryId })
      } catch (error) {
        console.error('加载等级数据失败:', error)
      }
    },

    /**
     * 获取权益分类列表
     * @param {number} levelIndex - 等级索引
     * @param {boolean} formatForTabs - 是否格式化为tabs格式（默认true）
     */
    async fetchActivityContent (levelIndex, formatForTabs = true) {
      try {
        const res = await getCategoryListByActivityAndLevel({
          activityId: this.data.activityId,
          level: levelIndex,
        })
        
        if (res.d.bizCode === 1) {
          const data = res.d.data || []
          
          // 如果需要格式化为tabs格式
          if (formatForTabs) {
            return data.map(cat => ({
              name: cat.Name,
              id: cat.Id,
            }))
          }
          
          return data
        }
        return []
      } catch (error) {
        console.error('获取权益分类失败:', error)
        return []
      }
    },

    // swiper切换事件
    onSwiperChange (e) {
      const currentIndex = e.detail.current
      const levels = this.data.activityLevels
      if (levels && levels[currentIndex]) {
        const levelId = levels[currentIndex].MedalId
        this.setData({
          currentSwiperIndex: currentIndex,
        })
        this.loadLevelData(currentIndex, levelId)
      }
    },

    // 切换到上一级
    onPrevLevel () {
      const currentIndex = this.data.currentSwiperIndex
      if (currentIndex > 0) {
        const newIndex = currentIndex - 1
        const levels = this.data.activityLevels
        if (levels && levels[newIndex]) {
          const levelId = levels[newIndex].MedalId
          this.setData({
            currentSwiperIndex: newIndex,
          })
          this.loadLevelData(newIndex, levelId)
        }
      }
    },

    // 切换到下一级
    onNextLevel () {
      const currentIndex = this.data.currentSwiperIndex
      const levels = this.data.activityLevels
      if (currentIndex < levels.length - 1) {
        const newIndex = currentIndex + 1
        if (levels && levels[newIndex]) {
          const levelId = levels[newIndex].MedalId
          this.setData({
            currentSwiperIndex: newIndex,
          })
          this.loadLevelData(newIndex, levelId)
        }
      }
    },

    onShow () {
      const enterOptions = wx.getEnterOptionsSync()
      if (enterOptions && enterOptions.referrerInfo) {
        if (enterOptions.referrerInfo.extraData && enterOptions.referrerInfo.extraData.callback) {
          let query =  common.queryStringToObj(enterOptions.referrerInfo.extraData.callback) || {}
          const returnOpenid = query.openid 
          if(returnOpenid) {
            this.receiveCoupon(returnOpenid)
          }
        }
      }
      
    },
    /**
     * 初始化页面数据
     * @param {number} activityId - 活动ID
     * @param {number} medalId - 勋章ID
     */
    async initPageData (activityId, medalId) {
      // 如果传入了levelIndex参数，优先使用该索引
      if (this.data.levelIndex !== undefined && this.data.levelIndex !== -1) {
        this.setData({
          currentSwiperIndex: this.data.levelIndex,
        })
      }
      try {
        // 设置活动ID到behavior中
        this.setData({ activityId })
        
        // 先获取活动信息
        const activityRes = await getActivity({ id: activityId })
        
        // 处理活动信息
        if (activityRes.d.bizCode === 1) {
          const activityData = activityRes.d.data
          const levels = activityData.Levels || []
          
          this.setData({
            activityData,
            categories: (activityData.Categories || []).map(cat => ({
              name: cat.DisplayName || cat.Name,
              id: cat.Id,
            })) || [],
            // 存储活动等级数据，并整合皮肤配置
            activityLevels: levels.map(level => ({
              ...level,
              BackgroundImage: level.BackgroundImage ? common.formatImgUrl( level.BackgroundImage) : '',
              skinConfig: {
                ...listSkinConfigs[level.SkinIndex] || listSkinConfigs[1],
                ...skinConfigs[level.SkinIndex] || skinConfigs[1],
              },
              medalDetail: null, // 初始化勋章详情
              activityContent: [], // 初始化活动内容（权益分类）
              rightsList: [], // 初始化权益列表
              rightsLoading: false,
              rightsLoadingMore: false,
              rightsHasMore: true,
              rightsPageIndex: 1,
              rightsPageSize: 10,
              currentBenefitIndex: 0,
              currentCategoryId: '',
              originalNeedMedal: level?.NeedMedal || false,
              hasData: false,
            })),
          })
          
          // 如果已通过levelIndex参数设置了currentSwiperIndex，则跳过查找逻辑
          let targetIndex = this.data.currentSwiperIndex
          
          // 如果levelIndex参数无效，则根据medalId查找对应等级
          if (targetIndex === 0 && this.data.levelIndex === -1) {
            if (medalId) {
              targetIndex = levels.findIndex(level => +level.MedalId === +medalId)
            }
            
            // 如果没找到，使用第一个NeedMedal为false的等级
            if (targetIndex === -1) {
              targetIndex = levels.findIndex(level => !level.NeedMedal) || 0
            }
          }
          
          this.setData({
            currentSwiperIndex: targetIndex,
          })
          
          // 加载当前等级数据
          const currentLevel = levels[targetIndex]
          if (currentLevel) {
            await this.loadLevelData(targetIndex, currentLevel.MedalId)
          } else {
            console.error('未找到匹配的等级')
          }
        }
        
      } catch (error) {
        console.error('初始化页面数据失败:', error)
      }
    },

    /**
     * 处理权益标签切换
     * @param {object} e - 事件对象
     */
    handleBenefitChange (e) {
      const { index } = e.detail
      const { index: levelIndex } = e.currentTarget.dataset
      const levelData = this.data.activityLevels[levelIndex]
  
      if (levelData && levelData.activityContent && levelData.activityContent[index]) {
        // 获取当前等级下的分类列表，根据选中的索引获取对应分类ID
        const categoryId = levelData.activityContent[index].id
        
        // 更新当前选中的权益标签索引
        this.setData({
          [`activityLevels[${levelIndex}].currentBenefitIndex`]: index,
        })

        // 根据分类ID请求权益列表
        this.loadRightsList(levelIndex, categoryId, true)
      }
    },

    /**
     * 处理优惠券点击事件 - 跳转到权益详情页
     * @param {object} e - 事件对象
     */
    onCouponClick (e) {
      const { item } = e.currentTarget.dataset
      const currentIndex = this.data.currentSwiperIndex
      const levelData = this.data.activityLevels[currentIndex]
      const progressStatus = levelData ? levelData.ProgressStatus : 0
      wx.navigateTo({
        url: `/views/xdActivity/rightsDetail/index?rightsId=${item.Id}&progressStatus=${progressStatus}`,
      })
    },

    /**
     * 获取ticket并领取优惠券（type为1时使用）
     * @param {number} rightsId - 权益ID
     */
    getUserAndMallCard2 () {
      return getUserAndMallCard2().then(res => {
        this.setData({
          userInfo: res.d,
        })
      })
    },
    closeHandler () {
      this.setData({
        showSuccess: false,
        showConfrim: false,
      })
    },  
    /**
     * 领取优惠券
     * @param {number} rightsId - 权益ID
     * @param {object} userInfo - 用户信息 (包含OpenId, MiniOpenId)
     */
    async receiveCoupon (openId ) {
      try {
        const res = await receiveCoupon({
          RightsId: this.data.currentItem.Id,
          OpenId: openId || '',
          MiniOpenId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
        })
        
        const { bizCode,msg } = res.d || {}

        this.setData({
          showSuccess: true,
          type: bizCode === 1 ? 'success' : 'error',
          errorMsg: msg || '兑换失败',
        })

        if (bizCode === 1) {
          // 刷新当前等级的权益列表
          const currentIndex = this.data.currentSwiperIndex
          const levelData = this.data.activityLevels[currentIndex]
          if (levelData && levelData.currentCategoryId) {
            this.loadRightsList(currentIndex, levelData.currentCategoryId, true)
          }
        }
      } catch (error) {
    
        this.setData({
          showSuccess: true,
          type: 'error',
          errorMsg: (error && error.d && error.d.msg) || '',
        })
      }
    },


    /**
     * 加载权益列表
     * @param {number} levelIndex - 等级索引
     * @param {number} categoryId - 分类ID
     * @param {boolean} isRefresh - 是否刷新
     */
    async loadRightsList (levelIndex, categoryId, isRefresh = false) {
      if (!categoryId) return
      
      const levels = this.data.activityLevels
      const levelData = levels[levelIndex]
      
      if (!levelData || levelData.rightsLoading || levelData.rightsLoadingMore) return
      
      if (isRefresh) {
        this.setData({
          [`activityLevels[${levelIndex}].rightsPageIndex`]: 1,
          [`activityLevels[${levelIndex}].rightsHasMore`]: true,
          [`activityLevels[${levelIndex}].rightsList`]: [],
        })
      }
      
      if (!levelData.rightsHasMore && !isRefresh) return
      
      // 只在刷新时设置loading状态，加载更多时用 rightsLoadingMore，
      // 避免列表DOM被wx:if销毁重建导致scroll-view回到顶部
      if (isRefresh) {
        this.setData({
          [`activityLevels[${levelIndex}].rightsLoading`]: true,
        })
      } else {
        this.setData({
          [`activityLevels[${levelIndex}].rightsLoadingMore`]: true,
        })
      }
      
      try {
        const currentLevelData = this.data.activityLevels[levelIndex]
        const res = await getRightsByCategory({
          categoryId: categoryId,
          pageIndex: currentLevelData.rightsPageIndex,
          pageSize: currentLevelData.rightsPageSize,
          prePageIndex: currentLevelData.rightsPageIndex,
        })
        
        if (res.d.bizCode === 1) {
          const { data: newRights = [] } = res.d.data || {}
          const updatedList = isRefresh ? newRights : [...currentLevelData.rightsList, ...newRights]
          const hasMore = newRights.length >= currentLevelData.rightsPageSize
          this.setData({
            [`activityLevels[${levelIndex}].rightsList`]: updatedList,
            [`activityLevels[${levelIndex}].rightsHasMore`]: hasMore,
            [`activityLevels[${levelIndex}].rightsPageIndex`]: currentLevelData.rightsPageIndex + 1,
            [`activityLevels[${levelIndex}].currentCategoryId`]: categoryId,
            [`activityLevels[${levelIndex}].rightsLoading`]: false,
            [`activityLevels[${levelIndex}].rightsLoadingMore`]: false,
          })
        } else {
          console.error('获取权益列表失败:', res.msg)
          // 恢复loading状态
          this.setData({
            [`activityLevels[${levelIndex}].rightsLoading`]: false,
            [`activityLevels[${levelIndex}].rightsLoadingMore`]: false,
          })
        }
      } catch (error) {
        console.error('获取权益列表异常:', error)
        // 恢复loading状态
        this.setData({
          [`activityLevels[${levelIndex}].rightsLoading`]: false,
          [`activityLevels[${levelIndex}].rightsLoadingMore`]: false,
        })
      }
    },


    /**
     * 加载更多权益
     */
    loadMoreRights (e) {
      const { index } = e.currentTarget.dataset
      const levels = this.data.activityLevels
      const levelData = levels[index]
      
      if (!levelData || !levelData.rightsHasMore || levelData.rightsLoading || levelData.rightsLoadingMore || !levelData.currentCategoryId) return
      
      this.loadRightsList(index, levelData.currentCategoryId, false)
    },
   
    getTicket ()  {
      if(!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      if(!this.data.userInfo.CardNo) {
        common.goRoutePage(`${this.data.obcUrl}?redirectUrl=${encodeURIComponent(this.pageUrl)}`, 'redirectTo')
        return
      }
      const {mallId, appId } = getApp().globalData

      getTicket({
        AppId: appId,
      }).then(res => {
        if(res.d.bizCode !== 1) {
          return
        }
        const {data: {openId, ...data}} = res.d
        if(openId) {
          this.receiveCoupon( openId)
          return
        }
        const pathParams = Array.from(Object.keys(data)).sort().reduce((res, n,i) => `${res}${i !== 0 ? '&' : ''}${n}=${data[n]}`, '')
        wx.navigateToMiniProgram({
          appId: mallId === 11572 ? 'wx83d57bea33b0e894' : 'wxb06799d602699f3e',
          path: `/tpjump/pages/openid?${pathParams}`,
          envVersion: wx.getAccountInfoSync().miniProgram.envVersion === 'release' ? 'release' : 'trial',
          success () {
            // 打开成功
          },
        })
      })
    },
  
  })
)
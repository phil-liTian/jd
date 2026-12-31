import { getMedalDetail, getCategoryListByActivityAndLevel } from '../../../extra/apis/xdActivity'
import common from '../../../utils/common'
export const levelBehavior = Behavior({
  data: {
    // 等级相关数据
    currentLevel: '',
    levelName: '',
    currentLevelId: null,
    levelProgress: {
      processValue: 0,
      nextValue: 0,
      targetCount: 0,
      progressCount: 0,
    },
    
    // 活动等级数据
    activityLevels: [],
    currentSwiperIndex: 0,
    originalLevelId: null,
    
    // 当前选中的分类
    currentCategoryId: '',
    
    // 活动ID
    activityId: null,
  },

  methods: {
    
    // 关闭业态弹窗
    closeCategoryModal () {
      this.setData({
        showCategoryModal: false,
      })
    },
  
    /**
     * 初始化等级信息（单等级页面使用）
     * @param {number} activityId - 活动ID
     * @param {number} levelId - 等级ID
     */
    async initLevelInfo (activityId, levelId) {
      if (!activityId || !levelId) return
      
      this.setData({
        activityId,
        currentLevelId: levelId,
      })
      
      // 获取等级详情
      await this.loadLevelDetail(levelId)
    },

    /**
     * 根据NeedMedal字段确定当前swiper索引（多等级页面使用）
     * @param {Array} levels - 等级数据数组
     */
    determineCurrentSwiperIndex (levels) {
      // 查找第一个NeedMedal为false的项
      const targetIndex = levels.findIndex(level => !level.NeedMedal)
      
      // 如果找到，则使用找到的索引；否则默认显示第一个
      const currentIndex = targetIndex !== -1 ? Math.max(0, targetIndex - 1) : levels.length - 1
      
      // 获取对应的等级ID
      const currentLevelId = levels[currentIndex] && levels[currentIndex].MedalId || null
      this.setData({
        currentSwiperIndex: currentIndex,
        currentLevelId: currentLevelId,
        levelName: levels[currentIndex] && levels[currentIndex].Name || '',
        originalLevelId: currentLevelId,
        originalLevelIndex: currentIndex,
      })
      
      // 获取当前等级的活动内容和勋章详情
      if (currentLevelId) {
        this.loadLevelData(currentIndex, currentLevelId)
      }
    },

    /**
     * 加载等级数据（活动内容和勋章详情）
     * @param {number} currentIndex - 当前索引
     * @param {number} currentLevelId - 当前等级ID
     * @param {boolean} loadBenefits - 是否加载权益列表（默认false，list页面需要，detail页面需要）
     */
    async loadLevelData (currentIndex, currentLevelId, loadBenefits = false) {
      try {
        const levels = this.data.activityLevels
        if (levels && levels[currentIndex] && levels[currentIndex].hasData) {
          return
        }
        
        // 并行执行异步操作
        const promises = [
          this.fetchActivityContent(currentIndex),
          this.loadLevelDetail(currentLevelId),
        ]
        
        // 如果需要加载权益，添加获取权益分类的请求
        if (loadBenefits) {
          promises.push(this.fetchBenefitList(currentIndex))
        }
        
        const results = await Promise.all(promises)
        let activityContent, medalDetail, benefitList
        
        if (loadBenefits) {
          [activityContent, medalDetail, benefitList] = results
        } else {
          [activityContent, medalDetail] = results
          benefitList = []
        }
        
        // 更新对应的等级数据
        if (levels && levels[currentIndex]) {
          const updatedLevels = [...levels]
          updatedLevels[currentIndex] = {
            ...updatedLevels[currentIndex],
            activityContent: activityContent,
            medalDetail: medalDetail,
            benefitList: benefitList || [],
            hasData: true,
          }
          
          this.setData({
            activityLevels: updatedLevels,
          })
        }
        
        console.log('等级数据加载完成:', { currentIndex, currentLevelId, activityContent, medalDetail, benefitList })
      } catch (error) {
        console.error('加载等级数据失败:', error)
      }
    },

    /**
     * 获取权益列表（detail页面使用）
     * @param {number} currentIndex - 等级索引
     */
    async fetchBenefitList (currentIndex) {
      try {
        const res = await getCategoryListByActivityAndLevel({
          activityId: this.data.activityId,
          level: currentIndex,
        })
        
        if (res.d.bizCode === 1) {
          const categoryList = res.d.data || []
          return categoryList.map(cat => ({
            name: cat.Name,
            id: cat.Id,
          }))
        }
        return []
      } catch (error) {
        console.error('获取权益列表失败:', error)
        return []
      }
    },

    /**
     * 获取活动内容（分类列表）
     * @param {number} currentIndex - 等级索引
     * @param {boolean} formatForTabs - 是否格式化为tabs格式（detail页面需要，list页面不需要）
     */
    async fetchActivityContent (currentIndex, formatForTabs = false) {
      try {
        // 使用现有的API获取分类列表作为活动内容
        const res = await getCategoryListByActivityAndLevel({
          activityId: this.data.activityId,
          level: currentIndex,
        })
        
        if (res.d.bizCode === 1) {
          const data = res.d.data || []
          const limitedData = data
          
          // 如果需要格式化为tabs格式
          if (formatForTabs) {
            return limitedData.map(cat => ({
              name: cat.Name,
              id: cat.Id,
            }))
          }
          
          return limitedData
        } else {
          console.error('获取等级内容失败:', res.msg)
          return null
        }
      } catch (error) {
        console.error('获取等级内容异常:', error)
        return null
      }
    },

    /**
     * swiper切换事件处理
     * @param {object} e - 事件对象
     */
    onSwiperChange (e) {
      const currentIndex = e.detail.current
      const levels = this.data.activityLevels
      
      if (levels && levels[currentIndex]) {
        const levelId = levels[currentIndex].MedalId
        
        this.setData({
          currentSwiperIndex: currentIndex,
          currentLevelId: levelId,
        })
        
        // 获取当前等级的活动内容和勋章详情
        this.loadLevelData(currentIndex, levelId)
      }
    },
    // 阻止swiper的触摸滑动
    onSwiperTouchMove () {
      return false
    },

    /**
     * 切换到上一级
     */
    onPrevLevel () {
      const currentIndex = this.data.currentSwiperIndex
      const levels = this.data.activityLevels
      
      if (currentIndex > 0 && levels && levels[currentIndex - 1]) {
        const newIndex = currentIndex - 1
        const levelId = levels[newIndex].MedalId
        
        this.setData({
          currentSwiperIndex: newIndex,
          currentLevelId: levelId,
        })
        
        this.loadLevelData(newIndex, levelId)
      }
    },

    /**
     * 切换到下一级
     */
    onNextLevel () {
      const currentIndex = this.data.currentSwiperIndex
      const levels = this.data.activityLevels
      
      if (levels && currentIndex < levels.length - 1 && levels[currentIndex + 1]) {
        const newIndex = currentIndex + 1
        const levelId = levels[newIndex].MedalId
        
        this.setData({
          currentSwiperIndex: newIndex,
          currentLevelId: levelId,
        })
        
        this.loadLevelData(newIndex, levelId)
      }
    },

    /**
     * 加载等级详情
     * @param {number} levelId - 等级ID
     * @param {boolean} updateData - 是否更新页面数据（默认true，list页面为false）
     * @returns {object} 勋章详情数据
     */
    async loadLevelDetail (levelId, updateData = true) {
      try {
        if(!common.isLogin()) {
          return {}
        }
        const res = await getMedalDetail({ medalId: levelId })
        
        if (res.m === 1) {
          const data = res.d || {}
          const item = data.missionList.find(n => n.unitType === 3) ||  {}
          const item2 = data.missionList.find(n => n.unitType === 5) ||  {}
          const medalDetail = {
            processValue: item.progressCount / item.targetCount * 100,
            nextValue: parseFloat((item.targetCount - item.progressCount).toFixed(2)),
            nextValue2: parseFloat((item2.targetCount - item2.progressCount).toFixed(2)) || 0,
            targetCount: item.targetCount,
            targetCount2: item2.targetCount,
            progressCount: item.progressCount,
            remark: data.remark || '',
            level: res.d.level || 1,
          }
          
          if (updateData) {
            this.setData({
              levelProgress: {
                processValue: medalDetail.processValue,
                nextValue: medalDetail.nextValue,
                targetCount: medalDetail.targetCount,
                progressCount: medalDetail.progressCount,
                remark: medalDetail.remark,
              },
              currentLevel: medalDetail.level,
            })
          }
          
          return medalDetail
        } else {
          console.error('获取等级详情失败:', res.msg)
          return null
        }
      } catch (error) {
        console.error('获取等级详情异常:', error)
        return null
      }
    },
  },
})
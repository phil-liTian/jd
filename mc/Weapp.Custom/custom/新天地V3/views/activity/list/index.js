// views/activity/list/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight: '',
      bannerUrl: '', // 顶部图片URL
      loading: false, //加载状态
      activityListJson: {
        PromotionDisplayStyle: 1, //列表风格
        type: 1,
        PromotionModelList: [], //列表数据
      }, //活动列表
      activOldListJson: {
        PromotionDisplayStyle: 1, //列表风格
        type: 1,
        PromotionModelList: [], //列表数据
      }, //往期回顾列列表

      navBarData: [], //活动大分类数据
      hiddenMask: true, //是否隐藏遮罩层
      activeNavIndex: -1, //当前展开下拉的导航索引，-1表示无
      pageIndex: 0, //正常页数
      pageSize: 10, //数量
      loadText: '', //加载提醒文案
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案
      isOver: false, //是否结束加载数据（正常）
      isOldOver: false, //是否结束加载数据（往期回顾）
      isLookBackShow: true, //是否需要展示往期优惠列表（true：展示）
      sortData: [], // 默认排序数据

      firstFilterData: [], // 筛选左侧数据
      secondFilterData: [], // 筛选右侧数据
      isopenDatePick: false,
      localData: {
        //一级分类ID
        oneID: -1,
        //二级分类ID
        twoID: -1,
        //排序 0:正序 1:倒序
        Sort: 6,
        //专享标签 ActLabel
        ActLabel: '',
        //特色筛选 ActSelLabel
        ActSelLabel: '',
        //时间筛选 StartTime / EndTime
        StartTime: null,
        EndTime: null,
      },
      myActivity: '', //我的活动
      calendarBgImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/actipic.png', //活动日历背景图
      triggred: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let cateID = options.cateID
      let subCateID = options.subCateID
      let localData = this.data.localData
      // 处理 cateID 可能包含 "|" 分隔的多级分类，如 "2044|2440"
      // 第一级作为 CategoryID，第二级作为 SubCategoryID
      if (cateID && String(cateID).indexOf('|') !== -1) {
        const parts = String(cateID).split('|')
        cateID = parts[0]
        subCateID = parts[1] || subCateID
      }
      localData.oneID = cateID
      localData.twoID = subCateID
      var that = this

      // 固定标签列表(写死):文化/潮流/运动/亲子/宠物/绿色
      // 背景色 3 色循环 #F7BF89 / #F7D0A9 / #FEE8D3(字体 #8D4C0D)
      // 绿色特殊色:背景 #C8EC9D,字体 #234105
      var labelColors = ['#F7BF89', '#F7D0A9', '#FEE8D3']
      // 标签筛选项固定列表（URL 参数 tag 仅作为初始筛选条件，不改选项列表）
      var labelKeys = ['文化', '潮流', '运动', '亲子', '宠物', '绿色']
      // tag 作为初始选中的标签筛选条件（需解码）
      var initTag = options.tag ? decodeURIComponent(options.tag) : ''
      // 三色循环规则:绿色始终使用特殊色,不占用循环序号;其余标签按可视顺序(跳过绿色)依次循环取色
      var colorIdx = 0
      var labelList = labelKeys.map(function (name) {
        var isGreen = name === '绿色'
        var bg, color
        if (isGreen) {
          bg = '#C8EC9D'
          color = '#234105'
        } else {
          bg = labelColors[colorIdx % 3]
          color = '#8D4C0D'
          colorIdx++
        }
        return {
          key: name,
          label: name,
          bg: bg,
          color: color,
          selected: initTag === name,
        }
      })

      // 专享下拉选项固定列表（URL 参数 stag 仅作为初始筛选条件，不改选项列表）
      var exclusiveOptions = [
        { key: '', label: '默认' },
        { key: '业主专享', label: '业主专享' },
        { key: '办公专享', label: '办公专享' },
        { key: '黑金专享', label: '黑金专享' },
      ]
      // stag 作为初始选中的专享筛选条件（需解码）
      var initStag = options.stag ? decodeURIComponent(options.stag) : ''
      var exclusiveTitle = '你的专享'
      var exclusiveSelected = false
      if (initStag) {
        var matchedOpt = exclusiveOptions.find(function (opt) { return opt.key === initStag })
        if (matchedOpt) {
          exclusiveTitle = matchedOpt.label
          exclusiveSelected = true
        }
      }

      //顶部筛选导航——只保留:你的专享(下拉) + 固定标签横滑筛选
      var listNavData = [
        {
          type: 'exclusive',
          index: 0,
          title: exclusiveTitle,
          defaultTitle: '你的专享', // 保存默认标题
          eventName: 'onNavTap',
          selected: exclusiveSelected,
          hasDropdown: true,
          options: exclusiveOptions,
          activeOption: initStag,
        },
        {
          type: 'label',
          index: 1,
          title: '',
          eventName: '', // 标签使用独立的 onLabelTap,不走通用 nav 分派
          selected: !!initTag,
          hasDropdown: false,
          labels: labelList,
        },
      ]
      
      let myActivity = `a/hui/${getApp().globalData.mallId}/activity/SignUpRecord`
      // 将 URL 参数的初始筛选条件写入 localData，使首屏请求即带筛选
      localData.ActLabel = initStag || ''
      localData.ActSelLabel = initTag || ''
      this.setData({
        navBarData: listNavData,
        localData: localData,
        myActivity: myActivity,
        activeNavIndex: -1,
      })
      // 获取分类数据
      this.getInitData()
      // 获取分类数据
      this.getActivList(true)

      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function (res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight,
          })
        },
      })
    },

    /**
     * 构建活动费用文案，与详情页底部左侧展示口径保持一致
     * 依据列表接口 PayType 分流：
     *   0 免费参与 / 1 仅积分 / 2 仅金额 / 3 积分+金额混合
     */
    buildActFeeText: function (item) {
      var jifen = getApp().globalData.jifen || '积分'
      // 数字格式化：去掉多余小数（2000.0 -> 2000，80.5 -> 80.5）
      var fmt = function (n) {
        return parseFloat(n || 0)
      }
      var bonus = fmt(item.PayBonus)
      var amount = fmt(item.PayAmount)
      switch (item.PayType) {
      case 1: // 仅积分
        return bonus + jifen
      case 2: // 仅金额
        return `${amount}元`
      case 3: // 积分+金额混合
        return `${bonus + jifen}+ ${amount}元`
      case 0: // 免费
      default:
        return '免费'
      }
    },

    /**
     * 构建日期显示文案与周几
     * 同一天：captiontime = "2026.08.06 09:00"，weekday = "周四"
     * 跨天：  captiontime = "2026.08.06 - 2026.08.31"，无 weekday
     */
    buildActCaptionTime: function (item) {
      var startDate = item.StartTime ? new Date(item.StartTime) : null
      var endDate = item.EndTime ? new Date(item.EndTime) : null
      if (startDate && endDate) {
        var startDay = `${startDate.getFullYear()}-${startDate.getMonth() + 1}-${startDate.getDate()}`
        var endDay = `${endDate.getFullYear()}-${endDate.getMonth() + 1}-${endDate.getDate()}`
        if (startDay === endDay) {
          item.captiontime = common.dateFormat(item.StartTime, 'yyyy.MM.dd HH:mm')
          item.weekday = ['周日','周一','周二','周三','周四','周五','周六'][startDate.getDay()]
          return
        }
      }
      item.captiontime = `${common.dateFormat(item.StartTime, 'yyyy.MM.dd')} - ${common.dateFormat(item.EndTime, 'yyyy.MM.dd')}`
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 获取分类数据（已移除 GetCategoryListAll，改为固定标签筛选）
     */
    getInitData: function () {
      // 空实现:分类数据已由固定标签替换,不再远程拉取
    },

    /**
     * 获取活动列表数据
     */
    getActivList: function (isFirst) {
      let that = this
      let isOldOver = this.data.isOldOver
      let isLookBackShow = this.data.isLookBackShow
      let isOver = this.data.isOver
      if (isOldOver) {
        return
      } //往期活动加载完
      // if (isLookBackShow && isOver && !isOldOver) {
      //   // 需加载往期 + 有效期活动数据加载完 + 往期未加载完
      //   let pageIndex = this.data.pageIndex
      //   pageIndex++
      //   this.setData({
      //     loading: true,
      //     pageIndex: pageIndex,
      //     hasNoDataText: false,
      //     hasLoadingText: true,
      //     loadText: '正在加载中...',
      //   })
      //   this.getActivOldList(isFirst)
      // }
      if (isOver) {
        return
      } ////有效期数据加载完
      let pageIndex = this.data.pageIndex
      pageIndex++
      this.setData({
        loading: true,
        pageIndex: pageIndex,
        hasNoDataText: false,
        hasLoadingText: true,
        loadText: '正在加载中...',
      })
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Sort = 6
      postData.ActLabel = this.data.localData.ActLabel || null
      postData.ActSelLabel = this.data.localData.ActSelLabel || null
      postData.CategoryID = this.data.localData.oneID
      postData.SubCategoryID = this.data.localData.twoID == 0 ? null : this.data.localData.twoID
      postData.StartTime = this.data.localData.StartTime || null
      postData.EndTime = this.data.localData.EndTime || null
      postData.PageIndex = this.data.pageIndex
      postData.PageSize = this.data.pageSize

      let calendarBgImg = this.data.calendarBgImg
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetXtdActList`, postData, {
        successCallback: function (res) {
          
          var proList = res.d && Array.isArray(res.d) ? res.d : []

          let activityListJson = that.data.activityListJson
          if (isFirst) {
            activityListJson.PromotionModelList = []
          }
          if (proList.length == 0 && activityListJson.PromotionModelList.length == 0) {
            that.setData({
              hasNoDataText: true,
              hasLoadingText: false,
              loading: false,
              triggred: false,
              activityListJson: activityListJson,
            })
            return
          }
          if (proList && proList.length > 0) {
            for (var i in proList) {
              proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${proList[i].ID}`
              // 统一图片处理
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 750, 340, 1, 80, 'jpg')
              
              // 日期格式化
              that.buildActCaptionTime(proList[i])
              
              // 状态映射
              let status = proList[i].Status
              if (status == 1) {
                proList[i].flag = 'flag2'
              } else if (status == 2) {
                proList[i].flag = 'flag1'
              } else if (status == 3) {
                proList[i].flag = 'flag3'
              }

              // 费用文案：与详情页底部左侧展示口径保持一致
              // 组合：免费 / 积分 / 金额 / 积分+金额混合 / 隐藏费用提示
              proList[i].feeText = that.buildActFeeText(proList[i])
              
              // 头像处理
              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'https://i1.mallcoo.cn/sp_mall/8edfcd06-f44b-4ee8-85d8-c69683ca7a03.png'
                  } else {
                    if (proList[i].Avatars[n].indexOf('http') == -1) {
                      proList[i].Avatars[n] = common.formatImgUrl(proList[i].Avatars[n], 32, 32, 1, 80)
                    }
                  }
                }
              }
              activityListJson.PromotionModelList.push(proList[i])
            }
          }
          if (proList.length < that.data.pageSize) {
            that.setData({
              isOver: true,
              hasNoDataText: false,
              hasLoadingText: true,
              loadText: '以上为全部',
            })
          }
          that.setData({
            loading: false,
            activityListJson: activityListJson,
            triggred: false,
          })
          // 需加载往期 + 有效期活动数据 + 往期未加载完
          // if (isLookBackShow && that.data.isOver && !that.data.isOldOver) {
          //   that.setData({
          //     pageIndex: 1,
          //   })
          //   that.getActivOldList(isFirst)
          // }
        },
        errorCallback: function (res) {
          that.setData({
            triggred: false,
          })
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    /**
     * 获取往期回顾列表数据
     */
    getActivOldList: function (isFirst) {
      let that = this

      this.setData({
        loading: true,
      })
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Sort = this.data.localData.Sort
      postData.ActLabel = this.data.localData.ActLabel || null
      postData.ActSelLabel = this.data.localData.ActSelLabel || null
      postData.CategoryID = this.data.localData.oneID
      postData.SubCategoryID = this.data.localData.twoID == 0 ? null : this.data.localData.twoID
      postData.StartTime = this.data.localData.StartTime || null
      postData.EndTime = this.data.localData.EndTime || null
      postData.PageIndex = this.data.pageIndex
      postData.PageSize = this.data.pageSize
      // 往期回顾：通过 Status=3 过滤已结束活动，或后端通过 dataType 控制
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetXtdActList`, postData, {
        successCallback: function (res) {
          // 新接口返回格式：res.d 直接是数组
          var proList = res.d && Array.isArray(res.d) ? res.d : []
          let activOldListJson = that.data.activOldListJson
          if (isFirst) {
            activOldListJson.PromotionModelList = []
          }
          if (proList.length == 0 && activOldListJson.PromotionModelList.length == 0) {
            let tips = '暂无数据'
            that.setData({
              hasNoDataText: true,
              hasLoadingText: false,
            })
            if (that.data.activityListJson.PromotionModelList.length > 0) {
              tips = '以上为全部'
              that.setData({
                hasNoDataText: false,
                hasLoadingText: true,
              })
            }
            that.setData({
              loadText: tips,
              loading: false,
              activOldListJson: activOldListJson,
            })
            return
          }
          if (proList && proList.length > 0) {
            for (var i in proList) {
              let version = proList[i].Version
              if (version == 2) {
                proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${proList[i].ID}`
              } else {
                proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${proList[i].ID}`
              }
              // 统一图片处理
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 750, 340, 1, 80, 'jpg')
              // 日期格式化
              that.buildActCaptionTime(proList[i])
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
                    proList[i].Avatars[n] = 'https://i1.mallcoo.cn/sp_mall/8edfcd06-f44b-4ee8-85d8-c69683ca7a03.png'
                  } else {
                    if (proList[i].Avatars[n].indexOf('http') == -1) {
                      proList[i].Avatars[n] = common.formatImgUrl(proList[i].Avatars[n], 32, 32, 1, 80)
                    }
                  }
                }
              }
              proList[i].type = that.data.type
              // 费用文案：与详情页底部左侧展示口径保持一致
              proList[i].feeText = that.buildActFeeText(proList[i])
              activOldListJson.PromotionModelList.push(proList[i])
            }
          }
          if (proList.length < that.data.pageSize) {
            that.setData({
              isOldOver: true,
              hasNoDataText: false,
              hasLoadingText: true,
              loadText: '以上为全部',
            })
          }
          that.setData({
            loading: false,
            activOldListJson: activOldListJson,
          })
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    /**
     * 排序按钮点击 - 切换正序/倒序
     */
    onSortTap: function (e) {
      var navData = this.data.navBarData
      var sortItem = navData[0] // 排序是第一个
      
      // 切换排序方式
      var newOption = sortItem.activeOption === '0' ? '1' : '0'
      sortItem.activeOption = newOption
      
      // 更新 localData
      var localData = this.data.localData
      localData.Sort = parseInt(newOption)
      
      this.setData({
        navBarData: navData,
        localData: localData,
        pageIndex: 0,
        isOver: false,
        isOldOver: false,
        'activOldListJson.PromotionModelList': [],
        showCalendarDropdown: false, // 关闭日历下拉
        hiddenMask: true, // 关闭遮罩
        activeNavIndex: -1,
      })
      
      // 重新请求列表
      this.getActivList(true)
    },

    /**
     * 标签筛选项点击（可选中/可取消，单选）
     * data-key = 标签名（如 "运动友好"），与老"分类筛选"交互一致
     */
    onLabelTap: function (e) {
      var key = e.currentTarget.dataset.key
      var navData = this.data.navBarData
      var labelNav = navData.find(function (item) { return item.type === 'label' })
      if (!labelNav) return

      var localData = this.data.localData
      var currentSelected = null
      labelNav.labels.forEach(function (lb) {
        if (lb.selected) currentSelected = lb.key
      })

      if (currentSelected === key) {
        // 再次点击已选中的:取消选中
        labelNav.labels.forEach(function (lb) { lb.selected = false })
        localData.ActSelLabel = ''
        labelNav.selected = false
      } else {
        // 切到新的标签(单选)
        labelNav.labels.forEach(function (lb) { lb.selected = (lb.key === key) })
        localData.ActSelLabel = key
        labelNav.selected = true
      }

      this.setData({
        navBarData: navData,
        localData: localData,
        pageIndex: 0,
        isOver: false,
        isOldOver: false,
        'activOldListJson.PromotionModelList': [],
        showCalendarDropdown: false,
        hiddenMask: true,
        activeNavIndex: -1,
      })

      this.getActivList(true)
    },

    /**
     * 切换顶部选项卡（点击导航项展开/收起下拉框）
     */
    onNavTap: function (e) {
      var index = e.currentTarget.dataset.index
      var item = this.data.navBarData[index]
      
      // 没有下拉框的项不处理
      if (!item.hasDropdown) {
        return
      }
      
      // 如果当前已展开，点击同一个收起；否则展开
      var activeNavIndex = this.data.activeNavIndex === index ? -1 : index
      
      // 切换选中状态（排序项始终选中）
      this.data.navBarData.forEach(function (navItem, i) {
        if (navItem.type === 'sort') {
          navItem.selected = true
        } else {
          navItem.selected = (i === index)
        }
      })
      
      this.setData({
        activeNavIndex: activeNavIndex,
        navBarData: this.data.navBarData,
        hiddenMask: activeNavIndex === -1,
        showCalendarDropdown: false, // 关闭日历下拉
      })
    },

    /**
     * 下拉选项点击
     */
    onNavOptionTap: function (e) {
      var navIndex = e.currentTarget.dataset.navIndex
      var optionKey = e.currentTarget.dataset.optionKey
      var navData = this.data.navBarData
      
      // 更新选中项
      navData[navIndex].activeOption = optionKey
      
      // 更新标题：选择"默认"时恢复初始标题，否则显示选中项的 label
      if (optionKey === '') {
        // 选择默认，恢复初始标题
        navData[navIndex].title = navData[navIndex].defaultTitle
        navData[navIndex].selected = false
      } else {
        // 选择具体选项，显示选中项的 label
        var optionItem = navData[navIndex].options.find(function (opt) {
          return opt.key === optionKey
        })
        if (optionItem) {
          navData[navIndex].title = optionItem.label
          navData[navIndex].selected = true
        }
      }
      
      // 排序项始终选中
      navData.forEach(function (navItem) {
        if (navItem.type === 'sort') {
          navItem.selected = true
        }
      })
      
      // 根据类型更新 localData
      var localData = this.data.localData
      if (navData[navIndex].type === 'sort') {
        localData.Sort = parseInt(optionKey)
      } else if (navData[navIndex].type === 'exclusive') {
        localData.ActLabel = optionKey || ''
      } else if (navData[navIndex].type === 'feature') {
        localData.ActSelLabel = optionKey || ''
      } else if (navData[navIndex].type === 'time') {
        // 时间筛选：计算 StartTime / EndTime
        var timeResult = this.calcTimeRange(optionKey)
        localData.StartTime = timeResult.StartTime
        localData.EndTime = timeResult.EndTime
      }
      
      this.setData({
        navBarData: navData,
        localData: localData,
        activeNavIndex: -1,
        hiddenMask: true,
        pageIndex: 0,
        isOver: false,
        isOldOver: false,
        'activOldListJson.PromotionModelList': [],
        showCalendarDropdown: false, // 关闭日历下拉
      })
      
      // 重新请求列表
      this.getActivList(true)
    },

    /**
     * 计算时间范围
     * @param {string} key - 时间筛选key
     * @returns {{StartTime: string|null, EndTime: string|null}}
     */
    calcTimeRange: function (key) {
      var now = new Date()
      var result = { StartTime: null, EndTime: null }
      if (!key) return result
      
      // 格式化
      var fmt = function (d) {
        return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
      }
      
      // 日期加减
      var addDays = function (d, n) {
        var nd = new Date(d)
        nd.setDate(nd.getDate() + n)
        return nd
      }
      
      var day = now.getDay() // 0=周日
      
      if (key === 'weekend') {
        // 本周末：周六到周日
        var sat = day === 0 ? addDays(now, -1) : (day === 6 ? now : addDays(now, 6 - day))
        var sun = day === 0 ? now : (day === 6 ? addDays(now, 1) : addDays(now, 7 - day))
        result.StartTime = fmt(sat)
        result.EndTime = fmt(sun)
      } else if (key === 'week') {
        // 一周内：今天到第7天
        result.StartTime = fmt(now)
        result.EndTime = fmt(addDays(now, 6))
      } else if (key === 'month') {
        // 一月内：今天到第30天
        result.StartTime = fmt(now)
        result.EndTime = fmt(addDays(now, 29))
      } else if (key === 'year') {
        // 一年内：今天到一年后前一天
        result.StartTime = fmt(now)
        result.EndTime = fmt(addDays(now, 364))
      }
      
      return result
    },

    // 点击遮罩
    resetBoxStatus: function () {
      this.setData({
        hiddenCateBox: true,
        hiddenFilterBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
        activeNavIndex: -1,
        showCalendarDropdown: false, // 关闭日历下拉
      })
    },
    openCalendar () {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      let startDate = this.data.localData.StartTime || ''
      let endDate = this.data.localData.EndTime || ''
      // 显示日历下拉面板
      this.setData({
        showCalendarDropdown: true,
        hiddenMask: false,
        activeNavIndex: -1,
      })
      this.selectComponent('#canlender-activity').showCalendar(startDate, endDate)
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    loadMore: function () {
      let loading = this.data.loading
      if (!loading) {
        this.getActivList(false)
      }
    },

    getSelectData (e) {
      let startDate = e.detail.startDate || ''
      let endDate = e.detail.endDate || ''
      let localData = this.data.localData
      let navData = this.data.navBarData
      
      // 日历范围选择：开始日期和结束日期
      localData.StartTime = startDate || null
      localData.EndTime = endDate || null
      
      // 清空时间筛选下拉选项
      let timeNav = navData.find(item => item.type === 'time')
      if (timeNav) {
        timeNav.activeOption = ''
        timeNav.selected = false
      }
      
      // 如果清空日历，恢复默认标题
      if (!startDate && !endDate) {
        let timeNav = navData.find(item => item.type === 'time')
        if (timeNav) {
          timeNav.title = timeNav.defaultTitle
        }
      }
      
      this.setData({
        localData: localData,
        navBarData: navData,
        pageIndex: 0,
        scrollTop: 0,
        isOver: false,
        isOldOver: false,
        showCalendarDropdown: false,
        hiddenMask: true,
      })
      this.getActivList(true)
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        title: '活动',
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      return {
        title: '活动',
      }
    },
    /**
     * 跳转到往期回顾页面(同列表结构,DataType=1)
     */
    gotoPastReview: function () {
      var url = `${this.domain}a/hui/${getApp().globalData.mallId || ''}/promotion/pastReview?DataType=1`
      if (common && common.goRoutePage) {
        common.goRoutePage(url, 'navigateTo')
      } else {
        wx.navigateTo({
          url: '/views/activity/pastReview/index?DataType=1',
        })
      }
    },
    onRefresh: function () {
      if (this.data.loading) {
        return
      }
      this.setData({
        'activityListJson.PromotionModelList': [],
        'activOldListJson.PromotionModelList': [],
        pageIndex: 0,
        triggred: true,
        isOver: false,
        isOldOver: false,
      })
      this.getInitData()
      this.getActivList(true)
    },
  })
)

const master = require("../../utils/app/master.js")
const common = require("../../utils/common.js")
import {
  getUserAndMallCard2,
  getGrowthValueCondition,
  getGrowthValueList,
} from "../../extra/apis/common.js"
Page(
  master.build({
    data: {
      bottomHeight: 0,
      activeTab: "consume",
      memberLevels: {
        current: { value: 0, name: "" },
        minValue: { value: 0, name: "" },
        maxValue: { value: 0, name: "" },
      },
      userAvatar: "",
      cardData: {},
      memberLevelData: {},
      showItemContent: false,
      recordList: {
        List: [],
        NearExpireGrowthValue: 0,
      }, // 历史记录
      pageIndex: 1,
      pageSize: 10,
      hasMore: true,
      loading: false,
      showProgress: false, // 控制进度条是否显示
    },
    onLoad() {
      this.safeAreaHandle()
      if (common.isLogin()) {
        this.getMallCard()
        this.getUserAndMallCard2()
      }
    },

    async safeAreaHandle() {
      let {
        screenHeight,
        pixelRatio,
        safeArea: { bottom },
      } = await wx.getWindowInfo()
      this.setData({
        bottomHeight: (screenHeight - bottom) * pixelRatio,
      })
    },

    // 上拉加载更多
    onReachBottom() {
      if (this.data.hasMore && !this.data.loading && this.data.cardData.UID) {
        this.setData({
          pageIndex: this.data.pageIndex + 1,
        })
        this.getHistoryList(this.data.cardData.UID)
      }
    },

    async switchTab(e) {
      const tab = e.currentTarget.dataset.tab
      if (tab === this.data.activeTab) return
      await new Promise(resolve => {
        this.setData(
          {
            activeTab: tab,
            pageIndex: 1, // 重置页码
            recordList: { List: [], NearExpireGrowthValue: 0 }, // 清空列表
            hasMore: true, // 重置加载状态
            loading: false,
          },
          resolve,
        )
      })
      this.calculateShowProgress()
      await this.updateMemberLevels()
      if (this.data.showProgress) {
        await this.drawMemberProgress()
      }
      if (this.data.cardData.UID) {
        await this.getHistoryList(this.data.cardData.UID, tab)
      }
    },


    // 查看更多
    showRecordMore(e) {
      const index = e.currentTarget.dataset.index
      const showContent = !this.data.recordList.List[index].showContent
      this.setData({
        [`recordList.List[${index}].showContent`]: showContent,
      })
    },

    // 在获取数据后计算
    calculateShowProgress() {
      const { memberLevelData, activeTab } = this.data
      let showProgress = false
      if (activeTab === "consume") {
        showProgress = memberLevelData.ConsumeGrowthRule?.length > 0
      } else if (activeTab === "property") {
        showProgress =
          memberLevelData.AssetGrowthRule?.length > 0
      }
      this.setData({ showProgress })
    },

    // 在获取数据后计算
    calculateShowProgress() {
      const { memberLevelData, activeTab } = this.data;
      let showProgress = false;
      if (activeTab === 'consume') {
          showProgress = memberLevelData.ConsumeGrowthRule?.length > 0;
      } else if (activeTab === 'property') {
          showProgress = memberLevelData.AssetGrowthRule?.length > 0 && memberLevelData.CurrentAssetGrowthValue;
      }
      this.setData({ showProgress });
    },

    // 更新进度条
    updateMemberLevels() {
      try {
        
      
        this.setData({
          memberLevels: {
            current: { value: 0, name: "" },
            minValue: { value: 0, name: "" },
            maxValue: { value: 0, name: "" },
          },
        })
        const { memberLevelData, activeTab } = this.data
        if (!memberLevelData || Object.keys(memberLevelData).length === 0) return
        // 获取当前值和规则
        const currentValue =
          parseInt(
            activeTab === "consume"
              ? memberLevelData.CurrentConsumeGrowthValue
              : memberLevelData.CurrentAssetGrowthValue,
          ) || 0
        const growthRules =
          (activeTab === "consume"
            ? memberLevelData.ConsumeGrowthRule
            : memberLevelData.AssetGrowthRule) || []
        const currentCardLevel = memberLevelData.CurrentCardLevel
      
        if (growthRules.length === 0) return
        
        // 按GrowthValue排序用于找最小值
        const sortedByGrowth = [...growthRules].sort((a, b) => a.GrowthValue - b.GrowthValue)
        // 按CardLevel排序用于找最大值
        const sortedByLevel = [...growthRules].sort((a, b) => a.CardLevel - b.CardLevel)
        
        // 找到小于或等于当前成长值的最大的等级（作为minValue）
        let minLevelRule = null
        for (let i = sortedByGrowth.length - 1; i >= 0; i--) {
          if (sortedByGrowth[i].GrowthValue <= currentValue) {
            minLevelRule = sortedByGrowth[i]
            break
          }
        }
        
        // 找到大于当前CardLevel的最接近的等级（作为maxValue）
        let maxLevelRule = null
        for (let i = 0; i < sortedByLevel.length; i++) {
          if (sortedByLevel[i].CardLevel > currentCardLevel) {
            maxLevelRule = sortedByLevel[i]
            break
          }
        }
        
        let minValue,
          maxValue,
          currentName = "",
          minName = "",
          maxName = ""
        
        // 获取当前等级名称
        const currentRule = sortedByLevel.find(
          rule => rule.CardLevel === currentCardLevel,
        )
        currentName = currentRule ? currentRule.CardTitle : ""
        
        // 设置最小值（基于成长值）
        if (minLevelRule) {
          minValue = minLevelRule.GrowthValue
          minName = minLevelRule.CardTitle
        } else {
          minValue = 0
          minName = ""
        }
        
        // 设置最大值（基于卡等级）
        if (maxLevelRule) {
          maxValue = maxLevelRule.GrowthValue
          maxName = maxLevelRule.CardTitle
        } else if (currentRule) {
          // 已达到最高等级，使用当前等级
          maxValue = currentRule.GrowthValue
          maxName = currentRule.CardTitle
        } else {
          // 异常情况，使用默认值
          maxValue = currentValue > 0 ? currentValue : 100
          maxName = ""
        }

        // 兼容处理：当左侧最小值大于或等于右侧最大值时，左侧最小值应该取前一个等级
        if (minValue >= maxValue && sortedByGrowth.length > 1) {
          const currentMinIndex = sortedByGrowth.findIndex(rule => rule.GrowthValue === minValue);
          // 如果不是第一个元素，则取前一个作为最小值
          if (currentMinIndex > 0) {
            minValue = sortedByGrowth[currentMinIndex - 1].GrowthValue;
            minName = sortedByGrowth[currentMinIndex - 1].CardTitle;
          }
        }
        this.setData({
          memberLevels: {
            current: { value: currentValue, name: currentName },
            minValue: { value: minValue, name: minName },
            maxValue: { value: maxValue, name: maxName },
          },
        })
      } catch (error) {
        console.error('error', error)
      }
    },



    goLevelDescription() {
      const gotoUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/levelIntroduction/index`;
      common.goRoutePage(gotoUrl);
    },

    // 获取用户和商城卡信息
    getUserAndMallCard2() {
      getUserAndMallCard2({ MallId: getApp().globalData.mallId })
        .then(res => {
          if (!res?.d?.Avatar) return
          const tempUrl = common.formatImgUrl(res.d.Avatar, 110, 110)
          this.setData({
            userAvatar: tempUrl || getApp().globalData.defaultImgUrl,
          })
        })
        .catch(err => {
          console.error("card2 error", err)
        })
    },

    // 获取会员名称和等级
    getMallCard: function() {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(
        `${getApp().globalData.domain}api/user/MallCard/Get`,
        postData,
        {
          successCallback: function(res) {
            let data = res.d
            if (data != null) {
              self.setData({
                cardData: {
                  CardLevel: data.CardLevel,
                  CardTitle: data.CardTitle,
                  UID: data.UID,
                },
              })
              self.setData({ pageIndex: 1 })
              self.getMemberLevel(data.UID) // 根据uid调成长值等级接口
              self.getHistoryList(data.UID) // 根据uid调成长值明细列表接口
            }
          },
          errorCallback: function(res) {
            wx.showToast({
              icon: "none",
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        },
      )
    },

    // 获取历史记录
    async getHistoryList(uid, activeTab = null) {
      if (this.data.loading) return // 防止重复请求
      this.setData({ loading: true })
      try {
        const currentTab = activeTab || this.data.activeTab
        const params = {
          MallID: getApp().globalData.mallId,
          UserID: uid,
          PageIndex: this.data.pageIndex,
          PageSize: this.data.pageSize,
          Type: currentTab === "consume" ? 1 : 2, // 类型 1-消费 2-不动产
        }
        const res = await getGrowthValueList(params)
        if (res.d && res.d.List && res.d.List.length > 0) {
          const newList = res.d.List.map(item => ({
            ...item,
            showContent: false,
            CreateTime: this.formatDateTime(item.CreateTime, "format", true),
            ExpireTime: this.formatDateTime(item.ExpireTime, "format", true),
          }))

          let updatedList
          if (this.data.pageIndex === 1) {
            // 第一页或切换tab时，直接替换
            updatedList = newList
          } else {
            // 后续页面，追加到现有列表
            updatedList = [...this.data.recordList.List, ...newList]
          }
          this.setData({
            recordList: {
              List: updatedList,
              NearExpireGrowthValue:
                res.d.NearExpireGrowthValue ||
                this.data.recordList.NearExpireGrowthValue,
            },
            hasMore: newList.length >= this.data.pageSize, // 判断是否还有更多数据
            loading: false,
          })
        } else {
          // 没有数据
          if (this.data.pageIndex === 1) {
            this.setData({
              recordList: { List: [], NearExpireGrowthValue: 0 },
            })
          }
          this.setData({
            hasMore: false,
            loading: false,
          })
        }
      } catch (error) {
        console.error(error)
        this.setData({
          loading: false,
          hasMore: false,
        })
      }
    },

    async getMemberLevel(uid) {
      try {
        const params = {
          MallID: getApp().globalData.mallId,
          UserID: uid,
        }
        const res = await getGrowthValueCondition(params);
        if (res && res.d) {
          res.d.EndTime = this.formatDateTime(res.d.EndTime, "", false)
          res.d.CurrentConsumeGrowthValue = Math.floor(
            res.d.CurrentConsumeGrowthValue,
          )
          if (res.d.CurrentAssetGrowthValue) {
            res.d.CurrentAssetGrowthValue = Math.floor(
              res.d.CurrentAssetGrowthValue,
            )
          }
          this.setData({
            memberLevelData: res.d,
          })
          this.calculateShowProgress()
          this.updateMemberLevels() // 更新会员等级数据
          if (this.data.showProgress) {
            this.drawMemberProgress() // 重新绘制进度条
          }
        }
      } catch (error) {
        console.error("err", error)
      }
    },


    drawMemberProgress() {
      const query = wx.createSelectorQuery()
      query
        .select("#progressCanvas")
        .fields({ node: true, size: true })
        .exec(res => {
          const canvas = res[0].node
          const ctx = canvas.getContext("2d")
          const dpr = wx.getWindowInfo().pixelRatio
          canvas.width = res[0].width * dpr
          canvas.height = res[0].height * dpr
          ctx.scale(dpr, dpr)
          const canvasWidth = res[0].width
          const canvasHeight = res[0].height

          // 处理最大值和最小值相等的情况
          let maxValue = this.data.memberLevels.maxValue.value
          let minValue = this.data.memberLevels.minValue.value
          if (
            maxValue === minValue &&
            this.data.memberLevels.current.value > maxValue
          ) {
            // 已达到最高等级且超出该等级要求，设置一个合理的最大值用于显示
            maxValue = this.data.memberLevels.current.value
          }

          this.drawProgress(
            ctx,
            canvasWidth,
            canvasHeight,
            this.data.memberLevels.current.value,
            this.data.memberLevels.maxValue.value,
          )
        })
    },

    drawProgress(ctx, width, height, currentValue, maxValue) {
      const config = {
        centerX: width / 2,
        centerY: -400,
        radius: 450,
        lineWidth: 3,
        startAngle: Math.PI - Math.PI / 3,
        endAngle: Math.PI / 3,
      }
      const minVal = this.data.memberLevels.minValue.value
      const maxVal = this.data.memberLevels.maxValue.value
      const clampedValue = Math.max(minVal, Math.min(maxVal, currentValue))
      // const relativeProgress = (clampedValue - minVal) / (maxVal - minVal);
      // 防止除零错误
      let relativeProgress
      if (maxVal === minVal) {
        relativeProgress = 1 // 设置为满进度
      } else {
        relativeProgress = (clampedValue - minVal) / (maxVal - minVal)
      }
      const progress = 0.2 + 0.6 * relativeProgress
      const totalAngle = config.startAngle - config.endAngle
      ctx.clearRect(0, 0, width, height)
      // 绘制背景渐变弧线
      const backgroundGradient = this.createArcGradient(
        ctx,
        config,
        "#E5E5E5",
        "#FFD79D",
      )
      this.drawArc(
        ctx,
        config,
        config.startAngle,
        config.endAngle,
        backgroundGradient,
      )
      // 绘制进度渐变弧线
      if (progress > 0) {
        const progressGradient = this.createArcGradient(
          ctx,
          config,
          "#FFD79D",
          "#FE7C28",
        )
        this.drawArc(
          ctx,
          config,
          config.startAngle,
          config.startAngle - totalAngle * progress,
          progressGradient,
        )
      }
      // 绘制节点
      const points = [
        { progress: 0, color: "#FF9500", size: 4, text: "", subText: "" },
        {
          progress: 0.2,
          color: "#FFCA7C",
          size: 5,
          text: minVal,
          subText: this.data.memberLevels.minValue.name,
        },
        {
          progress: progress,
          color: "#FE7C28",
          size: 6,
          text: currentValue,
          subText: "",
          isMain: true,
        },
        {
          progress: 0.8,
          color: "#FFCA7C",
          size: 5,
          text: maxVal,
          subText: this.data.memberLevels.maxValue.name,
        },
        { progress: 1, color: "#D0D0D0", size: 4, text: "", subText: "" },
      ]
      points.forEach(point => this.drawPoint(ctx, config, totalAngle, point))
    },

    // 创建弧形渐变
    createArcGradient(ctx, config, startColor, endColor) {
      const startX =
        config.centerX + Math.cos(config.startAngle) * config.radius
      const startY =
        config.centerY + Math.sin(config.startAngle) * config.radius
      const endX = config.centerX + Math.cos(config.endAngle) * config.radius
      const endY = config.centerY + Math.sin(config.endAngle) * config.radius
      const gradient = ctx.createLinearGradient(startX, startY, endX, endY)
      gradient.addColorStop(0, startColor)
      gradient.addColorStop(1, endColor)
      return gradient
    },

    // 绘制弧线的辅助方法
    drawArc(ctx, config, startAngle, endAngle, color) {
      ctx.beginPath()
      ctx.arc(
        config.centerX,
        config.centerY,
        config.radius,
        startAngle,
        endAngle,
        true,
      )
      ctx.lineWidth = config.lineWidth
      ctx.strokeStyle = color
      ctx.lineCap = "round"
      ctx.stroke()
    },

    // 绘制节点和文字的辅助方法
    drawPoint(ctx, config, totalAngle, point) {
      const angle = config.startAngle - totalAngle * point.progress
      const x = config.centerX + Math.cos(angle) * config.radius
      const y = config.centerY + Math.sin(angle) * config.radius
      // 绘制外圈白色
      ctx.beginPath()
      ctx.arc(x, y, point.size, 0, 2 * Math.PI)
      ctx.fillStyle = "#FFFFFF"
      ctx.fill()
      // 绘制内圈颜色
      ctx.beginPath()
      ctx.arc(x, y, point.size - (point.isMain ? 2 : 1), 0, 2 * Math.PI)
      ctx.fillStyle = point.color
      ctx.fill()
      // 绘制文字
      if (point.text !== "") {
        ctx.font = "10px sans-serif"
        ctx.fillStyle = point.isMain ? "#FE812F" : "#FFCA7C"
        ctx.textAlign = "center"
        const textY = point.isMain ? y - 10 : y + 20
        ctx.fillText(point.text, x, textY)
        if (point.subText) {
          ctx.fillText(point.subText, x, textY + 12)
        }
      }
    },

    onCanvasTouch(e) {
      // 处理画布触摸事件（如果需要交互）
    },

    formatDateTime(value, format, showTime = false) {
      if (!value) return ""
      const date = new Date(value)
      const year = date.getFullYear()
      const month = (date.getMonth() + 1).toString().padStart(2, "0")
      const day = date
        .getDate()
        .toString()
        .padStart(2, "0")
      let endTime =
        format === "format"
          ? `${year}-${month}-${day}`
          : `${year}年${month}月${day}日`
      if (showTime) {
        const hours = date
          .getHours()
          .toString()
          .padStart(2, "0")
        const minutes = date
          .getMinutes()
          .toString()
          .padStart(2, "0")
        const seconds = date
          .getSeconds()
          .toString()
          .padStart(2, "0")
        endTime += ` ${hours}:${minutes}:${seconds}`
      }
      return endTime
    },
  }),
)

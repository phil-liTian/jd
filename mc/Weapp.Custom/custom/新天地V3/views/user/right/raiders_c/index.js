// views/user/right/raiders/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      //切换tab
      curtab: 0,
      tabs: ['升级', '保级'],
      //tab的disabled状态
      tabDisabled: [false, false],
      relegation: {
        //当前卡等级
        CardTitle: '',
        //升降级规则
        ruleList: [],
      },
      //当前卡面图（半圆弧起始点展示）
      curCardPhoto: '',
      //下一卡面图（半圆弧终点展示）
      nextCardPhoto: '',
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
      isshowcondition: true,
      //半圆环进度数据
      ringData: null,
      //半圆弧离屏 canvas 转出的图片地址（供 image 显示）
      ringImg: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getUserAndMallCard()
      this.getGradeChangeRuleList2()
    },

    //判断用户是否开卡
    getUserAndMallCard () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetUserAndMallCard`,
        postData,
        {
          successCallback: function (res) {
            if (res.d !== null) {
              let info = res.d
              if (info.SyncState != 2) {
                var redirect = self.pageUrl
                var obcUrl = `${self.domain}a/user/${
                  getApp().globalData.mallId
                }/obc?redirectUrl=${encodeURIComponent(redirect)}`
                common.goRoutePage(obcUrl, 'redirectTo')
              } else {
                let relegation = self.data.relegation
                relegation.CardTitle = res.d.CardTitle
                // 当前卡面图，供半圆弧起始点展示
                self.setData({
                  curCardPhoto: common.formatImgUrl(
                    res.d.CardPhoto,
                    710,
                    420,
                    1,
                    100,
                    '_raw'
                  ),
                })
                self.getGradeChangeRuleList()
                self.getMallCardUpCondition()

                self.setData({
                  relegation,
                })
              }
            }
          },
          errorCallback: function (res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        }
      )
    },

    // 绘制圆形进度条方法
    run (id, c, w, h, gradient1, gradient2, idx, pageidx) {
      let that = this
      var num = ((2 * Math.PI) / 100) * c - 0.5 * Math.PI

      // 设置渐变
      let ctx2 = that.data.ctx2
      var gradient = ctx2.createLinearGradient(200, 100, 100, 200)
      gradient.addColorStop('0', gradient1)
      gradient.addColorStop('1', gradient2)

      //会员圆环进度条
      ctx2.setLineWidth(8.1)
      ctx2.setStrokeStyle(gradient)
      ctx2.setLineCap('round')
      ctx2.beginPath()
      ctx2.arc(w, h, w - 4, -0.5 * Math.PI, num)
      ctx2.stroke()

      //将canvas转为img
      ctx2.draw(false, () => {
        wx.canvasToTempFilePath({
          canvasId: id,
          success: res => {
            const cnum = idx % 6
            const cpage = pageidx
            that.setData({
              [`condition.LayerConditionList[${cpage}][${cnum}].canvasUrl`]: res.tempFilePath,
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
    draw (id, percent, animTime, gradient1, gradient2, i, pageidx) {
      var that = this
      const ctx2 = wx.createCanvasContext(id, that)
      if (percent == 0) return
      that.setData({
        ctx2,
      })
      var time = animTime / percent
      wx.createSelectorQuery()
        .select(`#${id}`)
        .boundingClientRect(rect => {
          //节点不存在（旧圆环已移除）时直接跳过
          if (!rect || !rect.width) return
          //监听canvas的宽高
          var w = parseInt(rect.width / 2) //获取canvas宽的的一半
          var h = parseInt(rect.height / 2) //获取canvas高的一半，
          that.run(id, percent, w, h, gradient1, gradient2, i, pageidx)
        })
        .exec()
    },

    // 绘制半圆弧进度条（无圆角、加宽、渐变）——使用旧版 canvas（原生组件，cover-view 可浮于其上）
    drawRing (progress) {
      const ctx = wx.createCanvasContext('ringCanvas', this)
      wx.createSelectorQuery()
        .select('#ringCanvas')
        .boundingClientRect(rect => {
          if (!rect) return
          const w = rect.width
          const h = rect.height
          ctx.clearRect(0, 0, w, h)

          const cx = w / 2
          const cy = h - 14 // 底部留描边余量
          const r = Math.min(w / 2 - 25, h - 25)
          const lineWidth = 50
          const start = Math.PI // 180°（左端）
          const end = 2 * Math.PI // 360°（右端，等于 0° 但用 2π 保证递增方向）

          // 轨道（默认背景色）
          ctx.beginPath()
          ctx.arc(cx, cy, r, start, end)
          ctx.setStrokeStyle('#ad9a8c')
          ctx.setLineWidth(lineWidth)
          ctx.setLineCap('butt')
          ctx.stroke()

          // 进度（渐变半圆弧，无圆角）
          if (progress > 0.001) {
            // 半圆弧从 180°→360°(即0°)，progress 0→1 线性映射
            const pEnd = start + (end - start) * progress
            // 渐变起止点跟随弧的实际起止点，保证颜色完整渐变
            const startX = cx + r * Math.cos(start)
            const startY = cy + r * Math.sin(start)
            const endX = cx + r * Math.cos(pEnd)
            const endY = cy + r * Math.sin(pEnd)
            const gradient = ctx.createLinearGradient(
              startX,
              startY,
              endX,
              endY
            )
            gradient.addColorStop(0, '#73320a')
            gradient.addColorStop(0.15, '#8b4a1e')
            gradient.addColorStop(0.3, '#b8702f')
            gradient.addColorStop(0.45, '#db9852')
            gradient.addColorStop(0.6, '#f0b878')
            gradient.addColorStop(0.75, '#f8d09a')
            gradient.addColorStop(0.9, '#fce0b8')
            gradient.addColorStop(1, '#ffcc97')
            ctx.beginPath()
            ctx.arc(cx, cy, r, start, pEnd)
            ctx.setStrokeStyle(gradient)
            ctx.setLineWidth(lineWidth)
            ctx.setLineCap('butt')
            ctx.stroke()
          }

          // 轨道段虚线（白色点状，只画未走完的弧段）
          if (progress < 0.999) {
            const dashStart = start + (end - start) * progress
            ctx.beginPath()
            ctx.arc(cx, cy, r, dashStart, end)
            ctx.setStrokeStyle('rgba(255,255,255,0.6)')
            ctx.setLineWidth(1)
            ctx.setLineCap('round')
            ctx.setLineDash([2, 6], 0)
            ctx.stroke()
            ctx.setLineDash([], 0)
          }

          ctx.draw(false, () => {
            // 离屏 canvas 转成图片，交由 <image class="ring-img"> 显示
            wx.canvasToTempFilePath(
              {
                canvasId: 'ringCanvas',
                success: res => {
                  this.setData({ ringImg: res.tempFilePath })
                },
                fail: err => {
                  console.warn('ringCanvasToTempFilePath fail', err)
                },
              },
              this
            )
          })
        })
        .exec()
    },

    //根据当前 tab 重新计算半圆弧进度数据并重绘
    //升级tab取 GradeConditionList 的「积分」项；保级tab取 GradingGradeConditionList 的「积分」项
    renderRingByTab (curtab) {
      const condition = this.data.condition || {}
      let ringSource = null
      let nextTitle = ''
      if (curtab === 0) {
        if (condition.GradeConditionList && condition.GradeConditionList.length > 0) {
          ringSource = condition.GradeConditionList.find(n => n.unit === '积分') || condition.GradeConditionList[0]
        }
        if (!ringSource && condition.GradeConditionListAnd) {
          condition.GradeConditionListAnd.forEach(group => {
            if (!ringSource) {
              ringSource = (group || []).find(n => n.unit === '积分') || (group || [])[0]
            }
          })
        }
        nextTitle = condition.NextMemberCardName || ''
      } else {
        if (
          condition.GradingGradeConditionList &&
          condition.GradingGradeConditionList.length > 0
        ) {
          ringSource = condition.GradingGradeConditionList.find(
            n => n.unit === '积分'
          ) || condition.GradingGradeConditionList[0]
        }
        if (
          !ringSource &&
          condition.GradingGradeConditionListAnd &&
          condition.GradingGradeConditionListAnd.length > 0
        ) {
          //GradingGradeConditionListAnd 为单层数组（与 GradeConditionListAnd 双层结构不同）
          ringSource = condition.GradingGradeConditionListAnd.find(
            n => n.unit === '积分'
          ) || condition.GradingGradeConditionListAnd[0]
        }
        nextTitle = condition.NextGradingMemberCardName || ''
      }

      //保级成功(IsGraded)：保级tab下进度强制 100%，且即使无积分进度项也展示半圆弧
      const isGradingSuccess = curtab !== 0 && condition.IsGraded

      if (!ringSource) {
        if (isGradingSuccess) {
          const curTitle = this.data.relegation.CardTitle || ''
          const mcList =
            (this.data.relegation.ruleList &&
              this.data.relegation.ruleList.MCGradeChangeRuleList) ||
            []
          const curMatch = mcList.find(it => it.MemberCardName === curTitle)
          const nextMatch = mcList.find(it => it.MemberCardName === nextTitle)
          const curCardPhoto =
            curMatch && curMatch !== mcList[0] && curMatch.MemberCardPhoto
              ? curMatch.MemberCardPhoto
              : this.data.curCardPhoto || ''
          const nextCardPhoto =
            nextMatch && nextMatch.MemberCardPhoto
              ? nextMatch.MemberCardPhoto
              : this.data.nextCardPhoto || ''
          const ringData = {
            current: 0,
            target: 0,
            remaining: 0,
            percent: 100,
            progress: 1,
            unit: '积分',
            title: '',
            curCardName: nextTitle,
            curCardPhoto: nextCardPhoto,
            nextCardName: curTitle,
            nextCardPhoto: curCardPhoto,
          }
          this.setData({ ringData, curCardPhoto, nextCardPhoto })
          setTimeout(() => {
            wx.createSelectorQuery()
              .in(this)
              .select('#ringCanvas')
              .boundingClientRect(rect => {
                if (!rect || !rect.width) return
                this.drawRing(ringData.progress)
              })
              .exec()
          }, 100)
          return
        }
        //当前 tab 无「积分」进度项：隐藏半圆弧（与加载时行为一致）
        this.setData({ ringData: null, ringImg: '' })
        return
      }

      const target = Number(ringSource.ConditionNumberValue) || 0
      const current = Number(ringSource.CurrentValue) || 0
      const percent = isGradingSuccess
        ? 1
        : target > 0
          ? Math.min(current / target, 1)
          : 0
      const mcList =
        (this.data.relegation.ruleList &&
          this.data.relegation.ruleList.MCGradeChangeRuleList) ||
        []
      const curTitle = this.data.relegation.CardTitle || ''
      const curMatch = mcList.find(it => it.MemberCardName === curTitle)
      const nextMatch = mcList.find(it => it.MemberCardName === nextTitle)
      const curCardPhoto =
        curMatch && curMatch !== mcList[0] && curMatch.MemberCardPhoto
          ? curMatch.MemberCardPhoto
          : this.data.curCardPhoto || ''
      const nextCardPhoto =
        nextMatch && nextMatch.MemberCardPhoto
          ? nextMatch.MemberCardPhoto
          : this.data.nextCardPhoto || ''
      // 保级tab：半圆弧左端=降级目标(低)，右端=当前卡(高)，与升级tab保持「左低右高」一致
      // 积分标签(ring-card-tag)渲染在右端(nextCard*)，对调后跟随当前卡级
      const isGradingTab = curtab !== 0
      const ringData = {
        current: Math.round(current),
        target: Math.round(target),
        remaining: Math.round(Math.max(target - current, 0)),
        percent: Math.round(percent * 100),
        progress: Math.min(Math.max(percent, 0), 1),
        unit: ringSource.unit,
        title: ringSource.ConditionTitle,
        curCardName: isGradingTab ? nextTitle : curTitle,
        curCardPhoto: isGradingTab ? nextCardPhoto : curCardPhoto,
        nextCardName: isGradingTab ? curTitle : nextTitle,
        nextCardPhoto: isGradingTab ? curCardPhoto : nextCardPhoto,
      }
      this.setData({ ringData, curCardPhoto, nextCardPhoto })
      //ringCanvas 渲染后重绘
      setTimeout(() => {
        wx.createSelectorQuery()
          .in(this)
          .select('#ringCanvas')
          .boundingClientRect(rect => {
            if (!rect || !rect.width) return
            this.drawRing(ringData.progress)
          })
          .exec()
      }, 100)
    },

    //切换tab
    changetab (e) {
      let curidx = e.currentTarget.dataset.index
      let tabDisabled = this.data.tabDisabled

      //如果tab是disabled状态，不允许切换
      if (tabDisabled[curidx]) {
        return
      }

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
        condition.ConditionListAnd = condition.ConditionListAndcopy
        if (
          !common.isNullOrEmpty(condition.GradeConditionList) &&
          common.isNullOrEmpty(condition.GradeConditionListAnd)
        ) {
          //只有或关系
          condition.ConditionList = condition.GradeConditionList
          condition.LayerConditionList = this.grouparr(
            condition.ConditionList,
            6
          )
          laynum =
            condition.ConditionList.length >= 6
              ? 5
              : condition.ConditionList.length - 1
        } else if (
          common.isNullOrEmpty(condition.GradeConditionList) &&
          !common.isNullOrEmpty(condition.GradeConditionListAnd)
        ) {
          //只有且关系
          condition.GradeConditionListAnd.map(citem => {
            this.docondition(citem)
          })

          condition.GradeConditionListAnd.forEach(item => {
            assortArr.push(...item)
          })
          condition.ConditionList = []
          condition.LayerConditionList = this.grouparr(assortArr, 6)
          laynum = assortArr.length >= 6 ? 5 : assortArr.length - 1
        } else if (
          !common.isNullOrEmpty(condition.GradeConditionList) &&
          !common.isNullOrEmpty(condition.GradeConditionListAnd)
        ) {
          //或关系&且关系
          condition.GradeConditionListAnd.map(citem => {
            this.docondition(citem)
          })

          condition.GradeConditionListAnd.forEach(item => {
            assortArr.push(...item)
          })
          sortedArr.push(...condition.GradeConditionList, ...assortArr)
          condition.ConditionList = condition.GradeConditionList
          condition.LayerConditionList = this.grouparr(sortedArr, 6)
          laynum = sortedArr.length >= 6 ? 5 : sortedArr.length - 1
        }
        this.setData({
          isgrade: false,
        })
      } else {
        //如果是保级，或关系要处理为‘且’，且关系要处理为‘或’
        if (
          condition.GradingGradeConditionList &&
          condition.GradingGradeConditionList.length > 0
        ) {
          //保级的或关系要处理为且关系
          condition.ConditionList = condition.GradingGradeConditionList
          laynum =
            condition.ConditionList.length >= 6
              ? 5
              : condition.ConditionList.length - 1
          this.docondition(condition.ConditionList)
          condition.LayerConditionList = []
          this.drawcircle(condition.ConditionList, 0)
          condition.LayerConditionList = this.grouparr(
            condition.ConditionList,
            6
          )
          currentIndex = 0
          this.setData({
            isgrade: true,
          })
          condition.ConditionListAnd = []
        } else if (
          condition.GradingGradeConditionListAnd &&
          condition.GradingGradeConditionListAnd.length > 0
        ) {
          //保级的且关系要处理为或关系
          condition.ConditionList = condition.GradingGradeConditionListAnd
          laynum =
            condition.ConditionList.length >= 6
              ? 5
              : condition.ConditionList.length - 1
          this.docondition(condition.ConditionList)
          condition.LayerConditionList = []
          this.drawcircle(condition.ConditionList, 0)
          condition.LayerConditionList = this.grouparr(
            condition.ConditionList,
            6
          )
          condition.ConditionListAnd = []
          this.setData({
            isgrade: false,
          })
        } else {
          condition.ConditionList = []
          condition.ConditionListAnd = []
          condition.LayerConditionList = []
          this.setData({
            isgrade: false,
          })
        }
      }

      this.setData({
        curtab: curidx,
        condition,
        currentIndex,
        laynum,
      })
      //切换tab后，按当前tab重新计算并重绘半圆弧进度条
      this.renderRingByTab(curidx)
      wx.hideLoading()
    },

    //升降级规则
    getGradeChangeRuleList () {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}User/GetGradeChangeRuleListV2`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            let ruleList = res.d
            let relegation = self.data.relegation
            ruleList.MCGradeChangeRuleList.map(item => {
              item.MemberCardPhoto = common.formatImgUrl(
                item.MemberCardPhoto,
                710,
                420,
                1,
                100,
                '_raw'
              )
              if (!common.isNullOrEmpty(item.UpgradeListAnd)) {
                if (item.UpgradeListAnd.length == 1) {
                  item.rules =
                    item.UpgradeListOr && item.UpgradeListOr.length > 0
                      ? [
                        `或者完成以下所有条件可升级：${item.UpgradeListAnd[0]}`,
                      ]
                      : [`完成以下所有条件可升级：${item.UpgradeListAnd[0]}`]
                } else {
                  let newarr = []
                  for (let i = 1; i < item.UpgradeListAnd.length; i++) {
                    newarr.push(
                      `或者完成以下所有条件可升级：${item.UpgradeListAnd[i]}`
                    )
                  }
                  item.rules =
                    item.UpgradeListOr && item.UpgradeListOr.length > 0
                      ? [
                        `或者完成以下所有条件可升级：${item.UpgradeListAnd[0]}`,
                        ...newarr,
                      ]
                      : [
                        `完成以下所有条件可升级：${item.UpgradeListAnd[0]}`,
                        ...newarr,
                      ]
                }
              }
            })
            relegation.ruleList = ruleList
            // 卡样图片：除最低等级外，其它等级卡样取自本接口 MCGradeChangeRuleList
            const list = ruleList.MCGradeChangeRuleList || []
            const curTitle = self.data.relegation.CardTitle
            const nextTitle = self.data.condition && self.data.condition.NextMemberCardName
            const curItem = list.find(it => it.MemberCardName === curTitle)
            const nextItem = list.find(it => it.MemberCardName === nextTitle)
            const patch = {}
            // data 层卡样（当前卡/下一卡，升级语义），供后续 ringData 构建匹配
            if (curItem && curItem !== list[0] && curItem.MemberCardPhoto) {
              patch.curCardPhoto = curItem.MemberCardPhoto
            }
            if (nextItem && nextItem.MemberCardPhoto) {
              patch.nextCardPhoto = nextItem.MemberCardPhoto
            }
            // 同步更新已渲染的 ringData 卡样：按两端实际展示的卡名匹配，保级对调语义下也能正确落到两端
            if (self.data.ringData) {
              const ringData = { ...self.data.ringData }
              // 左端：按展示卡名匹配；当前卡为最低等级时不覆盖（保留开卡接口卡样）
              const leftItem = list.find(it => it.MemberCardName === ringData.curCardName)
              const leftIsLowestCur =
                ringData.curCardName === curTitle && leftItem === list[0]
              if (leftItem && leftItem.MemberCardPhoto && !leftIsLowestCur) {
                ringData.curCardPhoto = leftItem.MemberCardPhoto
              }
              // 右端
              const rightItem = list.find(it => it.MemberCardName === ringData.nextCardName)
              const rightIsLowestCur =
                ringData.nextCardName === curTitle && rightItem === list[0]
              if (rightItem && rightItem.MemberCardPhoto && !rightIsLowestCur) {
                ringData.nextCardPhoto = rightItem.MemberCardPhoto
              }
              patch.ringData = ringData
            }
            setTimeout(() => {
              self.setData({
                relegation,
                ...patch,
              })
            }, 1000)
          },
        }
      )
    },

    //数组分组适配滚屏数据/6个一组
    grouparr (data, num) {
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
      laynum =
        LayerConditionList[currentIndex].length >= 6
          ? 5
          : LayerConditionList[currentIndex].length - 1

      this.setData({
        currentIndex,
        condition,
        laynum,
        isfirst,
      })
    },

    //升级到下一个等级条件
    getMallCardUpCondition () {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}User/GetMallCardUpConditionV2`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            let condition = res.d
            let LayerConditionList = []
            const changeDesc = item => {
              if (item.ConditionTitle === '最近一年累计基础消费积分' || item.ConditionTitle === '最近一年消费' || item.ConditionTitle === '最近一年消费积分') {
                item.ConditionTitle = '再消费满'
                item.unit = '积分'
              }
              if (item.ConditionTitle === '今日累计基础消费积分' || item.ConditionTitle === '今日消费' || item.ConditionTitle === '今日消费积分') {
                item.ConditionTitle = '当天消费满'
                item.unit = '积分'
              }

              if (
                item.ConditionTitle ===
                '变为当前等级之日起1年内累计基础消费积分'
              ) {
                item.ConditionTitle = '再消费满'
                item.unit = '积分'
              }
              if (
                item.ConditionTitle === '变为当前等级之日起1年内累计到访频次'
              ) {
                item.ConditionTitle = '还需到访'
                item.unit = '次'
              }
              if (item.ConditionTitle === '最近一年累计到访频次') {
                item.ConditionTitle = '还需到访'
                item.unit = '次'
              }
              return item
            }
            let GradeConditionList = condition.GradeConditionList?.map(
              changeDesc
            )
            let GradeConditionListAnd = condition.GradeConditionListAnd?.map(
              n => n.map(changeDesc)
            )
            let GradingGradeConditionList = condition.GradingGradeConditionList?.map(
              changeDesc
            )
              ?.sort((n, m) => Number(m.ConditionNumberValue) - Number(n.ConditionNumberValue))
            if(condition.NextGradingMemberCardName !== '白金'){
              GradingGradeConditionList = GradingGradeConditionList?.slice(0, 1)
            }
            condition.GradingGradeConditionList = GradingGradeConditionList
              
            let GradingGradeConditionListAnd = condition.GradingGradeConditionListAnd?.map(
              changeDesc
            )
            let isshowcondition = self.data.isshowcondition
            let curtab = self.data.curtab
            let currentIndex = self.data.currentIndex
            let laynum = self.data.laynum
            let assortArr = []
            let sortedArr = []
            //默认优先展示升级数（黑金卡不再特殊禁用，与其它下一等级一致）
            if (
              (GradeConditionList && GradeConditionList.length > 0) ||
              (GradeConditionListAnd && GradeConditionListAnd.length > 0)
            ) {
              self.setData({
                isgrade: false,
              })
              //初始化为空数组：仅有且关系时 ConditionList 不会在或关系分支赋值，
              //保持 undefined 会导致 WXML 中 condition.ConditionList.length 求值异常、截止时间不显示
              condition.ConditionList = []
              //升级规则中的或关系
              if (GradeConditionList && GradeConditionList.length > 0) {
                self.docondition(GradeConditionList)
                condition.ConditionList = GradeConditionList
              }

              //升级规则中的且关系（数据是双层数组嵌套）
              if (GradeConditionListAnd && GradeConditionListAnd.length > 0) {
                condition.ConditionListAnd = GradeConditionListAnd
                condition.ConditionListAndcopy = GradeConditionListAnd
                GradeConditionListAnd.map(citem => {
                  self.docondition(citem)
                })

                GradeConditionListAnd.forEach(item => {
                  assortArr.push(...item)
                })
              }

              //绘制圆环
              if (
                GradeConditionList &&
                GradeConditionList.length > 0 &&
                common.isNullOrEmpty(GradeConditionListAnd)
              ) {
                self.drawcircle(GradeConditionList, currentIndex)
                condition.LayerConditionList = self.grouparr(
                  condition.ConditionList,
                  6
                )
              } else if (
                GradeConditionListAnd &&
                GradeConditionListAnd.length > 0 &&
                common.isNullOrEmpty(GradeConditionList)
              ) {
                self.drawcircle(assortArr, currentIndex)
                condition.LayerConditionList = self.grouparr(assortArr, 6)
              } else if (
                GradeConditionList &&
                GradeConditionList.length > 0 &&
                GradeConditionListAnd &&
                GradeConditionListAnd.length > 0
              ) {
                //展示圆环的数据是或关系和且关系的组合
                sortedArr.push(...condition.ConditionList, ...assortArr)
                condition.LayerConditionList = self.grouparr(sortedArr, 6)
                self.drawcircle(sortedArr, currentIndex)
              }
            } else {
              //如果只有降级规则时,降级开关关闭则即使有降级数据都不展示
              if (
                (GradingGradeConditionList &&
                  GradingGradeConditionList.length > 0) ||
                (GradingGradeConditionListAnd &&
                  GradingGradeConditionListAnd.length > 0)
              ) {
                //保级规则中的且关系要处理成或关系
                if (
                  GradingGradeConditionListAnd &&
                  GradingGradeConditionListAnd.length > 0
                ) {
                  self.docondition(GradingGradeConditionListAnd)
                  condition.ConditionList = GradingGradeConditionListAnd
                  self.drawcircle(GradingGradeConditionListAnd, currentIndex)
                  condition.LayerConditionList = self.grouparr(
                    GradingGradeConditionListAnd,
                    6
                  )
                  self.setData({
                    isgrade: false,
                  })
                }

                //保级规则中的或关系要处理成且关系
                if (
                  GradingGradeConditionList &&
                  GradingGradeConditionList.length > 0
                ) {
                  condition.ConditionList = GradingGradeConditionList
                  self.docondition(condition.ConditionList)
                  self.drawcircle(condition.ConditionList, 0)
                  condition.LayerConditionList = self.grouparr(
                    condition.ConditionList,
                    6
                  )
                  self.setData({
                    isgrade: true,
                  })
                }

                curtab = 1
                isshowcondition = condition.IsCardAutoDegrade
              }
            }

            //判断升级和保级tab是否有数据，设置disabled状态
            let tabDisabled = [false, false]
            let hasUpgrade =
              (GradeConditionList && GradeConditionList.length > 0) ||
              (GradeConditionListAnd && GradeConditionListAnd.length > 0)
            let hasGrading =
              (GradingGradeConditionList &&
                GradingGradeConditionList.length > 0) ||
              (GradingGradeConditionListAnd &&
                GradingGradeConditionListAnd.length > 0)

            if (!hasUpgrade) {
              tabDisabled[0] = true
            }
            if (!hasGrading) {
              tabDisabled[1] = true
            }
            //升级条件数据或降级条件数据有一个有数据就显示tab
            let isshowtab = hasUpgrade || hasGrading

            //如果当前tab是disabled的，切换到第一个可用的tab
            if (tabDisabled[curtab]) {
              curtab = hasUpgrade ? 0 : 1
            }

            //卡等级变更时间
            if (!common.isNullOrEmpty(condition)) {
              // 截止时间 = 卡等级变更时间 + 1 年（需在格式化前用原始时间计算）
              if (condition.GradeChangeTime) {
                const baseDate = new Date(
                  condition.GradeChangeTime.replace(/-/g, '/').replace('T', ' ')
                )
                if (!isNaN(baseDate.getTime())) {
                  baseDate.setFullYear(baseDate.getFullYear() + 1)
                  condition.deadlineText = common.dateFormat(
                    baseDate,
                    'yyyy年MM月dd日'
                  )
                }
                condition.GradeChangeTime = common.dateFormat(
                  condition.GradeChangeTime,
                  'yyyy年MM月dd日'
                )
              }
            }

            //升级条件个数来显示最内层圆环
            if (
              condition.ConditionList &&
              common.isNullOrEmpty(condition.ConditionListAnd)
            ) {
              laynum =
                condition.ConditionList.length >= 6
                  ? 5
                  : condition.ConditionList.length - 1
            } else if (
              condition.ConditionListAnd &&
              common.isNullOrEmpty(condition.ConditionList)
            ) {
              laynum = assortArr.length >= 6 ? 5 : assortArr.length - 1
            } else if (condition.ConditionList && condition.ConditionListAnd) {
              laynum = sortedArr.length >= 6 ? 5 : sortedArr.length - 1
            }
            condition.RunTime = common.dateFormat(
              new Date(new Date(condition.RunTime) - 1),
              'yyyy年MM月dd日'
            )

            // 提取半圆环进度数据：
            // 升级tab取 GradeConditionList 中「积分」项
            // 保级tab取 GradingGradeConditionList 中「积分」项
            let ringData = null
            let ringSource = null
            const isUpgradeTab =
              (GradeConditionList && GradeConditionList.length > 0) ||
              (GradeConditionListAnd && GradeConditionListAnd.length > 0)

            if (isUpgradeTab) {
              // 升级：优先 GradeConditionList
              if (GradeConditionList && GradeConditionList.length > 0) {
                ringSource = GradeConditionList.find(n => n.unit === '积分') || GradeConditionList[0]
              }
              if (!ringSource && GradeConditionListAnd) {
                GradeConditionListAnd.forEach(group => {
                  if (!ringSource) {
                    ringSource = (group || []).find(n => n.unit === '积分') || (group || [])[0]
                  }
                })
              }
            } else {
              // 保级：取 GradingGradeConditionList 中「积分」项
              if (
                GradingGradeConditionList &&
                GradingGradeConditionList.length > 0
              ) {
                ringSource = GradingGradeConditionList.find(
                  n => n.unit === '积分'
                ) || GradingGradeConditionList[0]
              }
              if (
                !ringSource &&
                GradingGradeConditionListAnd &&
                GradingGradeConditionListAnd.length > 0
              ) {
                //GradingGradeConditionListAnd 为单层数组（与 GradeConditionListAnd 双层结构不同）
                ringSource = GradingGradeConditionListAnd.find(
                  n => n.unit === '积分'
                ) || GradingGradeConditionListAnd[0]
              }
            }
            //保级成功(IsGraded)：保级tab下进度强制 100%，且即使无积分进度项也展示半圆弧
            const isGradingSuccess = !isUpgradeTab && condition.IsGraded
            if (ringSource) {
              const target = Number(ringSource.ConditionNumberValue) || 0
              const current = Number(ringSource.CurrentValue) || 0
              const percent = isGradingSuccess
                ? 1
                : target > 0
                  ? Math.min(current / target, 1)
                  : 0
              // 从已返回的规则列表匹配卡样（除最低等级外，其它等级卡样取自 GetGradeChangeRuleListV2）
              const mcList =
                (self.data.relegation.ruleList &&
                  self.data.relegation.ruleList.MCGradeChangeRuleList) ||
                []
              const curTitle = self.data.relegation.CardTitle || ''
              // 升级tab末点=下一等级；保级tab末点=降级目标等级
              const nextTitle =
                condition.NextMemberCardName ||
                condition.NextGradingMemberCardName ||
                ''
              const curMatch = mcList.find(it => it.MemberCardName === curTitle)
              const nextMatch = mcList.find(it => it.MemberCardName === nextTitle)
              // 当前卡级：非最低等级时用规则列表卡样，否则用开卡接口卡样
              const curCardPhoto =
                curMatch && curMatch !== mcList[0] && curMatch.MemberCardPhoto
                  ? curMatch.MemberCardPhoto
                  : self.data.curCardPhoto || ''
              // 下一卡级：始终优先用规则列表卡样
              const nextCardPhoto =
                nextMatch && nextMatch.MemberCardPhoto
                  ? nextMatch.MemberCardPhoto
                  : self.data.nextCardPhoto || ''
              // 保级tab：半圆弧左端=降级目标(低)，右端=当前卡(高)，与升级tab保持「左低右高」一致
              // 积分标签(ring-card-tag)渲染在右端(nextCard*)，对调后跟随当前卡级
              const isGradingTab = !isUpgradeTab
              ringData = {
                current: Math.round(current),
                target: Math.round(target),
                remaining: Math.round(Math.max(target - current, 0)),
                percent: Math.round(percent * 100),
                // 0~1 进度，供 canvas 绘制半圆弧
                progress: Math.min(Math.max(percent, 0), 1),
                unit: ringSource.unit,
                title: ringSource.ConditionTitle,
                // 半圆弧左端(curCard*)/右端(nextCard*)：升级=当前卡/下一卡，保级=降级目标/当前卡
                curCardName: isGradingTab ? nextTitle : curTitle,
                curCardPhoto: isGradingTab ? nextCardPhoto : curCardPhoto,
                nextCardName: isGradingTab ? curTitle : nextTitle,
                nextCardPhoto: isGradingTab ? curCardPhoto : nextCardPhoto,
              }
              // 同步更新 data 里的卡样（保持升级语义：当前卡/下一卡），供后续其它接口匹配
              self.setData({ curCardPhoto, nextCardPhoto })
            } else if (isGradingSuccess) {
              //保级成功：无积分进度项时，仍展示半圆弧且进度满 100%
              const mcList =
                (self.data.relegation.ruleList &&
                  self.data.relegation.ruleList.MCGradeChangeRuleList) ||
                []
              const curTitle = self.data.relegation.CardTitle || ''
              const gradingNextTitle =
                condition.NextGradingMemberCardName || ''
              const curMatch = mcList.find(it => it.MemberCardName === curTitle)
              const nextMatch = mcList.find(
                it => it.MemberCardName === gradingNextTitle
              )
              const curCardPhoto =
                curMatch && curMatch !== mcList[0] && curMatch.MemberCardPhoto
                  ? curMatch.MemberCardPhoto
                  : self.data.curCardPhoto || ''
              const nextCardPhoto =
                nextMatch && nextMatch.MemberCardPhoto
                  ? nextMatch.MemberCardPhoto
                  : self.data.nextCardPhoto || ''
              ringData = {
                current: 0,
                target: 0,
                remaining: 0,
                percent: 100,
                progress: 1,
                unit: '积分',
                title: '',
                curCardName: gradingNextTitle,
                curCardPhoto: nextCardPhoto,
                nextCardName: curTitle,
                nextCardPhoto: curCardPhoto,
              }
              self.setData({ curCardPhoto, nextCardPhoto })
            }

            // 仅当当前为白金卡且半圆弧进度满 100% 时，提示受邀升黑金
            const curCardTitle = self.data.relegation.CardTitle || ''
            const isBaijin = curCardTitle.indexOf('白金') >= 0
            const showHeijinTip = isBaijin 

            self.setData({
              isshowcondition,
              condition,
              canUp:
                condition.LayerConditionList?.[0]?.some(
                  n => n.ProgressRate >= 360
                ) &&
                condition.GradeConditionListAnd.every(
                  n => n.ProgressRate >= 360
                ),
              isshowtab,
              curtab,
              laynum,
              tabDisabled,
              ringData,
              showHeijinTip,
            })
            // 半圆弧在 setData 渲染后绘制
            if (ringData) {
              setTimeout(() => {
                wx.createSelectorQuery()
                  .in(self)
                  .select('#ringCanvas')
                  .boundingClientRect(rect => {
                    if (!rect || !rect.width) return
                    self.drawRing(ringData.progress)
                  })
                  .exec()
              }, 100)
            }
          },
        }
      )
    },

    //处理升降级数据
    docondition (data) {
      data.forEach((item, i) => {
        //截取数字部分
        // let m = item.ConditionValue?.match(/\d+(.\d+)?/g) || ''
        item.number = Math.max(parseFloat(
          (item.ConditionNumberValue - item.CurrentValue).toFixed(2)
        ), 0)

        // let a = item.ConditionValue.indexOf(m[0])
        // let b = m[0].length

        //截取单位
        // let start = a + b
        // let u = item.ConditionValue.substring(start)
        // item.unit = u

        //进度太小了画不出来
        let l = (item.ProgressRate / 360) * 100
        item.ProgressRatenew = 2 > l && l != 0 ? 1.5 : l
      })
    },

    //初始化圆环进度条
    drawcircle (data, pageidx) {
      data.forEach((item, i) => {
        switch (i) {
        case 0:
          setTimeout(() => {
            this.draw(
              `runCanvas_${pageidx}_${i}`,
              item.ProgressRatenew,
              300,
              '#F3DBB5',
              '#E2C09C',
              i,
              pageidx
            )
          }, 300)
          break
        case 1:
          setTimeout(() => {
            this.draw(
              `runCanvas_${pageidx}_${i}`,
              item.ProgressRatenew,
              300,
              '#FFC291',
              '#ECA175',
              i,
              pageidx
            )
          }, 600)
          break
        case 2:
          setTimeout(() => {
            this.draw(
              `runCanvas_${pageidx}_${i}`,
              item.ProgressRatenew,
              300,
              '#f8c471',
              '#fda575',
              i,
              pageidx
            )
          }, 900)
          break
        case 3:
          setTimeout(() => {
            this.draw(
              `runCanvas_${pageidx}_${i}`,
              item.ProgressRatenew,
              300,
              '#fad69c',
              '#fdc69f',
              i,
              pageidx
            )
          }, 1200)
          break
        case 4:
          setTimeout(() => {
            this.draw(
              `runCanvas_${pageidx}_${i}`,
              item.ProgressRatenew,
              300,
              '#fbe0b3',
              '#fed1b4',
              i,
              pageidx
            )
          }, 1500)
          break
        case 5:
          setTimeout(() => {
            this.draw(
              `runCanvas_${pageidx}_${i}`,
              item.ProgressRatenew,
              300,
              '#f9ebd1',
              '#fde0ce',
              i,
              pageidx
            )
          }, 1800)
          break
        default:
          break
        }
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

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
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {},
    getGradeChangeRuleList2 () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(
        `${this.domain}api/custom/xtd/GetCardRuleConfig`,
        params,
        {
          successCallback: res => {
            let ruleList = res.d
            console.log('升降级规则', ruleList)
            for (const item of ruleList) {
              if (item.UpgradeRules) {
                item.UpgradeRules = item.UpgradeRules.split('\n')
              }
              if (item.DegradationRules) {
                item.DegradationRules = item.DegradationRules.split('\n')
              }
              item.CardPhoto = common.formatImgUrl(
                item.CardPhoto,
                710,
                420,
                1,
                100,
                '_raw'
              )
            }

            // 匹配当前卡级与下一卡级的卡面图（data 层，升级语义），供后续 ringData 构建匹配
            const curTitle = this.data.relegation.CardTitle
            const nextTitle =
              this.data.condition && this.data.condition.NextMemberCardName
            const curItem =
              ruleList.find(it => it.CardTitle === curTitle) || {}
            const nextItem =
              ruleList.find(it => it.CardTitle === nextTitle) || {}
            const patch = {}
            if (curItem.CardPhoto) patch.curCardPhoto = curItem.CardPhoto
            if (nextItem.CardPhoto) patch.nextCardPhoto = nextItem.CardPhoto
            // 同步更新已渲染的 ringData 卡面图：按两端实际展示的卡名匹配，保级对调语义下也能正确落到两端
            if (this.data.ringData) {
              const ringData = { ...this.data.ringData }
              const leftItem = ruleList.find(it => it.CardTitle === ringData.curCardName) || {}
              if (leftItem.CardPhoto) ringData.curCardPhoto = leftItem.CardPhoto
              const rightItem = ruleList.find(it => it.CardTitle === ringData.nextCardName) || {}
              if (rightItem.CardPhoto) ringData.nextCardPhoto = rightItem.CardPhoto
              patch.ringData = ringData
            }

            this.setData({
              ruleList,
              ...patch,
            })
          },
        }
      )
    },
  })
)

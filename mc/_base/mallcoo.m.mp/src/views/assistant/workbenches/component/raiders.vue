<!-- eslint-disable vue/no-use-v-if-with-v-for -->
<!-- eslint-disable vue/require-v-for-key -->
<template>
  <div class="raiders-component">
    <div class="upgrade">
      <!-- tabs -->
      <div class="changetabs" v-if="condition.IsCardAutoDegrade && isshowtab">
        <div v-for="(item, index) in tabs" :key="index" :class="{ cur: curtab === index }" @click="changetab(index)">
          {{ item }}
        </div>
      </div>

      <!-- 没有打开降级开关则即使有降级数据也不显示 -->
      <template v-if="isshowcondition">
        <!-- 升到下一级所需条件 -->
        <!-- 或关系 -->
        <div class="upcontents" v-if="condition.ConditionList && condition.ConditionList.length > 0">
          <template v-if="curtab === 0">
            <div class="tit">
              完成以下任意条件
              <span v-if="relegation.CardTitle.length > 10 || condition.NextMemberCardName.length > 8">
                <br />
              </span>
              升级至
              <span class="fc_default">{{ condition.NextMemberCardName }}</span>
            </div>
          </template>
          <template v-else>
            <!-- IsGraded 这个字段用于判断是否满足所有的保级条件，满足则不显示所需条件了 -->
            <div class="tit" v-if="condition.IsGraded">
              当前等级
              <span class="fc_default">{{ relegation.CardTitle }}</span>
              已满足保级条件
            </div>
            <div class="tit" v-else>
              完成以下条件，可以保留当前等级
              <span class="fc_default">{{ relegation.CardTitle }}</span>
            </div>
          </template>
          <div class="con" v-for="(item, index) in condition.ConditionList" :key="index" v-if="!condition.IsGraded || curtab === 0">
            {{ item.ConditionTitle }}还差
            <span class="num">{{ item.number }}</span>
            {{ item.unit }}
          </div>
        </div>

        <!-- 且关系 只有升级才有且关系保级没有 -->
        <div class="upcontents upcontentand" v-if="condition.ConditionListAnd && condition.ConditionListAnd.length > 0 && curtab === 0">
          <div class="tit">
            <span v-if="condition.ConditionList && condition.ConditionList.length === 0">
              完成以下所有条件升级至
              <span class="fc_default">{{ condition.NextMemberCardName }}</span>
            </span>
          </div>
          <div class="upinner" v-for="(item, index) in condition.ConditionListAnd" :key="index">
            <div class="upcont">
              <div class="con">
                <template v-for="(citem, cindex) in item">
                  {{ citem.ConditionTitle }}还差
                  <span class="num">{{ citem.number }}</span>
                  {{ citem.unit }}
                  <span v-if="cindex < item.length - 1">且</span>
                </template>
              </div>
            </div>
          </div>
        </div>

        <template v-if="condition.LayerConditionList && condition.LayerConditionList.length > 0">
          <!-- 圆环 -->
          <div class="canvasBox" v-if="false">
            <swiper @change="swiperChange" v-if="condition">
              <swiper-item v-for="(item, index) in condition.LayerConditionList" :key="index">
                <div :class="'littleCircle' + laynum">
                  {{ curtab === 0 ? condition.NextMemberCardName : relegation.CardTitle }}
                </div>
                <div v-for="(citem, cindex) in item" :key="cindex">
                  <div :class="'cbox cbox' + cindex">
                    <div :class="'bigCircle' + cindex"></div>
                    <canvas :ref="'runCanvas_' + index + '_' + cindex" :id="'runCanvas_' + index + '_' + cindex" :class="'canvas' + cindex"></canvas>
                    <img v-if="citem.canvasUrl" :src="citem.canvasUrl" :class="'canvasimg' + cindex" mode="widthFix" />
                    <div class="cirinfor">
                      <div class="inner">
                        <div class="cnum">
                          <span class="fc_default">{{ citem.CurrentValue }}</span>
                          /{{ citem.ConditionNumberValue }}
                        </div>
                        <div class="ctype">{{ citem.ConditionTitle }}</div>
                      </div>
                    </div>
                  </div>
                </div>
              </swiper-item>
            </swiper>
          </div>
          <div class="indication" v-if="condition.LayerConditionList.length > 1">
            <div v-for="(item, index) in condition.LayerConditionList" :key="index" :class="['spot', { active: index === currentIndex }]"></div>
          </div>
        </template>
      </template>
    </div>
  </div>
</template>

<script>
export default {
  name: "Raiders",
  props: {
    mallId: {
      type: String,
      default: "",
    },
    message: {
      type: Object,
      default() {
        return {
          ui: {
            mcObj: {},
          },
        }
      },
    },
  },
  data() {
    return {
      // 切换tab
      curtab: 0,
      tabs: ["升级", "保级"],
      relegation: {
        // 当前卡等级
        CardTitle: "",
        // 升降级规则
        ruleList: [],
      },
      // 升级条件
      condition: {},
      // 是否显示tab
      isshowtab: false,
      // swiper
      currentIndex: 0,
      // 升级条件个数
      laynum: null,
      // 是否第一次绘制
      isfirst: true,
      // 是否展示升级圆环和规则
      isshowcondition: true,
      // canvas上下文
      ctx2: null,
    }
  },
  watch: {
    "message.ui": {
      handler(newVal) {
        if (newVal && newVal.mcObj) {
          this.handleMessageObj(newVal.mcObj.ruleConfig)
        }
      },
      deep: true,
      immediate: true,
    },
  },
  mounted() {
    // 组件挂载时执行，相当于小程序的attached
    // this.getUserAndMallCard();
  },
  methods: {
    handleMessageObj(ruleConfig) {
      let relegation = this.relegation
      relegation.CardTitle = this.message.ui.mcObj.cardTitle
      this.relegation = relegation

      if (ruleConfig && ruleConfig.gradeMarginConditionCModel) {
        this.getMallCardUpCondition({ d: ruleConfig.gradeMarginConditionCModel })
      }
    },

    // 判断用户是否开卡
    getUserAndMallCard() {
      // 这里需要根据实际情况调整API调用方式
      // 在Vue中可能需要使用axios或其他HTTP客户端
      console.log("获取用户和商场卡信息")
    },

    // 绘制圆形进度条方法
    run(id, c, w, h, gradient1, gradient2, idx, pageidx) {
      let that = this
      var num = ((2 * Math.PI) / 100) * c - 0.5 * Math.PI

      // 设置渐变
      let ctx2 = that.ctx2
      var gradient = ctx2.createLinearGradient(200, 100, 100, 200)
      gradient.addColorStop("0", gradient1)
      gradient.addColorStop("1", gradient2)

      // 会员圆环进度条
      ctx2.lineWidth = 8.1
      ctx2.strokeStyle = gradient
      ctx2.lineCap = "round"
      ctx2.beginPath()
      ctx2.arc(w, h, w - 4, -0.5 * Math.PI, num)
      ctx2.stroke()

      // 将canvas转为img
      ctx2.draw(false, () => {
        // 在Vue中需要使用不同的方式处理canvas转图片
        // 这里使用toDataURL方法替代微信小程序的canvasToTempFilePath
        const canvas = document.getElementById(id)
        if (canvas) {
          try {
            const dataURL = canvas.toDataURL("image/png")
            const cnum = idx % 6
            const cpage = pageidx

            // Vue中需要使用Vue的响应式更新方式
            this.$set(this.condition.LayerConditionList[cpage][cnum], "canvasUrl", dataURL)
          } catch (e) {
            console.error("Canvas转换图片失败:", e)
          }
        }
      })
    },

    /**
     * id----------------canvas画板id
     * time--------------画图动画执行的时间
     */
    draw(id, percent, animTime, gradient1, gradient2, i, pageidx) {
      var that = this
      // 在Vue中获取canvas上下文的方式
      const canvas = document.getElementById(id)
      if (!canvas) return

      const ctx2 = canvas.getContext("2d")
      if (percent == 0) return

      that.ctx2 = ctx2

      // eslint-disable-next-line no-unused-vars
      var time = animTime / percent

      // 获取canvas的宽高
      const rect = canvas.getBoundingClientRect()
      var w = parseInt(rect.width / 2) // 获取canvas宽的的一半
      var h = parseInt(rect.height / 2) // 获取canvas高的一半

      that.run(id, percent, w, h, gradient1, gradient2, i, pageidx)
    },

    // 切换tab
    changetab(index) {
      let curidx = index
      let condition = this.condition
      let currentIndex = this.currentIndex
      let laynum = this.laynum
      let assortArr = []
      let sortedArr = []

      // 显示加载中
      // 在Vue中可以使用其他加载组件替代
      console.log("加载中...")

      // 保级tab时获取降级规则
      if (curidx == 0) {
        if (
          condition.GradeConditionList &&
          condition.GradeConditionList.length > 0 &&
          (!condition.GradeConditionListAnd || condition.GradeConditionListAnd.length === 0)
        ) {
          // 只有或关系
          condition.ConditionList = condition.GradeConditionList
          condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
          laynum = condition.ConditionList.length >= 6 ? 5 : condition.ConditionList.length - 1
        } else if (
          (!condition.GradeConditionList || condition.GradeConditionList.length === 0) &&
          condition.GradeConditionListAnd &&
          condition.GradeConditionListAnd.length > 0
        ) {
          // 只有且关系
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
          condition.GradeConditionList &&
          condition.GradeConditionList.length > 0 &&
          condition.GradeConditionListAnd &&
          condition.GradeConditionListAnd.length > 0
        ) {
          // 或关系&且关系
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
      } else {
        if (condition.GradingGradeConditionList && condition.GradingGradeConditionList.length > 0) {
          condition.ConditionList = condition.GradingGradeConditionList
          laynum = condition.ConditionList.length >= 6 ? 5 : condition.ConditionList.length - 1
          this.docondition(condition.ConditionList)
          condition.LayerConditionList = []
          this.drawcircle(condition.ConditionList, 0)
          condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)

          currentIndex = 0
        } else {
          condition.ConditionList = []
          condition.LayerConditionList = []
        }
      }

      this.curtab = curidx
      this.condition = condition
      this.currentIndex = currentIndex
      this.laynum = laynum

      // 隐藏加载中
      console.log("加载完成")
    },

    // 升降级规则
    getGradeChangeRuleList() {
      // 空方法，保留原结构
    },

    // 数组分组适配滚屏数据/6个一组
    grouparr(data, num) {
      let result = []
      for (let i = 0; i < data.length; i += num) {
        result.push(data.slice(i, i + num))
      }
      return result
    },

    // 滚图
    swiperChange(e) {
      let currentIndex = e.detail.current
      let condition = this.condition
      let LayerConditionList = condition.LayerConditionList
      let laynum = this.laynum
      let isfirst = this.isfirst

      // 避免重复绘制canvas
      if (isfirst) {
        this.drawcircle(LayerConditionList[currentIndex], currentIndex)
        isfirst = false
      }

      // 升级条件个数来显示最内层圆环
      laynum = LayerConditionList[currentIndex].length >= 6 ? 5 : LayerConditionList[currentIndex].length - 1

      this.currentIndex = currentIndex
      this.condition = condition
      this.laynum = laynum
      this.isfirst = isfirst
    },

    // 升级到下一个等级条件
    getMallCardUpCondition(res) {
      let self = this

      // 这里直接使用传入的数据，而不是调用API
      let condition = res.d
      // eslint-disable-next-line no-unused-vars
      let LayerConditionList = []
      let GradeConditionList = condition.GradeConditionList
      let GradeConditionListAnd = condition.GradeConditionListAnd
      let GradingGradeConditionList = condition.GradingGradeConditionList
      let isshowcondition = self.isshowcondition
      let curtab = self.curtab
      let currentIndex = self.currentIndex
      let laynum = self.laynum
      let assortArr = []
      let sortedArr = []

      // 默认优先展示升级数
      if ((GradeConditionList && GradeConditionList.length > 0) || (GradeConditionListAnd && GradeConditionListAnd.length > 0)) {
        // 升级规则中的或关系
        if (GradeConditionList && GradeConditionList.length > 0) {
          self.docondition(GradeConditionList)
          condition.ConditionList = GradeConditionList
        }

        // 升级规则中的且关系（数据是双层数组嵌套）
        if (GradeConditionListAnd && GradeConditionListAnd.length > 0) {
          condition.ConditionListAnd = GradeConditionListAnd
          GradeConditionListAnd.map(citem => {
            self.docondition(citem)
          })

          GradeConditionListAnd.forEach(item => {
            assortArr.push(...item)
          })
        }

        // 绘制圆环
        if (GradeConditionList && GradeConditionList.length > 0 && (!GradeConditionListAnd || GradeConditionListAnd.length === 0)) {
          self.drawcircle(GradeConditionList, currentIndex)
          condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
        } else if (GradeConditionListAnd && GradeConditionListAnd.length > 0 && (!GradeConditionList || GradeConditionList.length === 0)) {
          self.drawcircle(assortArr, currentIndex)
          condition.LayerConditionList = self.grouparr(assortArr, 6)
        } else if (GradeConditionList && GradeConditionList.length > 0 && GradeConditionListAnd && GradeConditionListAnd.length > 0) {
          // 展示圆环的数据是或关系和且关系的组合
          sortedArr.push(...condition.ConditionList, ...assortArr)
          condition.LayerConditionList = self.grouparr(sortedArr, 6)
          self.drawcircle(sortedArr, currentIndex)
        }
      } else {
        // 如果只有降级规则时,降级开关关闭则即使有降级数据都不展示
        if (GradingGradeConditionList && GradingGradeConditionList.length > 0) {
          self.docondition(GradingGradeConditionList)
          self.drawcircle(GradingGradeConditionList, currentIndex)
          condition.ConditionList = GradingGradeConditionList
          condition.LayerConditionList = self.grouparr(condition.ConditionList, 6)
          curtab = 1
          isshowcondition = condition.IsCardAutoDegrade
        }
      }

      // 升级条件数据或降级条件数据有一个有数据 不显示tab；只有都有数据时才显示tab
      let isshowtab = self.isshowtab
      if (
        ((GradeConditionList && GradeConditionList.length > 0) || (GradeConditionListAnd && GradeConditionListAnd.length > 0)) &&
        GradingGradeConditionList &&
        GradingGradeConditionList.length > 0
      ) {
        isshowtab = true
      } else {
        isshowtab = false
      }

      // 卡等级变更时间
      if (condition) {
        if (condition.GradeChangeTime) {
          condition.GradeChangeTime = this.dateFormat(condition.GradeChangeTime, "yyyy年MM月dd日")
        }
      }

      // 升级条件个数来显示最内层圆环
      if (condition.ConditionList && (!condition.ConditionListAnd || condition.ConditionListAnd.length === 0)) {
        laynum = condition.ConditionList.length >= 6 ? 5 : condition.ConditionList.length - 1
      } else if (condition.ConditionListAnd && (!condition.ConditionList || condition.ConditionList.length === 0)) {
        laynum = assortArr.length >= 6 ? 5 : assortArr.length - 1
      } else if (condition.ConditionList && condition.ConditionListAnd) {
        laynum = sortedArr.length >= 6 ? 5 : sortedArr.length - 1
      }

      self.isshowcondition = isshowcondition
      self.condition = condition
      self.isshowtab = isshowtab
      self.curtab = curtab
      self.laynum = laynum
    },

    // 处理升降级数据
    docondition(data) {
      data.forEach(item => {
        // 截取数字部分
        let m = item.ConditionValue.match(/\d+(.\d+)?/g)
        item.number = m[0]

        let a = item.ConditionValue.indexOf(m[0])
        let b = m[0].length

        // 截取单位
        let start = a + b
        let u = item.ConditionValue.substring(start)
        item.unit = u

        // 进度太小了画不出来
        let l = (item.ProgressRate / 360) * 100
        item.ProgressRatenew = 2 > l && l != 0 ? 1.5 : l
      })
    },

    // 初始化圆环进度条
    drawcircle(data, pageidx) {
      data.forEach((item, i) => {
        switch (i) {
          case 0:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, "#f6a424", "#fd7c29", i, pageidx)
            }, 300)
            break
          case 1:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, "#f6b446", "#fc8a4b", i, pageidx)
            }, 600)
            break
          case 2:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, "#f8c471", "#fda575", i, pageidx)
            }, 900)
            break
          case 3:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, "#fad69c", "#fdc69f", i, pageidx)
            }, 1200)
            break
          case 4:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, "#fbe0b3", "#fed1b4", i, pageidx)
            }, 1500)
            break
          case 5:
            setTimeout(() => {
              this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, "#f9ebd1", "#fde0ce", i, pageidx)
            }, 1800)
            break
        }
      })
    },

    // 日期格式化函数
    dateFormat(date, fmt) {
      // 简单实现日期格式化，实际项目中可能需要更完善的实现
      const d = new Date(date)
      const year = d.getFullYear()
      const month = d.getMonth() + 1
      const day = d.getDate()

      return fmt
        .replace("yyyy", year)
        .replace("MM", month < 10 ? "0" + month : month)
        .replace("dd", day < 10 ? "0" + day : day)
    },

    // 判断是否为空
    isNullOrEmpty(obj) {
      return obj === null || obj === undefined || obj.length === 0
    },
  },
}
</script>

<style lang="scss" scoped>
.raiders-component {
  margin-top: 12px; // 24rpx => 12px

  .upgrade {
    // padding: 1rpx $padlr_normal 50rpx;
    // min-height: 300px; // 600rpx => 300px
    min-height: 80px;
    border-bottom: 1px solid var(--split-line-color); // 1rpx => 1px (最小单位)
    margin-bottom: 5px; // 10rpx => 5px
  }

  .changetabs {
    display: flex;
    // justify-content: center;
    align-items: center;
    margin: 8px auto; // 16rpx => 8px
    // margin-bottom: 32rpx;

    // padding: 0 150rpx;
    div {
      display: block;
      height: 21px; // 42rpx => 21px
      // flex: 1;
      font-size: 15px; // 30rpx => 15px
      color: var(--text-color2);
      text-align: center;
      position: relative;

      // padding: 40rpx 0;
      &:first-child {
        margin-right: 28px; // 56rpx => 28px
      }

      &.cur {
        color: var(--main-color);
        font-weight: 500;

        &:after {
          content: "";
          display: block;
          height: 2px; // 4rpx => 2px
          width: 20px; // 40rpx => 20px
          background: var(--main-color);
          border-radius: 2px; // 4rpx => 2px
          position: absolute;
          bottom: 0;
          left: 50%;
          transform: translate(-50%, 0);
        }
      }
    }
  }

  .lastuptips {
    background-image: linear-gradient(0deg, #fffcf2 0%, #fff7d6 100%);
    color: #c8924b;
    text-align: center;
    padding: 7.5px 0; // 15rpx => 7.5px
    width: 63%;
    margin: 5px auto 10px; // 10rpx 20rpx => 5px 10px
  }

  .upcontents {
    // text-align: center;
    font-size: 14px; // 28rpx => 14px
    // padding-bottom: 40rpx;

    .tit {
      font-weight: 500; // $font-weight-medium
      font-family: PingFangSC-Regular;
      font-size: 16px; // 32rpx => 16px
      color: var(--text-color1);
      text-align: left;
      line-height: 23px; // 46rpx => 23px
    }

    .con {
      position: relative;
      margin-top: 10px; // 20rpx => 10px
      margin-left: 5px; // 10rpx => 5px
      font-size: 15px; // 30rpx => 15px
      color: var(--text-color1);

      &::before {
        content: "";
        display: block;
        width: 5px; // 10rpx => 5px
        height: 5px; // 10rpx => 5px
        border-radius: 50%;
        background: var(--main-color);
        position: absolute;
        left: -10px; // -20rpx => -10px
        top: 50%;
        transform: translateY(-50%);
      }

      .num {
        font-family: DINAlternate-Bold;
        font-size: 20px; // 40rpx => 20px
        font-weight: 700;
        color: var(--text-color1);
      }

      .bar {
        color: var(--text-color2); // $text-lv2
        position: relative;
        font-family: PingFangSC-Regular;
        font-size: 15px; // 30rpx => 15px
        line-height: 21px; // 42rpx => 21px
        color: var(--text-color1);

        &:not(:last-child) {
          // margin-bottom: 80rpx;
        }

        .num {
          font-family: DINAlternate-Bold;
          font-size: 20px; // 40rpx => 20px
          font-weight: 700;
          color: var(--text-color1);
        }

        &:not(:last-child):after {
          content: "或";
          position: absolute;
          left: 50%;
          bottom: -30px; // -60rpx => -30px
          color: var(--text-color1); // $text-lv1
          transform: translate(-50%, 0);
        }
      }
    }

    &.upcontentand {
      .tit {
        // margin: 10rpx 0 40rpx;
      }

      .upinner {
        &:not(:last-child) .tit {
          display: none;
        }

        &:not(:last-child) {
          margin-bottom: 20px; // 40rpx => 20px
        }
      }

      .bar:not(:last-child):after {
        content: "且";
      }
    }
  }

  .relegation {
    border-top: 1px solid var(--split-line-color); // 2rpx $line-split => 1px

    .rtit {
      color: var(--text-color1); // $text-lv1
      font-size: 16px; // 32rpx => 16px
      font-weight: 700; // $font-weight-bold
      margin: 16.5px 0 5px; // 33rpx 10rpx => 16.5px 5px
    }

    .rlist {
      .item {
        display: flex;
        color: var(--text-color1); // $text-lv1
        padding-top: 15px; // 30rpx => 15px

        &:not(:last-child) .rbar {
          border-bottom: 1px solid var(--split-line-color); // 2rpx $line-split => 1px
        }

        .lbar {
          text-align: center;

          .pic {
            width: 60px; // 120rpx => 60px
            height: 33px; // 66rpx => 33px
            margin-bottom: 8px; // 16rpx => 8px
            border-radius: 5px; // 10rpx => 5px
          }

          .name {
            max-width: 5em;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
          }
        }

        .rbar {
          margin-left: 18px; // 36rpx => 18px
          padding-bottom: 5px; // 10rpx => 5px
          flex: 1;

          .bar {
            margin-bottom: 10px; // 20rpx => 10px

            .tit {
              font-size: 10px; // 20rpx => 10px
              color: var(--text-color2); // $text-lv2
              margin-bottom: 5px; // 10rpx => 5px

              .iconfont {
                display: inline-block;
                font-size: 7px; // 14rpx => 7px
                margin-right: 5px; // 10rpx => 5px
              }

              .sicon_b {
                transform: rotate(80deg);
              }
            }

            .rules {
              line-height: 16px; // 32rpx => 16px
            }
          }
        }
      }
    }
  }

  //绘制圆环
  .canvasBox {
    height: 235px; // 470rpx => 235px
    position: relative;
    margin-top: 10px; // 20rpx => 10px
    min-width: 150px; // 300rpx => 150px
  }

  .cirinfor {
    &:before {
      content: "";
      display: inline-block;
      height: 1px; // 2rpx => 1px
      background: #fcbe8e;
      transform: rotate(-18deg);
      position: absolute;
    }

    &:after {
      content: "";
      display: inline-block;
      width: 111px; // 222rpx => 111px
      height: 1px; // 2rpx => 1px
      background: #fcbe8e;
      position: absolute;
    }

    .inner {
      width: 120px; // 240rpx => 120px
      font-size: 10px; // 20rpx => 10px
      position: relative;

      .ctype {
        color: var(--text-color2);
        margin-top: 10px; // 20rpx => 10px
        font-size: 10px; // 20rpx => 10px
      }
    }
  }

  .cbox5 .cirinfor,
  .cbox4 .cirinfor,
  .cbox3 .cirinfor {
    position: absolute;
    left: 61px; // 122rpx => 61px
    top: 24.5px; // 49rpx => 24.5px
    z-index: 100;

    .inner {
      text-align: left;
      left: -51.5px; // -103rpx => -51.5px
    }
  }

  .cbox2 .cirinfor,
  .cbox1 .cirinfor,
  .cbox0 .cirinfor {
    position: absolute;
    right: 61px; // 122rpx => 61px
    top: 18px; // 36rpx => 18px
    z-index: 100;

    .inner {
      text-align: right;

      .ctype {
        padding-left: 21px; // 42rpx => 21px
      }
    }
  }

  .cbox2 {
    .cirinfor {
      &:before {
        width: 115px; // 230rpx => 115px
        transform: rotate(55deg);
        top: 86px; // 172rpx => 86px
        left: -64px; // -128rpx => -64px
      }

      &:after {
        left: 26.5px; // 53rpx => 26.5px
        top: 133px; // 266rpx => 133px
        width: 95px; // 190rpx => 95px
      }
    }

    .inner {
      margin: 118px -50px 0 0; // 236rpx -100rpx => 118px -50px
    }
  }

  .cbox1 {
    .cirinfor {
      &:before {
        width: 62.5px; // 125rpx => 62.5px
        transform: rotate(35deg);
        top: 51px; // 102rpx => 51px
        left: -44.5px; // -89rpx => -44.5px
      }

      &:after {
        left: 12.5px; // 25rpx => 12.5px
        top: 69px; // 138rpx => 69px
        width: 109px; // 218rpx => 109px
      }
    }

    .inner {
      margin: 53.5px -50px 0 0; // 107rpx -100rpx => 53.5px -50px

      .ctype {
        padding-left: 32.5px !important; // 65rpx => 32.5px
      }
    }
  }

  .cbox0 {
    .cirinfor {
      &:before {
        width: 52.5px; // 105rpx => 52.5px
        transform: rotate(-24deg);
        right: 57.5px; // 115rpx => 57.5px
        top: 14px; // 28rpx => 14px
      }

      &:after {
        left: 10.5px; // 21rpx => 10.5px
        top: 3.5px; // 7rpx => 3.5px
      }
    }

    .inner {
      margin: -12.5px -50px 0 0; // -25rpx -100rpx => -12.5px -50px
    }
  }

  .cbox5 {
    .cirinfor {
      &:before {
        width: 82.5px; // 165rpx => 82.5px
        transform: rotate(-53deg);
        top: 94.5px; // 189rpx => 94.5px
        right: -56px; // -112rpx => -56px
      }

      &:after {
        left: -50px; // -100rpx => -50px
        top: 127.5px; // 255rpx => 127.5px
        width: 110px; // 220rpx => 110px
      }
    }

    .inner {
      margin: 112.5px -50px 0 0; // 225rpx -100rpx => 112.5px -50px

      .ctype {
        padding-right: 22.5px; // 45rpx => 22.5px
      }
    }
  }

  .cbox4 {
    .cirinfor {
      &:before {
        width: 50px; // 100rpx => 50px
        transform: rotate(-13deg);
        top: 57.5px; // 115rpx => 57.5px
        right: -38px; // -76rpx => -38px
      }

      &:after {
        right: 11px; // 22rpx => 11px
        top: 63px; // 126rpx => 63px
      }
    }

    .inner {
      margin: 48px -50px 0 0; // 96rpx -100rpx => 48px -50px

      .ctype {
        padding-right: 32.5px; // 65rpx => 32.5px
      }
    }
  }

  .cbox3 {
    .cirinfor {
      &:before {
        width: 65px; // 130rpx => 65px
        transform: rotate(44deg);
        left: 50.5px; // 101rpx => 50.5px
        top: 20px; // 40rpx => 20px
      }

      &:after {
        right: 10.5px; // 21rpx => 10.5px
        top: -3px; // -6rpx => -3px
      }
    }

    .inner {
      margin: -18px -50px 0 0; // -36rpx -100rpx => -18px -50px

      .ctype {
        padding-right: 5px; // 10rpx => 5px
      }
    }
  }

  // 使用循环生成不同尺寸的圆环样式
  $circle-sizes: ((0, 140px, 140px), (1, 124px, 124px), (2, 108px, 108px), (3, 92px, 92px), (4, 76px, 76px), (5, 60px, 60px));

  @each $i, $w, $h in $circle-sizes {
    .littleCircle#{$i} {
      border-radius: 50%;
      position: absolute;
      top: 0;
      bottom: 0;
      left: 0;
      right: 0;
      z-index: 16;
      margin: auto auto;
      background-color: var(--chat-block-bg2);
      color: var(--main-color); // $theme-color
      font-size: 17px; // 34rpx => 17px
      text-align: center;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      width: $w; // rpx => px
      height: $h; // rpx => px
      line-height: $h; // rpx => px
      max-width: $w; // rpx => px
    }
  }

  // 大圆环背景样式
  $big-circle-sizes: (
    (0, 156px, 156px, 3, rgba(246, 164, 36, 0.1)),
    (1, 140px, 140px, 4, rgba(246, 180, 70, 0.1)),
    (2, 124px, 124px, 5, rgba(248, 196, 113, 0.1)),
    (3, 108px, 108px, 6, rgba(250, 214, 156, 0.1)),
    (4, 92px, 92px, 7, rgba(251, 224, 179, 0.1)),
    (5, 76px, 76px, 8, rgba(249, 235, 209, 0.1))
  );

  @each $i, $w, $h, $z, $bg in $big-circle-sizes {
    .bigCircle#{$i} {
      width: $w; // rpx => px
      height: $h; // rpx => px
      border-radius: 50%;
      position: absolute;
      top: 0;
      bottom: 0;
      left: 0;
      right: 0;
      z-index: $z;
      margin: auto auto;
      background: $bg;
    }
  }

  // Canvas和图片样式
  $canvas-sizes: ((0, 156px, 156px, 10), (1, 140px, 140px, 11), (2, 124px, 124px, 12), (3, 108px, 108px, 13), (4, 92px, 92px, 14), (5, 76px, 76px, 15));

  @each $i, $w, $h, $z in $canvas-sizes {
    .canvasimg#{$i} {
      width: $w; // rpx => px
      height: $h; // rpx => px
      position: absolute;
      left: 0;
      top: 0;
      bottom: 0;
      right: 0;
      margin: auto auto;
      z-index: $z;
    }

    .canvas#{$i} {
      width: $w; // rpx => px
      height: $h; // rpx => px
      position: absolute;
      left: -9999px; // -9999rpx => -9999px (特殊值保持不变)
      top: 0;
      right: 0;
      bottom: 0;
      margin: auto auto;
      z-index: $z;
    }
  }

  .indication {
    display: flex;
    justify-content: center;
    margin: -15px auto 25px; // -30rpx 50rpx => -15px 25px

    .spot {
      width: 8px; // 16rpx => 8px
      height: 5px; // 10rpx => 5px
      border-radius: 2.5px; // 5rpx => 2.5px
      background: #e5eaee;
      margin-right: 4px; // 8rpx => 4px

      &.active {
        width: 12px; // 24rpx => 12px
        background: var(--main-color); // $theme-color
      }
    }
  }
}

.fc_default {
  color: var(--main-color);
}
</style>

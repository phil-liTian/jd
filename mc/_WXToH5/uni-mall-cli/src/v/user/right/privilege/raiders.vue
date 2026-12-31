<template>
  <view>
    <mc-head :backdelta="1" homeurl="123123" title="升级攻略"></mc-head>
    <view class="upgrade" :style="wrapStyle">
      <!-- tabs -->
      <view class="changetabs" v-if="condition.IsCardAutoDegrade && isshowtab">
        <text :class="curtab == index ? 'cur' : ''" @tap="changetab" :data-index="index" v-for="(item, index) in tabs" :key="index">{{ item }}</text>
      </view>

      <view class="lastuptips" v-if="condition.GradeChangeTime">最近一次卡等级变更：{{ condition.GradeChangeTime }}</view>
      
      <!--没有打开降级开关则即使有降级数据也不显示-->
      <block v-if="isshowcondition">
        <block v-if="condition.LayerConditionList && condition.LayerConditionList.length > 0">
          <!-- 圆环 -->
          <swiper class="canvasBox" @change="swiperChange" v-if="condition" :current="currentIndex">
            <block v-for="(item, index) in condition.LayerConditionList" :key="index">
              <swiper-item>
                <view :class="'littleCircle' + laynum"></view>
                <block v-for="(citem, cindex) in item" :key="cindex">
                  <view :class="'cbox cbox' + cindex">
                    <view :class="'bigCircle' + cindex"></view>
                    <canvas :canvas-id="'runCanvas_' + index + '_' + cindex" :id="'runCanvas_' + index + '_' + cindex" :class="'canvas' + cindex"></canvas>
                    <image :class="'canvasimg' + cindex" :src="citem.canvasUrl" mode="widthFix" v-if="citem.canvasUrl" />
                    <view class="cirinfor">
                      <view class="inner">
                        <view class="cnum"
                          ><text class="fc_default">{{ citem.CurrentValue }}</text
                          >/{{ citem.ConditionNumberValue }}</view
                        >
                        <view class="ctype">{{ citem.ConditionTitle }}</view>
                      </view>
                    </view>
                  </view>
                </block>
              </swiper-item>
            </block>
          </swiper>
          <view class="indication" v-if="condition.LayerConditionList && condition.LayerConditionList.length > 1">
            <block v-for="(item, index) in condition.LayerConditionList" :key="index">
              <view class="spot" :class="index == currentIndex ? 'active' : ''"></view>
            </block>
          </view>
        </block>
        <!-- 升到下一级所需条件 -->
        <view :class="['upcontents', isgrade ? 'upcontentands' : '']" v-if="condition.ConditionList && condition.ConditionList.length > 0">
          <view class="tit" v-if="curtab == 0"
            >当前等级<text class="fc_default">{{ relegation.CardTitle }}</text> 完成以下任意条件<text v-if="relegation.CardTitle.length > 10 || condition.NextMemberCardName.length > 8">\n</text>升级至<text class="fc_default">{{
              condition.NextMemberCardName
            }}</text>
          </view>
          <!--IsGraded 这个字段用于判断是否满足所有的保级条件，满足则不显示所需条件了-->
          <view class="tit" v-else-if="condition.IsGraded">
            当前等级 <text class="fc_default">{{ relegation.CardTitle }}</text> 已满足保级条件</view
          >
          <view class="tit" v-else>
            完成以下条件，可以保留当前等级 <text class="fc_default">{{ relegation.CardTitle }}</text></view
          >

          <view class="con" v-if="!condition.IsGraded || curtab == 0">
            <view class="bar" v-for="(item, index) in condition.ConditionList" :key="index"
              >{{ item.ConditionTitle }}还差
              <text class="fc_default"
                ><text class="num">{{ item.number }}</text> {{ item.unit }}</text
              >
            </view>
          </view>
        </view>
        <!--且关系 升级保级都有-->
        <view class="upcontents upcontentand" v-if="condition.ConditionListAnd && condition.ConditionListAnd.length > 0">
          <view class="tit"
            ><text v-if="condition.ConditionList.length>0">或者</text> 完成以下所有条件升级至<text class="fc_default">{{ condition.NextMemberCardName }}</text></view
          >
          <view class="upinner" v-for="(item, index) in condition.ConditionListAnd" :key="index">
            <view class="tit" v-if="condition.ConditionListAnd.length > 1"
              >或者完成以下所有条件升级至<text class="fc_default">{{ condition.NextMemberCardName }}</text></view
            >
            <view class="upcont">
              <view class="con">
                <view class="bar" v-for="(citem, cindex) in item" :key="cindex"
                  >{{ citem.ConditionTitle }}还差<text class="fc_default"
                    ><text class="num">{{ citem.number }}</text> {{ citem.unit }}</text
                  >
                </view>
              </view>
            </view>
          </view>
        </view>
      </block>

      <!-- 升降级规则 -->
      <view class="relegation">
        <view class="rtit" v-if="condition.ConditionList && condition.ConditionList.length > 0">升降级规则</view>
        <view class="rlist">
          <view class="item" v-for="(item, index) in relegation.ruleList.MCGradeChangeRuleList" :key="index">
            <view class="lbar">
              <image :src="item.MemberCardPhoto" class="pic"></image>
              <view class="name">{{ item.MemberCardName }}</view>
            </view>

            <view class="rbar">
              <view class="bar" v-if="item.UpgradeListOr.length > 0 || item.UpgradeListAnd.length > 0">
                <view class="tit">
                  <view class="uiconfont uicon-shakearrow"></view>
                  升级
                </view>
                <view v-if="item.UpgradeListOr.length > 0">
                  <text>完成以下任意条件可升级：</text>
                  <text v-for="(items, index) in item.UpgradeListOr" class="rules" :key="index">{{ items }}</text>
                </view>
                <view v-if="item.UpgradeListAnd.length > 0">
                  <text v-for="(items, index) in item.rules" class="rules" :key="index">{{ items }}</text>
                </view>
              </view>
              <view class="bar" v-if="item.DownGradeList.length > 0 && condition.IsCardAutoDegrade">
                <view class="tit">
                  <view class="uiconfont uicon-shakearrow sicon_b"></view>
                  降级
                </view>
                <view class="rules" v-for="(items, index1) in item.DownGradeList" :key="index1">{{ items }}</view>
              </view>
            </view>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    /**
     * 页面的初始数据
     */
    data() {
      return {
        //切换tab
        curtab: 0,
        tabs: ['升级', '保级'],
        relegation: {
          //当前卡等级
          CardTitle: '',
          //升降级规则
          ruleList: [],
        },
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
        isgrade: false,
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getUserAndMallCard()
    },

    methods: {
      //判断用户是否开卡
      async getUserAndMallCard() {
        const res = await this.$axios({
          url: `api/user/user/GetUserAndMallCard`,
          data: {
            MallId: this.mid,
          },
        })
        if (res.m === 1 && res.d !== null) {
          const info = res.d

          if (info.SyncState != 2) {
            var redirect = this.pageUrl
            var obcUrl = 'v/user/obc/index?redirectUrl=' + encodeURIComponent(redirect)
            this.$common.goRoutePage({ url: obcUrl })
          } else {
            this.relegation.CardTitle = res.d.CardTitle
            this.getGradeChangeRuleList()
            this.getMallCardUpCondition()
          }
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },

      // 绘制圆形进度条方法
      run(id, c, w, h, gradient1, gradient2, idx, pageidx) {
        const that = this
        var num = ((2 * Math.PI) / 100) * c - 0.5 * Math.PI // 设置渐变

        const ctx2 = that.ctx2
        var gradient = ctx2.createLinearGradient(200, 100, 100, 200)
        gradient.addColorStop('0', gradient1)
        gradient.addColorStop('1', gradient2) //会员圆环进度条

        ctx2.setLineWidth(8.1)
        ctx2.setStrokeStyle(gradient)
        ctx2.setLineCap('round')
        ctx2.beginPath()
        ctx2.arc(w, h, w - 4, -0.5 * Math.PI, num)
        ctx2.stroke() //将canvas转为img

        ctx2.draw(false, () => {
          uni.canvasToTempFilePath({
            canvasId: id,
            success: (res) => {
              const cnum = idx % 6
              const cpage = pageidx
              that.condition.LayerConditionList[cpage][cnum].canvasUrl = res.tempFilePath
              console.log('---------------tempFilePath', res.tempFilePath)
              this.$forceUpdate()
            },
          })
        })
      },

      /**
       * id----------------canvas画板id
       * time--------------画图动画执行的时间
       */
      draw(id, percent, animTime, gradient1, gradient2, i, pageidx) {
        var that = this
        that.ctx2 = uni.createCanvasContext(id)
        if (percent == 0) return
        var time = animTime / percent
        uni
          .createSelectorQuery()
          .select('#' + id)
          .boundingClientRect((rect) => {
            //监听canvas的宽高
            var w = parseInt(rect.width / 2) //获取canvas宽的的一半
            var h = parseInt(rect.height / 2) //获取canvas高的一半，
            that.run(id, percent, w, h, gradient1, gradient2, i, pageidx)
          })
          .exec()
      },

      //切换tab
      changetab(e) {
        const curidx = e.currentTarget.dataset.index
        const condition = this.condition
        let assortArr = []
        let sortedArr = []
        uni.showLoading({ title: '加载中...', mask: true })

        //保级tab时获取降级规则
        if (curidx == 0) {
          condition.ConditionListAnd = condition.ConditionListAndcopy
          if (!this.$common.isNullOrEmpty(condition.GradeConditionList) && this.$common.isNullOrEmpty(condition.GradeConditionListAnd)) {
            //只有或关系
            condition.ConditionList = condition.GradeConditionList
            condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
            this.laynum = condition.ConditionList.length >= 6 ? 5 : condition.ConditionList.length - 1
          } else if (this.$common.isNullOrEmpty(condition.GradeConditionList) && !this.$common.isNullOrEmpty(condition.GradeConditionListAnd)) {
            //只有且关系
            condition.GradeConditionListAnd.map((citem) => {
              this.docondition(citem)
            })

            condition.GradeConditionListAnd.forEach((item) => {
              assortArr.push(...item)
            })
            condition.ConditionList = []
            condition.LayerConditionList = this.grouparr(assortArr, 6)
            this.laynum = assortArr.length >= 6 ? 5 : assortArr.length - 1
          } else if (!this.$common.isNullOrEmpty(condition.GradeConditionList) && !this.$common.isNullOrEmpty(condition.GradeConditionListAnd)) {
            //或关系&且关系
            condition.GradeConditionListAnd.map((citem) => {
              this.docondition(citem)
            })

            condition.GradeConditionListAnd.forEach((item) => {
              assortArr.push(...item)
            })
            sortedArr.push(...condition.GradeConditionList, ...assortArr)
            condition.ConditionList = condition.GradeConditionList
            condition.LayerConditionList = this.grouparr(sortedArr, 6)
            this.laynum = sortedArr.length >= 6 ? 5 : sortedArr.length - 1
          }
          this.isgrade = false
        } else {
          if (condition.GradingGradeConditionList && condition.GradingGradeConditionList.length > 0) {
            //保级的或关系要处理为且关系
            condition.ConditionList = condition.GradingGradeConditionList
            this.laynum = condition.ConditionList.length >= 6 ? 5 : condition.ConditionList.length - 1
            this.docondition(condition.ConditionList)
            condition.LayerConditionList = []
            this.drawcircle(condition.ConditionList, 0)
            condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
            this.currentIndex = 0
            this.isgrade = true
            condition.ConditionListAnd = []
          } else if (condition.GradingGradeConditionListAnd && condition.GradingGradeConditionListAnd.length > 0) {
            //保级的且关系要处理为或关系
            condition.ConditionList = condition.GradingGradeConditionListAnd
            this.laynum = condition.ConditionList.length >= 6 ? 5 : condition.ConditionList.length - 1
            this.docondition(condition.ConditionList)
            condition.LayerConditionList = []
            this.drawcircle(condition.ConditionList, 0)
            condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
            condition.ConditionListAnd = []
            this.isgrade = false
          } else {
            condition.ConditionList = []
            condition.ConditionListAnd = []
            condition.LayerConditionList = []
            this.isgrade = false
          }
        }

        this.curtab = curidx
        this.condition = condition
        uni.hideLoading()
      },

      //升降级规则
      async getGradeChangeRuleList() {
        const res = await this.$axios({
          url: 'api/user/User/GetGradeChangeRuleListV2',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          const ruleList = res.d
          const relegation = this.relegation
          ruleList.MCGradeChangeRuleList.map((item) => {
            item.MemberCardPhoto = this.$common.formatImgUrl(item.MemberCardPhoto, 710, 420, 1, 100, '_raw')
            if (!this.$common.isNullOrEmpty(item.UpgradeListAnd)) {
              if (item.UpgradeListAnd.length == 1) {
                item.rules = item.UpgradeListOr && item.UpgradeListOr.length > 0 ? [`或者完成以下所有条件可升级：${item.UpgradeListAnd[0]}`] : [`完成以下所有条件可升级：${item.UpgradeListAnd[0]}`]
              } else {
                let newarr = []
                for (let i = 1; i < item.UpgradeListAnd.length; i++) {
                  newarr.push('或者完成以下所有条件可升级：' + item.UpgradeListAnd[i])
                }
                item.rules = item.UpgradeListOr && item.UpgradeListOr.length > 0 ? [`或者完成以下所有条件可升级：${item.UpgradeListAnd[0]}`, ...newarr] : [`完成以下所有条件可升级：${item.UpgradeListAnd[0]}`, ...newarr]
              }
            }
          })
          relegation.ruleList = ruleList
          setTimeout(() => {
            this.relegation = relegation
          }, 1000)
        }
      },

      //数组分组适配滚屏数据/6个一组
      grouparr(data, num) {
        let result = []
        for (let i = 0; i < data.length; i += num) {
          result.push(data.slice(i, i + num))
        }
        return result
      },

      //滚图
      swiperChange(e) {
        let currentIndex = e.detail.current
        let condition = this.condition
        let LayerConditionList = condition.LayerConditionList
        let isfirst = this.isfirst

        //避免重复绘制canvas
        if (isfirst) {
          this.drawcircle(LayerConditionList[currentIndex], currentIndex)
          isfirst = false
        }

        //升级条件个数来显示最内层圆环
        this.laynum = LayerConditionList[currentIndex].length >= 6 ? 5 : LayerConditionList[currentIndex].length - 1

        this.currentIndex = currentIndex
        this.condition = condition
        this.isfirst = isfirst
      },

      //升级到下一个等级条件
      async getMallCardUpCondition() {
        const res = await this.$axios({
          url: 'api/user/User/GetMallCardUpCondition',
          data: {
            MallID: this.mid,
          },
        })
        if (res.m === 1) {
          const condition = res.d
          const GradeConditionList = condition.GradeConditionList
          const GradeConditionListAnd = condition.GradeConditionListAnd
          const GradingGradeConditionList = condition.GradingGradeConditionList //保级的或关系
          const GradingGradeConditionListAnd = condition.GradingGradeConditionListAnd //保级的且关系
          const currentIndex = this.currentIndex
          let curtab = this.curtab
          let isshowcondition = this.isshowcondition
          const assortArr = []
          const sortedArr = []

          //默认优先展示升级数
          if ((GradeConditionList && GradeConditionList.length > 0) || (GradeConditionListAnd && GradeConditionListAnd.length > 0)) {
            this.isgrade = false
            //升级规则中的或关系
            if (GradeConditionList && GradeConditionList.length > 0) {
              this.docondition(GradeConditionList)
              condition.ConditionList = GradeConditionList
            } else {
              condition.ConditionList = []
            }

            //升级规则中的且关系（数据是双层数组嵌套）
            if (GradeConditionListAnd && GradeConditionListAnd.length > 0) {
              condition.ConditionListAnd = GradeConditionListAnd
              condition.ConditionListAndcopy = GradeConditionListAnd
              GradeConditionListAnd.map((citem) => {
                this.docondition(citem)
              })

              GradeConditionListAnd.forEach((item) => {
                assortArr.push(...item)
              })
            } else {
              condition.ConditionListAnd = []
            }

            //绘制圆环
            if (GradeConditionList && GradeConditionList.length > 0 && this.$common.isNullOrEmpty(GradeConditionListAnd)) {
              this.drawcircle(GradeConditionList, currentIndex)
              condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
            } else if (GradeConditionListAnd && GradeConditionListAnd.length > 0 && this.$common.isNullOrEmpty(GradeConditionList)) {
              this.drawcircle(assortArr, currentIndex)
              condition.LayerConditionList = this.grouparr(assortArr, 6)
            } else if (GradeConditionList && GradeConditionList.length > 0 && GradeConditionListAnd && GradeConditionListAnd.length > 0) {
              //展示圆环的数据是或关系和且关系的组合
              sortedArr.push(...condition.ConditionList, ...assortArr)
              condition.LayerConditionList = this.grouparr(sortedArr, 6)
              this.drawcircle(sortedArr, currentIndex)
            }
          } else {
            //如果只有降级规则时,降级开关关闭则即使有降级数据都不展示
            if ((GradingGradeConditionList && GradingGradeConditionList.length > 0) || (GradingGradeConditionListAnd && GradingGradeConditionListAnd.length > 0)) {
              //保级规则中的且关系要处理成或关系
              if (GradingGradeConditionListAnd && GradingGradeConditionListAnd.length > 0) {
                this.docondition(GradingGradeConditionListAnd)
                condition.ConditionList = GradingGradeConditionListAnd
                this.drawcircle(GradingGradeConditionListAnd, currentIndex)
                condition.LayerConditionList = this.grouparr(GradingGradeConditionListAnd, 6)
                this.isgrade = false
              }

              //保级规则中的或关系要处理成且关系
              if (GradingGradeConditionList && GradingGradeConditionList.length > 0) {
                condition.ConditionList = GradingGradeConditionList
                this.docondition(condition.ConditionList)
                this.drawcircle(condition.ConditionList, 0)
                condition.LayerConditionList = this.grouparr(condition.ConditionList, 6)
                this.isgrade = true
              }

              this.curtab = 1
              this.isshowcondition = condition.IsCardAutoDegrade
            }
          }

          //升级条件数据或降级条件数据有一个有数据 不显示tab；只有都有数据时才显示tab
          let isshowtab = this.isshowtab
          if ((GradeConditionList && GradeConditionList.length > 0) || (GradeConditionListAnd && GradeConditionListAnd.length > 0)) {
            if ((GradingGradeConditionList && GradingGradeConditionList.length > 0) || (GradingGradeConditionListAnd && GradingGradeConditionListAnd.length > 0)) {
              isshowtab = true
            } else {
              isshowtab = false
            }
          } else {
            isshowtab = false
          }

          //卡等级变更时间
          if (!this.$common.isNullOrEmpty(condition)) {
            if (condition.GradeChangeTime) {
              condition.GradeChangeTime = this.$common.dateFormat(condition.GradeChangeTime, 'yyyy年MM月dd日')
            }
          }

          //升级条件个数来显示最内层圆环
          if (condition.ConditionList && this.$common.isNullOrEmpty(condition.ConditionListAnd)) {
            this.laynum = condition.ConditionList.length >= 6 ? 5 : condition.ConditionList.length - 1
          } else if (condition.ConditionListAnd && this.$common.isNullOrEmpty(condition.ConditionList)) {
            this.laynum = assortArr.length >= 6 ? 5 : assortArr.length - 1
          } else if (condition.ConditionList && condition.ConditionListAnd) {
            this.laynum = sortedArr.length >= 6 ? 5 : sortedArr.length - 1
          }
          this.condition = condition
          this.isshowtab = isshowtab
          this.curtab = curtab
          this.isshowcondition = isshowcondition
        }
      },

      //处理升降级数据
      docondition(data) {
        data.forEach((item, i) => {
          //截取数字部分
          let m = item.ConditionValue.match(/\d+(\.\d+)?/g, '')
          item.number = m[0]
          let a = item.ConditionValue.indexOf(item.number)
          let b = item.number.length

          const start = a + b
          const u = item.ConditionValue.substring(start)
          item.unit = u //进度太小了画不出来

          const l = (item.ProgressRate / 360) * 100

          item.ProgressRatenew = 2 > l && l != 0 ? 1.5 : l
        })
      },

      //初始化圆环进度条
      drawcircle(data, pageidx) {
        data.forEach((item, i) => {
          switch (i) {
            case 0:
              setTimeout(() => {
                this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f6a424', '#fd7c29', i, pageidx)
              }, 300)
              break

            case 1:
              setTimeout(() => {
                this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f6b446', '#fc8a4b', i, pageidx)
              }, 600)
              break

            case 2:
              setTimeout(() => {
                this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f8c471', '#fda575', i, pageidx)
              }, 900)
              break
            case 3:
              setTimeout(() => {
                this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#fad69c', '#fdc69f', i, pageidx)
              }, 1200)
              break
            case 4:
              setTimeout(() => {
                this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#fbe0b3', '#fed1b4', i, pageidx)
              }, 1500)
              break
            case 5:
              setTimeout(() => {
                this.draw(`runCanvas_${pageidx}_${i}`, item.ProgressRatenew, 300, '#f9ebd1', '#fde0ce', i, pageidx)
              }, 1800)
              break
          }
        })
      },
    },
  }
</script>
<style>
  page {
    background: #fff;
  }
</style>
<style lang="scss" scoped>
  @import '../assets/raiders.scss';
</style>

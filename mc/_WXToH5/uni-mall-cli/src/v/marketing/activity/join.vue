<template>
  <view>
    <!--views/activity/join/index.wxml-->

    <!--<import src="../calendar/index.wxml"></import>-->
    <mc-head title="我要报名"></mc-head>
    <view class="activityJoin pagebottom190 bodyClass" :style="'padding-top:' + navigationBarHeight + 'px'">
      <view class="activjoin-top">
        <view class="activjoin-top-box">
          <image class="img" :src="activityInfo.Photo"></image>
          <view class="activjoin-top-tit font16">{{ activityInfo.PromotionName }}</view>
        </view>
      </view>
      <view class="activjoin-data">
        <view class="activjoin-data-tit">选择日期</view>
        <view class="activjoin-data-box">
          <template v-for="(item, idx) in choiceSessionDateListShow">
            <view :class="'activjoin-data-item ' + item.type" @tap="dataChoiceTap" :data-date="item.SessionDate" :key="idx">
              <view class="data">{{ item.date }}</view>
              <text class="weekday">{{ item.Week }}</text>
            </view>
          </template>
          <view class="activjoin-data-item" v-if="moreDate">
            <view class="moredata" @tap="openDatePick">更多可选日期</view>
          </view>
        </view>
      </view>
      <view class="activjoin-actnum">
        <view class="activjoin-actnum-tit">选择场次</view>
        <view class="activjoin-actnum-tips" v-if="activityInfo.IsOpenSingCountLimit">
          <view class="iconfont icontips"></view>
          <view class="tips-txt">{{ activityInfo.signTips }}</view>
        </view>
        <view class="activjoin-actnum-box">
          <template v-for="(item, idx) in sessionSelected">
            <view
              :class="'activjoin-actnum-item ' + (item.isSelected ? 'active' : '') + ' ' + (item.IsFullySession ? 'full' : '')"
              @tap="sessionChoice"
              :data-issuccess="item.IsDisplaySuccess"
              :data-isselected="item.isSelected"
              :data-isfully="item.IsFullySession"
              :data-id="item.SessionID"
              :key="idx"
            >
              <view class="activjoin-item-left">
                <view class="begintime">{{ item.SessionStartTime }}</view>
                <text class="endtime">{{ item.SessionEndTime }}结束</text>
              </view>
              <view class="activjoin-item-right success" v-if="item.IsDisplaySuccess == 1">已成功报名 </view>
              <view class="activjoin-item-right success" v-if="item.IsDisplaySuccess != 1 && item.IsFullySession">已报满 </view>
              <view class="activjoin-item-right-plus" v-if="item.IsDisplaySuccess != 1 && !item.IsFullySession">
                <view class="activjoin-item-right" v-if="item.StoreCount > 0 && !activityInfo.IsHideSignCount" :style="'margin-right:' + (item.isSelected ? '8' : '30') + 'rpx'"
                  >{{ item.IsAudit ? '限' : '剩余' }}<text :class="'num ' + (item.isSelected ? '' : 'dark')">{{ item.StoreCount }}</text
                  >人{{ item.isSelected ? '，报名' : '' }}</view
                >
                <view class="activjoin-item-right" v-if="item.StoreCount <= 0" :style="'margin-right:' + (item.isSelected ? '8' : '30') + 'rpx'">库存不足</view>
                <mc-count
                  :v="item.numbers"
                  v-if="item.isSelected"
                  :sessionID="item.SessionID"
                  :notEnough="item.isNotEnough"
                  :min="0"
                  :max="item.StoreRemaindCount"
                  :class="item.isSelected ? 'coutShow' : 'coutHide'"
                  @callback="callbackA"
                  @cancel="cancelCallback"
                ></mc-count>
                <view class="activjoin-item-right" v-if="item.isSelected">人</view>
              </view>
            </view>
          </template>
        </view>
      </view>
    </view>
    <view class="flm-footer">
      <view class="list" v-if="modelSelected.length > 0">
        <view :class="'txt yellow ' + (modelSelectedListShow ? 'open' : '')" @tap="modelSelectedShow">已选择{{ sessions }}个场次，共报名{{ person }}人次</view>
        <template v-if="modelSelectedListShow">
          <view v-for="(item, idx) in modelSelected" :key="idx" class="item">
            <text class="txt">{{ item.date }} {{ item.week }}{{ item.SessionStartTime }}-{{ item.SessionEndTime }}</text>
            <text class="txt" v-if="modelSelectedListShow">报名{{ item.numbers }}人次</text>
          </view>
        </template>
      </view>
      <view class="flm-footer-signup">
        <button :class="'acct-btn font16 ' + (nextBtnDisabled ? 'disabled' : '')" @tap="nextTap" :disabled="nextBtnDisabled">下一步</button>
        <view class="flm-footer-points">
          <text class="flm-footer-points-num" :style="'display:' + freeOrScore + ';'">{{ activityInfo.PayType == 0 ? freeOrScoreDec : freeOrScoreDec * (person > 0 ? person : 1) }}</text>
          <text :style="'display:' + scoreUnit + ';'">{{ scoreUnitDec }}</text>
          <text class="flm-footer-points-num" :style="'display:' + price + ';'">{{ activityInfo.PayAmount * (person > 0 ? person : 1) }}</text>
          <text :style="'display:' + priceUnit + ';'">元</text>
        </view>
      </view>
    </view>
    <view class="list-mask" @tap="modelSelectedShow" v-if="modelSelectedListShow"></view>

    <view class="calendar-wrap" v-if="isopenDatePick">
      <template data-type="template" data-is="calendar" data-attr="...calendar">
        <view class="flex box box-tb box-align-center">
          <view class="calendar pink-color box box-tb">
            <view class="top-header">
              <view class="cancel"
                ><text @tap="cancelfuc">{{ calendar.headerdatas.cancel }}</text></view
              >
              <view class="today"
                ><text @tap="jumpToToday">{{ calendar.headerdatas.today }}</text></view
              >
              <view class="submit"
                ><text @tap="submitfuc">{{ calendar.headerdatas.submit }}</text></view
              >
            </view>
            <view class="top-handle fs28 box box-lr box-align-center box-pack-center">
              <view class="prev box box-rl" @tap="choosePrevMonth" data-handle="prev">
                <view class="prev-handle box box-lr box-align-center box-pack-center"><i class="icon icon-prev"></i></view>
              </view>
              <view class="date-area box box-lr box-align-center box-pack-center">{{ calendar.curYear || '--' }} 年 {{ calendar.curMonth || '--' }} 月</view>
              <view class="next box box-lr" @tap="chooseNextMonth" data-handle="next">
                <view class="next-handle box box-lr box-align-center box-pack-center"><i class="icon icon-next"></i></view>
              </view>
            </view>
            <view class="weeks box box-lr box-align-center">
              <view v-for="(item, index) in calendar.weeksCh" :key="index" class="week fs28" :data-idx="index">{{ item }}</view>
            </view>
            <view class="perspective">
              <view
                :class="'days box box-lr box-wrap ' + (calendar.leftSwipe ? 'leftRoate' : '') + '  ' + (calendar.rightSwipe ? 'rightRoate' : '')"
                @touchstart="calendarTouchstart"
                @touchmove="calendarTouchmove"
                @touchend="calendarTouchend"
              >
                <view v-for="(item, index) in calendar.empytGrids" :key="index" class="grid disable-day-color box box-align-center box-pack-center" :data-idx="index">
                  <view class="day box box-align-center box-pack-center" v-if="calendar.empytGrids">{{ item }}</view>
                </view>
                <view v-for="(item, index) in calendar.days" :key="'days-' + index" class="grid normal-day-color box box-align-center box-pack-center" :data-disable="item.disable" :data-idx="index" @tap="tapDayItem">
                  <view class="day-with-dot box box-tb box-align-center box-pack-center">
                    <view v-if="item.showTodoLabel && todoLabelPos === 'top'" :class="item.todoText ? 'todo-text' : 'todo-dot'" :style="'background-color: ' + todoLabelColor">{{ item.todoText }}</view>
                    <view :class="'day ' + (item.choosed ? 'day-choosed-color pink-bg' : '') + ' ' + (item.disable ? 'disable-day-color disable-day-circle' : '') + ' box box-align-center box-pack-center'">{{ item.day }}</view>
                    <view v-if="item.showTodoLabel && todoLabelPos === 'bottom'" :class="item.todoText ? 'todo-text' : 'todo-dot'" :style="'background-color: ' + todoLabelColor">{{ item.todoText }}</view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>
      </template>
    </view>
  </view>
</template>

<script>
  const site = require('./site.js')
  import mcCount from './components/mc-count/mc-count'
  import initCalendar, { setTodoLabels, disableDay, switchView, enableDays } from './calendar'

  export default {
    data() {
      return {
        isopenDatePick: false,
        isWriteRI: false,
        promotionID: -1,
        authApplyId: '',
        memberId: '',
        activityInfo: {
          Photo: '',
          PromotionName: '',
          PayType: 0,
          PayAmount: 0,
        },
        choiceSessionDateList: [],
        choiceSessionDateListShow: [],
        choiceSessionModelList: [],
        enabledarr: [],
        sessionSelected: [],
        selectedDate: '',
        sessionID: -1,
        freeOrScore: '',
        freeOrScoreDec: '免费参与',
        scoreUnit: 'none',
        scoreUnitDec: '积分+ ',
        price: 'none',
        priceUnit: 'none',
        nextBtnDisabled: true,
        //多场次的时候如果都报名则底部下一步按钮置灰切不可点击
        modelSelected: [],
        //选择的场次集合
        modelSelectedListShow: false,
        moreDate: false,
        person: 0,
        sessions: 0,
        calendar: {
          weeksCh: [],
          headerdatas: [],
          days: [],
          curYear: '',
          curMonth: '',
          selectedDay: null,
          todoLabels: [],
          empytGrids: [],
          lastEmptyGrids: null,
          enableDays: [],
          enableDaysTimestamp: [],
          todayTimestamp: '',
          todoLabelPos: '',
          todoLabelColor: '',
          leftSwipe: 0,
          rightSwipe: 0,
        },
        gesture: {
          startX: 0,
          startY: 0,
        },
      }
    },
    components: { mcCount },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      this.promotionID = this.options.id || -1
      this.authApplyId = this.options.authApplyId || ''
      this.memberId = this.options.memberId || this.options.MemberID || ''
      this.scoreUnitDec = this.$store.getters.ext.jifen + '+ '
      this.getChoiceList()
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
    methods: {
      openDatePick: function () {
        this.isopenDatePick = true
      },

      switchView() {
        if (!this.weekMode) {
          switchView('week')
        } else {
          switchView()
        }
      },

      cancelfuc() {
        this.isopenDatePick = false
        this.selectedDate = ''
      },

      submitfuc() {
        this.isopenDatePick = false
        const selectedDate = this.selectedDate
        const choiceSessionDateList = this.choiceSessionDateList
        let dateJson = {}

        for (var i in choiceSessionDateList) {
          if (choiceSessionDateList[i].SessionDate == selectedDate) {
            dateJson = choiceSessionDateList[i]
          }
        }

        this.htmlSelect(dateJson)
        this.dataChoice(dateJson.SessionDate)
        this.sessionData(dateJson.SessionDate)
      },

      async getChoiceList() {
        const that = this
        const promotionID = this.promotionID
        let activityInfo = this.activityInfo
        let freeOrScore = this.freeOrScore
        let freeOrScoreDec = this.freeOrScoreDec
        let scoreUnit = this.scoreUnit
        let price = this.price
        let priceUnit = this.priceUnit
        let scoreUnitDec = this.scoreUnitDec
        const postData = {
          MallID: this.$store.getters.mid,
          PromotionID: promotionID,
          Version: 2,
        }
        const res = await this.$axios({ url: `api/hui/Activity/GetChoiseSessionList`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          activityInfo = res.d
          const isAudit = res.d.IsAudit
          const isWriteRI = res.d.IsWriteRI
          const choiceSessionDateList = res.d.ChoiceSessionDateList
          const choiceSessionModelList = res.d.ChoiceSessionModelList
          const enabledarr = []
          let moreDate = false

          if (choiceSessionDateList.length == 0 || choiceSessionModelList.length == 0) {
            return
          }

          activityInfo.Photo = that.$common.formatImgUrl(activityInfo.Photo, 120, 120, 1, 100, '_raw')

          if (res.d.PayType == 0) {
            freeOrScoreDec = '免费参与'
          } else if (res.d.PayType == 1) {
            //积分支付
            freeOrScoreDec = res.d.PayBonus
            scoreUnit = 'block'
            scoreUnitDec = that.$store.getters.ext.jifen
          } else if (res.d.PayType == 2) {
            //金额支付
            freeOrScore = 'none'
            price = 'block'
            priceUnit = 'block'
          } else if (res.d.PayType == 3) {
            //混合支付
            scoreUnit = 'block'
            price = 'block'
            priceUnit = 'block'
            freeOrScoreDec = res.d.PayBonus
          } //日期排序

          choiceSessionDateList.sort(function (a, b) {
            return a.SessionDate > b.SessionDate ? 1 : -1
          })

          if (choiceSessionDateList.length >= 6) {
            moreDate = true
          }

          for (var i = 0; i < choiceSessionDateList.length; i++) {
            //格式化日期
            if (i == 0) {
              choiceSessionDateList[i].type = 'active'
            } else {
              choiceSessionDateList[i].type = ''
            }

            choiceSessionDateList[i].SessionDate = that.$common.dateFormat(choiceSessionDateList[i].SessionDate, 'yyyy-MM-dd')
            choiceSessionDateList[i].date = that.$common.dateFormat(choiceSessionDateList[i].SessionDate, 'yy年MM月dd日') //初始化日期选择控件数据

            enabledarr.push(choiceSessionDateList[i].SessionDate)
          }

          for (let i = 0; i < choiceSessionModelList.length; i++) {
            choiceSessionModelList[i].SessionDate = that.$common.dateFormat(choiceSessionModelList[i].SessionDate, 'yyyy-MM-dd')
            choiceSessionModelList[i].date = that.$common.dateFormat(choiceSessionModelList[i].SessionDate, 'yy年MM月dd日') //格式化场次选择时间

            choiceSessionModelList[i].SessionStartTime = that.$common.dateFormat(choiceSessionModelList[i].SessionStartTime, 'HH:mm')
            choiceSessionModelList[i].SessionEndTime = that.$common.dateFormat(choiceSessionModelList[i].SessionEndTime, 'HH:mm')
            choiceSessionModelList[i].IsAudit = isAudit
            choiceSessionModelList[i].type = ''
          }

          choiceSessionModelList.forEach((item) => {
            choiceSessionDateList.forEach((ele) => {
              if (item.SessionDate == ele.SessionDate) {
                item.week = ele.Week
              }
            })
          })

          if (activityInfo.IsOpenSingCountLimit) {
            activityInfo.signTips = `每人最多可报名${activityInfo.PersionSignQuantity}人次`
            activityInfo.signTips += activityInfo.PersionSessionSignQuantity > 0 ? `，单个场次最多可报名${activityInfo.PersionSessionSignQuantity}人次` : ''
            if (activityInfo.IsSignCycleLimit) {
              const cycleTypeMap = { 1: '每日', 2: '每周', 3: '每月' }
              const typeStr = cycleTypeMap[activityInfo.CycleLimitType]
              activityInfo.typeStr = typeStr
              activityInfo.signTips += `，每人${typeStr}最多可报名${activityInfo.CycleSessionLimitCount}场次${activityInfo.CyclePersionRemaining}人次`
              if (activityInfo.DayCycleSessionLimit && activityInfo.DayCyclePersionLimit) {
                activityInfo.signTips += `，单日所有场次中最多可报名${activityInfo.DayCycleSessionLimit}场次${activityInfo.DayCyclePersionLimit}人次`
              }
            }
          }
          that.choiceSessionDateList = choiceSessionDateList
          that.choiceSessionModelList = choiceSessionModelList
          that.enabledarr = enabledarr
          that.isWriteRI = isWriteRI
          that.moreDate = moreDate
          that.activityInfo = activityInfo
          that.freeOrScore = freeOrScore
          that.freeOrScoreDec = freeOrScoreDec
          that.scoreUnit = scoreUnit
          that.price = price
          that.priceUnit = priceUnit
          that.scoreUnitDec = scoreUnitDec

          that.htmlSelect(choiceSessionDateList[0])
          that.sessionData(choiceSessionDateList[0].SessionDate)
          that.initCalendar(enabledarr)

          if (activityInfo.IsUserSignLimit) {
            that.nextBtnDisabled = true
            that.$common.showToast('已达报名次数上限')
          }
        } else {
          that.$common.showToast(res.e ? res.e : res.errMsg)
        }
      },
      initCalendar: function (enabledarr) {
        const that = this
        let selectedDate = this.selectedDate

        if (this.moreDate) {
          selectedDate = enabledarr[0]
          this.selectedDate = selectedDate
        }

        for (const i in enabledarr) {
          enabledarr[i] = that.$common.dateFormat(enabledarr[i], 'yyyy-M-d')
        }

        initCalendar({
          // multi: true, // 是否开启多选,
          // disablePastDay: true, // 是否禁选过去日期
          defaultDay: enabledarr[0],
          // 初始化日历时指定默认选中日期，如：'2018-3-6' 或 '2018-03-06'

          /**
           * 选择日期后执行的事件
           * @param { object } currentSelect 当前点击的日期
           * @param { array } allSelectedDays 选择的所有日期（当mulit为true时，才有allSelectedDays参数）
           */
          afterTapDay: (currentSelect, allSelectedDays) => {
            // console.log('===============================');
            // console.log('当前点击的日期', currentSelect);
            // console.log(
            //   '当前点击的日期是否有事件标记: ',
            //   currentSelect.hasTodo || false
            // );
            // allSelectedDays && console.log('选择的所有日期', allSelectedDays);
            // console.log('getSelectedDay方法', getSelectedDay());
            selectedDate = currentSelect.year + '-' + currentSelect.month + '-' + currentSelect.day
            selectedDate = that.$common.dateFormat(selectedDate, 'yyyy-MM-dd')
            that.selectedDate = selectedDate
          },

          whenChangeMonth(current, next) {
            //console.log(current);
            //console.log(next);
          },

          /**
           * 日期点击事件（此事件会完全接管点击事件）
           * @param { object } currentSelect 当前点击的日期
           * @param { object } event 日期点击事件对象
           */
          // onTapDay(currentSelect, event) {
          //   console.log(currentSelect);
          //   console.log(event);
          // },

          /**
           * 日历初次渲染完成后触发事件，如设置事件标记
           */
          afterCalendarRender(ctx) {
            //console.log(ctx);
            const data = [
              // {
              //   year: '2019',
              //   month: '3',
              //   day: '10'
              // },{
              //   year: '2019',
              //   month: '3',
              //   day: '15'
              // },{
              //   year: '2019',
              //   month: '3',
              //   day: '25'
              // },
              // {
              //   year: 2019,
              //   month: 3,
              //   day: 18,
              //   todoText: '待办'
              // }
            ] // 异步请求

            setTimeout(() => {
              setTodoLabels({
                pos: 'bottom',
                dotColor: '#40',
                days: data,
              })
              disableDay(1)
            }, 1000) //enableArea(['2019-3-7', '2019-3-28']);
            // 设置可选日期

            enableDays(enabledarr) //enableDays(['2019-03-07', '2019-03-28']);
          },
        })
      },
      sessionData: function (date) {
        const sessionSelected = []
        const choiceSessionModelList = this.choiceSessionModelList

        for (var i = 0; i < choiceSessionModelList.length; i++) {
          if (date == choiceSessionModelList[i].SessionDate) {
            //初始化场次数据
            sessionSelected.push(choiceSessionModelList[i])
          }
        } //时间排序

        sessionSelected.sort(function (a, b) {
          return a.SessionStartTime > b.SessionStartTime ? 1 : -1
        })

        const modelSelected = this.modelSelected
        modelSelected.forEach((item) => {
          sessionSelected.forEach((ele) => {
            if (item.SessionID == ele.SessionID) {
              ele.isSelected = true
              ele.numbers = item.numbers
              ele.isNotEnough = item.isNotEnough
            }
          })
        })
        this.sessionSelected = sessionSelected
        this.calculation()
      },
      htmlSelect: function (curSelect) {
        const choiceSessionDateList = this.choiceSessionDateList
        const indexNum = choiceSessionDateList.indexOf(curSelect)
        const showArr = choiceSessionDateList.slice(indexNum, indexNum + 5)
        this.choiceSessionDateListShow = showArr
      },
      dataChoiceTap: function (e) {
        const sessionDate = e.currentTarget.dataset.date
        this.dataChoice(sessionDate)
      },
      dataChoice: function (sessionDate) {
        const choiceSessionDateListShow = this.choiceSessionDateListShow
        const choiceSessionDateList = this.choiceSessionDateList

        for (const i in choiceSessionDateListShow) {
          choiceSessionDateListShow[i].type = ''

          if (choiceSessionDateListShow[i].SessionDate == sessionDate) {
            choiceSessionDateListShow[i].type = 'active'
          }
        }

        for (var i in choiceSessionDateList) {
          choiceSessionDateList[i].type = ''

          if (choiceSessionDateList[i].SessionDate == sessionDate) {
            choiceSessionDateList[i].type = 'active'
          }
        }
        this.choiceSessionDateListShow = choiceSessionDateListShow
        this.choiceSessionDateList = choiceSessionDateList
        this.sessionData(sessionDate)
      },
      sessionChoice: function (e) {
        const sessionID = e.currentTarget.dataset.id
        const isSelected = e.currentTarget.dataset.isselected
        const isSuccess = e.currentTarget.dataset.issuccess
        const isFully = e.currentTarget.dataset.isfully

        if (isSuccess == 1) {
          return
        }

        if (isFully) {
          return
        }

        let modelSelected = this.modelSelected
        const sessionSelected = this.sessionSelected
        const limit = this.activityInfo.SignLimitCount
        if (isSelected) {
          modelSelected.forEach((item, index) => {
            if (item.SessionID == sessionID) {
              modelSelected.splice(index, 1)
              modelSelected.sort(function (a, b) {
                return a.SessionDate + ' ' + a.SessionStartTime > b.SessionDate + ' ' + b.SessionStartTime ? 1 : -1
              })
            }
          })
          sessionSelected.forEach((item) => {
            if (item.SessionID == sessionID) {
              item.numbers = 0
              item.isSelected = false
            }
          })
          this.sessionID = sessionID
          this.modelSelected = modelSelected
          this.sessionSelected = sessionSelected
          this.calculation()
          return
        }

        const choiceSessionModelList = this.choiceSessionModelList
        if (limit == 1) {
          modelSelected = []
          choiceSessionModelList.forEach((item, index) => {
            if (item.SessionID != sessionID) {
              item.numbers = 0
              item.isSelected = false
            }
          })
        }
        sessionSelected.forEach((item, index) => {
          if (item.SessionID == sessionID) {
            item.numbers = 1
            item.isSelected = true
            item.isNotEnough = false
            modelSelected.push(item)
            modelSelected.sort(function (a, b) {
              return a.SessionDate + ' ' + a.SessionStartTime > b.SessionDate + ' ' + b.SessionStartTime ? 1 : -1
            })
          } else {
            if (limit == 1) {
              item.numbers = 0
              item.isSelected = false
              modelSelected.splice(index, 1)
            }
          }
        })
        this.modelSelected = modelSelected
        this.sessionID = sessionID
        this.sessionSelected = sessionSelected
        this.calculation()
      },
      //数量获取
      callbackA: function (e) {
        const sessionID = e.detail.id
        const modelSelected = this.modelSelected
        const sessionSelected = this.sessionSelected
        modelSelected.forEach((item) => {
          if (item.SessionID == sessionID) {
            item.numbers = parseInt(e.detail.count)
            item.isNotEnough = item.numbers > item.StoreCount //console.log('item = ', item)
          }
        })
        sessionSelected.forEach((item) => {
          if (item.SessionID == sessionID) {
            item.numbers = parseInt(e.detail.count)
            item.isNotEnough = item.numbers > item.StoreCount
          }
        })
        this.modelSelected = modelSelected
        this.sessionSelected = sessionSelected
        this.calculation()
      },
      cancelCallback: function (e) {
        const sessionID = e.detail.id
        const modelSelected = this.modelSelected
        const sessionSelected = this.sessionSelected
        modelSelected.forEach((item, index) => {
          if (item.SessionID == sessionID) {
            modelSelected.splice(index, 1)
            modelSelected.sort(function (a, b) {
              return a.SessionDate + ' ' + a.SessionStartTime > b.SessionDate + ' ' + b.SessionStartTime ? 1 : -1
            })
          }
        })
        sessionSelected.forEach((item) => {
          if (item.SessionID == sessionID) {
            item.numbers = 0
            item.isSelected = false
          }
        })
        this.sessionID = sessionID
        this.modelSelected = modelSelected
        this.sessionSelected = sessionSelected
        this.calculation()
      },
      nextTap: function () {
        if (this.sessions <= 0) {
          this.$common.showToast('请选择活动场')
          return
        }

        if (this.activityInfo.IsSignCycleLimit && this.person > this.activityInfo.CyclePersionRemaining) {
          this.$common.showToast(`${this.activityInfo.typeStr}报名最多剩余${this.activityInfo.SignLimitCount}人次`)
          return
        }

        if (this.person > this.activityInfo.SignLimitCount) {
          this.$common.showToast(`最多可以报名${this.activityInfo.SignLimitCount}人次`)
          return
        }

        this.checkCount()
      },
      calculation: function () {
        const modelSelected = this.modelSelected
        const sessions = modelSelected.length
        let person = 0
        modelSelected.forEach((item) => {
          person += item.numbers
        })
        const nextBtnDisabled = !(person > 0)
        this.sessions = sessions
        this.person = person
        this.nextBtnDisabled = nextBtnDisabled
      },
      modelSelectedShow: function () {
        this.modelSelectedListShow = !this.modelSelectedListShow
      },
      async checkCount() {
        const that = this
        const postData = {
          MallID: this.$store.getters.mid,
          PromotionID: this.promotionID,
          Version: 2,
        }
        const modelSelected = this.modelSelected
        const choiceSessionModelList = this.choiceSessionModelList
        const res = await this.$axios({ url: `api/hui/Activity/GetChoiseSessionList`, data: postData })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const modelList = res.d.ChoiceSessionModelList
          let isNotEnough = false
          modelSelected.forEach((ele) => {
            let isHave = false
            modelList.forEach((item) => {
              if (item.SessionID == ele.SessionID) {
                isHave = true

                if (item.StoreCount < ele.numbers) {
                  that.$common.showToast(`抱歉，${ele.date}${ele.week}${ele.SessionStartTime}-${ele.SessionEndTime}场次仅剩${item.StoreCount}人次`)
                  isNotEnough = true
                  ele.StoreCount = item.StoreCount
                  ele.isNotEnough = true
                  choiceSessionModelList.forEach((entity) => {
                    if (entity.SessionID == item.SessionID) {
                      entity.StoreCount = item.StoreCount
                    }
                  })
                  that.choiceSessionModelList = choiceSessionModelList
                  that.modelSelected = modelSelected
                  const sessionDate = ele.SessionDate
                  const choiceSessionDateList = that.choiceSessionDateList
                  let dateJson = {}
                  choiceSessionDateList.forEach((entity) => {
                    if (entity.SessionDate == sessionDate) {
                      dateJson = entity
                    }
                  })

                  for (var i in choiceSessionDateList) {
                    if (choiceSessionDateList[i].SessionDate == sessionDate) {
                      dateJson = choiceSessionDateList[i]
                    }
                  }
                  if (choiceSessionDateList.length > 6) {
                    that.htmlSelect(dateJson)
                  }
                  that.dataChoice(dateJson.SessionDate)
                  that.sessionData(dateJson.SessionDate)
                  return
                }
              }
            })

            if (!isHave) {
              //有场次无库存了
              that.$common.showToast(`抱歉，${ele.date}${ele.week}${ele.SessionStartTime}-${ele.SessionEndTime}场次已无库存`)
              isNotEnough = true
              ele.StoreCount = 0
              ele.isNotEnough = true
              choiceSessionModelList.forEach((entity) => {
                if (entity.SessionID == ele.SessionID) {
                  entity.StoreCount = 0
                }
              })
              that.modelSelected = modelSelected
              that.choiceSessionModelList = choiceSessionModelList
              const sessionDate = ele.SessionDate
              const choiceSessionDateList = that.choiceSessionDateList
              let dateJson = {}
              choiceSessionDateList.forEach((entity) => {
                if (entity.SessionDate == sessionDate) {
                  dateJson = entity
                }
              })

              for (var i in choiceSessionDateList) {
                if (choiceSessionDateList[i].SessionDate == sessionDate) {
                  dateJson = choiceSessionDateList[i]
                }
              }
              if (choiceSessionDateList.length > 6) {
                that.htmlSelect(dateJson)
              }
              that.dataChoice(dateJson.SessionDate)
              that.sessionData(dateJson.SessionDate)
              return
            }
          })

          if (isNotEnough) {
            return
          }

          const activityInfo = that.activityInfo //let sessionID = this.data.sessionID;

          const isWriteRI = that.isWriteRI
          const choiseSessionList = []
          const seenSessionIds = {}
          modelSelected.forEach((item) => {
            if (seenSessionIds[item.SessionID]) {
              return
            }
            seenSessionIds[item.SessionID] = true
            const obj = {
              SessionID: item.SessionID,
              Count: item.numbers,
            }
            choiseSessionList.push(obj)
          })
          that.$common.setCookie(site.Cookie_ActivitySessionList, JSON.stringify(choiseSessionList))
          const { query } = this.$Route
          let routeUrl = `v/marketing/activity/signup?id=${that.promotionID}&isAudit=${activityInfo.IsAudit}&isWriteRI=${isWriteRI}&isMulti=true&showBrushing=${query.showBrushing || false}`
          if (that.memberId) {
            routeUrl += `&memberId=${that.memberId}`
          }
          routeUrl += that.authApplyId ? `&authApplyId=${that.authApplyId}` : ''
          that.$common.goRoutePage({ url: routeUrl })
        } else {
          that.$common.showToast(res.e ? res.e : res.errMsg)
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background: $bg-gray-color;
    .activityJoin {
      padding-bottom: 130rpx;
      .activjoin-top {
        padding: 20rpx 32rpx;
        background: $white;
        .activjoin-top-box {
          display: flex;
          align-items: center;
          .img {
            width: 120rpx;
            height: 120rpx;
            margin-right: 30rpx;
            border-radius: 16rpx;
          }
          .activjoin-top-tit {
            flex: 1;
            min-width: 0;
            height: 120rpx;
            line-height: 60rpx;
            word-break: break-all;
            overflow: hidden;
            text-overflow: ellipsis;
            display: -webkit-box;
            -webkit-box-orient: vertical;
            -webkit-line-clamp: 2;
          }
        }
      }
      .activjoin-data {
        margin: 20rpx 32rpx;
        overflow: hidden;
        .activjoin-data-tit {
          font-size: 28rpx;
          color: $gray-300;
          margin-bottom: 20rpx;
        }
        .activjoin-data-box {
          .activjoin-data-item {
            float: left;
            width: 208rpx;
            height: 110rpx;
            margin: 0 31rpx 16rpx 0;
            background: $white;
            border-radius: 16rpx;
            text-align: center;
            &:nth-child(3n + 3) {
              margin-right: 0;
            }
            .data {
              line-height: 40rpx;
              color: $gray-500;
              padding-top: 18rpx;
            }
            .weekday {
              color: $gray-500;
            }
            .moredata {
              color: $gray-500;
              height: 100%;
              line-height: 110rpx;
            }
            &.active {
              background: $theme-color;
              .data {
                line-height: 40rpx;
                color: $white;
              }
              .weekday {
                color: $white;
              }
            }
          }
        }
      }
      .activjoin-actnum {
        margin: 20rpx 32rpx;
        overflow: hidden;
        .activjoin-actnum-tit {
          font-size: 28rpx;
          color: $gray-300;
          margin-bottom: 20rpx;
        }
        .activjoin-actnum-tips {
          background: #fff3f0;
          border-radius: 16rpx;
          padding: 15rpx 25rpx;
          display: flex;
          margin-bottom: 16rpx;
          .icontips {
            color: #f76a49;
            width: 28rpx;
            height: 28rpx;
            margin-right: 10rpx;
          }
          .tips-txt {
            font-size: 22rpx;
            color: #666;
            line-height: 30rpx;
          }
        }
        .activjoin-actnum-box {
          .activjoin-actnum-item {
            background: $white;
            width: 100%;
            height: 110rpx;
            margin: 16rpx 0;
            border-radius: 16rpx;
            &.full {
              background: #f4f4f4;
              border: 4rpx solid #f4f4f4;
              opacity: 0.5;
            }
            .activjoin-item-left {
              float: left;
              margin-left: 20rpx;
              padding-top: 10rpx;
              .begintime {
                font-size: 32rpx;
                line-height: 50rpx;
                color: $gray-500;
                font-weight: bold;
              }
              .endtime {
                font-size: 24rpx;
                color: $gray-300;
              }
            }
            .activjoin-item-right {
              float: right;
              font-size: 24rpx;
              line-height: 106rpx;
              margin-right: 30rpx;
              color: $gray-300;
              .limitnum {
                margin: 0 8rpx;
                font-weight: bold;
                color: $gray-500;
              }
            }
            .success {
              color: $theme-color;
            }
            .activjoin-item-right-plus {
              display: flex;
              float: right;
              .coutShow {
                display: block;
              }
              .coutHide {
                display: none;
              }
              .num {
                font-size: 32rpx;
                font-weight: bold;
                &.dark {
                  color: $gray-500;
                }
              }
            }
            &.active {
              background: $theme-color;
              .activjoin-item-left {
                color: $white;
                .begintime {
                  color: $white;
                }
                .endtime {
                  color: $white;
                }
              }
              .activjoin-item-right {
                color: $white;
                .limitnum {
                  color: $white;
                }
              }
            }
          }
        }
      }
    }
    .flm-footer {
      display: block;
      position: fixed;
      width: 100%;
      background: $white;
      bottom: 0;
      left: 0;
      padding: 0 32rpx;
      padding-bottom: calc(18rpx + var(--safe-bottom));
      z-index: 100;
      border-top: 1rpx solid $border-gray-color;
    }
    .flm-footer .flm-footer-signup {
      width: 100%;
      height: 100%;
    }
    .flm-footer .flm-footer-points {
      display: flex;
      float: right;
      height: 88rpx;
      line-height: 88rpx;
      margin-top: 18rpx;
      margin-right: 20rpx;
      color: $gray-300;
    }
    .flm-footer .flm-footer-points .flm-footer-points-num {
      color: $theme-color;
      font-size: 40rpx;
      vertical-align: center;
    }
    .flm-footer .acct-btn {
      float: right;
      width: 240rpx;
      height: 88rpx;
      line-height: 88rpx;
      margin-top: 18rpx;
      border-radius: 44rpx;
      color: $white;
      background: $btn-bg;
    }
    .flm-footer .list {
      width: 100vw;
      margin-left: -32rpx;
      background: #ffffff;
      .txt {
        font-size: 24rpx;
        color: $gray-300;
        &.yellow {
          width: 100%;
          background: #fff7d6;
          padding: 20rpx;
          color: #c8924b;
          text-align: center;
          &.open {
            &::after {
              transform: rotate(-45deg);
              margin-bottom: 0;
            }
          }
          &::after {
            display: inline-block;
            content: '';
            width: 12rpx;
            height: 12rpx;
            border: #c8924b solid;
            border-width: 1rpx 1rpx 0 0;
            transform: rotate(135deg);
            margin-left: 10rpx;
            margin-bottom: 5rpx;
          }
        }
      }
      .item {
        display: flex;
        justify-content: space-between;
        padding: 26rpx 64rpx 0;
      }
    }
    .list-mask {
      position: fixed;
      top: 0;
      /*   #ifdef  H5   */
      top: calc(88rpx + constant(safe-area-inset-top));
      top: calc(88rpx + env(safe-area-inset-top));
      /*   #endif   */
      left: 0;
      z-index: 99;
      width: 100%;
      height: 100%;
      background: rgba(0, 0, 0, 0.1);
    }
  }
  .calendar-wrap {
    width: 100%;
    height: 100vh;
    position: fixed;
    bottom: 0;
    left: 0;
    background: rgba(0, 0, 0, 0.5);
    z-index: 99;
  }
  .calendar {
    position: fixed;
    bottom: 0;
    left: 0;
    padding-bottom: calc(var(--safe-bottom) + 180rpx) !important;
    background: $white;
  }
  .switchView {
    width: 300rpx;
    margin-top: 50rpx;
  }

  .box {
    display: flex;
  }

  .box-lr {
    flex-direction: row;
  }

  .box-rl {
    flex-direction: row-reverse;
  }

  .box-tb {
    flex-direction: column;
  }

  .box-pack-center {
    justify-content: center;
  }

  .box-align-center {
    align-items: center;
  }

  .box-wrap {
    flex-wrap: wrap;
  }

  .flex {
    flex-grow: 1;
  }

  .bg {
    background-image: linear-gradient(to bottom, #faefe7, #ffcbd7);
    overflow: hidden;
  }

  .pink-color {
    color: #000;
  }

  .white-color {
    color: #fff;
  }

  .fs24 {
    font-size: 24rpx;
  }

  .fs28 {
    font-size: 28rpx;
  }

  .fs32 {
    font-size: 32rpx;
  }

  .fs36 {
    font-size: 36rpx;
  }

  .calendar {
    width: 100%;
    box-sizing: border-box;
  }

  .top-handle {
    height: 80rpx;
  }

  .prev {
    text-align: right;
    height: 80rpx;
  }

  .next {
    height: 80rpx;
  }

  .prev-handle {
    width: 80rpx;
    height: 100%;
  }

  .next-handle {
    width: 80rpx;
    height: 100%;
    color: #999;
  }

  .date-area {
    width: 200rpx;
    height: 80rpx;
    text-align: center;
    color: #000;
  }

  .weeks {
    /* height: 50rpx;
      line-height: 50rpx; */
    opacity: 0.5;
  }

  .week {
    text-align: center;
    width: 104rpx;
    height: 84rpx;
    line-height: 84rpx;
    color: $gray-500;
  }

  .grid {
    width: 104rpx;
    height: 74rpx;
  }

  .day {
    width: 60rpx;
    height: 60rpx;
    font-size: 26rpx;
    font-weight: 200;
  }

  .normal-day-color {
    /* color: #88d2ac; */
  }

  .day-choosed-color {
    color: #fff;
  }

  .todo-dot {
    width: 10rpx;
    height: 10rpx;
    border-radius: 50%;
    background-color: #cc5226;
  }

  .todo-text {
    font-size: 22rpx;
    color: #c2c2c2;
  }

  .day-with-dot {
    height: 72rpx;
  }

  .disable-day-color {
    color: #cacaca;
  }

  .disable-day-circle {
    /* background-color: #f6f6f7; */
    background-color: #fff;
  }

  .border-radius {
    border-radius: 50%;
    position: relative;
    left: 0;
    top: 0;
  }

  .pink-bg {
    background-color: $theme-color;
    transition: all 0.3s;
    animation-name: choosed;
    animation-duration: 0.5s;
    animation-timing-function: linear;
    animation-iteration-count: 1;
  }

  @keyframes choosed {
    from {
      transform: scale(1);
    }

    50% {
      transform: scale(0.9);
    }

    to {
      transform: scale(1);
    }
  }

  .purple-bg {
    background-color: #b8b8f1;
  }

  .right-triangle::after {
    content: '';
    display: block;
    width: 0;
    height: 0;
    border: 15rpx solid transparent;
    border-left-color: #ff629a;
    position: absolute;
    right: -22rpx;
    top: 18rpx;
  }

  .left-triangle::before {
    content: '';
    display: block;
    width: 0;
    height: 0;
    border: 15rpx solid transparent;
    border-right-color: #ff629a;
    position: absolute;
    left: -22rpx;
    top: 18rpx;
  }

  .tips {
    text-align: center;
    margin-top: 20rpx;
    margin-bottom: 20rpx;
  }

  .types {
    background-color: #ffedf4;
    height: 50rpx;
  }

  .types-desc {
    padding: 0 20rpx;
  }

  .type-name {
    margin-top: 50rpx;
    margin-bottom: 30rpx;
  }

  .type-desc {
    padding: 0 35rpx;
    line-height: 38rpx;
  }

  .explain {
    border-top: 1px solid #eee;
    width: 90%;
    margin: 20rpx 5% 20rpx 5%;
    padding: 20rpx 0;
  }

  .explain-title {
    font-weight: bold;
    margin-bottom: 15rpx;
  }

  .explain-item {
    padding: 8rpx 20rpx;
    color: #fff;
  }

  .left-border-radius {
    border-top-left-radius: 20rpx;
    border-bottom-left-radius: 20rpx;
  }

  .right-border-radius {
    border-top-right-radius: 20rpx;
    border-bottom-right-radius: 20rpx;
  }

  .perspective {
    perspective: 750rpx;
  }

  .leftRoate {
    transition: all 1s;
    transform: rotateY(-5deg);
  }

  .rightRoate {
    transition: all 1s;
    transform: rotateY(5deg);
  }

  /* 添加头部样式 */
  .top-header {
    overflow: hidden;
    background: #f8f8f8;
    height: 88rpx;
    line-height: 88rpx;
    font-size: 30rpx;
    text-align: center;
    position: relative;
  }
  .top-header .cancel {
    color: #000;
    position: absolute;
    left: 0;
  }
  .top-header .today {
    color: #000;
    position: absolute;
    width: 150rpx;
    left: 50%;
    margin-left: -75rpx;
  }
  .top-header .submit {
    color: $theme-color;
    position: absolute;
    right: 0;
  }
  .top-header text {
    height: 100%;
    display: block;
    padding: 0 30rpx;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwSzM2QTNNJTNFIiwiPG5vIHNvdXJjZT4iXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsbUNBQW1DO0FBQ25DLCtCQUErQjtBQUMvQjtFQUNFLG1CQUFtQixFQUFFO0VBQ3JCO0lBQ0Usc0JBQXNCLEVBQUU7SUFDeEI7TUFDRSxvQkFBb0I7TUFDcEIsZ0JBQWdCLEVBQUU7TUFDbEI7UUFDRSxhQUFhO1FBQ2IsbUJBQW1CLEVBQUU7UUFDckI7VUFDRSxhQUFhO1VBQ2IsY0FBYztVQUNkLG1CQUFtQjtVQUNuQixvQkFBb0IsRUFBRTtRQUN4QjtVQUNFLE9BQU87VUFDUCxZQUFZO1VBQ1osY0FBYztVQUNkLGtCQUFrQjtVQUNsQixxQkFBcUI7VUFDckIsZ0JBQWdCO1VBQ2hCLHVCQUF1QjtVQUN2QixvQkFBb0I7VUFDcEIsNEJBQTRCO1VBQzVCLHFCQUFxQixFQUFFO0lBQzdCO01BQ0UsbUJBQW1CO01BQ25CLGdCQUFnQixFQUFFO01BQ2xCO1FBQ0UsZ0JBQWdCO1FBQ2hCLFdBQVc7UUFDWCxvQkFBb0IsRUFBRTtNQUN4QjtRQUNFLFdBQVc7UUFDWCxhQUFhO1FBQ2IsY0FBYztRQUNkLHVCQUF1QjtRQUN2QixnQkFBZ0I7UUFDaEIsb0JBQW9CO1FBQ3BCLGtCQUFrQixFQUFFO1FBQ3BCO1VBQ0UsZUFBZSxFQUFFO1FBQ25CO1VBQ0Usa0JBQWtCO1VBQ2xCLFdBQVc7VUFDWCxrQkFBa0IsRUFBRTtRQUN0QjtVQUNFLFdBQVcsRUFBRTtRQUNmO1VBQ0UsV0FBVztVQUNYLFlBQVk7VUFDWixtQkFBbUIsRUFBRTtRQUN2QjtVQUNFLG1CQUFtQixFQUFFO1VBQ3JCO1lBQ0Usa0JBQWtCO1lBQ2xCLFdBQVcsRUFBRTtVQUNmO1lBQ0UsV0FBVyxFQUFFO0lBQ3JCO01BQ0UsbUJBQW1CO01BQ25CLGdCQUFnQixFQUFFO01BQ2xCO1FBQ0UsZ0JBQWdCO1FBQ2hCLFdBQVc7UUFDWCxvQkFBb0IsRUFBRTtNQUN4QjtRQUNFLGdCQUFnQjtRQUNoQixXQUFXO1FBQ1gsY0FBYztRQUNkLGVBQWU7UUFDZixvQkFBb0IsRUFBRTtRQUN0QjtVQUNFLFdBQVc7VUFDWCxrQkFBa0I7VUFDbEIsa0JBQWtCLEVBQUU7VUFDcEI7WUFDRSxnQkFBZ0I7WUFDaEIsa0JBQWtCO1lBQ2xCLFdBQVc7WUFDWCxpQkFBaUIsRUFBRTtVQUNyQjtZQUNFLGdCQUFnQjtZQUNoQixXQUFXLEVBQUU7UUFDakI7VUFDRSxZQUFZO1VBQ1osZ0JBQWdCO1VBQ2hCLG1CQUFtQjtVQUNuQixtQkFBbUI7VUFDbkIsV0FBVyxFQUFFO1VBQ2I7WUFDRSxjQUFjO1lBQ2QsaUJBQWlCO1lBQ2pCLFdBQVcsRUFBRTtRQUNqQjtVQUNFLGNBQWMsRUFBRTtRQUNsQjtVQUNFLGFBQWE7VUFDYixZQUFZLEVBQUU7VUFDZDtZQUNFLGNBQWMsRUFBRTtVQUNsQjtZQUNFLGFBQWEsRUFBRTtVQUNqQjtZQUNFLGdCQUFnQjtZQUNoQixpQkFBaUIsRUFBRTtZQUNuQjtjQUNFLGNBQWMsRUFBRTtRQUN0QjtVQUNFLG1CQUFtQixFQUFFO1VBQ3JCO1lBQ0UsV0FBVyxFQUFFO1lBQ2I7Y0FDRSxXQUFXLEVBQUU7WUFDZjtjQUNFLFdBQVcsRUFBRTtVQUNqQjtZQUNFLFdBQVcsRUFBRTtZQUNiO2NBQ0UsV0FBVyxFQUFFO0VBQ3pCO0lBQ0UsZUFBZTtJQUNmLFdBQVc7SUFDWCxnQkFBZ0I7SUFDaEIsU0FBUztJQUNULE9BQU87SUFDUCxnQkFBZ0I7SUFDaEIsZ0RBQWdEO0lBQ2hELDhCQUE4QixFQUFFO0VBQ2xDO0lBQ0UsV0FBVztJQUNYLFlBQVksRUFBRTtFQUNoQjtJQUNFLFlBQVk7SUFDWixhQUFhO0lBQ2Isa0JBQWtCO0lBQ2xCLGlCQUFpQjtJQUNqQixtQkFBbUI7SUFDbkIsV0FBVyxFQUFFO0VBQ2Y7SUFDRSxjQUFjO0lBQ2QsZ0JBQWdCO0lBQ2hCLHNCQUFzQixFQUFFO0VBQzFCO0lBQ0UsWUFBWTtJQUNaLGFBQWE7SUFDYixhQUFhO0lBQ2Isa0JBQWtCO0lBQ2xCLGlCQUFpQjtJQUNqQixvQkFBb0I7SUFDcEIsV0FBVztJQUNYLDREQUE0RCxFQUFFO0VBQ2hFO0lBQ0UsV0FBVztJQUNYLG1CQUFtQixFQUFFO0lBQ3JCO01BQ0UsZ0JBQWdCO01BQ2hCLGNBQWMsRUFBRTtNQUNoQjtRQUNFLFdBQVc7UUFDWCxtQkFBbUI7UUFDbkIsY0FBYztRQUNkLGNBQWM7UUFDZCxrQkFBa0IsRUFBRTtRQUNwQjtVQUNFLHlCQUF5QjtVQUN6QixnQkFBZ0IsRUFBRTtRQUNwQjtVQUNFLHFCQUFxQjtVQUNyQixXQUFXO1VBQ1gsWUFBWTtVQUNaLGFBQWE7VUFDYixxQkFBcUI7VUFDckIsMkJBQTJCO1VBQzNCLHlCQUF5QjtVQUN6QixrQkFBa0I7VUFDbEIsbUJBQW1CLEVBQUU7SUFDM0I7TUFDRSxhQUFhO01BQ2IsOEJBQThCO01BQzlCLHNCQUFzQixFQUFFO0VBQzVCO0lBQ0UsZUFBZTtJQUNmLE1BQU07SUMxTFYsb0JBQUE7SUFBQSxpREFBQTtJQUFBLDRDQUFBO0lBQUEsZ0JBQUE7SUQyTEksT0FBTztJQUNQLFdBQVc7SUFDWCxXQUFXO0lBQ1gsWUFBWTtJQUNaLDhCQUE4QixFQUFFOztBQUVwQztFQUNFLFdBQVc7RUFDWCxhQUFhO0VBQ2IsZUFBZTtFQUNmLFNBQVM7RUFDVCxPQUFPO0VBQ1AsOEJBQThCLEVBQUU7O0FBRWxDO0VBQ0UsZUFBZTtFQUNmLFNBQVM7RUFDVCxPQUFPO0VBQ1AsNERBQTREO0VBQzVELGdCQUFnQixFQUFFOztBQUVwQjtFQUNFLGFBQWE7RUFDYixpQkFBaUIsRUFBRSIsImZpbGUiOiJ0by5jc3MiLCJzb3VyY2VzQ29udGVudCI6WyIvKiB2aWV3cy9hY3Rpdml0eS9qb2luL2luZGV4Lnd4c3MgKi9cbkBpbXBvcnQgXCIuLi9jYWxlbmRhci9pbmRleC5jc3NcIjtcbnBhZ2Uge1xuICBiYWNrZ3JvdW5kOiAjZjRmNGY0OyB9XG4gIHBhZ2UgLmFjdGl2aXR5Sm9pbiB7XG4gICAgcGFkZGluZy1ib3R0b206IDEzMHJweDsgfVxuICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLXRvcCB7XG4gICAgICBwYWRkaW5nOiAyMHJweCAzMnJweDtcbiAgICAgIGJhY2tncm91bmQ6ICNmZmY7IH1cbiAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLXRvcCAuYWN0aXZqb2luLXRvcC1ib3gge1xuICAgICAgICBkaXNwbGF5OiBmbGV4O1xuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyOyB9XG4gICAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLXRvcCAuYWN0aXZqb2luLXRvcC1ib3ggLmltZyB7XG4gICAgICAgICAgd2lkdGg6IDEyMHJweDtcbiAgICAgICAgICBoZWlnaHQ6IDEyMHJweDtcbiAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDMwcnB4O1xuICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDE2cnB4OyB9XG4gICAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLXRvcCAuYWN0aXZqb2luLXRvcC1ib3ggLmFjdGl2am9pbi10b3AtdGl0IHtcbiAgICAgICAgICBmbGV4OiAxO1xuICAgICAgICAgIG1pbi13aWR0aDogMDtcbiAgICAgICAgICBoZWlnaHQ6IDEyMHJweDtcbiAgICAgICAgICBsaW5lLWhlaWdodDogNjBycHg7XG4gICAgICAgICAgd29yZC1icmVhazogYnJlYWstYWxsO1xuICAgICAgICAgIG92ZXJmbG93OiBoaWRkZW47XG4gICAgICAgICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XG4gICAgICAgICAgZGlzcGxheTogLXdlYmtpdC1ib3g7XG4gICAgICAgICAgLXdlYmtpdC1ib3gtb3JpZW50OiB2ZXJ0aWNhbDtcbiAgICAgICAgICAtd2Via2l0LWxpbmUtY2xhbXA6IDI7IH1cbiAgICBwYWdlIC5hY3Rpdml0eUpvaW4gLmFjdGl2am9pbi1kYXRhIHtcbiAgICAgIG1hcmdpbjogMjBycHggMzJycHg7XG4gICAgICBvdmVyZmxvdzogaGlkZGVuOyB9XG4gICAgICBwYWdlIC5hY3Rpdml0eUpvaW4gLmFjdGl2am9pbi1kYXRhIC5hY3RpdmpvaW4tZGF0YS10aXQge1xuICAgICAgICBmb250LXNpemU6IDI4cnB4O1xuICAgICAgICBjb2xvcjogIzk5OTtcbiAgICAgICAgbWFyZ2luLWJvdHRvbTogMjBycHg7IH1cbiAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLWRhdGEgLmFjdGl2am9pbi1kYXRhLWJveCAuYWN0aXZqb2luLWRhdGEtaXRlbSB7XG4gICAgICAgIGZsb2F0OiBsZWZ0O1xuICAgICAgICB3aWR0aDogMjA4cnB4O1xuICAgICAgICBoZWlnaHQ6IDExMHJweDtcbiAgICAgICAgbWFyZ2luOiAwIDMxcnB4IDE2cnB4IDA7XG4gICAgICAgIGJhY2tncm91bmQ6ICNmZmY7XG4gICAgICAgIGJvcmRlci1yYWRpdXM6IDE2cnB4O1xuICAgICAgICB0ZXh0LWFsaWduOiBjZW50ZXI7IH1cbiAgICAgICAgcGFnZSAuYWN0aXZpdHlKb2luIC5hY3RpdmpvaW4tZGF0YSAuYWN0aXZqb2luLWRhdGEtYm94IC5hY3RpdmpvaW4tZGF0YS1pdGVtOm50aC1jaGlsZCgzbiszKSB7XG4gICAgICAgICAgbWFyZ2luLXJpZ2h0OiAwOyB9XG4gICAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLWRhdGEgLmFjdGl2am9pbi1kYXRhLWJveCAuYWN0aXZqb2luLWRhdGEtaXRlbSAuZGF0YSB7XG4gICAgICAgICAgbGluZS1oZWlnaHQ6IDQwcnB4O1xuICAgICAgICAgIGNvbG9yOiAjNDQ0O1xuICAgICAgICAgIHBhZGRpbmctdG9wOiAxOHJweDsgfVxuICAgICAgICBwYWdlIC5hY3Rpdml0eUpvaW4gLmFjdGl2am9pbi1kYXRhIC5hY3RpdmpvaW4tZGF0YS1ib3ggLmFjdGl2am9pbi1kYXRhLWl0ZW0gLndlZWtkYXkge1xuICAgICAgICAgIGNvbG9yOiAjNDQ0OyB9XG4gICAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLWRhdGEgLmFjdGl2am9pbi1kYXRhLWJveCAuYWN0aXZqb2luLWRhdGEtaXRlbSAubW9yZWRhdGEge1xuICAgICAgICAgIGNvbG9yOiAjNDQ0O1xuICAgICAgICAgIGhlaWdodDogMTAwJTtcbiAgICAgICAgICBsaW5lLWhlaWdodDogMTEwcnB4OyB9XG4gICAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLWRhdGEgLmFjdGl2am9pbi1kYXRhLWJveCAuYWN0aXZqb2luLWRhdGEtaXRlbS5hY3RpdmUge1xuICAgICAgICAgIGJhY2tncm91bmQ6ICNmNWE2MjM7IH1cbiAgICAgICAgICBwYWdlIC5hY3Rpdml0eUpvaW4gLmFjdGl2am9pbi1kYXRhIC5hY3RpdmpvaW4tZGF0YS1ib3ggLmFjdGl2am9pbi1kYXRhLWl0ZW0uYWN0aXZlIC5kYXRhIHtcbiAgICAgICAgICAgIGxpbmUtaGVpZ2h0OiA0MHJweDtcbiAgICAgICAgICAgIGNvbG9yOiAjZmZmOyB9XG4gICAgICAgICAgcGFnZSAuYWN0aXZpdHlKb2luIC5hY3RpdmpvaW4tZGF0YSAuYWN0aXZqb2luLWRhdGEtYm94IC5hY3RpdmpvaW4tZGF0YS1pdGVtLmFjdGl2ZSAud2Vla2RheSB7XG4gICAgICAgICAgICBjb2xvcjogI2ZmZjsgfVxuICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLWFjdG51bSB7XG4gICAgICBtYXJnaW46IDIwcnB4IDMycnB4O1xuICAgICAgb3ZlcmZsb3c6IGhpZGRlbjsgfVxuICAgICAgcGFnZSAuYWN0aXZpdHlKb2luIC5hY3RpdmpvaW4tYWN0bnVtIC5hY3RpdmpvaW4tYWN0bnVtLXRpdCB7XG4gICAgICAgIGZvbnQtc2l6ZTogMjhycHg7XG4gICAgICAgIGNvbG9yOiAjOTk5O1xuICAgICAgICBtYXJnaW4tYm90dG9tOiAyMHJweDsgfVxuICAgICAgcGFnZSAuYWN0aXZpdHlKb2luIC5hY3RpdmpvaW4tYWN0bnVtIC5hY3RpdmpvaW4tYWN0bnVtLWJveCAuYWN0aXZqb2luLWFjdG51bS1pdGVtIHtcbiAgICAgICAgYmFja2dyb3VuZDogI2ZmZjtcbiAgICAgICAgd2lkdGg6IDEwMCU7XG4gICAgICAgIGhlaWdodDogMTEwcnB4O1xuICAgICAgICBtYXJnaW46IDE2cnB4IDA7XG4gICAgICAgIGJvcmRlci1yYWRpdXM6IDE2cnB4OyB9XG4gICAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLWFjdG51bSAuYWN0aXZqb2luLWFjdG51bS1ib3ggLmFjdGl2am9pbi1hY3RudW0taXRlbSAuYWN0aXZqb2luLWl0ZW0tbGVmdCB7XG4gICAgICAgICAgZmxvYXQ6IGxlZnQ7XG4gICAgICAgICAgbWFyZ2luLWxlZnQ6IDIwcnB4O1xuICAgICAgICAgIHBhZGRpbmctdG9wOiAxMHJweDsgfVxuICAgICAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLWFjdG51bSAuYWN0aXZqb2luLWFjdG51bS1ib3ggLmFjdGl2am9pbi1hY3RudW0taXRlbSAuYWN0aXZqb2luLWl0ZW0tbGVmdCAuYmVnaW50aW1lIHtcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgICAgICAgICBsaW5lLWhlaWdodDogNTBycHg7XG4gICAgICAgICAgICBjb2xvcjogIzQ0NDtcbiAgICAgICAgICAgIGZvbnQtd2VpZ2h0OiBib2xkOyB9XG4gICAgICAgICAgcGFnZSAuYWN0aXZpdHlKb2luIC5hY3RpdmpvaW4tYWN0bnVtIC5hY3RpdmpvaW4tYWN0bnVtLWJveCAuYWN0aXZqb2luLWFjdG51bS1pdGVtIC5hY3RpdmpvaW4taXRlbS1sZWZ0IC5lbmR0aW1lIHtcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMjRycHg7XG4gICAgICAgICAgICBjb2xvcjogIzk5OTsgfVxuICAgICAgICBwYWdlIC5hY3Rpdml0eUpvaW4gLmFjdGl2am9pbi1hY3RudW0gLmFjdGl2am9pbi1hY3RudW0tYm94IC5hY3RpdmpvaW4tYWN0bnVtLWl0ZW0gLmFjdGl2am9pbi1pdGVtLXJpZ2h0IHtcbiAgICAgICAgICBmbG9hdDogcmlnaHQ7XG4gICAgICAgICAgZm9udC1zaXplOiAyNHJweDtcbiAgICAgICAgICBsaW5lLWhlaWdodDogMTA2cnB4O1xuICAgICAgICAgIG1hcmdpbi1yaWdodDogMzBycHg7XG4gICAgICAgICAgY29sb3I6ICM5OTk7IH1cbiAgICAgICAgICBwYWdlIC5hY3Rpdml0eUpvaW4gLmFjdGl2am9pbi1hY3RudW0gLmFjdGl2am9pbi1hY3RudW0tYm94IC5hY3RpdmpvaW4tYWN0bnVtLWl0ZW0gLmFjdGl2am9pbi1pdGVtLXJpZ2h0IC5saW1pdG51bSB7XG4gICAgICAgICAgICBtYXJnaW46IDAgOHJweDtcbiAgICAgICAgICAgIGZvbnQtd2VpZ2h0OiBib2xkO1xuICAgICAgICAgICAgY29sb3I6ICM0NDQ7IH1cbiAgICAgICAgcGFnZSAuYWN0aXZpdHlKb2luIC5hY3RpdmpvaW4tYWN0bnVtIC5hY3RpdmpvaW4tYWN0bnVtLWJveCAuYWN0aXZqb2luLWFjdG51bS1pdGVtIC5zdWNjZXNzIHtcbiAgICAgICAgICBjb2xvcjogI2Y1YTYyMzsgfVxuICAgICAgICBwYWdlIC5hY3Rpdml0eUpvaW4gLmFjdGl2am9pbi1hY3RudW0gLmFjdGl2am9pbi1hY3RudW0tYm94IC5hY3RpdmpvaW4tYWN0bnVtLWl0ZW0gLmFjdGl2am9pbi1pdGVtLXJpZ2h0LXBsdXMge1xuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgICAgICAgZmxvYXQ6IHJpZ2h0OyB9XG4gICAgICAgICAgcGFnZSAuYWN0aXZpdHlKb2luIC5hY3RpdmpvaW4tYWN0bnVtIC5hY3RpdmpvaW4tYWN0bnVtLWJveCAuYWN0aXZqb2luLWFjdG51bS1pdGVtIC5hY3RpdmpvaW4taXRlbS1yaWdodC1wbHVzIC5jb3V0U2hvdyB7XG4gICAgICAgICAgICBkaXNwbGF5OiBibG9jazsgfVxuICAgICAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLWFjdG51bSAuYWN0aXZqb2luLWFjdG51bS1ib3ggLmFjdGl2am9pbi1hY3RudW0taXRlbSAuYWN0aXZqb2luLWl0ZW0tcmlnaHQtcGx1cyAuY291dEhpZGUge1xuICAgICAgICAgICAgZGlzcGxheTogbm9uZTsgfVxuICAgICAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLWFjdG51bSAuYWN0aXZqb2luLWFjdG51bS1ib3ggLmFjdGl2am9pbi1hY3RudW0taXRlbSAuYWN0aXZqb2luLWl0ZW0tcmlnaHQtcGx1cyAubnVtIHtcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgICAgICAgICBmb250LXdlaWdodDogYm9sZDsgfVxuICAgICAgICAgICAgcGFnZSAuYWN0aXZpdHlKb2luIC5hY3RpdmpvaW4tYWN0bnVtIC5hY3RpdmpvaW4tYWN0bnVtLWJveCAuYWN0aXZqb2luLWFjdG51bS1pdGVtIC5hY3RpdmpvaW4taXRlbS1yaWdodC1wbHVzIC5udW0uZGFyayB7XG4gICAgICAgICAgICAgIGNvbG9yOiAjNDQ0NDQ0OyB9XG4gICAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLWFjdG51bSAuYWN0aXZqb2luLWFjdG51bS1ib3ggLmFjdGl2am9pbi1hY3RudW0taXRlbS5hY3RpdmUge1xuICAgICAgICAgIGJhY2tncm91bmQ6ICNmNWE2MjM7IH1cbiAgICAgICAgICBwYWdlIC5hY3Rpdml0eUpvaW4gLmFjdGl2am9pbi1hY3RudW0gLmFjdGl2am9pbi1hY3RudW0tYm94IC5hY3RpdmpvaW4tYWN0bnVtLWl0ZW0uYWN0aXZlIC5hY3RpdmpvaW4taXRlbS1sZWZ0IHtcbiAgICAgICAgICAgIGNvbG9yOiAjZmZmOyB9XG4gICAgICAgICAgICBwYWdlIC5hY3Rpdml0eUpvaW4gLmFjdGl2am9pbi1hY3RudW0gLmFjdGl2am9pbi1hY3RudW0tYm94IC5hY3RpdmpvaW4tYWN0bnVtLWl0ZW0uYWN0aXZlIC5hY3RpdmpvaW4taXRlbS1sZWZ0IC5iZWdpbnRpbWUge1xuICAgICAgICAgICAgICBjb2xvcjogI2ZmZjsgfVxuICAgICAgICAgICAgcGFnZSAuYWN0aXZpdHlKb2luIC5hY3RpdmpvaW4tYWN0bnVtIC5hY3RpdmpvaW4tYWN0bnVtLWJveCAuYWN0aXZqb2luLWFjdG51bS1pdGVtLmFjdGl2ZSAuYWN0aXZqb2luLWl0ZW0tbGVmdCAuZW5kdGltZSB7XG4gICAgICAgICAgICAgIGNvbG9yOiAjZmZmOyB9XG4gICAgICAgICAgcGFnZSAuYWN0aXZpdHlKb2luIC5hY3RpdmpvaW4tYWN0bnVtIC5hY3RpdmpvaW4tYWN0bnVtLWJveCAuYWN0aXZqb2luLWFjdG51bS1pdGVtLmFjdGl2ZSAuYWN0aXZqb2luLWl0ZW0tcmlnaHQge1xuICAgICAgICAgICAgY29sb3I6ICNmZmY7IH1cbiAgICAgICAgICAgIHBhZ2UgLmFjdGl2aXR5Sm9pbiAuYWN0aXZqb2luLWFjdG51bSAuYWN0aXZqb2luLWFjdG51bS1ib3ggLmFjdGl2am9pbi1hY3RudW0taXRlbS5hY3RpdmUgLmFjdGl2am9pbi1pdGVtLXJpZ2h0IC5saW1pdG51bSB7XG4gICAgICAgICAgICAgIGNvbG9yOiAjZmZmOyB9XG4gIHBhZ2UgLmZsbS1mb290ZXIge1xuICAgIHBvc2l0aW9uOiBmaXhlZDtcbiAgICB3aWR0aDogMTAwJTtcbiAgICBiYWNrZ3JvdW5kOiAjZmZmO1xuICAgIGJvdHRvbTogMDtcbiAgICBsZWZ0OiAwO1xuICAgIHBhZGRpbmc6IDAgMzJycHg7XG4gICAgcGFkZGluZy1ib3R0b206IGNhbGMoMThycHggKyB2YXIoLS1zYWZlLWJvdHRvbSkpO1xuICAgIGJvcmRlci10b3A6IDFycHggc29saWQgI2U0ZTRlNDsgfVxuICBwYWdlIC5mbG0tZm9vdGVyIC5mbG0tZm9vdGVyLXNpZ251cCB7XG4gICAgd2lkdGg6IDEwMCU7XG4gICAgaGVpZ2h0OiAxMDAlOyB9XG4gIHBhZ2UgLmZsbS1mb290ZXIgLmZsbS1mb290ZXItcG9pbnRzIHtcbiAgICBmbG9hdDogcmlnaHQ7XG4gICAgaGVpZ2h0OiA4OHJweDtcbiAgICBsaW5lLWhlaWdodDogODhycHg7XG4gICAgbWFyZ2luLXRvcDogMThycHg7XG4gICAgbWFyZ2luLXJpZ2h0OiAyMHJweDtcbiAgICBjb2xvcjogIzk5OTsgfVxuICBwYWdlIC5mbG0tZm9vdGVyIC5mbG0tZm9vdGVyLXBvaW50cyAuZmxtLWZvb3Rlci1wb2ludHMtbnVtIHtcbiAgICBjb2xvcjogI2Y1YTYyMztcbiAgICBmb250LXNpemU6IDQwcnB4O1xuICAgIHZlcnRpY2FsLWFsaWduOiBjZW50ZXI7IH1cbiAgcGFnZSAuZmxtLWZvb3RlciAuYWNjdC1idG4ge1xuICAgIGZsb2F0OiByaWdodDtcbiAgICB3aWR0aDogMjQwcnB4O1xuICAgIGhlaWdodDogODhycHg7XG4gICAgbGluZS1oZWlnaHQ6IDg4cnB4O1xuICAgIG1hcmdpbi10b3A6IDE4cnB4O1xuICAgIGJvcmRlci1yYWRpdXM6IDQ0cnB4O1xuICAgIGNvbG9yOiAjZmZmO1xuICAgIGJhY2tncm91bmQ6IGxpbmVhci1ncmFkaWVudCg5MGRlZywgI2Y1YTYyMyAwJSwgI2ZmNzIyYiAxMDAlKTsgfVxuICBwYWdlIC5mbG0tZm9vdGVyIC5saXN0IHtcbiAgICB3aWR0aDogMTAwJTtcbiAgICBiYWNrZ3JvdW5kOiAjRkZGRkZGOyB9XG4gICAgcGFnZSAuZmxtLWZvb3RlciAubGlzdCAudHh0IHtcbiAgICAgIGZvbnQtc2l6ZTogMjRycHg7XG4gICAgICBjb2xvcjogIzk5OTk5OTsgfVxuICAgICAgcGFnZSAuZmxtLWZvb3RlciAubGlzdCAudHh0LnllbGxvdyB7XG4gICAgICAgIHdpZHRoOiAxMDAlO1xuICAgICAgICBiYWNrZ3JvdW5kOiAjRkZGN0Q2O1xuICAgICAgICBwYWRkaW5nOiAyMHJweDtcbiAgICAgICAgY29sb3I6ICNDODkyNEI7XG4gICAgICAgIHRleHQtYWxpZ246IGNlbnRlcjsgfVxuICAgICAgICBwYWdlIC5mbG0tZm9vdGVyIC5saXN0IC50eHQueWVsbG93Lm9wZW46OmFmdGVyIHtcbiAgICAgICAgICB0cmFuc2Zvcm06IHJvdGF0ZSgtNDVkZWcpO1xuICAgICAgICAgIG1hcmdpbi1ib3R0b206IDA7IH1cbiAgICAgICAgcGFnZSAuZmxtLWZvb3RlciAubGlzdCAudHh0LnllbGxvdzo6YWZ0ZXIge1xuICAgICAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcbiAgICAgICAgICBjb250ZW50OiAnJztcbiAgICAgICAgICB3aWR0aDogMTJycHg7XG4gICAgICAgICAgaGVpZ2h0OiAxMnJweDtcbiAgICAgICAgICBib3JkZXI6ICNDODkyNEIgc29saWQ7XG4gICAgICAgICAgYm9yZGVyLXdpZHRoOiAxcnB4IDFycHggMCAwO1xuICAgICAgICAgIHRyYW5zZm9ybTogcm90YXRlKDEzNWRlZyk7XG4gICAgICAgICAgbWFyZ2luLWxlZnQ6IDEwcnB4O1xuICAgICAgICAgIG1hcmdpbi1ib3R0b206IDVycHg7IH1cbiAgICBwYWdlIC5mbG0tZm9vdGVyIC5saXN0IC5pdGVtIHtcbiAgICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgICBqdXN0aWZ5LWNvbnRlbnQ6IHNwYWNlLWJldHdlZW47XG4gICAgICBwYWRkaW5nOiAyNnJweCAzMnJweCAwOyB9XG4gIHBhZ2UgLmxpc3QtbWFzayB7XG4gICAgcG9zaXRpb246IGZpeGVkO1xuICAgIHRvcDogMDtcbiAgICBsZWZ0OiAwO1xuICAgIHotaW5kZXg6IDk5O1xuICAgIHdpZHRoOiAxMDAlO1xuICAgIGhlaWdodDogMTAwJTtcbiAgICBiYWNrZ3JvdW5kOiByZ2JhKDAsIDAsIDAsIDAuMSk7IH1cblxuLmNhbGVuZGFyLXdyYXAge1xuICB3aWR0aDogMTAwJTtcbiAgaGVpZ2h0OiAxMDB2aDtcbiAgcG9zaXRpb246IGZpeGVkO1xuICBib3R0b206IDA7XG4gIGxlZnQ6IDA7XG4gIGJhY2tncm91bmQ6IHJnYmEoMCwgMCwgMCwgMC41KTsgfVxuXG4uY2FsZW5kYXIge1xuICBwb3NpdGlvbjogZml4ZWQ7XG4gIGJvdHRvbTogMDtcbiAgbGVmdDogMDtcbiAgcGFkZGluZy1ib3R0b206IGNhbGModmFyKC0tc2FmZS1ib3R0b20pICsgMTgwcnB4KSAhaW1wb3J0YW50O1xuICBiYWNrZ3JvdW5kOiAjZmZmOyB9XG5cbi5zd2l0Y2hWaWV3IHtcbiAgd2lkdGg6IDMwMHJweDtcbiAgbWFyZ2luLXRvcDogNTBycHg7IH1cbiIsbnVsbF19 */
</style>

<template>
  <div class="mb-datatimebox" :key="datatimekey">
    <span class="mb-head-filter" @click="timeClick" slot="reference"><i class="iconfont iconfunnel"></i></span>
    <el-dialog
      class="thmemBottomMenu mb-thmemBottomMenu mb-datatime"
      custom-class="mb-datatime-dialog"
      :append-to-body="true"
      :show-close="false"
      :visible.sync="datatimevisible"
    >
      <div class="mb-datatime-box">
        <div class="dateitem">
          <label>时间维度</label><span id="allslot" class="label-r" @click="checkSlot">{{ allslotname }}<i class="el-icon-arrow-right"></i></span>
        </div>
        <div class="dateitem">
          <label>时间类型</label><span id="dateType" class="label-r" @click="checkDateType">{{ dateTypeval }}<i class="el-icon-arrow-right"></i></span>
        </div>
        <div class="fixedList" v-if="!['CustomFestival', 'StatutoryFestival'].includes(currenttime.mode)">
          <ul class="dis_flex">
            <li
              v-for="item in fixedListData"
              v-if="currenttime.mode == 'Absolute' ? item.value != '12' : item.value != '11'"
              @click="checkDataList(item)"
              :class="{ current: currentidx == item.value }"
              :key="item.value"
            >
              <div class="passTime" v-if="item.value == 9">
                {{ item.label }}
                <el-input size="mini" v-model="passVal" @input="passValChange"></el-input>
                <el-select v-model="timeunit" size="mini" placeholder="请选择" @change="passUnitChange" popper-class="thmemBottomMenu mb-thmemBottomMenu">
                  <el-option v-for="time in timeunits" :key="time.value" :label="time.label" :value="time.value"> </el-option>
                </el-select>
              </div>
              <div class="date-editor dis_flex_center" v-else-if="item.value == 11">
                <!-- <label>自定义</label> -->
                <el-button id="date0" size="mini" @click="initdatepicker(0)" :key="pickerkey + 1">{{ customtime[0] }}</el-button>
                <span>~</span>
                <el-button id="date1" size="mini" @click="initdatepicker(1)" :key="pickerkey + 2">{{ customtime[1] }}</el-button>
              </div>
              <div class="relativePass" v-else-if="item.value == 12">
                <label v-if="currentidx != 12">{{ item.label }}</label>
                <div class="passcustom" v-if="currentidx == '12'">
                  <div class="passcustom-item" v-for="(pass, passidx) in customRelative" :key="passidx">
                    <el-select
                      v-model="passCustom"
                      size="mini"
                      popper-class="thmemBottomMenu mb-thmemBottomMenu mbselect"
                      placeholder="请选择"
                      @change="passCustomChange"
                    >
                      <el-option v-for="m in pass.passcustomopts" :key="m.value" :label="m.label" :value="m.value"> </el-option>
                    </el-select>
                    <el-select
                      v-model="pass.monthVal"
                      v-if="passCustom == 'Year'"
                      size="mini"
                      popper-class="thmemBottomMenu mb-thmemBottomMenu mbselect"
                      placeholder="请选择"
                      @change="passMonthChange(passidx)"
                    >
                      <el-option v-for="m in pass.months" :key="m.value" :label="m.label" :value="m.value"> </el-option>
                    </el-select>
                    <el-select
                      v-model="pass.dayVal"
                      size="mini"
                      popper-class="thmemBottomMenu mb-thmemBottomMenu mbselect"
                      placeholder="请选择"
                      @change="passDayChange"
                      :class="{ daoshu: pass.dayVal < 0 }"
                    >
                      <el-option v-for="m in pass.days" :key="m.value" :label="m.label" :value="m.value"> </el-option>
                    </el-select>
                    <span v-if="passidx == 0">至</span>
                  </div>
                </div>
              </div>
              <div v-else>
                {{ item.label }}
              </div>
            </li>
          </ul>
        </div>
        <div class="holiday" v-if="['CustomFestival', 'StatutoryFestival'].includes(currenttime.mode)">
          <el-select
            v-model="holidayYear"
            class="selectModel"
            popper-class="thmemBottomMenu mb-thmemBottomMenu"
            size="mini"
            placeholder="请选择"
            @change="
              items => {
                checkHolidayYear(items, currenttime.mode)
              }
            "
          >
            <el-option v-for="(m, midx) in holidayYears" :key="midx" :label="m.label" :value="m.value"> </el-option>
          </el-select>
          <ul class="dis_flex">
            <li v-for="(item, fidx) in festivals" :key="fidx">
              <span class="disabled" v-if="item.disabled">{{ item.name }}</span>
              <span class="canclick wordellipsis" v-else @click="clickfestival(item)">{{ item.name }}</span>
            </li>
          </ul>
        </div>
        <div class="mb-dialog-footer">
          <el-button size="mini" @click="datatimevisible = false">取消</el-button>
          <el-button type="primary" size="mini" @click="submitTime">确定</el-button>
        </div>
      </div>
    </el-dialog>
  </div>
</template>

<script>
//时间组件 proptimeidx == -1 是批量修改时间 其余是图表时间
import { mapState } from 'vuex'
import datajs from './datatimejs'
import datajson from './datajson'

export default {
  props: ['proptimeidx', 'propitem', 'propitemidx', 'isMobile'],
  data() {
    return {
      datatimekey: 0,
      datatimevisible: false,
      showdata: '',
      dataTypes: [],
      currentidx: '',
      fixedListData: [],
      timeunit: 'Day',
      timeunits: [],
      passVal: 1,
      customtime: [],
      customRelative: [],

      passCustom: 'Year',
      passcustomopts1: [],
      passcustomopts2: [],

      holidayYear: '',
      holidayYears: [],

      timeRange: [],
      currenttime: '',
      emitData: {},

      festivals: [],

      emitRange: '',
      value1: '',

      pickerOption: {},
      allFestivalName: '',

      startdate: '',
      pickerkey: 0,

      allslotname: '按天',
      dateTypeval: '固定时间',
      slotval: '',
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
    }),
  },
  created() {
    //固定数据提出存在js文件
    this.dataTypes = datajson.dataTypes
    this.fixedListData = datajson.fixedListData
    this.timeunits = datajson.timeunits
    this.passcustomopts1 = datajson.passcustomopts1
    this.passcustomopts2 = datajson.passcustomopts2
    this.init()

    this.startdate = this.moment()
      .subtract(14, 'days')
      .format('YYYY-MM-DD')
  },
  methods: {
    // 2.0 时间结构 进来初始化为显示时间结构
    init() {
      let _this = this
      if (this.proptimeidx >= 0) {
        this.timeRange = this.timeRange.length > 0 ? this.timeRange : JSON.parse(JSON.stringify(this.propitem.timeRange))
        this.currenttime = this.timeRange[this.proptimeidx]
        const mode = JSON.parse(JSON.stringify(this.currenttime.mode))
        if (this.propitem) {
          if (mode == 'Relative') {
            this.currenttime.dates = datajs.getshowdata(this, this.timeRange[0])
            this.currentidx = this.getCurrentidx(this.timeRange)
          }
          if (!this.currenttime.dates) {
            this.currenttime = {
              dates: [this.currenttime.start, this.currenttime.end],
              mode: mode,
            }
          }
        }

        let timeform = datajs.gettimeForm(this, this.currenttime)
        let time = this.currenttime.dates[0] + ' ~ ' + this.currenttime.dates[1]
        this.showdata = timeform ? timeform + '(' + time + ')' : time
        this.customtime = this.currenttime.dates
        datajs.getDescription(this)
      } else {
        this.currenttime = {
          dates: [
            this.moment()
              .subtract(14, 'days')
              .format('YYYY-MM-DD'),
            this.moment().format('YYYY-MM-DD'),
          ],
          isCustomDatePeriod: false,
          mode: 'Absolute',
          unit: 'Week',
          value: 1,
        }
        this.timeRange.push(this.currenttime)
        let date =
          this.moment()
            .subtract(14, 'days')
            .format('YYYY-MM-DD') +
          ' ~ ' +
          this.moment().format('YYYY-MM-DD')
        this.showdata = date

        this.emitData = {
          index: this.propitemidx,
          item: this.propitem,
          timeRange: this.timeRange,
        }
      }
      this.customtime = this.currenttime.dates
      this.pickerOption = [
        {
          disabledDate(time) {
            return time.getTime() >= new Date(_this.customtime[1]).getTime()
          },
        },
        {
          disabledDate(time) {
            return time.getTime() < new Date(_this.customtime[0]).getTime() - 24 * 60 * 60 * 1000
          },
        },
      ]
    },
    initdatepicker(idx) {
      const _this = this
      const startdate = idx == 0 ? 2010 : _this.currenttime.dates[0]
      const enddate = idx == 0 ? _this.currenttime.dates[1] : 2030
      const defaultValue = _this.currenttime.dates[idx].split('-')

      _this.$weui.datePicker({
        className: 'custom-classname',
        start: startdate, // 从今天开始 new Date()
        end: enddate,
        defaultValue: defaultValue,
        onChange: function(result) {},
        onConfirm: function(result) {
          _this.currenttime.dates[idx] = result[0].value + '-' + result[1].value + '-' + result[2].value
          _this.pickerkey++
        },
        id: 'date' + idx,
      })
    },
    getCurrentidx(timeRange) {
      let curidx = ''
      let time = timeRange[0].relative
      if (time.unit == 'All') {
        curidx = 10
      } else {
        if (time.defines.length == 1 && time.defines[0].unitValue) {
          let unitValue = time.defines[0].unitValue
          unitValue = unitValue < 0 ? -unitValue : unitValue
          let unit = time.unit + '_' + unitValue
          if (unitValue <= 1) {
            let cur = this.fixedListData.find(x => {
              return x.unit == unit
            })
            curidx = cur.value
          } else {
            curidx = 9
            this.passVal = unitValue
            this.timeunit = time.unit
          }
        }
        if (time.defines.length == 2) {
          curidx = 12
          this.passCustom = time.unit
          time.defines.forEach(x => {
            if (time.unit == 'Year') {
              let valueSplit = x.value.split('-')
              let list = {
                monthVal: parseInt(valueSplit[0]),
                dayVal: parseInt(valueSplit[1]),
              }
              this.customRelative.push(list)
            }
            if (['Month', 'Week'].includes(time.unit)) {
              let list = {
                dayVal: x.value,
              }
              this.customRelative.push(list)
            }
          })
        }
      }

      return curidx
    },
    changeModel(item) {
      this.currenttime.mode = item
      this.timeRange[0].mode = item
      if (['CustomFestival', 'StatutoryFestival'].includes(item)) {
        this.getAllYears()
      }
      if (item == 'Relative') {
        datajs.getCustomRelative(this)
      }
    },
    getAllYears() {
      const yearLength = this.moment()
        .subtract(2012, 'year')
        .format('YY')
      let holidaylist = []
      for (let i = 0; i <= yearLength; i++) {
        const list = {
          value: 2012 + i,
          label: 2012 + i,
        }
        holidaylist.push(list)
      }
      this.holidayYears = holidaylist
      this.holidayYear = this.holidayYears[yearLength].label
      if (this.basicInfo) {
        this.checkHolidayYear(this.holidayYear, this.currenttime.mode)
      }
    },
    checkHolidayYear(item, type) {
      const currentType = type == 'CustomFestival' ? 'Custom' : 'Statutory'
      this.festivals = this.basicInfo.festivals
        .filter(x => {
          return x.year == item && x.type == currentType
        })
        .map(x => {
          x.disabled = this.moment(x.start).isAfter(this.moment())
          return x
        })
    },
    checkDataList(item) {
      datajs.checkDataList(this, item)
    },
    getMonDays(mon) {
      let dayLen = this.moment(mon, 'YYYY-MM').daysInMonth()
      let days = Array.apply(null, Array(dayLen)).map(function(item, i) {
        return {
          value: i + 1,
          label: i + 1 + '日',
        }
      })
      if (this.passCustom == 'Month') {
        let backDays = [
          {
            value: -1,
            label: '倒数第1天',
          },
          {
            value: -2,
            label: '倒数第2天',
          },
          {
            value: -3,
            label: '倒数第3天',
          },
        ]
        days = days.concat(backDays)
      }
      return days
    },
    passValChange(val) {
      datajs.getPassData(this)
    },
    passUnitChange(unit) {
      this.currentidx = 9
      datajs.getPassData(this)
    },
    customtimechange() {
      this.currenttime.dates[0] = this.customtime[0]
      this.currenttime.dates[1] = this.customtime[1]
    },

    passCustomChange(item) {
      this.passCustom = item
      datajs.getCustomRelative(this, 'change')
      this.emitData = {
        index: this.propitemidx,
        item: this.propitem,
        timeRange: datajs.getPassCustomTime(this),
      }
    },
    passMonthChange(idx) {
      //切换月份 更新每月天数
      const monthval = this.customRelative[idx].monthVal
      let mon = ''
      if (idx == 0) {
        mon =
          this.moment()
            .subtract(1, 'year')
            .format('YYYY') +
          '-' +
          monthval
      } else {
        mon = this.moment().format('YYYY') + '-' + monthval
      }
      const dayslist = this.getMonDays(mon)
      this.$set(this.customRelative[idx], 'days', dayslist)
      this.emitData = {
        index: this.propitemidx,
        item: this.propitem,
        timeRange: datajs.getPassCustomTime(this),
      }
    },
    passDayChange() {
      this.emitData = {
        index: this.propitemidx,
        item: this.propitem,
        timeRange: datajs.getPassCustomTime(this),
      }
    },
    clickfestival(item) {
      let date = []
      date[0] = item.start
      date[1] = item.end
      this.currenttime.dates = date
      this.showdata = this.currenttime.dates[0] + ' ~ ' + this.currenttime.dates[1]
      //如果是 节假日
      if (['CustomFestival', 'StatutoryFestival'].includes(this.currenttime.mode)) {
        this.timeRange[0].mode = this.currenttime.mode
      }
      this.emitData = {
        index: this.propitemidx,
        item: this.propitem,
        timeRange: this.timeRange,
      }
      let v2timeRange = [
        {
          start: this.currenttime.dates[0],
          end: this.currenttime.dates[1],
          mode: this.currenttime.mode,
        },
      ]

      let twoDate = {
        index: this.emitData.index,
        item: this.emitData.item,
        v2time: v2timeRange,
      }

      const mbDate = {
        time: twoDate,
        slotval: this.slotval ? this.slotval : '',
      }
      this.$emit('gettimeRange', mbDate)
      this.$emit('getAlltime', twoDate)
      this.datatimevisible = false
      if (this.proptimeidx >= 0) {
        datajs.getDescription(this)
      }
      this.datatimekey++
    },

    timeClick() {
      this.datatimevisible = true
      this.changeModel(this.currenttime.mode)
    },
    submitTime() {
      let timeform = datajs.gettimeForm(this, this.emitData.timeRange[0])
      let time = this.currenttime.dates[0] + ' ~ ' + this.currenttime.dates[1]
      this.showdata = timeform ? timeform + '(' + time + ')' : time
      if (this.currenttime.mode == 'Relative' && this.currentidx == '12') {
        let showdata = datajs.getshowdata(this, this.emitData.timeRange[0])
        let time2 = showdata[0] + ' ~ ' + showdata[1]
        this.showdata = timeform ? timeform + '(' + time2 + ')' : time2
        this.currenttime.isCustomDatePeriod = true
      }

      //导出的时间包含V1 和 V2 两种格式
      let v2timeRange = this.emitData.timeRange
      if (this.currenttime.mode == 'Absolute') {
        v2timeRange = [
          {
            start: this.currenttime.dates[0],
            end: this.currenttime.dates[1],
            mode: this.currenttime.mode,
          },
        ]
      }
      if (this.currenttime.mode == 'Relative') {
        let relative = this.emitData.timeRange[0].relative
        v2timeRange = datajs.getPassCustomTime(this, relative, 'submit')
      }
      let twoDate = {
        index: this.emitData.index,
        item: this.emitData.item,
        v2time: v2timeRange,
      }

      const mbDate = {
        time: twoDate,
        slotval: this.slotval ? this.slotval : '',
      }
      this.$emit('gettimeRange', mbDate)
      this.$emit('getAlltime', twoDate)
      this.datatimevisible = false
      this.datatimekey++
    },

    checkSlot() {
      const _this = this
      _this.$weui.picker(
        [
          {
            label: '按小时',
            value: 'hour',
          },
          {
            label: '按天',
            value: 'day',
          },
          {
            label: '按周',
            value: 'week',
          },
          {
            label: '按月',
            value: 'month',
          },
          { value: 'quarter', label: '按季度' },
        ],
        {
          className: 'custom-classname',
          container: 'body',
          defaultValue: ['day'],
          onChange: function(result) {},
          onConfirm: function(result) {
            _this.allslotname = result[0].label
            _this.slotval = result[0].value
          },
          id: 'allslot',
        }
      )
    },
    checkDateType() {
      const _this = this
      _this.$weui.picker(_this.dataTypes, {
        className: 'custom-classname',
        container: 'body',
        defaultValue: ['Absolute'],
        onChange: function(result) {},
        onConfirm: function(result) {
          _this.dateTypeval = result[0].label
          _this.changeModel(result[0].value)
        },
        id: 'dateType',
      })
    },
  },
  mounted() {},
}
</script>
<style lang="scss">
.mb-datatimebox {
  float: right;
  .mb-head-filter {
    margin-left: 10px;
    @include theme_color2($theme-light);
    span {
      display: flex;
      align-items: center;
    }
  }
}
</style>

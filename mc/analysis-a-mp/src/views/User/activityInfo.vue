<template>
  <div class="activity-info" v-loading="keepLoading" :element-loading-spinner="'cardloading loading'" element-loading-background="rgba(0, 0, 0, 0)">
    <h3 class="title">
      用户行为轨迹
    </h3>
    <div class="filter">
      <el-date-picker
        size="small"
        type="daterange"
        align="left"
        format="yyyy-MM-dd"
        value-format="yyyy-MM-dd"
        end-placeholder="结束日期"
        start-placeholder="开始日期"
        :clearable="true"
        :picker-options="options"
        v-model="timeRange"
        @change="onTimeRangeChanged"
      ></el-date-picker>
      <el-select size="small" placeholder="请选择" v-model="eventID" @change="buildChart">
        <el-option v-for="item in events" :key="item.id" :label="item.name" :value="item.id"></el-option>
      </el-select>
    </div>
    <h3 class="title mar">
      <i class="el-icon-s-data"></i>
      用户活跃(全部事件)趋势图
    </h3>
    <div class="chart" :ref="'chart'" v-show="!showEmpty"></div>
    <div class="empty" v-show="showEmpty">
      <img src="@/assets/images/empty.png" />
      <span>这里空空如也～</span>
    </div>

    <h3 class="title mar title-timeline" v-if="timelines.length > 0">
      <i class="el-icon-time"></i>
      行为轨迹（时间轴）
      <span class="toggler" @click="toggleTimelie">
        {{ isAllActived ? '折叠全部' : '展开全部' }}
        <i class="icon-arrow" :class="isAllActived ? 'el-icon-arrow-up' : 'el-icon-arrow-right'"></i>
      </span>
    </h3>
    <div class="timeline" v-if="timelines.length > 0">
      <el-timeline>
        <el-timeline-item v-for="(item, index) in timelines" :key="index" :timestamp="item.time" color="#5F99FF" placement="top">
          <div class="content" v-loading="item.keepLoading" :element-loading-spinner="'cardloading loading'" element-loading-background="rgba(0, 0, 0, 0)">
            <el-collapse v-model="actives">
              <el-collapse-item :title="item.name" :name="index">
                <div class="collapse-content">
                  <div class="property" v-for="property in item.properties" :key="property.code">
                    <span>{{ property.name }}</span>
                    <span
                      v-if="property.value && String(property.value).length > 60"
                      class="value"
                      :class="{ 'mosaic-set': mosaicFields.includes(property.code) }"
                      :title="formatDisplay(property)"
                      >{{ formatDisplay(property) }}</span
                    >
                    <span
                      v-if="!property.value || String(property.value).length <= 60"
                      class="value"
                      :class="{ 'mosaic-set': mosaicFields.includes(property.code) }"
                      >{{ formatDisplay(property) }}</span
                    >
                  </div>
                </div>

                <span class="toggler" @click="viewExtends(item)" v-if="!item.hasViewedExtends">
                  查看更多
                  <i class="icon-arrow el-icon-arrow-right"></i>
                </span>
              </el-collapse-item>
            </el-collapse>
          </div>
        </el-timeline-item>
      </el-timeline>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import jsondata from '@/jsondatas/staticdata.js'
import { getBehaviorSummary, getBehaviorDetail, getBehaviorDetailExtend } from '@/api/bi'

export default {
  data() {
    return {
      showEmpty: false,
      keepLoading: false,

      eventID: 0,
      events: [{ id: 0, name: '全部事件' }],
      options: {
        shortcuts: [
          {
            text: '最近一周',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7)
              picker.$emit('pick', [start, end])
            },
          },
          {
            text: '最近一个月',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30)
              picker.$emit('pick', [start, end])
            },
          },
          {
            text: '最近三个月',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 90)
              picker.$emit('pick', [start, end])
            },
          },
        ],
      },
      timeRange: [
        this.moment()
          .add(-30, 'days')
          .format('YYYY-MM-DD'),
        this.moment().format('YYYY-MM-DD'),
      ],
      actives: [],
      timelines: [],
      statistics: [],
      isAllActived: false,

      needMosaic: false,
      mosaicFields: [],
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
    }),
  },
  methods: {
    formatDisplay(property) {
      return this.$commonJs.formatDisplay(property.value, property.displayType)
    },
    async onTimeRangeChanged() {
      let userID = this.$route.query.userID
      if (!userID) return
      if (!this.timeRange || this.timeRange.length != 2) return

      this.keepLoading = true
      let summary = await getBehaviorSummary({
        userID: userID,
        start: this.timeRange[0],
        end: this.timeRange[1],
      })
      this.statistics = summary.data.statistics
      this.eventID = 0
      this.events = summary.data.events
      this.events.splice(0, 0, { id: 0, name: '全部事件' })
      this.buildChart()
      this.keepLoading = false
    },
    async loadDetail(day) {
      this.actives = []
      this.keepLoading = true
      this.isAllActived = false
      let userID = this.$route.query.userID
      let ets = this.statistics.filter(x => x.day == day).map(x => x.eventID)
      let details = await getBehaviorDetail({
        entityID: userID,
        day: day,
        eventIDs: ets,
      })
      let filtered = details.data.filter(x => [0, x.find(p => p.code == 'et').value].includes(this.eventID))
      this.timelines = filtered.map(x => {
        let matched = this.events.find(e => e.id == x.find(p => p.code == 'et').value)
        return {
          id: matched && matched.id,
          name: matched && matched.name,
          time: x.find(p => p.code == 'time')?.value || '',
          behaviorID: x.find(p => p.code == 'event_id')?.value || '',
          baseEventID: x.find(p => p.code == 'b_et')?.value || '',
          properties: x.filter(p => !['event_id', 'et', 'time', 'b_et'].includes(p.code)),
          keepLoading: false,
        }
      })
      this.keepLoading = false
    },
    buildChart() {
      if (this.chart) this.chart.off('click')
      const mainColor = this.basicInfo.project.mainColor
      const allColor = jsondata.allColor
      const curColor = allColor['color' + mainColor][0][0]

      let that = this
      this.actives = []
      this.timelines = []
      let statistics = this.statistics.filter(x => [0, x.eventID].includes(this.eventID))
      let days = statistics.map(x => x.day).filter((value, index, self) => self.indexOf(value) === index)
      let counts = days.map(d =>
        statistics
          .filter(s => s.day == d)
          .map(c => c.count)
          .reduce((x, y) => x + y)
      )

      let chart = this.$echarts.init(this.$refs['chart'])
      let option = {
        title: { text: '' },
        grid: { top: 10, bottom: 20, left: 60, right: 30 },
        tooltip: {},
        legend: {},
        xAxis: {
          data: days,
          axisLine: { lineStyle: { color: '#929daa' } },
          axisTick: { show: false },
          splitLine: { lineStyle: { color: '#eee' } },
        },
        yAxis: {
          axisLine: { lineStyle: { color: '#929daa' } },
          axisTick: { show: false },
          splitLine: { lineStyle: { color: '#eee' } },
        },
        series: [
          {
            type: 'bar',
            data: counts,
            barMaxWidth: '20px',
            itemStyle: {
              normal: { color: curColor },
              emphasis: { color: curColor },
            },
          },
        ],
      }

      chart.on('click', function(param) {
        let option = this.getOption()
        // option.series[0].itemStyle.color = function(p) {
        //   return p.dataIndex == param.dataIndex ? curColor : curColor
        // }
        option.series[0].data = option.series[0].data.map((x, i) => {
          if (i === param.dataIndex) {
            if (typeof x === 'number') {
              x = {
                value: x,
                itemStyle: {
                  opacity: 1,
                },
              }
            } else {
              x.itemStyle = {
                opacity: 1,
              }
            }
          } else {
            if (typeof x === 'number') {
              x = {
                value: x,
                itemStyle: {
                  opacity: 0.5,
                },
              }
            } else {
              x.itemStyle = {
                opacity: 0.5,
              }
            }
          }

          return x
        })
        // [0].itemStyle.color = function(p) {
        //   return p.dataIndex == param.dataIndex ? curColor : curColor
        // }
        chart.setOption(option)
        that.loadDetail(param.name)
      })

      chart.setOption(option)
      this.chart = chart
      this.showEmpty = this.statistics.length == 0

      window.addEventListener('resize', function() {
        // 变化后需要做的事
        chart.resize()
      })
    },
    toggleTimelie() {
      if (this.isAllActived) {
        this.actives = []
        this.isAllActived = false
        return
      }

      this.actives = this.timelines.map((x, i) => i)
      this.isAllActived = true
    },
    async viewExtends(timeline) {
      timeline.keepLoading = true
      let userID = this.$route.query.userID
      let extendBehavior = await getBehaviorDetailExtend({
        time: timeline.time,
        eventID: timeline.id,
        behaviorID: timeline.behaviorID,
        baseEventID: timeline.baseEventID,
        entityID: userID,
      })
      let extendProperties = extendBehavior.data.filter(p => !['_mall_name'].includes(p.code))

      timeline.properties = timeline.properties.concat(extendProperties)
      timeline.keepLoading = false
      timeline.hasViewedExtends = true
    },
  },
  created() {},
  async mounted() {
    this.needMosaic = this.basicInfo.project.needMosaic
    this.mosaicFields = this.basicInfo.project.mosaicFields || []
    await this.onTimeRangeChanged()
  },
}
</script>

<style lang="scss" scoped>
.activity-info {
  padding: 0px 20px;
  .filter {
    .el-range-editor {
      width: 250px;
      margin-right: 10px;
    }
    padding-top: 16px;
  }

  .title {
    color: #244159;
    font-size: 16px;
    &.mar {
      margin-top: 16px;
      border-bottom: 1px solid #e8ecf6;
      padding-bottom: 14px;
    }
    .toggler {
      float: right;
      font-size: 14px;
      font-weight: 400;
      @include high_color1($highcolor-cheng);
      cursor: pointer;
      margin-right: 10px;
    }
  }
  .title-timeline {
    padding-top: 0;
  }
  .chart {
    margin-top: 36px;
    padding-bottom: 10px;
  }
  .empty {
    display: flex;
    align-items: center;
    flex-direction: column;
    padding-bottom: 20px;
    margin-top: 36px;
    img {
      width: 180px;
    }
    span {
      color: #7b829e;
      font-size: 16px;
      text-align: center;
    }
  }

  .chart {
    width: 100%;
    height: 250px;
  }

  .timeline {
    padding-top: 30px;
    padding-left: 150px;

    ::v-deep .el-timeline {
      .el-timeline-item__timestamp.is-top {
        margin-left: -170px;
        margin-bottom: -28px;
      }
    }
    .content {
      border: 1px solid #e8ecf6;
      margin-right: 30px;
      border-radius: 5px;

      .el-collapse {
        border: none;

        .collapse-title {
          color: #929daa;
          margin-left: 10px;
        }
        .collapse-content {
          padding: 0 10px;
          display: flex;
          flex-wrap: wrap;

          .property {
            width: 50%;
            display: flex;
            padding: 0 20px;
            font-size: 14px;
            line-height: 28px;
            justify-content: space-between;
            &:nth-child(even) {
              border-left: 1px solid #e8ecf6;
            }
            span {
              color: #7b829e;
              white-space: nowrap;
            }
            span.value {
              color: #244159;
              overflow: hidden;
              margin-left: 20px;
              text-overflow: ellipsis;
            }
          }
        }
        .toggler {
          float: right;
          font-size: 14px;
          font-weight: 400;
          @include high_color1($highcolor-cheng);
          cursor: pointer;
          margin-right: 10px;
          margin-bottom: 10px;
        }
      }
    }
  }
}
</style>

<style lang="scss">
.timeline {
  .el-collapse-item__header {
    border: none;
    height: 40px;
    background: none;
    line-height: 40px;
    padding-left: 10px;
  }
  .el-collapse-item__wrap {
    border: none;
    background: none;
    border-top: 1px solid #e8ecf6;
    padding-top: 10px;
  }
}
</style>

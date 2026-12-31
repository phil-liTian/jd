<template>
  <div class="arealist">
    <el-radio-group v-model="measure.preset" @change="spechange">
      <el-radio v-for="(rad, radidx) in measurePreset" :key="radidx" :label="rad.code">
        <span>{{ rad.name }}</span>
        <!-- 自定义区间1 -->
        <span v-if="showdesc && rad.code == 'discrete'" class="preset_desc"
          >按照指标自然区间划分，如“1{{ propmeasure.unit }}、2{{ propmeasure.unit }}、3{{ propmeasure.unit }}…”</span
        >
        <span v-if="showdesc && rad.code == 'accumulate'" class="preset_desc"
          >按照指标自然区间加和递减划分，如“至少1{{ propmeasure.unit }}、至少2{{ propmeasure.unit }}、至少3{{ propmeasure.unit }}…”</span
        >
        <span v-if="showdesc && rad.code == 'number_range'" class="preset_desc">用户自定义区间划分数值</span>
        <span v-if="showdesc && rad.code == 'datediff_range'" class="preset_desc">按照事件最后发生时间距离当前时间天数划分区间</span>
        <div class="timearea" v-if="['number_range', 'datediff_range'].includes(measure.preset) && rad.code === measure.preset">
          <ul>
            <li class="dis_flex" v-for="(rang, areaidx) in measure.ranges" :key="areaidx">
              <label>区间{{ areaidx + 1 }}:</label>
              <div class="area-r" v-if="areaidx == 0">
                (
                <span>{{ rang.start }}</span
                >, <el-input v-model.number="rang.end" type="text" size="mini" @keyup.native="inputchange(areaidx)"></el-input>)
              </div>
              <div class="area-r" v-if="areaidx > 0 && areaidx + 1 < measure.ranges.length">
                [
                <span>{{ measure.ranges[areaidx - 1].end }}</span
                >, <el-input v-model.number="rang.end" type="text" size="mini" @keyup.native="inputchange(areaidx)"></el-input>)
              </div>
              <div class="area-r" v-if="areaidx > 0 && areaidx + 1 == measure.ranges.length">
                [
                <span>{{ measure.ranges[areaidx - 1].end }}</span
                >, <span>{{ rang.end }}</span
                >)
              </div>
              <div class="area-alias">
                <el-input v-model="rang.alias" @input="aliaschange" size="mini"></el-input>
              </div>
              <i v-if="measure.ranges.length > 2 && areaidx + 1 == measure.ranges.length" class="el-icon-close" @click="delarea"></i>
            </li>
          </ul>
          <el-button type="text" @click="addArea"><i class="plusicon">+</i>增加区间</el-button>
        </div>
      </el-radio>
    </el-radio-group>
  </div>
</template>

<!-- 固定区间1 discrete 按照指标自然区间划分，如“1次，2次，3次......  
    固定区间2 accumulate 按照指标自然区间加和递减划分，如“至少1次，至少2次，至少3次...... 
    自定义区间1 number_range 数值自定义区间 
    自定义区间2 datediff_range 按照事件发生时间距离当前时间天数划分 
    默认分组 default_range 固定的ranges，具体参考1.0  -->

<script>
export default {
  props: ['propmeasure'],
  data() {
    return {
      measure: {},
      measurePreset: null,
      showdesc: false,
    }
  },
  created() {
    this.measurePreset = this.propmeasure.measures[0].measurePresets || []
    if (this.measurePreset.every(x => x.code != 'datediff_range')) {
      let matched = this.measurePreset.find(x => x.code == 'number_range')
      if (matched) matched.name = '自定义区间'
    }
    let fixedMeasures = ['fixed_event_id_count', 'fixed_hour_count', 'fixed_time_day_count']
    let measureCode = this.propmeasure.measures[0].code
    this.showdesc = fixedMeasures.includes(measureCode)
    this.init()
  },
  methods: {
    init() {
      const measure = this.propmeasure.measures[0] || []
      const presetarr = this.measurePreset.map(x => {
        return x.code
      })
      let ranges = measure.ranges ? measure.ranges : []

      if (ranges.length > 1 && ['number_range', 'datediff_range'].includes(measure.preset)) {
        ranges[0].start = '-∞'
        ranges[ranges.length - 1].end = '+∞'
      }

      this.measure = {
        preset: measure.preset && presetarr.includes(measure.preset) ? measure.preset : this.measurePreset[0] && this.measurePreset[0].code,
        ranges: ranges,
      }
    },
    spechange(item) {
      //只有自定义 ranges 有值 固定的都为[]
      if (['number_range', 'datediff_range'].includes(item)) {
        let spetimearea = [
          {
            alias: '',
            start: '-∞',
            end: '',
          },
          {
            alias: '',
            start: '',
            end: '+∞',
          },
        ]
        this.measure.ranges = spetimearea
      }
      if (['discrete', 'accumulate'].includes(item)) {
        this.measure.ranges = []
      }
    },
    addArea() {
      let are = {
        alias: '',
        start: '',
        end: '',
      }
      let ranges = this.measure.ranges
      are.start = ranges[ranges.length - 2].end
      ranges.splice(ranges.length - 1, 0, are)
    },
    delarea() {
      let ranges = this.measure.ranges
      ranges.splice(ranges.length - 2, 1)
      ranges[ranges.length - 1].start = ranges[ranges.length - 2].end
    },
    inputchange(idx) {
      this.$forceUpdate()
      let ranges = this.measure.ranges
      if (idx > 0) {
        ranges[idx].start = ranges[idx - 1].end
      }
      ranges[idx + 1].start = ranges[idx].end
      this.initsetalias(idx)
    },

    initsetalias(idx) {
      let ranges = this.measure.ranges
      const preset = this.measure.preset
      const includeunit = '不含'
      if (idx || idx == 0) {
        ranges = ranges.map((r, i) => {
          if (i === idx || i === idx + 1) {
            if (r.start == '-∞' && (r.end || r.end === 0)) {
              r.alias = r.end + `${'以下(' + includeunit + r.end + ')'}`
            } else if (r.end == '+∞' && (r.start || r.start === 0)) {
              r.alias = r.start + `${'以上(含' + r.start + ')'}`
            } else if (r.start != '-∞' && r.end != '+∞') {
              if ((!r.start && r.start !== 0) || (!r.end && r.end !== 0)) {
                r.alias = ''
              } else {
                r.alias = r.start + ' ~ ' + r.end + `${'(' + includeunit + r.end + ')'}`
              }
            } else {
              r.alias = ''
            }
          }
          return r
        })
      }
    },
    aliaschange() {
      this.$forceUpdate()
    },
    exportpreset() {
      let measure = JSON.parse(JSON.stringify(this.measure))
      let unit = this.propmeasure.unit
      if (['number_range', 'datediff_range'].includes(measure.preset)) {
        measure.ranges = measure.ranges.map(r => {
          if (r.start == '-∞' && (r.end || r.end == 0)) {
            r.start = null
            // r.alias = unit ? r.end + unit + '以下' : r.end + '以下'
          } else if (r.end == '+∞' && (r.start || r.start == 0)) {
            r.end = null
            // r.alias = unit ? r.start + unit + '以上' : r.start + '以上'
          } else if (r.start != '-∞' && r.end != '+∞') {
            // r.alias = unit ? r.start + ' ~ ' + r.end + unit : r.start + ' ~ ' + r.end
          }
          return r
        })
      }
      if (measure.preset == 'default_range') {
        measure.ranges = [
          {
            alias: '10以下',
            end: 10,
            start: null,
          },
          {
            alias: '10~30',
            end: 30,
            start: 10,
          },
          {
            alias: '30~50',
            end: 50,
            start: 30,
          },
          {
            alias: '50~100',
            end: 100,
            start: 50,
          },
          {
            alias: '100~200',
            end: 200,
            start: 100,
          },
          {
            alias: '200~500',
            end: 500,
            start: 200,
          },
          {
            alias: '500~1000',
            end: 1000,
            start: 500,
          },
          {
            alias: '1000~5000',
            end: 5000,
            start: 1000,
          },
          {
            alias: '5000~10000',
            end: 10000,
            start: 5000,
          },
          {
            alias: '10000~50000',
            end: 50000,
            start: 10000,
          },
          {
            alias: '50000~100000',
            end: 100000,
            start: 50000,
          },
          {
            alias: '100000以上',
            end: null,
            start: 100000,
          },
        ]
      }
      return measure
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.arealist {
  .el-radio-group {
    .el-radio {
      display: block;
      line-height: 32px;
    }
  }
}
.preset_desc {
  display: block;
  text-indent: 25px;
  line-height: 10px;
  margin-bottom: 9px;
  font-size: 14px;
  color: #adb5bd;
}
</style>

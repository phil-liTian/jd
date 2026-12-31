<template>
  <div class="label-layering">
    <el-radio-group v-model="presetValue" @change="changeRadio">
      <el-radio label="raw_value">按离散数值划分</el-radio>
      <el-radio label="number_range">按数值区间划分</el-radio>
      <el-radio label="top_percent">按百分比划分（数值由大到小）</el-radio>
    </el-radio-group>
    <div class="labelarea" v-if="presetValue == 'number_range'">
      <ul>
        <li class="dis_flex" v-for="(rang, areaidx) in tagDefinition.ranges" :key="areaidx">
          <label>分层{{ areaidx + 1 }}:</label>
          <div class="area-r" v-if="areaidx == 0">
            <template v-if="rang.start === '-∞'">(</template>
            <template v-if="rang.start !== '-∞'">[</template>
            <span>{{ rang.start == '-∞' ? '最小值' : rang.start }}</span
            >, <el-input v-model.number="rang.end" type="number" size="mini" @input="hourchange(areaidx)"></el-input>)
          </div>
          <div class="area-r" v-if="areaidx > 0 && areaidx + 1 < tagDefinition.ranges.length">
            [
            <span>{{ tagDefinition.ranges[areaidx - 1].end }}</span
            >, <el-input v-model.number="rang.end" type="number" size="mini" @input="hourchange(areaidx)"></el-input>)
          </div>
          <div class="area-r" v-if="areaidx > 0 && areaidx + 1 == tagDefinition.ranges.length">
            [
            <span>{{ tagDefinition.ranges[areaidx - 1].end }}</span
            >, <span>{{ rang.end == '+∞' ? '最大值' : rang.end }}</span>
            )
          </div>
          <div class="area-alias">
            <el-input v-model="rang.alias" @input="aliaschange" size="mini"></el-input>
          </div>
          <i v-if="tagDefinition.ranges.length > 2 && areaidx + 1 == tagDefinition.ranges.length" class="el-icon-close" @click="delarea"></i>
        </li>
      </ul>
      <el-button type="text" @click="addArea"><i class="plusicon">+</i>增加区间</el-button>
    </div>

    <div class="labelarea" v-if="presetValue == 'top_percent'">
      <ul>
        <li class="dis_flex" v-for="(rang, areaidx) in tagDefinition.ranges" :key="areaidx">
          <label>分层{{ areaidx + 1 }}:</label>
          <div class="area-r" v-if="areaidx == 0">
            <template v-if="rang.start === 0">(</template>
            <template v-else-if="rang.start !== 100">[</template>
            <span>{{ rang.start }}%</span>,
            <el-input v-model.number="rang.end" type="number" size="mini" :min="0" :max="100" @input="hourchange(areaidx)"></el-input>%)
          </div>
          <div class="area-r" v-if="areaidx > 0 && areaidx + 1 < tagDefinition.ranges.length">
            [
            <span>{{ tagDefinition.ranges[areaidx - 1].end }}%</span>,
            <el-input v-model.number="rang.end" type="number" size="mini" :min="0" :max="100" @input="hourchange(areaidx)"></el-input>%)
          </div>
          <div class="area-r" v-if="areaidx > 0 && areaidx + 1 == tagDefinition.ranges.length">
            [
            <span>{{ tagDefinition.ranges[areaidx - 1].end }}%</span>, <span>{{ rang.end }}%</span>
            )
          </div>
          <div class="area-alias">
            <el-input v-model="rang.alias" @input="aliaschange" size="mini"></el-input>
          </div>
          <i v-if="tagDefinition.ranges.length > 2 && areaidx + 1 == tagDefinition.ranges.length" class="el-icon-close" @click="delarea"></i>
        </li>
      </ul>
      <el-button type="text" @click="addArea"><i class="plusicon">+</i>增加区间</el-button>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'

export default {
  props: ['definition', 'eventGroups'],
  data() {
    return {
      presetValue: 'raw_value',
      tagDefinition: {
        ranges: [],
      },
    }
  },
  components: {},

  computed: {
    ...mapState({
      operator: state => state.operator,
      labelMeta: state => state.labelMeta, //临时代码
    }),
  },
  async created() {
    const groups = this.definition && this.definition.groups
    if (groups && groups.length) {
      const copyGrous = _.cloneDeep(groups)
      this.presetValue = copyGrous[0].preset
      this.initGroups(copyGrous[0].ranges)
    }
  },
  methods: {
    initGroups(ranges) {
      this.tagDefinition.ranges = ranges.map(x => {
        if (this.presetValue == 'number_range') {
          return {
            alias: x.alias,
            start: x.start === null ? '-∞' : x.start,
            end: x.end === null ? '+∞' : x.end,
          }
        }
        if (this.presetValue == 'top_percent') {
          return {
            alias: x.alias,
            start: x.start === null ? 0 : x.start * 100,
            end: x.end === null ? 100 : x.end * 100,
          }
        }
      })
    },
    changeRadio() {
      if (this.presetValue == 'raw_value') {
        this.tagDefinition.ranges = []
      } else if (this.presetValue == 'number_range') {
        this.tagDefinition.ranges = [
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
      } else if (this.presetValue == 'top_percent') {
        this.tagDefinition.ranges = [
          {
            alias: '',
            start: 0,
            end: '',
          },
          {
            alias: '',
            start: '',
            end: 100,
          },
        ]
      }
    },
    addArea() {
      let are = {
        alias: '',
        start: '',
        end: '',
      }
      let ranges = this.tagDefinition.ranges
      are.start = ranges[ranges.length - 2].end
      ranges[ranges.length - 1].start = ''
      ranges.splice(ranges.length - 1, 0, are)
      this.initsetalias(ranges.length - 2)
    },
    hourchange(idx) {
      if (this.presetValue == 'top_percent') {
        this.tagDefinition.ranges[idx].end = Math.min(100, Math.max(0, this.tagDefinition.ranges[idx].end))
      }
      if (idx > 0) {
        this.tagDefinition.ranges[idx].start = this.tagDefinition.ranges[idx - 1].end
      }
      this.tagDefinition.ranges[idx + 1].start = this.tagDefinition.ranges[idx].end
      this.initsetalias(idx)
    },
    delarea() {
      let ranges = this.tagDefinition.ranges
      ranges.splice(ranges.length - 2, 1)
      ranges[ranges.length - 1].start = ranges[ranges.length - 2].end
      this.initsetalias(ranges.length - 2)
    },
    initsetalias(idx) {
      let ranges = this.tagDefinition.ranges
      const preset = this.presetValue
      if (idx || idx == 0) {
        if (preset === 'number_range') {
          ranges = ranges.map((r, i) => {
            if (i === idx || i === idx + 1) {
              if (r.start == '-∞' && (r.end || r.end === 0)) {
                r.alias = r.end + `${'以下(不含' + r.end + ')'}`
              } else if (r.end == '+∞' && (r.start || r.start === 0)) {
                r.alias = r.start + `${'以上(含' + r.start + ')'}`
              } else if (r.start != '-∞' && r.end != '+∞') {
                if ((!r.start && r.start !== 0) || (!r.end && r.end !== 0)) {
                  r.alias = ''
                } else {
                  r.alias = r.start + ' ~ ' + r.end + `${'(不含' + r.end + ')'}`
                }
              } else {
                r.alias = ''
              }
            }
            return r
          })
        } else if (preset === 'top_percent') {
          const unit = '%'
          ranges = ranges.map((r, i) => {
            if (i === idx || i === idx + 1) {
              if (r.start == 0 && (r.end || r.end === 0)) {
                r.alias = r.end + unit + `${'以下(不含' + r.end + unit + ')'}`
              } else if (r.end == 100 && (r.start || r.start === 0)) {
                r.alias = r.start + unit + `${'以上(含' + r.start + unit + ')'}`
              } else if (r.start != 0 && r.end != 100) {
                if ((!r.start && r.start !== 0) || (!r.end && r.end !== 0)) {
                  r.alias = ''
                } else {
                  r.alias = r.start + unit + ' ~ ' + r.end + unit + `${'(不含' + r.end + unit + ')'}`
                }
              } else {
                r.alias = ''
              }
            }
            return r
          })
        }
      }
    },
    aliaschange() {
      this.$forceUpdate()
    },

    getparamgroups() {
      const ranges =
        this.tagDefinition.ranges.map((x, i) => {
          if (this.presetValue == 'top_percent') {
            return {
              alias: x.alias,
              start: i == 0 ? null : x.start * 0.01,
              end: i == this.tagDefinition.ranges.length - 1 ? null : x.end * 0.01,
            }
          } else {
            return {
              alias: x.alias,
              start: i == 0 ? null : x.start,
              end: i == this.tagDefinition.ranges.length - 1 ? null : x.end,
            }
          }
        }) || []
      let param = [
        {
          eventID: null,
          code: 'sales_number',
          mode: '',
          preset: this.presetValue,
          dataType: 'Int',
          category: 'event',
          ranges,
        },
      ]

      return param
    },
  },
}
</script>

<style lang="scss" scoped>
.labelarea {
  line-height: 32px;
  ul {
    li {
      color: #444;
      margin-bottom: 5px;
      label {
        margin-right: 10px;
      }
      .area-r {
        width: 305px;
        .el-input {
          width: 110px;
          margin: 0 10px;
        }
        span {
          display: inline-block;
          width: 120px;
          margin: 0 10px;
          font-family: 'Microsoft YaHei', 'PingFang SC', 'Hiragino Sans GB', 'WenQuanYi Micro Hei';
        }
      }
      .area-alias {
        margin-left: 10px;
        margin-right: 10px;
      }
      .el-icon-close {
        margin-left: 10px;
        @include high_color1($highcolor-cheng);
      }
    }
  }
}
</style>

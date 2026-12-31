<template>
  <div class="spegroup" :key="datekey">
    <el-radio-group v-model="setItem.preset" @change="spechange">
      <el-radio v-for="(rad, radidx) in timepreset[1].modes[0].presets" :key="radidx" :label="rad.code">
        <span>{{ rad.name }}</span>
        <div v-if="setItem.preset === 'number_range' && rad.code === setItem.preset" class="timearea">
          <ul>
            <li class="dis_flex" v-for="(rang, areaidx) in setItem.ranges" :key="areaidx">
              <label>区间{{ areaidx + 1 }}:</label>
              <div class="area-r" v-if="areaidx == 0">
                (
                <span>{{ rang.start }}</span
                >, <el-input v-model.number="rang.end" type="number" size="mini" @input="hourchange(areaidx)"></el-input>)
              </div>
              <div class="area-r" v-if="areaidx > 0 && areaidx + 1 < setItem.ranges.length">
                [
                <span>{{ setItem.ranges[areaidx - 1].end }}</span
                >, <el-input v-model.number="rang.end" type="number" size="mini" @input="hourchange(areaidx)"></el-input>)
              </div>
              <div class="area-r" v-if="areaidx > 0 && areaidx + 1 == setItem.ranges.length">
                [
                <span>{{ setItem.ranges[areaidx - 1].end }}</span
                >, <span>{{ rang.end }}</span
                >)
              </div>
              <div class="area-alias">
                <el-input v-model="rang.alias" @input="aliaschange" size="mini"></el-input>
              </div>
              <i v-if="setItem.ranges.length > 2 && areaidx + 1 == setItem.ranges.length" class="el-icon-close" @click="delarea"></i>
            </li>
          </ul>
          <el-button type="text" @click="addArea"><i class="plusicon">+</i>增加区间</el-button>
        </div>
        <div v-if="setItem.preset === 'agg_number_range' && rad.code === setItem.preset" class="timearea">
          <div class="intervalType">
            <el-radio-group v-model="setItem.intervalRadio" @change="intervalChange" class="dis_flex">
              <el-radio label="up">按*以上</el-radio>
              <el-radio label="down">按*以下</el-radio>
            </el-radio-group>
          </div>
          <ul>
            <li class="dis_flex" v-for="(rang, areaidx) in setItem.ranges" :key="areaidx">
              <label>区间{{ areaidx + 1 }}:</label>

              <div class="area-r" v-if="setItem.intervalRadio == 'up'">
                [
                <el-input v-model.number="rang.start" type="number" size="mini" @input="intervalhourchange(areaidx)"></el-input>
                , <span>{{ rang.end }}</span
                >)
              </div>
              <div class="area-r" v-if="setItem.intervalRadio == 'down'">
                (
                <span>{{ rang.start }}</span
                >, <el-input v-model.number="rang.end" type="number" size="mini" @input="intervalhourchange(areaidx)"></el-input>]
              </div>
              <div class="area-alias">
                <el-input v-model="rang.alias" @input="aliaschange" size="mini"></el-input>
              </div>
              <i v-if="setItem.ranges.length > 1" class="el-icon-close" @click="delIntervalArea(areaidx)"></i>
            </li>
          </ul>
          <el-button type="text" @click="addIntervalArea"><i class="plusicon">+</i>增加区间</el-button>
        </div>
      </el-radio>
    </el-radio-group>

    <div class="dialog-footer" style="text-align: right; margin: 0">
      <el-button size="small" @click="cancel">取消</el-button>
      <el-button type="primary" size="small" @click="savetime">确定</el-button>
    </div>
  </div>
</template>

<script>
export default {
  props: ['item', 'timepreset'],
  data() {
    return {
      datekey: 0,
      setItem: null,
    }
  },
  components: {},
  created() {
    this.setItem = this.item
    this.initsetalias()
  },
  methods: {
    spechange(preset) {
      if (preset == 'number_range') {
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
        this.$set(this.setItem, 'ranges', spetimearea)
      } else if (preset == 'agg_number_range') {
        this.$set(this.setItem, 'intervalRadio', 'up')
        let spetimearea = [
          {
            alias: '',
            start: '',
            end: '+∞',
          },
        ]
        this.setItem.ranges = [...spetimearea]
        // this.$set(this.setItem, 'ranges', spetimearea)
      } else {
        let spetimearea = []
        this.$set(this.setItem, 'ranges', spetimearea)
      }
      this.datekey++
    },
    addArea() {
      let are = {
        alias: '',
        start: '',
        end: '',
      }
      let ranges = this.setItem.ranges
      are.start = ranges[ranges.length - 2].end
      ranges[ranges.length - 1].start = ''
      ranges.splice(ranges.length - 1, 0, are)
      this.initsetalias(ranges.length - 2)
      this.datekey++
    },
    delarea() {
      let ranges = this.setItem.ranges
      ranges.splice(ranges.length - 2, 1)
      ranges[ranges.length - 1].start = ranges[ranges.length - 2].end
      this.initsetalias(ranges.length - 2)
      this.datekey++
    },
    hourchange(idx) {
      this.$forceUpdate()
      if (idx > 0) {
        this.setItem.ranges[idx].start = this.setItem.ranges[idx - 1].end
      }
      this.setItem.ranges[idx + 1].start = this.setItem.ranges[idx].end
      this.initsetalias(idx)
    },

    //累计区间
    intervalChange(type) {
      let spetimearea = []
      if (type === 'up') {
        spetimearea = [
          {
            alias: '',
            start: '',
            end: '+∞',
          },
        ]
      } else {
        spetimearea = [
          {
            alias: '',
            start: '-∞',
            end: '',
          },
        ]
      }
      this.$set(this.setItem, 'ranges', spetimearea)
      // this.setItem.ranges = spetimearea
      this.datekey++
    },
    addIntervalArea() {
      let ranges = this.setItem.ranges
      if (this.setItem.intervalRadio === 'up') {
        const are = {
          alias: '',
          start: '',
          end: '+∞',
        }
        ranges.push(are)
      } else {
        const are = {
          alias: '',
          start: '-∞',
          end: '',
        }
        ranges.push(are)
      }
      this.datekey++
    },
    delIntervalArea(idx) {
      this.setItem.ranges.splice(idx, 1)
      this.datekey++
    },
    intervalhourchange(idx) {
      this.$forceUpdate()
      this.initsetalias(idx)
    },
    aliaschange() {
      this.$forceUpdate()
    },

    initsetalias(idx) {
      let ranges = this.setItem.ranges
      const preset = this.setItem.preset
      const includeunit = preset === 'agg_number_range' ? '含' : '不含'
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
      } else {
        ranges = ranges.map(r => {
          if (r.start == '-∞' && (r.end || r.end === 0)) {
            // r.alias = r.end + '以下'
          } else if (r.end == '+∞' && (r.start || r.start === 0)) {
            // r.alias = r.start + '以上'
          } else if (r.start != '-∞' && r.end != '+∞') {
            // r.alias = r.start + ' ~ ' + r.end
          }
          return r
        })
      }
    },

    cancel() {
      this.setItem.visible = false
      this.$emit('cancelset')
    },
    savetime() {
      let isRangesError = false
      //区间只能传数字类型
      let iserror = false
      let ranges = this.setItem.ranges
      if (this.setItem.preset === 'raw_value') {
        ranges = []
      } else if (ranges) {
        if (this.setItem.preset === 'number_range') {
          ranges.forEach(x => {
            if (
              (!x.alias && x.alias !== 0) ||
              (x.start != '-∞' && typeof x.start != 'number') ||
              (x.end != '+∞' && typeof x.end != 'number') ||
              (x.start != '-∞' && x.end != '+∞' && x.start >= x.end)
            ) {
              iserror = true
              this.$confirm('请输入有效的区间数值！', '提示', {
                confirmButtonText: '确定',
                showCancelButton: false,
                type: 'warning',
              })
              isRangesError = true
            }
          })
        }
        if (this.setItem.preset === 'agg_number_range') {
          //累计区间 判断以上和以下 是否按从小到大顺序
          ranges.forEach((x, i) => {
            if (
              (!x.alias && x.alias !== 0) ||
              (ranges[i + 1] && ((x.start == '-∞' && x.end >= ranges[i + 1].end) || (x.end == '+∞' && x.start >= ranges[i + 1].start)))
            ) {
              iserror = true
              this.$confirm('请输入有效的区间数值！', '提示', {
                confirmButtonText: '确定',
                showCancelButton: false,
                type: 'warning',
              })
              isRangesError = true
            }
          })
        }
      }
      if (!isRangesError) {
        if (!iserror) {
          this.setItem.visible = false
          this.$emit('saveset')
        }
      }
    },
  },
}
</script>

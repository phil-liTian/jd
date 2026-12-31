<template>
  <div :key="datekey">
    <el-select v-model="setItem.mode" placeholder="请选择" size="small" @change="modechange">
      <el-option v-for="m in timepreset[0].modes" :key="m.modeCode" :label="m.modeName" :value="m.modeCode"></el-option>
    </el-select>

    <div class="spegroup" v-if="setItem.mode == 'Normal'">
      <el-radio-group v-model="setItem.preset" @change="spechange">
        <el-radio v-for="(rad, radidx) in timepreset[0].modes[0].presets" :key="radidx" :label="rad.code">
          <span>{{ rad.name }}</span>
          <!-- 按小时区间 -->
          <!-- 自定义 -->
          <div
            class="timearea"
            v-if="
              (rad.code == 'hour_range' && setItem.preset == 'hour_range') ||
                (rad.code == 'datediff_range' && setItem.preset == 'datediff_range') ||
                (rad.code == 'int' && setItem.preset == 'int')
            "
          >
            <ul>
              <li class="dis_flex" v-for="(rang, areaidx) in setItem.ranges" :key="areaidx">
                <label>区间{{ areaidx + 1 }}:</label>
                <div class="area-r" v-if="areaidx == 0">
                  <template v-if="rang.start === '-∞'">(</template>
                  <template v-if="rang.start !== '-∞'">[</template>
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
                  >, <span>{{ rang.end }}</span>
                  )
                  <!-- <template v-if="rang.end === '+∞'">)</template> -->
                  <!-- <template v-if="rang.end !== '+∞'">]</template> -->
                </div>
                <div class="area-alias">
                  <el-input v-model="rang.alias" @input="aliaschange" size="mini"></el-input>
                </div>
                <i v-if="setItem.ranges.length > 2 && areaidx + 1 == setItem.ranges.length" class="el-icon-close" @click="delarea"></i>
              </li>
            </ul>
            <el-button type="text" @click="addArea"><i class="plusicon">+</i>增加区间</el-button>
          </div>
        </el-radio>
      </el-radio-group>
    </div>
    <div class="spegroup" v-if="setItem.mode == 'Aggregation'">
      <el-radio-group v-model="setItem.preset" @change="spechange">
        <el-radio v-for="(rad, radidx) in timepreset[0].modes[1].presets" :key="radidx" :label="rad.code">
          <span>{{ rad.name }}</span>
        </el-radio>
      </el-radio-group>
    </div>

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
  },
  methods: {
    modechange(t) {
      this.datekey++
    },
    spechange(preset) {
      let spetimearea = null
      if (preset == 'hour_range') {
        spetimearea = [
          {
            alias: '0 ~ 1小时(不含1小时)',
            start: 0,
            end: 1,
          },
          {
            alias: '1 ~ 24小时(不含24小时)',
            start: 1,
            end: 24,
          },
        ]
      } else if (preset == 'datediff_range') {
        spetimearea = [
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
      }
      this.$set(this.setItem, 'ranges', spetimearea)
      this.initsetalias()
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
      if (idx > 0) {
        this.setItem.ranges[idx].start = this.setItem.ranges[idx - 1].end
      }
      this.setItem.ranges[idx + 1].start = this.setItem.ranges[idx].end
      this.initsetalias(idx)
    },
    formatterrang() {
      let rang = this.setItem.ranges ? JSON.parse(JSON.stringify(this.setItem.ranges)) : []
      if (this.setItem.preset == 'hour_range') {
        rang.forEach(x => {
          const ali = r.start + ' ~ ' + r.end + '小时(不含' + r.end + '小时)'
          x.alias = ali
        })
      }
      this.setItem.ranges = rang
    },

    initsetalias(idx) {
      let ranges = this.setItem.ranges
      const preset = this.setItem.preset

      if (idx || idx == 0) {
        if (preset === 'hour_range') {
          ranges.forEach((r, i) => {
            if (i === idx || i === idx + 1) {
              if ((!r.start && r.start !== 0) || (!r.end && r.end !== 0)) {
                r.alias = ''
              } else {
                const ali = r.start + ' ~ ' + r.end + '小时(不含' + r.end + '小时)'
                r.alias = ali
              }
            }
          })
        } else if (preset === 'datediff_range') {
          const unit = '天'
          ranges = ranges.map((r, i) => {
            if (i === idx || i === idx + 1) {
              if (r.start == '-∞' && (r.end || r.end === 0)) {
                r.alias = r.end + unit + `${'以下(不含' + r.end + ')'}`
              } else if (r.end == '+∞' && (r.start || r.start === 0)) {
                r.alias = r.start + unit + `${'以上(含' + r.start + ')'}`
              } else if (r.start != '-∞' && r.end != '+∞') {
                if ((!r.start && r.start !== 0) || (!r.end && r.end !== 0)) {
                  r.alias = ''
                } else {
                  r.alias = r.start + ' ~ ' + r.end + unit + `${'(不含' + r.end + ')'}`
                }
              } else {
                r.alias = ''
              }
            }
            return r
          })
        }
      } else {
        if (preset === 'hour_range') {
          ranges.forEach(x => {
            const ali = (x.start < 10 ? '0' + x.start + ':00' : x.start + ':00') + ' ~ ' + (x.end < 10 ? '0' + x.end + ':00' : x.end + ':00')
            // x.alias = ali
          })
        } else if (preset === 'datediff_range') {
          const unit = '天'
          ranges = ranges.map(r => {
            if (r.start == '-∞' && (r.end || r.end === 0)) {
              // r.alias = r.end + unit + '以下'
            } else if (r.end == '+∞' && (r.start || r.start === 0)) {
              // r.alias = r.start + unit + '以上'
            } else if (r.start != '-∞' && r.end != '+∞') {
              // r.alias = r.start + ' ~ ' + r.end + unit
            }
            return r
          })
        }
      }
    },
    aliaschange() {
      this.$forceUpdate()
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
          if (
            (String(x.start).includes('-') && x.start != '-∞') ||
            (String(x.end).includes('-') && x.end != '+∞') ||
            String(x.start).includes('.') ||
            String(x.end).includes('.')
          ) {
            iserror = true
            this.$confirm('请输入有效的区间数值，时间区间只能输入正整数！', '提示', {
              confirmButtonText: '确定',
              showCancelButton: false,
              type: 'warning',
            })
            isRangesError = true
          }
        })
      }
      if (!isRangesError) {
        if (!iserror) {
          this.setItem.visible = false
          // this.formatterrang()
          this.$emit('saveset')
        }
      }
    },
  },
}
</script>

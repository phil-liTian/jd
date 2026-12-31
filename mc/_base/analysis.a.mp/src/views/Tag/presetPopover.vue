<template>
  <div class="preset-popover" :key="unique">
    <h3>设置</h3>
    <div class="modes" v-if="modes.length > 1">
      <el-select v-model="preset.mode" placeholder="请选择" size="small" @change="onModeChanged">
        <el-option v-for="m in modes" :key="m.modeCode" :label="m.modeName" :value="m.modeCode"></el-option>
      </el-select>
    </div>

    <div class="presets">
      <el-radio-group v-model="preset.preset" @change="onPresetChanged">
        <el-radio v-for="p in presets" :key="p.code" :label="p.code">
          <span>{{ p.name }}</span>
          <!-- 时间小时区间 -->
          <div class="ranges" v-if="isHourRange(p.code) && isHourRange(preset.preset)">
            <div class="range" v-for="(r, index) in ranges" :key="index">
              <label class="label">区间{{ index + 1 }}:</label>
              <div>
                [
                <span class="start" v-if="index == 0">0</span>
                <span class="start" v-else>{{ r.start }}</span>
                <span class="comma">,</span>
                <span class="end" v-if="index + 1 == ranges.length">24</span>
                <span class="end" v-else>
                  <el-input size="small" v-model.number="r.end" @keyup.native="onRangeChanged(index)"></el-input>
                </span>
                )
              </div>
              <el-input size="small" class="alias" v-model="r.alias" placeholder="请输入名称"></el-input>
              <span class="delete" v-if="index + 1 == ranges.length && ranges.length > 2">
                <i class="el-icon-close" @click="onRangeDeleted"></i>
              </span>
            </div>
            <el-button type="text" @click="onRangeAppened"><i class="plusicon">+</i>增加区间</el-button>
          </div>

          <!-- 时间自定义区间 -->
          <!-- 数值自定义区间 -->
          <div class="ranges" v-if="isNumberRange(p.code) && isNumberRange(preset.preset)">
            <div class="range" v-for="(r, index) in ranges" :key="index">
              <label class="label">区间{{ index + 1 }}:</label>
              <div>
                [
                <span class="start" v-if="index == 0">-∞</span>
                <span class="start" v-else>{{ r.start }}</span>
                <span class="comma">,</span>
                <span class="end" v-if="index + 1 == ranges.length">+∞</span>
                <span class="end" v-else>
                  <el-input size="small" v-model.number="r.end" @keyup.native="onRangeChanged(index)"></el-input>
                </span>
                )
              </div>
              <el-input size="small" class="alias" v-model="r.alias" placeholder="请输入名称"></el-input>
              <span class="delete" v-if="index + 1 == ranges.length && ranges.length > 2">
                <i class="el-icon-close" @click="onRangeDeleted"></i>
              </span>
            </div>
            <el-button type="text" @click="onRangeAppened"><i class="plusicon">+</i>增加区间</el-button>
          </div>
        </el-radio>
      </el-radio-group>
    </div>

    <div class="dialog-footer">
      <el-button size="small" @click="onCanceled">取消</el-button>
      <el-button size="small" type="primary" @click="onConfirmed">确定</el-button>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'

export default {
  props: ['property'],
  data() {
    return {
      modes: [],
      ranges: [
        { start: null, end: null, alias: null },
        { start: null, end: null, alias: null },
      ],
      unique: 0,
      presets: [],

      preset: {
        mode: '',
        preset: '',
        ranges: [],
      },
    }
  },
  computed: {
    ...mapState({
      options: state => state.grouppreset,
    }),
  },
  methods: {
    getPreset() {
      let isValid = true
      if (this.needRange(this.preset.preset)) {
        let ranges = this.ranges.map((x, index) => {
          if (this.isHourRange(this.preset.preset)) {
            if (index == 0) x.start = 0
            if (index == this.ranges.length - 1) x.end = 24
          }
          isValid =
            isValid &&
            !(this.isNullOrWhitespace(x.alias) || (index > 0 && !this.isNumber(x.start)) || (index < this.ranges.length - 1 && !this.isNumber(x.end)))
          return {
            start: x.start,
            end: x.end,
            alias: x.alias,
          }
        })
        this.preset.ranges = ranges
      } else {
        this.preset.ranges = []
      }
      return {
        value: this.preset,
        isValid: isValid,
      }
    },

    needRange(preset) {
      return ['hour_range', 'datediff_range', 'number_range'].includes(preset)
    },
    isHourRange(preset) {
      return ['hour_range'].includes(preset)
    },
    isNumberRange(preset) {
      return ['datediff_range', 'number_range'].includes(preset)
    },
    isNullOrWhitespace(alias) {
      return !alias || !alias.trim()
    },
    isNumber(number) {
      return typeof number == 'number' && !isNaN(number)
    },

    onModeChanged(mode) {
      let matched = this.modes.find(x => x.modeCode == mode)
      this.ranges = [{}, {}]
      this.presets = matched.presets
      this.preset.mode = mode
      this.preset.preset = this.presets[0].code
    },
    onRangeAppened() {
      this.ranges.push({})
    },
    onRangeDeleted() {
      this.ranges.pop()
    },
    onPresetChanged() {
      this.ranges = [
        { start: null, end: null, alias: null },
        { start: null, end: null, alias: null },
      ]
    },
    onRangeChanged(index) {
      this.ranges[index + 1].start = this.ranges[index].end
      this.$set(this.ranges, index + 1, this.ranges[index + 1])
    },
    onCanceled() {
      this.$emit('onPresetCanceled')
    },
    onConfirmed() {
      if (!this.getPreset().isValid) {
        this.$message.warning('分组区间配置不完整')
        return
      }
      this.$emit('onPresetConfirmed')
    },
  },
  created() {
    let matched = this.options.find(x => x.dataTypes.includes(this.property.dataType))
    if (!matched) return

    this.modes = matched.modes
    this.presets = matched.modes.find(x => x.modeCode === this.property.mode).presets
    this.preset.mode = this.modes[0].modeCode
    this.preset.preset = this.property.dataType == 'Date' ? 'day' : this.modes[0].presets[0].code

    if (this.property.mode) this.preset.mode = this.property.mode
    if (this.property.preset) this.preset.preset = this.property.preset
    if (this.property.ranges) this.ranges = this.property.ranges
  },
}
</script>

<style lang="scss" scoped>
.preset-popover {
  margin: 5px;
  h3 {
    margin-bottom: 10px;
    font-size: 14px;
    border-bottom: 1px solid #e8ecf6;
    padding-bottom: 8px;
  }
  .actions {
  }
  .presets {
    margin-top: 5px;

    .el-radio-group .el-radio {
      display: block;
      line-height: 32px;
    }

    .ranges {
      margin-left: 10px;
    }

    .range {
      color: #606266;
      margin-top: 5px;
      display: flex;

      .label {
        margin-right: 10px;
      }
      .end,
      .start {
        width: 80px;
        margin: 0 10px;
        display: inline-block;
      }

      .end {
        width: 100px;
      }

      .alias {
        width: 150px;
        margin-left: 10px;
      }
      .delete {
        cursor: pointer;
        font-size: 16px;
        margin-left: 5px;
      }
    }
  }
}
</style>

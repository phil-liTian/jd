<template>
  <div class="set-temp" :key="datekey">
    <el-select v-model="setItem.mode" placeholder="请选择" @change="modechange" style="width: 200px">
      <el-option v-for="m in timepreset[0].modes" :key="m.modeCode" :label="m.modeName" :value="m.modeCode"></el-option>
    </el-select>

    <div class="spegroup" v-if="setItem.mode == 'Normal'">
      <el-radio-group v-model="setItem.preset" @change="spechange">
        <el-radio v-for="(rad, radidx) in timepreset[0].modes[0].presets" :key="radidx" :value="rad.code">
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
                  >, <el-input v-model.number="rang.end" type="number" @input="hourchange(areaidx)"></el-input>)
                </div>
                <div class="area-r" v-if="areaidx > 0 && areaidx + 1 < setItem.ranges.length">
                  [
                  <span>{{ setItem.ranges[areaidx - 1].end }}</span
                  >, <el-input v-model.number="rang.end" type="number" @input="hourchange(areaidx)"></el-input>)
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
                  <el-input v-model="rang.alias" @input="aliaschange"></el-input>
                </div>
                <i v-if="setItem.ranges.length > 2 && areaidx + 1 == setItem.ranges.length" class="el-icon-close" @click="delarea"></i>
              </li>
            </ul>
            <el-button link @click="addArea"><i class="plusicon">+</i>增加区间</el-button>
          </div>
        </el-radio>
      </el-radio-group>
    </div>
    <div class="spegroup" v-if="setItem.mode == 'Aggregation'">
      <el-radio-group v-model="setItem.preset" @change="spechange">
        <el-radio v-for="(rad, radidx) in timepreset[0].modes[1].presets" :key="radidx" :value="rad.code">
          <span>{{ rad.name }}</span>
        </el-radio>
      </el-radio-group>
    </div>
  </div>
  <div class="dialog-footer" style="text-align: right; margin: 0">
    <el-button @click="cancel">取消</el-button>
    <el-button type="primary" @click="savetime">确定</el-button>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted, onBeforeUnmount } from 'vue'
import { ElMessageBox, ElMessage } from 'element-plus'

const props = defineProps<{
  item?: any
  timepreset?: any
}>()
const emit = defineEmits(['saveset', 'cancelset'])

const datekey = ref(0)
const setItem = ref()
setItem.value = props.item

const modechange = (t) => {
  datekey.value++
}
const spechange = (preset) => {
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
  setItem.value['ranges'] = spetimearea
  initsetalias()
}

const addArea = () => {
  let are = {
    alias: '',
    start: '',
    end: '',
  }
  let ranges = setItem.value.ranges
  are.start = ranges[ranges.length - 2].end
  ranges[ranges.length - 1].start = ''
  ranges.splice(ranges.length - 1, 0, are)
  initsetalias(ranges.length - 2)
  datekey.value++
}
const delarea = () => {
  let ranges = setItem.value.ranges
  ranges.splice(ranges.length - 2, 1)
  ranges[ranges.length - 1].start = ranges[ranges.length - 2].end
  initsetalias(ranges.length - 2)
  datekey.value++
}
const hourchange = (idx) => {
  if (idx > 0) {
    setItem.value.ranges[idx].start = setItem.value.ranges[idx - 1].end
  }
  setItem.value.ranges[idx + 1].start = setItem.value.ranges[idx].end
  initsetalias(idx)
}
const formatterrang = () => {
  let rang = setItem.value.ranges ? JSON.parse(JSON.stringify(setItem.value.ranges)) : []
  if (setItem.value.preset == 'hour_range') {
    rang.forEach((x) => {
      const ali = r.start + ' ~ ' + r.end + '小时(不含' + r.end + '小时)'
      x.alias = ali
    })
  }
  setItem.value.ranges = rang
}

const initsetalias = (idx?: number) => {
  let ranges = setItem.value.ranges
  const preset = setItem.value.preset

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
      ranges.forEach((x) => {
        const ali = (x.start < 10 ? '0' + x.start + ':00' : x.start + ':00') + ' ~ ' + (x.end < 10 ? '0' + x.end + ':00' : x.end + ':00')
        // x.alias = ali
      })
    } else if (preset === 'datediff_range') {
      const unit = '天'
      ranges = ranges.map((r) => {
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
}
const aliaschange = () => {
  // this.$forceUpdate()
}

const cancel = () => {
  setItem.value.visible = false
  emit('cancelset')
}
const savetime = () => {
  let isRangesError = false
  //区间只能传数字类型
  let iserror = false
  let ranges = setItem.value.ranges
  if (setItem.value.preset === 'raw_value') {
    ranges = []
  } else if (ranges) {
    ranges.forEach((x) => {
      if (
        (!x.alias && x.alias !== 0) ||
        (x.start != '-∞' && typeof x.start != 'number') ||
        (x.end != '+∞' && typeof x.end != 'number') ||
        (x.start != '-∞' && x.end != '+∞' && x.start >= x.end)
      ) {
        iserror = true
        ElMessageBox.confirm('请输入有效的区间数值！', '提示', {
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
        ElMessageBox.confirm('请输入有效的区间数值，时间区间只能输入正整数！', '提示', {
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
      setItem.value.visible = false
      emit('saveset')
    }
  }
}
</script>

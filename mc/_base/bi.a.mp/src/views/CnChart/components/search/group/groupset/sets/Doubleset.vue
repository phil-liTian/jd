<template>
  <div class="set-temp" :key="datekey">
    <div class="spegroup">
      <el-radio-group v-model="setItem.preset" @change="spechange">
        <el-radio v-for="(rad, radidx) in timepreset[1].modes[0].presets" :key="radidx" :value="rad.code">
          <span>{{ rad.name }}</span>
          <div v-if="setItem.preset === 'number_range' && rad.code === setItem.preset" class="timearea">
            <ul>
              <li class="dis_flex" v-for="(rang, areaidx) in setItem.ranges" :key="areaidx">
                <label>区间{{ areaidx + 1 }}:</label>
                <div class="area-r" v-if="areaidx == 0">
                  (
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
                  >, <span>{{ rang.end }}</span
                  >)
                </div>
                <div class="area-alias">
                  <el-input v-model="rang.alias" @input="aliaschange"></el-input>
                </div>
                <i v-if="setItem.ranges.length > 2 && areaidx + 1 == setItem.ranges.length" class="el-icon-close" @click="delarea"></i>
              </li>
            </ul>
            <el-button link @click="addArea"><i class="plusicon">+</i>增加区间</el-button>
          </div>
          <div v-if="setItem.preset === 'agg_number_range' && rad.code === setItem.preset" class="timearea">
            <div class="intervalType">
              <el-radio-group v-model="setItem.intervalRadio" @change="intervalChange" class="dis_flex">
                <el-radio value="up">按*以上</el-radio>
                <el-radio value="down">按*以下</el-radio>
              </el-radio-group>
            </div>
            <ul>
              <li class="dis_flex" v-for="(rang, areaidx) in setItem.ranges" :key="areaidx">
                <label>区间{{ areaidx + 1 }}:</label>

                <div class="area-r" v-if="setItem.intervalRadio == 'up'">
                  [
                  <el-input v-model.number="rang.start" type="number" @input="intervalhourchange(areaidx)"></el-input>
                  , <span>{{ rang.end }}</span
                  >)
                </div>
                <div class="area-r" v-if="setItem.intervalRadio == 'down'">
                  (
                  <span>{{ rang.start }}</span
                  >, <el-input v-model.number="rang.end" type="number" @input="intervalhourchange(areaidx)"></el-input>]
                </div>
                <div class="area-alias">
                  <el-input v-model="rang.alias" @input="aliaschange"></el-input>
                </div>
                <i v-if="setItem.ranges.length > 1" class="el-icon-close" @click="delIntervalArea(areaidx)"></i>
              </li>
            </ul>
            <el-button link @click="addIntervalArea"><i class="plusicon">+</i>增加区间</el-button>
          </div>
        </el-radio>
      </el-radio-group>
    </div>
  </div>
  <div class="dialog-footer" style="text-align: right; margin: 0">
    <el-button size="small" @click="cancel">取消</el-button>
    <el-button type="primary" size="small" @click="savetime">确定</el-button>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessageBox, ElMessage } from 'element-plus'

const props = defineProps<{
  item?: any
  timepreset?: any
}>()
const emit = defineEmits(['cancelset', 'saveset'])

const datekey = ref(0)
const setItem = ref()
setItem.value = props.item

onMounted(() => {
  initsetalias
})

const spechange = (preset) => {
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
    setItem.value['ranges'] = spetimearea
  } else if (preset == 'agg_number_range') {
    setItem.value['intervalRadio'] = 'up'
    let spetimearea = [
      {
        alias: '',
        start: '',
        end: '+∞',
      },
    ]
    setItem.value.ranges = [...spetimearea]
  } else {
    let spetimearea = []
    setItem.value['ranges'] = spetimearea
  }
  datekey.value++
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
  // this.$forceUpdate()
  if (idx > 0) {
    setItem.value.ranges[idx].start = setItem.value.ranges[idx - 1].end
  }
  setItem.value.ranges[idx + 1].start = setItem.value.ranges[idx].end
  initsetalias(idx)
}

//累计区间
const intervalChange = (type) => {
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
  setItem.value['ranges'] = spetimearea
  datekey.value++
}
const addIntervalArea = () => {
  let ranges = setItem.value.ranges
  if (setItem.value.intervalRadio === 'up') {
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
  datekey.value++
}
const delIntervalArea = (idx) => {
  setItem.value.ranges.splice(idx, 1)
  datekey.value++
}
const intervalhourchange = (idx) => {
  // this.$forceUpdate()
  initsetalias(idx)
}
const aliaschange = () => {
  // this.$forceUpdate()
}

const initsetalias = (idx?: number) => {
  let ranges = setItem.value.ranges
  const preset = setItem.value.preset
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
    ranges = ranges.map((r) => {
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
    if (setItem.value.preset === 'number_range') {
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
      })
    }
    if (setItem.value.preset === 'agg_number_range') {
      //累计区间 判断以上和以下 是否按从小到大顺序
      ranges.forEach((x, i) => {
        if (
          (!x.alias && x.alias !== 0) ||
          (ranges[i + 1] && ((x.start == '-∞' && x.end >= ranges[i + 1].end) || (x.end == '+∞' && x.start >= ranges[i + 1].start)))
        ) {
          iserror = true
          ElMessageBox.confirm('请输入有效的区间数值！', '提示', {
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
      setItem.value.visible = false
      emit('saveset')
    }
  }
}
</script>

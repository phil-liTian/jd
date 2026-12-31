<template>
  <div class="displayflex">
    <el-select
      class="operator"
      v-model="row.modeCode"
      :key="'row' + rowidx + 1"
      v-if="row.modeCode"
      placeholder="请选择"
      @change="
        (val) => {
          dataChange(val, rowidx)
        }
      "
    >
      <el-option v-for="ope in row.dataOperators" :key="ope.modeCode" :label="ope.modeName" :value="ope.modeCode"></el-option>
    </el-select>
    <el-select
      class="operator"
      v-model="row.operator"
      :key="rowidx + 11"
      placeholder="请选择"
      @change="
        (val) => {
          operatorChange(val, rowidx)
        }
      "
    >
      <el-option v-for="ope in row.operators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
    </el-select>

    <div class="filt-r">
      <div v-if="boolGather.includes(row.operator)"></div>
      <!-- 时间 -->
      <div v-else class="dis_flex">
        <template v-if="daysGather.includes(row.operator)">
          <!-- <BiInput v-if="row.quantity >= 1" v-model="row.values[0]" /> -->
          <el-input-number v-if="row.quantity >= 1" v-model="row.values[0]" />
          <span v-if="row.quantity === 2" class="filt-r-tag">-</span>
          <!-- <BiInput v-if="row.quantity === 2" v-model="row.values[1]" /> -->
          <el-input-number v-if="row.quantity === 2" v-model="row.values[1]" />
          <span class="filt-r-tag">天</span>
        </template>
        <template v-else-if="row.operator == 'day_between'">
          <el-date-picker v-model="row.values[0]" type="date" placeholder="选择日期" value-format="YYYY-MM-DD"></el-date-picker>
          <el-date-picker v-model="row.values[1]" type="date" placeholder="选择日期" value-format="YYYY-MM-DD"></el-date-picker>
        </template>
        <template v-else-if="row.operator == 'day_inrange'">
          <div class="day_inrange" v-for="(inrange, inrangeidx) in row.values" :key="inrangeidx">
            <el-select class="operator" v-model="inrange[0]" placeholder="请选择">
              <el-option v-for="(mon, monidx) in dayinrange.month" :key="monidx" :label="mon.label" :value="mon.value"></el-option>
            </el-select>
            <el-select class="operator" v-model="inrange[1]" placeholder="请选择">
              <el-option v-for="(day, dayidx) in dayinrange.days" :key="dayidx" :label="day.label" :value="day.value"></el-option>
            </el-select>
            <span class="filt-r-tag" v-if="inrangeidx == 0">-</span>
          </div>
        </template>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import BiInput from '@/components/Plugins/BiInputs/index.vue'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const { operator } = globalStore

const props = defineProps<{
  row?: any
  rowidx?: any
}>()
const emit = defineEmits(['changeitem'])
let row = props.row

const boolGather = ['is_not_null', 'is_null', 'is_true', 'is_false']
const daysGather = ['>', '>=', '<', '<=', '[]']
const dayinrange = ref({})

const operatorChange = (val, idx) => {
  let ope = row.operators.filter((x) => {
    return x.code == val
  })
  row.canAutoComplete = ope[0].canAutoComplete
  row.canMultiple = ope[0].canMultiple
  row.quantity = ope[0].quantity
  row.values = []

  if (val == 'day_between') {
    row.values = ['', '']
  }
  if (val == 'day_inrange') {
    row.values = [
      ['01', '01'],
      ['01', '01'],
    ]
  }
  emit('changeitem', idx, row)
}
const dataChange = (item, idx) => {
  let mod = operator.filter((x) => {
    return x.dataTypes.includes('Date')
  })[0].modes
  let ope = mod.filter((x) => {
    return x.modeCode == item
  })
  row['modeCode'] = item
  row['operators'] = ope[0].operators
  row['operator'] = ope[0].operators[0].code
  row['quantity'] = ope[0].operators[0].quantity
  row['values'] = []
  emit('changeitem', idx, row)
}

onMounted(() => {
  dayinrange.value.month = Array.from({ length: 12 }).map((v, k) => {
    return {
      label: k + 1 + '月',
      value: k + 1 < 10 ? '0' + (k + 1) : k + 1 + '',
    }
  })
  dayinrange.value.days = Array.from({ length: 31 }).map((v, k) => {
    return {
      label: k + 1 + '日',
      value: k + 1 < 10 ? '0' + (k + 1) : k + 1 + '',
    }
  })
})
</script>

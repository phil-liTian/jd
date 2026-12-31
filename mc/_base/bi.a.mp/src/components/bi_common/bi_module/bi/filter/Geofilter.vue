<template>
  <div class="displayflex">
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
    <el-select
      v-if="row.dataType == 'Geo'"
      class="operator"
      v-model="row.geoValue"
      :key="rowidx + 111"
      placeholder="请选择"
      @change="
        (val) => {
          geoChange(val, rowidx)
        }
      "
    >
      <el-option v-for="geo in geolocations" :key="geo.id" :label="geo.name" :value="geo.id"></el-option>
    </el-select>

    <div class="filt-r">
      <div v-if="boolGather.includes(row.operator)"></div>
      <div v-else class="dis_flex">
        <!-- <BiInput v-if="row.quantity >= 1" :point="2" v-model="row.values[0]" /> -->
        <el-input-number v-if="row.quantity >= 1" v-model="row.values[0]" />
        <span v-if="row.quantity === 2" class="filt-r-tag">-</span>
        <!-- <BiInput v-if="row.quantity === 2" :point="2" v-model="row.values[1]" /> -->
        <el-input-number v-if="row.quantity === 2" v-model="row.values[1]" />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import BiInput from '@/components/Plugins/BiInputs/index.vue'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const { basicInfo } = globalStore

const props = defineProps<{
  row?: any
  rowidx?: any
}>()
const emit = defineEmits(['changeitem'])
let row = props.row

const boolGather = ['is_not_null', 'is_null', 'is_true', 'is_false']
const geolocations = ref([])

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
const geoChange = (val, idx) => {}

onMounted(() => {
  geolocations.value = JSON.parse(JSON.stringify(basicInfo.geolocations))
})
</script>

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
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'

const props = defineProps<{
  row?: any
  rowidx?: any
}>()
const emit = defineEmits(['changeitem'])
let row = props.row

const boolGather = ['is_not_null', 'is_null', 'is_true', 'is_false']

const operatorChange = (val, idx) => {
  let ope = row.operators.filter((x) => {
    return x.code == val
  })
  row.canAutoComplete = ope[0].canAutoComplete
  row.canMultiple = ope[0].canMultiple
  row.quantity = ope[0].quantity
  row.values = []

  emit('changeitem', idx, row)
}
</script>

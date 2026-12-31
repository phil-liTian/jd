<template>
  <div class="filter-string" v-if="showrow">
    <!-- 大于 大于等于 小于 小于等于 -->
    <dateTime v-if="['GT', 'GTE', 'LT', 'LTE'].includes(showrow.operator)" :propItem="showrow.values[0]" :config="{ placeholder: '请选择时间', timeType: 'absolute', isDisabled }" @change-time="changeTime" />
    <!-- 在时间区间内 -->
    <div class="between-main" v-if="['BETWEEN'].includes(showrow.operator)">
      <span>（</span>
      <dateTime :propItem="showrow.values[0]" :config="{ placeholder: '请选择时间', timeType: 'absolute', isDisabled }" @change-time="changeTime" />
      <span> ~ </span>
      <dateTime :propItem="showrow.values[1]" :config="{ placeholder: '请选择时间', timeType: 'absolute', isDisabled }" @change-time="changeTime2" />
      <span>）</span>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getLocalesKey } from '@/i18n'
import _ from 'lodash'
import dateTime from '@/components/dateTime/index.vue'

const props = defineProps<{
  row?: any
  isDisabled?: any
}>()
const emit = defineEmits(['changeitem'])
let showrow = props.row
const init = () => {}
const changeTime = (item) => {
  if (typeof item == 'object') {
    showrow.values[0] = {
      mode: 'RELATIVE',
      type: 1,
      defines: item
    }
  } else {
    showrow.values[0] = item
  }
}
const changeTime2 = (item) => {
  if (typeof item == 'object') {
    showrow.values[1] = {
      mode: 'RELATIVE',
      type: 1,
      defines: item
    }
  } else {
    showrow.values[1] = item
  }
}

onMounted(() => {
  init()
})
</script>
<style lang="scss">
.filter-string {
  .operator {
    flex-shrink: 0;
  }
  .filt-r {
  }
}
</style>

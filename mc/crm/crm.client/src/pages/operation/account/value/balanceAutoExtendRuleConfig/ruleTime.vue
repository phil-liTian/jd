<template>
  <div class="rule-time">
    <h3>过期时间配置</h3>
    <div class="radio-item">
      <el-radio v-model="timeRadio" label="PERMANENT_EFFECT">永久有效</el-radio>
    </div>
    <div class="radio-item">
      <el-radio v-model="timeRadio" label="RELATIVE">相对时间过期</el-radio>
      <dateTime v-if="timeRadio == 'RELATIVE'" :propItem="propInfo && propInfo.vpcPostponeTimeDsl" :config="{ timeType: 'relative', isPassTimeSelect: false, effectiveType: 'end' }" @change-time="changeTime" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getLocalesKey } from '@/i18n'
import dateTime from '@/components/dateTime/index.vue'

let props = defineProps<{
  propInfo?: object
}>()

const timeRadio = ref('PERMANENT_EFFECT')

const init = () => {
  if (props.propInfo && props.propInfo.vpcPostponeTimeDsl) {
    timeRadio.value = props.propInfo.vpcPostponeTimeDsl.mode
    if (timeRadio.value == 'RELATIVE') {
      defines = props.propInfo.vpcPostponeTimeDsl.defines
    }
  }
}

let defines
const changeTime = (item) => {
  defines = item
}

const exportParam = () => {
  if (timeRadio.value == 'PERMANENT_EFFECT') {
    return {
      mode: 'PERMANENT_EFFECT'
    }
  } else {
    return {
      mode: 'RELATIVE',
      type: 1,
      defines: defines
    }
  }
}

onMounted(() => {
  init()
})

defineExpose({
  exportParam
})
</script>

<style scoped lang="scss">
.rule-time {
  .radio-item {
    display: flex;
    align-items: center;
    max-width: 400px;
  }
}
</style>
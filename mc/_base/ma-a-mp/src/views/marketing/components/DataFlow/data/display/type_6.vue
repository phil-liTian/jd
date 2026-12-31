<template>
  <div class="node-content">
    <div class="desc">
      <template v-if="props.modelValue.waitTimeSet.type === 1">
        等待时长 <span style="color: #e6a23c">{{ props.modelValue.waitTimeSet.cycleValue }} {{ getTimeTypeName(props.modelValue.waitTimeSet.cycle) }}</span>
      </template>
      <template v-if="props.modelValue.waitTimeSet.type === 2"> 指定时间 <span style="color: #e6a23c">{{ props.modelValue.waitTimeSet.time }}</span> </template>
      <template v-if="props.modelValue.waitTimeSet.type === 3"> 等待下一个时间点 <span style="color: #e6a23c">{{ props.modelValue.waitTimeSet.nextTime }}</span> </template>
    </div>
  </div>
</template>

<script setup lang="ts">
interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: {},
})

const radioList = reactive([
  {
    label: '分钟',
    value: 'minute',
  },
  {
    label: '小时',
    value: 'hour',
  },
  {
    label: '天',
    value: 'day',
  },
])

const getTimeTypeName = (value) => {
  return radioList.find((item) => item.value === value)?.label
}
</script>

<style lang="scss" scoped></style>

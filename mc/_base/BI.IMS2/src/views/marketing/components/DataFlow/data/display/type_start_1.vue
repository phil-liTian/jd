<template>
  <div class="node-content">
    <div class="desc"><span>执行方式：</span>{{ getTypeName(props.modelValue.type) }}</div>
    <div class="desc desc-flex">
      <span>起止时间：</span
      ><span
        ><template v-if="props.modelValue.eventNotice?.startTime && props.modelValue.eventNotice?.endTime"
          >{{ props.modelValue.eventNotice?.startTime + ' 至 ' }}<br />{{ props.modelValue.eventNotice?.endTime }} </template
        ><template v-else-if="props.modelValue.eventNotice?.startTime">从{{ props.modelValue.eventNotice?.startTime }}开始</template></span
      >
    </div>
    <div class="desc desc-flex" v-if="props.modelValue.eventNotice.mobiles?.length || props.modelValue.eventNotice.emails?.length">
      <span>推送对象：</span>
      <span v-if="props.modelValue.eventNotice.pushType === 1">
        {{ props.modelValue.eventNotice.mobiles?.join('、') }}
      </span>
      <span v-if="props.modelValue.eventNotice.pushType === 2">
        {{ props.modelValue.eventNotice.emails?.join('、') }}
      </span>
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

const typeList = reactive([
  {
    label: '事件触发',
    desc: '自动实时营销',
    value: 2,
  },
])

const getTypeName = (value) => {
  return typeList.find((item) => item.value === value)?.label || ''
}
</script>

<style lang="scss" scoped></style>

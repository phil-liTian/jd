<template>
  <div :ref="drop" class="dustbin-item" role="Dustbin" :style="{ ...style, backgroundColor }" data-testid="dustbin">
    <div class="dustbin-box" v-if="lastDroppedItem">{{ lastDroppedItem }}{{ sequence || '' }}<span @click="deldustbin">删除</span></div>
  </div>
</template>
<script lang="ts" setup>
import { useDrop } from 'vue3-dnd'
import { computed, unref } from 'vue'
import { toRefs } from '@vueuse/core'

const style = {
  height: '30px',
  width: '198px',
  marginRight: '50px',
  color: '#244159',
  textAlign: 'center',
  lineHeight: 'normal',
}

const props = defineProps<{
  accept: string[]
  lastDroppedItem?: any
  lastDropped?: any
  onDrop: (item: any) => void
}>()
const emit = defineEmits(['deldustbin'])
const [collect, drop] = useDrop({
  accept: props.accept,
  drop: props.onDrop,
  collect: (monitor: any) => ({
    isOver: monitor.isOver(),
    canDrop: monitor.canDrop(),
  }),
})

const { canDrop, isOver } = toRefs(collect)
const isActive = computed(() => unref(canDrop) && unref(isOver))
const backgroundColor = computed(() => (unref(isActive) ? '#ffe7cb' : unref(canDrop) ? '#daf7bf' : '#fff'))

const sequence = String(props.lastDropped.value).includes('_') ? Number(props.lastDropped.value.split('_')[1]) : 0
const deldustbin = () => {
  emit('deldustbin')
}
</script>

<style lang="scss" scoped>
.dustbin-item {
  border-radius: 20px;
  .dustbin-box {
    width: 100%;
    height: 100%;
    text-align: center;
    line-height: 30px;
    position: relative;
    border-radius: 20px;
    overflow: hidden;
    text-overflow: ellipsis;
    color: #244159;
    white-space: nowrap;
    span {
      display: none;
      width: 100%;
      height: 100%;
      background: #ccc;
      position: absolute;
      left: 0;
      top: 0;
      border-radius: 20px;
    }
    &:hover {
      span {
        display: block;
        cursor: pointer;
      }
    }
  }
}
</style>

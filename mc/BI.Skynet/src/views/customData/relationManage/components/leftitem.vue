<template>
  <div
    class="dragitem"
    :ref="drag"
    role="Box"
    :style="{
      opacity,
    }"
    data-testid="box">
    <s v-if="isDropped">{{ leftitem.label }}</s>
    <template v-else>{{ leftitem.label }}</template>
  </div>
</template>

<script lang="ts" setup>
import { computed, unref, ref } from 'vue'
import { useDrag } from 'vue3-dnd'
import { toRefs } from '@vueuse/core'

const props = defineProps<{
  item: object
  type: string
  checkedValues: Array<{}>
  isDropped: boolean
}>()
const leftitem: any = props.item
// const checkedValues = props.checkedValues

const [collect, drag] = useDrag(() => ({
  type: props.type,
  item: { ...props.item },
  collect: (monitor) => ({
    opacity: monitor.isDragging() ? 0.4 : 1,
  }),
}))
const { opacity } = toRefs(collect)

// const iscanDropped = (item: any) => {
//   if (item.value < 0 || checkedValues.includes(item.value)) {
//     return false
//   } else {
//     return true
//   }
// }
// const ishasDropped = (item: any) => {
//   return checkedValues.includes(item.value)
// }
</script>

<style lang="scss" scoped>
.dragitem {
  width: 100%;
  cursor: pointer;
  &.candropped {
    cursor: move;
    &:hover {
    }
  }
  &.hasdropped {
    color: #5f99ff;
  }
}
</style>

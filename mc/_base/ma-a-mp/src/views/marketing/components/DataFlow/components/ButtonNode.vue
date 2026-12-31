<template>
  <template v-if="!readonly && showNodeButton">
    <div v-drag-prevent-click="{ update: handleDragState }" class="button-node button-node--add" v-if="props.buttonType === 'normal'" @click="handleAddNode">
      <Icon id="icon-plus"></Icon>
    </div>
    <div
      v-drag-prevent-click="{ update: handleDragState }"
      @click="handleAddNode"
      class="button-node button-node--condition"
      v-if="props.buttonType === 'condition'"
    >
      <slot></slot>
    </div>
  </template>
</template>

<script setup lang="ts">
import { emitter } from '@/utils/eventBus'
import Icon from '@/components/Icon.vue'

const injectReadonly = inject('readonly')
const injectShowNodeButton = inject('showNodeButton')
const readonly = computed(() => injectReadonly.value)
const showNodeButton = computed(() => injectShowNodeButton.value)

const isDragging = ref(false)

const handleAddNode = (e) => {
  if (readonly.value || isDragging.value) return
  emitter.emit('change', {
    event: 'add',
    data: { event: e, data: props.data, parentId: [props.data.id], parentNode: props.data, buttonType: props.buttonType },
  })
}

interface Props {
  data: any
  buttonType: string
  buttonName?: string
}
const props = withDefaults(defineProps<Props>(), {
  data: {},
  buttonType: '',
  buttonName: '',
})

const handleDragState = (value) => {
  isDragging.value = value
}
</script>

<style lang="scss" scoped>
.button-node--add {
  position: relative;
  display: flex;
  justify-content: center;
  align-items: center;
  position: absolute;
  left: 50%;
  top: 50%;
  transform: translate(-50%, -50%);
  z-index: 2;
  width: 20px;
  height: 20px;
  border-radius: 50%;
  background: #fff;
  color: #7389a7;
  box-shadow: 2px 2px 4px 0 rgba(84, 85, 90, 0.158);
  border: 1px solid #d9e0ed;
  cursor: pointer;
  .iconfont {
    font-size: 15px;
  }
  &::after {
    content: '';
    position: absolute;
    top: -8px;
    left: -8px;
    right: -8px;
    bottom: -8px;
  }
  &:hover,
  &:active {
    border: 1px solid #7389a7;
    box-shadow: 0px 0px 10px 0 rgba(#7389a7, 0.5);
  }
}
.button-node--condition {
  position: absolute;
  top: -14px;
  z-index: 2;
  width: 100px;
  height: 28px;
  font-size: 12px;
  color: #7389a7;
  font-weight: 400;
  background: #ffffff;
  border: 1px solid rgba(217, 224, 237, 1);
  border-radius: 20px;
  display: flex;
  justify-content: center;
  align-items: center;
  box-shadow: 2px 2px 4px 0 rgba(84, 85, 90, 0.158);
  cursor: pointer;
  &:hover {
    border: 1px solid #7389a7;
    box-shadow: 0px 0px 8px 0 rgba(#7389a7, 0.5);
  }
}
</style>

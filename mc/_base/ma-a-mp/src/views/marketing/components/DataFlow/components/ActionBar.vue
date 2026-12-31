<template>
  <div id="zoom">
    <div class="item" @click.stop="zoom('out')"><Icon id="icon-zoom-out"></Icon></div>
    <div class="item" style="width: 50px; font-size: 12px; text-align: center" @click.stop="zoom('reset')">{{ zoom_percent }}%</div>
    <div class="item" @click.stop="zoom('in')"><Icon id="icon-zoom-in"></Icon></div>
    <div class="item" @click.stop="center"><Icon id="icon-center"></Icon></div>
  </div>
</template>

<script setup lang="ts">
import Icon from '@/components/Icon.vue'
const zoom_percent = ref(100)

const emit = defineEmits<{
  (e: 'change', data: any): void
}>()

// 重新计算画布大小，并居中
function center() {
  let dragger = document.getElementById('dragger')
  let canvas = document.getElementById('canvas')
  let nodes = document.getElementById('nodes')
  canvas.style.width = Math.max(nodes.offsetWidth, document.body.clientWidth) * 2 + 'px'
  canvas.style.height = nodes.offsetHeight * 2 + 'px'
  canvas.style.paddingLeft = (canvas.offsetWidth - nodes.offsetWidth) / 2 + 'px'
  canvas.style.paddingTop = (canvas.offsetHeight - nodes.offsetHeight) / 2 + 'px'
  dragger.scrollLeft = (canvas.offsetWidth - dragger.clientWidth) / 2
  dragger.scrollTop = (canvas.offsetHeight - nodes.offsetHeight) / 2 - 100
}

// 缩放画布
function zoom(mode) {
  switch (mode) {
    case 'out':
      if (zoom_percent.value >= 50) {
        zoom_percent.value -= 25
      }
      break
    case 'in':
      if (zoom_percent.value < 300) {
        zoom_percent.value += 25
      }
      break
    case 'reset':
      zoom_percent.value = 100
  }
  const scalerEle = document.getElementById('scaler')
  if (scalerEle) {
    scalerEle.style.transform = `scale(${zoom_percent.value / 100})`
  }
  emit('change', zoom_percent.value / 100)
}
</script>

<style lang="scss" scoped>
#zoom {
  position: fixed;
  display: flex;
  flex-direction: row;
  left: 40px;
  bottom: 57px;
  background: #fff;
  z-index: 100;
  padding: 12px;
  background: #fefefe;
  border-radius: 8px;
  box-shadow: 2px 2px 4px 0 rgba(170, 170, 170, 0.3);
  .item {
    user-select: none;
    &:not(:last-child) {
      margin-right: 12px;
    }
    line-height: 20px;
    cursor: pointer;
    &:hover {
      background: #eee;
    }
  }
  .iconfont {
    font-size: 18px;
    color: #738ba7;
  }
}

@media (max-width: 1400px) {
  #zoom {
    bottom: 97px;
  }
}
</style>

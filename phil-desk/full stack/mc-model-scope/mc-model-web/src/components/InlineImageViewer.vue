<template>
  <div
    class="inline-image-viewer"
    :class="{ 'is-grabbable': loaded && !error, 'is-dragging': dragging }"
    @wheel.prevent="onWheel"
    @mousedown="onMouseDown"
    @dblclick="reset"
  >
    <img
      v-if="src && !error"
      :src="src"
      referrerpolicy="no-referrer"
      draggable="false"
      class="viewer-img"
      :style="imgStyle"
      @load="onLoad"
      @error="onError"
    />
    <div v-else class="viewer-placeholder">
      <el-icon v-if="loading" class="is-loading"><Loading /></el-icon>
      <template v-else>
        <el-icon><Picture /></el-icon>
        <span>{{ error ? '图片加载失败' : '暂无图片' }}</span>
      </template>
    </div>

    <div v-if="loaded && !error" class="viewer-toolbar" @mousedown.stop @wheel.stop>
      <span class="tb-btn" title="放大" @click="zoomIn"><el-icon><ZoomIn /></el-icon></span>
      <span class="tb-btn" title="缩小" @click="zoomOut"><el-icon><ZoomOut /></el-icon></span>
      <span class="tb-btn" title="还原（双击）" @click="reset"><el-icon><FullScreen /></el-icon></span>
      <i class="tb-div" />
      <span class="tb-btn" title="左旋 90°" @click="rotate(-90)"><el-icon><RefreshLeft /></el-icon></span>
      <span class="tb-btn" title="右旋 90°" @click="rotate(90)"><el-icon><RefreshRight /></el-icon></span>
      <i class="tb-div" />
      <span class="tb-scale">{{ Math.round(scale * 100) }}%</span>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue';
import {
  ZoomIn,
  ZoomOut,
  RefreshLeft,
  RefreshRight,
  FullScreen,
  Picture,
  Loading,
} from '@element-plus/icons-vue';

defineOptions({ name: 'InlineImageViewer' });

const props = defineProps<{ src?: string }>();

const MIN_SCALE = 0.2;
const MAX_SCALE = 7;
const ZOOM_RATE = 1.2;

const scale = ref(1);
const deg = ref(0);
const offset = ref({ x: 0, y: 0 });
const loading = ref(false);
const error = ref(false);
const loaded = ref(false);
const dragging = ref(false);

const imgStyle = computed(() => ({
  transform: `translate(${offset.value.x}px, ${offset.value.y}px) scale(${scale.value}) rotate(${deg.value}deg)`,
  transition: dragging.value ? 'none' : 'transform .2s ease',
}));

function clamp(v: number, min: number, max: number) {
  return Math.min(max, Math.max(min, v));
}

function reset() {
  scale.value = 1;
  deg.value = 0;
  offset.value = { x: 0, y: 0 };
}

function applyZoom(rate: number) {
  scale.value = clamp(
    Number.parseFloat((scale.value * rate).toFixed(3)),
    MIN_SCALE,
    MAX_SCALE,
  );
}
const zoomIn = () => applyZoom(ZOOM_RATE);
const zoomOut = () => applyZoom(1 / ZOOM_RATE);
const rotate = (delta: number) => {
  deg.value += delta;
};

function onWheel(e: WheelEvent) {
  if (!loaded.value || error.value) return;
  applyZoom(e.deltaY < 0 || e.deltaX < 0 ? ZOOM_RATE : 1 / ZOOM_RATE);
}

function onMouseDown(e: MouseEvent) {
  if (e.button !== 0 || !loaded.value || error.value) return;
  dragging.value = true;
  const startX = e.pageX - offset.value.x;
  const startY = e.pageY - offset.value.y;
  const onMove = (ev: MouseEvent) => {
    offset.value = { x: ev.pageX - startX, y: ev.pageY - startY };
  };
  const onUp = () => {
    dragging.value = false;
    document.removeEventListener('mousemove', onMove);
    document.removeEventListener('mouseup', onUp);
  };
  document.addEventListener('mousemove', onMove);
  document.addEventListener('mouseup', onUp);
}

function onLoad() {
  loading.value = false;
  loaded.value = true;
  error.value = false;
}
function onError() {
  loading.value = false;
  loaded.value = false;
  error.value = true;
}

function resetState() {
  reset();
  error.value = false;
  loaded.value = false;
  loading.value = !!props.src;
}

watch(() => props.src, () => resetState());
onMounted(() => resetState());
</script>

<style scoped lang="scss">
.inline-image-viewer {
  position: relative;
  width: 100%;
  height: 100%;
  overflow: hidden;
  display: flex;
  align-items: center;
  justify-content: center;

  &.is-grabbable {
    cursor: grab;
  }
  &.is-dragging {
    cursor: grabbing;
  }
}

.viewer-img {
  max-width: 100%;
  max-height: 100%;
  user-select: none;
  -webkit-user-drag: none;
  transform-origin: center center;
  will-change: transform;
  pointer-events: none;
}

.viewer-placeholder {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
  color: #c0c4cc;
  font-size: 13px;

  .el-icon {
    font-size: 32px;
    color: #dcdfe6;

    &.is-loading {
      animation: inline-viewer-rotating 1.2s linear infinite;
    }
  }
}

.viewer-toolbar {
  position: absolute;
  left: 50%;
  bottom: 12px;
  transform: translateX(-50%);
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 6px 14px;
  background: rgba(48, 49, 51, 0.78);
  border-radius: 18px;
  color: #fff;
  font-size: 16px;
  backdrop-filter: blur(4px);
  user-select: none;
  z-index: 3;
}

.tb-btn {
  display: flex;
  cursor: pointer;
  opacity: 0.85;
  transition: opacity 0.15s;

  &:hover {
    opacity: 1;
  }
}

.tb-div {
  width: 1px;
  height: 14px;
  background: rgba(255, 255, 255, 0.3);
}

.tb-scale {
  font-size: 12px;
  min-width: 38px;
  text-align: center;
  font-variant-numeric: tabular-nums;
  opacity: 0.9;
}

@keyframes inline-viewer-rotating {
  to {
    transform: rotate(360deg);
  }
}

@media (prefers-reduced-motion: reduce) {
  .viewer-img,
  .tb-btn {
    transition: none;
  }
  .viewer-placeholder .el-icon.is-loading {
    animation: none;
  }
}
</style>

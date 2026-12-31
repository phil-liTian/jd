<template>
    <div class="image-viewer">
        <div class="image-container" ref="imageContainer" @wheel="handleWheel" @mousedown="handleMouseDown">
            <img 
                v-if="imageUrl" 
                :src="imageUrl" 
                :alt="alt"
                class="viewer-image"
                :style="imageStyle"
                @error="handleImageError"
                @load="handleImageLoad"
                @dragstart.prevent
            />
            <div v-else class="no-image">
                <el-icon class="no-image-icon"><Picture /></el-icon>
                <p>{{ noImageText }}</p>
            </div>
        </div>
        
        <!-- 控制工具栏 -->
        <div class="image-controls" v-if="imageUrl && showControls">
            <el-button-group class="control-group">
                <el-button 
                    :icon="ZoomOut" 
                    @click="zoomOut"
                    :disabled="scale <= minScale"
                    title="缩小"
                    size="small"
                />
                <el-button 
                    @click="resetZoom"
                    title="重置缩放"
                    size="small"
                >
                    {{ Math.round(scale * 100) }}%
                </el-button>
                <el-button 
                    :icon="ZoomIn" 
                    @click="zoomIn"
                    :disabled="scale >= maxScale"
                    title="放大"
                    size="small"
                />
            </el-button-group>
            
            <el-button-group class="control-group">
                <el-button 
                    :icon="RefreshLeft" 
                    @click="rotateLeft"
                    title="逆时针旋转90°"
                    size="small"
                />
                <el-button 
                    :icon="RefreshRight" 
                    @click="rotateRight"
                    title="顺时针旋转90°"
                    size="small"
                />
            </el-button-group>
            
            <el-button-group class="control-group">
                <el-button 
                    :icon="Refresh" 
                    @click="resetTransform"
                    title="重置所有变换"
                    size="small"
                />
            </el-button-group>
        </div>
    </div>
</template>

<script setup lang="ts">
import { ref, computed, watch, onMounted, onUnmounted } from 'vue'
import { Picture, ZoomIn, ZoomOut, RefreshLeft, RefreshRight, Refresh } from '@element-plus/icons-vue'

// Props
interface Props {
    imageUrl?: string
    alt?: string
    noImageText?: string
    showControls?: boolean
    minScale?: number
    maxScale?: number
    scaleStep?: number
}

const props = withDefaults(defineProps<Props>(), {
    alt: '图片',
    noImageText: '暂无图片',
    showControls: true,
    minScale: 0.1,
    maxScale: 5,
    scaleStep: 0.2
})

// Emits
const emit = defineEmits<{
    imageError: [event: Event]
    imageLoad: [event: Event]
}>()

// 响应式数据
const imageContainer = ref<HTMLElement>()
const scale = ref(1)
const rotation = ref(0)
const translateX = ref(0)
const translateY = ref(0)
const isDragging = ref(false)
const dragStart = ref({ x: 0, y: 0, translateX: 0, translateY: 0 })

// 计算样式
const imageStyle = computed(() => ({
    transform: `scale(${scale.value}) rotate(${rotation.value}deg) translate(${translateX.value}px, ${translateY.value}px)`,
    transformOrigin: 'center center',
    transition: isDragging.value ? 'none' : 'transform 0.2s ease',
    cursor: isDragging.value ? 'grabbing' : 'grab'
}))

// 缩放功能
const zoomIn = () => {
    if (scale.value < props.maxScale) {
        scale.value = Math.min(scale.value + props.scaleStep, props.maxScale)
    }
}

const zoomOut = () => {
    if (scale.value > props.minScale) {
        scale.value = Math.max(scale.value - props.scaleStep, props.minScale)
    }
}

const resetZoom = () => {
    scale.value = 1
}

// 旋转功能
const rotateLeft = () => {
    rotation.value -= 90
}

const rotateRight = () => {
    rotation.value += 90
}

// 重置所有变换
const resetTransform = () => {
    scale.value = 1
    rotation.value = 0
    translateX.value = 0
    translateY.value = 0
}

// 鼠标滚轮缩放
const handleWheel = (event: WheelEvent) => {
    event.preventDefault()
    const delta = event.deltaY > 0 ? -props.scaleStep : props.scaleStep
    const newScale = scale.value + delta
    
    if (newScale >= props.minScale && newScale <= props.maxScale) {
        scale.value = newScale
    }
}

// 拖拽功能
const handleMouseDown = (event: MouseEvent) => {
    if (event.button !== 0) return // 只处理左键
    
    isDragging.value = true
    dragStart.value = {
        x: event.clientX,
        y: event.clientY,
        translateX: translateX.value,
        translateY: translateY.value
    }
    
    document.addEventListener('mousemove', handleMouseMove)
    document.addEventListener('mouseup', handleMouseUp)
    event.preventDefault()
}

const handleMouseMove = (event: MouseEvent) => {
  if (!isDragging.value) return

  const deltaX = event.clientX - dragStart.value.x
  const deltaY = event.clientY - dragStart.value.y

  const angle = (rotation.value * Math.PI) / 180 // 角度转弧度
  const rotatedDeltaX = deltaX * Math.cos(angle) + deltaY * Math.sin(angle)
  const rotatedDeltaY = -deltaX * Math.sin(angle) + deltaY * Math.cos(angle)

  translateX.value = dragStart.value.translateX + rotatedDeltaX / scale.value
  translateY.value = dragStart.value.translateY + rotatedDeltaY / scale.value
}

const handleMouseUp = () => {
    isDragging.value = false
    document.removeEventListener('mousemove', handleMouseMove)
    document.removeEventListener('mouseup', handleMouseUp)
}

// 图片事件处理
const handleImageError = (event: Event) => {
    emit('imageError', event)
}

const handleImageLoad = (event: Event) => {
    emit('imageLoad', event)
}

// 监听图片URL变化，重置变换
watch(() => props.imageUrl, () => {
    resetTransform()
})

// 清理事件监听器
onUnmounted(() => {
    document.removeEventListener('mousemove', handleMouseMove)
    document.removeEventListener('mouseup', handleMouseUp)
})
</script>

<style lang="scss" scoped>
.image-viewer {
    width: 100%;
    height: 100%;
    display: flex;
    flex-direction: column;
    position: relative;
}

.image-container {
    flex: 1;
    display: flex;
    align-items: center;
    justify-content: center;
    overflow: hidden;
    position: relative;
    background: var(--el-bg-color-page);
    border-radius: 8px;
    user-select: none;

    .viewer-image {
        max-width: 100%;
        max-height: 100%;
        object-fit: contain;
        border-radius: 8px;
        box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
    }

    .no-image {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        color: #909399;
        font-size: 16px;

        .no-image-icon {
            font-size: 64px;
            margin-bottom: 16px;
        }
    }
}

.image-controls {
    position: absolute;
    bottom: 16px;
    left: 50%;
    transform: translateX(-50%);
    display: flex;
    gap: 12px;
    background: rgba(255, 255, 255, 0.9);
    backdrop-filter: blur(8px);
    padding: 8px 12px;
    border-radius: 24px;
    box-shadow: 0 4px 16px rgba(0, 0, 0, 0.1);
    border: 1px solid rgba(255, 255, 255, 0.2);

    .control-group {
        .el-button {
            border-radius: 6px;
            
            &:hover {
                background-color: #409eff;
                border-color: #409eff;
                color: #fff;
            }
        }
    }
}
</style>
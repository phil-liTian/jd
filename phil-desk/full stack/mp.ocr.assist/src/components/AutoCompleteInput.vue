<template>
  <div class="autocomplete-wrapper" ref="wrapperRef">
    <el-input
      v-model="inputValue"
      :placeholder="placeholder"
      :clearable="clearable"
      :disabled="disabled"
      @input="handleInput"
      @focus="handleFocus"
      @blur="handleBlur"
      @keydown="handleKeydown"
      class="form-input"
      ref="inputRef"
    />
    
    <!-- 下拉建议列表 -->
    <div
      v-if="showSuggestions && filteredSuggestions.length > 0"
      class="suggestions-dropdown"
      :style="dropdownStyle"
    >
      <div
        v-for="(suggestion, index) in filteredSuggestions"
        :key="index"
        :class="[
          'suggestion-item',
          { 'suggestion-item--active': index === activeIndex }
        ]"
        @mousedown.prevent="selectSuggestion(suggestion)"
        @mouseenter="activeIndex = index"
      >
        <span class="suggestion-text" v-html="highlightMatch(suggestion)"></span>
        <el-icon class="suggestion-icon" @click.stop="removeSuggestion(suggestion)">
          <Close />
        </el-icon>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, nextTick, onMounted, onUnmounted, watch } from 'vue'
import { Close } from '@element-plus/icons-vue'
import PinyinMatch from 'pinyin-match'

interface Props {
  modelValue: string
  placeholder?: string
  clearable?: boolean
  disabled?: boolean
  storageKey: string // 用于区分不同字段的存储键
  maxSuggestions?: number // 最大建议数量
}

interface Emits {
  (e: 'update:modelValue', value: string): void
  (e: 'change', value: string): void
}

const props = withDefaults(defineProps<Props>(), {
  placeholder: '请输入',
  clearable: true,
  disabled: false,
  maxSuggestions: 10
})

const emit = defineEmits<Emits>()

// 组件引用
const wrapperRef = ref<HTMLElement>()
const inputRef = ref()

// 响应式数据
const inputValue = ref(props.modelValue)
const showSuggestions = ref(false)
const activeIndex = ref(-1)
const suggestions = ref<string[]>([])

// 匹配函数：支持模糊匹配和拼音匹配
const matchItem = (item: string, query: string): boolean => {
  if (item === query) return false
  
  const lowerQuery = query.toLowerCase().trim()
  const lowerItem = item.toLowerCase()
  
  // 1. 模糊匹配（原有功能）
  if (lowerItem.includes(lowerQuery)) {
    return true
  }
  
  // 2. 拼音匹配
  try {
    const matchResult = PinyinMatch.match(item, query)
    if (matchResult !== false) {
      return true
    }
  } catch (error) {
    // 如果拼音匹配出错，继续使用模糊匹配
    console.warn('拼音匹配失败:', error)
  }
  
  return false
}

// 计算属性
const filteredSuggestions = computed(() => {
  if (!inputValue.value.trim()) return []
  
  const query = inputValue.value.trim()
  return suggestions.value
    .filter(item => matchItem(item, query))
    .slice(0, props.maxSuggestions)
})

// 当有匹配结果且下拉框展示时，默认高亮第一个
watch(filteredSuggestions, (newList) => {
  if (showSuggestions.value && newList.length > 0) {
    activeIndex.value = 0
  } else {
    activeIndex.value = -1
  }
})

const dropdownStyle = computed(() => {
  return {
    minWidth: wrapperRef.value ? `${wrapperRef.value.offsetWidth}px` : '200px'
  }
})

// 本地存储管理
const loadSuggestions = () => {
  try {
    const stored = localStorage.getItem(`autocomplete_${props.storageKey}`)
    if (stored) {
      suggestions.value = JSON.parse(stored)
    }
  } catch (error) {
    console.warn('加载历史记录失败:', error)
    suggestions.value = []
  }
}

const saveSuggestion = (value: string) => {
  if (!value.trim()) return
  
  const trimmedValue = value.trim()
  
  // 移除已存在的相同项
  suggestions.value = suggestions.value.filter(item => item !== trimmedValue)
  
  // 添加到开头
  suggestions.value.unshift(trimmedValue)
  
  // 限制最大数量
  if (suggestions.value.length > 50) {
    suggestions.value = suggestions.value.slice(0, 50)
  }
  
  // 保存到本地存储
  try {
    localStorage.setItem(`autocomplete_${props.storageKey}`, JSON.stringify(suggestions.value))
  } catch (error) {
    console.warn('保存历史记录失败:', error)
  }
}

const removeSuggestion = (value: string) => {
  suggestions.value = suggestions.value.filter(item => item !== value)
  try {
    localStorage.setItem(`autocomplete_${props.storageKey}`, JSON.stringify(suggestions.value))
  } catch (error) {
    console.warn('删除历史记录失败:', error)
  }
}

// 事件处理
const handleInput = (value: string) => {
  inputValue.value = value
  emit('update:modelValue', value)
  emit('change', value)
  
  showSuggestions.value = true
}

const handleFocus = () => {
  if (filteredSuggestions.value.length > 0) {
    showSuggestions.value = true
  }
}

const handleBlur = () => {
  // 延迟隐藏，以便点击建议项时能正常触发
  setTimeout(() => {
    showSuggestions.value = false
    activeIndex.value = -1
    
    // 保存当前输入值到历史记录
    if (inputValue.value.trim()) {
      saveSuggestion(inputValue.value)
    }
  }, 200)
}

const handleKeydown = (event: KeyboardEvent) => {
  if (!showSuggestions.value || filteredSuggestions.value.length === 0) return
  
  switch (event.key) {
    case 'ArrowDown':
      event.preventDefault()
      activeIndex.value = Math.min(activeIndex.value + 1, filteredSuggestions.value.length - 1)
      break
    case 'ArrowUp':
      event.preventDefault()
      activeIndex.value = Math.max(activeIndex.value - 1, -1)
      break
    case 'Enter':
      event.preventDefault()
      if (activeIndex.value >= 0) {
        selectSuggestion(filteredSuggestions.value[activeIndex.value])
      }
      break
    case 'Escape':
      showSuggestions.value = false
      activeIndex.value = -1
      break
  }
}

const selectSuggestion = (suggestion: string) => {
  inputValue.value = suggestion
  emit('update:modelValue', suggestion)
  emit('change', suggestion)
  showSuggestions.value = false
  activeIndex.value = -1
  
  // 将选中的项移到最前面
  saveSuggestion(suggestion)
  
  nextTick(() => {
    inputRef.value?.focus()
  })
}

const highlightMatch = (text: string) => {
  if (!inputValue.value.trim()) return text
  
  const query = inputValue.value.trim()
  let highlightedText = text
  
  // 1. 优先尝试拼音匹配高亮
  try {
    const pinyinMatchResult = PinyinMatch.match(text, query)
    if (pinyinMatchResult !== false && Array.isArray(pinyinMatchResult)) {
      const [start, end] = pinyinMatchResult
      const matchedText = text.substring(start, end + 1)
      const beforeMatch = text.substring(0, start)
      const afterMatch = text.substring(end + 1)
      highlightedText = `${beforeMatch}<mark>${matchedText}</mark>${afterMatch}`
      return highlightedText
    }
  } catch (error) {
    // 拼音匹配失败，使用模糊匹配
  }
  
  // 2. 模糊匹配高亮（原有功能）
  const lowerQuery = query.toLowerCase()
  const lowerText = text.toLowerCase()
  const index = lowerText.indexOf(lowerQuery)
  
  if (index !== -1) {
    const beforeMatch = text.substring(0, index)
    const matchedText = text.substring(index, index + query.length)
    const afterMatch = text.substring(index + query.length)
    highlightedText = `${beforeMatch}<mark>${matchedText}</mark>${afterMatch}`
  }
  
  return highlightedText
}

// 点击外部关闭下拉
const handleClickOutside = (event: Event) => {
  if (wrapperRef.value && !wrapperRef.value.contains(event.target as Node)) {
    showSuggestions.value = false
    activeIndex.value = -1
  }
}

// 监听 modelValue 变化
const updateInputValue = (newValue: string) => {
  inputValue.value = newValue
}

// 监听 props.modelValue 变化
watch(() => props.modelValue, (newValue) => {
  if (newValue !== inputValue.value) {
    inputValue.value = newValue
  }
})

// 生命周期
onMounted(() => {
  loadSuggestions()
  document.addEventListener('click', handleClickOutside)
  
  // 初始化输入值
  if (props.modelValue !== inputValue.value) {
    updateInputValue(props.modelValue)
  }
})

onUnmounted(() => {
  document.removeEventListener('click', handleClickOutside)
})

// 暴露方法给父组件
defineExpose({
  focus: () => inputRef.value?.focus(),
  blur: () => inputRef.value?.blur(),
  clearHistory: () => {
    suggestions.value = []
    localStorage.removeItem(`autocomplete_${props.storageKey}`)
  }
})
</script>

<style lang="scss" scoped>
.autocomplete-wrapper {
  position: relative;
  width: 100%;
}

.form-input {
  width: 100%;
  
  :deep(.el-input__wrapper) {
    border-radius: 10px;
    height: 44px;
    padding: 0 16px;
    transition: all 0.25s cubic-bezier(0.4, 0, 0.2, 1);
    box-shadow: 0 1px 3px rgba(0, 0, 0, 0.04);
    border: 1px solid var(--el-border-color-light);

    &.is-focus {
      border-color: var(--el-color-primary);
      box-shadow: 0 0 0 2px rgba(var(--el-color-primary-rgb), 0.1);
    }
  }
}

.suggestions-dropdown {
  position: absolute;
  top: 100%;
  left: 0;
  right: 0;
  z-index: 1000;
  background: white;
  border: 1px solid var(--el-border-color-light);
  border-radius: 8px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  max-height: 200px;
  overflow-y: auto;
  margin-top: 4px;

  .suggestion-item {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 8px 12px;
    cursor: pointer;
    transition: background-color 0.2s;
    border-bottom: 1px solid var(--el-border-color-lighter);

    &:last-child {
      border-bottom: none;
    }

    &:hover,
    &--active {
      background-color: var(--el-color-primary-light-9);
    }

    .suggestion-text {
      flex: 1;
      font-size: 14px;
      color: var(--el-text-color-regular);

      :deep(mark) {
        background-color: var(--el-color-primary-light-7);
        color: var(--el-color-primary);
        padding: 0 2px;
        border-radius: 2px;
      }
    }

    .suggestion-icon {
      margin-left: 8px;
      color: var(--el-text-color-placeholder);
      font-size: 14px;
      opacity: 0;
      transition: opacity 0.2s;

      &:hover {
        color: var(--el-color-danger);
      }
    }

    &:hover .suggestion-icon {
      opacity: 1;
    }
  }
}
</style>
<template>
  <div class="filter-string" v-if="showrow && !['EMPTY', 'NOT_EMPTY'].includes(showrow.operator)">
    <!-- 等于 不等于 包含 不包含 -->
    <el-autocomplete
      v-if="['EQ', 'NOT_EQUALS', 'LIKE', 'NOT_LIKE'].includes(showrow.operator)"
      ref="singleAutocompleteRef"
      v-model="showrow.showValues[0]"
      :disabled="isDisabled"
      :fetch-suggestions="querySearch"
      clearable
      placeholder="请输入内容"
      @select="handleSelect"
    />
    <!-- 在集合中 不在集合中 -->
    <div class="multiple-list" v-if="['IN', 'NIN'].includes(showrow.operator)">
      <ul>
        <li v-for="(item, index) in showrow.showValues">
          {{ item }}
          <span v-if="!isDisabled" @click="del(index)">删除</span>
        </li>
      </ul>
      <el-autocomplete ref="multipleAutocompleteRef" v-model="multipleVal" :disabled="isDisabled" :fetch-suggestions="querySearch" clearable placeholder="请输入内容" @select="handleMultipleSelect" />
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, nextTick } from 'vue'
import { getLocalesKey } from '@/i18n'
import { getFieldEnum } from '@/api/operation/equity'

const props = defineProps<{
  row?: any
  isDisabled?: any
}>()
const emit = defineEmits(['changeitem'])
let showrow = props.row
if (!showrow.showValues) {
  showrow.showValues = []
}

const multipleVal = ref('')
const enumOptions = ref<{ value: string; label: string }[]>([])
const singleAutocompleteRef = ref()
const multipleAutocompleteRef = ref()

const del = (idx: number) => {
  showrow.showValues.splice(idx, 1)
  showrow.values.splice(idx, 1)
}

// 初始化加载枚举数据
const loadEnumData = async () => {
  try {
    if (!showrow.id) {
      console.warn('缺少字段ID，无法加载枚举数据')
      return
    }

    const params = {
      fieldId: showrow.id
    }

    const res = await getFieldEnum(params)

    // 处理返回的数据结构
    let data = []
    if (Array.isArray(res)) {
      data = res
    } else if (res && typeof res === 'object') {
      // 如果是对象，可能是 {data: [...]} 或其他结构
      data = res.data.enumItems
    }

    // 转换为统一的格式
    if (Array.isArray(data)) {
      enumOptions.value = data.map((item: any) => ({
        label: item.enumKey,
        value: item.displayName[getLocalesKey()]
      }))
    }
    showrow.showValues = showrow.values.map((x) => {
      const findItem = enumOptions.value.find((c) => c.label == x || c.value == x)
      return findItem?.value
    })
    showrow.values = showrow.values.map((x) => {
      const findItem = enumOptions.value.find((c) => c.label == x || c.value == x)
      return findItem?.label
    })
  } catch (error) {
    console.error('加载枚举数据失败:', error)
    enumOptions.value = []
  }
}

// 本地搜索建议
const querySearch = (queryString: string, cb: any) => {
  if (!queryString) {
    // 如果输入为空，显示所有选项
    cb(enumOptions.value)
    return
  }

  // 根据输入过滤选项
  const results: { value: string; label: string }[] = enumOptions.value.filter((item) => item.value.toLowerCase().includes(queryString.toLowerCase()) || item.label.toLowerCase().includes(queryString.toLowerCase()))

  // 如果没有匹配结果，显示输入的查询字符串作为选项
  if (results.length === 0) {
    results.push({ value: queryString, label: queryString })
  }

  cb(results)
}

// 单选选择处理
const handleSelect = (item: any) => {
  showrow.showValues[0] = item.value
  showrow.values[0] = item.label
  // 失去焦点
  nextTick(() => {
    if (singleAutocompleteRef.value) {
      singleAutocompleteRef.value.blur()
    }
  })
}

// 多选选择处理
const handleMultipleSelect = (item: any) => {
  if (item.value && !showrow.values.includes(item.value)) {
    showrow.showValues.push(item.value)
    showrow.values.push(item.label)
    multipleVal.value = ''
    // 失去焦点
    nextTick(() => {
      if (multipleAutocompleteRef.value) {
        multipleAutocompleteRef.value.blur()
      }
    })
  }
}

onMounted(() => {
  loadEnumData()
})
</script>
<style lang="scss">
.filter-string {
  .operator {
    flex-shrink: 0;
  }
  .multiple-list {
    display: flex;
    ul {
      display: flex;
      align-items: center;
      flex-wrap: wrap;
      li {
        min-width: 90px;
        height: 27px;
        line-height: 25px;
        border-radius: 20px;
        background: #e9f3ff;
        border: 1px solid #cdd6e1;
        font-size: 14px;
        color: #666;
        position: relative;
        margin-right: 5px;
        margin-bottom: 5px;
        padding: 0 8px;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
        cursor: pointer;
        text-align: center;
        &:hover {
          span {
            display: flex;
          }
        }
        span {
          display: none;
          align-items: center;
          justify-content: center;
          position: absolute;
          top: 0;
          left: 0;
          width: 100%;
          height: 100%;
          line-height: 32px;
          border-radius: 30px;
          background: #929daa;
          border: 1px solid #929daa;
          color: #fff;
        }
      }
    }
  }
  .el-input,
  .el-autocomplete {
    flex-shrink: 0;
    width: 120px;
    height: 32px;
  }
}
</style>

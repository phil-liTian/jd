<!--
 * @Author: phil
 * @Date: 2025-05-23 15:41:45
-->
<template>
  <div :class="getWrapperClass">
    <div v-if="$slots.toolbar" class="jt-table-toolbar">
      <slot name="toolbar" />
    </div>

    <el-table v-bind="getBindValues">
      <el-table-column v-for="item in getBindValues.columns" :key="item.key" v-bind="item">
        <!-- 自定义插槽 -->
        <template #default="{ row }">
          <div v-if="item.prop === 'operate'" class="jt-operate flexCenter">
            <jt-button
              v-for="btn in row.showBtns ? item.btnList.filter((btn) => (row.showBtns || []).includes(btn.code)) : item.btnList"
              :key="btn.key"
              v-bind="btn"
              :type="btn.type || 'primary'"
              text
              @click="handleBtnClick(btn, row)"
            >
              {{ btn.label }}
            </jt-button>
          </div>
          <template v-else-if="item.type === 'slot'">
            <slot :name="`slot-${item.prop}`" :row="row" :item="item" />
          </template>
        </template>
      </el-table-column>
    </el-table>

    <!-- 分页器 -->
    <el-pagination v-if="getPaginationValues.total" v-bind="getPaginationValues" background />
  </div>
</template>

<script setup>
import { computed, onMounted, useAttrs } from 'vue'
import { ElTable } from 'element-plus'
import { basicProps } from './props'
import { usePagination } from './hooks/usePagination'
import { useColcumns } from './hooks/useColumns'
import { useDataSource } from './hooks/useDatasource'
import { useTableStyle } from './hooks/useTableStyle'
defineOptions({ name: 'JtTable' })
const emits = defineEmits(['btnClick', 'changePage', 'register', 'fetch-success', 'fetch-error'])
const props = defineProps(basicProps)
const getWrapperClass = computed(() => {
  return ['jt-table']
})

const innerPropsRef = ref({
  // maxHeight: 480,
})
const attrs = useAttrs()
// 处理样式
const getBindValues = computed(() => {
  let propsData = {
    ...attrs,
    ...props,
    ...innerPropsRef.value,
  }

  return propsData
})

// useTableStyle(innerPropsRef)

// 处理column数据
const { handleBtnClick } = useColcumns(getBindValues.value, emits)

// pagination
const { getPaginationValues, pageInfo, setPagination } = usePagination(getBindValues.value, emits)
// 处理数据
const { fetchData } = useDataSource({
  pageInfo,
  emits,
  innerPropsRef,
  setPagination,
  ...props,
})

// 向外暴露的方法
const tableAction = {
  fetchData,
}

defineExpose(tableAction)

onMounted(() => {
  if (props.api) {
    // 获取数据
    fetchData()
  }
  emits('register', tableAction)
})
</script>

<style scoped lang="scss">
.jt-table {
  position: relative;
  height: 100%;
  &-toolbar {
    margin-bottom: 10px;
  }
  .jt-operate {
    .jt-button {
      padding: 0;
    }
  }

  .el-table {
    border: 1px solid #dcdfe6;
  }

  .el-pagination {
    display: flex;
    justify-content: flex-end;
    margin-top: 20px;
    // position: absolute;
    // right: 10px;
  }
}
</style>

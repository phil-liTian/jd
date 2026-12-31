<template>
  <div class="pagination-container">
    <el-pagination
      v-model:current-page="currentPage"
      v-model:page-size="pageSize"
      v-bind="$attrs"
      :total="total"
      :layout="layout"
      hide-on-single-page
      :page-sizes="pageSizes"
      :background="background"
      @size-change="handleSizeChange"
      @current-change="handleCurrentChange"
    />
  </div>
</template>

<script lang="ts" setup>
import { computed, toRefs } from 'vue'

const emit = defineEmits<{
  (e: 'update:page', data: any): void
  (e: 'update:limit', data: any): void
  (e: 'pagination', data: any): void
}>()

interface Props {
  page: number
  limit: number
  total?: number
  pageSizes?: number[]
  layout?: string
  background?: boolean
  autoScroll?: boolean
  hidden?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  page: 1,
  limit: 10,
  total: 0,
  pageSizes: () => [5, 10, 15, 20, 30, 50],
  layout: 'total, sizes, prev, pager, next, jumper',
  background: true,
  autoScroll: true,
  hidden: false
})
const currentPage = computed({
  get() {
    return props.page
  },
  set(value) {
    emit('update:page', value)
  }
})

const pageSize = computed({
  get() {
    return props.limit
  },
  set(value) {
    emit('update:limit', value)
  }
})

const { total, pageSizes, layout, background } = toRefs(props)

const handleSizeChange = (value: number) => {
  emit('pagination', { page: currentPage.value, limit: value })
}

const handleCurrentChange = (value: number) => {
  emit('pagination', { page: value, limit: pageSize.value })
}
</script>

<style lang="scss" scoped>
.pagination-container {
  overflow-x: auto;
}
</style>

/*
 * @Author: phil
 * @Date: 2025-05-23 10:15:38
 */
import { ref, computed } from 'vue'

export function usePagination (props, emits) {
  const { layout, pageSizes, total, pageSize, current } = props
  const pageInfo = ref({ pageSize, pageIndex: current, total })

  const onSizeChange = (pageSize) => {
    pageInfo.value.pageSize = pageSize
    onChange()
  }

  const onCurrentChange = (current) => {
    pageInfo.value.pageIndex = current
    onChange()
  }

  const onChange = () => {
    emits('changePage', pageInfo)
  }

  const setPagination = (info: Partial<typeof pageInfo>) => {
    pageInfo.value = { ...pageInfo.value, ...info }
  }

  const getPaginationValues = computed(() => {
    return {
      ...pageInfo.value,
      layout,
      pageSizes,
      onSizeChange: onSizeChange,
      onCurrentChange: onCurrentChange,
    }
  })

  return {
    getPaginationValues,
    pageInfo,
    setPagination,
  }
}

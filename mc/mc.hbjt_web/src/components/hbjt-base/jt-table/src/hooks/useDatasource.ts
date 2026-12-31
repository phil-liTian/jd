/*
 * @Author: phil
 * @Date: 2025-05-23 10:15:38
 */
import { isFunction } from 'lodash'
export const useDataSource = ({ pageInfo, transformDataSource, transformParams, api, emits, innerPropsRef, setPagination, data }) => {
  const fetchData = async () => {
    if (!api || !isFunction(api)) return

    try {
      let params = { ...(pageInfo.value || {}) }
      Reflect.deleteProperty(params, 'total')

      // 可动态处理入参
      if (isFunction(transformParams)) {
        params = Object.assign(params, transformParams(params))
      }

      const res = await api(params)
      const list = res?.data || res || []
      setPagination({ total: res?.totalCount || res?.TotalCount || 0 })
      const result = isFunction(transformDataSource) ? transformDataSource(list) : list

      emits('fetch-success', result)
      if (!data?.length) innerPropsRef.value.data = result || []
      return result
    } catch (error) {
      emits('fetch-error', error)
      console.log('error', error)
    }
  }

  watch([() => pageInfo.value.pageIndex, () => pageInfo.value.pageSize], () => {
    fetchData()
  })

  return { fetchData }
}

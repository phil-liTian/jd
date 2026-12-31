import useGlobalStore from '@/stores/global'

// 销控权限校验
export default function checkPermissionXK(value: any): boolean {
  const globalStore = useGlobalStore()
  const { maintDict } = globalStore
  if (typeof value === 'string') {
    return maintDict ? maintDict[value] === 1 : true
  } else {
    return maintDict ? value.every((item) => maintDict[item] === 1) : true
  }
}

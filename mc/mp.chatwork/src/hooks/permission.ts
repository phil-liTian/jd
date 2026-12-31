/**
* @describe:
* @user: holmes
* @date: 2025/06/06 17:48:46
* @params:
* @return:
*/
import checkPermission from '@/utils/permission'
export function usePermission (roleList: string[]) {
  const hasPermissionMap = reactive<Record<string, boolean>>({})
   roleList.forEach(n => {
    hasPermissionMap[n] = checkPermission(n)
  })
  return {
    hasPermissionMap
  }
}

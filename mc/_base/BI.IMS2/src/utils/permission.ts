import useGlobalStore from '@/stores/global'
import permission from '@/utils/permission_config'

export default function checkPermission(value: any): boolean {
  if (value) {
    const globalStore = useGlobalStore()
    const roles = globalStore?.permissions?.permissions || []
    const globalAdmin = globalStore?.permissions?.globalAdmin || false
    const authInfo = globalStore?.baseInfo?.authInfo || []
    const project = globalStore?.baseInfo?.project || {}
    if (globalAdmin) return true
    if (authInfo?.projectIDs?.length && !authInfo?.projectIDs?.includes(-1)) {
      if (!authInfo?.projectIDs?.includes(project?.projectID)) {
        return false
      }
    }
    const permissionRoles = permission[value].value
    const hasPermission = roles.some((role: RolesInfo) => {
      return permissionRoles === role
    })
    return hasPermission
  } else {
    return false
  }
}

import Vue from 'vue'
import store from '@/store'

/**
 * @param {Array} value
 * @returns {Boolean}
 * @example see @/views/permission/directive.vue
 */
export default function checkPermission (value) {
  console.log("--------------------权限点：", value)
  if (value && value.length > 0) {
    const roles = store.getters && store.getters.roles
    console.log("-----权限点：", value, "--------------------拥有权限：", roles)
    const permissionRoles = value

    const hasPermission = roles.some(role => {
      return permissionRoles == role.Name
    })

    if (!hasPermission) {
      console.log("false-----权限点：", value, "--------------------拥有权限：", roles)
      return false
    }
      console.log("true-----权限点：", value, "--------------------拥有权限：", roles)
    return true
  } else {
    console.log("else-----权限点：", value, "--------------------拥有权限：", roles)
    console.error(`need roles! Like v-permission="['admin','editor']"`)
    return false
  }
}
Vue.prototype.checkPermission = checkPermission

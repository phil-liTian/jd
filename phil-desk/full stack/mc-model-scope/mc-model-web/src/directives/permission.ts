/*
 * @Author: phil
 * @Date: 2026-08-12 15:12:15
 */
import type { Directive } from 'vue';
import { useUserStore } from '@s/modules/user';

export const permission: Directive = {
  mounted(el, binding) {
    const value = binding.value;
    if (value) {
      const userStore = useUserStore();
      if (userStore.permissionFallback) return;

      const { iPermissions } = userStore;
      const hasPermission = iPermissions.some((role: any) => role.Name === value);
      if (!hasPermission) {
        el.parentNode?.removeChild(el);
      }
    }
  },
};

export default permission;

import { DirectiveBinding } from 'vue';
import { usePemStore } from '@/store/perms'

export const Permission =  {
  mounted(el: HTMLElement, binding: DirectiveBinding<string[]>) {
    const { value } = binding;
    const perms = usePemStore().pem;
    if (value && Array.isArray(value) && value.length > 0) {
      const permissions = value;
      // console.log('权限' + permissions);
      let hasPermission = false;

      if (perms.includes('*')) {
        hasPermission = true;
      } else {
        hasPermission = perms.some((perm) => permissions.includes(perm));
      }

      if (!hasPermission) {
        el.parentNode?.removeChild(el);
      }
    } else {
      throw new Error('need perms! Like v-permission="[\'GET /aaa\',\'POST /bbb\']"');
    }
  },
};
export const checkPermission = (value: string[]) => {
  if (value && value instanceof Array && value.length > 0) {
    const perms = usePemStore().pem
    const permissions = value
    let hasPermission = false

    if (perms.indexOf('*') >= 0) {
      hasPermission = true
    } else {
      hasPermission = perms.some(perm => {
        return permissions.includes(perm)
      })
    }

    if (!hasPermission) {
      return false
    }
    return true
  } else {
    console.error('need perms! Like v-permission="[\'GET /aaa\',\'POST /bbb\']"')
    return false
  }
}

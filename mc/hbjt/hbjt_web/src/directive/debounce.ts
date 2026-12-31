import { Directive, DirectiveBinding } from 'vue';

export const Debounce: Directive = {
  mounted(el: HTMLElement, binding: DirectiveBinding) {
    el.addEventListener('click', () => {
      if (!el.disabled) {
        el.disabled = true; // 只aria-disabled生效，element-plus样式没生效
        setTimeout(() => {
          el.disabled = false;
        }, binding.value || 3 * 1000);
      }
    });
  },
};

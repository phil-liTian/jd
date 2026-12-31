/*
 * @Author: phil
 * @Date: 2025-10-16 14:19:06
 */
export const createPlaceholderMessage = (component: string) => {
  if (component.includes('input')) {
    return '请输入';
  }

  if (component.includes('picker')) {
    return '请选择';
  }

  if (component === 'select') {
    return '请选择';
  }

  return '';
};

/*
 * @Author: phil
 * @Date: 2025-12-05 13:56:03
 */
import { computed } from 'vue';
import { formatImgUrl } from '@/utils/common';
import config from '@/utils/config';

export function useMenu(emits) {
  const formatimg = (value: string, width: number = 100, height: number = 100) => {
    return formatImgUrl(value, width, height);
  };

  const homeUrl = computed(() => {
    return config.local;
  });

  const handleMenuItemClick = subitem => {
    console.log('subitem', subitem);

    if (!subitem) return;

    const path = '/' + subitem.url.split('/').slice(5).join('/');

    emits('menuClick', { path });
  };

  return {
    formatimg,
    homeUrl,
    handleMenuItemClick,
  };
}

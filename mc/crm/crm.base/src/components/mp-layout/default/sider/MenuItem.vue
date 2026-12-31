<!--
 * @Author: phil
 * @Date: 2025-12-05 16:05:38
-->
<template>
  <div :class="`${prefixCls}-menu-item`">
    <span
      v-if="isInternal"
      @click="handleMenuItemClick(menuItem)"
    >
      {{ menuItem.name }}
    </span>

    <a
      :href="linkHandler(menuItem.url)"
      :target="TargetOption[menuItem.target]"
      v-else
      >{{ menuItem.name }}
    </a>
  </div>
</template>

<script setup>
  import { propTypes } from '@/utils/propTypes';
  import { computed, defineProps } from 'vue';
  import { useMenu } from '../../hooks/useMenu';
  const props = defineProps({
    prefixCls: propTypes.string,
    menuItem: propTypes.object.def({}),
    menuIdentify: propTypes.string,
  });
  const emits = defineEmits(['menuClick']);
  const { handleMenuItemClick } = useMenu(emits);

  const TargetOption = { 1: '_self', 2: '_blank' };

  const get = key => {
    return localStorage.getItem(key) ? JSON.parse(localStorage.getItem(key) || '') : '';
  };

  const isInternal = computed(() => {
    const { url } = props.menuItem;

    return url?.includes(props.menuIdentify);
  });

  const mallId = computed(() => {
    const _match = location.search.match(/mallId=(\d+)/);
    // 风控站点 用的projectId关键字
    const _match2 = location.search.match(/projectId=(\d+)/);
    const match = _match || _match2;

    return match ? match[1] : get('mallId') || null;
  });

  const orgId = computed(() => {
    const _match = location.search.match(/orgId=(\d+)/);
    return _match ? _match[1] : get('orgId') || null;
  });

  const linkHandler = computed(() => {
    return url => {
      if (!url) {
        return '';
      }
      if (url.startsWith('//')) {
        url = `${location.protocol}${url}`;
      }
      if (!/^https?:\/\//.test(url)) {
        url = `${location.protocol}//${url}`;
      }

      if (url.includes('{mallID}') && mallId.value) {
        url = url.replace('{mallID}', mallId.value);
      }

      if (url.includes('{mgroupID}') && orgId.value) {
        url = url.replace('{mgroupID}', orgId.value);
      }

      return url;
    };
  });
</script>

<style scoped lang="less">
  @import '@/design/var/index.less';
  @prefix-cls: ~'@{namespace}-layout-menu';
  .@{prefix-cls} {
    &-menu-item {
      width: 100%;
      a {
        text-decoration: none;
        color: inherit;
      }

      a,
      span {
        display: inline-block;
        width: 100%;
        height: 100%;
      }
    }
  }
</style>

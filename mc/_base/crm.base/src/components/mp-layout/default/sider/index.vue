<!--
 * @Author: phil
 * @Date: 2025-12-03 15:03:30
-->
<template>
  <el-aside :width="open ? '240px' : isOne ? '0' : '90px'">
    <div :class="getClass">
      <!-- 商场层有两级菜单 -->
      <Single
        :menuConfig="menuConfig"
        :menuIdentify="menuIdentify"
        :prefixCls="prefixCls"
        @menuClick="emits('menuClick', $event)"
        v-if="isOne"
      />

      <Double
        :menuConfig="menuConfig"
        :menuIdentify="menuIdentify"
        :prefixCls="prefixCls"
        @toggle="handleToggle"
        v-else
      />
    </div>
  </el-aside>
</template>

<script setup lang="ts">
  import { propTypes } from '@/utils/propTypes';
  import { useDesign } from '@hooks/web/useDesign';
  import { computed, defineProps } from 'vue';
  import Single from './Single.vue';
  import Double from './Double.vue';

  const props = defineProps({
    menuConfig: propTypes.object.def({}),
    open: propTypes.bool.def(true),
    menuIdentify: propTypes.string, // 站点标识
  });
  const emits = defineEmits(['toggle', 'menuClick']);
  const { prefixCls } = useDesign('layout-menu');

  const isOne = computed(() => {
    return props.menuConfig.sysMenuType === 1;
  });

  const getClass = computed(() => {
    return [prefixCls, isOne.value ? `${prefixCls}-one` : ''];
  });

  const handleToggle = flag => {
    emits('toggle', flag);
  };
</script>

<style lang="less">
  @import '@/design/var/index.less';
  @prefix-cls: ~'@{namespace}-layout-menu';

  .el-aside {
    transition: width 0.3s;
  }

  .@{prefix-cls} {
    height: 100%;
  }
</style>

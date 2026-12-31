<!--
 * @Author: phil
 * @Date: 2025-12-03 15:05:24
-->
<template>
  <el-header :class="`${prefixCls}`">
    <span
      @click="handleToggle"
      :class="['iconfont', open ? 'icon-toggleleft' : 'icon-toggleright']"
    ></span>

    <div :class="`${prefixCls}-right`">
      <User v-bind="props" />
    </div>
  </el-header>
</template>

<script setup>
  import { propTypes } from '@/utils/propTypes';
  import { useDesign } from '@hooks/web/useDesign';
  import { computed } from 'vue';
  import User from './User.vue';
  const { prefixCls } = useDesign('header');
  const props = defineProps({
    collapsed: propTypes.bool.def(false),
    userInfo: propTypes.object.def({}),
    passwordUrl: propTypes.string,
    signoutUrl: propTypes.string,
  });
  const emits = defineEmits(['update:collapsed']);

  const open = computed({
    get() {
      return !props.collapsed;
    },
    set(val) {
      emits('update:collapsed', !val);
    },
  });

  const handleToggle = () => {
    open.value = !open.value;
    console.log('collapsed', open.value);
  };
</script>

<style lang="less">
  @import '@/design/var/index.less';
  @prefix-cls: ~'@{namespace}-layout-menu';
  .el-header {
    display: flex;
    align-items: center;
    padding: 0;
    background-color: #fff;
    padding-left: 20px;
    .iconfont {
      font-size: 22px;
      cursor: pointer;
    }
  }

  .jd-header {
    padding-right: 10px;
    &-right {
      display: flex;
      flex: 1;
    }
  }
</style>

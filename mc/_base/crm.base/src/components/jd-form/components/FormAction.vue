<!--
 * @Author: phil
 * @Date: 2025-10-16 11:51:26
-->
<template>
  <el-col
    :class="prefixCls"
    v-bind="actionColOpt"
    v-if="showActionButtonGroup"
  >
    <slot name="resetBefore"></slot>

    <jd-button
      v-if="showResetButton"
      v-bind="resetButtonOptions"
      @click="resetAction"
      >{{ resetButtonTxt }}</jd-button
    >

    <slot name="submitBefore"></slot>

    <jd-button
      v-if="showSubmitButton"
      v-bind="submitButtonOptions"
      @click="submitAction"
    >
      <!-- :icon="showSearchIcon ? Search : ''" -->
      {{ submitButtonTxt }}</jd-button
    >

    <!-- 查询表单 -->
    <jd-button
      class="search-btn"
      v-if="type === 'search'"
      v-bind="searchButtonOptions"
      @click="searchAction"
    >
      <el-icon v-if="showSearchIcon"> <Search /> </el-icon>
      {{ searchButtonTxt }}</jd-button
    >

    <slot name="advanceBefore"></slot>
    <!-- TODO: 增加一个 折叠效果 -->
  </el-col>
</template>

<script setup lang="ts">
  import { propTypes } from '@utils/propTypes';
  import { Search } from '@element-plus/icons-vue';
  import jdButton from '@c/jd-button/BasicButton.vue';
  import { useFormContext } from '../hooks/useFormContext';
  import { computed } from 'vue';
  import { useDesign } from '@hooks/web/useDesign';
  import type { ColProps } from 'element-plus';
  import type { PropType } from 'vue';

  const { prefixCls } = useDesign('form-action');

  defineOptions({ inheritAttrs: false });

  const props = defineProps({
    showActionButtonGroup: propTypes.bool.def(true),
    showResetButton: propTypes.bool.def(true),
    showSubmitButton: propTypes.bool.def(true),
    resetButtonTxt: propTypes.string.def('重置'),
    submitButtonTxt: propTypes.string.def('提交'),
    type: propTypes.string.def('default'),
    searchButtonTxt: propTypes.string.def('搜索'),
    showSearchIcon: propTypes.bool.def(true),
    resetButtonOptions: {
      type: Object,
      default: () => ({
        type: 'default',
      }),
    },
    submitButtonOptions: {
      type: Object,
      default: () => ({
        type: 'primary',
      }),
    },
    searchButtonOptions: {
      type: Object,
      default: () => ({
        type: '',
        round: true,
      }),
    },
    actionColOptions: {
      type: Object as PropType<Partial<ColProps>>,
      default: () => ({
        style: { textAlign: 'right' },
      }),
    },
  });

  const { resetAction, submitAction, searchAction } = useFormContext();

  const actionColOpt = computed(() => {
    const { actionColOptions } = props;
    const _actionColOpt = {
      style: { textAlign: 'right' },

      ...actionColOptions,
    };

    return _actionColOpt;
  });
</script>

<style lang="less">
  @import '@/design/var/index.less';

  @prefix-cls: ~'@{namespace}-form-action';
  .@{prefix-cls} {
    margin-top: 4px;

    .search-btn {
      .el-icon {
        margin-right: 6px;
      }
    }
  }
</style>

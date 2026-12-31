<!--
 * @Author: phil
 * @Date: 2025-12-23 17:16:50
-->
<template>
  <el-pagination
    :class="`${prefixCls}`"
    @current-change="handleCurrentChange"
    @size-change="handleSizeChange"
  >
  </el-pagination>
</template>

<script setup>
  import { useDesign } from '@/hooks/web/useDesign';
  const { prefixCls } = useDesign('table-pagination');

  const emits = defineEmits(['update:pagination']);
  const handleCurrentChange = current => {
    // setPagination({ current });

    emits('update:pagination', { current });
  };

  const handleSizeChange = pageSize => {
    // setPagination({ pageSize });
    emits('update:pagination', { pageSize });
  };
</script>

<style lang="less">
  @import '@/design/var/index.less';
  @prefix-cls: ~'@{namespace}-table-pagination';

  .@{prefix-cls} {
    position: absolute;
    right: 20px;
    margin: 10px 0;
  }
</style>

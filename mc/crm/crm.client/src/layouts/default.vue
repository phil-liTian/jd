<script setup lang="ts">
defineOptions({
  name: 'DefaultLayout'
})
</script>

<template>
  <!-- 菜单/头部已由 App 层 BaseLayout 承接，此处只透传页面 -->
  <router-view />
</template>

<!-- 全局表格样式 -->
<style lang="scss">
/* 全局表格容器样式，适用于所有页面 */
.page-main {
  .table-section {
    padding: 16px;
  }

  .search-section {
    padding: 16px;
  }

  .action-section {
    padding: 0 16px;
  }

  .pagination-section {
    padding: 0 16px;
  }
}

.page-container {
  display: flex;
  height: calc(100vh - 120px);
}

.left-panel {
  width: 250px;
  background: #fff;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.tree-header {
  padding: 16px;
  border-bottom: 1px solid #f0f0f0;
  background: #fafafa;
  h3 {
    margin: 0;
    font-size: 16px;
    font-weight: 600;
    color: #333;
  }
}

.tree-container {
  flex: 1;
  padding: 16px;
  overflow-y: auto;
  .tree-node {
    display: flex;
    align-items: center;
    gap: 8px;
  }
  .node-icon {
    font-size: 16px;
    color: #666;
  }
  .node-label {
    font-size: 14px;
  }

  .el-tree-node__content {
    height: 36px;
    padding: 0 8px;
    &:hover {
      background-color: #f5f7fa;
    }
  }

  .el-tree-node.is-current > .el-tree-node__content {
    color: #1890ff;
  }
}

.right-panel {
  flex: 1;
  min-width: 0;
}

.right-panel-empty {
  flex: 1;
  background: #fff;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  .empty-content {
    text-align: center;
    color: #999;
  }
  .empty-icon {
    font-size: 64px;
    color: #ddd;
    margin-bottom: 16px;
  }
  .empty-text {
    font-size: 16px;
    margin: 0 0 8px 0;
    color: #666;
  }
  .empty-desc {
    font-size: 14px;
    margin: 0;
    color: #999;
  }
}
</style>

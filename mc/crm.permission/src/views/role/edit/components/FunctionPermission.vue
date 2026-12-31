<template>
  <div class="function-tree">
    <div class="title">功能权限</div>

    <div class="function-table">
      <div class="table-header">
        <span> <el-checkbox /> 功能名称</span>
        <span>操作权限</span>
      </div>
      <el-tree
        ref="treeRef"
        :data="data"
        :props="{ label: 'label', children: 'children' }"
        show-checkbox
        node-key="id"
        default-expand-all
        :check-on-click-node="false"
        @node-click="handleNodeClick"
      >
        <!-- 自定义节点内容的插槽 -->
        <template #default="{ node }">
          <!-- 左边：功能名称（和Tree自带的复选框联动） -->
          <span class="function-name">{{ node.label }}</span>

          <!-- 右边：操作权限的多个复选框 -->
          <div class="permission-group" v-if="node.data.permissions" @click.stop>
            <el-checkbox-group
              v-model="node.data.checkList"
              @change="handleChangeCheckStatus(node, $event)"
            >
              <el-checkbox
                v-for="perm in node.data.permissions"
                :key="perm.key"
                :label="perm.label"
                :value="perm"
                style="margin-left: 8px"
                @click.stop
              />
            </el-checkbox-group>
          </div>
        </template>
      </el-tree>
    </div>
  </div>
</template>

<script setup>
  import { treeData } from './function-permission.config';

  const data = ref(treeData);
  const treeRef = ref(null);
  const checkedNodeIds = computed(() => {
    return treeRef.value.getCheckedKeys();
  });

  const setNodeIds = (ids, type = 'add') => {
    if (type === 'add') {
      if (!checkedNodeIds.value.includes(ids)) {
        treeRef.value.setCheckedKeys(checkedNodeIds.value.concat(ids));
      }
    } else if (type === 'remove') {
      treeRef.value.setCheckedKeys(checkedNodeIds.value.filter(id => id !== ids));
    } else {
      treeRef.value.setCheckedKeys(ids);
    }
  };

  const handleChangeCheckStatus = (node, checkList) => {
    setNodeIds(node.id, checkList.length ? 'add' : 'remove');
  };
</script>

<style lang="less">
  .function-tree {
    margin: 20px;
    min-width: calc(100% - 40px);
    .title {
      margin-bottom: 20px;
      font-size: 18px;
      color: #303133;
      font-weight: 500;
    }

    .function-table {
      border: 1px solid #dcdfe6;
      border-radius: 4px;
      .table-header {
        display: flex;
        height: 47px;
        color: #444444;
        border-bottom: 1px solid #dcdfe6;
        > span {
          display: flex;
          align-items: center;
          flex: 1;
          padding-left: 20px;
          &:nth-child(2) {
            margin-left: 100px;
          }

          .el-checkbox {
            margin-right: 10px;
          }
        }
      }
      .el-tree {
        .el-tree-node__content {
          min-height: 48px;
          height: auto;
          border-bottom: 1px solid #dcdfe6;

          .function-name {
            display: inline-block;
            width: 20%;
            cursor: pointer;
            user-select: none;

            &:hover {
              color: #409eff;
            }
          }

          .permission-group {
            width: calc(100% - 200px);
            padding-left: 220px;
            white-space: normal;
          }
        }
      }
    }
  }
</style>

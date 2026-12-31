<template>
  <!-- 数据权限表格 最简单MF用法示例 -->
  <JDTable
    :columns="columns"
    :data="data"
    class="mf-demo-jdtable"
  >
    <template #toolBar>
      <JDButton type="primary" plain>新增规则</JDButton>
    </template>
    <template #action="{ row }">
      <JDButton type="text" size="small" @click="onEdit(row)">编辑</JDButton>
      <JDButton type="text" size="small" @click="onDelete(row)">删除</JDButton>
    </template>
  </JDTable>
</template>

<script setup>
import { ref } from 'vue'
import { JDTable } from 'remoteApp/JDTable'
import JDButton from 'remoteApp/JDButton'

const columns = [
  {
    title: '应用名称',
    dataIndex: 'appName',
    key: 'appName',
    align: 'center'
  },
  {
    title: '数据表名称',
    dataIndex: 'tableName',
    key: 'tableName',
    align: 'center'
  },
  {
    title: '更新人',
    dataIndex: 'updater',
    key: 'updater',
    align: 'center'
  },
  {
    title: '开卡时间',
    dataIndex: 'openCardTime',
    key: 'openCardTime',
    align: 'center'
  },
  {
    title: '操作',
    key: 'action',
    align: 'center',
    slot: 'action'
  }
]

const data = ref([
  {
    appName: '营销',
    tableName: 'xxx表',
    updater: '张强',
    openCardTime: '2020-01-02 08:21:22'
  },
  {
    appName: '营销',
    tableName: '李文',
    updater: '李文',
    openCardTime: '2020-01-02 08:21:22'
  },
  {
    appName: '营销',
    tableName: '丁天天',
    updater: '丁天天',
    openCardTime: '2020-01-02 08:21:22'
  },
  {
    appName: '营销',
    tableName: '王乐',
    updater: '王乐',
    openCardTime: '2020-01-02 08:21:22'
  },
  {
    appName: '营销',
    tableName: '李晓雨',
    updater: '李晓雨',
    openCardTime: '2020-01-02 08:21:22'
  },
  {
    appName: '营销',
    tableName: '孙闻千',
    updater: '孙闻千',
    openCardTime: '2020-01-02 08:21:22'
  }
])

function onEdit(row) {
  // 编辑逻辑
  alert(`编辑：${row.tableName}`)
}

function onDelete(row) {
  // 删除逻辑
  alert(`删除：${row.tableName}`)
}
</script>

<style scoped>
.mf-demo-jdtable {
  padding: 24px;
  background: #fff;
  border-radius: 6px;
  min-width: 800px;
  max-width: 1100px;
  margin: 32px auto;
  box-shadow: 0 2px 8px rgba(0,0,0,0.08);
}
</style>
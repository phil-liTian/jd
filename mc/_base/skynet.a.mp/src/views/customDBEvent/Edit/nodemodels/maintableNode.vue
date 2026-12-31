<template>
  <div>
    <nodecell :key="nodekey" :nodeData="nodeData" @nodeClick="nodeClick" />
    <!-- 新增数据源 -->
    <maintable
      v-if="maintabledrawer"
      :drawer="maintabledrawer"
      :nodeinfo="nodeinfo"
      @cancle="maintabledrawer = false"
      @submit="maintableSubmit" />
  </div>
</template>
<script lang="ts" setup>
import { ref, reactive, onMounted, inject } from 'vue'
import { useStore } from 'vuex'
import { useRouter, useRoute } from 'vue-router'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import nodecell from './nodecell.vue'
import maintable from '../components/maintable.vue'
const store = useStore()

// 数据源节点
// 拖拽 放置 会渲染两次 注意数据处理
// 初始化数据
const node = inject('getNode')
const nodeData = node().getData()
const nodejson = node().toJSON()
let nodekey = ref(0)
// 元数据
let dbEventNodeData: any = ref({})

// maintable
let maintabledrawer = ref(false)
let nodeinfo = ref(null)
const maintableSubmit = (item: any) => {
  if (!dbEventNodeData.value[nodejson.id]) {
    dbEventNodeData.value[nodejson.id] = {}
  }
  nodeinfo.value = item
  dbEventNodeData.value[nodejson.id] = {
    id: nodejson.id,
    nodeinfo: item,
    fields: item.columns.map((c: any) => {
      c.cellid = item.id || nodejson.id
      return c
    }),
  }
  dbEventNodeData.value[nodejson.id].nodecellid = nodejson.id
  store.commit('setDBEventNodeData', dbEventNodeData.value)
  maintabledrawer.value = false
}

const initnode = () => {
  dbEventNodeData.value = store.state.dbEventNodeData
  if (dbEventNodeData.value[nodejson.id]) {
    nodeinfo.value = dbEventNodeData.value[nodejson.id].nodeinfo
  }
}
const nodeClick = () => {
  maintabledrawer.value = true
}

// 如果是拖拽结束
if (nodejson.position.x > 0) {
  console.log(nodejson)
}
onMounted(() => {
  initnode()
})
</script>

<style lang="scss" scoped>
.drawer-datasource {
  .search-btn {
    border-radius: 40px;
    margin-bottom: 15px;
    :deep(.el-input__wrapper) {
      border-radius: 40px;
    }
  }
}
</style>

<style lang="scss">
.drawer-datasource {
  min-width: 400px;
  .drawer-main {
  }
  .drawer-main-item {
    display: flex;
    margin-bottom: 8px;
    > label {
      margin-right: 5px;
      width: 80px;
      text-align: right;
    }
    &:last-of-type {
      height: calc(100% - 145px);
    }
  }
  .drawer-main-item-table {
    width: calc(100% - 100px);
    height: calc(100% - 10px);
    .el-table-v2 {
      .el-table-v2__header {
        border-top: 1px solid #dfe3e8;
        border-bottom: 1px solid #dfe3e8;
        border-left: 1px solid #dfe3e8;
        .el-table-v2__header-cell {
          border-right: 1px solid #dfe3e8;
        }
      }
      .el-table-v2__row {
        border-left: 1px solid #dfe3e8;
        .el-table-v2__row-cell {
          border-right: 1px solid #dfe3e8;
        }
      }
    }
  }
}
</style>

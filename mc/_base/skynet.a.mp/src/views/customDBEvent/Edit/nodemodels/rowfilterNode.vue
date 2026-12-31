<template>
  <div>
    <nodecell :nodeData="nodeData" @nodeClick="nodeClick" />
    <el-drawer
      v-model="drawerVisible"
      title="行筛选"
      direction="rtl"
      size="1200"
      :append-to-body="true"
      :close-on-click-modal="false">
      <div class="drawer-main">
        <nodefilter ref="filterref" v-if="propdata && propdata.length" :propdata="propdata" :filterdata="filterdata" />
      </div>
      <div class="footbtns">
        <el-button @click="cancel">取 消</el-button>
        <el-button type="primary" @click="submit">保 存</el-button>
      </div>
    </el-drawer>
  </div>
</template>
<script lang="ts" setup>
import { ref, unref, reactive, onMounted, nextTick, inject } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import nodefilter from '../components/filter.vue'
import nodecell from './nodecell.vue'
import dbeventJS from '../dbevent'
import { getDatasetTableFields } from '@/api/dataGather'
const store = useStore()

// 数据源节点
// 拖拽 放置 会渲染两次 注意数据处理
// 初始化数据
const node = inject('getNode')
const graph = inject('getGraph')
const nodeData = node().getData()
const nodejson = node().toJSON()
// 元数据
let dbEventNodeData: any = ref({})
let propdata: any = ref([])

let drawerVisible = ref(false)
const filterref: any = ref(null)

let filterdata = ref({})
const initnode = () => {
  dbEventNodeData.value = store.state.dbEventNodeData
  const findNodeData = dbEventNodeData.value[nodejson.id]
  if (findNodeData) {
    filterdata.value = findNodeData
  }
}
// 有数据源才可以编辑行筛选 根据id查询是否关联数据源
let sourceNodes = ref({})
const nodeClick = () => {
  const graphjson = graph().toJSON()
  const datasource = dbeventJS.isNodeEdit(nodejson, graphjson, dbEventNodeData.value)
  if (!datasource) {
    ElMessage.error('未关联数据源！')
    return
  }

  if (!(datasource && datasource.fields)) {
    ElMessage.error('未选择数据源！')
    return
  } else {
    propdata.value = datasource.fields
    sourceNodes.value = datasource
    drawerVisible.value = true
  }
}

const cancel = () => {
  drawerVisible.value = false
}
const submit = () => {
  const filter = filterref.value.exportparam()
  if (!dbEventNodeData.value[nodejson.id]) {
    dbEventNodeData.value[nodejson.id] = {}
  }
  dbEventNodeData.value[nodejson.id].filter = filter
  dbEventNodeData.value[nodejson.id].fields = sourceNodes.value.fields
  dbEventNodeData.value[nodejson.id].nodecellid = nodejson.id
  store.commit('setDBEventNodeData', dbEventNodeData.value)
  drawerVisible.value = false
}

onMounted(() => {
  initnode()
})
window.onresize = function () {}
</script>

<style lang="scss" scoped></style>

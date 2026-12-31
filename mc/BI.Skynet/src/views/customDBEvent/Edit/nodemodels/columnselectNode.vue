<template>
  <div>
    <nodecell :nodeData="nodeData" @nodeClick="nodeClick" />
    <el-drawer
      v-model="drawerVisible"
      title="列选择"
      direction="rtl"
      size="1200"
      :append-to-body="true"
      :close-on-click-modal="false">
      <div v-if="drawerVisible" class="drawer-main">
        <fieldTable ref="fieldTableRef" :propdata="fieldTableData" :propfieldsdata="propfieldsdata" />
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
import nodecell from './nodecell.vue'
import fieldTable from '../components/fieldTable.vue'
import dbeventJS from '../dbevent'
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

let drawerVisible = ref(false)
let fieldTableData: any = ref([])
let propfieldsdata: any = ref([])
let fieldTableRef = ref(null)

const initnode = () => {
  dbEventNodeData.value = store.state.dbEventNodeData
  const findNodeData = dbEventNodeData.value[nodejson.id]
  if (findNodeData) {
    fieldTableData.value = findNodeData.fields
  }
}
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
    const findlast = dbeventJS.findLastNode(nodejson, graphjson, dbEventNodeData.value)
    propfieldsdata.value = dbeventJS.replaceCellId(findlast)
    // propfieldsdata.value = datasource.fields
    drawerVisible.value = true
  }
}

const cancel = () => {
  drawerVisible.value = false
}
const submit = () => {
  if (!dbEventNodeData.value[nodejson.id]) {
    dbEventNodeData.value[nodejson.id] = {}
  }
  const colfields = fieldTableRef.value.exportParam()
  dbEventNodeData.value[nodejson.id].fields = colfields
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

<template>
  <div>
    <nodecell :key="nodekey" :nodeData="nodeData" @nodeClick="nodeClick" />
    <!-- 新增数据源 -->
    <el-drawer
      class="drawer-datasource"
      v-model="drawerRef"
      :append-to-body="true"
      :close-on-click-modal="false"
      title="数据源"
      direction="rtl"
      size="30%">
      <div v-if="drawerRef" class="drawer-main">
        <el-form ref="ruleFormRef" :model="fieldInfo" :rules="rules">
          <el-form-item prop="fieldNameEn" label="业务表名：">
            <el-input v-model="fieldInfo.fieldNameEn" />
          </el-form-item>
          <el-form-item prop="fieldNameCh" label="中文描述：">
            <el-input v-model="fieldInfo.fieldNameCh" />
          </el-form-item>
        </el-form>
      </div>
      <div class="footbtns">
        <el-button @click="formcancel">取消</el-button>
        <el-button type="primary" @click="formsubmit(ruleFormRef)">确定</el-button>
      </div>
    </el-drawer>

    <!-- 新增字段 -->
    <el-drawer
      class="drawer-datasource"
      v-model="temporaryDrawer"
      :append-to-body="true"
      title="表字段"
      direction="rtl"
      size="30%">
      <div v-if="temporaryDrawer" class="drawer-main">
        <fieldTable ref="fieldTableRef" :propdata="fieldTableData" />
      </div>
      <div class="footbtns">
        <el-button @click="ftemporarycancel">取消</el-button>
        <el-button type="primary" @click="ftemporarysubmit">确定</el-button>
      </div>
    </el-drawer>
  </div>
</template>
<script lang="ts" setup>
import { ref, reactive, onMounted, nextTick, inject, watch } from 'vue'
import { useStore } from 'vuex'
import { useRouter, useRoute } from 'vue-router'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import nodecell from './nodecell.vue'
import fieldTable from '../components/fieldTable.vue'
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

// form
let drawerRef = ref(false)
const ruleFormRef = ref<FormInstance>()
const rules = reactive<FormRules>({
  fieldNameEn: [{ required: true, message: '业务表名不能为空', trigger: 'red' }],
  fieldNameCh: [{ required: true, message: '中文描述不能为空', trigger: 'red' }],
})
let fieldInfo = reactive({
  fieldNameEn: '',
  fieldNameCh: '',
})
const formcancel = () => {
  drawerRef.value = false
}
const formsubmit = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      nodeData.item.label = fieldInfo.fieldNameEn
      drawerRef.value = false

      dbEventNodeData.value[nodejson.id] = {
        datasource: fieldInfo,
      }
      dbEventNodeData.value[nodejson.id].nodecellid = nodejson.id
      store.commit('setDBEventNodeData', dbEventNodeData.value)
      nodekey.value++
    }
  })
}

// 临时表
let temporaryDrawer = ref(false)
let fieldTableRef = ref(null)
let fieldTableData: any = ref([])
const ftemporarycancel = () => {
  temporaryDrawer.value = false
}
const ftemporarysubmit = () => {
  const newtable = fieldTableRef.value.exportParam()
  dbEventNodeData.value[nodejson.id]['fields'] = newtable.map((x) => {
    x.cellid = nodejson.id
    return x
  })
  dbEventNodeData.value[nodejson.id].nodecellid = nodejson.id
  store.commit('setDBEventNodeData', dbEventNodeData.value)

  temporaryDrawer.value = false
}

const initnode = () => {
  dbEventNodeData.value = store.state.dbEventNodeData
  const findNodeData = dbEventNodeData.value[nodejson.id]
  if (findNodeData && findNodeData.datasource) {
    fieldInfo.fieldNameEn = findNodeData.datasource.fieldNameEn
    fieldInfo.fieldNameCh = findNodeData.datasource.fieldNameCh
    nodeData.item.label = fieldInfo.fieldNameEn
    nodekey.value++
  }
  if (findNodeData && findNodeData.fields) {
    fieldTableData.value = findNodeData.fields
  }
}
const nodeClick = () => {
  // 点击节点 如果当前数据源未配置
  if (!dbEventNodeData.value[nodejson.id]) {
    drawerRef.value = true
  } else if (dbEventNodeData.value[nodejson.id]) {
    temporaryDrawer.value = true
  }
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

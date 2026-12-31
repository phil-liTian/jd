<template>
  <!-- 数据预览 -->
  <el-drawer v-model="drawer" direction="rtl" :close-on-click-modal="false" :destroy-on-close="true" @close="cancle" size="80%">
    <template #header>
      <el-text class="drawer-title">分析模型预览（属性分析）</el-text>
    </template>
    <template #default>
      <div class="prview-main" v-loading="loading">
        <search v-if="attrMetadata && operator" :key="searchkey" :projectsList="projectsList" :attrMetadata="attrMetadata" @searchClick="searchClick" />
        <div class="chart-box" v-if="showTableData">
          <el-table :data="showTableData" border style="width: 100%">
            <el-table-column v-for="(col, colidx) in tableCols" :prop="col.alias" :label="col.title" :key="colidx" />
          </el-table>
          <el-pagination
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
            :current-page="page.index"
            :page-sizes="page.sizes"
            :page-size="page.size"
            layout="total, sizes, prev, pager, next, "
            :total="page.total">
          </el-pagination>
        </div>
      </div>
    </template>
    <template #footer>
      <div>
        <el-button type="primary" round @click="cancle">返回</el-button>
      </div>
    </template>
  </el-drawer>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch, onBeforeUnmount } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useStore } from 'vuex'
import _ from 'lodash'
import { ElLoading } from 'element-plus'
import search from './search.vue'
import { getAttributeMetadata, postAttributeMetadata, getOperator, postListViewPreview, postTableViewPreview } from '@/api/dataGather'
import { getProjectGroupToMallList } from '@/api/elseapi'

const store = useStore()
const route = useRoute()
let operator = store.state.etloperator
const props = defineProps<{
  previewVisible: boolean
  viewId: number
  isEdit: boolean
  getRelation: () => any
}>()
const emit = defineEmits(['cancle'])
let drawer = ref(false)
drawer.value = props.previewVisible
const isEdit = props.isEdit
let relationdata: any = {}
if (isEdit) {
  relationdata = props.getRelation()
}
// 元数据
let attrMetadata = ref()
let projectsList = ref()
let loading = ref(false)
const getMetas = async () => {
  let attributeParams: any = {
    viewId: props.viewId,
  }
  loading.value = true
  if (isEdit) {
    attributeParams.fields = relationdata.fields
    attributeParams.relation = relationdata.relation
    Promise.all([postAttributeMetadata(attributeParams), getProjectGroupToMallList()]).then((values) => {
      attrMetadata.value = values[0]
      projectsList.value = values[1]
      loading.value = false
    })
  } else {
    Promise.all([getAttributeMetadata(attributeParams), getProjectGroupToMallList()]).then((values) => {
      attrMetadata.value = values[0]
      projectsList.value = values[1]
      loading.value = false
    })
  }
}
getMetas()
if (operator && operator.length > 0) {
} else {
  getOperator().then((v) => {
    operator = v
    store.commit('setOperator', operator)
  })
}

// 查询
let tableData = ref()
let showTableData = ref()
let tableCols = ref()
let page = reactive({
  index: 1,
  sizes: [10, 20, 30],
  size: 10,
  total: 0,
})
const searchClick = (item: any) => {
  let param
  let promise
  if (isEdit) {
    param = {
      attribute: item,
      ...relationdata,
    }
    param.attribute.viewID = props.viewId
    promise = postTableViewPreview(param)
  } else {
    param = {
      viewID: props.viewId,
      ...item,
    }
    promise = postListViewPreview(props.viewId, param)
  }
  const loadingInstance = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
  promise
    .then((v) => {
      searchEnd(v)
      loadingInstance.close()
    })
    .catch(() => {
      loadingInstance.close()
    })
}
const searchEnd = (res: any) => {
  const mea = res.columns.filter((x: any) => x.usage == 'Measure')
  const group = res.columns.filter((x: any) => x.usage == 'Group')
  tableCols.value = [...group, ...mea]
  tableData.value = res.rows
  page.total = tableData.value.length
  getShowTableData()
}
const getShowTableData = () => {
  const copydata = _.cloneDeep(tableData.value)
  showTableData.value = copydata.slice((page.index - 1) * page.size, page.index * page.size)
}
const handleSizeChange = (item: any) => {
  page.size = item
  getShowTableData()
}
const handleCurrentChange = (item: any) => {
  page.index = item
  getShowTableData()
}

const cancle = () => {
  drawer.value = false
  emit('cancle')
}

let searchkey = ref(0)
onBeforeUnmount(() => {
  searchkey.value++
})
</script>

<style lang="scss" scoped>
.prview-main {
  height: 100%;
  .chart-box {
    margin-top: 20px;
    width: 100%;
    .el-pagination {
      margin-top: 10px;
    }
  }
}
</style>
<style lang="scss"></style>

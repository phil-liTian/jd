<template>
  <div class="pageitem page-m">
    <div class="page-top dis_flex">
      <h2>自定义数据集（事件）</h2>
    </div>
    <div class="page-main">
      <div class="page-search dis_flex">
        <div class="search-l">
          <el-button v-if="$commJS._point('etl_manage')" @click="addView">+新建DB事件</el-button>
        </div>
        <div class="search-r">
          <el-select v-model="enabledValue" placeholder="运行状态" clearable @change="filterTableData">
            <el-option label="启用" :value="true" />
            <el-option label="禁用" :value="false" />
          </el-select>
          <el-input v-model="keyword" placeholder="请输入关键字" clearable @input="inputkeyword"></el-input>
        </div>
      </div>
      <div class="page-content">
        <el-table :data="showTableData" :max-height="maxHeight" border style="width: 100%">
          <el-table-column prop="viewId" label="ID" width="120">
            <template #default="scope">
              <el-button v-if="$commJS._point('etl_manage')" type="text" @click="jump(scope.row)">
                {{ scope.row.baseEvent }}
              </el-button>
              <span v-else>{{ scope.row.baseEvent }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="name" label="事件名称" min-width="150" />
          <el-table-column prop="nameZh" label="中文描述" min-width="180" />
          <el-table-column prop="nameEn" label="英文描述" min-width="180" />
          <el-table-column prop="table" label="事件表" min-width="150" />
          <el-table-column prop="updaterName" label="更新人" min-width="160" />
          <el-table-column prop="updateTime" label="更新时间" width="160" />
          <el-table-column prop="isEnabled" label="运行状态">
            <template #default="scope">
              <span class="status_success" v-if="scope.row.isEnabled">启用</span>
              <span class="status_error" v-else>禁用</span>
            </template>
          </el-table-column>
          <el-table-column prop="auditStatus" label="审核状态">
            <template #default="scope">
              <span class="status_normal" v-if="scope.row.auditStatus === 'TO_BE_SUBMIT'">待提交</span>
              <span class="status_normal" v-if="scope.row.auditStatus === 'TO_BE_AUDITED'">待审核</span>
              <span class="status_success" v-if="scope.row.auditStatus === 'AUDIT_PASS'">审核通过</span>
              <span class="status_error" v-if="scope.row.auditStatus === 'AUDIT_REJECT'">审核驳回</span>
            </template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" width="180">
            <template #default="scope">
              <oprates :row="scope.row" @edit="edit(scope.row)" @changerow="changerow" />
            </template>
          </el-table-column>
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
  </div>
  <!-- 新增/编辑DB事件 -->
  <editDrawer v-if="editdrawer" :editdrawer="editdrawer" :editdata="editdata" @cancle="cancle" @submit="submit" />
</template>
<script lang="ts" setup>
import { ref, unref, reactive, onMounted } from 'vue'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import editDrawer from './editDrawer'
import oprates from './oprates.vue'
import { getProjects } from '@/api/eventfield'
import { getEtlList } from '@/api/etl'
const router = useRouter()

// 头部
const keyword = ref('')
const inputkeyword = () => {
  filterTableData()
}
const applyValue = ref('')
const enabledValue = ref(null)
let showProjectList = ref([])

// 表格
let showTableData = ref([])
let page = reactive({
  sizes: [10, 20, 30, 50, 100],
  size: 10,
  index: 1,
  total: 0,
})
let tableData = ref([])
const getViewsList = async () => {
  const viewres: any = await getEtlList()
  tableData.value = viewres
  page.total = viewres.length
  filterTableData()
}
const projectsList = ref([])
let projectJson: any = ref({})
const getProjectsList = async () => {
  const vprojectres: any = await getProjects()
  projectsList.value = vprojectres
  projectsList.value.forEach((x: any) => {
    x.vname = `${x.name}(${x.projectID})`
  })
  showProjectList.value = projectsList.value
  vprojectres.forEach((x: any) => {
    projectJson.value[x.projectID] = x.name
  })
}

const handleSizeChange = (size: number) => {
  page.size = size
  filterTableData()
}
const handleCurrentChange = (index: number) => {
  page.index = index
  filterTableData()
}
const filterTableData = () => {
  let copydata = _.cloneDeep(tableData.value)
  if (keyword.value) {
    copydata = copydata.filter((x: any) => {
      return x.name.includes(keyword.value) || x.nameZh.includes(keyword.value) || x.nameEn.includes(keyword.value)
    })
  }
  if (enabledValue.value) {
    copydata = copydata.filter((x) => x.isEnabled === enabledValue.value)
  } else if (enabledValue.value === false) {
    copydata = copydata.filter((x) => !x.isEnabled)
  }
  if (applyValue.value == '1') {
    copydata = copydata.filter((x: any) => !x.projects || x.projects.length == 0)
  }
  if (applyValue.value == '2') {
    copydata = copydata.filter((x: any) => x.projects && x.projects.length > 0)
  }
  showTableData.value = copydata.slice((page.index - 1) * page.size, page.index * page.size)
}
const jump = (item: any, type?: string) => {
  router.push({ path: '/baseevent/etl/edit', query: { id: item.baseEvent } })
}
const edit = (row: any) => {
  editdata.value = _.cloneDeep(row)
  editdrawer.value = true
}
const changerow = () => {
  getViewsList()
}

const editdrawer = ref(false)
let editdata = ref({})

const addView = () => {
  editdata.value = {}
  editdrawer.value = true
}
const cancle = () => {
  editdrawer.value = false
}
const submit = () => {
  editdrawer.value = false
  getViewsList()
}

let maxHeight = ref()
const getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 270
}
onMounted(() => {
  getViewsList()
  getMaxHeight()
  getProjectsList()
})
window.onresize = function () {
  getMaxHeight()
}
</script>

<style lang="scss" scoped>
.caozuo {
  display: flex;
}
.icon_i {
  color: #5f99ff;
  cursor: pointer;
  margin-right: 10px;
}
.pageitem {
  .page-main {
    height: 100%;
    background: #fff;
    padding: 15px;
    .page-search {
      margin-bottom: 10px;
      .el-select {
        margin-right: 10px;
      }
    }
    .page-content {
      height: calc(100% - 55px);
    }
  }
}
.partprojectpopper {
  ul {
    margin-top: 5px;
    margin-bottom: 10px;
    display: flex;
    flex-wrap: wrap;
    li {
      border-radius: 20px;
      padding: 0 8px;
      background: #ededed;
      border: 1px solid #ccc;
      margin-right: 5px;
      margin-bottom: 5px;
      position: relative;
      color: #7b829e;
      span {
        display: none;
        width: 100%;
        height: 100%;
        border-radius: 20px;
        background: #ccc;
        position: absolute;
        left: 0;
        top: 0;
        text-align: center;
        b {
          font-weight: normal;
          color: #fff;
          cursor: pointer;
          &:hover {
            color: #5f99ff;
          }
        }
      }
      &:hover {
        span {
          display: block;
        }
      }
    }
  }
}
</style>

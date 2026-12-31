<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ route.meta.title }}</div>
      <div class="mg-search-box">
        <el-form ref="searchform" label-width="170px" >
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="分类名称" prop="name">
                <el-input class="wd-120" v-model="listHeaders.name" placeholder="分类名称" clearable />
              </el-form-item>
            </el-col>

            <el-col :span="8">
              <el-form-item label="状态" prop="bizStatus">
                <el-select v-model="listHeaders.bizStatus" style="width: 100%" clearable placeholder="请选择状态">
                  <el-option :value="null" label="全部"></el-option>
                  <el-option :value="1" label="已启用"></el-option>
                  <el-option :value="2" label="已禁用"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="default" :icon="Search" round @click="handleSearch">搜索</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button icon="Plus" style="margin-right: 15px" type="primary"
          @click="handleTemplateEditor(0, 'add', '')">新增分类</el-button>
      </div>
      <div class="mg-result-box">
        <el-table :data="listTable.data" ref="multipleTable" stripe highlight-current-row>
          <el-table-column label="ID" width="180" prop="id"> </el-table-column>
          <el-table-column label="分类名称" width="180" prop="name">
            <template v-slot="scope">
              <span>{{ scope.row.name }}</span>
              <el-icon @click="handleTemplateEditor(scope.row, 'editor', 'name')" style="margin-left: 6px">
                <EditPen />
              </el-icon>
            </template>
          </el-table-column>
          <el-table-column label="权重" width="180" prop="weight">
            <template v-slot="scope">
              <span>{{ scope.row.weight }}</span>
              <el-icon @click="handleTemplateEditor(scope.row, 'editor', 'weight')" style="margin-left: 6px">
                <EditPen />
              </el-icon>
            </template>
          </el-table-column>
          <el-table-column label="状态" width="110" prop="bizStatus">
            <template v-slot="scope">
              {{ scope.row.bizStatus === 1 ? '启用' : '禁用' }}
            </template>
          </el-table-column>
          <el-table-column fixed="right" min-width="180" label="操作">
            <template v-slot="scope">
              <el-button type="primary" link size="small"
                @click="hanleStatus(scope.row.bizStatus == 1 ? 2 : 1, scope.row.id)">{{ scope.row.bizStatus === 1 ? '禁用'
                : '启用' }}</el-button>
              <el-button type="primary" link size="small" @click="hanleStatus(3, scope.row.id)">删除 </el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-show="listTable.totalCount > 0" v-model:page="listTable.pageIndex"
          v-model:limit="listTable.pageSize" :total="listTable.totalCount" @pagination="doPagination" />
      </div>
      <el-dialog :title="dialogObj.type === 'add' ? '新增分类' : '编辑'" v-model="dialogObj.show" width="40%">
        <div class="mg-tabcon-box">
          <el-form :model="addheaders" label-width="100px" ref="ruleFormRef">
            <el-form-item label="分类名称：" required prop="name" :rules="{
              message: '请输入分类名称',
            }" v-if="dialogObj.etype === 'name' || dialogObj.type === 'add'">
              <el-input maxlength="8" v-model="addheaders.name" placeholder="请输入分类名称，限8个字" />
            </el-form-item>
            <el-form-item label="权重：" prop="weight" v-if="dialogObj.etype === 'weight' || dialogObj.type === 'add'">
              <el-input type="number" v-model="addheaders.weight" />
            </el-form-item>
          </el-form>
        </div>
        <template #footer>
          <div class="dialog-footer">
            <el-button @click="dialogObj.show = false">取消</el-button>
            <el-button type="primary" @click="handleSaveAdd">保 存</el-button>
          </div>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { Search, EditPen } from '@element-plus/icons-vue'
import type { FormInstance } from 'element-plus'
const route = useRoute()
const projectId = ref(route.query.mallID || 0)
const groupId = ref(route.query.mgroupID || 0)
const ruleFormRef = ref<FormInstance>()
const dialogObj = ref({
  show: false,
  type: 'add',
  etype: '',
})
//新增分类字段
const addheaders = ref<any>({
  name: '',
  weight: 0,
  mallId: projectId.value,
  groupId: groupId.value,
  id: 0,
})
//列表
let listTable = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})
//查询条件
let listHeaders = ref<any>({
  pageIndex: 1,
  pageSize: 10,
  name: '',
  bizStatus: '',
  mallId: projectId.value,
  groupId: groupId.value,
})
onMounted(() => {
  getList()
})
async function getList() {
  const res: any = await getCategoryListAPI(listHeaders.value)
  if (res?.bizCode === 1) {
    listTable.value = res.data
  } else {
    ElMessage.error(res?.msg || '获取失败！')
  }
}
function handleSearch() {
  listTable.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  getList()
}
const doPagination = (e: any) => {
  listHeaders.value.pageIndex = e.page
  listHeaders.value.pageSize = e.limit
  getList()
}
//修改状态
async function hanleStatus(status: number, id: number) {
  ElMessageBox({
    title: '提示',
    message: '确定要进行此操作吗？',
    type: 'warning',
    center: true,
    showCancelButton: true,
  }).then(async (Action: any) => {
    if (Action === 'confirm') {
      const res: any = await fixCategoryStatusAPI({
        bizStatus: status,
        id,
        mallId: projectId.value,
        groupId: groupId.value,
      })
      if (res?.bizCode === 1) {
        ElMessage.success('操作成功')
        getList()
      } else {
        ElMessage.error(res?.msg || '操作失败！')
      }
    }
  })
}
function handleTemplateEditor(rowdata: any, type: string, etype: string) {
  dialogObj.value.show = true
  dialogObj.value.type = type
  dialogObj.value.etype = etype
  addheaders.value.name = rowdata.name
  addheaders.value.id = rowdata.id
  addheaders.value.weight = rowdata.weight
  nextTick(() => {
    ruleFormRef.value?.clearValidate()
  })
}

async function handleSaveAdd() {
  dialogObj.value.show = false
  if (dialogObj.value.type === 'add') {
    const res: any = await addCategoryAPI(addheaders.value)
    if (res?.bizCode === 1) {
      ElMessage.success('提交成功')
      addheaders.value = {
        name: '',
        weight: 0,
        mallId: projectId.value,
        groupId: groupId.value,
        id: 0,
      }
      getList()
    } else {
      ElMessage.error(res?.msg || '提交失败！')
    }
  } else {
    const res: any = await fixCategoryPropsAPI(addheaders.value)
    if (res?.bizCode === 1) {
      ElMessage.success('修改成功')
      getList()
    } else {
      ElMessage.error(res?.msg || '修改失败！')
    }
  }
}
</script>
<style lang="scss"></style>

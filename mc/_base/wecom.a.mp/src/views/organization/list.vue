<template>
  <div class="app-container" style="background: none">
    <el-row :gutter="12">
      <el-col :span="4">
        <div class="grid-content bg-purple mg-t-10" :style="{ height: treeHeightValue + 'px' }">
          <div class="mg-tit-bar">
            <h1>组织架构</h1>
          </div>
          <div>
            <el-input v-model.trim="filterText" placeholder="请输入组织名称" clearable />
            <div class="el-treecon" :style="{ height: treeHeightValue - 129 + 'px' }">
              <el-tree
                ref="treeRef"
                class="filter-tree"
                :data="departmentData"
                :props="defaultProps"
                highlight-current
                accordion
                :filter-node-method="filterNode"
                :default-expanded-keys="defaultKeys"
                @node-click="handleNodeClick"
              >
                <template #default="{ node, data }">
                  <span class="el-tree-node__label" :title="node.label">
                    <span v-if="!data.leaf" class="mg-r-8">
                      <svg-icon icon-class="editnode" />
                    </span>
                    {{ node.label }}
                  </span>
                </template>
              </el-tree>
            </div>
          </div>
        </div>
      </el-col>
      <el-col :span="20">
        <div ref="rightCon" class="mg-box">
          <div class="mg-tit-bar">
            <h1>{{ $route.meta.title }}</h1>
          </div>
          <div class="mg-search-box">
            <el-form ref="searchFormRef" :model="searchForm" label-width="170px" size="large">
              <el-row :gutter="24">
                <el-col :span="8">
                  <el-form-item label="部门名称：" prop="departmentName">
                    <el-input class="wd-320" v-model="searchForm.departmentName" clearable placeholder="请输入部门名称" />
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="项目：" prop="projectIds">
                    <el-select v-model="searchForm.projectIds" class="wd-320" style="max-width: 100%" clearable filterable multiple placeholder="请选择项目">
                      <el-option v-for="(item, index) in optionsMall" :key="item.id" :value="item.id" :label="item.title"></el-option>
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-form-item>
                <el-button size="default" round type="primary" @click="submitForm" :icon="Search">查询</el-button>
                <el-button size="default" round type="default" @click="resetForm(searchFormRef)">重置</el-button>
              </el-form-item>
            </el-form>
          </div>
          <div class="mg-operation-box"></div>
          <div class="mg-result-box">
            <el-table :data="tableData.data" ref="multipleTable" stripe style="width: 1500px; max-width: 100%" v-loading="tableData.listLoading">
              <el-table-column label="部门id" width="180" prop="departmentId"></el-table-column>
              <el-table-column label="部门名称" width="180" prop="departmentName"></el-table-column>
              <el-table-column label="上级节点" width="180" prop="parentName"></el-table-column>
              <el-table-column label="关联项目" min-width="250" prop="relationMallsName"> </el-table-column>
              <el-table-column label="创建时间" min-width="180" prop="createTime"></el-table-column>
              <el-table-column fixed="right" label="操作" min-width="100">
                <template v-slot="scope">
                  <template v-if="checkPermission(qyPermisstion.MallDepartmentEdit)">
                    <el-button link type="primary" size="small" @click="handleEdit(scope.row)">编辑</el-button>
                  </template>
                </template>
              </el-table-column>
            </el-table>
          </div>
          <div class="mg-pagination-box">
            <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
          </div>
        </div>
      </el-col>
    </el-row>

    <el-dialog title="组织节点配置" v-model="showModel" width="700px">
      <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="100px" size="large">
        <el-form-item label="路径：">
          <el-cascader v-model="tagsValue" class="wd-515" :options="optionsTags" :props="props" filterable clearable :show-all-levels="true" disabled />
        </el-form-item>
        <el-form-item label="关联项目：" prop="mallIds">
          <el-select class="wd-515" v-model="formData.mallIds" clearable filterable multiple placeholder="关联项目" @change="handeChangeMallIds">
            <el-option v-for="(item, index) in optionsMall" :key="index" :value="item.id" :label="item.title"></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="showModel = false">取消</el-button>
          <el-button type="primary" :disabled="isSubmit" @click="confirmForm(formDataRef)">确认</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, watch, computed, nextTick } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage, ElTree } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { Search } from '@element-plus/icons-vue'
import { getDepartmentDownListApi, getRelationListApi, editRelationApi } from '@/api/wecom/organization'
import { getMallBriListApi } from '@/api/wecom/account'

interface Tree {
  id: number
  label: string
  value: number
  children?: Tree[]
}

const route = useRoute()
const searchFormRef = ref<FormInstance>()
const groupID = ref(route.query.mgroupID ? Number(route.query.mgroupID) : 0)
const optionsMall: any = reactive([])
const optionsTags = reactive([])
const tagsValue = ref([])
const showModel = ref(false)
const formDataRef = ref<FormInstance>()
const formDataRules = reactive<FormRules>({
  mallIds: [{ type: 'array', required: true, message: '请选择关联项目', trigger: 'change' }],
})
const filterText = ref('')
const treeRef = ref<InstanceType<typeof ElTree>>()
const rightCon = ref(null)
const treeHeightValue = ref('')
const isSubmit = ref(false)
const props: any = {
  expandTrigger: 'hover',
  multiple: false,
}
const defaultProps = {
  children: 'children',
  label: 'label',
}
const defaultKeys = ref([])
const formData: any = reactive({
  id: 0,
  departmentId: 0,
  mallIds: [],
  mallList: [],
})
let departmentData = ref<Tree[]>([])
let searchForm = reactive({
  departmentId: 0,
  departmentName: '',
  projectIds: [],
})
let tableData = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  listLoading: false,
})

watch(filterText, (val) => {
  treeRef.value!.filter(val)
})

const filterNode = (value: string, data: Tree, node: any) => {
  if (!value) {
    return true
  }
  let _array: any = []
  getReturnNode(node, _array, value)
  let result = false
  _array.forEach((item: any) => {
    result = result || item
  })
  return result
}

const getReturnNode = (node: any, _array: any, value: any) => {
  let isPass = node.data && node.data.label && node.data.label.indexOf(value) !== -1
  isPass ? _array.push(isPass) : ''
  if (!isPass && node.level != 1 && node.parent) {
    getReturnNode(node.parent, _array, value)
  }
}

const formatChildren = (data: any) => {
  const result = data.map((item: any) => {
    return {
      id: item.id,
      value: item.id,
      label: item.name,
      children: item.childrens ? formatChildren(item.childrens) : [],
    }
  })
  return result
}

const findPathbyId = (tree: Tree[] = [], id: number, path: number[] = []) => {
  for (var i = 0; i < tree.length; i++) {
    var tempPath = [...path]
    tempPath.push(tree[i].id)
    if (tree[i].id === id) {
      return tempPath
    }
    if (tree[i]?.children) {
      const result: any = findPathbyId(tree[i].children, id, tempPath)
      if (result) {
        return result
      }
    }
  }
}

const getData = async () => {
  tableData.listLoading = true
  try {
    const res: any = await getRelationListApi({
      pageIndex: tableData.pageIndex,
      pageSize: tableData.pageSize,
      groupId: groupID.value,
      ...searchForm,
    })
    if (res.bizCode === 1) {
      const result = res.data?.data ? res.data.data : []
      result.forEach((item: any) => {
        item.relationMallsName = item.relationMalls ? item.relationMalls.map((item: any) => item.mallName).join('；') : ''
      })
      Object.assign(tableData, {
        data: result,
        totalCount: res.data?.totalCount ? res.data.totalCount : 0,
        listLoading: false,
      })
    } else {
      Object.assign(tableData, {
        data: [],
        totalCount: 0,
        listLoading: false,
      })
    }
  } catch (e) {}

  // 设置高度
  await nextTick()
  treeHeightValue.value = rightCon.value?.offsetHeight

  tableData.listLoading = false
}

const getDepartmentData = async () => {
  const res: any = await getDepartmentDownListApi({
    groupId: groupID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const data: any = formatChildren(res.data)
    departmentData.value = data
    if (data.length) {
      defaultKeys.value = [data[0]] //默认展开一级
    }
    Object.assign(optionsTags, formatChildren(res.data))
  }
}

// 项目数据
const getMallData = async () => {
  const res: any = await getMallBriListApi({
    groupId: groupID.value,
  })
  if (res.bizCode === 1) {
    const result = res.data || []
    const data = result.map((item: any) => {
      return {
        id: item.id,
        name: item.name,
        title: `[${item.id}]${item.name}`,
      }
    })
    Object.assign(optionsMall, data)
  }
}

const editRelationData = async () => {
  let obj: any = {
    groupId: groupID.value,
    departmentId: formData.departmentId,
    mallList: formData.mallList,
  }
  if (formData.id) {
    obj.id = formData.id
  }
  const res: any = await editRelationApi(obj)
  if (res.bizCode === 1) {
    ElMessage({
      message: '提交成功',
      type: 'success',
    })
    showModel.value = false
    submitForm()
  }

  isSubmit.value = false
}

const submitForm = () => {
  tableData.pageIndex = 1
  getData()
}

const handleNodeClick = (data: Tree) => {
  searchForm.departmentId = data.id
  submitForm()
}

const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return
  formEl.resetFields()
  submitForm()
}

const doPagination = (e: any) => {
  tableData.pageIndex = e.page
  tableData.pageSize = e.limit
  getData()
}

const confirmForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (isSubmit.value) return
    isSubmit.value = true
    if (valid) {
      editRelationData()
    } else {
      isSubmit.value = false
      console.log('error submit!', fields)
    }
  })
}

const handleEdit = (row: any) => {
  Object.assign(formData, {
    id: row.id,
    departmentId: row.departmentId,
    mallIds: row.relationMalls ? row.relationMalls.map((item: any) => item.mallId) : [],
    mallList: row.relationMalls || [],
  })
  tagsValue.value = findPathbyId(optionsTags, row.departmentId)
  showModel.value = true
}

const handeChangeMallIds = (val: any) => {
  formData.mallList = optionsMall
    .filter((item: any) => val.includes(item.id))
    .map((item: any) => {
      return {
        mallId: item.id,
        mallName: item.name,
      }
    })
}

onMounted(() => {
  getDepartmentData()
  getMallData()
  getData()
})
</script>

<style lang="scss" scoped>
.node-childcount {
  font-size: 10px;
  color: #fff;
  background: #f56c6c;
  border-radius: 8px;
  min-width: 23px;
  display: inline-block;
  text-align: center;
  padding: 0px 4px;
}
.gu-con {
  display: flex;
  .gu-left {
    min-width: 225px;
    max-width: 230px;
    background-color: #fff;
    margin-top: 10px;
    margin-bottom: 10px;
  }
  .gu-right {
    width: 100%;
  }
  .mg-box {
    overflow: hidden;
  }
}
.el-treecon {
  overflow: auto;
}
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}

.grid-content {
  min-height: 100vh;
  background: #fff;
  overflow-x: auto;
  .el-select,
  .el-input {
    width: 100%;
    padding: 10px;
  }
}
.mg-box {
  margin-left: 0;
}
.left-tree {
  :deep(.el-tree-node__content) {
    overflow: hidden;
  }
  :deep(.el-tree-node__label) {
    display: flex;
    align-items: center;
    flex: 1;
    white-space: nowrap;
    text-overflow: ellipsis;
    overflow: hidden;
  }
}
</style>

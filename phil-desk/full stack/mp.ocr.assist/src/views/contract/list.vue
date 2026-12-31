<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />

      <div class="pageManage">
        <div class="page-search">
          <el-form :inline="true" :model="formData" class="demo-form-inline" label-width="130px">
            <el-form-item label="授权码">
              <el-input v-model="formData.code" placeholder="请输入" clearable></el-input>
            </el-form-item>
            <el-form-item label="服务商名称">
              <el-input v-model="formData.name" placeholder="请输入" clearable></el-input>
            </el-form-item>
          </el-form>
        </div>
        <div style="padding-left: 156px">
          <el-button type="primary" plain :icon="Search" round @click="getList">查询</el-button>
          <el-button round @click="reset">重置</el-button>
        </div>
        <div class="page-btns">
          <el-button type="primary" v-if="checkPermission('Mc_MallConfigList')" @click="addSaveFormHandler()">新增授权配置</el-button>
        </div>
        <div class="page-table">
          <el-table :data="tableData" style="width: 100%">
            <el-table-column prop="id" label="ID" width="80" />
            <el-table-column prop="code" label="授权码" min-width="150" />
            <el-table-column prop="name" label="服务商名称" min-width="210" />
            <el-table-column prop="type" label="授权类别" min-width="80">
              <template #default="{ row }">
                {{ { 1: '平台', 2: '第三方', 3: '平台+第三方' }[row.type] }}
              </template>
            </el-table-column>
            <el-table-column prop="status" label="状态" min-width="80">
              <template #default="{ row }">
                {{ { 1: '启用', 2: '冻结', 3: '删除' }[row.status] }}
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="最新操作时间" min-width="155" />
            <el-table-column prop="updator" label="操作人" min-width="150" />
            <el-table-column prop="" label="操作" min-width="100">
              <template #default="{ row }">
                <el-button v-if="checkPermission('Mc_MallConfigList')" @click="editSaveFormHandler(row)" link type="primary">
                  编辑
                </el-button>
                <el-button v-if="checkPermission('Mc_MallConfigList')" @click="apiConfigHandler(row)" link type="primary">
                  接口
                </el-button>
                <el-button v-if="checkPermission('Mc_MallConfigList')" @click="mallHandler(row)" link type="primary">
                  商场
                </el-button>
              </template>
            </el-table-column>
          </el-table>
          <el-pagination v-model:current-page="pageing.page" v-model:page-size="pageing.size" :page-sizes="pageing.sizes" :small="true"
            layout="total, sizes, prev, pager, next, jumper" :total="pageing.total" @size-change="sizeChange" @current-change="currentChange" />
        </div>
      </div>
    </div>
  </div>

  <el-dialog v-model="saveFormDialog" title="第三方授权信息" width="600" :before-close="closeSaveFormDialog">
    <el-form :model="saveForm" label-width="200px" :rules="saveFormRules" ref="saveFormRef">
      <el-form-item label="类型" prop="type">
        <el-radio-group v-model="saveForm.type" :disabled="saveForm.id > 0">
          <el-radio :label="1">平台</el-radio>
          <el-radio :label="2">第三方</el-radio>
          <el-radio :label="3">平台+第三方</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="服务商名称" prop="name">
        <el-input v-model="saveForm.name" placeholder="请输入" clearable></el-input>
      </el-form-item>
      <el-form-item label="授权码" prop="code">
        <el-input v-model="saveForm.code" placeholder="请输入" :disabled="saveForm.id > 0" clearable></el-input>
      </el-form-item>
      <el-form-item label="Api接口" prop="apiTypeList">
        <el-checkbox-group v-model="saveForm.apiTypeList">
          <el-checkbox label="C端用户校验接口" :value="1" />
          <el-checkbox label="查询商户列表接口" :value="2" />
          <el-checkbox label="查询用户消费积分信息接口" :value="3" />
          <el-checkbox label="接收小票识别信息接口" :value="4" />
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="启用计费" prop="enableBillPush">
        <el-switch v-model="saveForm.enableBillPush"/>
      </el-form-item>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="closeSaveFormDialog">取消</el-button>
        <el-button type="primary" @click="save"> 保存授权信息 </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { onMounted, ref, reactive, computed } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import { Search } from '@element-plus/icons-vue'
import { getContractInfoList, createContractInfo, updateContractInfo } from '@/api/contract'

import storGlobal from '@/stores/global'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'

const globalStore = storGlobal()
const checkPermission = (val) => {
  return globalStore.checkPermission(val)
}
const route = useRoute()
const router = useRouter()

const formData: any = reactive({
  code: '',
  name: '',
})
const pageing = reactive({
  page: 1,
  size: 10,
  sizes: [10, 20, 30],
  total: 0,
  lastId: 0,
  prePageIndex: 1,
})
const sizeChange = (item: any) => {
  getList()
}
const currentChange = (item: any) => {
  getList()
}

const saveForm = reactive({
  id: 0,
  type: 2,
  code: '',
  name: '',
  status: 1,
  apiTypeList: [],
  enableBillPush: false,
})
const saveFormRules = {
  type: [
    { required: true, message: '请选择类型', trigger: 'change' }
  ],
  code: [
    { required: true, message: '请填写授权码', trigger: 'change' }
  ],
  name: [
    { required: true, message: '请填写服务商名称', trigger: 'change' }
  ],
}
const saveFormDialog = ref(false)

const addSaveFormHandler = () => {
  saveForm.id = 0
  saveForm.type = 2
  saveForm.code = ''
  saveForm.name = ''
  saveForm.status = 1
  saveForm.apiTypeList =[]
  saveForm.enableBillPush = false
  saveFormDialog.value = true
}
const editSaveFormHandler =  (row: any) => {
  saveForm.id = row.id
  saveForm.type = row.type
  saveForm.code = row.code
  saveForm.name = row.name
  saveForm.status = row.status
  saveForm.apiTypeList = row.apiTypeList
  saveForm.enableBillPush = row.enableBillPush
  saveFormDialog.value = true
}
const closeSaveFormDialog = () => {
  saveFormDialog.value = false
  saveForm.id = 0
  saveForm.type = 2
  saveForm.code = ''
  saveForm.name = ''
  saveForm.status = 1
  saveForm.apiTypeList = []
  saveForm.enableBillPush = false
}

const save = async () => {
  const res: any = saveForm.id > 0 ? await updateContractInfo(saveForm) : await createContractInfo(saveForm)
  if (res.bizCode === 1) {
    closeSaveFormDialog()
    getList()
  } else {
    ElMessage.error(res.msg)
  }
}

const apiConfigHandler = async (row: any) => {
  ElMessage.warning("功能开发中...")
}

// table 动态高度
let maxHeight = ref()
const getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 315
}

onMounted(() => {
  getMaxHeight()
  getList()
})

const searchRef = ref(null)
const tableData = ref([])
const reset = () => {
  searchRef.value?.reset()
}
const getList = async () => {
  Object.assign(formData, {
    pageIndex: pageing.page,
    pageSize: pageing.size,
  })
  const res: any = await getContractInfoList(formData)
  tableData.value = res.data.data
  console.log(tableData)
  pageing.total = res.data.totalCount
}

const mallHandler = (row: any) => {
  router.push({ path: '/a/console/ocrassist/contract/mall/list', query: { contractId: row.id } })
}
</script>

<style lang="scss" scoped>
.pageManage {
  padding-top: 60px;
}
.demo-form-inline {
  .el-form-item {
    margin-right: 10px;
  }
}
</style>

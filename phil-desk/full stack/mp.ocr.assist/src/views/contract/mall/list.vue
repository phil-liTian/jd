<template>
  <div class="page-main">
    <div class="page-content">
      <pageTitle />

      <div class="pageManage">
        <div class="page-search">
          <el-form :inline="true" :model="formData" class="demo-form-inline" label-width="130px">
            <el-form-item label="第三方商场ID">
              <el-input v-model="formData.refId" placeholder="请输入" clearable></el-input>
            </el-form-item>
            <el-form-item label="第三方商场名称">
              <el-input v-model="formData.name" placeholder="请输入" clearable></el-input>
            </el-form-item>
            <el-form-item label="平台商场ID">
              <el-input v-model="formData.mallId" placeholder="请输入" clearable></el-input>
            </el-form-item>
          </el-form>
        </div>
        <div style="padding-left: 156px">
          <el-button type="primary" plain :icon="Search" round @click="getList">查询</el-button>
          <el-button round @click="reset">重置</el-button>
        </div>
        <div class="page-btns">
          <el-button type="primary" v-if="checkPermission('Mc_MallConfigList')" @click="addSaveFormHandler()">新增授权商场</el-button>
        </div>
        <div class="page-table">
          <el-table :data="tableData" style="width: 100%">
            <el-table-column prop="id" label="ID" width="80" />
            <el-table-column prop="contractId" label="授权ID" min-width="80" />
            <el-table-column prop="refId" label="第三方商场ID" min-width="120" />
            <el-table-column prop="name" label="第三方商场名称" min-width="210" />
            <el-table-column prop="mallId" label="平台商场ID" min-width="150" />
            <el-table-column prop="status" label="状态" min-width="80">
              <template #default="{ row }">
                {{ { 1: '启用', 2: '冻结', 3: '删除' }[row.status] }}
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="最新操作时间" min-width="155" />
            <el-table-column prop="updator" label="操作人" min-width="150" />
            <el-table-column prop="" label="操作" min-width="210">
              <template #default="{ row }">
                <el-button v-if="checkPermission('Mc_MallConfigList')" @click="editSaveFormHandler(row)" link type="primary">
                  编辑
                </el-button>
                <el-button v-if="checkPermission('Mc_MallConfigList')" @click="openContractShopHandler(row)" link type="primary">
                  商户
                </el-button>
                <el-button v-if="checkPermission('Mc_MallConfigList')" @click="openContractUserHandler(row)" link type="primary">
                  用户
                </el-button>
                <el-button v-if="checkPermission('Mc_MallConfigList')" @click="mallHandler(row)" link type="primary">
                  推送记录
                </el-button>
              </template>
            </el-table-column>
          </el-table>
          <el-pagination
            v-model:current-page="pageing.page"
            v-model:page-size="pageing.size"
            :page-sizes="pageing.sizes"
            :small="true"
            layout="total, sizes, prev, pager, next, jumper"
            :total="pageing.total"
            @size-change="sizeChange"
            @current-change="currentChange"
          />
        </div>
      </div>
    </div>
  </div>
  <el-dialog v-model="saveFormDialog" title="第三方授权商场信息" width="600" :before-close="closeSaveFormDialog">
    <el-form :model="saveForm" label-width="200px" :rules="saveFormRules" ref="saveFormRef">
      <el-form-item label="第三方商场ID" prop="refId">
        <el-input v-model="saveForm.refId" placeholder="请输入" :disabled="saveForm.id > 0"></el-input>
      </el-form-item>
      <el-form-item label="第三方商场名称" prop="name">
        <el-input v-model="saveForm.name" placeholder="请输入" clearable></el-input>
      </el-form-item>
      <el-form-item label="平台项目" prop="mallId">
        <el-select v-model="saveForm.mallId" placeholder="输入请选择" clearable style="width: 100%" filterable>
          <el-option :label="item.label" :value="item.value" v-for="(item, index) in mallOptions" :key="index" />
        </el-select>
      </el-form-item>
    </el-form>
    <template #footer>
      <div class="dialog-footer">
        <el-button @click="closeSaveFormDialog">取消</el-button>
        <el-button type="primary" @click="save"> 保存授权商场信息 </el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { onMounted, ref, reactive, computed } from 'vue'
import pageTitle from '@/components/pageTitle.vue'
import { Search } from '@element-plus/icons-vue'
import { getContractMallList, getContractInfoLookup, createContractMall, updateContractMall } from '@/api/contract'

import storGlobal from '@/stores/global'
import { useRoute, useRouter } from 'vue-router'
import { BooleanEnum } from '@/scripts/options'
import { getMallSimpleList } from '@/api/projects'
import { ElMessage } from 'element-plus'

const globalStore = storGlobal()
const checkPermission = (val) => {
  return globalStore.checkPermission(val)
}
const route = useRoute()
const router = useRouter()

const formData: any = reactive({
  contractId: route.query.contractId,
  mallId: '',
  refId: '',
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
  contractId: route.query.contractId,
  refId: '',
  name: '',
  mallId: '',
  status: 1,
})
const saveFormRules = {
  mallId: [
    { required: true, message: '请选择类型', trigger: 'change' }
  ],
  refId: [
    { required: true, message: '请填写第三方商场ID', trigger: 'change' }
  ],
  name: [
    { required: true, message: '请填写第三方商场名称', trigger: 'change' }
  ],
}
const saveFormDialog = ref(false)

const addSaveFormHandler = () => {
  saveForm.id = 0
  saveForm.contractId = route.query.contractId
  saveForm.refId = ''
  saveForm.name = ''
  saveForm.mallId = ''
  saveForm.status = 1
  saveFormDialog.value = true
}
const editSaveFormHandler =  (row: any) => {
  saveForm.id = row.id
  saveForm.contractId = row.contractId
  saveForm.refId = row.refId
  saveForm.name = row.name
  saveForm.mallId = row.mallId
  saveForm.status = row.status
  saveFormDialog.value = true
}
const closeSaveFormDialog = () => {
  saveFormDialog.value = false
  saveForm.id = 0
  saveForm.contractId = route.query.contractId
  saveForm.refId = ''
  saveForm.name = ''
  saveForm.mallId = ''
  saveForm.status = 1
}

const save = async () => {
  if (Number(saveForm.mallId) > 0 && Number(saveForm.contractId) > 0) {
    const res: any = saveForm.id > 0 ? await updateContractMall(saveForm) : await createContractMall(saveForm)
    if (res.bizCode === 1) {
      closeSaveFormDialog()
      getList()
    } else {
      ElMessage.error(res.msg)
    }
  }else{
    ElMessage.error("未选中授权信息或商场")
  }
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
  getMallOptions()
})

const mallOptions = ref<any>([])
const getMallOptions = async (value) => {
  const res_malls = await getMallSimpleList({ searchKey: value, groupId: formData.groupId })
  mallOptions.value = res_malls?.length
    ? res_malls.map((m) => {
      return {
        value: m.mallId,
        label: `[${m.mallId}]${m.mallName}`,
      }
    })
    : []
}

const searchRef = ref(null)
const tableData = ref([])
const contractInfos = ref<any>([])
const reset = () => {
  searchRef.value?.reset()
}
const getList = async () => {
  Object.assign(formData, {
    pageIndex: pageing.page,
    pageSize: pageing.size,
  })
  const res: any = await getContractMallList(formData)
  tableData.value = res.data.data
  pageing.total = res.data.totalCount
}

const getContractInfoLookupSelect = async () => {
  const res: any = await getContractInfoLookup({})
  contractInfos.value = res.data
}

const addHandler = async () => {}
const mallHandler = (row: any) => {
  router.replace({ path: '/a/console/ocrassist/contract/mall/list', query: { contractId: row.contractId } })
}
const openContractShopHandler = (row: any) => {
  router.replace({ path: '/a/console/ocrassist/contract/shop/list', query: { contractId: row.contractId, mallId: row.mallId } })
}
const openContractUserHandler = (row: any) => {
  router.replace({ path: '/a/console/ocrassist/contract/user/list', query: { contractId: row.contractId, mallId: row.mallId } })
}
</script>

<style lang="scss" scoped>
.pageManage {
  padding-top: 60px;
}
.demo-form-inline {
  .el-form-item {
    margin-right: 10px;
    width: calc(33.33% - 10px);
  }
}
</style>

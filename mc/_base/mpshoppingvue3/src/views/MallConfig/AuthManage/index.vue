<template>
  <el-card  >
    <h3>店铺权限管理</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="商场管理员账号" prop="account">
            <el-input v-model="formData.account" placeholder="请输入商场管理员账号" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="联系电话" prop="mobile">
            <el-input v-model="formData.mobile" placeholder="请输入联系电话" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="姓名/昵称" prop="nickName">
            <el-input v-model="formData.nickName" placeholder="请输入姓名/昵称" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="管理业务模块" prop="businessModule">
            <el-select v-model="formData.businessModule" placeholder="请选择" clearable filterable>
              <el-option label="全部" value="" />
              <el-option label="商户管理" value="10" />
              <el-option label="商品管理" value="20" />
              <el-option label="订单管理" value="30" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="管理楼层" prop="floorID">
            <el-select v-model="formData.floorID" placeholder="请选择" clearable filterable>
              <el-option label="请选择" value="" />
              <el-option v-for="item in floorList" :key="item.ID" :label="item.Name" :value="item.ID" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态" prop="status">
            <el-select v-model="formData.status" placeholder="请选择" clearable>
              <el-option label="全部" value="" />
              <el-option label="启用" value="1" />
              <el-option label="禁用" value="0" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider></el-divider>
      <el-form-item label-width="0">
        <el-button type="primary" icon="Plus" @click="showAccountModal">添加商场管理员</el-button>
        <el-button type="primary" icon="Download" @click="handleExport">导出Excel</el-button>
        <el-button type="primary" icon="Refresh" @click="getList">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData.data" stripe style="width: 100%">
          <el-table-column type="index" label="序号" width="60" />
          <el-table-column prop="Account" label="商场管理员账号" width="150" />
          <el-table-column prop="Mobile" label="联系电话" width="120" />
          <el-table-column prop="Name" label="姓名/昵称" width="120" />
          <el-table-column label="管理业务板块" width="150">
            <template #default="{ row }">
              <span v-for="(it, i) in row.BusinessModuleList" :key="i">
                {{ it }}<span v-if="i < row.BusinessModuleList.length - 1">,</span>
              </span>
            </template>
          </el-table-column>
          <el-table-column label="管理楼层" width="150">
            <template #default="{ row }">
              <span v-if="row.Type === 1">
                <span v-for="(it, i) in row.FloorList" :key="i">
                  {{ it }}<span v-if="i < row.FloorList.length - 1">,</span>
                </span>
              </span>
              <span v-else>管理店铺所属楼层</span>
            </template>
          </el-table-column>
          <el-table-column label="管理店铺" width="350">
            <template #default="{ row }">
              <span v-if="row.Type === 2">
                <span v-for="(it, i) in row.ShopList" :key="i">
                  {{ it }}<span v-if="i < row.ShopList.length - 1">,</span>
                </span>
              </span>
              <span v-else>管理楼层内全部店铺</span>
            </template>
          </el-table-column>
          <el-table-column prop="UpdateTime" label="操作时间" width="160" />
          <el-table-column prop="Updator" label="操作人" width="100" />
          <el-table-column label="状态" width="80">
            <template #default="{ row }">
              {{ row.Status === 1 ? '启用' : '禁用' }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="200" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin: 12px 0;">
                <el-button icon="Edit" plain type="primary" size="small" v-if="row.Status === 0" @click="edit(row)">编辑</el-button>
                <el-button icon="Check" plain type="primary" size="small" v-if="row.Status === 0" @click="online(row.ID)">启用</el-button>
                <el-button icon="Close" plain type="danger" size="small" v-if="row.Status === 1" @click="offline(row.ID)">禁用</el-button>
                <el-button icon="Delete" plain type="danger" size="small" v-if="row.Status === 0" @click="del(row.ID)">删除</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 添加/编辑弹框 -->
  <el-dialog v-model="dialogVisible" :title="dialogTitle" width="800px" :before-close="handleClose">
    <el-form ref="ruleFormRef" :model="dataForm" :rules="rules" label-width="130px">
      <el-form-item label="商场管理员账号" prop="AccountUserID">
        <el-select v-model="dataForm.AccountUserID" placeholder="请选择" filterable clearable @change="accountChange">
          <el-option label="请选择" :value="0" />
          <el-option v-for="item in mallAccountList" :key="item.ID" :label="item.Name" :value="item.ID" />
        </el-select>
      </el-form-item>
      <el-form-item label="联系电话" prop="Mobile">
        <el-input v-model="dataForm.Mobile" placeholder="请输入联系电话" />
      </el-form-item>
      <el-form-item label="姓名/昵称" prop="Name">
        <el-input v-model="dataForm.Name" placeholder="请输入姓名/昵称" />
      </el-form-item>
      <el-form-item label="管理模块" prop="BusinessModule">
        <el-checkbox-group v-model="dataForm.BusinessModule">
          <el-checkbox :value="10">商户管理</el-checkbox>
          <el-checkbox :value="20">商品管理</el-checkbox>
          <el-checkbox :value="30">订单管理</el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="类型" prop="Type">
        <el-radio-group v-model="dataForm.Type">
          <el-radio :value="1">按楼层</el-radio>
          <el-radio :value="2">按商铺</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item v-if="dataForm.Type === 1" label="管理楼层" prop="FloorIDList">
        <el-checkbox-group v-model="selectFloorForm">
          <el-checkbox v-for="item in floorList" :key="item.ID" :value="item.ID">{{ item.Name }}</el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item v-if="dataForm.Type === 2" label="管理店铺" prop="ShopIDList">
        <el-button type="primary" link @click="selectShopModal">已选择 {{ dataForm.ShopIDList?.length || 0 }} 家商户，点击修改</el-button>
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="saveConfig">确认</el-button>
      </span>
    </template>
  </el-dialog>

  <FloorShop ref="floorShopRef" @confirm="floorShopConfirm" />
</template>

<script lang="ts" setup>
import FloorShop from './floorShop.vue'
import {
  getMallAccount,
  getMallFloor,
  getAccountList,
  saveAccountAuth,
  normalStatusChange,
  freezedStatusChange,
  deletedStatusChange,
  accountAuthExport,
} from './api'
import type { MallAccountConfigModel, FloorModel, ShopCMSUserModel } from './etypes'
import store from '@/store'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter } from 'vue-router'

const router = useRouter()
const formRef = ref<FormInstance>()
const ruleFormRef = ref<FormInstance>()
const floorShopRef = ref<InstanceType<typeof FloorShop> | null>(null)

const formData = ref({
  account: '',
  mobile: '',
  nickName: '',
  businessModule: '',
  floorID: '',
  status: '',
  pageIndex: 1,
  pageSize: 10,
  mallId: store.getters.mallId,
})

const tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  listLoading: true,
})

const dataForm = ref<any>({
  ID: 0,
  MallID: store.getters.mallId,
  Account: '',
  AccountUserID: 0,
  Mobile: '',
  Name: '',
  Type: 1,
  BusinessModule: [],
  FloorList: [],
  ShopIDList: [],
})

const selectFloorForm = ref<number[]>([])
const mallAccountList = ref<ShopCMSUserModel[]>([])
const floorList = ref<FloorModel[]>([])

const dialogVisible = ref(false)
const dialogTitle = ref('添加商场管理员')
const isEdit = ref(false)

const rules = reactive<FormRules>({
  AccountUserID: [{ required: true, message: '请选择商场管理员账号', trigger: 'change' }],
  BusinessModule: [{ required: true, message: '请选择管理模块', trigger: 'change' }],
  Type: [{ required: true, message: '请选择类型', trigger: 'change' }],
})

onMounted(() => {
  getAccountListData()
  getFloorListData()
  getList()
})

const getAccountListData = async () => {
  try {
    const res = await getMallAccount({ mallId: store.getters.mallId })
    if (res?.Code === 1) {
      mallAccountList.value = res.Data || []
    }
  } catch (error) {
    ElMessage.error('获取账号列表失败')
  }
}

const getFloorListData = async () => {
  try {
    const res = await getMallFloor({ mallId: store.getters.mallId })
    if (res?.Code === 1) {
      floorList.value = res.Data || []
    }
  } catch (error) {
    ElMessage.error('获取楼层列表失败')
  }
}

const getList = async () => {
  tableData.value.listLoading = true
  try {
    const res = await getAccountList(formData.value)
    if (res?.Code === 1) {
      tableData.value.data = res.Data || []
      tableData.value.totalCount = res.Count || 0
    }
  } catch (error) {
    ElMessage.error('加载数据失败')
  } finally {
    tableData.value.listLoading = false
  }
}

const handleSearch = () => {
  formData.value.pageIndex = 1
  getList()
}

const handleReset = () => {
  formRef.value?.resetFields()
  handleSearch()
}

const doPagination = (e: any) => {
  formData.value.pageIndex = e.page
  formData.value.pageSize = e.limit
  getList()
}

const showAccountModal = () => {
  dialogTitle.value = '添加商场管理员'
  isEdit.value = false
  selectFloorForm.value = []
  Object.assign(dataForm.value, {
    ID: 0,
    MallID: store.getters.mallId,
    Account: '',
    AccountUserID: 0,
    Mobile: '',
    Name: '',
    Type: 1,
    BusinessModule: [],
    FloorList: [],
    ShopIDList: [],
  })
  dialogVisible.value = true
  nextTick(() => {
    ruleFormRef.value?.clearValidate()
  })
}

const edit = (row: MallAccountConfigModel) => {
  dialogTitle.value = '编辑商场管理员'
  isEdit.value = true
  selectFloorForm.value = row.FloorIDList || []
  Object.assign(dataForm.value, {
    ID: row.ID,
    MallID: store.getters.mallId,
    Account: row.Account,
    AccountUserID: row.AccountUserID,
    Mobile: row.Mobile,
    Name: row.Name,
    Type: row.Type,
    BusinessModule: row.BusinessModules || [],
    FloorList: row.FloorList || [],
    ShopIDList: row.ShopIDList || [],
  })
  dialogVisible.value = true
  nextTick(() => {
    ruleFormRef.value?.clearValidate()
  })
}

const online = async (id: number) => {
  try {
    const res = await normalStatusChange({ id, mallId: store.getters.mallId })
    if (res?.Code === 1) {
      ElMessage.success('操作成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '操作失败')
    }
  } catch (error) {
    ElMessage.error('操作失败')
  }
}

const offline = async (id: number) => {
  try {
    await ElMessageBox.confirm('是否确认禁用？', '提示', {
      confirmButtonText: '确认',
      cancelButtonText: '取消',
      type: 'warning',
    })
    const res = await freezedStatusChange({ id, mallId: store.getters.mallId })
    if (res?.Code === 1) {
      ElMessage.success('操作成功')
      getList()
    } else {
      ElMessage.error(res?.Message || '操作失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

const del = async (id: number) => {
  try {
    await ElMessageBox.confirm('是否确认删除？', '提示', {
      confirmButtonText: '确认',
      cancelButtonText: '取消',
      type: 'warning',
    })
    const res = await deletedStatusChange({ id, mallId: store.getters.mallId })
    if (res?.Code === 1) {
      ElMessage.success('操作成功')
      tableData.value.data = tableData.value.data.filter((item: any) => item.ID !== id)
      tableData.value.totalCount = Math.max(0, tableData.value.totalCount - 1)
    } else {
      ElMessage.error(res?.Message || '操作失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('操作失败')
    }
  }
}

const handleExport = async () => {
  const res: any = await accountAuthExport(formData.value)
  handlerExportCommon(res)
}

const selectShopModal = () => {
  floorShopRef.value?.open(dataForm.value.ShopIDList || [])
}

const floorShopConfirm = (shopIds: number[]) => {
  dataForm.value.ShopIDList = shopIds
}

const accountChange = () => {
  const account = mallAccountList.value.find((item) => item.ID === dataForm.value.AccountUserID)
  if (account) {
    dataForm.value.Mobile = account.Mobile || ''
    dataForm.value.Name = account.NickName || ''
    dataForm.value.Account = account.Name || ''
  }
}

const saveConfig = async () => {
  if (!ruleFormRef.value) return
  await ruleFormRef.value.validate(async (valid) => {
    if (valid) {
      try {
        dataForm.value.FloorList = []
        for (const floorId of selectFloorForm.value) {
          const floor = floorList.value.find((item) => item.ID === floorId)
          if (floor) {
            dataForm.value.FloorList.push({ ID: floor.ID, Name: floor.Name })
          }
        }
        const res = await saveAccountAuth(dataForm.value)
        if (res?.Code === 1) {
          ElMessage.success('保存成功')
          dialogVisible.value = false
          getList()
        } else {
          ElMessage.error(res?.Message || '保存失败')
        }
      } catch (error) {
        ElMessage.error('保存失败')
      }
    }
  })
}

const handleClose = () => {
  dialogVisible.value = false
}
</script>

<style scoped lang="scss"></style>
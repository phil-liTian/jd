<template>
  <div class="update-rebate-container">
    <el-card>
      <template #header>
        <span class="card-title">编辑分账比例</span>
      </template>

      <el-form ref="formRef" :model="form" label-width="150px">
        <el-form-item label="商户主账号">
          <el-button type="default" @click="handleAddShopAccount">关联账号</el-button>
        </el-form-item>

        <el-form-item label="">
          <el-table :data="form.shopAccountList" border max-height="490px">
            <el-table-column prop="accountID" label="账号ID" width="150" />
            <el-table-column prop="accountName" label="账号名称" />
            <el-table-column prop="rate" label="分佣比例(%)" width="120" />
            <el-table-column label="操作" width="100">
              <template #default="{ row, $index }">
                <el-space wrap style="margin:12px 0;">
                  <el-button icon="Delete" type="danger" size="small" plain
                    @click="handleDeleteShopAccount($index)">删除</el-button>
                </el-space>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>

        <el-form-item label="分佣账号配置">
          <el-button icon="Plus" type="default" @click="handleAddRebateAccount">添加分佣方</el-button>
        </el-form-item>

        <el-form-item label="">
          <div style="color: #999; margin-bottom: 10px;">
            京东速配运费默认进平台账户，不参与比例分佣，请确保录入平台账户信息。以下分佣比例总和不得超过30%。
          </div>
          <el-table :data="form.rebateAccountList" border max-height="490px">
            <el-table-column prop="accountID" label="账号ID" width="150" />
            <el-table-column prop="accountName" label="账号名称" />
            <el-table-column label="分佣比例(%)" width="150">
              <template #default="{ row, $index }">
                <el-input-number v-model="row.rate" :min="0" :max="30" :precision="0" placeholder="请输入" />
              </template>
            </el-table-column>
            <el-table-column label="操作" width="100">
              <template #default="{ row, $index }">
                <el-space wrap style="margin:12px 0;">
                  <el-button icon="Delete" type="danger" size="small" plain
                    @click="handleDeleteRebateAccount($index)">删除</el-button>
                </el-space>
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="handleSave">保存</el-button>
          <el-button @click="handleCancel">取消</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-dialog v-model="accountDialogVisible" title="商场收款账号列表" width="80%">
      <el-table ref="accountTableRef" :data="accountList" border @selection-change="handleAccountSelectionChange">
        <el-table-column type="selection" width="55" />
        <el-table-column prop="mchId" label="账号ID" width="150" />
        <el-table-column prop="name" label="账号名称" />
        <el-table-column prop="accountTypeDesc" label="账号类型" />
      </el-table>
      <template #footer>
        <el-button type="primary" @click="handleConfirmAddAccount">保存</el-button>
        <el-button @click="accountDialogVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { useRouter } from 'vue-router'
import store from '@/store'
import {
  ShopConfigGetRebateConfigAPI,
  ShopConfigSaveRebateConfigAPI,
  ShopConfigGetSharePayAccountListAPI
} from './api'
import type { RebateConfig, SharePayAccount } from './etypes'

defineOptions({
  name: 'UpdateRebateConfig'
})

const router = useRouter()
const formRef = ref()
const accountTableRef = ref()

const form = reactive<RebateConfig>({
  id: 0,
  shopID: 0,
  mallID: store.getters.mallId,
  shopAccountList: [],
  rebateAccountList: []
})

const accountDialogVisible = ref(false)
const accountList = ref<SharePayAccount[]>([])
const selectedAccounts = ref<SharePayAccount[]>([])

const fetchData = async () => {
  try {
    const res: any = await ShopConfigGetRebateConfigAPI(form.mallID!, form.shopID)
    if (res.Code === 1) {
      const data = res.Data
      form.id = data.ID || 0
      if (data.ShopAccountList) {
        form.shopAccountList = data.ShopAccountList
      }
      if (data.RebateAccountList) {
        form.rebateAccountList = data.RebateAccountList
      }
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取分账比例配置失败')
  }
}

const handleAddShopAccount = async () => {
  try {
    const res: any = await ShopConfigGetSharePayAccountListAPI(form.mallID!)
    if (res.Code === 1) {
      accountList.value = res.Data || []
      selectedAccounts.value = []
      accountDialogVisible.value = true
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取收款账号列表失败')
  }
}

const handleAccountSelectionChange = (selection: SharePayAccount[]) => {
  selectedAccounts.value = selection
}

const handleConfirmAddAccount = () => {
  if (selectedAccounts.value.length === 0) {
    ElMessage.warning('请选择账号')
    return
  }

  selectedAccounts.value.forEach((account: SharePayAccount) => {
    form.shopAccountList.push({
      accountID: account.mchId,
      accountName: account.name,
      rate: 0
    })
  })

  accountDialogVisible.value = false
  ElMessage.success('添加成功')
}

const handleDeleteShopAccount = (index: number) => {
  form.shopAccountList.splice(index, 1)
}

const handleAddRebateAccount = () => {
  form.rebateAccountList.push({
    accountID: '',
    accountName: '',
    rate: 0
  })
}

const handleDeleteRebateAccount = (index: number) => {
  form.rebateAccountList.splice(index, 1)
}

const handleSave = async () => {
  const totalRate = form.rebateAccountList.reduce((sum, item) => sum + item.rate, 0)
  if (totalRate > 30) {
    ElMessage.warning('分佣比例总和不得超过30%')
    return
  }

  try {
    const res: any = await ShopConfigSaveRebateConfigAPI(form)
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      router.go(-1)
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '保存失败')
  }
}

const handleCancel = () => {
  router.go(-1)
}

onMounted(() => {
  const query = router.currentRoute.value.query
  if (query.shopID) {
    form.shopID = parseInt(query.shopID as string)
  }
  if (query.mallID) {
    form.mallID = parseInt(query.mallID as string)
  }
  fetchData()
})
</script>

<style scoped>
.update-rebate-container {
  padding: 20px;
}

.card-title {
  font-size: 16px;
  font-weight: bold;
}
</style>
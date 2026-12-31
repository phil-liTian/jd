<template>
  <el-card  >
    <h3>物流渠道管理列表</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData">
      <el-form-item>
        <el-button v-if="shopId > 0" type="primary" icon="Setting" @click="handlePrinterConfig">面单打印员</el-button>
        <el-button type="primary" icon="Plus" @click="handleAddConfig">新增</el-button>
        <el-button type="primary" icon="Refresh" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <el-table :data="tableData.data" stripe style="width: 100%">
          <el-table-column prop="index" label="序号" width="80" />
          <el-table-column prop="DeliveryName" label="物流公司名称" width="150" />
          <el-table-column prop="BizID" label="客户编码" width="150" />
          <el-table-column prop="BindTime" label="绑定时间" width="180">
            <template #default="scope">
              {{ formatTime(scope.row.BindTime) }}
            </template>
          </el-table-column>
          <el-table-column prop="Updator" label="操作人" width="120" />
          <el-table-column prop="Status" label="状态" width="80">
            <template #default="scope">
              {{ scope.row.Status === 1 ? '正常' : '禁用' }}
            </template>
          </el-table-column>
          <el-table-column label="操作" width="280" fixed="right">
            <template #default="scope">
              <el-space wrap>
                <el-button icon="Edit" plain type="primary" size="small" @click="handleEditConfig(scope.row)">编辑</el-button>
                <el-button v-if="scope.row.Status === 1" icon="VideoPause" plain type="warning" size="small" @click="handleUpdateStatus(scope.row, 0)"
                  >禁用</el-button
                >
                <el-button v-if="scope.row.Status === 0" icon="VideoPlay" plain type="success" size="small" @click="handleUpdateStatus(scope.row, 1)"
                  >启用</el-button
                >
                <el-button icon="Delete" plain type="danger" size="small" @click="handleDelete(scope.row)">删除</el-button>
              </el-space>
            </template>
          </el-table-column>
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <el-empty v-if="tableData.data.length === 0" description="暂无数据" />
        <pagination v-else v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
      </el-form-item>
    </el-form>
  </el-card>

  <ExpressConfigDialog ref="expressConfigDialogRef" @refresh="getList" />
  <PrinterConfigDialog ref="printerConfigDialogRef" />
</template>

<script lang="ts" setup>
import { ElMessage, ElMessageBox } from 'element-plus'
import dayjs from 'dayjs'
import store from '@/store'
import { getExpressConfigList, getExpressConfigListForShop, getExpressCompany, updateExpressConfigStatus, updateExpressConfigStatusForShop } from './api'
import type { ExpressConfigItem } from './etypes'
import ExpressConfigDialog from './components/ExpressConfigDialog.vue'
import PrinterConfigDialog from './components/PrinterConfigDialog.vue'

const route = useRoute()
const formRef = ref()

const mallId = computed(() => store.getters.mallId)
const shopId = computed(() => Number(store.getters.shopId || 0))

const formData = ref({
  mallId: 0,
  shopId: 0,
  pageIndex: 1,
  pageSize: 10,
})

const tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
})

const expressConfigDialogRef = ref()
const printerConfigDialogRef = ref()

const getList = async () => {
  formData.value.mallId = mallId.value
  formData.value.shopId = shopId.value
  formData.value.pageIndex = tableData.value.pageIndex
  formData.value.pageSize = tableData.value.pageSize

  try {
    const res = shopId.value > 0 ? await getExpressConfigListForShop(formData.value) : await getExpressConfigList(formData.value)

    if (res?.Code === 1) {
      tableData.value.data = res.Data.map((item: ExpressConfigItem, index: number) => ({
        ...item,
        index: index + 1,
      }))
      tableData.value.totalCount = res.Count
    } else {
      ElMessage.error(res?.Message || '获取列表失败')
    }
  } catch (error) {
    ElMessage.error('获取列表失败')
  }
}

const handleRefresh = () => {
  tableData.value.pageIndex = 1
  getList()
}

const handleAddConfig = () => {
  expressConfigDialogRef.value?.openDialog('add', formData.value.mallId, formData.value.shopId)
}

const handleEditConfig = (row: ExpressConfigItem) => {
  expressConfigDialogRef.value?.openDialog('edit', formData.value.mallId, formData.value.shopId, row)
}

const handleUpdateStatus = async (row: ExpressConfigItem, status: number) => {
  try {
    const res =
      shopId.value > 0
        ? await updateExpressConfigStatusForShop({
            mallId: formData.value.mallId,
            shopId: formData.value.shopId,
            configID: row.ID,
            status,
          })
        : await updateExpressConfigStatus({
            mallId: formData.value.mallId,
            shopId: formData.value.shopId,
            configID: row.ID,
            status,
          })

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

const handleDelete = async (row: ExpressConfigItem) => {
  try {
    await ElMessageBox.confirm('是否确认删除？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })
    await handleUpdateStatus(row, -1)
  } catch {
    // 用户取消
  }
}

const handlePrinterConfig = () => {
  printerConfigDialogRef.value?.openDialog(mallId.value, shopId.value)
}

const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

const doPagination = (e: any) => {
  tableData.value.pageIndex = e.page
  tableData.value.pageSize = e.limit
  getList()
}
const getExpressCompanyData = async()=>{
  const res:any = await getExpressCompany({mallid:store.getters.mallId,shopId:store.getters.shopId})
  if(res?.Code===1){
    // expressCompanyData.value = res.Data
  }else{
    ElMessageBox({
      title: '提示',
      message: res?.Message || '接口获取失败',
      type: 'error',
    }).then(() => {
      // //一分钟后关闭弹框
      // setTimeout(() => {
      //   ElMessageBox.close()
      // }, 500)
    })
    // ElMessage.error(res?.Message || '接口获取失败')
  }
}
onMounted(() => {
  getList()
  getExpressCompanyData()
})
</script>

<style scoped lang="scss"></style>

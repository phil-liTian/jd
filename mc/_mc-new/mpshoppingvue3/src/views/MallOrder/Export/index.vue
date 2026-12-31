<template>
  <div>
    <!-- 搜索表单 -->
    <el-card >
      <template #header>
        <span class="card-title">查询</span>
      </template>
      <el-form :model="searchForm" label-width="100px">
        <el-row :gutter="20">
          <el-col :span="8">
            <el-form-item label="创建时间">
              <el-date-picker
                v-model="startTime"
                type="daterange"
                range-separator="-"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                value-format="YYYY-MM-DD"
                style="width: 100%"
                clearable
              />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="20" justify="end">
          <el-col :span="24" style="text-align: right">
            <el-button type="primary" :icon="Download" @click="handleExportAllData">导出集团订单</el-button>
            <el-button type="primary" :icon="Download" @click="handleExportReturnData">导出集团退单</el-button>
          </el-col>
        </el-row>
      </el-form>
    </el-card>
  </div>
</template>

<script setup lang="ts">
defineOptions({
  name: 'MallOrderExport',
})

import { ref, reactive, computed } from 'vue'
import { Download } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter } from 'vue-router'
import dayjs from 'dayjs'
import store from '@/store'
import * as api from '../api'

const router = useRouter()

const mallId = computed(() => store.getters.mallId)

const searchForm = reactive({
  MallID: mallId.value,
  StartTime: '',
  EndTime: '',
})

const startTime = ref<string[]>([])
const handling = ref(false)

const handleExportAllData = async () => {
  if (handling.value) { ElMessage.warning('操作处理中，请稍等！'); return }
  handling.value = true
    const params = {
      MallID: mallId.value,
      StartTime: startTime.value?.[0] || '',
      EndTime: startTime.value?.[1] || '',
      Status: 0, OwnPayType: 0, ReturnStatus: 0, IsGroup: true,
    }
  const res: any = await api.OrderExportAPI(params)
  handlerExportCommon(res)

}

const handleExportReturnData = async () => {
  if (handling.value) { ElMessage.warning('操作处理中，请稍等！'); return }
  handling.value = true
    const params = {
      MallID: mallId.value,
      StartTime: startTime.value?.[0] || '',
      EndTime: startTime.value?.[1] || '',
      ReturnOrderStatus: 0, IsGroup: true,
    }
  const res: any = await api.MallOrderExportAPI(params)
  handlerExportCommon(res)

}
</script>

<style scoped lang="scss">
.card-title {
  font-size: 16px;
  font-weight: bold;
}
</style>
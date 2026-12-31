<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <div>审批历史</div>
      </div>

      <!-- 表格 -->
      <div class="mg-result-box">
        <el-table :border="true" :data="auditHistoryData" stripe style="width: 100%">
          <el-table-column prop="operatorName" label="发起人" min-width="150" />
          <el-table-column prop="operateTime" label="发起时间" min-width="180" />
          <el-table-column prop="toStatusDesc" label="审批状态" min-width="150" />
          <el-table-column label="操作" min-width="120">
            <template #default="{ row }">
              <el-button type="primary" link @click="viewAuditDetail(row)">
                查看审批
              </el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { getStatusChangeLogs } from '@/api/settlement'
import { useRoute } from 'vue-router'

const route = useRoute()

// 审批历史数据
const auditHistoryData = ref<any[]>([])

// 获取审批历史数据
const getAuditHistory = async () => {
  try {
    const id = route.query.id; // 结算单id
    if (!id) {
      ElMessage.error('缺少结算单ID参数')
      return
    }

    const params = {
      id
    }

    const res = await getStatusChangeLogs(params)
 
    if (res.m === 1 && res.d.bizCode == 1) {
      auditHistoryData.value = res.d.data || []
    }
  } catch (error) {
    ElMessage.error('获取审批历史失败')
  }
}

// 查看审批详情
const viewAuditDetail = (row: any) => {
  // 这里可以实现查看审批详情的逻辑
  console.log('查看审批详情:', row)
  ElMessage.info('查看审批详情功能待实现')
}

// 初始化
onMounted(() => {
  getAuditHistory()
})
</script>

<style scoped>
.mg-tit-bar {
  display: flex;
  justify-content: space-between;
  margin-bottom: 20px;
}
</style>
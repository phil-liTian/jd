<template>
  <div class="profile-update-record-tab">
    <el-table :data="list" border stripe style="width: 100%">
      <el-table-column prop="changeSourceName" label="变更来源" min-width="130" />
      <el-table-column prop="changeReason" label="变更原因" min-width="160" show-overflow-tooltip />
      <el-table-column prop="fieldCount" label="变更字段数" min-width="160" />
      <el-table-column prop="createTime" label="变更时间" min-width="170" />
      <el-table-column prop="operatorName" label="操作人" min-width="120" />
      <el-table-column label="操作" min-width="100" fixed="right">
        <template #default="{ row }">
          <el-button type="primary" link @click="handleViewDetail(row)">查看详情</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-dialog v-model="detailVisible" title="变更详情" width="700px" destroy-on-close>
      <el-table :data="detailList" border stripe style="width: 100%">
        <el-table-column prop="fieldLabel" label="字段名称" min-width="150" />
        <el-table-column prop="oldValue" label="变更前" min-width="200" show-overflow-tooltip />
        <el-table-column prop="newValue" label="变更后" min-width="200" show-overflow-tooltip />
      </el-table>
      <template #footer>
        <el-button @click="detailVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getProfileUpdateCustomerRecord, getProfileUpdateDetail } from '@/api/customer'

const props = defineProps<{
  customerId?: number | string
  custProgId?: number | string
}>()

const loading = ref(false)
const list = ref<any[]>([])
const pageNum = ref(1)
const pageSize = ref(20)

const detailVisible = ref(false)
const detailLoading = ref(false)
const detailList = ref<any[]>([])

async function loadList() {
  if (!props.customerId) return
  loading.value = true
  try {
    const res = await getProfileUpdateCustomerRecord({ 
      progId: props.custProgId, 
      customerId: props.customerId,
      pageNum: pageNum.value,
      pageSize: pageSize.value,
    })
    if (res?.bizCode === 1) {
      list.value = res.data?.records ?? []
    }
  } finally {
    loading.value = false
  }
}

async function handleViewDetail(row: any) {
  detailVisible.value = true
  detailList.value = []
  detailLoading.value = true
  try {
    const res = await getProfileUpdateDetail({
      progId: props.custProgId,
      historyId: row.id,
    })
    if (res?.bizCode === 1) {
      detailList.value = res.data.items ?? []
    }
  } finally {
    detailLoading.value = false
  }
}

onMounted(() => {
  loadList()
})
</script>

<style scoped lang="scss">
.profile-update-record-tab {
  padding: 4px 0;
}
</style>
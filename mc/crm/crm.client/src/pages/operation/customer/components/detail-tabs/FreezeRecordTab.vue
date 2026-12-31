<template>
  <div class="freeze-record-tab">
    <el-table :data="list" border stripe style="width: 100%">
      <el-table-column prop="operateType" label="操作类型" width="100" align="center">
        <template #default="{ row }">
          <el-tag :type="row.changeType === 'FREEZE' ? 'warning' : 'success'" size="small">
            {{ row.changeTypeName }}
          </el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="createTime" label="操作时间" min-width="170" />
      <el-table-column prop="operatorName" label="操作人" min-width="120" />
      <el-table-column prop="changeReason" label="原因" min-width="200" show-overflow-tooltip />
    </el-table>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getFreezeCustomerRecord } from '@/api/customer'

const props = defineProps<{
  customerId?: number | string
  custProgId?: number | string
}>()

const loading = ref(false)
const list = ref<any[]>([])
const pageNum = ref(1)
const pageSize = ref(20)

async function loadList() {
  if (!props.customerId) return
  loading.value = true
  try {
    const res = await getFreezeCustomerRecord({ 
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

onMounted(() => {
  loadList()
})
</script>

<style scoped lang="scss">
.freeze-record-tab {
  padding: 4px 0;
}
</style>
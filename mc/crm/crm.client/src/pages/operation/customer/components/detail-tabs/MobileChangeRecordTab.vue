<template>
  <div class="mobile-change-record-tab">
    <el-table :data="list" border stripe style="width: 100%">
      <el-table-column prop="oldMobile" label="原手机号" min-width="150" />
      <el-table-column prop="newMobile" label="新手机号" min-width="150" />
      <el-table-column prop="createTime" label="变更时间" min-width="170" />
      <el-table-column prop="operatorName" label="操作人" min-width="120" />
    </el-table>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getPhoneChangeCustomerRecord } from '@/api/customer'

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
    const res = await getPhoneChangeCustomerRecord({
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
.mobile-change-record-tab {
  padding: 4px 0;
}
</style>
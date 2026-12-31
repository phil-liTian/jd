<template>
  <div class="external-binding-tab">
    <el-table :data="list" border stripe style="width: 100%">
      <el-table-column prop="systemName" label="外部系统" min-width="150" />
      <el-table-column prop="externalId" label="外部ID" min-width="160" />
      <el-table-column prop="bindTime" label="绑定时间" min-width="170" />
      <el-table-column prop="bindStatus" label="状态" width="100" align="center">
        <template #default="{ row }">
          <el-tag :type="row.bindStatus === 'BOUND' ? 'success' : 'info'" size="small">
            {{ row.bindStatus === 'BOUND' ? '已绑定' : '已解绑' }}
          </el-tag>
        </template>
      </el-table-column>
    </el-table>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { getExternalBindingList } from '@/api/customer'

const props = defineProps<{
  customerId?: number | string
  custProgId?: number | string
}>()

const loading = ref(false)
const list = ref<any[]>([])

async function loadList() {
  if (!props.customerId) return
  loading.value = true
  try {
    const res = await getExternalBindingList({ progId: props.custProgId, customerId: props.customerId })
    if (res?.bizCode === 1) {
      list.value = res.data?.bindings ?? []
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
.external-binding-tab {
  padding: 4px 0;
}
</style>
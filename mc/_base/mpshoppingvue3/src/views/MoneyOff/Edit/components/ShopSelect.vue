<template>
  <el-dialog
    v-model="dialogVisible"
    title="选择商户"
    width="800px"
    :close-on-click-modal="false"
  >
    <el-transfer
      v-model="selectedList"
      :data="shopList"
      filterable
      filter-placeholder="请输入商户名称"
      :titles="['可选商户', '已选商户']"
      :button-texts="['移除', '添加']"
      :props="{
        key: 'ID',
        label: 'Name'
      }"
    />
    <template #footer>
      <el-button @click="handleCancel">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { ElMessage } from 'element-plus'
import { getShopListByMallId } from '@/api/general'
import store from '@/store'

const props = defineProps<{
  disabled?: boolean
}>()

const emit = defineEmits<{
  selectShop: [shops: any[]]
}>()

const dialogVisible = ref(false)
const selectedList = ref<number[]>([])
const shopList = ref<any[]>([])

// 打开弹窗
const openDialog = (selectedShopIds: number[]) => {
  selectedList.value = [...selectedShopIds]
  loadShopList()
  dialogVisible.value = true
}

// 加载商户列表
const loadShopList = async () => {
  const result = await getShopListByMallId({
    mallID: store.getters.mallId
  })
  if (result && result.Data) {
    shopList.value = result.Data || []
  } else {
    ElMessage.error('加载商户列表失败')
  }
}

// 取消
const handleCancel = () => {
  dialogVisible.value = false
}

// 确定
const handleConfirm = () => {
  const selectedShops = shopList.value.filter((shop) =>
    selectedList.value.includes(shop.ID)
  )
  emit('selectShop', selectedShops)
  dialogVisible.value = false
}

defineExpose({
  openDialog
})
</script>
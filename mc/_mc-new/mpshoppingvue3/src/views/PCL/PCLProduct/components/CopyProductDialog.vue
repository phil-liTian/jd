<template>
  <el-dialog v-model="showProxy" title="复制商品" width="40%">
    <el-form :model="form" label-width="120px">
      <el-form-item label="">
        <el-radio-group v-model="form.CopyType">
          <el-radio :label="1">复制到公共商品库</el-radio>
          <el-radio :label="2">复制到其他商场商户</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="选择商场：" v-if="form.CopyType === 2">
        <el-select
          v-model="form.MallID"
          placeholder="请选择商场"
          @change="handleMallChange"
          :loading="mallListLoading"
        >
          <el-option label="全部" :value="0" />
          <el-option
            v-for="mall in mallList"
            :key="mall.MallID"
            :label="`[${mall.MallID}]${mall.MallName}`"
            :value="mall.MallID"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="选择商户：" v-if="form.CopyType === 2">
        <el-select
          v-model="form.ShopID"
          placeholder="请选择商户"
          :disabled="!form.MallID"
          :loading="shopListLoading"
        >
          <el-option label="全部" :value="0" />
          <el-option
            v-for="shop in shopList"
            :key="shop.ShopID"
            :label="`[${shop.ShopID}]${shop.ShopName}`"
            :value="shop.ShopID"
          />
        </el-select>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="showProxy = false">取消</el-button>
      <el-button type="primary" @click="handleConfirm">确定</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { useRouter } from 'vue-router'
import store from '@/store'
import { getOpenedMallsAPI, getECShopsAPI } from '../api'
import type { Mall, Shop } from '../etypes'

const props = defineProps<{
  show: boolean
  productId: number
}>()

const emit = defineEmits<{
  (e: 'update:show', val: boolean): void
}>()

const router = useRouter()

const showProxy = useVModel(props, 'show', emit)
const mallListLoading = ref(false)
const shopListLoading = ref(false)
const mallList = ref<Mall[]>([])
const shopList = ref<Shop[]>([])

const form = reactive({
  CopyType: 1,
  MallID: 0,
  ShopID: 0
})

watch(showProxy, async (val) => {
  if (val) {
    form.CopyType = 1
    form.MallID = 0
    form.ShopID = 0
    shopList.value = []
    await loadMalls()
  }
})

const loadMalls = async () => {
  mallListLoading.value = true
  try {
    const result = await getOpenedMallsAPI({}) as any
    if (result?.Code === 1) {
      mallList.value = result.Data || result.model || []
    }
  } catch (error) {
    console.error('获取商场列表失败:', error)
  } finally {
    mallListLoading.value = false
  }
}

const handleMallChange = async () => {
  form.ShopID = 0
  shopList.value = []
  if (!form.MallID) return
  shopListLoading.value = true
  try {
    const result = await getECShopsAPI(form.MallID) as any
    if (result?.Code === 1) {
      shopList.value = result.Data || result.model || []
    }
  } catch (error) {
    console.error('获取商户列表失败:', error)
  } finally {
    shopListLoading.value = false
  }
}

const handleConfirm = () => {
  if (form.CopyType === 2) {
    if (!form.MallID) {
      ElMessage.warning('请选择商场')
      return
    }
    if (!form.ShopID) {
      ElMessage.warning('请选择商户')
      return
    }
  }
  router.push({
    name: 'ShopProduct-Add',
    query: {
      IsCopyMode: 1,
      IsPclToShop: 1,
      id: props.productId,
      shopId: form.ShopID,
      mallId: store.getters.mallId,
      ispcl: 1,
      pgtype: 'copy'
    }
  })
  showProxy.value = false
}
</script>
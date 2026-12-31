<template>
  <el-dialog v-model="showProxy" title="配置物流渠道" width="500px" :close-on-click-modal="false">
    <el-form label-width="120px">
      <el-form-item label="签约方式：">
        <el-radio-group v-model="form.wxExpressType" @change="handleTypeChange">
          <el-radio :value="1">
            商场签约
            <el-link type="primary" underline @click="handleGoToExpressConfig" style="margin-left: 10px">去配置</el-link>
          </el-radio>
          <el-radio :value="2">商户签约</el-radio>
        </el-radio-group>
      </el-form-item>

      <el-form-item v-if="form.wxExpressType === 1" label="物流渠道：">
        <el-checkbox-group v-model="form.deliveryIdList">
          <el-checkbox v-for="item in expressList" :key="item.DeliveryID" :value="item.DeliveryID">
            {{ item.DeliveryName }}
          </el-checkbox>
        </el-checkbox-group>
        <el-col v-if="expressList.length === 0">
          <el-text type="info">暂无可用的物流渠道，请先在商场签约中配置</el-text>
        </el-col>
      </el-form-item>

      <el-form-item v-if="form.wxExpressType === 2">
        <el-text type="info">由商户单独签约物流公司，商场无需跟商户单独结算</el-text>
      </el-form-item>
    </el-form>

    <template #footer>
      <el-button @click="showProxy = false">取消</el-button>
      <el-button type="primary" @click="handleSave" :loading="saving">确定</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { ElMessage } from 'element-plus'
import * as API from '../../api'
import store from '@/store'
const router = useRouter()
interface Props {
  visible: boolean
  mallId: number
  shopId: number
  wxExpressType: number
  deliveryIdList: string[]
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'refresh'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const showProxy = useVModel(props, 'visible', emit)
const saving = ref(false)
const expressList = ref<any[]>([])

const form = ref({
  mallId: 0,
  shopId: 0,
  wxExpressType: 1,
  deliveryIdList: [] as string[],
})

const getExpressCompany = async () => {
  try {
    const res: any = await API.ShopConfigGetWxExpressConfigListAPI({
      mallId: props.mallId,
      shopId: 0,
      PageIndex: 1,
      PageSize: 100,
    })

    if (res.Code === 1) {
      expressList.value = res.Data || []
    } else {
      ElMessage.error(res.Message || '获取物流渠道列表失败')
    }
  } catch (error) {
    ElMessage.error('获取物流渠道列表失败')
  }
}

const handleTypeChange = () => {
  if (form.value.wxExpressType === 2) {
    form.value.deliveryIdList = []
  }
}

const handleGoToExpressConfig = () => {
  router.push({
    name:'WxMiniExpressConfig-Index',
    query:{mallId:store.getters.mallId}
  })
  // window.open(`${config.local}/a/shopping/WxMiniExpressConfig/index?mallID=${props.mallId}`, '_blank')
}

const handleSave = async () => {
  if (form.value.wxExpressType === 1 && form.value.deliveryIdList.length === 0) {
    ElMessage.warning('请选择物流渠道')
    return
  }

  saving.value = true
  try {
    const res: any = await API.ShopConfigUpdWxExpressConfigAPI({
      ...form.value,
    })

    if (res.Code === 1) {
      ElMessage.success('配置成功')
      showProxy.value = false
      emit('refresh')
    } else {
      ElMessage.error(res.Message || '配置失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '配置失败')
  } finally {
    saving.value = false
  }
}

watch(
  () => props.visible,
  (val) => {
    if (val) {
      form.value.mallId = props.mallId
      form.value.shopId = props.shopId
      form.value.wxExpressType = props.wxExpressType || 1
      form.value.deliveryIdList = props.deliveryIdList || []

      if (form.value.wxExpressType === 1) {
        getExpressCompany()
      }
    }
  }
)
</script>

<style scoped lang="scss">
:deep(.el-checkbox) {
  display: block;
  margin-right: 0;
  margin-bottom: 10px;
}
</style>
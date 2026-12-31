<template>
  <el-dialog
    v-model="showProxy"
    title="商户板块配置"
    width="800px"
    :close-on-click-modal="false"
  >
    <el-form :model="form" label-width="160px">
      <el-form-item label="C端首页展示：">
        <el-switch v-model="form.IsShowShopList" />
      </el-form-item>

      <el-form-item label="配置C端首页商户板块标题：" label-width="200px">
        <el-input v-model="form.ShowShopTitle" placeholder="请输入C端首页商户板块标题" maxlength="15" style="width: 400px" />
      </el-form-item>

      <el-form-item label="商户列表链接地址：">
        <el-text type="info">{{ shopListUrl }}</el-text>
      </el-form-item>

      <el-divider />

      <div v-if="canConfigRebate">
        <el-form-item label="合单分账配置">
          <span style="font-weight: bold">合单分账配置</span>
        </el-form-item>

        <el-form-item label="开启分账功能：">
          <el-switch v-model="form.IsOpenRebate" />
        </el-form-item>

        <template v-if="form.IsOpenRebate">
          <!-- <el-form-item label="商场收款账号ID：">
            <el-input-number v-model="form.MallMainAccount" placeholder="请输入商场账号ID" :precision="0" style="width: 400px" />
          </el-form-item> -->

          <el-form-item label="平台运费账号：">
            <el-input-number v-model="form.JDSendPostFeeAccount" placeholder="请配置京东速配运费收款账户ID" :precision="0" :controls="false" style="width: 400px" />
          </el-form-item>

          <el-form-item label="公共商品库收款账号：">
            <el-input-number v-model="form.PlatformAccount" placeholder="请配置公共商品库收款账户ID" :precision="0" :controls="false" style="width: 400px" />
          </el-form-item>
        </template>
      </div>

      <el-divider />

      <el-form-item label="支持商场抽佣：">
        <el-switch v-model="form.SupportMallBrokerage" />
      </el-form-item>

      <template v-if="form.SupportMallBrokerage">
        <el-form-item label="商场抽佣收款账户：">
          <el-select v-model="form.MallBrokerageAccount" placeholder="请选择" style="width: 400px" filterable>
            <el-option
              v-for="item in sharePayAccountList"
              :key="item.MchId"
              :label="`${item.MchId}[${item.Name}][${item.AccountTypeDesc}]`"
              :value="item.MchId"
            />
          </el-select>
        </el-form-item>

        <el-form-item label="商场统一抽佣比例：">
          <el-input-number :min="0" :max="30" :precision="0" v-model="form.MallBrokerageScale" placeholder="请输入0到30的整数" style="width: 400px" />
          <span style="margin-left: 10px">%</span>
          <el-col><el-text type="info">根据用户订单实付金额按比例进行抽佣，如果单商户已配置分佣比例则以单商户配置为准</el-text></el-col>
        </el-form-item>
      </template>
    </el-form>

    <template #footer>
      <el-button type="primary" @click="handleSave"> 确定 </el-button>
      <el-button @click="handleCancel"> 取消 </el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed, watch } from 'vue'
import { ElMessage } from 'element-plus'
import * as API from '../../api'
import type { SharePayAccount } from '../../etypes'
import store from '@/store'
import checkPermission from '@/utils/permission'
interface Props {
  visible: boolean
  mallId: number
  mallConfig: any
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'refresh'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const showProxy = useVModel(props, 'visible', emit)

const canConfigRebate =  computed(() => checkPermission('RebateConfig') )
const sharePayAccountList = ref<SharePayAccount[]>([])
const shopListUrl = computed(() => {
  return `${config.mdomain}/${store.getters.mallId}/product/shoplist`
})

const form = ref({
  MallID: store.getters.mallId,
  IsShowShopList: false,
  ShowShopTitle: '',
  IsOpenRebate: false,
  MallMainAccount: null,
  JDSendPostFeeAccount: null,
  PlatformAccount: null,
  SupportMallBrokerage: false,
  MallBrokerageAccount: null,
  MallBrokerageScale: 0,
})

const initForm = () => {
  if (store.getters.mallConfig) {
    form.value.IsShowShopList = store.getters.mallConfig.IsShowShopList || false
    form.value.ShowShopTitle = store.getters.mallConfig.ShowShopTitle || ''
    form.value.IsOpenRebate = store.getters.mallConfig.IsOpenRebate || false
    form.value.MallMainAccount = store.getters.mallConfig.MallMainAccount || null
    form.value.JDSendPostFeeAccount = store.getters.mallConfig.JDSendPostFeeAccount || null
    form.value.PlatformAccount = store.getters.mallConfig.PlatformAccount || null
    form.value.SupportMallBrokerage = store.getters.mallConfig.SupportMallBrokerage || false
    form.value.MallBrokerageAccount = isNullOrEmpty(store.getters.mallConfig.MallBrokerageAccount) ? null:Number(store.getters.mallConfig.MallBrokerageAccount)
    form.value.MallBrokerageScale = store.getters.mallConfig.MallBrokerageScale || 0
  }
}

const getSharePayAccountList = async () => {
  try {
    const res: any = await API.ShopConfigGetSharePayAccountForDDLAPI(props.mallId)
    if (res.Code === 1) {
      sharePayAccountList.value = res.Data || []
    }
  } catch (error) {
    console.error('获取分享收款账号列表失败:', error)
  }
}

const handleSave = async () => {
  try {
    const res: any = await API.ShopConfigUpdateShopShowSettingAPI({
      ...form.value,
      CanConfigRebate: canConfigRebate.value,
    })

    if (res.Code === 1) {
      ElMessage.success('保存成功')
      showProxy.value = false
      emit('refresh')
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error: any) {
    ElMessage.error(error.message || '保存失败')
  }
}

const handleCancel = () => {
  showProxy.value = false
}

watch(
  () => props.visible,
  (val) => {
    if (val) {
      initForm()
      getSharePayAccountList()
    }
  }
)
</script>

<style scoped lang="scss">
.el-divider {
  margin: 20px 0;
}
</style>

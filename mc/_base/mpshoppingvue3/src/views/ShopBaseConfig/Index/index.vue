<template>
  <el-card v-loading="loading">
    
  <h3>商户基础配置</h3>
    <el-divider />
    <el-form ref="formRef" :model="form" :rules="rules" label-width="180px">
      <!-- 判断是否为PCL或集团 -->
      <template v-if="isPCL || isGroup">
        <el-form-item label="自定义店铺名称:" prop="ShopName">
          <el-input v-model="form.ShopName" placeholder="请输入公共商品库在其他商场C端需要展示的虚拟店铺名称" style="width: 400px" />
          <el-col v-if="isGroup">
            <el-text type="info">此名称会展示在同步到各个项目的商品详情页和订单详情页</el-text>
          </el-col>
        </el-form-item>
        <el-form-item label="客服电话:" prop="Mobile" v-if="!isGroup">
          <el-input v-model="form.Mobile" placeholder="请输入用户下单或售后支持用户咨询的联系方式" style="width: 400px" />
        </el-form-item>
      </template>

      <!-- 非PCL且非集团 -->
      <template v-else>
        <!-- 开启自提备货 -->
        <el-form-item label="开启自提备货:">
          <el-switch v-model="form.IsOpenStockUp" />
          <el-text style="margin-left: 8px ;" type="danger">该功能仅支持最新版本(v2.5.16及以上版本)小程序</el-text>
          <el-col v-if="form.IsOpenStockUp">
            <el-checkbox v-model="form.IsOpenRefund">备货后支持用户退款</el-checkbox>
          </el-col>
        </el-form-item>

        <!-- 猫管家消息通知 -->
        <el-form-item label="猫管家消息通知:">
          <el-switch v-model="form.IsOpenMgMessage" />
          <el-text style="margin-left: 8px ;" type="info">将用户下单、退单等操作以猫管家（公众号）消息通知的方式发送到商家对应的账号</el-text>
        </el-form-item>
        <template v-if="form.IsOpenMgMessage">
          <el-form-item label="消息类型:">
            <el-radio-group v-model="form.MgMessageType">
              <el-radio :label="1">通知所有账号</el-radio>
              <el-radio :label="2">仅限指定账号（请勾选需要发送通知的猫管家账号）</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="推送账号:" v-if="form.MgMessageType === 2">
            <el-select v-model="form.UserIds" multiple filterable placeholder="请选择推送账号" style="width: 400px">
              <el-option v-for="user in cmsUsers" :key="user.ID" :label="user.Name" :value="user.ID" />
            </el-select>
          </el-form-item>
        </template>

        <!-- 卡券类商品解冻时效 -->
        <el-form-item label="卡券类商品解冻时效:">
          <el-radio-group v-model="form.ThawType">
            <el-radio :label="1">
              <div style="display: inline-flex; align-items: center; gap: 10px;">
                <span>交易完成后</span>
                <el-input-number v-model="form.ThawDelayDays" :min="0" :max="15" controls-position="right"
                  style="width: 120px" />
                <span>日解冻</span>
              </div>
            </el-radio>
            <el-radio :label="2">券被核销后解冻</el-radio>
          </el-radio-group>
          <el-col v-if="form.ThawType === 1">
            <el-text type="danger">若解冻后账户提现可能导致用户退款失败，请确保账户余额充足；</el-text>
          </el-col>
        </el-form-item>
      </template>
      <!-- 是否开票 (虚拟店、商场店或集团) -->
      <template v-if="isVirtulShop || isMallShop || isGroup">
        <el-form-item label="是否开票:">
          <el-switch v-model="form.SupportInvoice" />
            <el-text style="margin-left: 8px;" type="info">关闭则禁止用户提交开票申请，C端会隐藏相关发票信息填写入口</el-text>
        </el-form-item>
        <template v-if="form.SupportInvoice">
          <el-form-item label="">
            <el-checkbox v-model="form.SupportVATInvoice">支持开增值税发票</el-checkbox>
          </el-form-item>

          <el-form-item v-if="mallConfig?.IsSupportInvoice">
            <el-checkbox
              v-model="form.InvoiceAfterOrder">订单确认收货或提货成功即可开票（注意：如果用户收货后申请售后，发票则需要线下红冲，存在一定的税务风险，谨慎开启）</el-checkbox>
          </el-form-item>

          <el-form-item v-if="!isVirtulShop">
            <el-checkbox v-model="form.SupportCouponInvoice">支持卡券类商品开票（注意：订单中所有卡券核销后方可线上开票）</el-checkbox>
          </el-form-item>
        </template>
      </template>

      <!-- 订单受理前支持自动退款 -->
      <el-form-item label="订单受理前支持自动退款:" v-if="supportAutoFund">
        <el-switch v-model="form.AutoRefund" />
      </el-form-item>

      <!-- 商户客服 -->
      <el-form-item label="商户客服:">
        <el-switch v-model="form.OpenShopService" />
          <el-text style="margin-left: 8px;" type="info">关闭则默认展示商场客服入口</el-text>
      </el-form-item>
      <template v-if="form.OpenShopService">
        <el-form-item label="客服电话:" required>
          <el-input v-model="form.ServiceTel" placeholder="请输入客服电话" style="width: 400px" maxlength="20" />
        </el-form-item>

        <el-form-item label="标题:">
          <el-input v-model="form.ServiceTitle" placeholder="请输入标题" style="width: 400px" maxlength="100" />
        </el-form-item>

        <el-form-item label="上传图片:">
          <mcCropper :options="servicePhotoOptions" @submit="handleServicePhotoSubmit"
            :key="servicePhotoOptions.initImgUrl" />
        </el-form-item>
      </template>

      <!-- 店铺打烊 (非集团) -->
      <template v-if="!isGroup">
        <el-form-item label="店铺打烊:">
          <el-switch v-model="form.IsRegularOpen" />
            <el-text style="margin-left: 8px;" type="info">开启则需要配置店铺营业时间，非营业时间均显示店铺打烊，店铺打烊时不支持用户下单</el-text>
        </el-form-item>
        <template v-if="form.IsRegularOpen">
          <el-form-item label="营业类型:">
            <el-radio-group v-model="form.RegularType">
              <el-radio :label="1">每日营业时段</el-radio>
              <el-radio :label="2">暂不营业（选择此项则店铺长期打烊）</el-radio>
            </el-radio-group>
          </el-form-item>

          <template v-if="form.RegularType === 1">
            <el-form-item label="营业开始时间:">
              <el-time-picker v-model="form.RegularBegin" format="HH:mm" value-format="HH:mm" placeholder="请选择开始时间" />
            </el-form-item>

            <el-form-item label="营业结束时间:">
              <el-time-picker v-model="form.RegularEnd" format="HH:mm" value-format="HH:mm" placeholder="请选择结束时间" />
            </el-form-item>
          </template>
        </template>
      </template>

      <!-- 商户信息二次确认 -->
      <el-form-item label="商户信息二次确认:">
        <el-switch v-model="form.IsProductInfoConfirm" />
        <el-text style="margin-left: 8px;" type="info">开启后商品创建或编辑后，在保存配置前需要二次确认重要信息</el-text>
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :icon="Plus" @click="handleSave">保存</el-button>
        <el-button :icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Plus, RefreshLeft } from '@element-plus/icons-vue'
import { mcCropper } from 'mc_cropper_v3'
import store from '@/store'
import type { ShopBaseConfig, CMSUser, MallConfig } from './etypes'
import {
  ShopBaseConfigGetAPI,
  ShopBaseConfigGetPCLAPI,
  ShopBaseConfigGetGroupAPI,
  ShopBaseConfigAddUpdateAPI,
  ShopBaseConfigAddUpdatePCLAPI,
  ShopBaseConfigAddUpdateGroupAPI,
  ShopBaseConfigGetCMSUsersAPI,
  GetShopShowConfigByShopIDAPI
} from './api'
import { formatImgUrl } from '@/utils/img'
defineOptions({
  name: 'ShopBaseConfigIndex'
})
const route = useRoute()
const loading = ref(false)
const formRef = ref()
const cmsUsers = ref<CMSUser[]>([])
const mallConfig = ref<MallConfig | null>(null)
const isMallShop = ref(false)

// 客服图片裁剪配置
const servicePhotoOptions = ref<any>({
  uploadType: 'topBottom',
  content: '建议尺寸：500*400px,1MB以内，jpg/png格式。最多可上传1张',
  maxSize: 1,
  autoCrop: true,
  autoCropWidth: 500,
  autoCropHeight: 400,
  fixedNumber: [500, 400],
  initImgUrl: '',
   uploadUrl:`${config.upload}/UpLoad/UpLoadBase64`

})

const mallId = computed(() => store.getters.mallId)
const shopId = computed(() => route.query.ispcl === '1' ? 7777777 : store.getters.shopId || 0)
const groupId = computed(() => store.getters.groupId || 0)
const isVirtulShop = computed(() => shopId.value === 7777777) // 虚拟店铺ID为0
const isPCL = computed(() => route.query.ispcl === '1')
const isGroup = computed(() => groupId.value > 0)
const supportAutoFund = ref(false)

const form = reactive<ShopBaseConfig>({
  MallID: mallId.value,
  ShopID: shopId.value,
  GroupID: groupId.value,
  IsOpenStockUp: false,
  IsOpenRefund: false,
  IsOpenMgMessage: false,
  MgMessageType: 1,
  UserIds: [],
  ThawType: 1,
  ThawDelayDays: 7,
  ShopName: '',
  Mobile: '',
  SupportInvoice: false,
  SupportVATInvoice: false,
  InvoiceAfterOrder: false,
  SupportCouponInvoice: false,
  AutoRefund: false,
  OpenShopService: false,
  ServiceTel: '',
  ServiceTitle: '',
  ServicePhoto: '',
  IsRegularOpen: false,
  RegularType: 1,
  RegularBegin: '',
  RegularEnd: '',
  IsProductInfoConfirm: false
})

const rules = computed(() => {
  const baseRules: any = {
    ServiceTel: [
      { required: form.OpenShopService, message: '请输入客服电话', trigger: 'blur' }
    ]
  }

  if (isPCL.value || isGroup.value) {
    baseRules.ShopName = [
      { required: true, message: '请输入自定义店铺名称', trigger: 'blur' },
      { max: 15, message: '自定义店铺名称最多15字符', trigger: 'blur' }
    ]
  }

  if (isPCL.value) {
    baseRules.Mobile = [
      { max: 13, message: '客服电话最多13个字符', trigger: 'blur' }
    ]
  }

  return baseRules
})

// 获取配置详情
const getDetail = async () => {
  loading.value = true
  try {
    let res: any
    if (isPCL.value) {
      res = await ShopBaseConfigGetPCLAPI({
        MallID: mallId.value,
        ShopID: shopId.value,
        GroupID: groupId.value
      })
    } else if (isGroup.value) {
      res = await ShopBaseConfigGetGroupAPI({
        MallID: mallId.value,
        ShopID: shopId.value,
        GroupID: groupId.value
      })
    } else {
      res = await ShopBaseConfigGetAPI({
        MallID: mallId.value,
        ShopID: shopId.value,
        GroupID: groupId.value
      })
    }

    if (res.Code === 1 && res.Data) {
      Object.assign(form, res.Data)
      if (!form.UserIds) {
        form.UserIds = []
      }
      if (form.ThawDelayDays === undefined || form.ThawDelayDays === null) {
        form.ThawDelayDays = 7
      }
      if (isPCL.value && !form.ShopName) {
        form.ShopName = '会员商城'
      }
      // 初始化客服图片
      if (form.ServicePhoto) {
        servicePhotoOptions.value.initImgUrl = formatImgUrl(form.ServicePhoto, 80, 80)
      }
    }
  } catch (error) {
    ElMessage.error('获取配置失败')
  } finally {
    loading.value = false
  }
}

// 获取CMS用户列表
const getCMSUsers = async () => {
  try {
    const res: any = await ShopBaseConfigGetCMSUsersAPI({
      mallID: mallId.value,
      shopID: shopId.value
    })
    if (res.Code === 1 && res.Data) {
      cmsUsers.value = res.Data
    }
  } catch (error) {
    ElMessage.error('获取用户列表失败')
  }
}

// 保存配置
const handleSave = async () => {
  if (!formRef.value) return

  await formRef.value.validate(async (valid: boolean) => {
    if (valid) {
      // 验证猫管家账号
      if (form.IsOpenMgMessage && form.MgMessageType === 2 && (!form.UserIds || form.UserIds.length === 0)) {
        ElMessage.warning('请选择猫管家消息通知推送账号')
        return
      }

      loading.value = true
      try {
        let res: any
        if (isPCL.value) {
          res = await ShopBaseConfigAddUpdatePCLAPI(form)
        } else if (isGroup.value) {
          res = await ShopBaseConfigAddUpdateGroupAPI(form)
        } else {
          res = await ShopBaseConfigAddUpdateAPI(form)
        }

        if (res.Code === 1) {
          ElMessage.success('保存成功')
          await getDetail()
        } else {
          ElMessage.error(res.Message || '保存失败')
        }
      } catch (error) {
        ElMessage.error('保存失败')
      } finally {
        loading.value = false
      }
    }
  })
}

// 客服图片裁剪提交
const handleServicePhotoSubmit = (e: any) => {
  form.ServicePhoto = e.fullPath
  servicePhotoOptions.value.initImgUrl = e.fullPath
}

// 重置表单
const handleReset = () => {
  getDetail()
}

// 获取是否为商场店
const getIsMallShop = async () => {
  if (shopId.value > 0 && !isVirtulShop.value) {
    try {
      const res: any = await GetShopShowConfigByShopIDAPI({
        mallID: mallId.value,
        shopID: shopId.value
      })
      if (res.Code === 1 && res.Data) {
        isMallShop.value = res.Data.IsMallShop ?? false
      }
    } catch (error) {
      console.error('获取商户显示配置失败', error)
    }
  }
}

onMounted(() => {
  // 从store获取配置
  const config = store.getters.mallConfig as any
  if (config) {
    mallConfig.value = config
  }

  // 检查是否支持自动退款
  const supportAutoFundMalls = [10365, 12317, 12450]
  supportAutoFund.value = supportAutoFundMalls.includes(mallId.value)

  getDetail()
  getIsMallShop()

  if (!isPCL.value && !isGroup.value) {
    getCMSUsers()
  }
})
</script>

<style scoped lang="scss">
.cardStyle {
  margin: 0 12px;
}
</style>
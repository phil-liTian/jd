<template>
  <el-card  >
    <h3>基础配置</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="200px">
      <el-form-item label="上架商品审核" prop="IsProductChangeOnSale">
        <el-switch v-model="formData.IsProductChangeOnSale" />
        <el-text type="info" style="margin-left:8px"> 开启后商品上架需要审核 </el-text>
      </el-form-item>

      <el-form-item v-if="checkPermission('TakeOutProduct')" label="餐饮功能" prop="TakeOutProduct">
        <el-switch v-model="formData.TakeOutProduct" />
      </el-form-item>

      <el-form-item label="使用公共库" prop="IsUsePCL">
        <el-switch v-model="formData.IsUsePCL" :disabled="formData.ID > 0" />
        <el-text type="danger" style="margin-left:8px"> 一旦开启会直接同步所有公共商品库商品和分类，不可逆转，请谨慎操作 </el-text>
      </el-form-item>

      <el-form-item label="使用集团公共库" prop="IsUseGroup">
        <el-switch v-model="formData.IsUseGroup" />
      </el-form-item>

      <el-form-item v-if="formData.IsUseGroup" label="商场抽佣商户号：" label-width="320px">
        <el-select style="width: 300px" v-model="formData.MallBrokerageMerchant" placeholder="请选择" filterable>
          <el-option label="请选择" :value="0" />
          <el-option v-for="item in sharePayAccountList" :key="item.MchId"
            :label="`${item.MchId}[${item.Name}][${item.AccountTypeDesc}]`" :value="item.MchId" />
        </el-select><el-text style="margin-left:8px" type="primary"> 商场若参与抽佣请配置抽佣收款账号，抽佣比例请与集团协商
          </el-text>
      </el-form-item>

      <el-form-item v-if="formData.IsUsePCL" label="隐藏公共库商品展示" prop="HidePCL">
        <el-switch v-model="formData.HidePCL" />
        <el-text style="margin-left:8px" type="info"> 开启后所有公共库商品将被隐藏C端展示 </el-text>
      </el-form-item>

      <el-form-item label="隐藏商品划线价" prop="HideMarkPrice">
        <el-switch v-model="formData.HideMarkPrice" />
        <el-text style="margin-left:8px" type="info"> 开启后商场内所有商户商品均隐藏划线价展示 </el-text>
      </el-form-item>

      <el-form-item v-if="checkPermission('WxMiniExpress')" label="微信物流助手" prop="OpenWxMiniExpress">
        <el-switch v-model="formData.OpenWxMiniExpress" />
        <el-text style="margin-left:8px" type="info"> 开启后支持商户发货时线上叫快递，但是与快递公司的签约需要线下完成 </el-text>
        <template v-if="formData.OpenWxMiniExpress">
          <br />
          <span>请选择已开通微信物流助手的小程序appid</span>
          <br />
          <br />
          <el-select style="width: 200px" v-model="formData.WxMiniAppID" placeholder="请选择" filterable>
            <el-option label="请选择小程序appId" :value="''" />
            <el-option v-for="item in wxAppIdList" :key="item" :label="item" :value="item" />
          </el-select>
        </template>
      </el-form-item>

      <el-form-item label="提货后是否可以线上退货" prop="IsAllowOfflineReturn">
        <el-switch v-model="formData.IsAllowOfflineReturn" />
      </el-form-item>

      <el-form-item label="退货审核短信提醒" prop="OrderReturnPhone">
        <el-input v-model="formData.OrderReturnPhone" placeholder="请输入手机号码" style="width: 400px" />
      </el-form-item>

      <el-form-item label="退货审核短信模板" prop="OrderReturnSmsTemplate">
        <el-input v-model="formData.OrderReturnSmsTemplate" placeholder="请输入短信模板" style="width: 400px" />
      </el-form-item>

      <el-form-item label="退货成功是否通知客户" prop="IsNoticeCustomer">
        <el-switch v-model="formData.IsNoticeCustomer" />
      </el-form-item>

      <el-form-item label="退货成功通知客户短信模板" prop="NoticeCustomerSmsTemplate">
        <el-input v-model="formData.NoticeCustomerSmsTemplate" placeholder="请输入短信模板" style="width: 400px" />
      </el-form-item>

      <el-form-item label="搜索框预设文案" prop="SearchDefault">
        <el-input v-model="formData.SearchDefault" placeholder="搜索好物、旺铺" maxlength="20" style="width: 400px" />
      </el-form-item>

      <el-form-item label="商场活动公告" prop="NoticeText">
        <el-input v-model="formData.NoticeText" placeholder="展示于商品详情页面上方，告知所有商场用户活动信息" maxlength="30"
          style="width: 400px" />
      </el-form-item>

      <el-form-item label="友情提醒文案" prop="ReminderText">
        <el-input v-model="formData.ReminderText" placeholder="可在用户提交订单时向用户友情提示，如：收货地址在提交订单后不支持编辑，请确认信息;" maxlength="30"
          style="width: 400px" />
      </el-form-item>

      <el-form-item label="支持线上开发票" prop="IsSupportInvoice">
        <el-switch v-model="formData.IsSupportInvoice" @change="handleSupportInvoiceChange" />
        <span style="color: #808080;">&nbsp;&nbsp;需提前至</span>
        <el-button type="primary" link @click="toInvoiceCenter">发票中心</el-button>
        <span style="color: #808080;">完成账号配置（仅支持商场自营商户线上开票）</span>
        <el-col v-if="formData.IsSupportInvoice">
          <el-checkbox v-model="formData.IsSupportVAT">支持线上增值税开票</el-checkbox>
        </el-col>
      </el-form-item>

      <el-form-item label="会员专享" prop="IsVipOnly">
        <el-switch v-model="formData.IsVipOnly" @change="handleVipOnlyChange" />
        <div v-if="formData.IsVipOnly" style="display: inline; margin-left: 10px;">
          <el-checkbox v-model="formData.AllMemberLimit"
            @change="handleAllMemberLimitChange">全局配置会员专享(勾选后若单商品未配置权益，则统一按全局配置生效)</el-checkbox>
        </div>
        <br />
        <div v-if="formData.AllMemberLimit" style="margin-top: 10px;">
          <div style="margin-left: 15px;">
            <el-checkbox v-model="checkAll" @change="handleCheckAll">全选</el-checkbox>
          </div>
          <div style="margin-top: 10px;">
            <el-checkbox v-for="item in mallCardLevelList" :key="item.ID" v-model="formData.MallCardLevels"
              :value="item.ID" style="margin-left: 15px; margin-bottom: 10px;">{{ item.Title }}</el-checkbox>
            <br />
            <el-checkbox v-for="item in vipCardLevelList" :key="item.ID" v-model="formData.VIPCardLevels"
              :value="item.ID" style="margin-left: 15px; margin-bottom: 10px;">{{ item.CardLevelName }}（{{
                vipCardConfigName }}）</el-checkbox>
          </div>
        </div>
      </el-form-item>

      <el-form-item label="积分金额换算比率" prop="ProductBonus">
        <div style="display: flex; align-items: center;">
          <span>1.00 元</span>
          <span style="margin: 0 10px;">折合</span>
          <span style="text-align: left;">{{ formData.ProductBonus }} 积分</span>
          <el-button type="primary" link @click="showBonusRateDialog" style="margin-left: 10px;">点此调整</el-button>
        </div>
      </el-form-item>

      <el-form-item label="客服接入" required prop="CustServiceStatus">
        <el-radio-group v-model="formData.CustServiceStatus">
          <el-radio :value="3" :disabled="!openQyWx">
            <el-col>
              <span>企微客服</span>
              <el-text type="danger" v-if="!openQyWx">(暂未开通企微服务)</el-text>
            </el-col>
          </el-radio>
          <el-radio :value="1">
            <el-col> <span>微信小程序客服</span><el-text></el-text>(仅支持商场)</el-col>
          </el-radio>
          <el-radio :value="2">
            <span>暂不开通</span>
          </el-radio>
        </el-radio-group>
      </el-form-item>

      <el-form-item label="购物车引导跳转地址" prop="CartGuideLink">
        <el-input v-model="formData.CartGuideLink" placeholder="购物车引导跳转地址" style="width: 400px" />
        <el-text style="margin-left:8px" type="info"> 当购物车清空时，点击去购物按钮后的跳转页面（建议跳转电商首页） </el-text>
      </el-form-item>

      <el-form-item label="商场自定义名称" prop="MallCustomName">
        <el-input v-model="formData.MallCustomName" maxlength="10" placeholder="请输入商场自定义名称" style="width: 400px" />
      </el-form-item>

      <el-form-item v-if="checkPermission('DevelopOperate')" label="微信发货信息录入" prop="WxOrderUpload">
        <el-switch v-model="formData.WxOrderUpload" />
       <el-text style="margin-left: 8px;" type="danger"> 根据微信侧要求，需提交微信物流发货信息进行校验，必要时可开启 </el-text>
      </el-form-item>

      <el-form-item label-width="150px">
        <el-button type="primary" @click="handleSave" :loading="saveLoading">保存</el-button>
      </el-form-item>
    </el-form>
  </el-card>

  <!-- 积分金额换算比率调整弹框 -->
  <el-dialog v-model="bonusRateDialogVisible" title="积分金额换算比率调整" width="500px"
    :before-close="handleCloseBonusRateDialog">
    <div style="text-align: center; padding: 20px;">
      <span>1.00 元&nbsp;&nbsp;折合</span>
      <el-input-number v-model="bonusRateForm.ProductBonusNew" :min="1" :max="999999" :precision="0"
        :disabled="!canAdjustBonusRate" style="width: 120px;" placeholder="请输入积分" />
      <span>&nbsp;积分</span>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleCloseBonusRateDialog">取消</el-button>
        <el-button type="primary" :disabled="!canAdjustBonusRate" @click="handleAdjustBonusRate">确定</el-button>
        <el-button v-if="adjustBonusRateRecord" type="success" @click="handleResetBonusRate">重置</el-button>
      </span>
    </template>
    <div style="margin-top: 10px; text-align: center;">
      <span v-if="canAdjustBonusRate" style="color: red;">注：为避免客诉，该调整将于第二天凌晨4:00生效</span>
      <span v-else style="color: red;">数据更新中，请稍后再试</span>
    </div>
  </el-dialog>
</template>

<script lang="ts" setup>
import { getMallConfig, addUpdate, adjustBonusRate, resetBonusRate, getMallWxAppID, getSharePayAccountForDDL, getCardLevel } from './api'
import type { MallConfigModel, MallConfigResponse, GetSharePayAccountForDDLModel, AdjustBonusRateTask } from './etypes'
import store from '@/store'
import { ElMessage, ElMessageBox } from 'element-plus'
import checkPermission from '@/utils/permission'

const formRef = ref<FormInstance>()
const formData = ref<any>({
  ID: 0,
  MallID: store.getters.mallId,
  IsProductChangeOnSale: false,
  TakeOutProduct: false,
  IsStopService: false,
  IsUsePCL: false,
  IsUseGroup: false,
  HidePCL: false,
  HideMarkPrice: false,
  OpenWxMiniExpress: false,
  WxMiniAppID: '',
  OrderNoPrefix: '',
  IsAllowOfflineReturn: false,
  OrderReturnPhone: '',
  OrderReturnSmsTemplate: '',
  IsNoticeCustomer: false,
  NoticeCustomerSmsTemplate: '',
  RefundText: '',
  SearchDefault: '搜索好物、旺铺',
  NoticeText: '',
  ReminderText: '',
  IsSupportInvoice: false,
  IsSupportVAT: false,
  IsVipOnly: false,
  AllMemberLimit: false,
  MallCardLevels: [],
  VIPCardLevels: [],
  ProductBonus: 0,
  IsSupportPointDeduction: false,
  CustServiceStatus: 2,
  QiyukfCode: '',
  QiyukfCode2: '',
  CartGuideLink: '',
  MallCode: '',
  MallCustomName: '',
  WxOrderUpload: false,
  MallBrokerageMerchant: null,
  MallBrokerageMerchantName: '',
})
const sharePayAccountList = ref<GetSharePayAccountForDDLModel[]>([])
const mallCardLevelList = ref<any[]>([])
const vipCardLevelList = ref<any[]>([])
const vipCardConfigName = ref('')
const wxAppIdList = ref<string[]>([])

const bonusRateDialogVisible = ref(false)
const bonusRateForm = ref({
  ProductBonusNew: 0,
})

const adjustBonusRateRecord = ref<AdjustBonusRateTask | null>(null)
const canAdjustBonusRate = ref(true)
const openQyWx = ref(false)
const authWxEpress = ref(false)

const checkAll = ref(false)
const saveLoading = ref(false)

onMounted(async() => {
 await getCardLevelData()
  getMallConfigData()
  getSharePayAccountListData()
  getMallWxAppIdData()
})

const getCardLevelData = async () => {
  try {
    const res = await getCardLevel({ mallId: store.getters.mallId })
    if (res?.Code === 1) {
      mallCardLevelList.value = res.Data?.MallCardLevelList || []
      vipCardLevelList.value = res.Data?.MemberCardConfig?.CardLevelList || []
      vipCardConfigName.value = res.Data?.MemberCardConfig?.Name || ''
    }
  } catch (error) {
    console.error('获取会员卡等级配置失败', error)
    ElMessage.error('获取会员卡等级配置失败')
  }
}

const getMallConfigData = async () => {
  try {
    const res = await getMallConfig({ mallID: store.getters.mallId })
    if (res?.Code === 1 && res.Data) {
      const { mallConfig, adjustBonusRateRecord: bonusRecord, OpenQyWx } = res.Data

      // 将 mallConfig 数据赋值到表单
      if (mallConfig) {
        mallConfig.MallBrokerageMerchant = isNullOrEmpty(mallConfig.MallBrokerageMerchant)? null:Number(mallConfig.MallBrokerageMerchant)
        Object.assign(formData.value, mallConfig)
      }

      // 设置默认值
      if (!formData.value.SearchDefault) {
        formData.value.SearchDefault = '搜索好物、旺铺'
      }
      // console.log(mallConfig,'gggggg')
      // 设置购物车引导链接
      // if (!formData.value.CartGuideLink) {
        formData.value.CartGuideLink = `${config.mdomain}/a/shopping/${store.getters.mallId}/user/shoppingcart`
      // }

      openQyWx.value = OpenQyWx || false
      adjustBonusRateRecord.value = bonusRecord || null

      // 检查是否可以调整积分比率
      if (adjustBonusRateRecord.value && adjustBonusRateRecord.value.Status !== 1) {
        adjustBonusRateRecord.value = null
      }
      canAdjustBonusRate.value = !adjustBonusRateRecord.value || !(Math.abs((new Date(adjustBonusRateRecord.value?.AdjustTime || 0).getTime() - new Date().getTime()) / 60000) <= 10)

      // 设置积分比率显示
      if (adjustBonusRateRecord.value && adjustBonusRateRecord.value.ProductBonus > 0) {
        bonusRateForm.value.ProductBonusNew = adjustBonusRateRecord.value.ProductBonus
      }
      // formData.value.ProductBonus = bonusRateForm.value.ProductBonusNew
    }
  } catch (error) {
    console.error('获取商场配置失败', error)
    ElMessage.error('获取商场配置失败')
  }
}

const getSharePayAccountListData = async () => {
  try {
    const res = await getSharePayAccountForDDL({ mallID: store.getters.mallId })
    if (res?.Code === 1) {
      sharePayAccountList.value = res.Data?.filter((item) => item.AccountType !== 3) || []
    }
  } catch (error) {
    console.error('获取支付账号列表失败', error)
  }
}

const getMallWxAppIdData = async () => {
  if (checkPermission('WxMiniExpress')) {
    authWxEpress.value = true
    try {
      const res = await getMallWxAppID({ mallId: store.getters.mallId })
      if (res?.Code === 1 && res.Data) {
        wxAppIdList.value = res.Data
        if (res.Data.length > 1) {
          // wxAppIdList.value.unshift('')
        }
      }
    } catch (error) {
      ElMessage.error('获取微信小程序AppID失败')
    }
  }
}

const handleSupportInvoiceChange = (val: boolean) => {
  if (!val) {
    formData.value.IsSupportVAT = false
  }
}

const handleVipOnlyChange = (val: boolean) => {
  if (!val) {
    formData.value.AllMemberLimit = false
  }
  
}

const handleAllMemberLimitChange = (val: boolean) => {
  if (!val) {
    checkAll.value = false
  }
}

const handleCheckAll = (val: boolean) => {
  if (val) {
    formData.value.MallCardLevels = mallCardLevelList.value.map((item) => item.ID)
    formData.value.VIPCardLevels = vipCardLevelList.value.map((item) => item.ID)
  } else {
    formData.value.MallCardLevels = []
    formData.value.VIPCardLevels = []
  }
}

const showBonusRateDialog = () => {
  // bonusRateForm.value.ProductBonusNew = formData.value.ProductBonus
  bonusRateDialogVisible.value = true
}

const handleCloseBonusRateDialog = () => {
  bonusRateDialogVisible.value = false
}

const handleAdjustBonusRate = async () => {
  try {
    const intProductBonus = parseInt(bonusRateForm.value.ProductBonusNew.toString())
    if (intProductBonus !== bonusRateForm.value.ProductBonusNew) {
      ElMessage.error('积分金额换算比率只能为整数')
      return
    }

    saveLoading.value = true
    const res = await adjustBonusRate({
      MallID: store.getters.mallId,
      ProductBonus: intProductBonus,
    })

    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      bonusRateDialogVisible.value = false
      setTimeout(() => {
        window.location.reload()
      }, 1000)
    } else {
      ElMessage.error(`保存失败：${res?.Message || '未知错误'}`)
    }
  } catch (error) {
    ElMessage.error('保存失败')
  } finally {
    saveLoading.value = false
  }
}

const handleResetBonusRate = async () => {
  try {
    await ElMessageBox.confirm('确认重置积分金额换算比率？', '提示', {
      confirmButtonText: '确认',
      cancelButtonText: '取消',
      type: 'warning',
    })

    saveLoading.value = true
    const res = await resetBonusRate({
      MallID: store.getters.mallId,
    })

    if (res?.Code === 1) {
      ElMessage.success('重置成功')
      bonusRateDialogVisible.value = false
      setTimeout(() => {
        window.location.reload()
      }, 1000)
    } else {
      ElMessage.error(`重置失败：${res?.Message || '未知错误'}`)
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('重置失败')
    }
  } finally {
    saveLoading.value = false
  }
}

const toInvoiceCenter = () => {
  const url = `${config.local}/a/invoicecenter/invoiceconfig/invoiceconfiglist?mallID=${store.getters.mallId}`
  window.open(url, '_blank')
}

const handleSave = async () => {
  if (!formRef.value) return

  await formRef.value.validate(async (valid) => {
    if (valid) {
      try {
        // 商场自定义名称正则验证
        if (formData.value.MallCustomName) {
          const mallCustomNameRegExp = /^[a-zA-Z0-9\u4e00-\u9fa5]+$/
          if (!mallCustomNameRegExp.test(formData.value.MallCustomName)) {
            ElMessage.error('商场自定义名称仅支持输入中文、英文及数字')
            return
          }
        }

        // 验证商场抽佣账号
        if (formData.value.IsUseGroup && !formData.value.MallBrokerageMerchant) {
          ElMessage.error('请选择商场抽佣账号')
          return
        }

        if (formData.value.IsUseGroup) {
          const account = sharePayAccountList.value.find((item) => item.MchId === formData.value.MallBrokerageMerchant)
          formData.value.MallBrokerageMerchantName = account?.Name || ''
        }

        saveLoading.value = true
        const res = await addUpdate(formData.value)

        if (res?.AlertMessage) {
          ElMessage.warning(res.AlertMessage)
        } else {
          ElMessage.success('保存成功')
        }
      } catch (error) {
        ElMessage.error('保存失败')
      } finally {
        saveLoading.value = false
      }
    }
  })
}
</script>

<style scoped lang="scss"></style>
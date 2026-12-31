<template>
  <el-dialog v-model="visible" title="抖音配置" width="900px" :close-on-click-modal="false" @close="handleClose">
    <el-form :model="formData" label-width="180px">
      <el-form-item v-if="isGroupMall" label="关联集团小程序：">
        <el-switch v-model="formData.CorrelationGroup" />
      </el-form-item>
      <el-form-item label="小程序AppID：">
        <el-input v-model="formData.AppID" placeholder="请输入抖音小程序AppID" />
      </el-form-item>
      <el-form-item label="小程序AppSecret：">
        <el-input v-model="formData.AppSecret" placeholder="请输入抖音小程序AppSecret" />
      </el-form-item>
      <el-form-item label="抖音来客账户ID：">
        <el-input v-model="formData.AccountID" placeholder="请输入抖音来客账户ID" />
      </el-form-item>
      <el-form-item v-if="canTiktokSubAccount" label="是否开启分账：">
        <el-switch v-model="formData.OpenSubAccount" />
        <div class="form-tip">
          请将抖音来客后台店铺列表中的门店ID与 MP后台商户ID建立绑定关系。当前仅支持总部分账和区域分账，需创建商品时单独配置。
          <el-link
            :href="`${config.open}ThirdParty/ShopCodeManage/?mallID=${store.getters.mallId}&groupID=4`"
            target="_blank"
            type="primary"
          >外部商户绑定</el-link>
        </div>
      </el-form-item>
      <el-form-item label="商场收款门店ID：">
        <el-input v-model="formData.ThirdShopID" placeholder="请输入商场收款门店" />
        <div class="form-tip">请填写抖音来客后台店铺列表中的商场门店ID</div>
      </el-form-item>
      <el-form-item label="引导跳转直播间抖音号：">
        <el-input v-model="formData.TiktokNo" placeholder="请输入抖音号" />
        <div class="form-tip">支持从小程序相关页面点击直播组件快捷跳转对应抖音号的直播间</div>
      </el-form-item>
      <el-form-item label="引导打开抖音客服抖音号：">
        <el-input v-model="formData.KfTiktokNo" placeholder="请输入抖音号" />
        <div class="form-tip">抖音号需要提前授权IM客服能力</div>
      </el-form-item>
      <el-form-item label="用户退款审批：">
        <el-switch v-model="formData.RefundApprove" />
        <div class="form-tip">开启后在用户主动发起退款申请时，需要由商家退款审核通过方可退款。关闭则无需商家退款审核，系统自动退款处理</div>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleConfirm" :loading="submitting">确认</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { ElMessage } from 'element-plus'
import { useStore } from 'vuex'
import { saveDouYinConfigAPI } from '../api'
import config from '@/utils/config'

const store = useStore()

defineProps<{
  isGroupMall: boolean
  canTiktokSubAccount: boolean
}>()

const visible = ref(false)
const submitting = ref(false)
const formData = ref({
  CorrelationGroup: false,
  AppID: '',
  AppSecret: '',
  AccountID: '',
  OpenSubAccount: false,
  ThirdShopID: '',
  TiktokNo: '',
  KfTiktokNo: '',
  RefundApprove: false
})

const open = (data: any) => {
  if (data) {
    formData.value = {
      CorrelationGroup: data.CorrelationGroup || false,
      AppID: data.AppID || '',
      AppSecret: data.AppSecret || '',
      AccountID: data.AccountID || '',
      OpenSubAccount: data.OpenSubAccount || false,
      ThirdShopID: data.ThirdShopID || '',
      TiktokNo: data.TiktokNo || '',
      KfTiktokNo: data.KfTiktokNo || '',
      RefundApprove: data.RefundApprove || false
    }
  }
  visible.value = true
}

const handleConfirm = async () => {
  submitting.value = true
  try {
    const res: any = await saveDouYinConfigAPI(formData.value)
    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      handleClose()
    } else {
      ElMessage.error(res?.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  } finally {
    submitting.value = false
  }
}

const handleClose = () => {
  visible.value = false
}

defineExpose({ open })
</script>

<style scoped lang="scss">
.form-tip {
  color: #888;
  font-size: 12px;
  line-height: 1.5;
  margin-top: 4px;
}
</style>
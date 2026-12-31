<!--应用配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-search-box">
        <div class="mg-result-box">
          <div class="formcontent" v-loading="isloading">
            <el-form ref="formDataRef" :model="dataForm" label-width="200px" size="large" v-if="!isloading">
              <div class="line_row_title">基本配置</div>
              <el-form-item label="基本配置：">
                <span class="line_span_title">
                  券使用条件将按每个券模板的配置限制
                  <br /><span style="color: red">备注：</span>暂时仅支持代金券
                </span>
              </el-form-item>
              <el-form-item label="智选：" prop="IsIntellegent">
                <el-switch v-model="dataForm.IsIntellegent"> </el-switch>
              </el-form-item>
              <el-form-item>
                <span class="line_span_title">
                  如用户有可用券，在进入订单页时，将按上方优惠规则使用后（如果上方优惠规则开了智选情况下）还需的实付金额，在不超过下方使用限制的情况下，自动为用户选择能够覆盖当前实付金额的多张券
                  <br /><span style="color: red">备注：</span>该功能支持的小程序版本号：2.5.58及以上
                </span>
              </el-form-item>
              <div class="line_row_title">优惠配置</div>
              <el-form-item label="基本配置：" prop="CouponLimitType">
                <el-radio-group v-model="dataForm.CouponLimitType" @change="couponLimitTypeChange">
                  <el-radio :value="0">不限制</el-radio>
                  <el-radio :value="2"
                    >每单可用券数量限制
                    <el-form-item prop="CouponUseNumberEverytime" style="display: inline-block" :rules="[{ validator: validateCouponUseNumberEverytime, trigger: 'change' }]">
                      <el-input-number v-model="dataForm.CouponUseNumberEverytime" style="margin: 0px 5px" v-if="dataForm.CouponLimitType == 2" :min="1" :precision="0"></el-input-number>
                      <el-input-number v-model="dataForm.CouponUseNumberEverytime" style="margin: 0px 5px" v-else disabled></el-input-number>
                    </el-form-item>
                    张
                  </el-radio>
                  <el-radio :value="1"
                    >每天可用券数量限制
                    <el-form-item prop="CouponUseNumber" style="display: inline-block" :rules="[{ validator: validateCouponUseNumber, trigger: 'change' }]">
                      <el-input-number v-model="dataForm.CouponUseNumber" style="margin: 0px 5px" v-if="dataForm.CouponLimitType == 1" :min="1" :precision="0"></el-input-number>
                      <el-input-number v-model="dataForm.CouponUseNumber" style="margin: 0px 5px" v-else disabled></el-input-number>
                    </el-form-item>
                    张</el-radio
                  >
                </el-radio-group>
              </el-form-item>
              <el-form-item style="margin-top: 20px">
                <el-button type="primary" @click="save(formDataRef)">保存</el-button>
              </el-form-item>
            </el-form>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { defineComponent, onMounted, reactive, ref } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import { editCouponRightsSet, couponDeduction } from '@/api/preferential'
import config from '@/utils/config'
import store from '@/store'
const isloading = ref(true)
const formDataRef = ref<FormInstance>()
const route = useRoute()
let mallId: number = store.getters.mallId
const activeName = ref(1)
let dataForm = ref({
  ID: 0,
  MallID: mallId,
  IsIntellegent: true,
  CouponLimitType: 0,
  CouponUseNumberEverytime: undefined,
  CouponUseNumber: undefined,
})
const validateCouponUseNumberEverytime = (rule: any, value: any, callback: any) => {
  if (dataForm.value.CouponLimitType == 2 && (!dataForm.value.CouponUseNumberEverytime || dataForm.value.CouponUseNumberEverytime <= 0)) {
    callback(new Error('请输入每单可用券数量限制'))
  } else {
    callback()
  }
}

const validateCouponUseNumber = (rule: any, value: any, callback: any) => {
  if (dataForm.value.CouponLimitType == 1 && (!dataForm.value.CouponUseNumber || dataForm.value.CouponUseNumber <= 0)) {
    callback(new Error('请输入每天可用券数量限制'))
  } else {
    callback()
  }
}
let getCouponDeduction = async () => {
  let res: any = await couponDeduction({ MallID: mallId })
  isloading.value = false
  if (res.m == 1) {
    let data = res.d
    if (data.CouponLimitType != 2) {
      data.CouponUseNumberEverytime = undefined
    }
    if (data.CouponLimitType != 1) {
      data.CouponUseNumber = undefined
    }
    dataForm.value = data
  } else {
    ElMessage.error(res.e || '网络异常，请稍后重试')
  }
}

let save = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid: any, fields: any) => {
    if (valid) {
      isloading.value = true
      let res: any = await editCouponRightsSet({ ...dataForm.value })
      if (res.m == 1) {
        getCouponDeduction()
      } else {
        ElMessage.error(res.e || '网络异常，请稍后重试')
        isloading.value = false
      }
    }else {
      console.log('error submit!', fields)
    }
  })
}
let couponLimitTypeChange = (val: any) => {
  let data = dataForm.value
  if (data.CouponLimitType != 2) {
    data.CouponUseNumberEverytime = undefined
  }
  if (data.CouponLimitType != 1) {
    data.CouponUseNumber = undefined
  }
  dataForm.value = data
}
onMounted(() => {
  getCouponDeduction()
})
</script>
<style scoped>
.line_row_title {
  font-size: 16px;
  padding: 10px 0px;
}

.line_span_title {
  color: #999;
  font-size: 14px;
  line-height: 30px;
}

.line_label_title {
  float: left;
  text-align: right;
  width: 100px;
}
</style>

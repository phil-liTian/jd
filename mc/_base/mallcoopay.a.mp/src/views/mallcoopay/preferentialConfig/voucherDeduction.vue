<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>券优惠配置</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" ref="formData" label-width="120px">
            <p class="sub-title">基本配置</p>
            <el-form-item label="基本配置：">
              <p class="s-detail">
                券使用条件将按每个券模板的配置限制，券模板中“适用业务”字段可控制该券模板是否可在买单产品中使用<br /><span style="color: #f00;">备注：</span
                >暂时仅支持代金券
              </p>
            </el-form-item>
            <el-form-item label="智选：">
              <el-switch v-model="formData.IsIntellegent"></el-switch>
              <p class="s-detail" style="margin-top: 10px">
                如用户有可用券，在进入订单页时，将按上方优惠规则使用后（如果上方优惠规则开了智选情况下）还需的实付金额，在不超过下方使用限制的情况下，自动为用户选择能够覆盖当前实付金额的多张券
              </p>
              <p style="color: #f00;">备注：该功能支持的小程序版本号：2.5.53及以上</p>
            </el-form-item>
            <p class="sub-title">优惠配置</p>
            <el-form-item label="基本配置：">
              <el-radio v-model="formData.CouponLimitType" label="0">不限制</el-radio>
              <el-radio v-model="formData.CouponLimitType" label="2"
                >每单可用券数量限制
                <el-input v-model.number="formData.CouponUseNumberEverytime" style="width: 130px;" placeholder="请输入限制数量"></el-input> 张</el-radio
              >
              <el-radio v-model="formData.CouponLimitType" label="1"
                >每天可用券数量限制
                <el-input v-model.number="formData.CouponUseNumber" style="width: 130px;" placeholder="请输入限制数量"></el-input> 张</el-radio
              >
            </el-form-item>
            <p class="sub-title">结算配置</p>

            <el-form-item label="项目补差：">
              <el-switch v-model="formData.EnableAllowance"></el-switch>
              <p class="s-detail">
                开启时将按每个券模板“开启券补差”功能进行补差，每张券项目补差金额即为券“补贴金额”字段补差。请关注本项目资金池余额，余额不足将造成商户补差部分收入无法到账
              </p>
            </el-form-item>
            <p class="sub-title">适用范围</p>
            <el-form-item label="适用买单商户：">
              <p class="s-detail">
                将按每个券模板的配置限制券的适用商户范围
              </p>
            </el-form-item>
            <el-divider></el-divider>
            <el-form-item>
              <el-button type="primary" @click="handleSave('formData')">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { editCouponRightsSet, getCouponRightsSet } from '@/api/pay'
export default {
  components: {},
  data() {
    return {
      MallID: 0,
      formData: {
        CouponLimitType: '0',
        CouponUseNumberEverytime: 0,
        CouponUseNumber: 0,
        IsIntellegent: false,
        EnableAllowance: true,
      },
    }
  },
  created() {},
  mounted() {
    let { mallID, MallID } = this.$route.query
    let M = mallID || MallID
    this.MallID = M - 0
    this.getCouponRightsSet()
  },
  methods: {
    async getCouponRightsSet() {
      let res = await getCouponRightsSet({ MallID: this.MallID })
      if (res.m == 1) {
        let data = res.d
        this.formData.CouponLimitType = data.CouponLimitType + ''
        this.formData.CouponUseNumberEverytime = this.formData.CouponLimitType == '2' ? data.CouponUseNumberEverytime : 0
        this.formData.CouponUseNumber = this.formData.CouponLimitType == '1' ? data.CouponUseNumber : 0
        this.formData.IsIntellegent = data.IsIntellegent
        this.formData.EnableAllowance = data.EnableAllowance
      }
    },
    checkInputs() {
      if (
        (this.formData.CouponLimitType == '1' && (!Number.isInteger(this.formData.CouponUseNumber) || this.formData.CouponUseNumber == 0)) ||
        (this.formData.CouponLimitType == '2' && (!Number.isInteger(this.formData.CouponUseNumberEverytime) || this.formData.CouponUseNumberEverytime == 0))
      ) {
        this.$message.error('请正确输入基本配置')
        return false
      }
      return true
    },
    handleSave(formName) {
      if (this.checkInputs()) {
        this.save()
      }
    },
    async save() {
      this.formData.MallID = this.MallID
      if (this.formData.CouponLimitType == '0') {
        this.formData.CouponUseNumberEverytime = 0
        this.formData.CouponUseNumber = 0
      } else if (this.formData.CouponLimitType == '2') {
        this.formData.CouponUseNumber = 0
      } else if (this.formData.CouponLimitType == '1') {
        this.formData.CouponUseNumberEverytime = 0
      }
      let res = await editCouponRightsSet(this.formData)

      if (res.m == 1) {
        this.$message.success('保存成功')
        this.$router.push({ name: 'configIndex', query: { mallID: this.$route.query.mallID } })
      } else {
        this.$message.error(res.e)
      }
    },
  },
}
</script>

<style lang="scss" scoped></style>

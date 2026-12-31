<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>每满立减券抵扣配置</h1>
      </div>

      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" ref="formData" label-width="120px">
            <p class="sub-title">基本配置</p>
            <el-form-item label="智选：">
              <el-switch v-model="formData.IsIntellegent"></el-switch>
              <p class="s-detail" style="margin-top: 10px">
                如用户有可用券，在进入订单页时，将按上方优惠规则使用后（如果上方优惠规则开了智选情况下）还需的实付金额，在不超过下方使用限制的情况下，自动为用户选择能够覆盖当前实付金额的多张券
              </p>
              <p style="color: #f00;">备注：该功能支持的小程序版本号：2.5.53及以上</p>
            </el-form-item>
            <p class="sub-title">券模板配置</p>
            <el-form-item label="">
              <p style="color: #f00">特别提示：</p>
              <p class="s-detail">1. 券使用条件将按每个券模板的配置限制，券模板中“适用业务”字段可控制该券模板是否可在买单产品中使用</p>
              <p class="s-detail">
                2. 按券模板配置的“满减金额”，限制买单时参与优惠金额<span style="color: #f00">每满足</span
                >此金额即可使用一张，例如：满减金额：100元，参与优惠金额210元，则只可使用2张
              </p>
              <p class="s-detail">
                3.
                如用户在当前买单商户有多个此处配置的券模板的券，则只会展示面额大的券模板的所有券（面额一样时只展示最近即将过期的券模板的所有券），供用户使用；<span
                  style="color: #f00"
                  >即每次买单只能使用一种券模板的多张券进行每满减优惠</span
                >
              </p>
              <p class="s-detail">4. 在此处配置的券模板，将不会在“券优惠”规则中展示并使用</p>
              <p class="s-detail">5. 仅支持代金券类型</p>
            </el-form-item>
            <p class="sub-title">优惠配置</p>
            <el-form-item label="券发放配置">
              <template>
                <div class="inner_head"></div>
                <div class="inner_body">
                  <el-table :data="table.data" class="list-table" stripe :key="formData.type">
                    <!-- <el-table-column prop="TypeName" label="券类型" ></el-table-column> -->
                    <el-table-column prop="RuleNo" label="券模板编号"></el-table-column>
                    <el-table-column prop="Name" label="券名称"></el-table-column>
                    <el-table-column prop="YXQ" label="每满减金额限制" width="164"></el-table-column>
                    <el-table-column prop="cz" label="" width="380">
                      <template slot-scope="scope">
                        <!-- <span>{{ scope.row.YXQ }}</span> -->
                        <div style="display: flex; align-items: center; height: 32px">
                          <el-radio-group v-model="scope.row.yxq">
                            <el-radio :label="1">不限制</el-radio>
                            <el-radio :label="2">每单可用上限</el-radio>
                          </el-radio-group>
                          <span v-if="scope.row.yxq == 2">
                            <el-input-number v-model="scope.row.yxqnumber" controls-position="right" :min="1" :max="999" class="mg-l-5 mg-r-5"></el-input-number
                            >张</span
                          >
                        </div>
                      </template>
                    </el-table-column>
                    <el-table-column label="操作" width="100">
                      <template slot-scope="scope">
                        <el-button type="text" @click="removeTable(scope.row)" :disabled="readonly">删除</el-button>
                      </template>
                    </el-table-column>
                  </el-table>
                  <el-button type="text" icon="el-icon-plus" @click="addTable()" :disabled="readonly">添加券模板</el-button>
                </div>
              </template>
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
              <p class="s-detail">将按每个券模板的配置限制券的适用商户范围</p>
            </el-form-item>
            <el-divider></el-divider>
            <el-form-item>
              <el-button type="primary" @click="handleSave('formData')">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <coupon :obj="objConfig" @getSelectCoupon="getSelectCoupon" @close="dialoghandleClose" v-if="dialogVisible" :show="dialogVisible"></coupon>
  </div>
</template>

<script>
import { editReductionCouponRightsSet, getReductionCouponRightsSet } from '@/api/pay'
import coupon from '@/components/coupon'
import common from '@/utils/common'
import config from '@/utils/config'

export default {
  components: {
    coupon,
  },
  data() {
    return {
      rulesPrice: [
        { required: true, message: '请输入金额', trigger: 'blur' },
        { pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/, message: '请输入正确的格式,可保留两位小数', trigger: 'blur' },
      ],
      readonly: false,
      table: {
        data: [],
        loading: false,
      },
      dialogVisible: false,
      objConfig: {
        url: `${config.coupon}/CVRuleTemp/SelCVRule/ListWhole?mallid={mallid}&platformsToShow=1&type=1&applyChannel=42&isOnlyValidData=false&orgurl=`,
      },
      MallID: 0,
      formData: {
        type: 1,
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
    this.objConfig.url = this.objConfig.url.replace('{mallid}', this.MallID)
    this.getCouponRightsSet()
  },
  methods: {
    limitInputRatio(value, pname, index, name) {
      this.proportionForm[pname][index][name] =
        ('' + value) // 第一步：转成字符串
          .replace(/[^\d^\.]+/g, '') // 第二步：把不是数字，不是小数点的过滤掉
          .replace(/^0+(\d)/, '$1') // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .replace(/^\./, '0.') // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
          .match(/^\d*/g)[0] || '' // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
    },
    limitInput(value, pname, index, name) {
      this.proportionForm[pname][index][name] =
        ('' + value) // 第一步：转成字符串
          .replace(/[^\d^\.]+/g, '') // 第二步：把不是数字，不是小数点的过滤掉
          .replace(/^0+(\d)/, '$1') // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .replace(/^\./, '0.') // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
          .match(/^\d*(\.?\d{0,2})/g)[0] || '' // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
    },
    getSelectCoupon(val) {
      if (!val.returnItem) {
        return false
      }
      var tempArr = this.table.data.filter(x => x.RuleNo == val.returnItem.RuleNo)
      if (tempArr.length > 0) {
        this.$message.error('已添加该券模板，无需重复添加')
        return false
      }
      this.setTableData(val.returnItem)
    },
    setTableData(data) {
      console.log(data)
      // data.IsPwdForVerifyStr = data.IsPwdForVerify ? '是' : '否'
      let Deductible = data.Deductible || ''
      if (Deductible == '') {
        data.YXQ = '无满减门槛'
      } else {
        data.YXQ = `每满${Deductible}元可用一张`
      }
      data.yxq = 1
      data.yxqnumber = 1
      this.table.data.push({ ...data })
    },
    addTable() {
      this.dialogVisible = true
    },
    removeTable(e) {
      let removeID = e.ID,
        i = -1
      for (let index = 0; index < this.table.data.length; index++) {
        const element = this.table.data[index]
        if (element.ID == removeID) {
          i = index
          break
        }
      }
      if (i > -1) {
        this.table.data.splice(i, 1)
      }
    },
    dialoghandleClose() {
      this.dialogVisible = false
    },
    async getCouponRightsSet() {
      let res = await getReductionCouponRightsSet({ MallID: this.MallID })
      if (res.m == 1) {
        let data = res.d
        let tempList = data.RCRightList || []
        tempList.forEach(item => {
          item.ID = item.CouponRuleID
          item.Deductible = (item.Deductible || '') == '' ? '' : common.signFigures(item.Deductible / 100)
          item.RuleNo = item.CouponRuleCode
          item.Name = item.CouponRuleName
          item.YXQ = item.CouponRuleDesc
          item.yxq = item.CouponLimitType
          item.yxqnumber = item.CouponUseNumber
        })
        console.log('tempList', tempList)
        this.table.data = tempList
        this.formData.IsIntellegent = data.IsIntellegent
        this.formData.EnableAllowance = data.EnableAllowance
      }
    },
    checkInputs() {
      if (this.table.data.length == 0) {
        this.$message.error('请添加券模板')
        return false
      }
      for (let index = 0; index < this.table.data.length; index++) {
        const element = this.table.data[index]
        if (element.yxq == 2 && (!Number.isInteger(element.yxqnumber) || element.yxqnumber <= 0)) {
          this.$message.error('请正确输入限制张数')
          return false
        }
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
      let CouponInfo = []
      for (let index = 0; index < this.table.data.length; index++) {
        const element = this.table.data[index]
        let Deductible = element.Deductible || ''
        if (element.Deductible != '') {
          Deductible = common.signFigures(element.Deductible * 100)
        }
        let tempM = {
          CouponRuleID: element.ID,
          CouponRuleCode: element.RuleNo,
          CouponRuleName: element.Name,
          CouponRuleDesc: element.YXQ,
          Deductible: Deductible,
          CouponLimitType: element.yxq,
          CouponUseNumber: element.yxq == 1 ? 0 : element.yxqnumber,
        }
        CouponInfo.push(tempM)
      }
      this.formData.RCRightList = CouponInfo
      console.log(this.formData)
      let res = await editReductionCouponRightsSet(this.formData)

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

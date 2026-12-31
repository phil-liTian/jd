<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>项目会员权益配置</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" ref="formData" label-width="120px">
            <p class="sub-title">基本配置</p>
            <el-form-item label="有效期类型：">
              <el-radio v-model="formData.DateValidityType" :label="item.value" v-for="(item, index) in typeList" :key="index">{{ item.label }}</el-radio>
            </el-form-item>
            <el-form-item label="活动时间段：" v-if="formData.DateValidityType == 2">
              <el-date-picker
                v-model="formData.OrderTime"
                type="daterange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd"
              >
              </el-date-picker>
            </el-form-item>
            <el-form-item label="周期规则：" v-if="formData.DateValidityType == 3">
              <el-select v-model="formData.ConvertTimeType" clearable placeholder="请选择">
                <el-option v-for="(item, index) in ruleList" :key="index" :label="item.label" :value="item.value"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="星期配置：" v-if="formData.DateValidityType == 3 && formData.ConvertTimeType == 3">
              <el-checkbox-group v-model="formData.Days">
                <el-checkbox v-for="(item, index) in daysCheckList" :key="index" :label="item.label">
                  {{ item.value }}
                </el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="智选：">
              <el-switch v-model="formData.IntellectSwitch"></el-switch>
              <p class="s-detail" style="margin-top:10px;">
                如用户有可用积分抵扣，进入订单页时，将按上方优惠规则使用后（如果上方优惠规则开了智选情况下）还需的实付金额，在不超过下方使用限制的情况下，自动为用户选则一档合适的积分进行使用
              </p>
              <p style="color: #f00;">备注：该功能支持的小程序版本号：2.5.53及以上</p>
            </el-form-item>
            <p class="sub-title">优惠配置</p>
            <el-form-item label="优惠类型：">
              <el-radio v-model="formData.DiscountType" :label="item.value" v-for="(item, index) in cTypeList" :key="index">{{ item.label }}</el-radio>
            </el-form-item>
            <el-form-item label="优惠配置：">
              <div v-if="formData.DiscountType == 1">
                <div v-for="(item, index) in formData.MemberRightsListDesc" :key="index">
                  <el-form-item
                    style="display: inline-block;"
                    :label="item.CardTypeName"
                    :prop="'MemberRightsListDesc.' + index + '.Discount'"
                    :rules="rulesDiscount"
                    ><el-input class="c-input" v-model="item.Discount" @input="limitInput($event, 'MemberRightsListDesc', index, 'Discount')"></el-input>
                    折</el-form-item
                  >，单笔上限
                  <el-form-item style="display: inline-block;" label="" :prop="'MemberRightsListDesc.' + index + '.UpperLimit'" :rules="rulesPrice"
                    ><el-input class="c-input" v-model="item.UpperLimit" @input="limitInput($event, 'MemberRightsListDesc', index, 'UpperLimit')"></el-input>
                    元</el-form-item
                  >
                </div>
                <p class="s-detail">请输入每笔折扣比例，如7.5折即优惠25%，折扣最高不超过单笔优惠上限</p>
              </div>
              <div v-if="formData.DiscountType == 2">
                <div v-for="(item, index) in formData.MemberRightsListDesc" :key="index">
                  <el-form-item :label="item.CardTypeName" :prop="'MemberRightsListDesc.' + index + '.Amount'" :rules="rulesPrice"
                    ><el-input class="c-input" v-model="item.Amount" @input="limitInput($event, 'MemberRightsListDesc', index, 'Amount')"></el-input>
                    元</el-form-item
                  >
                </div>
              </div>
            </el-form-item>
            <el-form-item label="优惠可享频率：">
              <el-radio v-model="formData.UseFrequency" :label="item.value" v-for="(item, index) in mTypeList" :key="index">{{ item.label }}</el-radio>
              <span style="margin-top: 10px;" v-if="formData.UseFrequency == 2">
                <el-button type="primary" plain @click="handleResetRecord" style="margin-right: 10px;">重置记录</el-button>
                <span class="s-detail">每个会员首笔买单才能享受该权益，重置记录后，将不再统计此前用户消费，用户可享受此优惠</span>
              </span>
            </el-form-item>
            <p class="sub-title">结算配置</p>
            <el-form-item label="项目补差：">
              <el-checkbox-group v-model="formData.EnableAllowance">
                <el-checkbox label="启用项目补差"></el-checkbox>
              </el-checkbox-group>
              <p class="s-detail">
                开启项目补差后，优惠将按下方配置由项目承担一部分，从项目预充值资金池内实时划拨资金用于补贴订单的优惠部分。请关注本项目资金池余额，余额不足将造成商户补差部分收入无法到账
              </p>
            </el-form-item>
            <el-form-item label="项目补差比例：" v-if="formData.EnableAllowance">
              <div><el-input style="width:150px;" v-model="formData.AllowanceRatio" @input="limitInputRatio($event, 'AllowanceRatio')"></el-input> %</div>
              <p class="s-detail">例如：项目补差比例80%时，此优惠规则为用户提供10元优惠，项目即承担8元，商户少收2元以实现优惠</p>
            </el-form-item>
            <el-form-item label="补差预算上限：" v-if="formData.EnableAllowance">
              <el-checkbox-group v-model="formData.EnableAllowanceUpperLimit">
                <el-checkbox label="开启补差预算控制"></el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="预算上限：" v-if="formData.EnableAllowance && formData.EnableAllowanceUpperLimit">
              <div>
                <el-input
                  style="width:150px;"
                  v-model="formData.AllowanceUpperLimitAmountDesc"
                  @input="limitInputRatio($event, 'AllowanceUpperLimitAmountDesc')"
                ></el-input>
                元 已使用预算：{{ formData.HasUsedBudget }}元
                <el-button type="primary" plain @click="handleReCalc">重置预算</el-button>
              </div>
              <p class="s-detail">预算达到上限后，将不再为后续用户提供此优惠。重置预算后将重新开始统计</p>
            </el-form-item>
            <p class="sub-title">适用范围</p>
            <el-form-item label="适用买单商户：">
              <div>
                <el-link type="primary" style="margin-right: 40px;" v-if="selectData.length == 0" @click="handleSelectShopData"
                  >请选择优惠规则适用商户 ></el-link
                >
                <el-link type="primary" v-else @click="handleSelectShopData">已选择{{ selectData.length }}个适用商户，点击修改 ></el-link>
              </div>
              <p class="s-detail">选择商户需要开通开通买单产品，用户在买单产品中发起买单，即可享受商户优惠配置</p>
            </el-form-item>
            <el-divider></el-divider>
            <el-form-item>
              <el-button type="primary" @click="handleSave('formData')">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog title="提示" :visible.sync="dialogVisible" width="30%">
      <span v-if="dialogType == 1">将重置此前所有会员首笔买单记录，使得所有用户都可再次享受此优惠</span>
      <span v-if="dialogType == 2">将重置此前统计的预算已使用金额，开始重新统计</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="handleConfirm">确 定</el-button>
      </span>
    </el-dialog>

    <select-shop ref="selectShopRef" @select="getSelectShop" :data="selectData" :mid="MallID"></select-shop>
  </div>
</template>

<script>
import SelectShop from '@/components/SelectShop'
import common from '@/utils/common'
import { editMemberRightsSet, getMemberRightsSet, editMemberRightsSetTime } from '@/api/pay'
export default {
  components: {
    SelectShop,
  },
  data() {
    return {
      dialogType: '',
      dialogVisible: false,
      daysCheckList: [
        {
          value: '周一',
          label: 1,
        },
        {
          value: '周二',
          label: 2,
        },
        {
          value: '周三',
          label: 3,
        },
        {
          value: '周四',
          label: 4,
        },
        {
          value: '周五',
          label: 5,
        },
        {
          value: '周六',
          label: 6,
        },
        {
          value: '周日',
          label: 0,
        },
      ],
      ruleList: [
        {
          label: '工作日',
          value: 2,
        },
        {
          label: '节假日',
          value: 1,
        },
        {
          label: '指定星期',
          value: 3,
        },
      ],
      typeList: [
        {
          label: '长期优惠',
          value: 1,
        },
        {
          label: '定期优惠',
          value: 2,
        },
        {
          label: '周期优惠',
          value: 3,
        },
      ],
      cTypeList: [
        {
          label: '折扣优惠',
          value: 1,
        },
        {
          label: '每笔金额优惠',
          value: 2,
        },
      ],
      mTypeList: [
        {
          label: '不限制',
          value: 0,
        },
        {
          label: '每日首笔',
          value: 1,
        },
        {
          label: '每会员首笔',
          value: 2,
        },
      ],
      formData: {
        DateValidityType: 1,
        OrderTime: [],
        ConvertTimeType: '',
        DiscountType: 1,
        UseFrequency: 0,
        EnableAllowance: false,
        AllowanceRatio: 0,
        EnableAllowanceUpperLimit: false,
        AllowanceUpperLimitAmountDesc: 0,
        AllowanceUpperLimitAmount: 0,
        MemberRightsListDesc: [],
        MemberRightsList: [],
        HasUsedBudget: 0,
        Days: [],
        IntellectSwitch: true,
      },
      MallID: 0,
      selectData: [],
      rulesDiscount: [
        { required: true, message: '请输入折扣', trigger: 'blur' },
        { pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/, message: '请输入正确的格式,可保留两位小数', trigger: 'blur' },
      ],
      rulesPrice: [
        { required: true, message: '请输入金额', trigger: 'blur' },
        { pattern: /(^[1-9]([0-9]+)?(\.[0-9]{1,2})?$)|(^(0){1}$)|(^[0-9]\.[0-9]([0-9])?$)/, message: '请输入正确的格式,可保留两位小数', trigger: 'blur' },
      ],
    }
  },
  created() {
    let { MallID, mallID } = this.$route.query
    this.MallID = MallID || mallID
  },
  mounted() {
    this.getMemberRightsSet()
  },
  methods: {
    limitInputRatio(value, name) {
      this.formData[name] =
        ('' + value) // 第一步：转成字符串
          .replace(/[^\d^\.]+/g, '') // 第二步：把不是数字，不是小数点的过滤掉
          .replace(/^0+(\d)/, '$1') // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .replace(/^\./, '0.') // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
          .match(/^\d*/g)[0] || '' // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
    },
    limitInput(value, pname, index, name) {
      this.formData[pname][index][name] =
        ('' + value) // 第一步：转成字符串
          .replace(/[^\d^\.]+/g, '') // 第二步：把不是数字，不是小数点的过滤掉
          .replace(/^0+(\d)/, '$1') // 第三步：第一位0开头，0后面为数字，则过滤掉，取后面的数字
          .replace(/^\./, '0.') // 第四步：如果输入的第一位为小数点，则替换成 0. 实现自动补全
          .match(/^\d*(\.?\d{0,2})/g)[0] || '' // 第五步：最终匹配得到结果 以数字开头，只有一个小数点，而且小数点后面只能有0到2位小数
    },
    async getMemberRightsSet() {
      let res = await getMemberRightsSet({ MallID: this.MallID })
      console.log(res)
      if (res.m == 1) {
        let data = res.d
        let tempCardScoreSetList = data.MemberRightsList || []
        tempCardScoreSetList.forEach(item => {
          item.Amount = common.signFigures(item.Amount / 100)
          item.UpperLimit = common.signFigures(item.UpperLimit / 100)
        })
        this.formData.MemberRightsListDesc = tempCardScoreSetList
        this.formData.DateValidityType = data.DateValidityType
        this.formData.DiscountType = data.DiscountType
        this.formData.StartTime = data.StartTime || ''
        this.formData.EndTime = data.EndTime || ''
        if (this.formData.DateValidityType == 2) {
          this.formData.OrderTime.push(`${this.formData.StartTime}`)
          this.formData.OrderTime.push(`${this.formData.EndTime}`)
        } else if (this.formData.DateValidityType == 3) {
          this.formData.ConvertTimeType = data.ConvertTimeType
          if (this.formData.ConvertTimeType == 3) {
            this.formData.Days = data.Days || []
          }
        }
        this.formData.IntellectSwitch = data.IsIntellegent
        this.formData.UseFrequency = data.UseFrequency
        this.formData.EnableAllowance = data.EnableAllowance
        this.formData.AllowanceRatio = data.EnableAllowance ? data.AllowanceRatio : 0
        this.formData.EnableAllowanceUpperLimit = this.formData.EnableAllowance && data.EnableAllowanceUpperLimit
        this.formData.AllowanceUpperLimitAmountDesc = this.formData.EnableAllowanceUpperLimit ? common.signFigures(data.AllowanceUpperLimitAmount / 100) : 0
        // this.formData.AllowanceUpperLimitAmount = this.formData.EnableAllowanceUpperLimit ? common.signFigures(data.AllowanceUpperLimitAmount / 100) : 0
        if (this.formData.EnableAllowanceUpperLimit) {
          // 已使用预算
          this.formData.HasUsedBudget = common.signFigures(data.HasUsedBudget / 100)
        }
        this.formData.shopNums = data.ShopIds == null ? 0 : data.ShopIds.length
        this.selectData = data.ShopIds == null ? [] : data.ShopIds
        console.log(this.formData)
      }
    },
    getSelectShop(e) {
      this.selectData = e
    },
    handleSelectShopData() {
      this.$refs.selectShopRef.show()
    },
    handleResetRecord() {
      this.dialogType = 1
      this.dialogVisible = !this.dialogVisible
    },
    handleReCalc() {
      this.dialogType = 2
      this.dialogVisible = !this.dialogVisible
    },
    handleConfirm() {
      this.handleTime(this.dialogType)
    },
    async handleTime(type) {
      let postData = {
        MallID: this.MallID,
        EditTimeType: type,
      }
      let res = await editMemberRightsSetTime(postData)
      if (res.m == 1) {
        this.formData.HasUsedBudget = 0
        this.$message.success('操作成功')
      } else {
        this.$message.error(res.e)
      }
      this.dialogVisible = !this.dialogVisible
    },
    handleSave(formName) {
      // 前置判断
      if (this.checkModel()) {
        this.$refs[formName].validate(valid => {
          if (valid) {
            this.save()
          } else {
            this.$message({
              type: 'error',
              message: '保存失败，请检查数据填写是否正确！',
              offset: 80,
            })
          }
        })
      }
    },
    checkModel() {
      let flag = true,
        msg = ''
      if (this.formData.DateValidityType == 3) {
        if (this.formData.ConvertTimeType == '') {
          msg += `周期优惠必须选择周期规则|`
          flag = false
        } else if (this.formData.ConvertTimeType == 3 && !this.formData.Days.length) {
          msg += `周期优惠必须选择星期配置|`
          flag = false
        }
      }

      if (this.formData.EnableAllowance && this.formData.AllowanceRatio == 0) {
        msg += `请输入启用补差比例|`
        flag = false
      }
      if (
        this.formData.EnableAllowance &&
        this.formData.AllowanceRatio != 0 &&
        this.formData.EnableAllowanceUpperLimit &&
        this.formData.AllowanceUpperLimitAmountDesc == 0
      ) {
        msg += `请输入预算上限|`
        flag = false
      }
      if (this.selectData.length == 0) {
        msg += `请选择适用买单商户|`
        flag = false
      }
      if (!flag) {
        msg = msg.substring(0, msg.length - 1)
        this.$message.error(msg)
      }
      return flag
    },
    async save() {
      // debugger
      this.formData.MallID = this.MallID
      switch (this.formData.DateValidityType) {
        case 1:
          this.formData.ConvertTimeType = 0
          this.formData.Days = []
          this.formData.StartTime = ''
          this.formData.EndTime = ''
          break
        case 2:
          this.formData.ConvertTimeType = 0
          this.formData.Days = []
          let t = this.formData.OrderTime
          this.formData.StartTime = t[0]
          this.formData.EndTime = t[1]
          break
        case 3:
          this.formData.StartTime = ''
          this.formData.EndTime = ''
          break
      }
      this.formData.IsIntellegent = this.formData.IntellectSwitch
      let tempArr = JSON.parse(JSON.stringify(this.formData.MemberRightsListDesc || []))
      tempArr.forEach(item => {
        item.Amount = common.signFigures(item.Amount * 100)
        item.UpperLimit = common.signFigures(item.UpperLimit * 100)
      })
      this.formData.MemberRightsList = tempArr
      this.formData.AllowanceUpperLimitAmount = this.formData.AllowanceUpperLimitAmountDesc * 100
      if (!this.formData.EnableAllowance) {
        this.formData.AllowanceRatio = 0
        this.formData.EnableAllowanceUpperLimit = false
        this.formData.AllowanceUpperLimitAmount = 0
      } else if (!this.formData.EnableAllowanceUpperLimit) {
        this.formData.AllowanceUpperLimitAmount = 0
      }
      this.formData.ShopIds = this.selectData
      console.log('this.formData', this.formData)
      let res = await editMemberRightsSet(this.formData)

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

<style lang="scss" scoped>
.c-item {
  font-size: 14px;
  padding: 10px 0;
}
.c-input {
  width: 100px;
}
</style>

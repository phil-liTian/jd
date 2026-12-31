<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>买单随机立减配置</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" ref="formData" label-width="120px">
            <p class="sub-title">基本配置</p>
            <el-form-item label="有效期类型：">
              <el-radio
                @change="DateValidityTypeChange"
                v-model="formData.DateValidityType"
                :label="item.value"
                v-for="(item, index) in typeList"
                :key="index"
                >{{ item.label }}</el-radio
              >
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
            <p class="sub-title">优惠配置</p>
            <el-form-item label-width="150px" label="优惠前端显示名称：">
              <div><el-input style="width:150px;" v-model="formData.DiscountName"></el-input></div>
              <p class="s-detail">例如：买单随机立减。最长不超过10个中文字</p>
            </el-form-item>
            <el-form-item label-width="150px" label="随机立减规则：">
              <p class="s-detail">
                为用户在下列尚有预算的随机立减规则中选择一个，并且按规则随机一个金额，除非用户交易成功，否则不会为该用户更新随机立减的优惠金额
              </p>
              <el-button type="primary" plain @click="handleReCalc" style="margin-right:10px;margin-bottom:20px;">重置已使用预算</el-button>
              <div class="ruleGroup" v-for="(item, index) in formData.RandomItemParmListDesc" :key="index">
                <div class="disflex">
                  <div class="ruleName">随机立减规则{{ index + 1 }}</div>
                  <div>
                    <el-form-item>
                      <el-button type="danger" plain @click="handleDeleteItem(index)">删除规则</el-button>
                    </el-form-item>
                  </div>
                </div>
                <el-form-item label="预算">
                  <el-col class="line" :span="10">
                    <el-form-item :prop="'RandomItemParmListDesc.' + index + '.Budget'" :rules="rulesPrice">
                      <el-input class="c-input" v-model="item.Budget" @input="limitInput($event, 'RandomItemParmListDesc', index, 'Budget')"></el-input>
                    </el-form-item>
                  </el-col>
                  <el-col class="line c-unit" :span="2">元</el-col>
                  <el-col :span="12"> 已使用预算：{{ item.HasUsedBudget }}元 </el-col>
                </el-form-item>
                <el-form-item label="立减区间">
                  <el-col class="line" :span="10">
                    <el-form-item :prop="'RandomItemParmListDesc.' + index + '.BugdegMin'" :rules="rulesPrice">
                      <el-input class="c-input" v-model="item.BugdegMin" @input="limitInput($event, 'RandomItemParmListDesc', index, 'BugdegMin')"></el-input>
                    </el-form-item>
                  </el-col>
                  <el-col class="line c-unit" :span="2">至</el-col>
                  <el-col class="line" :span="10">
                    <el-form-item :prop="'RandomItemParmListDesc.' + index + '.BugdegMax'" :rules="rulesPrice">
                      <el-input class="c-input" v-model="item.BugdegMax" @input="limitInput($event, 'RandomItemParmListDesc', index, 'BugdegMax')"></el-input>
                    </el-form-item>
                  </el-col>
                  <el-col class="line c-unit" :span="2">元</el-col>
                </el-form-item>
              </div>
              <div v-if="formData.RandomItemParmListDesc.length < 10">
                <el-form-item>
                  <el-button type="primary" plain @click="handleAddItem()">添加规则</el-button>
                </el-form-item>
              </div>
            </el-form-item>
            <el-form-item label-width="150px" label="优惠可享频率：">
              <el-radio v-model="formData.UnLimitType" label="0">不限制</el-radio>
              <el-radio v-model="formData.UnLimitType" label="1"
                >每人/天 <el-input v-model.number="formData.DailyPersonLimit" style="width: 130px;" placeholder="请输入限制数量"></el-input> 次</el-radio
              >
              <el-radio v-if="formData.DateValidityType == 2" v-model="formData.UnLimitType" label="2"
                >活动期间 <el-input v-model.number="formData.PeriodLimit" style="width: 130px;" placeholder="请输入限制数量"></el-input> 次</el-radio
              >
              <span style="margin-top: 10px;" v-if="formData.UnLimitType == 2">
                <el-button type="primary" plain @click="handleResetRecord" style="margin-right: 10px;">重置记录</el-button>
              </span>
              <p class="s-detail" style="margin-top:10px;">因买单用户可以反复下单，建议有频次限制，避免用户反复刷新来获取较好的随机金额</p>
            </el-form-item>
            <el-form-item label-width="150px" label="可享用户类型：">
              <el-radio v-model="formData.UseType" :label="item.value" v-for="(item, index) in uTypeList" :key="index">{{ item.label }}</el-radio>
              <p class="s-detail" style="margin-top:10px;">
                该优惠规则为活动型优惠，与会员权益有本质区别，为尽可能提高活动覆盖人员，降低用户门槛促进成交，建议所有人都可享受
              </p>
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
              <div>
                <el-input class="c-input" style="width:150px;" v-model="formData.AllowanceRatio" @input="limitInputRatio($event, 'AllowanceRatio')"></el-input>
                %
              </div>
              <p class="s-detail">例如：项目补差比例80%时，此优惠规则为用户提供10元优惠，项目即承担8元，商户少收2元以实现优惠</p>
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
      <span v-if="dialogType == 2">将重置所有随机立减规则的已使用预算为0</span>
      <span v-if="dialogType == 1">将重置活动期间的使用次数，开始重新统计</span>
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
import { editRandomRightsSet, getRandomRightsSet, editRandomReductionSetTime } from '@/api/pay'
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
      uTypeList: [
        {
          label: '所有人（包括游客）',
          value: '0',
        },
        {
          label: '用户或会员',
          value: '1',
        },
      ],
      formData: {
        DiscountName: '',
        DateValidityType: '0',
        OrderTime: [],
        ConvertTimeType: '',
        UnLimitType: '0',
        EnableAllowance: false,
        AllowanceRatio: 0,
        Days: [],
        UseType: '0',
        RandomItemParmListDesc: [],
        RandomItemParmList: [],
        DailyPersonLimit: 0,
        PeriodLimit: 0,
      },
      MallID: 0,
      selectData: [],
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
    this.getRandomRightsSet()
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
    DateValidityTypeChange(labelV) {
      if (labelV != 2 && this.formData.UnLimitType == 2) {
        this.formData.UnLimitType = '0'
      }
    },
    handleDeleteItem(index) {
      this.formData.RandomItemParmListDesc.splice(index, 1)
    },
    handleAddItem() {
      let item = {
        BugdegMin: '',
        BugdegMax: '',
        Budget: '',
        HasUsedBudget: 0,
      }
      this.formData.RandomItemParmListDesc.push(item)
    },
    async getRandomRightsSet() {
      let res = await getRandomRightsSet({ MallID: this.MallID })
      console.log(res)
      if (res.m == 1) {
        let data = res.d

        this.formData.DateValidityType = data.DateValidityType
        this.formData.StartTime = data.StartTime || ''
        this.formData.EndTime = data.EndTime || ''
        if (this.formData.DateValidityType == 2) {
          this.formData.OrderTime.push(`${this.formData.StartTime}`)
          this.formData.OrderTime.push(`${this.formData.EndTime}`)
        } else if (this.formData.DateValidityType == 3) {
          this.formData.ConvertTimeType = data.ConvertTimeType == 0 ? '' : data.ConvertTimeType
          if (this.formData.ConvertTimeType == 3) {
            this.formData.Days = data.Days || []
          }
        }
        this.formData.DiscountName = data.DiscountName
        let tempSetList = data.RandomItemParmList || []
        tempSetList.forEach(item => {
          item.BugdegMin = common.signFigures(item.BugdegMin / 100)
          item.BugdegMax = common.signFigures(item.BugdegMax / 100)
          item.HasUsedBudget = common.signFigures(item.HasUsedBudget / 100)
          item.Budget = common.signFigures(item.Budget / 100)
        })
        this.formData.RandomItemParmListDesc = tempSetList

        this.formData.UnLimitType = data.LimitType + ''
        this.formData.DailyPersonLimit = data.DailyPersonLimit
        this.formData.PeriodLimit = data.PeriodLimit
        this.formData.UseType = data.UseType + ''
        this.formData.EnableAllowance = data.EnableAllowance
        this.formData.AllowanceRatio = data.EnableAllowance ? data.AllowanceRatio : 0
        // this.formData.AllowanceUpperLimitAmount = this.formData.EnableAllowanceUpperLimit ? common.signFigures(data.AllowanceUpperLimitAmount / 100) : 0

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
      let res = await editRandomReductionSetTime(postData)
      if (res.m == 1) {
        this.$message.success('操作成功')
        this.getRandomRightsSet()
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
      if (common.getLength(this.formData.DiscountName) > 20) {
        msg += `请检查优惠前端显示名称长度|`
        flag = false
      }
      if (this.formData.DateValidityType == 3) {
        if (this.formData.ConvertTimeType == '') {
          msg += `周期优惠必须选择周期规则|`
          flag = false
        } else if (this.formData.ConvertTimeType == 3 && !this.formData.Days.length) {
          msg += `周期优惠必须选择星期配置|`
          flag = false
        }
      } else if (this.formData.DateValidityType == 2 && this.formData.OrderTime.length != 2) {
        msg += `活动时间段必须选择|`
        flag = false
      }

      if (this.formData.EnableAllowance && this.formData.AllowanceRatio == 0) {
        msg += `请输入启用补差比例|`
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
      let tempArr = JSON.parse(JSON.stringify(this.formData.RandomItemParmListDesc || []))
      let flag = true
      tempArr.forEach(item => {
        item.BugdegMin = common.signFigures(item.BugdegMin * 100)
        item.BugdegMax = common.signFigures(item.BugdegMax * 100)
        item.Budget = common.signFigures(item.Budget * 100)
        item.HasUsedBudget = common.signFigures(item.HasUsedBudget * 100)
        item.LeftBudget = item.Budget - item.HasUsedBudget
        flag = flag && (item.Budget >= item.BugdegMax || item.Budget < item.HasUsedBudget)
      })
      this.formData.RandomItemParmList = tempArr
      this.formData.UnLimit = this.formData.UnLimitType != 0
      this.formData.LimitType = this.formData.UnLimitType
      if (this.formData.UnLimit) {
        if (this.formData.UnLimitType == 1) {
          this.formData.PeriodLimit = 0
        } else if (this.formData.UnLimitType == 2) {
          this.formData.DailyPersonLimit = 0
        }
      }
      if (!flag) {
        this.$message.error(`预算不能小于区间最大值且不能小于已使用预算`)
        return
      }
      this.formData.MemberRightsList = tempArr
      if (!this.formData.EnableAllowance) {
        this.formData.AllowanceRatio = 0
      }
      this.formData.ShopIds = this.selectData
      console.log('this.formData', this.formData)
      let res = await editRandomRightsSet(this.formData)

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
  width: 100%;
}
.c-unit {
  text-align: center;
}
.disflex {
  display: flex;
}
.ruleGroup {
  width: 500px;
  border-bottom: 1px solid #eee;
  margin-bottom: 10px;
}
.ruleGroup:last-child {
  border-bottom: none;
}
.ruleName {
  min-width: 120px;
  text-align: right;
  margin-right: 15px;
}
</style>

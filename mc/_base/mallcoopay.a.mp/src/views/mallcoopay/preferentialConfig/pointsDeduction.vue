<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>项目积分抵扣配置</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" ref="formData" :rules="rules" label-width="150px">
            <p class="sub-title">基本配置</p>
            <el-form-item label="有效期类型：">
              <el-radio-group v-model="formData.DateValidityType" @change="handleDateValidityTypeChange">
                <el-radio label="1">长期优惠</el-radio>
                <el-radio label="2">定期优惠</el-radio>
                <el-radio label="3">周期优惠</el-radio>
              </el-radio-group>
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
            <el-form-item v-if="formData.DateValidityType == 3" label="周期规则：">
              <el-select v-model="formData.ConvertTimeType" clearable placeholder="请选择">
                <el-option v-for="(item, index) in TypeList" :key="index" :label="item.label" :value="item.value"></el-option>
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
            <el-form-item label="0元限制">
              <el-switch v-model="formData.ZeroLimitSwitch"></el-switch>
              <p class="s-detail" style="margin-top:10px;">
                开启时，用户在订单页打开积分使用的列表时，只能选用刚好覆盖当前实付金额的一档积分兑换选项，此选项之上更大的积分使用选项会被禁用，避免用户超额使用积分
              </p>
              <p style="color: #f00;">备注：该功能支持的小程序版本号：2.5.53及以上</p>
            </el-form-item>
            <p class="sub-title">优惠配置</p>
            <el-form-item label="积分兑换比例配置：">
              <p v-for="(item, index) in CardSetList" :key="index">
                <el-link type="primary" @click="handleShowConfigDialog(index)">{{ item.CardGradeTitle }}积分兑换比例 ></el-link>
              </p>
            </el-form-item>
            <el-form-item label="积分使用限制：">
              <el-row :span="24">
                <el-col :span="1">
                  <el-switch v-model="formData.HasQuanType"></el-switch>
                </el-col>
                <el-col :span="23">
                  <template v-if="formData.HasQuanType">
                    <el-col :span="7">
                      <el-checkbox label="参与优惠金额须满" v-model="formData.IsUpperThreshold"></el-checkbox>&nbsp;
                      <el-form-item label="" prop="UpperThreshold" style="display: inline-block;">
                        <el-input v-model="formData.UpperThresholdDesc" v-input.float="2" style="width: 100px;" placeholder="请输入限制金额"></el-input>
                        元
                      </el-form-item>
                    </el-col>
                    <el-col :span="7">
                      <el-checkbox label="每天积分可抵扣次数" v-model="formData.UsedBonusDailyLimitBool"></el-checkbox>&nbsp;
                      <el-form-item label="" prop="UsedBonusDailyLimit" style="display: inline-block;">
                        <el-input v-model="formData.UsedBonusDailyLimit" v-input.int style="width: 100px;" placeholder="请输入限制数量"></el-input>
                        次
                      </el-form-item>
                    </el-col>
                    <el-col :span="10" v-if="formData.DateValidityType == 2">
                      <el-checkbox label="活动时间内积分可抵扣次数" v-model="formData.FixedUsedLimitBool"></el-checkbox>&nbsp;
                      <el-form-item label="" prop="FixedUsedLimit" style="display: inline-block;">
                        <el-input v-model="formData.FixedUsedLimit" v-input.int style="width: 100px;" placeholder="请输入限制数量"></el-input>
                        次<el-button style="margin-left: 10px;" type="primary" @click="dialogVisibleReset1 = true">重置参与次数</el-button>
                      </el-form-item>
                      <div class="s-detail">
                        每次活动都需要手动点击重置参与次数
                      </div>
                    </el-col>
                    <el-col :span="10">
                      <el-checkbox label="每笔可用积分最多不超过买单金额的" v-model="formData.UsedBonusEverytimeLimitBool"></el-checkbox>&nbsp;
                      <el-form-item label="" prop="UsedBonusEverytimeLimitPer" style="display: inline-block;">
                        <el-input placeholder="请输入1-100的整数" v-input.int v-model="formData.UsedBonusEverytimeLimitPer" style="width: 100px;" />&nbsp;%
                      </el-form-item>
                      <div class="s-detail">
                        如按比例计算后不满上方配置的最小兑换档位则会显示“买单金额未达门槛值”
                      </div>
                    </el-col>
                  </template>
                </el-col>
              </el-row>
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
              <div><el-input v-model="formData.AllowanceRatio" style="width:150px;" v-input.float="2"></el-input> %</div>
              <p class="s-detail">例如：项目补差比例80%时，此优惠规则为用户提供10元优惠，项目即承担8元，商户少收2元以实现优惠。</p>
            </el-form-item>
            <el-form-item label="补差预算上限：" v-if="formData.EnableAllowance">
              <el-checkbox-group v-model="formData.EnableAllowanceUpperLimit">
                <el-checkbox label="开启补差预算控制"></el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="预算上限：" v-if="formData.EnableAllowance && formData.EnableAllowanceUpperLimit">
              <div>
                <el-input style="width:150px;" v-model="formData.AllowanceUpperLimitAmountDesc" v-input.float="2"></el-input>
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
              <el-button type="primary" @click="handleSave">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog :title="dialogTitle" :visible.sync="dialogVisible" width="48%">
      <div>
        <div>
          每 <el-input v-model="totalPoints" style="width: 100px;" v-input.int></el-input> 积分,抵扣
          <el-input v-model="totalPrice" style="width: 100px;" v-input.float="2"></el-input> 元，抵扣上限
          <el-input v-model="maxPrice" style="width: 100px;" v-input.float="2"></el-input> 元
          <el-button style="margin-left: 10px;" type="primary" @click="generaPointList">立即生成</el-button>
        </div>
        <p class="s-detail" style="margin-top: 20px;">
          可使用上方工具生成积分抵扣档位，也可手动设置每档积分抵扣金额比例。手动设置更为灵活，甚至可以设成梯度不同的兑换比例
        </p>

        <div style="margin-top: 20px;">
          <el-form :inline="true" :model="proportionForm" ref="proportionForm">
            <div style="margin-top: 20px;" v-for="(item, index) in proportionForm.proportionList" :key="index">
              {{ index + 1 }}.<el-form-item :prop="'proportionList.' + index + '.Score'" :rules="rules.proportionListScore"
                >使用积分数 <el-input v-model="item.Score" style="width: 100px;" v-input.int></el-input> 积分</el-form-item
              >，<el-form-item :prop="'proportionList.' + index + '.Price'" :rules="rules.proportionListPrice"
                >抵扣 <el-input v-model="item.Price" style="width: 100px;" v-input.float="2"></el-input> 元</el-form-item
              >
              <el-button type="danger" plain @click="handleDeleteItem(index)" style="margin-left: 10px;">删除</el-button>
            </div>
          </el-form>
          <el-button style="margin-top: 20px;" type="primary" icon="el-icon-plus" @click="handleAddItem">增加</el-button>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">关闭</el-button>
        <el-button type="primary" @click="handleSaveSetting('proportionForm')">保存</el-button>
      </span>
    </el-dialog>

    <el-dialog title="提示" :visible.sync="dialogVisibleReset" width="30%">
      <span>将重置此前统计的预算已使用金额，开始重新统计</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisibleReset = false">取 消</el-button>
        <el-button type="primary" @click="handleConfirm">确 定</el-button>
      </span>
    </el-dialog>

    <el-dialog title="提示" :visible.sync="dialogVisibleReset1" width="30%">
      <span>将重置活动期间用户的参与次数，开始重新统计</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisibleReset1 = false">取 消</el-button>
        <el-button type="primary" @click="handleConfirm1">确 定</el-button>
      </span>
    </el-dialog>

    <select-shop ref="selectShopRef" @select="getSelectShop" :data="selectData" :mid="mallID"></select-shop>
  </div>
</template>

<script>
import SelectShop from '@/components/SelectShop'
import { editBonusRightsSet, getBonusRightsSet, getShopList, editBonusRightsSetTime, resetFixedUsedLimit } from '@/api/pay'
import common from '@/utils/common'
export default {
  components: {
    SelectShop,
  },
  data() {
    var validateNumer = (rule, value, callback) => {
      let num = +value
      if (num !== '' && (num < 0 || num > 100000000)) {
        callback(new Error(rule.message))
      } else {
        callback()
      }
    }

    var validateNumer0To100 = (rule, value, callback) => {
      let num = +value
      if (this.formData.UsedBonusEverytimeLimitBool && num !== '' && (num < 1 || num > 100)) {
        callback(new Error(rule.message))
      } else {
        callback()
      }
    }

    return {
      mallID: 0,
      dialogVisibleReset: false,
      dialogVisibleReset1: false,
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
      TypeList: [
        {
          label: '工作日',
          value: '2',
        },
        {
          label: '节假日',
          value: '1',
        },
        {
          label: '指定周期',
          value: '3',
        },
      ],
      formData: {
        DateValidityType: '1',
        OrderTime: [],
        Type: '0',
        ConvertTimeType: '',
        HasQuanType: false,
        UsedBonusEverytimeLimitPer: 0,
        UsedBonusDailyLimit: 0,
        EnableAllowance: false,
        AllowanceRatio: 0,
        EnableAllowanceUpperLimit: false,
        AllowanceUpperLimitAmountDesc: 0,
        AllowanceUpperLimitAmount: 0,
        HasUsedBudget: 0,
        shopNums: 0,
        Days: [],
        StartTime: '',
        EndTime: '',
        IntellectSwitch: true, //智选开关
        ZeroLimitSwitch: true,
        IsUpperThreshold: false,
        UpperThreshold: 0,
        UpperThresholdDesc: 0,
        FixedUsedLimit: 0,
        UsedBonusDailyLimitBool: false,
        UsedBonusEverytimeLimitBool: false,
        FixedUsedLimitBool: false,
      },
      rules: {
        UpperThreshold: [{ required: true, message: '请输入限制金额', trigger: 'blur' }],
        UsedBonusDailyLimit: [{ required: true, message: '请输入限制数量', trigger: 'blur' }],
        FixedUsedLimit: [{ required: true, message: '请输入限制数量', trigger: 'blur' }],
        UsedBonusEverytimeLimitPer: [{ required: true, message: '请输入限制比例，支持1-100整数', validator: validateNumer0To100, trigger: 'blur' }],
        proportionListScore: [
          { required: true, message: '请输入积分', trigger: 'blur' },
          {
            trigger: 'blur',
            validator: validateNumer,
            message: '请输入0-100000000积分',
          },
        ],
        proportionListPrice: [
          { required: true, message: '请输入金额', trigger: 'blur' },
          {
            trigger: 'blur',
            validator: validateNumer,
            message: '请输入0-100000000金额',
          },
        ],
      },
      dialogTitle: '',
      dialogVisible: false,
      proportionForm: {
        proportionList: [],
      },
      CardSetList: [],
      maxPrice: '',
      totalPrice: '',
      totalPoints: '',
      curHandleCard: {},
      CardScoreSetList: [],
      selectData: [],
    }
  },
  created() {
    let { MallID, mallID } = this.$route.query
    this.mallID = MallID || mallID
  },
  mounted() {
    let { mallID, MallID } = this.$route.query
    let M = mallID || MallID
    this.MallID = M - 0
    // this.getShopList()
    this.getBonusRightsSet()
  },
  methods: {
    getSelectShop(e) {
      this.selectData = e
    },
    handleSelectShopData() {
      this.$refs.selectShopRef.show()
    },
    async getShopList() {
      let res = await getShopList({ MallID: this.MallID })
      console.log(`getShopList`, res)
    },
    async getBonusRightsSet() {
      let res = await getBonusRightsSet({ MallID: this.MallID })
      // debugger
      console.log(res)
      if (res.m == 1) {
        let data = res.d
        this.CardSetList = data.CardSetList
        let tempCardScoreSetList = data.CardScoreSetList || []
        tempCardScoreSetList.forEach(item => {
          item.Price = common.signFigures(item.Price / 100)
        })
        this.formData.StartTime = data.StartTime || ''
        this.formData.EndTime = data.EndTime || ''
        this.CardScoreSetList = tempCardScoreSetList
        this.formData.DateValidityType = data.DateValidityType + ''
        this.formData.ConvertTimeType = data.ConvertTimeType == 0 ? '' : data.ConvertTimeType + ''
        if (this.formData.DateValidityType == 2) {
          this.formData.OrderTime.push(`${this.formData.StartTime}`)
          this.formData.OrderTime.push(`${this.formData.EndTime}`)
        } else if (this.formData.DateValidityType == 3) {
          this.formData.ConvertTimeType = data.ConvertTimeType + ''
          if (this.formData.ConvertTimeType == 3) {
            this.formData.Days = data.Days || []
          }
        }
        this.formData.IntellectSwitch = data.IsIntellegent
        this.formData.ZeroLimitSwitch = data.BonusZeroLimit
        this.formData.HasQuanType = data.UnLimit ? true : data.UnLimit
        this.formData.UsedBonusEverytimeLimitPer = data.UnLimit ? data.UsedBonusEverytimeLimitPer : 0
        this.formData.UsedBonusDailyLimit = data.UnLimit ? data.UsedBonusDailyLimit : 0
        this.formData.FixedUsedLimit = data.FixedUsedLimit ? data.FixedUsedLimit : 0
        this.formData.UpperThresholdDesc = data.UnLimit ? common.signFigures(data.UpperThreshold / 100) : 0
        this.formData.IsUpperThreshold = this.formData.UpperThresholdDesc > 0
        this.formData.UsedBonusEverytimeLimitBool = this.formData.UsedBonusEverytimeLimitPer > 0
        this.formData.UsedBonusDailyLimitBool = this.formData.UsedBonusDailyLimit > 0
        this.formData.FixedUsedLimitBool = this.formData.FixedUsedLimit > 0
        this.formData.EnableAllowance = data.EnableAllowance
        this.formData.AllowanceRatio = data.EnableAllowance ? data.AllowanceRatio : 0
        this.formData.EnableAllowanceUpperLimit = this.formData.EnableAllowance && data.EnableAllowanceUpperLimit
        this.formData.AllowanceUpperLimitAmountDesc = this.formData.EnableAllowanceUpperLimit ? common.signFigures(data.AllowanceUpperLimitAmount / 100) : 0
        if (this.formData.EnableAllowanceUpperLimit) {
          // 已使用预算
          this.formData.HasUsedBudget = common.signFigures(data.HasUsedBudget / 100)
        }
        this.formData.shopNums = data.ShopIds == null ? 0 : data.ShopIds.length
        this.selectData = data.ShopIds == null ? [] : data.ShopIds
        console.log(this.formData)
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
      if (
        this.formData.HasQuanType &&
        ((this.formData.UsedBonusEverytimeLimitBool && this.formData.UsedBonusEverytimeLimitPer == 0) ||
          (this.formData.UsedBonusDailyLimitBool && this.formData.UsedBonusDailyLimit == 0) ||
          (this.formData.FixedUsedLimitBool && this.formData.FixedUsedLimit == 0))
      ) {
        msg += `请填写积分使用规则|`
        flag = false
      } else if (this.formData.HasQuanType && this.formData.IsUpperThreshold && this.formData.UpperThresholdDesc == 0) {
        msg += `请填写须满买单金额|`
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
    handleSave() {
      // 前置判断
      if (this.checkModel()) {
        this.$refs['formData'].validate(valid => {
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
    async save() {
      // debugger
      this.formData.MallID = this.MallID
      switch (this.formData.DateValidityType - 0) {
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
      this.formData.BonusZeroLimit = this.formData.ZeroLimitSwitch
      if (this.formData.HasQuanType) {
        this.formData.UnLimit = true
        this.formData.UsedBonusEverytimeLimitPer = this.formData.UsedBonusEverytimeLimitBool ? this.formData.UsedBonusEverytimeLimitPer : 0
        this.formData.UsedBonusDailyLimit = this.formData.UsedBonusDailyLimitBool ? this.formData.UsedBonusDailyLimit : 0
        this.formData.UpperThreshold = this.formData.IsUpperThreshold ? this.formData.UpperThresholdDesc * 100 : 0
        this.formData.FixedUsedLimit = this.formData.FixedUsedLimitBool ? this.formData.FixedUsedLimit : 0
      } else {
        this.formData.UnLimit = false
        this.formData.UsedBonusEverytimeLimitPer = 0
        this.formData.UsedBonusDailyLimit = 0
        this.formData.UpperThreshold = 0
        this.formData.FixedUsedLimit = 0
      }
      if (this.formData.DateValidityType != '3') {
        this.formData.ConvertTimeType = 0
      }
      let tempArr = JSON.parse(JSON.stringify(this.CardScoreSetList || []))
      tempArr.forEach(item => {
        item.Price = common.signFigures(item.Price * 100)
      })
      this.formData.CardScoreSetList = tempArr
      if (!this.formData.EnableAllowance) {
        this.formData.AllowanceRatio = 0
        this.formData.EnableAllowanceUpperLimit = false
        this.formData.AllowanceUpperLimitAmount = 0
      } else if (!this.formData.EnableAllowanceUpperLimit) {
        this.formData.AllowanceUpperLimitAmount = 0
      } else {
        this.formData.AllowanceUpperLimitAmount = this.formData.AllowanceUpperLimitAmountDesc * 100
      }
      this.formData.ShopIds = this.selectData
      console.log('this.formData', this.formData)
      let res = await editBonusRightsSet(this.formData)

      if (res.m == 1) {
        this.$message.success('保存成功')
        this.$router.push({ name: 'configIndex', query: { mallID: this.$route.query.mallID } })
      } else {
        this.$message.error(res.e)
      }
    },
    handleSaveSetting(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          let tempArr = this.CardScoreSetList.filter(x => x.CardGradeID != this.curHandleCard.CardGradeID)
          this.CardScoreSetList = tempArr.concat(this.proportionForm.proportionList)
          this.dialogVisible = !this.dialogVisible
        } else {
          this.$message({
            type: 'error',
            message: '保存失败，请检查数据填写是否正确！',
            offset: 80,
          })
        }
      })
    },
    handleDeleteItem(index) {
      this.proportionForm.proportionList.splice(index, 1)
    },
    handleAddItem() {
      let item = {
        Score: '',
        Price: '',
        CardGradeID: this.curHandleCard.CardGradeID,
        CardGradeTitle: this.curHandleCard.CardGradeTitle,
        IndexValue: this.proportionForm.proportionList.length,
      }
      this.proportionForm.proportionList.push(item)
    },
    handleShowConfigDialog(i) {
      this.maxPrice = ''
      this.totalPrice = ''
      this.totalPoints = ''
      this.curHandleCard = this.CardSetList[i]
      this.dialogTitle = this.CardSetList[i].CardGradeTitle
      this.proportionForm.proportionList = this.CardScoreSetList.filter(x => x.CardGradeID == this.curHandleCard.CardGradeID)
      this.dialogVisible = !this.dialogVisible
    },
    generaPointList() {
      let flag = true
      let reg = /^(([0-9]+\.[0-9]+)|([1-9]+[0-9]*))$/
      let reg1 = /^[1-9]+[0-9]*$/
      var errMsg = ''
      if (this.totalPoints == '') {
        errMsg += '积分必填|'
        flag = false
      } else if (!reg1.test(this.totalPoints)) {
        errMsg += '积分请输入大于0的整数|'
        flag = false
      }
      if (this.totalPrice == '') {
        errMsg += '减免金额必填|'
        flag = false
      } else if (!reg.test(this.totalPrice)) {
        errMsg += '减免金额请输入大于0的数字|'
        flag = false
      }
      if (this.maxPrice == '') {
        errMsg += '减免上限必填|'
        flag = false
      } else if (!reg.test(this.maxPrice)) {
        errMsg += '减免上限请输入大于0的数字|'
        flag = false
      } else if (this.totalPrice != '' && this.maxPrice != '' && parseFloat(this.maxPrice) < parseFloat(this.totalPrice)) {
        errMsg += '减免上限需大于减免金额|'
        flag = false
      } else if (
        this.totalPrice != '' &&
        this.maxPrice != '' &&
        parseFloat(this.totalPrice) > 0 &&
        common.signFigures(parseFloat(this.priceMax) * 100) % common.signFigures(parseFloat(this.totalPrice) * 100) != 0
      ) {
        errMsg += '减免上限需是减免金额的整数倍|'
        flag = false
      }
      if (!flag) {
        errMsg = errMsg.substring(0, errMsg.length - 1)
        this.$message.error(errMsg)
        return false
      }
      let dataList = []
      let count = common.signFigures((this.maxPrice * 100) / (this.totalPrice * 100))
      for (let i = 1; i <= count; i++) {
        dataList.push({
          Score: this.totalPoints * i,
          Price: common.signFigures(this.totalPrice * i),
          IndexValue: i,
          CardGradeID: this.curHandleCard.CardGradeID,
          CardGradeTitle: this.curHandleCard.CardGradeTitle,
        })
      }
      this.proportionForm.proportionList = dataList
    },
    handleReCalc() {
      this.dialogVisibleReset = !this.dialogVisibleReset
    },
    handleConfirm() {
      this.handleTime()
    },
    async handleTime() {
      let postData = {
        MallID: this.MallID,
      }
      let res = await editBonusRightsSetTime(postData)
      if (res.m == 1) {
        this.formData.HasUsedBudget = 0
        this.$message.success('操作成功')
      } else {
        this.$message.error(res.e)
      }
      this.dialogVisibleReset = !this.dialogVisibleReset
    },
    handleDateValidityTypeChange(value) {
      if (value != 2) {
        this.formData.FixedUsedLimitBool = false
        this.formData.FixedUsedLimit = 0
      }
    },
    handleConfirm1() {
      this.handleResetLimit()
    },
    async handleResetLimit() {
      let postData = {
        MallID: this.MallID,
      }
      let res = await resetFixedUsedLimit(postData)
      if (res.m == 1) {
        this.$message.success('操作成功')
      } else {
        this.$message.error(res.e)
      }
      this.dialogVisibleReset1 = !this.dialogVisibleReset1
    },
  },
}
</script>

<style lang="scss" scoped></style>

<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>激励政策设置</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" ref="formData" label-width="180px">
            <el-form-item label="买单业务激励：">
              <el-row :gutter="24">
                <el-col :span="2">
                  <el-switch v-model="formData.IsOpen"></el-switch>
                </el-col>
              </el-row>
            </el-form-item>
            <div v-if="formData.IsOpen">
              <el-form-item label="店员指定金额收款激励：">
                <el-row :gutter="24">
                  <el-col :span="2">
                    <el-switch v-model="formData.IsOpen1"></el-switch>
                  </el-col>
                </el-row>
                <p class="s-detail">
                  开启后将能对店员使用猫管家做“指定金额收款”时，交易完成的订单针对买单金额提供激励金订单在退款期限内如发生全额或部分退款，将相应调整激励金额
                </p>
              </el-form-item>
              <div v-if="formData.IsOpen1">
                <el-form-item label="激励计算方式：">
                  <el-row style="color:#606266;">
                    <el-radio class="rightgap" v-model="formData.CommissionType" label="1">每笔买单金额</el-radio>
                    <el-input class="rightgap inputW110" v-model.number="formData.RatioShow" placeholder="请输入百分比"></el-input>%，最高不超过
                    <el-input class="rightgap inputW110" v-model="formData.RatioUpperShow" placeholder="请输入金额"></el-input> 元
                  </el-row>
                  <el-row style="margin-top:10px;color:#606266;">
                    <el-radio class="rightgap" v-model="formData.CommissionType" label="2">每笔买单</el-radio>
                    <el-input class="rightgap inputW110" v-model="formData.CommissionPriceShow" placeholder="请输入金额"></el-input>元
                  </el-row>
                </el-form-item>
                <el-form-item label="指定支付渠道激励：">
                  <el-checkbox-group v-model="formData.PayChannelLimit" @change="handleCheckAllChange">
                    <el-checkbox label="不限制"></el-checkbox>
                  </el-checkbox-group>
                  <div v-if="!formData.PayChannelLimit">
                    <div>
                      <el-checkbox v-for="(item, index) in formData.checkedChannelList" :key="index" v-model="item.checked" @change="handleCheckChange">
                        {{ item.name }}
                      </el-checkbox>
                    </div>
                    <p class="s-detail">
                      限制支付渠道时，只有用户使用勾选的支付渠道完成的买单交易，才会为店员提供激励金
                    </p>
                    <p class="s-detail">
                      请在激励政策详情中说明，避免店员投诉
                    </p>
                  </div>
                </el-form-item>
                <el-form-item label="激励金冻结期：">
                  <span style="color:#606266;margin-right:10px">{{ formData.Day }}</span>
                  <el-link type="primary" @click="gotoSet">去配置退款期限 ></el-link>
                  <p class="s-detail">
                    激励在买单订单完成交易时即刻生成，但出于冻结状态。退款期过后将自动解冻，可被提现订单在退款期限内如发生全额或部分退款，将相应调整激励金额
                  </p>
                </el-form-item>
                <el-form-item label="预算上限控制：">
                  <el-checkbox-group v-model="formData.EnableAllowance">
                    <el-checkbox label="开启预算控制"></el-checkbox>
                  </el-checkbox-group>
                </el-form-item>
                <el-form-item label="预算上限：" v-if="formData.EnableAllowance">
                  <div>
                    <el-input class="rightgap inputW110" v-model="formData.UpperAmountShow"></el-input> 元 已使用预算：<span style="margin:0 3px;">{{
                      formData.HasUsedBudget
                    }}</span
                    >元
                    <el-button style="margin-left:10px;" type="primary" plain @click="handleReCalc">重置预算</el-button>
                  </div>
                  <p class="s-detail">预算达到上限后，将不再为后续提供此激励政策。重置预算后将重新开始统计</p>
                </el-form-item>
                <el-form-item label="激励政策详情：">
                  <el-input
                    style="width:400px"
                    type="textarea"
                    rows="10"
                    placeholder="请输入激励政策详情"
                    v-model="formData.Desc"
                    maxlength="200"
                    show-word-limit
                  >
                  </el-input>
                  <p class="s-detail">
                    激励政策详情将在店员端展示，最长不超过200字
                  </p>
                </el-form-item>
              </div>
            </div>
            <el-divider></el-divider>
            <el-form-item>
              <el-button type="primary" @click="handleSave">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>

    <el-dialog title="提示" :visible.sync="dialogVisible" width="30%">
      <span>将重置此前统计的预算已使用金额，开始重新统计</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="handleConfirm">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getIncentConfig, editIncentConfig, resetTime } from '@/api/pay'
import common from '@/utils/common'
export default {
  data() {
    var validateName = (rule, value, callback) => {
      const boolean = new RegExp('^[0-9][0-9]*$').test(value)
      if (!boolean) {
        callback(new Error('请输入自然数'))
      } else {
        callback()
      }
    }
    return {
      dialogVisible: false,
      mallID: 0,
      formData: {
        IsOpen: false,
        IsOpen1: false,
        CommissionType: 1,
        RatioShow: 0,
        Ratio: 0,
        RatioUpperShow: 0,
        RatioUpper: 0,
        CommissionPriceShow: 0,
        CommissionPrice: 0,
        EnableAllowance: false,
        UpperAmountShow: 0,
        UpperAmount: 0,
        HasUsedBudget: 0,
        Desc: '',
        hasDay: false,
        Day: '',
        PayChannelLimit: true,
        PayChannelLimitList: [],
        checkedChannelList: [
          {
            name: '微信收付通',
            id: 33,
            checked: false,
          },
          {
            name: '聚合支付-白条分期',
            id: 38,
            checked: false,
          },
        ],
      },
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
    this.GetConfig()
  },
  methods: {
    handleCheckChange(e) {},
    handleCheckAllChange(e) {},
    handleReCalc() {
      this.dialogVisible = !this.dialogVisible
    },
    handleConfirm() {
      this.handleTime()
    },
    async handleTime() {
      let postData = {
        MallID: this.MallID,
      }
      let res = await resetTime(postData)
      if (res.m == 1) {
        this.formData.HasUsedBudget = 0
        this.$message.success('操作成功')
      } else {
        this.$message.error(res.e)
      }
      this.dialogVisible = !this.dialogVisible
    },
    gotoSet(e) {
      this.$router.push({ name: 'refundPeriodSetting', query: { mallID: this.$route.query.mallID } })
    },
    async GetConfig() {
      let res = await getIncentConfig({ MallID: this.MallID })
      if (res.m == 1) {
        let data = res.d
        this.formData.IsOpen = data.Status == 1
        // 121 表示指定收款激励节点
        this.formData.IsOpen1 = data.PaymentIncentNode == 121
        this.formData.hasDay = data.Day > 0
        this.formData.Day = data.Day > 0 ? data.Day + '天' : '未配置尚未配置退款期限'
        this.formData.CommissionType = data.CommissionType + ''
        this.formData.RatioShow = common.signFigures(data.Ratio)
        this.formData.RatioUpperShow = common.signFigures(data.RatioUpper / 100)
        this.formData.CommissionPriceShow = common.signFigures(data.CommissionPrice / 100)
        this.formData.EnableAllowance = data.EnableAllowance
        this.formData.UpperAmountShow = common.signFigures(data.UpperAmount / 100)
        this.formData.Desc = data.Desc || ''
        this.formData.HasUsedBudget = common.signFigures(data.HasUsedBudget / 100)
        this.formData.PayChannelLimit = data.PayChannelLimit
        if (!data.PayChannelLimit && data.PayChannelLimitList) {
          this.formData.checkedChannelList.forEach(item => {
            item.checked = data.PayChannelLimitList.indexOf(item.id) > -1
          })
        }
      }
    },
    checkModel() {
      let flag = true,
        msg = ''
      if (this.formData.IsOpen) {
        if (this.formData.IsOpen1) {
          if (!this.formData.hasDay) {
            msg += `请先去配置退款期限|`
            flag = false
          }
          if (
            (this.formData.CommissionType == 1 && (!common.isNum(this.formData.RatioShow) || !common.isNumByTwo(this.formData.RatioUpperShow))) ||
            (this.formData.CommissionType == 2 && !common.isNumByTwo(this.formData.CommissionPriceShow))
          ) {
            msg += `请输入正确激励计算方式|`
            flag = false
          }

          if (this.formData.EnableAllowance && !(common.isNumByTwo(this.formData.UpperAmountShow) && this.formData.UpperAmountShow > 0)) {
            msg += `请输入正确预算上限|`
            flag = false
          }

          if (this.formData.Desc.length > 200) {
            msg += `请输入激励政策详情（字数最多200字）|`
            flag = false
          }
        }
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
      this.formData.MallID = this.MallID
      this.formData.Status = this.formData.IsOpen ? 1 : 0
      this.formData.PaymentIncentNode = this.formData.IsOpen1 ? 121 : 0
      if (!this.formData.IsOpen1) {
        this.formData.Day = 0
      }
      if (this.formData.PayChannelLimit) {
        this.formData.PayChannelLimitList = []
      } else {
        this.formData.checkedChannelList.forEach(x => {
          if (x.checked) {
            this.formData.PayChannelLimitList.push(x.id)
          }
        })
        if (this.formData.PayChannelLimitList.length == 0) {
          this.$message({
            type: 'error',
            message: '请正确配置”指定支付渠道激励“！',
            offset: 80,
          })
          return
        }
      }
      if (this.formData.CommissionType == 1) {
        this.formData.CommissionPrice = 0
        this.formData.Ratio = this.formData.RatioShow
        this.formData.RatioUpper = this.formData.RatioUpperShow * 100
      } else if (this.formData.CommissionType == 2) {
        this.formData.CommissionPrice = this.formData.CommissionPriceShow * 100
        this.formData.Ratio = 0
        this.formData.RatioUpper = 0
      }
      if (this.formData.EnableAllowance) {
        this.formData.UpperAmount = this.formData.UpperAmountShow * 100
      } else {
        this.formData.UpperAmount = 0
      }
      console.log(this.formData)
      let res = await editIncentConfig(this.formData)
      if (res.m == 1) {
        this.$message.success('保存成功')
        this.$router.push({ name: 'paymentIncentOrder', query: { mallID: this.$route.query.mallID } })
      } else {
        this.$message.error(res.e)
      }
    },
  },
}
</script>

<style lang="scss" scoped>
.rightgap {
  margin-right: 10px;
}
.inputW110 {
  width: 110px;
}
</style>

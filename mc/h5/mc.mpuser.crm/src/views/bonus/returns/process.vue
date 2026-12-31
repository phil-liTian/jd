<template>
  <div class="app-container">
    <div class="pg-box re-main">
      <page-head name="退货退积分流程" :link="-1" />
      <div class="re-steps">
        <el-steps :active="active" finish-status="success">
          <el-step title="填写退货信息" />
          <el-step title="退货退积分处理" />
          <el-step title="完成" />
        </el-steps>
      </div>
      <div class="m-tabs">
        <div class="set-main">
          <el-form
            ref="formData"
            :model="formData"
            label-width="200px"
            :rules="rules"
            @submit.native.prevent
          >
            <div v-show="active == 0">
              <el-row>
                <el-col :span="24">
                  <div class="title">
                    <strong>消费基本信息</strong>
                  </div>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="8">
                  <el-form-item prop="shopName" label="消费商户：">
                    <span>{{ formData.shopName }}</span>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="tradeTime" label="消费时间：">
                    <span>{{ formData.tradeTime }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="8">
                  <el-form-item prop="amount" label="金额：">
                    <span>{{ formData.amount }}</span>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="bonus" label="获得积分：">
                    <span>{{ formData.bonus }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="8">
                  <el-form-item label="剩余可退金额：">
                    <span>{{ (formData.amount - formData.returnAmount).toFixed(2) }}</span>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="剩余可退积分：">
                    <span>{{ formData.bonus - formData.returnBonus }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="8">
                  <el-form-item prop="tradeSerialNo" label="交易流水号：">
                    <span>{{ formData.tradeSerialNo }}</span>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="createTime" label="录入时间：">
                    <span>{{ formData.createTime }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="24">
                  <div class="title">
                    <strong>会员信息</strong>
                  </div>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="8">
                  <el-form-item prop="cardNo" label="会员卡号：">
                    <span>{{ member.cardNo }}</span>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="mobile" label="手机号：">
                    <span>{{ member.mobile }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="8">
                  <el-form-item prop="cardTitle" label="消费时卡级：">
                    <span>{{ formData.cardTitle }}</span>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="title" label="当前卡级：">
                    <span>{{ member.title }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="8">
                  <el-form-item prop="userName" label="姓名：">
                    <span>{{ member.userName }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="24">
                  <div class="title">
                    <strong>退货信息</strong>
                  </div>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item ref="returnMoney" prop="returnMoney" label="退货金额：">
                    <el-input
                      v-model="formData.returnMoney"
                      size="large"
                      maxlength="9"
                      @change="formatMoney"
                    />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="remark" label="备注：">
                    <el-input
                      v-model="formData.remark"
                      type="textarea"
                      :rows="2"
                      maxlength="250"
                      show-word-limit
                    />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row style="margin-top: 20px">
                <el-col :span="8">
                  <el-form-item>
                    <el-button size="large" type="primary" :loading="loading" @click="newxHandle()"
                      >下一步</el-button
                    >
                  </el-form-item>
                </el-col>
              </el-row>
            </div>
            <div v-if="active == 1">
              <el-row>
                <el-col :span="8">
                  <el-form-item prop="orderStartTime" label="退货时间：">
                    <span>{{ formData.orderStartTime }}</span>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="channel" label="操作渠道：">
                    <span>{{ formData.channel | channelFilter }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="8">
                  <el-form-item prop="returnAmount" label="退货金额：">
                    <span>{{ formData.returnAmount }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="8">
                  <el-form-item prop="comsumeBonus" label="应退积分：">
                    <span>{{ formData.comsumeBonus }}</span>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item prop="bonusDifference" label="积分差值：">
                    <span>{{ formData.bonusDifference }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="12">
                  <el-form-item prop="diffMoney" label="差价金额：">
                    <el-input v-model="formData.diffMoney" size="large" maxlength="9" />
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row style="margin-top: 20px">
                <el-col :span="8">
                  <el-form-item>
                    <el-button size="large" type="primary" :loading="loading" @click="newxHandle()"
                      >下一步</el-button
                    >
                  </el-form-item>
                </el-col>
              </el-row>
            </div>
            <div v-show="active == 3">
              <el-row>
                <el-col :span="24" class="center-box">
                  <el-icon class="el-icon-success" style="font-size: 100px; color: #67c23a" />
                </el-col>
              </el-row>
              <el-row style="margin: 40px 0">
                <el-col :span="24" class="center-box">
                  <strong style="font-size: 16px">退货退积分完成</strong>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="6">
                  <span class="span" />
                </el-col>
                <el-col :span="6">
                  <div class="title">
                    <strong>退货信息</strong>
                  </div>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="6">
                  <span class="span" />
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="createTime" label="退货时间：">
                    <span>{{ formData.createTime }}</span>
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="channel" label="操作渠道：">
                    <span>{{ formData.channel | channelFilter }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="6">
                  <span class="span" />
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="returnAmount" label="退货金额：">
                    <span>{{ formData.returnAmount }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="6">
                  <span class="span" />
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="comsumeBonus" label="应退积分：">
                    <span>{{ formData.comsumeBonus }}</span>
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="bonusDifference" label="积分差值：">
                    <span>{{ formData.bonusDifference }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row>
                <el-col :span="6">
                  <span class="span" />
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="bonusAmountDifference" label="差价金额：">
                    <span>{{ formData.bonusAmountDifference }}</span>
                  </el-form-item>
                </el-col>
                <el-col :span="6">
                  <el-form-item prop="remark" label="备注：">
                    <span>{{ formData.remark }}</span>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row style="margin-top: 20px">
                <el-col :span="24" class="center-box">
                  <el-button type="primary" size="large" @click="$router.go(-1)">确定</el-button>
                </el-col>
              </el-row>
            </div>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getReturnsBonusSteps, checkBonus } from "@/api/memberpool";
export default {
  name: "BonusReturnsProcess",
  filters: {
    channelFilter(val) {
      if (!val) return "";
      return {
        1: "后台",
        2: "开放接口",
        3: "支付宝口碑",
        4: "积分商城",
        5: "天猫云Mall",
        6: "微信商圈"
      }[val];
    }
  },
  data() {
    // 退货金额
    const validateReturnMoney = (rule, value, callback) => {
      if (!value) {
        callback(new Error("请输入退货金额"));
      } else if (value && /^\d+(\.\d+)?$/.test(value) == false) {
        callback(new Error("请输入一个正确的退货金额"));
      } else if (value && Number(value) <= 0) {
        callback(new Error("请输入一个大于0的数字"));
      } else {
        callback();
      }
    };

    // 差价金额
    const validateMobdiffMoneyile = (rule, value, callback) => {
      if (!value) {
        callback(new Error("请输入差价金额"));
      } else if (value && /^\d+(\.\d+)?$/.test(value) == false) {
        callback(new Error("请输入正确的差价金额"));
      } else if (value && Number(value) <= 0) {
        callback(new Error("请输入一个大于0的数字"));
      } else {
        callback();
      }
    };

    return {
      active: 0,
      formData: {
        shopName: "",
        tradeTime: "",
        amount: "",
        bonus: "",
        tradeSerialNo: "",
        createTime: "",
        returnMoney: "",
        remark: "",
        diffMoney: "",
        channel: "",
        orderStartTime: "",
        returnAmount: "",
        comsumeBonus: "",
        bonusDifference: "",
        bonusAmountDifference: "",
        cardTitle: ""
      },
      rules: {
        returnMoney: [{ validator: validateReturnMoney, required: true, trigger: "blur" }],
        diffMoney: [
          {
            required: true,
            validator: validateMobdiffMoneyile,
            trigger: "blur"
          }
        ]
      },
      member: {
        mobile: "",
        cardNo: "",
        userName: "",
        title: ""
      },
      loading: false
    };
  },
  created() {
    this.getReturnsBonusSteps();
  },
  methods: {
    formatMoney(val) {
      if (!val) return;
      if (!/^\d+(\.\d+)?$/.test(val)) return;
      this.formData.returnMoney = Number(val).toFixed(2);
    },
    getReturnsBonusSteps(returnId) {
      getReturnsBonusSteps({
        consBonusHistoryId: this.$route.query.consBonusHistoryId,
        currentReturnId: returnId || this.$route.query.currentReturnId
      })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.active = res.data.step < 3 ? Number(res.data.step) - 1 : Number(res.data.step);
            if (this.active == 0) {
              Object.assign(this.formData, res.data.consBonusHistory || {});
            } else {
              Object.assign(this.formData, res.data.returnBonusHistory || {});
              this.formData.returnMoney = res.data.returnBonusHistory
                ? res.data.returnBonusHistory.returnAmount
                : 0;
            }
            Object.assign(this.member, res.data.member || {});
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {});
    },
    newxHandle() {
      this.$refs.formData.validate(val => {
        if (val) {
          this.loading = true;
          checkBonus({
            consBonusHistoryId: this.$route.query.consBonusHistoryId,
            isAmountDifference: this.formData.diffMoney ? 1 : 0, // 是否已经补差价 0:否|1:是
            returnAmount: Number(this.formData.returnMoney) || 0, // 退的金额
            returnAmountDifference: this.formData.diffMoney || 0, // 差价金额
            remark: this.formData.remark
          })
            .then(res => {
              this.loading = false;
              if (res && res.bizCode == 1) {
                this.getReturnsBonusSteps(res.data.currentReturnId);
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch(err => {
              this.loading = false;
            });
        }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
@import "../customerservice/components/setmain.scss";
.re-main {
  .re-steps {
    padding: 40px 60px 60px;
  }
  .m-tabs {
    padding: 0 40px;
    ::v-deep .el-col .span {
      display: inline-block;
      min-height: 32px;
    }
  }
  .center-box {
    text-align: center;
  }
}
</style>

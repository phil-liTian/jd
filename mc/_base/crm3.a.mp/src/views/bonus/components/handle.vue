<template>
  <div class="public-table">
    <div class="m-tabs">
      <div class="set-main">
        <el-form :model="formData" label-width="140px" :rules="rules" ref="formData">
        <el-row>
          <el-col :span="24">
            <div class="title"><strong>消费基本信息</strong></div>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="10">
            <el-form-item prop="shopName" label="消费商户：">
              <span>{{ details.shopName }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item prop="tradeTime" label="消费时间：">
              <span>{{ details.tradeTime }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="10">
            <el-form-item prop="amount" label="金额：">
              <span>{{ details.amount }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item prop="bonus" label="获得积分：">
              <span>{{ details.bonus }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="10">
            <el-form-item label="剩余可退金额：">
              <span>{{ details.realAmount }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item label="剩余可退积分：">
              <span>{{ details.realBonus }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="10">
            <el-form-item prop="tradeSerialNo" label="交易流水号：">
              <span>{{ details.tradeSerialNo }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item prop="createTime" label="录入时间：">
              <span>{{ details.createTime }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        
        <el-row style="margin-top: 40px">
          <el-col :span="24">
            <div class="title"><strong>会员信息</strong></div>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="10">
            <el-form-item prop="cardNo" label="会员卡号：">
              <span>{{ details.cardNo }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item prop="mobile" label="手机号：">
              <span>{{ details.mobile }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="10">
            <el-form-item prop="cardTitle" label="消费时卡级：">
              <span>{{ details.cardTitle }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item prop="currentCardTitle" label="当前卡级：">
              <span>{{ details.currentCardTitle }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="10">
            <el-form-item prop="userName" label="姓名：">
              <span>{{ details.userName }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        
        <el-row style="margin-top: 40px">
          <el-col :span="24">
            <div class="title"><strong>退货信息</strong></div>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="10">
            <el-form-item prop="orderFinishTime" label="退货时间：">
              <span>{{ returnsMessage.orderFinishTime }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item prop="channel" label="操作渠道：">
              <span>{{ returnsMessage.channel | channelsFilter }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="10">
            <el-form-item prop="returnAmount" label="退货金额：">
              <span>{{ returnsMessage.returnAmount }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="10">
            <el-form-item prop="comsumeBonus" label="应退积分：">
              <span>{{ returnsMessage.comsumeBonus }}</span>
            </el-form-item>
          </el-col>
          <el-col :span="10">
            <el-form-item prop="realBonus" label="已退积分：">
              <span>{{ returnsMessage.realBonus }}</span>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="10">
            <el-form-item prop="bonusAmountDifference" label="差价金额：">
              <el-input size="small" v-model="formData.bonusAmountDifference" placeholder="请输入差价金额"></el-input>
            </el-form-item>
          </el-col>
        </el-row>

        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'public-page',
  props: ['message', 'returnsMessage'],
  computed: {
    details() {
      if(!this.message) return
      this.formData.id = this.message.id
      return this.message
    }
  },
  data() {
    return {
      formData: {
        bonusAmountDifference: '',
        id: ''
      },
      rules: {
        bonusAmountDifference: [
          { required: true, trigger: 'blur', message: '请输入差价金额' },
          { pattern: /^\+?[0-9]\d*$/, message: '请输入正确的金额' }
        ]
      },
      channels: {
        1:'后台',2:'开放接口',3:'支付宝口碑',4:'积分商城',5:'天猫云Mall',6:'微信商圈'
      },
    }
  },
  filters: {
    channelsFilter(val) {
      if(!val) return ''
      return {
        1:'后台',2:'开放接口',3:'支付宝口碑',4:'积分商城',5:'天猫云Mall',6:'微信商圈'
      }[val]
    }
  },
  methods: {
    getFormData() {
      return new Promise((resolve, reject) => {
        this.$refs.formData.validate(val => {
          if(val) {
            resolve(this.formData)
          }else {
            reject()
          }
        })
      })
    }
  }
}
</script>

<style lang="scss" scoped>
  @import "./index.scss";
</style>
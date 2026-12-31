<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ pagetitle }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="form" :model="formData" :rules="rules" label-width="230px" class="edit-form">
            <el-form-item label="是否开启用户防骚扰">
              <el-switch v-model="formData.useAntiSpam" :active-value="1" :inactive-value="0" active-color="#5F99FF"></el-switch>
              <p class="tips">开启后，用户接受消息到达设置次数后，将自动拦截消息通知</p>
            </el-form-item>
            <el-form-item label="通知计算方式">
              <el-radio-group v-model="formData.notifyCalcType" ref="_radio">
                <el-radio :label="1">所有消息渠道统一计算通知次数</el-radio>
                <el-radio :label="2">各消息渠道单独计算通知次数</el-radio>
              </el-radio-group>
              <p class="tips">注：短信通知、AI外呼等消息通知，均计入通知次数，受通知次数规则限制</p>
            </el-form-item>
            <el-form-item label="接收次数策略" v-if="formData.notifyCalcType === 1">
              用户
              <el-select v-model="formData.timePeriod" placeholder="请选择">
                <el-option label="每日" :value="1"></el-option>
                <el-option label="每周" :value="2"></el-option>
                <el-option label="每月" :value="3"></el-option>
              </el-select>
              最多接收
              <el-input-number v-model="formData.sendLimit" :min="1" :max="999"></el-input-number>
              次消息通知
            </el-form-item>
            <el-form-item label="接收次数策略" v-if="formData.notifyCalcType === 2">
              <template v-for="(item, index) in formData.policyList">
                <div class="pl_item">
                  <el-checkbox v-model="item.check">{{ item.name }}</el-checkbox>
                  用户
                  <el-select v-model="item.timePeriod" placeholder="请选择">
                    <el-option label="每日" :value="1"></el-option>
                    <el-option label="每周" :value="2"></el-option>
                    <el-option label="每月" :value="3"></el-option>
                  </el-select>
                  最多接收
                  <el-input-number v-model="item.sendLimit" :min="1" :max="999"></el-input-number>
                  次消息通知
                </div>
              </template>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" size="large" round @click.prevent="onSubmit" :loading="loading">确定</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { saveAntiSpamRule, getAntiSpamRule } from '@/api/message'
export default {
  data() {
    return {
      formData: {
        useAntiSpam: 0,
        notifyCalcType: 1,
        timePeriod: 1,
        sendLimit: 1,
        channelId: '',
        policyList: [
          { timePeriod: 1, sendLimit: 1, channelId: 4, check: false, name: '短信' },
          // { timePeriod: 1, sendLimit: 1, channelId: 6, check: false, name: '彩信' },
          { timePeriod: 1, sendLimit: 1, channelId: 12, check: false, name: 'AI外呼' },
          // { timePeriod: 1, sendLimit: 1, channelId: 9, check: false, name: '企微发送到客户' },
        ],
      },
      rules: {},
      loading: false
    };
  },
  mounted() {
    this.getData()
    this.$refs._radio.$children.forEach((item) => {
      item.$refs.radio.removeAttribute("aria-hidden");
    })
  },
  computed: {
    pagetitle() {
      return "防骚扰规则配置";
    }
  },
  methods: {
    async getData() {
      const res = await getAntiSpamRule()
      if(res.m === 1 && res.d) {
        const { notifyCalcType, useAntiSpam, policyList } = res.d
        this.formData.notifyCalcType = notifyCalcType
        this.formData.useAntiSpam = useAntiSpam
        if(notifyCalcType === 1 && policyList?.length) {
          this.formData.timePeriod = policyList[0].timePeriod
          this.formData.sendLimit = policyList[0].sendLimit
        }
        if(notifyCalcType === 2 && policyList?.length) {
          this.formData.policyList.forEach(f => {
            const item = policyList.find(i => i.channelId === f.channelId)
            if(item) {
              f.timePeriod = item.timePeriod
              f.sendLimit = item.sendLimit
              f.check = true
            }
          })
        }
      } 
    },
    async onSubmit() {
      this.loading = true
      let policyList = []
      if(this.formData.notifyCalcType === 1) {
        policyList = [
          {
            timePeriod: this.formData.timePeriod,
            sendLimit: this.formData.sendLimit,
            channelId: 0,
          }
        ]
      }else {
        policyList = this.formData.policyList.filter(f => f.check).map(m => {
          return {
            timePeriod: m.timePeriod,
            sendLimit: m.sendLimit,
            channelId: m.channelId,
          }
        })
      }
      const res = await saveAntiSpamRule({
        notifyCalcType: this.formData.notifyCalcType,
        useAntiSpam: this.formData.useAntiSpam,
        policyList
      })
      this.loading = false
      if(res.m === 1) {
        this.$message({
          message: "操作成功",
          type: "success",
        })
      }
    }
  }
};
</script>
<style lang="scss">
.tips {
  color: #999;
}
.edit-form {
  color: #666;
  .pl_item {
    margin-bottom: 10px;
  }
}
</style>

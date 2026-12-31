<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
        <div class="mg-l-10">
          <el-button type="primary" @click="handleWaitRecordRemind">待补录提醒</el-button>
          <el-button type="primary" @click="handleAutoEntry">自动入场</el-button>
        </div>
      </div>
      <div class="mg-con-box">
        <!-- 引导图 -->
        <div class="guide">
          <el-image :src="require('@/assets/images/member-config-guide.png')" class="guide-img" />
          <span class="guide-text">配置字段在用户端显示示例</span>
        </div>
        <!-- 表单信息 -->
        <el-form ref="form" label-width="140px" :model="form" :rules="rules">
          <!-- 基础功能信息配置 -->
          <div class="panel">
            <div class="panel-title">基础功能信息配置</div>
            <div class="panel-body">
              <mall-base-config ref="mallBaseConfig"></mall-base-config>
            </div>
          </div>
          <!-- 会员卡内容配置 -->
          <div class="panel">
            <div class="panel-title">会员卡内容配置</div>
            <div class="panel-body">
              <content-config ref="contentConfig"></content-config>
            </div>
          </div>
          <!-- 微信会员卡开卡字段 -->
          <div class="panel">
            <div class="panel-title">微信会员卡开卡字段</div>
            <div class="panel-body">
              <card-field-config ref="cardFieldConfig"></card-field-config>
            </div>
          </div>
          <!-- 会员权益设置 -->
          <div class="panel">
            <div class="panel-title">会员权益设置</div>
            <div class="panel-body">
              <equity-config ref="equityConfig"></equity-config>
            </div>
          </div>
        </el-form>
        <!-- 操作按钮 -->
        <div class="footer-btn">
          <el-button v-if="checkPermission('WxMemberCardConfigEdit')" type="primary" :loading="loading" @click="handleSubmit">提交</el-button>
          <el-button v-if="checkPermission('WxMemberCardConfigEdit') && form.backup" :loading="loading" @click="handleStaging">暂存</el-button>
        </div>
      </div>
    </div>

    <!-- 待补录提醒 -->
    <waitRecordRemind ref="waitRecordRemindRef" :mallId="mallId" />
    <!-- 自动入场 -->
    <autoEntry ref="autoEntryRef" :mallId="mallId" />
  </div>
</template>

<script>
import mallBaseConfig from './components/mallBaseConfig.vue'
import contentConfig from './components/contentConfig.vue'
import cardFieldConfig from './components/cardFieldConfig.vue'
import equityConfig from './components/equityConfig.vue'
import waitRecordRemind from './components/waitRecordRemind.vue'
import autoEntry from './components/autoEntry.vue'
import { getCardconfigByMallId, saveCardconfig, mallUpdateCardconfigOpen, stagingCardconfig } from '@/api/member'
import { getRes, updateRes } from '@/api/system'
import config from '@/utils/config'

export default {
  components: {
    mallBaseConfig,
    contentConfig,
    cardFieldConfig,
    equityConfig,
    waitRecordRemind,
    autoEntry,
  },
  data() {
    return {
      // 项目地址
      projectHost: config.mpBase,
      // 项目ID
      mallId: this.$route.query.mallID ? parseInt(this.$route.query.mallID) : undefined,
      // 表单对象
      form: {},
      // 表单校验规则
      rules: {},
      // 提交按钮loading
      loading: false
    };
  },
  computed: {},
  created() {
    this.getCardConfig()
  },
  mounted() {},
  methods: {
    /**
     * 查询微信会员卡配置
     */
    async getCardConfig () {
      const para = {}
      para.mallId = this.mallId
      const res = await getCardconfigByMallId(para)
      if (res.bizCode === 1) {
        // 数据源处理
        res.data.cardBackgroundConfigList = res.data.cardBackgroundConfigList?.map((item, index) => {
          item.key = index
          item.title = item.title?.substr(0, 5) || ''
          return item
        }) || []
        res.data.wxOpenCardFieldList = res.data.wxOpenCardFieldList || []
        this.form =
        this.$refs.mallBaseConfig.form =
        this.$refs.contentConfig.form =
        this.$refs.cardFieldConfig.form =
        this.$refs.equityConfig.form =
        Object.assign({}, res.data)
        // 设置3个系统功能组件的值
        const pointJumpSysData = Boolean(res.data.bonusRedirectSysFunctionRes?.sysFunctionResId) && (await getRes({ resIDList: [res.data.bonusRedirectSysFunctionRes.sysFunctionResId] }))?.d[0]
        const selfPointSysData = Boolean(res.data.bonusExchangeSysFunctionRes?.sysFunctionResId) && (await getRes({ resIDList: [res.data.bonusExchangeSysFunctionRes.sysFunctionResId] }))?.d[0]
        const memberDiscountSysData = Boolean(res.data.promotionSysFunctionRes?.sysFunctionResId) && (await getRes({ resIDList: [res.data.promotionSysFunctionRes.sysFunctionResId] }))?.d[0]
        this.$refs.equityConfig.pointJumpSysData = pointJumpSysData || {}
        this.$refs.equityConfig.selfPointSysData = selfPointSysData || {}
        this.$refs.equityConfig.memberDiscountSysData = memberDiscountSysData || {}
      } else {
        this.$message.error(res.msg);
      }
    },

    /**
     * 提交
     */
    async handleSubmit () {
      // 被集团层接管后，调另外一个只更新开关的接口
      if (this.form.configUsageMode === 2) {
        const para = {}
        para.mallId = this.mallId
        para.open = this.form.open
        const res = await mallUpdateCardconfigOpen(para)
        if (res.bizCode === 1) {
          this.$message.success('提交成功');
        } else {
          this.$message.error(res.msg);
        }
        return
      }

      console.log(this.form)
      // pointJumpSys selfPointSys memberDiscountSys
      // 开始校验
      await this.$refs.form.validate()
      await this.$refs.mallBaseConfig.$refs.form.validate()
      await this.$refs.contentConfig.$refs.form.validate()
      await this.$refs.cardFieldConfig.$refs.form.validate()
      await this.$refs.equityConfig.$refs.form.validate()
      this.form.showBonus && await this.$refs.equityConfig.$refs.pointJumpSys?.getRefForm().validate()
      this.form.showBonus && await this.$refs.equityConfig.$refs.selfPointSys?.getRefForm().validate()
      this.form.showPromotion && await this.$refs.equityConfig.$refs.memberDiscountSys?.getRefForm().validate()
      // 校验通过
      this.loading = true
      if (this.form.showBonus) {
        // 获取2个系统功能组件的值
        var pointJumpSysData = this.$refs.equityConfig.$refs.pointJumpSys?.getData()
        var selfPointSysData = this.$refs.equityConfig.$refs.selfPointSys?.getData()
        // 换取funcId
        var pointJumpSysRes = pointJumpSysData && pointJumpSysData.OptionType !== '-1' && (await updateRes({ updateList: [{...pointJumpSysData, MallID: this.mallId}] }))?.d[0] // false || 65456
        var selfPointSysRes = selfPointSysData && selfPointSysData.OptionType !== '-1' && (await updateRes({ updateList: [{...selfPointSysData, MallID: this.mallId}] }))?.d[0] // false || 65456
      }
      if (this.form.showPromotion) {
        // 获取1个系统功能组件的值
        var memberDiscountSysData = this.$refs.equityConfig.$refs.memberDiscountSys?.getData()
        // 换取funcId
        var memberDiscountSysRes = memberDiscountSysData && memberDiscountSysData.OptionType !== '-1' && (await updateRes({ updateList: [{...memberDiscountSysData, MallID: this.mallId}] }))?.d[0] // false || 65456
      }
      // 请求参数
      const formData = { ...this.form }
      if (!this.form.showBonus) {
        delete formData.bonusTitle
        delete formData.bonusRedirectDesc
        delete formData.bonusRedirectMiniAppId
        delete formData.bonusExchangeDesc
        delete formData.bonusExchangeMiniAppId
      }
      if (!this.form.showPromotion) {
        delete formData.promotionName
        delete formData.promotionTitle
        delete formData.promotionDesc
        delete formData.promotionMiniAppId
      }
      if (this.form.backup) delete formData.id // 如果当前数据是暂存数据则删除暂存数据的主键ID再提交
      const para = {
        items: [
          {
            ...formData,
            type: 1, // 项目层的数据可能被集团层接管，后台返回的是集团层的数据，所以这里限制死为1
            bonusRedirectSysFunctionRes: this.form.showBonus ? {
              sysFunctionResId: pointJumpSysRes || null
            } : undefined,
            bonusExchangeSysFunctionRes: this.form.showBonus ? {
              sysFunctionResId: selfPointSysRes || null
            } : undefined,
            promotionSysFunctionRes: this.form.showPromotion ? {
              sysFunctionResId: memberDiscountSysRes || null
            } : undefined,
            mallId: this.mallId,
          }
        ]
      }
      const res = await saveCardconfig(para)
      if (res.bizCode === 1) {
        await this.getCardConfig()
        this.$message.success('提交成功');
      } else {
        this.$message.error(res.msg);
      }
      this.loading = false
    },

    /**
     * 暂存
     */
    async handleStaging () {
      this.loading = true
      if (this.form.showBonus) {
        // 获取2个系统功能组件的值
        var pointJumpSysData = this.$refs.equityConfig.$refs.pointJumpSys?.getData()
        var selfPointSysData = this.$refs.equityConfig.$refs.selfPointSys?.getData()
        // 换取funcId
        var pointJumpSysRes = pointJumpSysData && pointJumpSysData.OptionType !== '-1' && (await updateRes({ updateList: [{...pointJumpSysData, MallID: this.mallId}] }))?.d[0] // false || 65456
        var selfPointSysRes = selfPointSysData && selfPointSysData.OptionType !== '-1' && (await updateRes({ updateList: [{...selfPointSysData, MallID: this.mallId}] }))?.d[0] // false || 65456
      }
      if (this.form.showPromotion) {
        // 获取1个系统功能组件的值
        var memberDiscountSysData = this.$refs.equityConfig.$refs.memberDiscountSys?.getData()
        // 换取funcId
        var memberDiscountSysRes = memberDiscountSysData && memberDiscountSysData.OptionType !== '-1' && (await updateRes({ updateList: [{...memberDiscountSysData, MallID: this.mallId}] }))?.d[0] // false || 65456
      }
      // 请求参数
      const formData = { ...this.form }
      if (!this.form.showBonus) {
        delete formData.bonusTitle
        delete formData.bonusRedirectDesc
        delete formData.bonusRedirectMiniAppId
        delete formData.bonusExchangeDesc
        delete formData.bonusExchangeMiniAppId
      }
      if (!this.form.showPromotion) {
        delete formData.promotionName
        delete formData.promotionTitle
        delete formData.promotionDesc
        delete formData.promotionMiniAppId
      }
      const para = {
        items: [
          {
            ...formData,
            bonusRedirectSysFunctionRes: this.form.showBonus ? {
              sysFunctionResId: pointJumpSysRes || null
            } : undefined,
            bonusExchangeSysFunctionRes: this.form.showBonus ? {
              sysFunctionResId: selfPointSysRes || null
            } : undefined,
            promotionSysFunctionRes: this.form.showPromotion ? {
              sysFunctionResId: memberDiscountSysRes || null
            } : undefined,
            mallId: this.mallId,
          }
        ]
      }
      const res = await stagingCardconfig(para)
      if (res.bizCode === 1) {
        await this.getCardConfig()
        this.$message.success('暂存成功');
      } else {
        this.$message.error(res.msg);
      }
      this.loading = false
    },

    /**
     * 待补录提醒
     */
    handleWaitRecordRemind () {
      this.$refs.waitRecordRemindRef.handleOpen()
    },

    /**
     * 自动入场
     */
     handleAutoEntry () {
      this.$refs.autoEntryRef.handleOpen()
    }
  }
};
</script>

<style lang="scss" scoped>
.mg-box {
  padding-bottom: 60px;
}

.mg-con-box {
  display: flex;
  align-items: flex-start;
  .guide {
    flex: none;
    .guide-img {
      display: block;
      width: 500px;
      margin-bottom: 15px;
    }
    .guide-text {
      display: inline-block;
      padding-left: 76px;
    }
  }
}

.panel {
  padding: 0 20px;
  margin-bottom: 20px;
  .panel-title {
    padding: 10px 0;
    font-size: 16px;
    color: #303133;
    border-bottom: 1px solid #ddd;
    margin-bottom: 20px;
  }
}

.app-wrapper {
  .footer-btn {
    padding: 10px 0 10px 550px;
    background-color: #fff;
    border-top: 1px solid #ddd;
    position: fixed;
    right: 10px;
    bottom: 0;
    z-index: 999;
    transition: left 0.28s;
  }
  &.openSidebar {
    .footer-btn {
      left: 250px;
    }
  }
  &.hideSidebar {
    .footer-btn {
      left: 100px;
    }
  }
}

.tip-text {
  color: #737373;
  line-height: normal;
}
</style>

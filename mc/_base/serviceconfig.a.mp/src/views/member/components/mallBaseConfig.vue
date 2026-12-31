<template>
  <el-form ref="form" label-width="140px" :model="form" :rules="rules">
    <el-form-item label="微信会员卡功能">
      <el-switch v-model="form.open"></el-switch>
      <div class="tip-text">
        1. 开启并完成所有以下必填内容配置后启用微信会员卡功能
        <el-link type="primary" :underline="false" :href="wxcardProductUrl" target="_blank"
          style="margin-top: -4px">产品说明</el-link>
      </div>
      <div class="tip-text">
        2. 启用微信会员卡只有在项目开卡配置为“
        <el-link type="primary" :underline="false" :href="`${projectHost}/Mall/MallConfig?mallID=${mallId}&groupID=4`"
          target="_blank" style="margin-top: -4px">注册即开卡</el-link>
        ”时才能在注册登录流程中使用
      </div>
      <div class="tip-text">
        3. 微信仅支持微信小程序中使用
      </div>
      <div class="tip-text">
        注：该功能需先向微信申请相关商圈/集团品牌，请联系您的客户经理先行完成线下申请
      </div>
    </el-form-item>
    <el-form-item label="模式">
      <el-radio-group v-model="form.configUsageMode" disabled>
        <el-radio :label="1">项目独立微信会员卡</el-radio>
        <el-radio :label="2">集团统一微信会员卡</el-radio>
      </el-radio-group>
      <div class="tip-text" style="color: #e6a23c">
        项目独立会员卡可在当面页面直接配置，集团统一微信会员卡时由集团统一配置，此处仅能查看
      </div>
    </el-form-item>
    <el-form-item label="微信卡模板ID" prop="memberCardTemplateId">
      <span v-if="!cardTplIdIsEdit">{{ form.memberCardTemplateId || '未创建' }}</span>
      <el-input v-else v-model.trim="form.memberCardTemplateId" placeholder="请输入微信卡模板ID" class="wd-200"
        @blur="cardTplIdIsEdit = false"></el-input>
      <el-link v-if="!cardTplIdIsEdit && !disabled" type="primary" :underline="false" class="mg-l-5"
        style="margin-top: -4px" @click="cardTplIdIsEdit = true">编辑</el-link>
      <div :class="['tip-text', { 'mg-t-6': cardTplIdIsEdit }]">
        正常情况无需手动配置，请在系统服务人员指导下使用该字段配置
      </div>
    </el-form-item>
    <el-form-item label="公众号appid">
      <span>{{ form.appId }}</span>
      <div class="tip-text">
        需要先
        <el-link type="primary" :underline="false"
          :href="`${projectHost}/a/opapp/weixin/mpApp?mallID=${mallId}&groupID=4`" target="_blank"
          style="margin-top: -4px">授权绑定公众号（服务号）</el-link>
      </div>
    </el-form-item>
    <!-- <el-form-item label="微信支付账号">
      <span>{{ form.wxPayAccount || '{支付中心账号名称}' }}</span>
      <div v-if="!form.wxPayAccount" class="tip-text">
        请联系您的客服经理配置本项目“微信会员卡与自动积分”的微信支付账号
      </div>
    </el-form-item> -->
    <el-form-item label="品牌ID" prop="brandId">
      <el-input v-model.trim="form.brandId" placeholder="" clearable class="wd-300"
        :disabled="disabled || isSubmit"></el-input>
      <div class="tip-text mg-t-6">
        商家进驻微信支付品牌商家后获得的品牌id
      </div>
    </el-form-item>
    <el-form-item label="品牌名称" prop="brandName">
      <el-input v-model.trim="form.brandName" placeholder="" clearable maxlength="10" class="wd-300"
        :disabled="disabled || isSubmit"></el-input>
      <div class="tip-text mg-t-6">
        1.展示在会员卡面上
      </div>
      <div class="tip-text">
        2.支持最长10个中文字
      </div>
      <div class="tip-text">
        3.支持中文字、英文字符
      </div>
      <div class="tip-text" style="color: #e6a23c">
        仅可在首次创建时设置，后续不可修改，请谨慎设置！
      </div>
    </el-form-item>
  </el-form>
</template>

<script>
import config from '@/utils/config'
export default {
  components: {},
  props: {},
  data () {
    return {
      // 微信会员卡产品说明文档
      wxcardProductUrl: config.wxcardProductUrl,
      // 项目地址
      projectHost: config.mpBase,
      // 项目ID
      mallId: this.$route.query.mallID ? parseInt(this.$route.query.mallID) : undefined,
      // 微信会员卡模板ID是否处于编辑状态
      cardTplIdIsEdit: false,
      // 表单对象
      form: {},
      // 表单校验规则
      rules: {
        memberCardTemplateId: [
          {
            validator: (rule, value, callback) => {
              if (this.cardTplIdIsEdit) {
                if (!value) {
                  callback(new Error('请设置微信卡模板ID'))
                } else {
                  callback()
                }
              } else {
                callback()
              }
            },
            trigger: 'blur',
          },
        ],
        brandId: [{ required: true, message: '请输入品牌ID', trigger: 'blur' }],
        brandName: [{ required: true, message: '请输入品牌名称', trigger: 'blur' }],
      },
    };
  },
  computed: {
    // 是否提交过
    isSubmit () {
      return Boolean(this.form.id && !this.form.backup)
    },
    // 是否禁用
    disabled () {
      return this.form.configUsageMode === 2
    }
  },
  created () { },
  mounted () { },
  methods: {}
};
</script>

<style lang="scss" scoped>
.tip-text {
  color: #737373;
  line-height: normal;
}
</style>

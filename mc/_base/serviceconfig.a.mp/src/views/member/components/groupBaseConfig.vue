<template>
  <el-form ref="form" label-width="140px" :model="form" :rules="rules">
    <el-form-item label="微信会员卡功能">
      <el-switch v-model="form.open"></el-switch>
      <div class="tip-text">
        1. 开启并完成所有以下必填内容配置后启用微信会员卡功能
        <el-link type="primary" :underline="false" :href="wxcardProductUrl" target="_blank" style="margin-top: -4px">产品说明</el-link>
      </div>
      <div class="tip-text">
        2. 启用微信会员卡只有在项目开卡配置为“注册即开卡”时才能在注册登录流程中使用
      </div>
      <div class="tip-text">
        3. 微信仅支持微信小程序中使用
      </div>
      <div class="tip-text">
        注：该功能需先向微信申请相关商圈/集团品牌，请联系您的客户经理先行完成线下申请
      </div>
    </el-form-item>
    <el-form-item label="微信卡模板ID" prop="memberCardTemplateId">
      <span v-if="!cardTplIdIsEdit">{{ form.memberCardTemplateId || '未创建' }}</span>
      <el-input v-else v-model.trim="form.memberCardTemplateId" placeholder="请输入微信卡模板ID" class="wd-200" @blur="cardTplIdIsEdit = false"></el-input>
      <el-link v-if="!cardTplIdIsEdit" type="primary" :underline="false" class="mg-l-5" style="margin-top: -4px" @click="cardTplIdIsEdit = true">编辑</el-link>
      <div :class="['tip-text', { 'mg-t-6': cardTplIdIsEdit }]">
        正常情况无需手动配置，请在系统服务人员指导下使用该字段配置
      </div>
    </el-form-item>
    <el-form-item label="微信服务号" prop="appId">
      <el-select v-model="form.appId" placeholder="请选择服务号appid" clearable class="wd-300">
        <el-option
          v-for="(item, index) in officialAccountArr"
          :key="index"
          :label="item"
          :value="item">
        </el-option>
      </el-select>
      <div class="tip-text  mg-t-6">
        请在
        <el-link type="primary" :underline="false" :href="`${projectHost}/a/serviceconfig/authorization/groupAuthManage?mgroupID=${groupId}`" target="_blank" style="margin-top: -4px">已授权</el-link>
        的服务号列表中选择开通了用于当前会员池的应用
      </div>
    </el-form-item>
    <el-form-item label="品牌ID" prop="brandId">
      <el-input v-model.trim="form.brandId" placeholder="" clearable class="wd-300" :disabled="isSubmit"></el-input>
      <div class="tip-text mg-t-6">
        商家进驻微信支付品牌商家后获得的品牌id
      </div>
    </el-form-item>
    <el-form-item label="品牌名称" prop="brandName">
      <el-input v-model.trim="form.brandName" placeholder="" clearable maxlength="10" class="wd-300" :disabled="isSubmit"></el-input>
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
import { getAppIdList } from '@/api/member'
import config from '@/utils/config'
export default {
  components: {},
  props: {},
  data() {
    return {
      // 微信会员卡产品说明文档
      wxcardProductUrl: config.wxcardProductUrl,
      // 项目地址
      projectHost: config.mpBase,
      // 集团ID
      groupId: this.$route.query.mgroupID ? parseInt(this.$route.query.mgroupID) : undefined,
      // 微信会员卡模板ID是否处于编辑状态
      cardTplIdIsEdit: false,
      // 微信服务号
      officialAccountArr: [],
      // 父组件中form.list数据
      _parentFormList: [],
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
        appId: [
          { required: true, message: '请选择微信服务号', trigger: 'change' },
          {
            validator: (rule, value, callback) => {
              const arr = this._parentFormList.filter(item => {
                return item.appId === value
              })
              if (arr?.length >= 2) {
                callback(new Error('已被其他会员池使用'))
              } else {
                callback()
              }
            },
            trigger: 'change',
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
    }
  },
  created() {
    this.getAppId()
  },
  mounted() {},
  methods: {
    // 查询微信服务号
    async getAppId () {
      const para = {}
      para.groupId = this.groupId
      const res = await getAppIdList(para)
      if (res.bizCode === 1) {
        this.officialAccountArr = res.data || []
      } else {
        this.$message.error(res.msg);
      }
    }
  }
};
</script>

<style lang="scss" scoped>
.tip-text {
  color: #737373;
  line-height: normal;
}
</style>

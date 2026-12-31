<template>
  <el-form ref="form" label-width="140px" :model="form" :rules="rules" :disabled="disabled">
    <el-form-item label="">
      <div class="tip-text">
        <b>强烈建议</b>与
        <el-link v-if="mallId" type="primary" :underline="false" :href="`${userProjectHost}/MallCard/MallCardSettingList?mallID=${mallId}&groupID=5`" target="_blank" style="margin-top: -4px">项目开卡字段</el-link>
        <span v-else>项目开卡字段</span>
        配置一致，如微信有用户该信息，用户开卡时将自动填充并提供
      </div>
      <div class="tip-text">
        如项目开卡字段从微信都成功获取时，将直接开卡
      </div>
      <div class="tip-text">
        但当项目开卡字段有其他字段、备注字段或微信未提供一个或多个开卡必填字段时，用户需要在“开卡字段补充”页面提供所需的开卡必填字段内容
      </div>
    </el-form-item>
    <el-form-item label="微信开卡字段">
      <el-checkbox v-for="(item, index) in form.wxOpenCardFieldList" :key="index" v-model="item.openCard" :disabled="item.field === 1">{{ item.fieldName }}</el-checkbox>
      <div class="tip-text">
        提示：以上勾选字段需在
        <el-link v-if="mallId" type="primary" :underline="false" :href="`${userProjectHost}/MallCard/MallCardSettingList?mallID=${mallId}&groupID=5`" target="_blank" style="margin-top: -4px">项目开卡字段</el-link>
        <span v-else>项目开卡字段</span>
        配置中包含（标准字段，非备注字段）时才会被记录在用户信息中
      </div>
      <div class="tip-text">
        建议将以上勾选字段都在项目开卡字段中配置，但设置为非必填字段
      </div>
    </el-form-item>
  </el-form>
</template>

<script>
import config from '@/utils/config'
export default {
  components: {},
  data() {
    return {
      // 用户中心项目地址
      userProjectHost: config.userLocal,
      // 项目ID
      mallId: this.$route.query.mallID ? parseInt(this.$route.query.mallID) : undefined,
      // 集团ID
      groupId: this.$route.query.mgroupID ? parseInt(this.$route.query.mgroupID) : undefined,
      // 表单对象
      form: {
        wxOpenCardFieldList: [],
      },
      // 表单校验规则
      rules: {},
    };
  },
  computed: {
    // 是否禁用
    disabled () {
      return this.mallId && this.form.configUsageMode === 2
    }
  },
  created() {},
  mounted() {},
  methods: {}
};
</script>

<style lang="scss" scoped>
.tip-text {
  color: #737373;
  line-height: normal;
}
</style>

<template>
  <el-form
    label-width="170px"
    class="data-form"
    size="large"
    ref="form"
    :model="form"
    :rules="rules"
    :disabled="formDisabled"
  >
    <!-- <el-row>
      <el-col :span="8">
        <el-form-item label="超上限积分处理方式" prop="bonusLimitSetting">
          <el-radio v-model="form.bonusLimitSetting" :label="1">消费积分积0分，其他类型积分不允许积分</el-radio>
          <el-radio v-model="form.bonusLimitSetting" :label="2">进超上限积分审核列表</el-radio>
        </el-form-item>
      </el-col>
    </el-row>-->
    <el-row>
      <el-col :span="8">
        <el-form-item label="消费后" prop="bonusExDeadline">
          <el-input v-model.number="form.bonusExDeadline" max="365" min="1" autocomplete="off">
            <template slot="append">天可进行积分</template>
          </el-input>
        </el-form-item>
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="12">
        <el-form-item class="mg-t-30" v-if="checkPermission('BonusConfig')">
          <el-button type="primary" @click="submit('form')" size="large" :disabled="disabled">提交</el-button>
          <el-button size="large" @click="cancel" v-if="showCancel" :disabled="disabled">取消</el-button>
        </el-form-item>
      </el-col>
    </el-row>
  </el-form>
</template>

<script>
import { mapGetters } from "vuex";
import { getBonusConfigDetail, updateBonusConfig } from "@/api/pointpool/index";
export default {
  name: "point",
  props: {
    formDisabled: {
      type: Boolean,
      default: false,
    },
    showCancel: {
      type: Boolean,
      default: true,
    },
  },
  data() {
    return {
      disabled: false,
      form: {},
      rules: {
        bonusLimitSetting: [
          { required: true, message: "请选择超上限积分处理方式" },
        ],
        bonusExDeadline: [
          {
            required: true,
            type: "number",
            message: "请输入1到365的数字",
            min: 1,
            max: 365,
          },
        ],
      },
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
  },
  created() {},
  mounted() {
    this.getBonusConfigAsync();
  },
  methods: {
    cancel() {
      this.$router.back();
    },
    submit(formName) {
      this.$refs[formName].validate(async (valid) => {
        if (valid) {
          await this.updateBonusConfigAsync();
        }
      });
    },
    async getBonusConfigAsync() {
      let res = await getBonusConfigDetail({
        groupId: this.groupId,
        projectId: this.projectId,
        bonusPoolId: this.$route.query.bonusPoolId,
      });
      if (res.bizCode === 1) {
        this.form = res.data ?? {};
      } else {
        res.msg && this.$message.error(res.msg);
      }
    },
    async updateBonusConfigAsync() {
      this.disabled = true;

      let res = await updateBonusConfig({
        id: this.form.id,
        groupId: this.groupId,
        projectId: this.projectId,
        bonusPoolId: this.$route.query.bonusPoolId,
        ...this.form,
      });

      if (res.bizCode === 1) {
        await this.getBonusConfigAsync();
        this.$message.success("保存成功");
      } else {
        this.$message.error(res.msg);
      }
      this.disabled = false;
    },
  },
};
</script>

<style lang="scss" scoped></style>

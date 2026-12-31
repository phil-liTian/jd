<template>
  <el-form
    ref="form"
    label-width="170px"
    size="large"
    :model="form"
    :rules="rules"
    :disabled="formDisabled"
  >
    <el-row>
      <el-col>
        <el-form-item label="积分是否允许扣到负值" prop="bonusLowerLimitSwitch">
          <el-switch v-model="form.bonusLowerLimitSwitch" @change="changeSwitch" />
          <span class="graytip"
            >开启开关后，积分扣减时，若会员积分不足，允许积分值扣成负数；若关闭开关，则积分最低只能扣到0。</span
          >
        </el-form-item>
      </el-col>
    </el-row>
    <el-row v-if="form.bonusLowerLimitSwitch">
      <el-col>
        <el-form-item label="积分负值下限" prop="bonusLowerLimit">
          <!-- <el-input v-model.number="form.bonusLowerLimit" :max="0" type="number" /> -->
          <el-input-number
            v-model="form.bonusLowerLimit"
            :min="-999999999"
            :max="-1"
            :precision="0"
            :controls="false"
          />
          <span class="graytip"
            >代表积分扣到负值时，最低允许扣到多少积分，举例：若设置-100，则代表积分最多可以扣到-100，达到-100后无法继续扣减。</span
          >
        </el-form-item>
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="12">
        <el-form-item v-if="checkPermission('BonusConfig')" class="mg-t-30">
          <el-button type="primary" size="large" :disabled="disabled" @click="submit('form')"
            >提交</el-button
          >
          <el-button v-if="showCancel" size="large" :disabled="disabled" @click="cancel"
            >取消</el-button
          >
        </el-form-item>
      </el-col>
    </el-row>
  </el-form>
</template>

<script>
import { mapGetters } from "vuex";
import { getBonusConfigDetail, updateAdancedSetting } from "@/api/pointpool/index";
export default {
  name: "AdvancedSetting",
  props: {
    formDisabled: {
      type: Boolean,
      default: false
    },
    showCancel: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      disabled: false,
      form: {},
      rules: {
        bonusLowerLimit: [{ required: true, type: "number", message: "请输入" }]
      }
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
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
      this.$refs[formName].validate(async valid => {
        console.log(this.form);
        if (valid) {
          await this.updateBonusConfigAsync();
        }
      });
    },
    async getBonusConfigAsync() {
      const res = await getBonusConfigDetail({
        groupId: this.groupId,
        projectId: this.projectId,
        bonusPoolId: this.$route.query.bonusPoolId
      });
      if (res.bizCode === 1) {
        this.form = res.data ?? {};
      } else {
        res.msg && this.$message.error(res.msg);
      }
    },
    async updateBonusConfigAsync() {
      this.disabled = true;

      const res = await updateAdancedSetting({
        id: this.form.id,
        groupId: this.groupId,
        projectId: this.projectId,
        bonusPoolId: this.$route.query.bonusPoolId,
        ...this.form
      });

      if (res.bizCode === 1) {
        await this.getBonusConfigAsync();
        this.$message.success("保存成功");
      } else {
        this.$message.error(res.msg);
      }
      this.disabled = false;
    },
    changeSwitch(val) {
      this.form.bonusLowerLimit = null;
    }
  }
};
</script>

  <style lang="scss" scoped>
.graytip {
  display: block;
  color: #a0a0a0;
  margin-left: 0px;
}
</style>

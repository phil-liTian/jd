<template>
  <el-form :model="form" ref="form" :rules="rules" label-width="170px" size="large">
    <el-row>
      <el-col :span="12">
        <el-form-item label="可退积分时间：" prop="dayLimit">
          <el-input style="width:400px;" maxlength="2" v-model.number="form.dayLimit">
            <template slot="prepend">购买后</template>
            <template slot="append">天之内，可进行退积分操作</template>
          </el-input>
        </el-form-item>
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="8">
        <el-form-item label="退积分规则：" prop="minBonus">
          <el-input maxlength="5" v-model.number="form.minBonus">
            <template slot="prepend">积分下限</template>
          </el-input>
        </el-form-item>
      </el-col>
    </el-row>
    <el-row>
      <el-col :span="24">
        <el-form-item class="mg-t-30" v-if="checkPermission('ReturnBonusRule')">
          <el-button type="primary" @click="handleSave" size="large" :disabled="disabled">提交</el-button>
          <el-button size="large" @click="cancel" v-if="showCancel" :disabled="disabled">取消</el-button>
        </el-form-item>
      </el-col>
    </el-row>
  </el-form>
</template>

<script>
import { mapGetters } from "vuex";
import { getReturnBonusRule, updateReturnBonusRule } from "@/api/pointrule";
export default {
  name: "returnPointRule",
  props: {
    showCancel:{
      type:Boolean,
      default:true,
    },
  },
  data() {
    //可退积分时间验证
    let checkDayLimit = (rule,value,callback) =>{
      if (!Number.isInteger(value) || value < 1 || value > 30) {
        return callback(new Error("请输入 1 - 30 内的整数天"));
      }
      callback();
    };
    //退积分下限验证
    let checkMinBonus = (rule,value,callback) => {
      if (!Number.isInteger(value) || value < 0 || value > 99999) {
        return callback(new Error("请输入 0 - 99999 内的积分下限"));
      }
      callback();
    };

    return {
      disabled:false,
      form: {
        id:"",
        bonusPoolId:"",
        dayLimit: "",
        minBonus: ""
      },
      rules: {
        dayLimit: [
          { required: true, message: "请输入可退积分天数", trigger: "blur" },
          {validator:checkDayLimit,trigger:"blur"}
        ],
        minBonus: [
          { required: true, message: "请输入退积分下限", trigger: "blur" },
          {validator:checkMinBonus,trigger:"blur"}
        ]
      }
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
  },
  created() {},
  mounted() {
    this.getReturnBonusRuleAsync();
  },
  methods: {
    cancel() {
      this.$router.back();
    },
    // 查询
    async getReturnBonusRuleAsync() {
      let res = await getReturnBonusRule({
        groupId: this.groupId,
        projectId: this.projectId
      });
      if (res.bizCode === 1) {
        if (res.data) {
          this.form.id = res.data.id;
          this.form.bonusPoolId = res.data.bonusPoolId;
          this.form.dayLimit = res.data.dayLimit;
          this.form.minBonus = res.data.minBonus;
        }
      } else {
        this.$message.error(res.msg);
      }
    },
    // 保存
    handleSave() {
      this.$refs.form.validate(valid => {
        if (valid) {
          let param = {
            groupId: this.groupId,
            projectId: this.projectId,
            ...this.form
          };
          this.updateReturnBonusRuleAsync(param);
        }
      });
    },
    async updateReturnBonusRuleAsync(param) {
      this.disabled = true;
      let res = await updateReturnBonusRule(param);
      if (res.bizCode === 1) {
        this.$message.success("保存成功");
        await this.getReturnBonusRuleAsync();
      } else {
        this.$message.error(res.msg);
      }
      this.disabled = false;
    }
  }
};
</script>

<style lang="scss" scoped>
.content-box-pd {
  padding-top: 20px;
}
</style>

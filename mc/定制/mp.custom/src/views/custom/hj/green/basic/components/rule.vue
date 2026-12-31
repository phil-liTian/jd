<template>
  <div class="app-container">
    <div class="mg-box">
      <el-form :model="formData" label-width="170px" class="form">
        <el-form-item label="成长进度值：" prop="saplingEnergy">
          <el-input v-model="formData.saplingEnergy" class="input-lay"></el-input>
          <span>能量值，可成长为树苗</span>
        </el-form-item>
        <el-form-item label="" prop="treeEnergy">
          <el-input v-model="formData.treeEnergy" class="input-lay"></el-input>
          <span>能量值，可成长为大树</span>
        </el-form-item>
        <el-form-item label="能量值有效期：" prop="energyLife">
          <el-input v-model="formData.energyLife" class="input-lay"></el-input>
          <span>天</span>
        </el-form-item>
        <el-form-item label="" style="margin: -15px 0 0;">
          <span class="el-upload__tip" style="color: #999;"
            >自成功激活能量值起N*24小时内可收取，过期自动失效</span
          >
        </el-form-item>
        <el-form-item label="过期提醒时效：" prop="expirationReminder">
          <el-input v-model="formData.expirationReminder" class="input-lay"></el-input>
          <span>小时</span>
          <el-tooltip
            class="item"
            effect="dark"
            content="如配置24小时，则1号1点轮询任务获取将于2号1：00-2:00将过期的能量值明细，对去重后且今日未推送过提醒的会员创建推送任务"
            placement="right"
          >
            <i class="el-icon-question" style="color: #999"></i>
          </el-tooltip>
        </el-form-item>
        <el-form-item label="" style="margin: -15px 0 0;">
          <span class="el-upload__tip" style="color: #999;"
            >小时轮询任务，对距当前时间N小时后时段内将过期未收取的能量值发送提醒，单个自然日单会员仅通知1次</span
          >
        </el-form-item>
        <el-form-item label="任务活跃提醒时效：" prop="taskActiveReminder">
          <el-input v-model="formData.taskActiveReminder" class="input-lay"></el-input>
          <span>天</span>
          <el-tooltip
            class="item"
            effect="dark"
            content="如配置10天，会员最后一次能量变更在1号，则11号会对该会员推送提醒任务，如会员未回归操作，则21号会对该会员再次推送提醒任务"
            placement="right"
          >
            <i class="el-icon-question" style="color: #999"></i>
          </el-tooltip>
        </el-form-item>
        <el-form-item label="" style="margin: -15px 0 0;">
          <span class="el-upload__tip" style="color: #999;"
            >每日定时任务，对距当日N天内无任何能量值明细增减的会员发送提醒，单个提醒周期内单会员仅通知1次</span
          >
        </el-form-item>
        <el-form-item label="积分兑换比例：" prop="unitEnergy">
          <el-input v-model="formData.unitEnergy" class="input-lay"></el-input>
          <span style="margin-right: 10px">能量值兑</span>
          <el-input v-model="formData.unitBonus" class="input-lay"></el-input>
          <span>积分</span>
        </el-form-item>
        <el-form-item label="" style="margin: -15px 0 0;">
          <span class="el-upload__tip" style="color: #999;"
            >仅支持整比例兑换，如配置100能量值兑10积分，则需整百兑换，不可用10能量值兑1积分</span
          >
        </el-form-item>
        <el-form-item label="树苗兑换值：" prop="saplingRedemption">
          <el-input v-model="formData.saplingRedemption" class="input-lay"></el-input>
          <span>能量值</span>
        </el-form-item>
        <el-form-item label="排行页面文案：" prop="rankDes">
          <el-input v-model="formData.rankDes" class="input-lay lng"></el-input>
        </el-form-item>
        <el-form-item label="公益金兑换比例：" prop="unitFundEnergy">
          <el-input v-model="formData.unitFundEnergy" class="input-lay"></el-input>
          <span style="margin-right: 10px">能量值兑</span>
          <el-input v-model="formData.unitFund" class="input-lay"></el-input>
          <span>公益金</span>
        </el-form-item>
        <el-form-item label="公益金捐赠说明：" prop="fundDes">
          <quill-editor
            id="content"
            ref="content"
            v-model="formData.fundDes"
            class="myQuillEditor wd-800"
            :height="220"
          >
          </quill-editor>
        </el-form-item>
        <el-form-item>
          <el-button
            type="primary"
            class="wd-80"
            @click="updateBaseConfig"
            v-if="checkPermission('HJ_ENERGY_BASE_CONFIG_EDIT')"
            >保存</el-button
          >
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script>
import { UpdateBaseConfig } from "@/api/hj-energy-api";
import QuillEditor from "@/components/QuillEditor";
export default {
  components: { QuillEditor },
  computed: {},
  props: ["config"],
  data() {
    return {
      formData: {
        saplingEnergy: "",
        treeEnergy: "",
        energyLife: "",
        expirationReminder: "",
        taskActiveReminder: "",
        unitEnergy: "",
        unitBonus: "",
        unitFundEnergy: "",
        unitFund: "",
        saplingRedemption: "",
        fundDes: "",
        rankDes: ""
      }
    };
  },
  watch: {
    config(value) {
      this.formData.saplingEnergy = value.saplingEnergy ? value.saplingEnergy : "";
      this.formData.treeEnergy = value.treeEnergy ? value.treeEnergy : "";
      this.formData.energyLife = value.energyLife ? value.energyLife : "";
      this.formData.expirationReminder = value.expirationReminder ? value.expirationReminder : "";
      this.formData.taskActiveReminder = value.taskActiveReminder ? value.taskActiveReminder : "";
      this.formData.unitEnergy = value.unitEnergy ? value.unitEnergy : "";
      this.formData.unitBonus = value.unitBonus ? value.unitBonus : "";
      this.formData.unitFund = value.unitFund ? value.unitFund : "";
      this.formData.unitFundEnergy = value.unitFundEnergy ? value.unitFundEnergy : "";
      this.formData.saplingRedemption = value.saplingRedemption ? value.saplingRedemption : "";
      this.formData.fundDes = value.fundDes ? value.fundDes : "";
      this.formData.rankDes = value.rankDes ? value.rankDes : "";
    }
  },
  methods: {
    updateBaseConfig() {
      UpdateBaseConfig(this.formData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            this.$message.success("保存成功");
          }
        } else {
          this.$message.error(res.e);
        }
      });
    }
  },
  mounted() {}
};
</script>
<style scoped>
.input-lay {
  width: 10%;
  margin-right: 10px;
  &.lng {
    width: 40%;
  }
}
</style>

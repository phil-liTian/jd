<template>
  <el-dialog :visible="dialogVisible" :title="title" width="1000px" :before-close="handleClose">
    <el-form ref="form" label-width="140px" :model="form" :rules="rules">
      <el-form-item label="自动入场策略">
        <div class="tip-text mg-t-6">
          1. 用户打开小程序进入任意页面即向微信上报入场
        </div>
        <div class="tip-text">
          2. 上报入场后，用户在该商场所有圈店的微信商户号消费，商场都将收到交易记录用于消费积分
        </div>
        <div class="tip-text">
          3. 除非用户在其他商场入场，否则持续至当天24时之前都将认为是在场状态
        </div>
        <div class="tip-text" style="color: #e6a23c">
          注意：该功能可能导致用户并未到场的情况下因为打开小程序而自动完成了入场，则用户在微信商户号统一的连锁商户消费时，商场也会收到交易记录，并可能触发自动积分。
        </div>
      </el-form-item>
      <el-form-item label="自动入场功能">
        <el-switch v-model="form.admission"></el-switch>
      </el-form-item>
    </el-form>
    <div class="footer-btn">
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleSubmit">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { getMallMerberCardConfig, setMallMerberCardConfig } from "@/api/member";
export default {
  components: {},
  props: {
    // 商场ID
    mallId: {
      type: Number,
      required: true
    }
  },
  data() {
    return {
      // dialog显示隐藏
      dialogVisible: false,
      // dialog标题
      title: "自动入场功能",
      // 表单对象
      form: {},
      // 表单校验规则
      rules: {}
    };
  },
  mounted() {},
  methods: {
    /**
     * 打开弹窗
     */
    handleOpen() {
      this.dialogVisible = true;
      this.handleGetConfig();
    },

    /**
     * 关闭弹窗
     */
    handleClose() {
      this.dialogVisible = false;
    },

    /**
     * 查询配置
     */
    async handleGetConfig() {
      const para = {};
      para.mallId = this.mallId;
      const res = await getMallMerberCardConfig(para);
      if (res.bizCode === 1) {
        this.form = res.data;
      } else {
        this.$message.error(res.msg);
      }
    },

    /**
     * 保存
     */
    async handleSubmit() {
      const para = {
        ...this.form,
        type: 2,
        mallId: this.mallId
      };
      const res = await setMallMerberCardConfig(para);
      if (res.bizCode === 1) {
        this.$message.success('保存成功');
        this.handleClose();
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

// 弹窗底部按钮组
.footer-btn {
  display: flex;
  justify-content: flex-end;
}
</style>

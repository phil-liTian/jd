<template>
  <el-dialog
    title="审核操作"
    :visible.sync="dialogVisible"
    width="600px"
    :close-on-click-modal="false"
    :before-close="beforeClose"
    @close="handleClose"
  >
    <div class="audit-dialog-body">
      <div class="form-label">审核结果</div>
      <el-radio-group v-model="action" @change="handleActionChange">
        <el-radio :label="1">通过</el-radio>
        <el-radio :label="2">驳回</el-radio>
      </el-radio-group>

      <div class="reason-field">
        <div class="form-label">
          {{ action === 1 ? "通过理由（非必填）" : "驳回理由" }}
        </div>
        <el-input
          v-model="reason"
          type="textarea"
          :rows="6"
          resize="none"
          maxlength="50"
          show-word-limit
          :placeholder="reasonPlaceholder"
        />
      </div>
    </div>

    <div slot="footer" class="dialog-footer">
      <el-button :disabled="submitting" @click="dialogVisible = false">取消</el-button>
      <el-button
        type="primary"
        :loading="submitting"
        :disabled="confirmDisabled"
        @click="submitAudit"
      >
        确认
      </el-button>
    </div>
  </el-dialog>
</template>

<script>
import { mapGetters } from "vuex";
import { audit } from "@/api/activityUpload";

export default {
  name: "ActivityUploadAuditDialog",
  props: {
    visible: {
      type: Boolean,
      default: false
    },
    record: {
      type: Object,
      default() {
        return null;
      }
    }
  },
  data() {
    return {
      dialogVisible: false,
      action: 1,
      reason: "",
      submitting: false
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    reasonPlaceholder() {
      return this.action === 1
        ? "请输入通过理由（选填，最多50字）"
        : "请输入驳回理由（最多50字）";
    },
    trimmedReason() {
      return this.reason.trim();
    },
    reasonLength() {
      return Array.from(this.trimmedReason).length;
    },
    confirmDisabled() {
      if (this.submitting) return true;
      if (this.reasonLength > 50) return true;
      if (this.action === 1) return false;
      return !this.trimmedReason;
    }
  },
  watch: {
    visible(val) {
      this.dialogVisible = val;
      if (val) {
        this.resetForm();
      }
    }
  },
  methods: {
    handleActionChange() {
      this.reason = "";
    },
    beforeClose(done) {
      if (!this.submitting) {
        done();
      }
    },
    async submitAudit() {
      if (this.confirmDisabled || !this.record || !this.record.id) return;

      this.submitting = true;
      try {
        const res = await audit({
          mallId: this.mallId,
          id: this.record.id,
          action: this.action,
          reason: this.trimmedReason || null
        });

        if (res.m === 1 && res.d && res.d.bizCode === 1) {
          this.$message.success(this.action === 1 ? "审核通过" : "审核驳回成功");
          this.$emit("success");
          this.dialogVisible = false;
          return;
        }

        if (res.m === 1 && res.d) {
          const message = res.d.msg || "审核失败";
          this.$message.warning(message);
          if (message === "该记录已审核") {
            this.$emit("success");
            this.dialogVisible = false;
          }
        }
      } catch (e) {
        this.$message.error("审核失败");
      } finally {
        this.submitting = false;
      }
    },
    resetForm() {
      this.action = 1;
      this.reason = "";
      this.submitting = false;
    },
    handleClose() {
      this.$emit("update:visible", false);
      this.resetForm();
    }
  }
};
</script>

<style lang="scss" scoped>
.audit-dialog-body {
  padding: 8px 10px 18px;
}

.form-label {
  margin-bottom: 14px;
  color: #606266;
  font-size: 15px;
}

.reason-field {
  position: relative;
  margin-top: 32px;
}

</style>

<template>
  <el-dialog
    :title="dialogTitle"
    :visible.sync="dialogVisible"
    width="900px"
    :close-on-click-modal="false"
    @close="handleClose"
  >
    <div v-loading="loading" class="detail-dialog-body">
      <template v-if="detail.id">
        <el-row :gutter="24">
          <el-col :span="12">
            <div class="detail-field">
              <div class="detail-label">上传人</div>
              <div class="detail-value">{{ uploaderText }}</div>
            </div>
          </el-col>
          <el-col :span="12">
            <div class="detail-field">
              <div class="detail-label">上传时间</div>
              <div class="detail-value">{{ formatDateTime(detail.createTime) }}</div>
            </div>
          </el-col>
        </el-row>

        <el-row :gutter="24">
          <el-col :span="12">
            <div class="detail-field">
              <div class="detail-label">类型</div>
              <div class="detail-value">{{ contentTypeName }}</div>
            </div>
          </el-col>
          <el-col :span="12">
            <div class="detail-field">
              <div class="detail-label">品牌</div>
              <div class="detail-value">{{ detail.shopName || "--" }}</div>
            </div>
          </el-col>
        </el-row>

        <div class="detail-field">
          <div class="detail-label">编号</div>
          <div class="detail-value">{{ detail.businessNo || "--" }}</div>
        </div>

        <div class="detail-field">
          <div class="detail-label">{{ contentNameLabel }}</div>
          <div class="detail-value">{{ detail.name || "--" }}</div>
        </div>

        <div class="detail-field">
          <div class="detail-label">{{ contentTimeLabel }}</div>
          <div class="detail-value">{{ contentTimeText }}</div>
        </div>

        <div class="detail-field">
          <div class="detail-label">详情</div>
          <div class="detail-value detail-description">{{ detail.detail || "--" }}</div>
        </div>

        <div class="detail-field">
          <div class="detail-label">关联附件</div>
          <div class="attachment-box">
            <div class="attachment-name">
              <i class="el-icon-paperclip"></i>
              {{ detail.imageFileName || "--" }}
            </div>
            <img
              v-if="imageThumbUrl"
              class="attachment-image"
              :src="imageThumbUrl"
              alt="关联附件"
              @click="previewImage"
            />
            <span v-else class="empty-value">--</span>
          </div>
        </div>

        <el-row :gutter="24">
          <el-col :span="12">
            <div class="detail-field">
              <div class="detail-label">地点</div>
              <div class="detail-value">{{ detail.location || "--" }}</div>
            </div>
          </el-col>
          <el-col :span="12">
            <div class="detail-field">
              <div class="detail-label">标签</div>
              <div class="detail-value tag-value">
                <template v-if="detail.tags && detail.tags.length">
                  <el-tag v-for="tag in detail.tags" :key="tag" size="small">{{ tag }}</el-tag>
                </template>
                <span v-else>--</span>
              </div>
            </div>
          </el-col>
        </el-row>

        <div v-if="detail.auditStatus !== 1" class="audit-info">
          <div class="section-title">审核信息</div>
          <el-row :gutter="24">
            <el-col :span="12">
              <div class="audit-field">
                <div class="audit-label">审核人</div>
                <div>{{ auditorName }}</div>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="audit-field">
                <div class="audit-label">审核时间</div>
                <div>{{ formatDateTime(detail.auditTime) }}</div>
              </div>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="12">
              <div class="audit-field">
                <div class="audit-label">审核结果</div>
                <div :class="auditStatusClass">{{ auditStatusName }}</div>
              </div>
            </el-col>
            <el-col :span="12">
              <div class="audit-field">
                <div class="audit-label">原因</div>
                <div>{{ detail.auditReason || "--" }}</div>
              </div>
            </el-col>
          </el-row>
        </div>
      </template>

      <EmptyArea v-else-if="!loading" />
    </div>

    <div slot="footer" class="dialog-footer">
      <el-button @click="dialogVisible = false">关闭</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { mapGetters } from "vuex";
import { previewImages } from "hevue-img-preview/v2";
import EmptyArea from "@/components/MP/empty";
import { formatImgUrl } from "@/utils";
import { getInfo } from "@/api/activityUpload";

export default {
  name: "ActivityUploadDetailDialog",
  components: {
    EmptyArea
  },
  props: {
    visible: {
      type: Boolean,
      default: false
    },
    recordId: {
      type: [String, Number],
      default: null
    }
  },
  data() {
    return {
      dialogVisible: false,
      loading: false,
      detail: {}
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    contentTypeName() {
      return { 1: "活动", 2: "优惠", 3: "新品" }[this.detail.contentType] || "--";
    },
    dialogTitle() {
      return this.contentTypeName === "--" ? "上传详情" : `${this.contentTypeName}详情`;
    },
    contentNameLabel() {
      return { 1: "活动名称", 2: "优惠名称", 3: "新品名称" }[this.detail.contentType] || "名称";
    },
    contentTimeLabel() {
      return this.detail.contentType === 3 ? "上新时间" : `${this.contentTypeName}时间`;
    },
    contentTimeText() {
      if (!this.detail.contentStartDate) return "--";
      if (this.detail.contentType === 3) return this.detail.contentStartDate;
      if (!this.detail.contentEndDate) return this.detail.contentStartDate;
      return `${this.detail.contentStartDate} 至 ${this.detail.contentEndDate}`;
    },
    uploaderText() {
      const name = this.detail.uploaderName || "--";
      return this.detail.uploaderAccount ? `${name}（${this.detail.uploaderAccount}）` : name;
    },
    imageThumbUrl() {
      return this.detail.imageURL ? formatImgUrl(this.detail.imageURL, 160, 160) : "";
    },
    imagePreviewUrl() {
      return this.detail.imageURL ? formatImgUrl(this.detail.imageURL, 1200, 1200, 0, 100) : "";
    },
    auditorName() {
      if (this.detail.auditStatus === 2) return "系统";
      return this.detail.auditorName || "--";
    },
    auditStatusName() {
      return {
        2: "自动通过",
        3: "已通过",
        4: "已驳回"
      }[this.detail.auditStatus] || "--";
    },
    auditStatusClass() {
      return {
        2: "status-green",
        3: "status-green",
        4: "status-red"
      }[this.detail.auditStatus];
    }
  },
  watch: {
    visible(val) {
      this.dialogVisible = val;
      if (val && this.recordId) {
        this.fetchDetail();
      }
    }
  },
  methods: {
    async fetchDetail() {
      this.loading = true;
      this.detail = {};
      try {
        const res = await getInfo({ mallId: this.mallId, id: this.recordId });
        if (res.m === 1 && res.d && res.d.bizCode === 1) {
          this.detail = res.d.data || {};
        } else if (res.m === 1 && res.d && res.d.msg) {
          this.$message.warning(res.d.msg);
        }
      } catch (e) {
        this.detail = {};
      } finally {
        this.loading = false;
      }
    },
    previewImage() {
      if (!this.imagePreviewUrl) return;
      previewImages(this.imagePreviewUrl);
    },
    formatDateTime(dateTime) {
      if (!dateTime) return "--";
      return String(dateTime)
        .replace("T", " ")
        .replace(/\.\d+$/, "");
    },
    handleClose() {
      this.$emit("update:visible", false);
      this.detail = {};
    }
  }
};
</script>

<style lang="scss" scoped>
.detail-dialog-body {
  min-height: 220px;
}

.detail-field {
  margin-bottom: 20px;
}

.detail-label {
  margin-bottom: 10px;
  color: #606266;
  font-size: 14px;
}

.detail-value {
  min-height: 44px;
  padding: 12px 16px;
  color: #303133;
  line-height: 20px;
  background: #f5f7fa;
  border-radius: 4px;
  box-sizing: border-box;
}

.detail-description {
  min-height: 88px;
  white-space: pre-wrap;
  word-break: break-all;
}

.attachment-box {
  padding: 16px;
  border: 1px solid #ebeef5;
  border-radius: 4px;
}

.attachment-name {
  margin-bottom: 14px;
  color: #303133;

  i {
    margin-right: 6px;
    color: #909399;
  }
}

.attachment-image {
  display: block;
  width: 120px;
  height: 120px;
  object-fit: cover;
  border-radius: 4px;
  cursor: pointer;
}

.empty-value {
  color: #909399;
}

.tag-value {
  display: flex;
  align-items: center;
  gap: 8px;
}

.audit-info {
  margin-top: 8px;
  padding-top: 20px;
  border-top: 1px solid #ebeef5;
}

.section-title {
  margin-bottom: 18px;
  color: #303133;
  font-size: 16px;
  font-weight: 500;
}

.audit-field {
  min-height: 58px;
  margin-bottom: 10px;
  color: #303133;
}

.audit-label {
  margin-bottom: 8px;
  color: #909399;
}

::v-deep .el-dialog__body {
  max-height: 68vh;
  overflow-y: auto;
}
</style>

<template>
  <div>
    <el-dialog
      title="免审商户管理"
      :visible.sync="dialogVisible"
      width="850px"
      :close-on-click-modal="false"
      @close="handleClose"
    >
      <div class="exempt-description">被添加到名单中的商户提交活动后将自动通过审核。</div>
      <div class="exempt-actions">
        <el-button
          v-if="canEdit"
          type="primary"
          icon="el-icon-plus"
          @click="addDialogVisible = true"
        >
          新增免审商户
        </el-button>
      </div>

      <div v-loading="loading" class="exempt-list">
        <el-table v-if="shopList.length" :data="shopList">
          <el-table-column prop="shopName" label="商户名称" min-width="180">
            <template slot-scope="scope">{{ scope.row.shopName || "--" }}</template>
          </el-table-column>
          <el-table-column prop="creator" label="添加人" min-width="150">
            <template slot-scope="scope">{{ scope.row.creator || "--" }}</template>
          </el-table-column>
          <el-table-column prop="createTime" label="添加时间" min-width="190">
            <template slot-scope="scope">
              {{ formatDateTime(scope.row.createTime) }}
            </template>
          </el-table-column>
          <el-table-column v-if="canEdit" label="操作" width="100">
            <template slot-scope="scope">
              <el-button type="text" class="delete-button" @click="removeShop(scope.row)">
                删除
              </el-button>
            </template>
          </el-table-column>
        </el-table>
        <EmptyArea v-else-if="!loading" />
      </div>

      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">关闭</el-button>
      </div>
    </el-dialog>

    <AddExemptShopDialog
      :visible.sync="addDialogVisible"
      @success="handleAddSuccess"
    />
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import EmptyArea from "@/components/MP/empty";
import AddExemptShopDialog from "./AddExemptShopDialog.vue";
import {
  deleteExemptShop as deleteActivityUploadExemptShop,
  getExemptShopList
} from "@/api/activityUpload";

export default {
  name: "ActivityUploadExemptShopDialog",
  components: {
    EmptyArea,
    AddExemptShopDialog
  },
  props: {
    visible: {
      type: Boolean,
      default: false
    }
  },
  data() {
    return {
      dialogVisible: false,
      addDialogVisible: false,
      loading: false,
      shopList: []
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    canEdit() {
      return this.checkPermission("ActivityUploadManageEdit");
    }
  },
  watch: {
    visible(val) {
      this.dialogVisible = val;
      if (val) {
        this.fetchShopList();
      }
    }
  },
  methods: {
    async fetchShopList() {
      this.loading = true;
      try {
        const res = await getExemptShopList({ mallId: this.mallId, keyword: "" });
        if (res.m === 1 && res.d && res.d.bizCode === 1) {
          this.shopList = res.d.data || [];
        } else {
          this.shopList = [];
          if (res.m === 1 && res.d && res.d.msg) {
            this.$message.warning(res.d.msg);
          }
        }
      } catch (e) {
        this.shopList = [];
      } finally {
        this.loading = false;
      }
    },
    removeShop(shop) {
      this.$confirm("确认将该商户移出免审名单吗？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
        })
        .then(async () => {
          const res = await deleteActivityUploadExemptShop({
            mallId: this.mallId,
            shopId: shop.shopId
          });
          if (res.m === 1 && res.d && res.d.bizCode === 1) {
            this.$message.success("删除成功");
            this.fetchShopList();
          } else if (res.m === 1 && res.d) {
            this.$message.warning(res.d.msg || "删除失败");
          }
        })
        .catch(action => {
          if (action !== "cancel" && action !== "close") {
            this.$message.error("删除失败");
          }
        });
    },
    handleAddSuccess() {
      this.fetchShopList();
    },
    formatDateTime(dateTime) {
      if (!dateTime) return "--";
      return String(dateTime)
        .replace("T", " ")
        .replace(/\.\d+$/, "");
    },
    handleClose() {
      this.addDialogVisible = false;
      this.shopList = [];
      this.$emit("update:visible", false);
    }
  }
};
</script>

<style lang="scss" scoped>
.exempt-description {
  margin-bottom: 20px;
  color: #606266;
  line-height: 22px;
}

.exempt-actions {
  margin-bottom: 24px;
}

.exempt-list {
  min-height: 220px;
  border-top: 1px solid #ebeef5;
  padding-top: 24px;
}

.delete-button {
  color: #f56c6c;
}
</style>

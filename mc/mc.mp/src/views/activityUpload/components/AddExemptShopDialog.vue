<template>
  <el-dialog
    title="新增免审商户"
    :visible.sync="dialogVisible"
    width="1100px"
    :close-on-click-modal="false"
    :before-close="beforeClose"
    append-to-body
    @close="handleClose"
  >
    <div class="candidate-summary">
      <span>当前商场</span>
      <span class="selected-count">已选择 {{ selectedShopIds.length }} 家商户</span>
    </div>

    <div class="candidate-toolbar">
      <el-checkbox
        :value="allSelected"
        :indeterminate="allIndeterminate"
        @change="toggleAll"
      >
        全部商户
      </el-checkbox>
      <el-input
        v-model="keyword"
        clearable
        placeholder="搜索选择商户"
        class="candidate-search"
        @keyup.enter.native="searchCandidates"
        @clear="searchCandidates"
      >
        <el-button slot="append" icon="el-icon-search" @click="searchCandidates" />
      </el-input>
    </div>

    <div v-loading="loading" class="candidate-content">
      <template v-if="candidateGroups.length">
        <div v-for="group in candidateGroups" :key="group.key" class="candidate-group">
          <div class="group-title">
            <el-checkbox
              :value="isGroupSelected(group)"
              :indeterminate="isGroupIndeterminate(group)"
              @change="toggleGroup(group, $event)"
            >
              {{ group.name }}
            </el-checkbox>
          </div>
          <el-checkbox-group v-model="selectedShopIds" class="shop-list">
            <el-checkbox
              v-for="shop in group.shops"
              :key="shop.shopId"
              :label="shop.shopId"
              border
              class="shop-item"
            >
              <span :title="shop.shopName">{{ shop.shopName || "--" }}</span>
            </el-checkbox>
          </el-checkbox-group>
        </div>
      </template>
      <EmptyArea v-else-if="!loading" />
    </div>

    <div slot="footer" class="dialog-footer">
      <span class="footer-count">已选择 {{ selectedShopIds.length }} 家商户</span>
      <el-button :disabled="submitting" @click="dialogVisible = false">取消</el-button>
      <el-button
        type="primary"
        :loading="submitting"
        :disabled="!selectedShopIds.length || submitting"
        @click="submit"
      >
        确定
      </el-button>
    </div>
  </el-dialog>
</template>

<script>
import { mapGetters } from "vuex";
import EmptyArea from "@/components/MP/empty";
import {
  addExemptShop,
  getExemptShopCandidateList
} from "@/api/activityUpload";

export default {
  name: "ActivityUploadAddExemptShopDialog",
  components: {
    EmptyArea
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
      loading: false,
      submitting: false,
      keyword: "",
      candidateList: [],
      selectedShopIds: []
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    candidateGroups() {
      const groups = [];
      const groupMap = {};

      this.candidateList.forEach(shop => {
        const hasCommercialType = shop.commercialTypeId && shop.commercialTypeName;
        const key = hasCommercialType ? String(shop.commercialTypeId) : "other";
        if (!groupMap[key]) {
          groupMap[key] = {
            key,
            name: hasCommercialType ? shop.commercialTypeName : "其他",
            shops: []
          };
          groups.push(groupMap[key]);
        }
        groupMap[key].shops.push(shop);
      });

      return groups;
    },
    visibleCandidateIds() {
      return this.candidateList.map(shop => shop.shopId);
    },
    allSelected() {
      return (
        this.visibleCandidateIds.length > 0 &&
        this.visibleCandidateIds.every(shopId => this.selectedShopIds.includes(shopId))
      );
    },
    allIndeterminate() {
      const selectedCount = this.visibleCandidateIds.filter(shopId =>
        this.selectedShopIds.includes(shopId)
      ).length;
      return selectedCount > 0 && selectedCount < this.visibleCandidateIds.length;
    }
  },
  watch: {
    visible(val) {
      this.dialogVisible = val;
      if (val) {
        this.resetData();
        this.fetchCandidates();
      }
    }
  },
  methods: {
    async fetchCandidates() {
      this.loading = true;
      try {
        const res = await getExemptShopCandidateList({
          mallId: this.mallId,
          keyword: this.keyword.trim()
        });
        if (res.m === 1 && res.d && res.d.bizCode === 1) {
          this.candidateList = res.d.data || [];
        } else {
          this.candidateList = [];
          if (res.m === 1 && res.d && res.d.msg) {
            this.$message.warning(res.d.msg);
          }
        }
      } catch (e) {
        this.candidateList = [];
      } finally {
        this.loading = false;
      }
    },
    searchCandidates() {
      this.fetchCandidates();
    },
    beforeClose(done) {
      if (!this.submitting) {
        done();
      }
    },
    toggleAll(checked) {
      this.updateSelection(this.visibleCandidateIds, checked);
    },
    toggleGroup(group, checked) {
      this.updateSelection(
        group.shops.map(shop => shop.shopId),
        checked
      );
    },
    updateSelection(shopIds, checked) {
      const selected = new Set(this.selectedShopIds);
      shopIds.forEach(shopId => {
        if (checked) {
          selected.add(shopId);
        } else {
          selected.delete(shopId);
        }
      });
      this.selectedShopIds = Array.from(selected);
    },
    isGroupSelected(group) {
      const shopIds = group.shops.map(shop => shop.shopId);
      return shopIds.length > 0 && shopIds.every(shopId => this.selectedShopIds.includes(shopId));
    },
    isGroupIndeterminate(group) {
      const shopIds = group.shops.map(shop => shop.shopId);
      const selectedCount = shopIds.filter(shopId => this.selectedShopIds.includes(shopId)).length;
      return selectedCount > 0 && selectedCount < shopIds.length;
    },
    async submit() {
      if (!this.selectedShopIds.length || this.submitting) return;

      this.submitting = true;
      try {
        const shopIds = Array.from(new Set(this.selectedShopIds));
        const res = await addExemptShop({ mallId: this.mallId, shopIds });
        if (res.m === 1 && res.d && res.d.bizCode === 1) {
          this.$message.success("新增免审商户成功");
          this.$emit("success");
          this.dialogVisible = false;
        } else if (res.m === 1 && res.d) {
          this.$message.warning(res.d.msg || "新增免审商户失败");
        }
      } catch (e) {
        this.$message.error("新增免审商户失败");
      } finally {
        this.submitting = false;
      }
    },
    resetData() {
      this.loading = false;
      this.submitting = false;
      this.keyword = "";
      this.candidateList = [];
      this.selectedShopIds = [];
    },
    handleClose() {
      this.$emit("update:visible", false);
      this.resetData();
    }
  }
};
</script>

<style lang="scss" scoped>
.candidate-summary {
  display: flex;
  align-items: center;
  gap: 18px;
  margin-bottom: 20px;
  color: #303133;
  font-size: 16px;
  font-weight: 500;
}

.selected-count,
.footer-count {
  color: #909399;
  font-size: 14px;
  font-weight: normal;
}

.candidate-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 18px 20px;
  background: #f5f7fa;
}

.candidate-search {
  width: 360px;
}

.candidate-content {
  min-height: 260px;
  max-height: 52vh;
  padding: 6px 20px 20px;
  overflow-y: auto;
}

.candidate-group {
  padding: 18px 0;
  border-bottom: 1px solid #ebeef5;
}

.group-title {
  margin-bottom: 14px;
  font-weight: 500;
}

.shop-list {
  display: flex;
  flex-wrap: wrap;
  gap: 12px 14px;
}

.shop-item {
  width: 160px;
  margin: 0 !important;
  overflow: hidden;

  span {
    display: inline-block;
    max-width: 108px;
    overflow: hidden;
    text-overflow: ellipsis;
    vertical-align: middle;
    white-space: nowrap;
  }
}

.dialog-footer {
  display: flex;
  align-items: center;
  justify-content: flex-end;
}

.footer-count {
  margin-right: auto;
}
</style>

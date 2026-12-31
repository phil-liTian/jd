<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>

      <div class="mg-con-box">
        <div class="mg-search-box activity-upload-search">
          <el-form ref="searchForm" label-width="100px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="编号">
                  <el-input
                    v-model="searchData.businessNo"
                    clearable
                    placeholder="请输入编号"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="上传人名称">
                  <el-input
                    v-model="searchData.uploaderName"
                    clearable
                    placeholder="请输入上传人名称"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="账号">
                  <el-input
                    v-model="searchData.uploaderAccount"
                    clearable
                    placeholder="请输入账号"
                  />
                </el-form-item>
              </el-col>
            </el-row>

            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="品牌">
                  <el-input
                    v-model="searchData.shopName"
                    clearable
                    placeholder="请输入品牌"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="类型">
                  <el-select
                    v-model="searchData.contentType"
                    clearable
                    placeholder="全部"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in contentTypeOptions"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="名称">
                  <el-input v-model="searchData.name" clearable placeholder="请输入名称" />
                </el-form-item>
              </el-col>
            </el-row>

            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="上传时间">
                  <el-date-picker
                    v-model="searchData.uploadTimeRange"
                    type="daterange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="yyyy-MM-dd"
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="审核状态">
                  <el-select
                    v-model="searchData.auditStatus"
                    clearable
                    placeholder="全部"
                    style="width: 100%"
                  >
                    <el-option
                      v-for="item in auditStatusOptions"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <div class="search-actions">
              <el-button size="small" round @click="resetSearch">重置</el-button>
              <el-button
                type="primary"
                size="small"
                icon="el-icon-search"
                round
                @click="search"
              >
                查询
              </el-button>
            </div>
          </el-form>
        </div>

        <div class="mg-operation-box activity-upload-operation">
          <el-button
            v-if="hasEditPermission"
            plain
            size="small"
            type="primary"
            icon="el-icon-s-custom"
            @click="openExemptShop"
          >
            免审商户管理
          </el-button>
        </div>

        <div v-loading="table.listLoading" class="mg-result-box activity-upload-result">
          <el-table v-if="table.pageData.length" :data="table.pageData" stripe>
            <el-table-column prop="businessNo" label="编号" min-width="150">
              <template slot-scope="scope">
                <span class="business-no">{{ scope.row.businessNo || "--" }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="uploaderName" label="上传人名称" min-width="110" />
            <el-table-column prop="uploaderAccount" label="账号" min-width="120" />
            <el-table-column prop="shopName" label="品牌" min-width="130" show-overflow-tooltip />
            <el-table-column prop="contentType" label="类型" min-width="80">
              <template slot-scope="scope">
                {{ getContentTypeName(scope.row.contentType) }}
              </template>
            </el-table-column>
            <el-table-column prop="name" label="名称" min-width="160" show-overflow-tooltip />
            <el-table-column prop="createTime" label="上传时间" min-width="150">
              <template slot-scope="scope">
                {{ formatDateTime(scope.row.createTime) }}
              </template>
            </el-table-column>
            <el-table-column prop="auditStatus" label="审核状态" min-width="100">
              <template slot-scope="scope">
                <span :class="getAuditStatusClass(scope.row.auditStatus)">
                  {{ getAuditStatusName(scope.row.auditStatus) }}
                </span>
              </template>
            </el-table-column>
            <el-table-column label="操作" min-width="150" fixed="right">
              <template slot-scope="scope">
                <el-button type="text" size="small" @click="openDetail(scope.row)">
                  查看详情
                </el-button>
                <el-button
                  v-if="scope.row.auditStatus === 1 && hasEditPermission"
                  type="text"
                  size="small"
                  class="audit-button"
                  @click="openAudit(scope.row)"
                >
                  审核
                </el-button>
              </template>
            </el-table-column>
          </el-table>

          <EmptyArea v-show="!table.listLoading && !table.pageData.length" />
        </div>

        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            :auto-scroll="false"
            @pagination="changePage"
          />
        </div>
      </div>
    </div>

    <DetailDialog
      :visible.sync="detailDialogVisible"
      :record-id="selectedRecordId"
    />
    <AuditDialog
      :visible.sync="auditDialogVisible"
      :record="selectedRecord"
      @success="handleAuditSuccess"
    />
    <ExemptShopDialog :visible.sync="exemptShopDialogVisible" />
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import EmptyArea from "@/components/MP/empty";
import { getPage as getActivityUploadPage } from "@/api/activityUpload";
import DetailDialog from "./components/DetailDialog.vue";
import AuditDialog from "./components/AuditDialog.vue";
import ExemptShopDialog from "./components/ExemptShopDialog.vue";

export default {
  name: "ActivityUploadList",
  components: {
    Pagination,
    EmptyArea,
    DetailDialog,
    AuditDialog,
    ExemptShopDialog
  },
  data() {
    return {
      searchData: {
        businessNo: "",
        uploaderName: "",
        uploaderAccount: "",
        shopName: "",
        contentType: "",
        name: "",
        uploadTimeRange: [],
        auditStatus: ""
      },
      contentTypeOptions: [
        { value: 1, label: "活动" },
        { value: 2, label: "优惠" },
        { value: 3, label: "新品" }
      ],
      auditStatusOptions: [
        { value: 1, label: "待审核" },
        { value: 2, label: "自动通过" },
        { value: 3, label: "已通过" },
        { value: 4, label: "已驳回" }
      ],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false
      },
      selectedRecordId: null,
      selectedRecord: null,
      detailDialogVisible: false,
      auditDialogVisible: false,
      exemptShopDialogVisible: false
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    hasEditPermission() {
      return this.checkPermission("ActivityUploadManageEdit");
    }
  },
  watch: {
    mallId(newMallId, oldMallId) {
      if (newMallId === oldMallId) return;
      this.table.pageIndex = 1;
      this.table.pageData = [];
      this.table.total = 0;
      this.getPage();
    }
  },
  created() {
    this.getPage();
  },
  methods: {
    search() {
      this.table.pageIndex = 1;
      this.getPage();
    },
    resetSearch() {
      this.searchData = {
        businessNo: "",
        uploaderName: "",
        uploaderAccount: "",
        shopName: "",
        contentType: "",
        name: "",
        uploadTimeRange: [],
        auditStatus: ""
      };
      this.table.pageIndex = 1;
      this.getPage();
    },
    changePage(page) {
      this.table.pageIndex = page.page;
      this.table.pageSize = page.limit;
      this.getPage();
    },
    async getPage() {
      const uploadTimeRange = this.searchData.uploadTimeRange || [];
      const requestData = {
        mallId: this.mallId,
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        businessNo: this.searchData.businessNo,
        uploaderName: this.searchData.uploaderName,
        uploaderAccount: this.searchData.uploaderAccount,
        shopName: this.searchData.shopName,
        contentType: this.searchData.contentType,
        name: this.searchData.name,
        uploadTimeStart: uploadTimeRange[0],
        uploadTimeEnd: uploadTimeRange[1],
        auditStatus: this.searchData.auditStatus
      };

      this.table.listLoading = true;
      try {
        const res = await getActivityUploadPage(requestData);
        if (res.m === 1 && res.d && res.d.bizCode === 1) {
          const pager = res.d.data || {};
          this.table.pageData = pager.data || [];
          this.table.total = pager.totalCount || 0;
        } else {
          this.table.pageData = [];
          this.table.total = 0;
          if (res.m === 1 && res.d && res.d.msg) {
            this.$message.warning(res.d.msg);
          }
        }
      } catch (e) {
        this.table.pageData = [];
        this.table.total = 0;
      } finally {
        this.table.listLoading = false;
      }
    },
    getContentTypeName(contentType) {
      const item = this.contentTypeOptions.find(option => option.value === contentType);
      return item ? item.label : "--";
    },
    getAuditStatusName(auditStatus) {
      const item = this.auditStatusOptions.find(option => option.value === auditStatus);
      return item ? item.label : "--";
    },
    getAuditStatusClass(auditStatus) {
      return {
        1: "status-orange",
        2: "status-green",
        3: "status-green",
        4: "status-red"
      }[auditStatus];
    },
    formatDateTime(dateTime) {
      if (!dateTime) return "--";
      return String(dateTime)
        .replace("T", " ")
        .replace(/\.\d+$/, "");
    },
    openDetail(row) {
      this.selectedRecordId = row.id;
      this.detailDialogVisible = true;
    },
    openAudit(row) {
      this.selectedRecord = row;
      this.auditDialogVisible = true;
    },
    openExemptShop() {
      this.exemptShopDialogVisible = true;
    },
    handleAuditSuccess() {
      this.getPage();
    }
  }
};
</script>

<style lang="scss" scoped>
.activity-upload-search {
  padding: 24px 24px 18px;
  background: #f5f7fa;
}

.search-actions {
  padding-left: 24px;
}

.activity-upload-operation {
  display: flex;
  justify-content: flex-end;
  min-height: 40px;
}

.activity-upload-result {
  min-height: 260px;
}

.business-no {
  color: #409eff;
}

.audit-button {
  color: #e6a23c;
}
</style>

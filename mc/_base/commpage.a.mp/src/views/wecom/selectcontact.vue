<template>
  <div class="iframe-customer">
    <el-form :model="searchForm" label-width="130px" size="large">
      <el-form-item label="选择客户联系人：" prop="filterPattern">
        <el-radio-group v-model="searchForm.filterPattern" @change="handlePatternChange">
          <el-radio :label="1">全部客户联系人</el-radio>
          <el-radio :label="2">指定客户联系人</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item v-if="searchForm.filterPattern === 2" prop="qywxUserIds" label-width="0px">
        <el-select
          class="wd-320"
          v-model.trim="searchForm.qywxUserIds"
          clearable
          multiple
          filterable
          default-first-option
          :reserve-keyword="false"
          placeholder="客户联系人选择"
          @change="handleCorpUserChange"
        >
          <el-option
            v-for="item in optionsCorpUser"
            :key="item.id"
            :label="item.name"
            :value="item.id"
          />
        </el-select>
      </el-form-item>
    </el-form>
    <div class="mg-result-box" v-if="searchForm.filterPattern">
      <el-table v-loading="tableData.loading" :data="tableData.data" stripe style="width: 100%;">
        <el-table-column prop="qywxUserId" label="客户联系人ID" width="150"> </el-table-column>
        <el-table-column prop="name" label="姓名" width="200"></el-table-column>
        <el-table-column prop="customerCount" label="负责客户数" width="180"></el-table-column>
        <el-table-column
          prop="customerGroupCount"
          label="负责客户群数"
          width="180"
        ></el-table-column>
        <el-table-column prop="contactTagName" label="联系人标签" width="180"></el-table-column>
      </el-table>
      <div class="mg-pagination-box">
        <pagination
          v-show="tableData.totalCount > 0"
          :total="tableData.totalCount"
          :page.sync="tableData.pageIndex"
          :limit.sync="tableData.pageSize"
          @pagination="paginationFunc"
        />
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import {
  getCorpUserModuleListApi,
  getCorpUserContactDownListApi,
  saveCustomerFilterConfigApi,
  updateCustomerFilterConfigApi,
  getCustomerFilterConfigApi
} from "@/api/wecom";

export default {
  components: { Pagination },
  data() {
    return {
      id: 0,
      type: 3,
      searchForm: {
        mallId: 0,
        businessCode: "",
        businessName: "",
        filterType: 3,
        filterPattern: 0,
        qywxUserIds: [],
        tagIds: []
      },
      qywxUserIds: [],
      tableData: {
        data: [],
        pageIndex: 1,
        pageSize: 10,
        loading: false,
        totalCount: 0
      },
      optionsCorpUser: [],
      isSaving: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getMessage();
  },
  methods: {
    getMessage() {
      window.addEventListener("message", e => {
        const { type, data } = e.data;
        if (type === `mp-wecom-${this.type}-open-message`) {
          let { businessCode = "", businessName = "", id = 0, qywxUserIds = [] } = data;
          if (!this.searchForm.mallId) {
            this.searchForm.mallId = this.mallId;
          }

          // 默认填入客户联系人筛选
          if (qywxUserIds?.length) {
            this.qywxUserIds = [...qywxUserIds];
            this.searchForm.qywxUserIds = [...qywxUserIds];
          } else {
            this.qywxUserIds = [];
            this.searchForm.qywxUserIds = [];
          }

          if (id && id != 0) {
            this.id = id;
            this.getCustomerFilterConfig();
          } else {
            this.id = 0;
            this.searchForm.businessCode = businessCode;
            this.searchForm.businessName = businessName;

            // 重置筛选
            this.searchForm.filterPattern = 0;
            this.searchForm.tagIds = [];

            // 重置表格数据
            this.tableData = {
              data: [],
              pageIndex: 1,
              pageSize: 10,
              loading: false,
              totalCount: 0
            };
          }
          this.getCorpUserList();
        } else if (type === `mp-wecom-${this.type}-confirm-message`) {
          if (!this.searchForm.filterPattern) {
            this.$message({
              message: "请选择筛选条件",
              type: "error"
            });
            return;
          }
          if (!this.tableData.data.length) {
            this.$message({
              message: "筛选数据不能为空",
              type: "error"
            });
            return;
          }
          this.saveData(this.id);
        }
      });
    },
    async getCorpUserList() {
      const res = await getCorpUserContactDownListApi({
        mallId: this.mallId
      });
      if (res.m === 1 && res.d?.bizCode === 1) {
        const result = res.d?.data ? res.d.data : [];
        this.optionsCorpUser = result.map(item => {
          return {
            id: item.qywxUserId,
            name: item.name
          };
        });
      }
    },
    async getList(isFirst = true) {
      if (isFirst) {
        this.tableData = {
          data: [],
          pageIndex: 1,
          pageSize: 10,
          loading: true,
          totalCount: 0
        };
      }

      const params = {
        mallId: this.mallId,
        qywxUserIds: this.searchForm.qywxUserIds,
        pageIndex: this.tableData.pageIndex,
        pageSize: this.tableData.pageSize
      };

      try {
        const res = await getCorpUserModuleListApi(params);
        if (res.m === 1 && res.d?.bizCode === 1) {
          const result = res.d?.data?.data ? res.d.data.data : [];
          const totalCount = res.d?.data?.totalCount ? res.d.data.totalCount : 0;
          this.tableData.data = result;
          this.tableData.totalCount = totalCount;
        } else {
          this.tableData.data = [];
          this.tableData.totalCount = 0;
        }
      } catch (e) {}

      this.tableData.loading = false;
    },
    async getCustomerFilterConfig() {
      const res = await getCustomerFilterConfigApi({
        id: this.id
      });
      if (res.m === 1 && res.d?.bizCode === 1 && res.d?.data) {
        this.searchForm = res.d.data;
        this.getList();
      }
    },
    async saveData(configId) {
      if (this.isSaving) return;
      this.isSaving = true;
      try {
        let res = null;
        const { mallId, filterPattern, qywxUserIds, tagIds } = this.searchForm;
        if (configId && configId != 0) {
          res = await updateCustomerFilterConfigApi({
            id: configId,
            mallId,
            filterPattern,
            qywxUserIds,
            tagIds
          });
        } else {
          res = await saveCustomerFilterConfigApi({
            ...this.searchForm
          });
        }
        if (res.m === 1 && res.d?.bizCode === 1) {
          if (res.d?.data) {
            const { id } = res.d.data;
            window.parent.postMessage(
              {
                type: `mp-wecom-${this.type}-close-message`,
                data: {
                  id,
                  filterPattern
                }
              },
              "*"
            );
          } else {
            window.parent.postMessage(
              {
                type: `mp-wecom-${this.type}-close-message`,
                data: {
                  id: configId,
                  filterPattern
                }
              },
              "*"
            );
          }
        } else {
          this.$message({
            message: configId && configId != 0 ? "修改失败" : "保存失败",
            type: "error"
          });
        }
      } catch (e) {}
      this.isSaving = false;
    },
    paginationFunc(e) {
      this.tableData.pageIndex = e.page;
      this.tableData.pageSize = e.limit;
      this.getList(false);
    },
    handlePatternChange(val) {
      if (val === 1) {
        if (this.qywxUserIds.length) {
          this.searchForm.qywxUserIds = [...this.qywxUserIds];
        } else {
          this.searchForm.qywxUserIds = [];
        }
        this.searchForm.tagIds = [];
        this.getList();
      } else if (val === 2) {
        if (this.qywxUserIds.length) {
          this.searchForm.qywxUserIds = [...this.qywxUserIds];
        }
        this.getHasDataList();
      }
    },
    handleCorpUserChange() {
      this.getHasDataList();
    },
    getHasDataList() {
      if (!this.searchForm.qywxUserIds.length) {
        this.tableData = {
          data: [],
          pageIndex: 1,
          pageSize: 10,
          loading: false,
          totalCount: 0
        };
      } else {
        this.getList();
      }
    }
  }
};
</script>

<style scoped lang="scss">
.iframe-customer {
  min-height: 500px;
}
</style>

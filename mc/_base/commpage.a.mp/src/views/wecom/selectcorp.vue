<template>
  <div class="iframe-corp">
    <el-form :model="searchForm" label-width="130px" size="large">
      <el-form-item label="选择客户群：" prop="filterPattern">
        <el-radio-group v-model="searchForm.filterPattern" @change="handlePatternChange">
          <el-radio :label="1">全部客户群</el-radio>
          <el-radio :label="2">按标签筛选的客户群</el-radio>
          <el-radio :label="3">自定义添加客户群</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item
        v-if="searchForm.filterPattern === 2 || searchForm.filterPattern === 3"
        label-width="0px"
      >
        <el-cascader
          v-model.trim="tagsValue"
          class="wd-320"
          @change="handleTagChange"
          :options="optionsTags"
          :props="props"
          :show-all-levels="false"
          clearable
          filterable
          placeholder="按客户群标签筛选"
        />
      </el-form-item>
    </el-form>
    <div class="mg-result-box" v-if="searchForm.filterPattern">
      <el-table
        ref="multipleTable"
        v-loading="tableData.loading"
        :data="tableData.data"
        stripe
        style="width: 100%;"
        @select="handleSelectChange"
        :header-cell-class-name="cellClass"
      >
        <el-table-column type="selection" width="55" v-if="searchForm.filterPattern === 3">
        </el-table-column>
        <el-table-column prop="chatId" label="企微群ID" width="150"></el-table-column>
        <el-table-column prop="name" label="企微群名称" width="200"></el-table-column>
        <el-table-column prop="ownerName" label="群主" width="100"></el-table-column>
        <el-table-column label="群人数" min-width="180">
          <template slot-scope="scope">
            <span>{{ scope.row.currCustomerNum }}</span
            >/
            <span>{{ scope.row.maxCustomerNum }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="客户备注" width="180"></el-table-column>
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
  getCorpGroupModuleListApi,
  getCorpTagListApi,
  saveCustomerFilterConfigApi,
  updateCustomerFilterConfigApi,
  getCustomerFilterConfigApi
} from "@/api/wecom";

export default {
  components: { Pagination },
  data() {
    return {
      id: 0,
      type: 2,
      searchForm: {
        mallId: 0,
        businessCode: "",
        businessName: "",
        filterType: 2,
        filterPattern: 0,
        qywxUserIds: [],
        tagIds: []
      },
      tableData: {
        data: [],
        pageIndex: 1,
        pageSize: 10,
        loading: false,
        totalCount: 0
      },
      optionsCorpUser: [],
      optionsTags: [],
      isSaving: false,
      tagsValue: [],
      props: {
        expandTrigger: "hover",
        multiple: true
      },
      corpGroupIds: []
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
          const { businessCode = "", businessName = "", id = 0 } = data;
          if (!this.searchForm.mallId) {
            this.searchForm.mallId = this.mallId;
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
            this.searchForm.qywxUserIds = [];
            this.tagsValue = [];
            this.searchForm.tagIds = [];

            // 清除勾选
            this.corpGroupIds = [];

            // 重置表格数据
            this.tableData = {
              data: [],
              pageIndex: 1,
              pageSize: 10,
              loading: false,
              totalCount: 0
            };

            this.getCorpTagList();
          }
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
          if (this.searchForm.filterPattern === 3 && !this.corpGroupIds.length) {
            this.$message({
              message: "请先勾选数据",
              type: "error"
            });
            return;
          }
          this.saveData(this.id);
        }
      });
    },
    async getCorpTagList() {
      const res = await getCorpTagListApi({
        mallId: this.mallId,
        type: 3,
        corpTagType: [1, 2, 3]
      });
      if (res.m === 1 && res.d?.bizCode === 1) {
        const tagList = res?.d?.data ? res.d.data : [];
        const result = tagList
          .filter(item => item.tagList?.length)
          .map(item => {
            return {
              value: item.id,
              label: item.name,
              children: item.tagList.map(item => {
                return {
                  value: item.id,
                  label: item.name,
                  weiXinId: item.weiXinId
                };
              })
            };
          });

        // 标记群标签
        if (this.searchForm.tagIds.length && result.length) {
          let tagsValue = [];
          this.searchForm.tagIds.forEach(item => {
            result.forEach(item2 => {
              if (item2.children.some(item3 => item3.value === item)) {
                tagsValue.push([item2.value, item]);
              }
            });
          });
          this.tagsValue = tagsValue;
        }

        this.optionsTags = result;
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
        tagList: this.searchForm.tagIds,
        qywxUserIds: this.searchForm.qywxUserIds,
        pageIndex: this.tableData.pageIndex,
        pageSize: this.tableData.pageSize
      };

      try {
        const res = await getCorpGroupModuleListApi(params);
        if (res.m === 1 && res.d?.bizCode === 1) {
          const result = res.d?.data?.data ? res.d.data.data : [];
          const totalCount = res.d?.data?.totalCount ? res.d.data.totalCount : 0;
          result.forEach(item => {
            if (item.followUsers) {
              item.followUsersText = item.followUsers.map(item => item.corpUserName).join("；");
            } else {
              item.followUsersText = "";
            }
            if (!item.currCustomerNum) {
              item.currCustomerNum = 0;
            }
            if (!item.maxCustomerNum) {
              item.maxCustomerNum = 500;
            }
          });
          this.tableData.data = result;
          this.tableData.totalCount = totalCount;

          // 加载完如果有选中值，选中当前行
          if (this.searchForm.filterPattern === 3) {
            this.$nextTick(() => {
              this.setRowSelection(this.corpGroupIds);
            });
          }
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
        const { corpGroupIds, ...result } = res.d.data;
        this.searchForm = result;
        this.corpGroupIds = corpGroupIds || [];
        this.getList();
        this.getCorpTagList();
      }
    },
    async saveData(configId) {
      if (this.isSaving) return;
      this.isSaving = true;
      try {
        let res = null;
        const { mallId, filterPattern, qywxUserIds, tagIds } = this.searchForm;
        const { corpGroupIds } = this;
        if (configId && configId != 0) {
          res = await updateCustomerFilterConfigApi({
            id: configId,
            mallId,
            filterPattern,
            qywxUserIds,
            tagIds,
            corpGroupIds
          });
        } else {
          res = await saveCustomerFilterConfigApi({
            ...this.searchForm,
            corpGroupIds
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
      if (val === 1 || val === 3) {
        this.searchForm.qywxUserIds = [];
        this.tagsValue = [];
        this.searchForm.tagIds = [];
        this.getList();
      } else if (val === 2) {
        this.getHasDataList();
      }
      this.resetSelectStatus(); // 切换模式清除选中数据
    },
    handleTagChange(val) {
      if (!val) return;
      this.tagsValue = val;
      this.searchForm.tagIds = val.map(item => item[1]);
      this.getHasDataList();
      this.resetSelectStatus(); // 切换标签，清除选中数据
    },
    getHasDataList() {
      if (!this.searchForm.tagIds.length) {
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
    },
    handleSelectChange(selection, row) {
      let type = "";
      if (selection.map(item => item.id).includes(row.id)) {
        type = "select";
      } else {
        type = "unselect";
      }

      if (type === "select") {
        this.corpGroupIds = [...new Set([...this.corpGroupIds, row.chatId])];
      } else if (type === "unselect") {
        this.corpGroupIds = this.corpGroupIds.filter(item => item != row.chatId);
      }
    },
    resetSelectStatus() {
      this.corpGroupIds = [];
      this.$refs.multipleTable.clearSelection();
    },
    setRowSelection(corpGroupIds = []) {
      this.$refs.multipleTable.clearSelection();
      if (!corpGroupIds.length) return;
      this.tableData.data.forEach(row => {
        if (corpGroupIds.includes(row.chatId)) {
          this.$refs.multipleTable.toggleRowSelection(row, true);
        }
      });
    },
    cellClass(row) {
      if (row.columnIndex === 0 && row.rowIndex === 0) {
        return "disableheadselection";
      }
    }
  }
};
</script>

<style scoped lang="scss">
.iframe-corp {
  min-height: 500px;
}

::v-deep .disableheadselection > .cell .el-checkbox__inner {
  display: none;
}
</style>

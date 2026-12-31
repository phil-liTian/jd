<template>
  <div class="iframe-customer">
    <el-form :model="searchForm" label-width="130px" size="large">
      <el-form-item label="选择客户：" prop="filterPattern">
        <el-radio-group v-model="searchForm.filterPattern" @change="handlePatternChange">
          <el-radio :label="1">全部客户</el-radio>
          <el-radio :label="2">按标签筛选的客户</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-row :gutter="24" v-if="searchForm.filterPattern === 2">
        <el-col :span="8">
          <el-form-item prop="qywxUserIds" label-width="0px">
            <el-select
              class="wd-320"
              style="max-width:100%;"
              v-model.trim="searchForm.qywxUserIds"
              clearable
              filterable
              multiple
              :disabled="disabledSelect"
              placeholder="按客户联系人筛选"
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
        </el-col>
        <el-col :span="8">
          <el-form-item label-width="0px">
            <el-cascader
              v-model.trim="tagsValue"
              class="wd-320"
              style="max-width:100%;"
              @change="handleTagChange"
              :options="optionsTags"
              :props="props"
              :show-all-levels="false"
              clearable
              filterable
              placeholder="按客户标签筛选"
            />
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>
    <div class="mg-result-box" v-if="searchForm.filterPattern">
      <el-table v-loading="tableData.loading" :data="tableData.data" stripe style="width: 100%;">
        <el-table-column prop="externalUserId" label="企微用户ID" width="150"> </el-table-column>
        <el-table-column prop="wxName" label="用户昵称" width="200"></el-table-column>
        <el-table-column label="性别" width="100">
          <template slot-scope="scope">
            <span v-if="scope.row.gender === 1">男</span>
            <span v-if="scope.row.gender === 2">女</span>
          </template>
        </el-table-column>
        <el-table-column
          prop="followUsersText"
          label="客户联系人"
          min-width="180"
        ></el-table-column>
        <el-table-column prop="createTime" label="添加时间" width="180"></el-table-column>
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
  getCorpCustomerModuleListApi,
  getCorpUserContactDownListApi,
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
      type: 1,
      searchForm: {
        mallId: 0,
        businessCode: "",
        businessName: "",
        filterType: 1,
        filterPattern: 0,
        qywxUserIds: [],
        tagIds: []
      },
      qywxUserIds: [],
      disabledSelect: false,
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
      }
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
            this.disabledSelect = true;
          } else {
            this.qywxUserIds = [];
            this.searchForm.qywxUserIds = [];
            this.disabledSelect = false;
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
            this.tagsValue = [];
            this.searchForm.tagIds = [];

            // 重置表格数据
            this.tableData = {
              data: [],
              pageIndex: 1,
              pageSize: 10,
              loading: false,
              totalCount: 0
            }

            this.getCorpTagList();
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
    async getCorpTagList() {
      const res = await getCorpTagListApi({
        mallId: this.mallId,
        type: 1,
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

        // 标记客户标签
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
        const res = await getCorpCustomerModuleListApi(params);
        if (res.m === 1 && res.d?.bizCode === 1) {
          const result = res.d?.data?.data ? res.d.data.data : [];
          const totalCount = res.d?.data?.totalCount ? res.d.data.totalCount : 0;
          result.forEach(item => {
            if (item.followUsers) {
              item.followUsersText = item.followUsers.map(item => item.corpUserName).join("；");
            } else {
              item.followUsersText = "";
            }
          });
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
        this.getCorpTagList();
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
        this.tagsValue = [];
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
    handleTagChange(val) {
      if (!val) return;
      this.tagsValue = val;
      this.searchForm.tagIds = val.map(item => item[1]);
      this.getHasDataList();
    },
    getHasDataList() {
      if (!this.searchForm.tagIds.length && !this.searchForm.qywxUserIds.length) {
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

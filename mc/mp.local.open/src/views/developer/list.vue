<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form
            ref="form"
            label-width="130px"
            size="large"
            class="search-form"
            :rules="rules"
            :model="searchData"
          >
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="第三方名称" prop="name">
                  <el-input
                    v-model="searchData.name"
                    style="width: 100%"
                    clearable
                    placeholder=""
                    filterable
                  >
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="创建时间" prop="createTime">
                  <el-date-picker
                    v-model="searchData.createTime"
                    type="daterange"
                    range-separator="至"
                    style="width: 100%"
                    value-format="yyyy-MM-dd"
                    align="right"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态" prop="state">
                  <el-select
                    v-model="searchData.state"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="启用"></el-option>
                    <el-option :value="0" label="禁用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                size="small"
                icon="el-icon-search"
                round
                @click="searchHandle"
                v-if="checkPermission('QueryDeveloper')"
              >
                查询
              </el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            type="primary"
            @click="add()"
            v-if="checkPermission('AddDeveloper')"
          >
            新增
          </el-button>
        </div>
        <div class="mg-result-box">
          <transition name="fade">
            <el-table
              ref="multipleTable"
              v-if="table.pageData.length"
              :data="table.pageData"
              stripe
            >
              <el-table-column label="编号" prop="id" width="100" />
              <el-table-column label="第三方名称" prop="name" />
              <el-table-column label="第三方邮箱" prop="email" width="180" />
              <el-table-column label="对接人" prop="realName" />
              <el-table-column label="对接人手机" prop="phoneNumber" width="150" />
              <el-table-column label="创建人(负责人)" prop="creator" width="150" />
              <el-table-column label="创建时间" prop="createTime" width="150" />
              <el-table-column label="状态" prop="state" width="100">
                <template slot-scope="scope">
                  {{ scope.row.state == 1 ? "启用" : "禁用" }}
                </template>
              </el-table-column>
              <el-table-column label="操作" fixed="right" width="240"
                ><template slot-scope="scope">
                  <el-button
                    type="text"
                    size="small"
                    @click="edit(scope.row)"
                    v-if="checkPermission('EditDeveloper')"
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="appTypeManage(scope.row)"
                    v-if="checkPermission('QueryAppType')"
                    >应用类型管理</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="appManage(scope.row)"
                    v-if="checkPermission('QueryApp')"
                    >应用管理</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="updateStatus(scope.row, 1)"
                    v-if="scope.row.state == 0 && checkPermission('EnableDeveloper')"
                    >启用</el-button
                  ><el-button
                    type="text"
                    size="small"
                    @click="updateStatus(scope.row, 0)"
                    v-if="scope.row.state == 1 && checkPermission('DisableDeveloper')"
                    >禁用</el-button
                  >
                </template></el-table-column
              >
            </el-table>
          </transition>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :autoScroll="false"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { getDeveloperList, updateDeveloperState } from "@/api/developer";
import EmptyArea from "@/components/MP/empty";
export default {
  name: "developerList",
  components: {
    Pagination,
    EmptyArea
  },
  data() {
    return {
      form: {},
      rules: {},
      searchData: {},
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      }
    };
  },
  mounted() {
    this.searchHandle();
  },
  methods: {
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getList();
    },
    // 调用后台列表查询接口
    async getList() {
      let submitdata = {};
      submitdata = { ...this.searchData, ...this.table };

      if (submitdata.createTime != null) {
        submitdata.createTimeStart = submitdata.createTime[0] + " 00:00:00";
        submitdata.createTimeEnd = submitdata.createTime[1] + " 23:59:59";
      }

      let res = await getDeveloperList(submitdata);
      let result = res.d || {};
      let { bizCode, data, msg, totalCount } = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data;
      this.table.total = totalCount;
    },
    // 分页函数
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    add() {
      this.$router.push({
        name: "developerEdit"
      });
    },
    edit(row) {
      this.$router.push({
        name: "developerEdit",
        query: { id: row.id }
      });
    },
    appTypeManage(row) {
      this.$router.push({
        name: "appTypeList",
        query: { devId: row.id }
      });
    },
    appManage(row) {
      this.$router.push({
        name: "appList",
        query: { devId: row.id }
      });
    },
    async updateStatus(row, state) {
      let req = { id: row.id, state: state };
      let info =
        state == 0
          ? "开发者账号一旦禁用，其下的应用皆不可使用，你确定要禁用吗？"
          : "开发者账号一旦启用，其下的应用皆可使用，你确定要启用吗？";

      this.$confirm(info, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateDeveloperState(req).then(res => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              this.getList();
              this.$message.success("保存成功");
            } else {
              this.$message.error(msg);
            }
          });
        })
        .catch(() => {});
    }
  }
};
</script>
<style scoped lang="scss">
.demo-drawer__content {
  height: 800px;
  overflow-y: scroll;
}
.demo-drawer__footer {
  text-align: right;
}
.mg-search-num {
  color: #909399;
}
.demo-title {
  font-size: 18px;
  color: #444;
}
::v-deep.birthMonthDay-Select {
  .el-icon-d-arrow-left,
  .el-icon-d-arrow-right {
    display: none;
  }
}
.wd-158 {
  width: 158px;
}
</style>

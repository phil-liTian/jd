<template>
  <div class="app-container">
    <div class="mg-box">
      <pageHead :name="this.$route.meta.title"></pageHead>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large" class="search-form">
            <el-row>
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input
                    v-model="searchData.keyword"
                    placeholder="请输入项目组ID、项目组名称搜索"
                    maxlength="20"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="包含项目">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.projectId"
                    clearable
                    filterable
                    placeholder="请选择"
                  >
                    <el-option
                      v-for="item in allProjects"
                      :key="item.id"
                      :value="item.id"
                      :label="'[' + item.id + ']' + item.name"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                size="small"
                @click="searchHandle"
                icon="el-icon-search"
                round
                >搜索</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button
            type="primary"
            plain
            @click="addPool"
            >创建项目组</el-button
          >
        </div>

        <div class="mg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <el-table v-if="tableData.length" :data="tableData" ref="multipleTable" stripe class="project-pool-table">
            <el-table-column prop="id" label="项目组ID" fixed width="120"></el-table-column>
            <el-table-column prop="name" label="项目组名称" fixed width="160"></el-table-column>
            <el-table-column prop="code" label="项目组编码" width="160"></el-table-column>
            <el-table-column label="所属集团" min-width="160">
              <template slot-scope="scope">
                <span>{{ scope.row.groupName }}</span>
              </template>
            </el-table-column>
            <el-table-column label="关联项目" min-width="220">
              <template slot-scope="scope">
                <p>{{ showProjectName(scope.row.relatedProjectNameList) }}</p>
              </template>
            </el-table-column>
            <el-table-column label="使用情况" width="120" align="center">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="viewUsage(scope.row)"
                  >查看</el-button
                >
              </template>
            </el-table-column>
            <el-table-column label="操作" width="160" fixed="right">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="editPool(scope.row.id)"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="deletePool(scope.row)"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <EmptyArea v-show="!loading && !tableData.length" />
      </div>

      <div class="mg-pagination-box" v-if="total">
        <Pagination
          v-show="total > 0"
          :total="total"
          :autoScroll="false"
          :page.sync="page.pageIndex"
          :limit.sync="page.pageSize"
          @pagination="paginationFunc"
        />
      </div>
    </div>

    <UsageModal :visible.sync="showUsageModal" :data="usageModalData" />
  </div>
</template>

<script>
import { getMallBriList } from "@/api/mall/mallapi";
import { deleteProjectBusinessPool, getProjectBusinessPoolPage, getProjectBusinessPoolUsageDescriptions } from "@/api/projectbusinesspool";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination";
import pageHead from "@/components/pagehead";
import UsageModal from "./components/UsageModal";

export default {
  name: "projectBusinessPoolList",
  components: {
    EmptyArea,
    LoadingArea,
    Pagination,
    pageHead,
    UsageModal,
  },
  data() {
    return {
      searchData: {
        keyword: "",
        projectId: "",
      },
      page: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10,
      },
      allProjects: [],
      total: 0,
      loading: true,
      tableData: [],
      showUsageModal: false,
      usageModalData: [],
    };
  },
  activated() {
    this.getMallBriList();
    this.getList();
  },
  mounted() {
    this.getMallBriList();
    this.getList();
  },
  methods: {
    getMallBriList() {
      getMallBriList({}).then((res) => {
        let { data } = res.d || {};
        this.allProjects = data || [];
      });
    },
    searchHandle() {
      this.total = 0;
      this.loading = true;
      this.tableData = [];
      this.page.prePageIndex = 1;
      this.page.pageIndex = 1;
      this.getList();
    },
    getList() {
      let submitdata = { ...this.searchData, ...this.page };
      getProjectBusinessPoolPage(submitdata).then((res) => {
        let { bizCode, data, msg } = res.d || {},
          { data: list, totalCount } = data || {};
        this.loading = false;
        this.total = totalCount || 0;
        this.tableData = list || [];
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning",
          });
        }
      });
    },
    paginationFunc(e) {
      this.page.pageIndex = e.page;
      this.page.pageSize = e.limit;
      this.loading = true;
      this.getList();
    },
    addPool() {
      this.$router.push({
        name: "ProjectBusinessPoolAdd",
      });
    },
    editPool(id) {
      this.$router.push({
        name: "ProjectBusinessPoolEdit",
        query: { id },
      });
    },
    async viewUsage(row) {
      try {
        let res = await getProjectBusinessPoolUsageDescriptions({ id: row.id });
        let { bizCode, data, msg } = res.d || {};
        if (bizCode == 1) {
          this.usageModalData = data || [];
          this.showUsageModal = true;
        } else {
          this.$message({
            message: msg,
            type: "warning",
          });
        }
      } catch (error) {
        this.$message({
          message: "获取使用情况失败",
          type: "error",
        });
      }
    },
    showProjectName(nameList) {
      if (nameList && nameList.length) {
        return nameList.join(",");
      }
      return "";
    },
    deletePool(row) {
      this.$confirm(
        `确定要删除项目组「${row.name}」吗？`,
        "提示",
        {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning",
        }
      )
        .then(() => {
          deleteProjectBusinessPool({ id: row.id }).then((res) => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              this.$message.success("删除成功");
              this.getList();
            } else {
              this.$message({
                message: msg || "删除失败",
                type: "warning",
              });
            }
          });
        })
        .catch(() => {});
    },
  },
};
</script>

<style>
/* 固定列表头背景与主表头一致 */
.project-pool-table .el-table__fixed-header-wrapper th,
.project-pool-table .el-table__fixed-right .el-table__fixed-header-wrapper th {
  background-color: #f5f7fa !important;
}
/* 固定列阴影和分割线去掉 */
.project-pool-table .el-table__fixed::before,
.project-pool-table .el-table__fixed-right::before {
  display: none !important;
}
.project-pool-table .el-table__fixed,
.project-pool-table .el-table__fixed-right {
  box-shadow: none !important;
}
/* 固定列斑马纹与主表格一致 */
.project-pool-table .el-table__fixed .el-table__body tr.el-table__row--striped td,
.project-pool-table .el-table__fixed-right .el-table__body tr.el-table__row--striped td {
  background-color: #fafafa !important;
}
/* 固定列 hover 与主表格一致 */
.project-pool-table .el-table__fixed .el-table__body tr:hover > td,
.project-pool-table .el-table__fixed-right .el-table__body tr:hover > td {
  background-color: #f5f7fa !important;
}
</style>

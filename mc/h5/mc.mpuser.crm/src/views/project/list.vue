<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form ref="form" label-width="170px" size="large" class="search-form">
            <el-row>
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input
                    v-model="searchData.keyword"
                    placeholder="请输入ID、名称、英文名称搜索"
                    maxlength="50"
                    clearable
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目类型">
                  <el-select
                    v-model="searchData.projectType"
                    style="width: 100%"
                    clearable
                    filterable
                    placeholder="请选择项目类型"
                  >
                    <el-option :value="1" label="购物中心" />
                    <el-option :value="2" label="写字楼" />
                    <el-option :value="3" label="住宅" />
                    <el-option :value="4" label="酒店" />
                    <el-option :value="5" label="其他" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="正式or测试">
                  <el-select
                    v-model="searchData.isTest"
                    style="width: 100%"
                    clearable
                    placeholder="请选择环境"
                  >
                    <el-option :value="0" label="正式" />
                    <el-option :value="1" label="测试" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.bizStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option :value="1" label="正常" />
                    <el-option :value="2" label="冻结" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                v-if="checkPermission('ProjectList')"
                icon="el-icon-search"
                size="small"
                round
                @click="searchHandle"
                >搜索</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div v-if="checkPermission('ProjectEdit')" class="pg-operation-box">
          <el-button v-if="false" type="primary" plain @click="createProject">创建项目</el-button>
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="pjName" label="项目名称" fixed width="160" />
              <el-table-column prop="id" label="项目ID" fixed width="120" />
              <el-table-column prop="groupName" label="所属集团" width="160" />
              <el-table-column prop="groupId" label="集团ID" width="160" />
              <el-table-column prop="city" label="城市" min-width="220">
                <template slot-scope="scope">
                  {{ scope.row.province }} {{ scope.row.city }}
                  {{ scope.row.districts }}
                </template>
              </el-table-column>
              <el-table-column label="项目类型" width="160">
                <template slot-scope="scope">
                  <p>{{ projectType[scope.row.projectType] }}</p>
                </template>
              </el-table-column>
              <el-table-column label="正式/测试" width="160">
                <template slot-scope="scope">
                  <p>{{ testType[scope.row.isTest] }}</p>
                </template>
              </el-table-column>
              <el-table-column prop="bizStatus" label="项目状态" width="160">
                <template slot-scope="scope">
                  <span :class="statusClass[scope.row.bizStatus]">
                    {{ bizStatus[scope.row.bizStatus] }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column label="操作" fixed="right" width="120">
                <template slot-scope="scope">
                  <el-button
                    type="text"
                    size="small"
                    @click="showProject(scope.row.groupId, scope.row.id)"
                    >管理</el-button
                  >
                  <el-button
                    v-if="false"
                    type="text"
                    size="small"
                    @click="editProject(scope.row.id)"
                    >项目设置</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!loading && !tableData.length" />
        </div>
        <div v-if="total" class="pg-pagination-box">
          <el-pagination
            :current-page.sync="page.pageIndex"
            :page-size="page.pageSize"
            layout="total, prev, pager, next"
            :total="total"
            @current-change="handleCurrentChange"
          />
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { getProjects } from "@/api/project/index";
import { bizStatus, testType, projectType } from "@/utils/enum";
import EmptyArea from "@/components/user/empty";
import LoadingArea from "@/components/user/loading";
export default {
  name: "ProjectList",
  components: {
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      searchData: {
        keyword: "",
        isTest: "",
        bizStatus: "",
        projectType: ""
      },
      statusClass: {
        1: "status-green",
        2: "status-red"
      },
      page: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10
      },
      bizStatus,
      testType,
      projectType,
      loading: true,
      total: 0,
      tableData: []
    };
  },
  // /* 从List组件离开时,修改keepAlive值为false，保证进入该页面时页面刷新
  //  */
  beforeRouteLeave(to, from, next) {
    if (to.name == "detailProject") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }

    next();
  },
  activated() {
    this.getProjects();
  },
  mounted() {
    this.getProjects();
  },
  methods: {
    searchHandle() {
      this.total = 0;
      this.loading = true;
      this.tableData = [];
      this.page.prePageIndex = 1;
      this.page.pageIndex = 1;
      this.getProjects();
    },
    async getProjects() {
      const submitdata = { ...this.searchData, ...this.page };
      let res = await getProjects(submitdata),
        { bizCode, data, msg } = res || {},
        { list = [], totalCount = 0 } = data || {};

      this.total = totalCount;
      this.tableData = list;
      this.loading = false;

      if (bizCode != 1) {
        this.$message({
          message: msg,
          type: "warning",
          onClose: () => {}
        });
      }
    },
    handleCurrentChange(currentpage) {
      this.page.pageIndex = currentpage;
      this.page.prePageIndex = currentpage;
      this.getProjects();
    },
    createProject() {
      this.$router.push({
        name: "addProject"
      });
    },
    showProject(groupId, projectId) {
      this.$router.push({
        path: "/middle",
        query: { orgId: groupId, projectId, appId: 5 }
      });
    },
    editProject(projectId) {
      const keytime = this.$route.query.keytime;
      this.$router.push({
        name: "detailProject",
        query: { projectId, keytime }
      });
    }
  }
};
</script>

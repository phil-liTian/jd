<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form ref="form" label-width="170px" class="search-form" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.exportStatus"
                    style="width: 100%"
                    clearable
                    filterable
                    placeholder="请选择"
                  >
                    <el-option :value="0" label="待生成" />
                    <el-option :value="1" label="生成中" />
                    <el-option :value="2" label="已生成" />
                    <el-option :value="3" label="生成失败" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务时间">
                  <el-date-picker
                    v-model="createTime"
                    type="datetimerange"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    :default-time="['00:00:00', '23:59:59']"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    @change="timePickHandle"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务名称">
                  <el-input
                    v-model="searchData.taskName"
                    maxlength="20"
                    placeholder="请输入任务名称"
                    clearable
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item v-if="!isProjectPage" label="项目">
                  <!-- <el-select
                    v-model="searchData.groupId"
                    style="width: 49%"
                    clearable
                    filterable
                    :disabled="true"
                    placeholder="集团名称"
                    @change="groupChange"
                  >
                    <el-option
                      v-for="item in allGroups"
                      :key="item.id"
                      :value="item.id"
                      :label="item.name"
                    />
                  </el-select> -->
                  <el-select
                    v-model="searchData.projectId"
                    style="width: 100%"
                    clearable
                    filterable
                    placeholder="项目名称"
                  >
                    <el-option
                      v-for="item in allProjects"
                      :key="item.id"
                      :value="item.id"
                      :label="item.name"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col>
                <el-form-item>
                  <el-button
                    v-if="checkPermission('DownloadList')"
                    icon="el-icon-search"
                    round
                    size="small"
                    @click="searchHandle"
                    >搜索</el-button
                  >
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>

        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="id" label="任务ID" width="120" fixed />
              <el-table-column prop="exportDataSource" label="导出数据来源" fixed />
              <el-table-column prop="taskName" label="任务名称" fixed />
              <el-table-column prop="downloadDesc" label="下载内容描述" fixed />
              <el-table-column label="状态" fixed>
                <template slot-scope="scope">
                  <p>{{ exportStatus[scope.row.exportStatus] }}</p>
                </template>
              </el-table-column>
              <el-table-column prop="errorReason" label="失败原因" fixed show-overflow-tooltip />
              <el-table-column prop="taskCreateTime" label="任务创建时间" fixed />
              <el-table-column prop="taskFinishTime" label="生成完成时间" fixed />
              <el-table-column label="操作" width="120" fixed="right">
                <template slot-scope="scope">
                  <el-button type="text" size="small" @click="showDetail(scope.row.id)"
                    >查看详情</el-button
                  >
                  <el-button
                    v-if="scope.row.exportStatus == 2"
                    type="text"
                    size="small"
                    @click="download(scope.row.id)"
                    >下载</el-button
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
import { mapGetters } from "vuex";
import {
  getExportTaskList,
  getAllGroups,
  getAllProjects,
  downloadExport
} from "@/api/export/index";
import EmptyArea from "@/components/user/empty";
import LoadingArea from "@/components/user/loading";
import { exportStatus } from "@/utils/enum";

export default {
  components: {
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      createTime: [],
      searchData: {
        taskName: "",
        isEmpty: 0,
        exportStatus: "",
        projectId: "",
        groupId: "",
        taskTimeStart: null,
        taskTimeEnd: null
      },
      page: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10
      },
      exportStatus,
      allProjects: [],
      allGroups: [],
      total: 0,
      loading: true,
      tableData: []
    };
  },
  mounted() {
    this.searchData.groupId = this.groupId;
    this.searchData.projectId = this.projectId;
    this.getAllProjects();
    // this.getAllGroups();
    this.getTaskList();
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
    isProjectPage: function () {
      return this.$route.query.appId && this.$route.query.appId == 5;
    }
  },
  methods: {
    timePickHandle(res) {
      this.searchData.taskTimeStart = (res && res[0]) || "";
      this.searchData.taskTimeEnd = (res && res[1]) || "";
    },
    // 获取所有项目
    getAllProjects() {
      getAllProjects({ groupId: this.searchData.groupId }).then(res => {
        const { data } = res || {};
        this.allProjects = data;
      });
    },
    getAllGroups() {
      const { groupId, projectId } = this;
      getAllGroups({}).then(res => {
        const { data } = res || {};
        this.allGroups = data;
        if (groupId) {
          this.searchData.groupId = groupId;
          this.getAllProjects();
          if (projectId) {
            this.searchData.projectId = projectId;
          }
        }
        this.getTaskList();
      });
    },
    groupChange() {
      if (this.searchData.groupId == 0 || this.searchData.groupId == "") {
        this.searchData.projectId = "";
        this.allProjects = {};
      } else {
        this.getAllProjects();
      }
    },
    searchHandle() {
      this.total = 0;
      this.loading = true;
      this.tableData = [];
      this.page.prePageIndex = 1;
      this.page.pageIndex = 1;
      this.getTaskList();
    },
    getTaskList() {
      const submitdata = { ...this.searchData, ...this.page };
      getExportTaskList(submitdata).then(res => {
        let { bizCode, data, msg } = res || {},
          { list, totalCount } = data || {};

        this.total = totalCount;
        this.tableData = list;
        this.loading = false;

        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
      });
      console.log(this.$route);
    },
    handleCurrentChange(currentpage) {
      this.page.prePageIndex = currentpage;
      this.page.pageIndex = currentpage;
      this.getTaskList();
    },
    showDetail(taskId) {
      const { groupId, projectId } = this;
      const appId = this.$route.query.appId;
      const query = { taskId, appId };
      if (groupId) {
        query.orgId = groupId;
      }
      if (projectId) {
        query.projectId = projectId;
      }

      const path = this.$route.path;
      if (path == "/export/list") {
        this.$router.push({
          name: "exportDetail",
          query
        });
      } else {
        this.$router.push({
          name: "exportProjectDetail",
          query
        });
      }
    },
    download(taskId) {
      downloadExport(taskId);
    }
  }
};
</script>

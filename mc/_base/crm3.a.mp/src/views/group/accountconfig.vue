<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form ref="form" label-width="170px" :rules="rules" size="large" class="search-form">
            <el-row>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.bizStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="正常" />
                    <el-option :value="2" label="冻结" />
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="所属集团" prop="groupId">
                  <el-select v-model="searchData.groupId" style="width: 100%" clearable filterable>
                    <el-option
                      v-for="item in groupList"
                      :key="item.id"
                      :value="item.id"
                      value-key="id"
                      :label="item.name"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目">
                  <el-select
                    v-model="searchData.projectId"
                    style="width: 100%"
                    clearable
                    filterable
                    placeholder="请选择"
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
              <el-col :span="8">
                <el-form-item label="平台类型">
                  <el-select
                    v-model="searchData.platformType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option
                      v-for="item in platformTypeFilter"
                      :key="item[0]"
                      :value="item[0]"
                      :label="item[1]"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button
                v-if="checkPermission('OpenConfigList')"
                size="small"
                icon="el-icon-search"
                round
                @click="searchHandle"
              >搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div v-if="checkPermission('OpenConfigEdit')" class="pg-operation-box">
          <el-button type="primary" plain @click="createConfig">新增</el-button>
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="id" label="编号" width="80" />
              <el-table-column label="适用层级" width="80">
                <template slot-scope="scope">
                  {{
                  levelType[scope.row.level]
                  }}
                </template>
              </el-table-column>
              <el-table-column prop="groupName" label="所属集团" min-width="160" />
              <el-table-column prop="groupId" label="集团ID" width="80" />
              <el-table-column label="项目名称" prop="projectName" min-width="160" />
              <el-table-column prop="projectId" label="项目ID" width="80" />
              <el-table-column label="平台类型" width="120">
                <template slot-scope="scope">{{ platformType[scope.row.platformType] }}</template>
              </el-table-column>
              <el-table-column label="状态" width="80">
                <template slot-scope="scope">
                  <span :class="statusClass[scope.row.bizStatus]">
                    {{
                    bizStatus[scope.row.bizStatus]
                    }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column label="最后修改时间" prop="updateTime" width="160" />
              <el-table-column label="创建时间" prop="createTime" width="160" />
              <el-table-column label="操作" width="180" fixed="right">
                <template slot-scope="scope">
                  <el-button type="text" size="small" @click="editConfig(scope.row.id)">管理</el-button>
                  <el-button
                    v-if="scope.row.bizStatus==1"
                    type="text"
                    size="small"
                    @click="frozenHandle(scope.row.id)"
                  >冻结</el-button>
                  <el-button
                    v-if="scope.row.bizStatus==2"
                    type="text"
                    size="small"
                    @click="unfreezeHandle(scope.row.id)"
                  >解冻</el-button>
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
import {
  getOpenConfig,
  getAllProjects,
  frozenOpenConfig,
  unfreezeOpenConfig,
} from "@/api/group/index";
import { getGroupList } from "@/api/project/index";
import {
  platformType,
  bizStatus,
  levelType,
  projectHandle,
} from "@/utils/enum";
import EmptyArea from "@/components/user/empty";
import LoadingArea from "@/components/user/loading";
export default {
  name: "accountConfig",
  components: {
    EmptyArea,
    LoadingArea,
  },
  beforeRouteLeave(to, from, next) {
    if (to.name == "updateConfig") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }
    next();
  },
  data() {
    return {
      searchData: {
        bizStatus: "",
        platformType: "",
        groupId: "",
        projectId: "",
      },
      page: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10,
      },
      total: 0,
      loading: true,
      tableData: [],
      groupList: [],
      allProjects: [],
      rules: {},
      statusClass: {
        1: "status-green",
        2: "status-red",
      },
      platformType,
      levelType,
      platformTypeFilter: Object.entries(platformType),
      bizStatus,
    };
  },
  mounted() {
    this.getAllProjects();
    this.getGroupList();
    this.getOpenConfig();
  },
  methods: {
    // 冻结配置
    frozenHandle(id) {
      this.$confirm("确认要冻结此配置？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          frozenOpenConfig({ id })
            .then((res) => {
              if (res && res.bizCode === 1) {
                this.$message({
                  message: "冻结成功",
                  type: "success",
                });
                this.getOpenConfig();
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch((err) => {
              this.$message.error(err.e);
            });
        })
        .catch(() => {});
    },
    // 解冻配置
    unfreezeHandle(id) {
      this.$confirm("确认要解冻此配置？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          unfreezeOpenConfig({ id })
            .then((res) => {
              if (res && res.bizCode === 1) {
                this.$message({
                  message: "解冻成功",
                  type: "success",
                });
                this.getOpenConfig();
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch((err) => {
              this.$message.error(err.e);
            });
        })
        .catch(() => {});
    },
    // 获取集团列表
    getGroupList() {
      getGroupList({}).then((result) => {
        this.groupList = result.data || [];
      });
    },
    // 获取所有项目
    getAllProjects() {
      getAllProjects({}).then((res) => {
        const { data } = res || {};
        this.allProjects = data;
      });
    },
    searchHandle() {
      this.total = 0;
      this.loading = true;
      this.tableData = [];
      this.page.prePageIndex = 1;
      this.page.pageIndex = 1;
      this.getOpenConfig();
    },
    getOpenConfig() {
      const submitdata = { ...this.searchData, ...this.page };
      getOpenConfig(submitdata).then((res) => {
        const { bizCode, data, msg } = res || {};
        const { list, totalCount } = data || {};
        this.loading = false;
        this.total = totalCount;
        this.tableData = list;
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning",
          });
        }
      });
    },
    handleCurrentChange(currentpage) {
      this.page.prePageIndex = currentpage;
      this.page.pageIndex = currentpage;
      this.getOpenConfig();
    },
    // 创建配置
    createConfig() {
      this.$router.push({
        name: "addConfig",
      });
    },
    // 管理查看配置
    editConfig(id) {
      this.$router.push({
        name: "updateConfig",
        query: { id },
      });
    },
    projectHandle,
  },
};
</script>

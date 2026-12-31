<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form ref="form" label-width="170px" :rules="rules" class="search-form" size="large">
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.bizStatus"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="正常"></el-option>
                    <el-option :value="2" label="冻结"></el-option>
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
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.projectId"
                    clearable
                    filterable
                    placeholder="请选择"
                  >
                    <el-option
                      :value="item.id"
                      :label="item.name"
                      v-for="item in allProjects"
                      :key="item.id"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button
                v-if="checkPermission('SmsSenderConfigList')"
                size="small"
                @click="searchHandle"
                icon="el-icon-search"
                round
              >搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="pg-operation-box" v-if="checkPermission('SmsSenderConfigEdit')">
          <el-button type="primary" plain @click="createConfig">新增</el-button>
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" :data="tableData" ref="multipleTable" stripe>
              <el-table-column prop="id" label="编号" width="80"></el-table-column>
              <el-table-column label="适用层级" width="120">
                <template slot-scope="scope">
                  {{
                  levelType[scope.row.level]
                  }}
                </template>
              </el-table-column>
              <el-table-column prop="groupName" label="所属集团" min-width="160"></el-table-column>
              <el-table-column prop="groupId" label="集团ID" width="80"></el-table-column>
              <el-table-column label="项目名称" prop="projectName" min-width="160"></el-table-column>
              <el-table-column prop="projectId" label="项目ID" width="80"></el-table-column>
              <el-table-column label="状态" width="120">
                <template slot-scope="scope">
                  <span :class="statusClass[scope.row.bizStatus]">
                    {{
                    bizStatus[scope.row.bizStatus]
                    }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column label="最后修改时间" prop="updateTime" width="160"></el-table-column>
              <el-table-column label="创建时间" prop="createTime" width="160"></el-table-column>
              <el-table-column label="操作" fixed="right" width="160">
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
        <div class="pg-pagination-box" v-if="total">
          <el-pagination
            @current-change="handleCurrentChange"
            :current-page.sync="page.pageIndex"
            :page-size="page.pageSize"
            layout="total, prev, pager, next"
            :total="total"
          ></el-pagination>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import {
  getSmsChannel,
  getAllProjects,
  frozenSmsChannel,
  unfreezeSmsChannel,
} from "@/api/group/index";
import { getGroupList } from "@/api/project/index";
import { platformType, bizStatus, levelType } from "@/utils/enum";
import EmptyArea from "@/components/user/empty";
import LoadingArea from "@/components/user/loading";
export default {
  name: "smsChannel",
  components: {
    EmptyArea,
    LoadingArea,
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
  beforeRouteLeave(to, from, next) {
    if (to.name == "updateSms") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }
    next();
  },
  mounted() {
    this.getAllProjects();
    this.getGroupList();
    this.getSmsChannel();
  },
  computed: {},
  methods: {
    // 冻结配置
    frozenHandle(id) {
      this.$confirm("确认要冻结此配置？", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          frozenSmsChannel({ id })
            .then((res) => {
              if (res && res.bizCode === 1) {
                this.$message({
                  message: "冻结成功",
                  type: "success",
                });
                this.getSmsChannel();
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
          unfreezeSmsChannel({ id })
            .then((res) => {
              if (res && res.bizCode === 1) {
                this.$message({
                  message: "解冻成功",
                  type: "success",
                });
                this.getSmsChannel();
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
    //获取集团列表
    getGroupList() {
      getGroupList({}).then((result) => {
        this.groupList = result.data || [];
      });
    },
    //获取所有项目
    getAllProjects() {
      getAllProjects({}).then((res) => {
        let { data } = res || {};
        this.allProjects = data;
      });
    },
    searchHandle() {
      this.total = 0;
      this.loading = true;
      this.tableData = [];
      this.page.prePageIndex = 1;
      this.page.pageIndex = 1;
      this.getSmsChannel();
    },
    getSmsChannel() {
      let submitdata = { ...this.searchData, ...this.page };
      getSmsChannel(submitdata).then((res) => {
        let { bizCode, data, msg } = res || {},
          { list, totalCount } = data || {};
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
      this.getSmsChannel();
    },
    //创建业务池
    createConfig() {
      this.$router.push({
        name: "addSms",
      });
    },
    //管理查看配置
    editConfig(id) {
      this.$router.push({
        name: "updateSms",
        query: { id },
      });
    },
  },
};
</script>

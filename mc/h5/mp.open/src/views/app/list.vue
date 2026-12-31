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
                  <el-form-item label="APPID" prop="id">
                    <el-input
                      v-model="searchData.id"
                      style="width: 100%"
                      clearable
                      placeholder=""
                      filterable
                    >
                    </el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="应用名称" prop="name">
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
                  <el-form-item label="应用状态" prop="state">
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
              <el-row :gutter="24">
                <el-col :span="8">
                  <el-form-item label="所属开发者" prop="devId">
                    <el-select
                      v-model="searchData.devId"
                      style="width: 100%"
                      clearable
                      :disabled="devId > 0"
                      filterable
                      placeholder="请选择"
                    >
                      <el-option
                        v-for="item in developerList"
                        :key="item.id"
                        :label="item.name"
                        :value="item.id"
                      />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="所属项目" prop="mallId">
                    <el-select
                      v-model="searchData.mallId"
                      style="width: 100%"
                      clearable
                      filterable
                      placeholder="请选择"
                    >
                      <el-option
                        v-for="item in mallList"
                        :key="item.id"
                        :label="'[' + item.id + ']' + item.name"
                        :value="item.id"
                      />
                    </el-select>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                  <el-form-item label="所属集团" prop="mallGroupId">
                    <el-select
                      v-model="searchData.mallGroupId"
                      style="width: 100%"
                      clearable
                      filterable
                      placeholder="请选择"
                    >
                      <el-option
                        v-for="item in groupList"
                        :key="item.id"
                        :label="'[' + item.id + ']' + item.name"
                        :value="item.id"
                      />
                    </el-select>
                  </el-form-item>
                </el-col>
              </el-row>
              <el-row :gutter="24">
                <el-col :span="8">
                  <el-form-item label="应用类型" prop="orgType">
                    <el-select
                      v-model="searchData.orgType"
                      style="width: 100%"
                      clearable
                      placeholder="请选择"
                    >
                      <el-option :value="1" label="集团应用"></el-option>
                      <el-option :value="2" label="项目应用"></el-option>
                      <el-option :value="3" label="平台应用"></el-option>
                    </el-select>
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
              </el-row>
              <el-form-item>
                <el-button
                  v-if="checkPermission('QueryApp')"
                  size="small"
                  icon="el-icon-search"
                  round
                  @click="searchHandle"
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
              v-if="devId > 0 && checkPermission('AddApp')"
              type="primary"
              @click="add(2)"
            >
              新增项目应用
            </el-button>
            <el-button
              plain
              size="small"
              v-if="devId > 0 && checkPermission('AddApp')"
              type="primary"
              @click="add(1)"
            >
              新增集团应用
            </el-button>
            <el-button
              plain
              size="small"
              v-if="devId > 0 && checkPermission('AddApp')"
              type="primary"
              @click="add(3)"
            >
              新增平台应用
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
                <el-table-column label="APPID" prop="id" width="210" />
                <el-table-column label="应用名称" prop="name" width="200" />
                <el-table-column label="应用类型" width="150">
                  <template slot-scope="scope">
                    {{ orgTypeEnum[scope.row.orgType] }}
                  </template>
                </el-table-column>
                <el-table-column label="所属ID" width="150">
                  <template slot-scope="scope">
                    {{ convertOrgId(scope.row) }}
                  </template>
                </el-table-column>
                <el-table-column label="所属名称" width="150">
                  <template slot-scope="scope">
                    {{ convertOrgName(scope.row) }}
                  </template>
                </el-table-column>
                <el-table-column label="开发者ID" prop="devId" width="90" />
                <el-table-column label="开发者名称" prop="devName" width="150" />
                <el-table-column label="是否永久有效" prop="isPerpetual" width="150"
                  ><template slot-scope="scope">
                    {{ scope.row.isPerpetual ? "是" : "否" }}
                  </template></el-table-column
                >
                <el-table-column label="有效时间" width="200">
                  <template slot-scope="scope">
                    {{
                      !scope.row.isPerpetual ? scope.row.beginTime + " 至 " + scope.row.endTime : "-"
                    }}
                  </template>
                </el-table-column>
                <el-table-column label="创建时间" prop="createTime" width="150" />
                <el-table-column label="状态" prop="state" width="100">
                  <template slot-scope="scope">
                    {{ scope.row.state == 1 ? "启用" : "禁用" }}
                  </template>
                </el-table-column>
                <el-table-column label="操作" fixed="right" width="210"
                  ><template slot-scope="scope">
                    <el-button
                      type="text"
                      size="small"
                      @click="edit(scope.row)"
                      v-if="checkPermission('EditApp')"
                      >编辑</el-button
                    >
                    <el-button
                      type="text"
                      size="small"
                      @click="updateStatus(scope.row, 1)"
                      v-if="scope.row.state == 0 && checkPermission('EnableApp')"
                      >启用</el-button
                    ><el-button
                      type="text"
                      size="small"
                      @click="updateStatus(scope.row, 0)"
                      v-if="scope.row.state == 1 && checkPermission('DisableApp')"
                      >禁用</el-button
                    ><el-button type="text" size="small" @click="notifyList(scope.row)"
                      >通知订阅</el-button
                    >
                    <!-- <el-button type="text" size="small" @click="operateHistory()">操作日志</el-button> -->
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
  import { getAppPageList, updateAppState, resetAppKeys } from "@/api/app";
  import { getMallBriList, getGroupBriList } from "@/api/mall";
  import { getDeveloperDownList } from "@/api/developer";
  import EmptyArea from "@/components/MP/empty";
  export default {
    name: "appList",
    components: {
      Pagination,
      EmptyArea
    },
    data() {
      return {
        developerList: [],
        mallList: [],
        groupList: [],
        devId: "",
        form: {},
        rules: {},
        searchData: {
          devId: "",
          mallGroupId: "",
          mallId: ""
        },
        table: {
          pageIndex: 1,
          pageSize: 10,
          total: 1,
          pageData: [],
          listLoading: false
        },
        orgTypeEnum: {
          1: "集团应用",
          2: "项目应用",
          3: "平台应用"
        }
      };
    },
    mounted() {
      if (this.$route.query.devId) {
        this.devId = this.$route.query.devId * 1;
        this.searchData.devId = this.$route.query.devId * 1;
      }
      this.searchHandle();
      this.getDeveloperDownList();
      this.getMallBriList();
      this.getGroupBriList();
    },
    methods: {
      async getDeveloperDownList() {
        let res = await getDeveloperDownList({});
        this.developerList = res.d.data;
      },
      async getMallBriList() {
        let res = await getMallBriList({});
        this.mallList = res.d.data;
      },
      async getGroupBriList() {
        let res = await getGroupBriList({});
        this.groupList = res.d.data;
      },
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
  
        let res = await getAppPageList(submitdata);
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
      add(orgType) {
        this.$router.push({
          name: "appEdit",
          query: { devId: this.devId, orgType: orgType }
        });
      },
      edit(row) {
        this.$router.push({
          name: "appEdit",
          query: { id: row.id, devId: row.devId, orgType: row.orgType }
        });
      },
      async updateStatus(row, state) {
        let req = { id: row.id, state: state };
        let info =
          state == 0
            ? "应用一旦禁用，与此应用相关的一切皆不可使用，你确定要禁用吗？"
            : "应用一旦启用，与此应用相关的一切皆可使用，你确定要启用吗？";
  
        this.$confirm(info, "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            updateAppState(req).then(res => {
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
      },
      convertOrgId(row) {
        if (row.orgType == 1) {
          return row.mallGroupId;
        } else if (row.orgType == 2) {
          return row.mallId;
        } else {
          return "-";
        }
      },
      convertOrgName(row) {
        if (row.orgType == 1) {
          return row.mallGroupName;
        } else if (row.orgType == 2) {
          return row.mallName;
        } else {
          return "-";
        }
      },
      // 通知订阅
      notifyList(row) {
        this.$router.push({
          name: "appNotify",
          query: { appId: row.id }
        });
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
  
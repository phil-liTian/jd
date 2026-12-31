<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>

      <customTable ref="customTab" v-model="searchData" :SearchFun="getProjectRecordList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="项目名称">
                  <el-input v-model="searchData.ProjectName" placeholder="请输入商场名称">
                  </el-input>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="数据来源">
                  <el-select v-model="searchData.DataSourceType" placeholder="请选择" clearable>
                    <el-option
                      v-for="item in dataSourceList"
                      :key="item.Value"
                      :label="item.Name"
                      :value="item.Value"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="迁移状态">
                  <el-select
                    v-model="searchData.MigrateState"
                    placeholder="请选择"
                    clearable
                    filterable
                  >
                    <el-option
                      v-for="item in migrateStateList"
                      :key="item.Value"
                      :label="item.Name"
                      :value="item.Value"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="10">
                <el-form-item label="迁移时间">
                  <div class="block">
                    <el-date-picker
                      v-model="selectTime"
                      type="datetimerange"
                      :picker-options="pickerOptions"
                      range-separator="至"
                      start-placeholder="开始日期"
                      end-placeholder="结束日期"
                      align="right"
                      format="yyyy-MM-dd HH:mm:ss"
                      value-format="yyyy-MM-dd HH:mm:ss"
                    >
                    </el-date-picker>
                  </div>
                </el-form-item>
              </el-col>
            </el-row>
            <!-- <el-form-item>
            <el-button size="small" icon="el-icon-search" @click="getList" type="primary" plain>查询</el-button>
          </el-form-item> -->
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" icon="el-icon-plus" type="primary" @click="addProject(0)"
            >新增项目</el-button
          >
        </template>

        <template #TableContent>
          <el-table-column prop="PID" label="记录ID"></el-table-column>
          <el-table-column prop="GroupID" label="集团ID"></el-table-column>
          <el-table-column prop="GroupName" label="集团名称"></el-table-column>
          <el-table-column prop="MallID" label="项目ID">
            <template slot-scope="{ row }">
              <template>
                <div v-for="item in row.MallList" :key="item.MID">{{ item.MallID }}</div>
              </template>
            </template>
          </el-table-column>
          <el-table-column prop="MallName" label="商场名称">
            <template slot-scope="{ row }">
              <template>
                <div v-for="item in row.MallList" :key="item.MID">{{ item.MallName }}</div>
              </template>
            </template>
          </el-table-column>
          <el-table-column prop="DataSourceType" label="数据来源">
            <template slot-scope="{ row }">
              <template v-for="item in dataSourceList">
                <div v-if="item.Value == row.DataSourceType" :key="item.Value">{{ item.Name }}</div>
              </template>
            </template>
          </el-table-column>
          <el-table-column prop="DataTable" label="迁移数据">
            <template slot-scope="{ row }">
              <div v-if="row.IsMember">会员信息数据</div>
              <div v-if="row.IsPoint">积分明细记录</div>
              <div v-if="row.IsUpgrade">升降级记录表</div>
            </template>
          </el-table-column>
          <el-table-column prop="TransferTime" label="迁移时间">
            <template slot-scope="{ row }">
              <p style="color: #409eff">{{ row.TransferTime.split(" ")[0] }}</p>
            </template>
          </el-table-column>
          <el-table-column prop="MigrationLeader" label="负责人"></el-table-column>
          <el-table-column prop="MigrateState" label="迁移状态">
            <template slot-scope="{ row }">
              <template v-for="item in migrateStateList">
                <div :style="item.Color" v-if="item.Value == row.MigrateState" :key="item.Value">
                  {{ item.Name }}
                </div>
              </template>
            </template>
          </el-table-column>
          <el-table-column prop="OperationSteps" label="操作进程" width="450">
            <template slot-scope="{ row }">
              <el-steps :space="400" :active="row.OperationSteps" finish-status="success">
                <el-step title="上传源数据"></el-step>
                <el-step title="映射建立"></el-step>
                <el-step title="数据校验"></el-step>
                <el-step title="导出数据"></el-step>
              </el-steps>
            </template>
          </el-table-column>

          <el-table-column prop="operation" label="操作" width="140" fixed="right" align="center">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="addProject(row.PID)">编辑</el-button>
              <el-button type="text" size="small" @click="toMigration(row.PID)">进入</el-button>
              <el-button type="text" size="small" @click="updateChange(row.PID, -1)"
                >删除</el-button
              >
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customTable from "@/components/customTable";

import { GetProjectRecordList, ChangeProjectStatus } from "@/api/npoi";
export default {
  components: { Pagination, customTable },
  data() {
    return {
      searchData: {
        pageInfo: {
          pageIndex: 1,
          pageSize: 10
        },
        startTime: null,
        endTime: null
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true
      },
      tableData: [],
      businessList: [],
      providerList: [],
      selectTime: [
        // new Date(
        //   new Date().getFullYear(),
        //   new Date().getMonth() + 1,
        //   new Date().getDay() - 1,
        //   new Date().getHours(),
        //   new Date().getMinutes(),
        //   new Date().getSeconds()
        // ),
        // new Date(
        //   new Date().getFullYear(),
        //   new Date().getMonth() + 1,
        //   new Date().getDay(),
        //   new Date().getHours(),
        //   new Date().getMinutes(),
        //   new Date().getSeconds()
        // )
      ],
      pickerOptions: {
        shortcuts: [
          {
            text: "最近一周",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近一个月",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近三个月",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
              picker.$emit("pick", [start, end]);
            }
          }
        ]
      },
      dataSourceList: [
        {
          Value: 1,
          Name: "第三方"
        }
      ],
      migrateStateList: [
        {
          Value: 0,
          Color: "color:#444;",
          Name: "未开始"
        },
        {
          Value: 1,
          Color: "color:#FF8D1A;",
          Name: "已完成"
        },
        {
          Value: 2,
          Color: "color:#2A82E4;",
          Name: "进行中"
        }
      ]
    };
  },
  mounted() {
    // this.getList();
  },

  methods: {
    getProjectRecordList: GetProjectRecordList,

    getList(c) {
      if (c) {
        this.searchData.pageInfo.pageIndex = 1;
      }
      this.searchData.startTime = this.selectTime[0];
      this.searchData.endTime = this.selectTime[1];
      GetProjectRecordList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d;
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = this.searchData.pageInfo.pageIndex = e.page;
      this.table.pageSize = this.searchData.pageInfo.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    addProject(id) {
      this.$router.push("/npoi/projectedit?id=" + id);
    },
    toMigration(id) {
      this.$router.push("/npoi/operationSteps?id=" + id);
    },
    updateChange(id, s) {
      var msg = "是否确定删除该项目";
      this.$confirm(msg, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          ChangeProjectStatus({ PID: id, Status: s }).then(response => {
            if (response.m == 1) {
              if (response.d) {
                this.$message({
                  message: "操作成功",
                  type: "success",
                  onClose: () => {
                    this.table.pageIndex = this.searchData.pageInfo.pageIndex = 1;
                    this.getList();
                  },
                  duration: 500
                });
              } else {
                this.$message({
                  message: "操作失败",
                  type: "error",
                  duration: 500
                });
              }
            }
          });
        })
        .catch(() => {});
    }
  }
};
</script>
<style scoped>
</style>

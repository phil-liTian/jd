<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head name="自定义对比" :link="-1" link-name="返回操作日志列表" />
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form ref="form" :model="form" label-width="170px" class="search-form" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="操作人名称">
                  <el-input
                    v-model="form.operator"
                    maxlength="50"
                    placeholder="请输入操作人名称"
                    clearable
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8" class="custom-datetime">
                <el-form-item label="操作时间">
                  <el-date-picker
                    v-model="form.operateTime"
                    style="width: 100%"
                    type="datetimerange"
                    :picker-options="pickerOptions"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button icon="el-icon-search" round size="small" @click="searchHandle"
                >搜索</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="pg-operation-box" />
        <div class="pg-result-box hasloading">
          <el-row class="mg-b-20">
            <el-col :span="24">
              <el-button
                v-show="tableData.length"
                icon="el-icon-s-operation"
                round
                @click="handleDiffClick"
                >对比</el-button
              >
            </el-col>
          </el-row>
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="table" :data="tableData" stripe>
              <el-table-column type="selection" width="55" />
              <el-table-column prop="groupId" label="集团ID" width="80px" fixed />
              <el-table-column prop="groupName" label="集团名称" width="150px" />
              <el-table-column prop="projectId" label="项目ID" width="100px">
                <template slot-scope="scope">
                  <span v-if="scope.row.projectId && scope.row.projectId > 0">
                    {{ scope.row.projectId }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column prop="projectName" label="项目名称" width="150px" />
              <el-table-column prop="bizRefId" label="业务实体ID" />
              <el-table-column prop="tableName" label="表名" width="200px" />
              <el-table-column prop="tableNameCN" label="表中文名" />
              <el-table-column prop="operatorId" label="操作人ID" width="80px">
                <template slot-scope="scope">
                  <span v-if="scope.row.operatorId && scope.row.operatorId > 0">
                    {{ scope.row.operatorId }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column prop="operator" label="操作人名称" />
              <el-table-column prop="operateTime" label="操作时间" />
              <el-table-column label="操作" width="100px" fixed="right">
                <template slot-scope="scope">
                  <el-button type="text" size="small" @click="handleDefaultDiffClick(scope.row)"
                    >操作明细</el-button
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

    <el-dialog
      title="日志详情"
      :visible.sync="dialog.detail.visible"
      :append-to-body="true"
      :destroy-on-close="true"
    >
      <OplogDetail v-model="dialog.detail.data" />
    </el-dialog>
    <el-dialog
      title="日志对比"
      :visible.sync="dialog.diff.visible"
      :append-to-body="true"
      :destroy-on-close="true"
    >
      <OplogDiffDetail v-model="dialog.diff.data" />
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getOpLogs, getOpLogDetail, getDefaultDiff } from "@/api/oplog/index";
import OplogDetail from "./detail";
import OplogDiffDetail from "./diffdetail";

export default {
  name: "",
  components: { OplogDetail, OplogDiffDetail },
  props: {},
  data() {
    return {
      form: {
        operator: null,
        operateTime: []
      },
      loading: false,
      tableData: [],
      total: 0,
      page: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10
      },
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
      dialog: {
        detail: { visible: false, data: {} },
        diff: { visible: false, data: [{}] }
      }
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  activated() {},
  created() {
    this.getOpLogs();
  },
  mounted() {
    this.getOpLogs();
  },
  methods: {
    handleCurrentChange(currentpage) {
      this.page.prePageIndex = currentpage;
      this.page.pageIndex = currentpage;
    },
    // 搜索
    searchHandle() {
      this.total = 0;
      this.tableData = [];
      this.page.prePageIndex = 1;
      this.page.pageIndex = 1;
      this.getOpLogs();
    },
    getOpLogs() {
      this.loading = true;

      const submitData = {
        ...this.page,
        ...this.$route.query,
        operator: this.form.operator
      };
      if (this.form.operateTime && this.form.operateTime.length === 2) {
        submitData.operateTimeStart = this.form.operateTime[0];
        submitData.operateTimeEnd = this.form.operateTime[1];
      }

      getOpLogs(submitData).then(res => {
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
    },
    getDefaultDiff(val) {
      const submitData = {
        id: val.id,
        operateTime: val.operateTime,
        tableName: val.tableName,
        bizRefId: val.bizRefId
      };
      getDefaultDiff(submitData).then(res => {
        const { bizCode, data, msg } = res || {};

        this.dialog.diff.data = data;

        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
      });
    },
    // 查询操作明细
    handleDefaultDiffClick(val) {
      this.getDefaultDiff(val);
      this.$nextTick(() => {
        this.dialog.diff.visible = true;
      });
    },
    // 对比选中的行
    handleDiffClick() {
      const selectVal = this.$refs.table.selection;
      if (selectVal.length != 2) {
        this.$message({
          message: "请选择两条数据进行对比",
          type: "warning"
        });
        return;
      }

      this.dialog.diff.data = selectVal;
      this.dialog.diff.visible = true;
    },
    gotoList() {
      const appId = this.$route.query.appId;
      this.$router.push({
        path: `/oplog/list`,
        query: {
          orgId: this.groupId,
          projectId: this.projectId,
          appId
        }
      });
    }
  }
};
</script>
<style scoped>
.custom-datetime >>> .el-range-editor .el-range-input {
  font-size: 12px;
}
</style>

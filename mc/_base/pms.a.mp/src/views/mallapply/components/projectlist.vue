<template>
  <div>
    <div class="mg-con-box">
      <div class="mg-search-box">
        <el-form ref="form" label-width="130px" size="large" class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="BI项目组">
                <el-select
                  v-model="searchData.id"
                  style="width: 100%"
                  clearable
                  placeholder="请选择"
                  filterable
                >
                  <el-option
                    v-for="item in projectList"
                    :key="item.id"
                    :label="'[' + item.id + ']' + item.applyName"
                    :value="item.id"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="项目">
                <el-select
                  v-model="searchData.mallId"
                  style="width: 100%"
                  clearable
                  placeholder="请选择"
                  filterable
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
              <el-form-item label="审核状态">
                <el-select
                  v-model="searchData.approveStatus"
                  style="width: 100%"
                  clearable
                  placeholder="请选择"
                >
                  <el-option :value="0" label="未提交"></el-option>
                  <el-option :value="1" label="已驳回"></el-option>
                  <el-option :value="2" label="销管审核"></el-option>
                  <el-option :value="3" label="项目/运营审核"></el-option>
                  <el-option :value="4" label="审核通过"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="创建时间">
                <el-date-picker
                  v-model="searchData.createTime"
                  type="daterange"
                  range-separator="至"
                  style="width: 100%"
                  value-format="yyyy-MM-dd"
                ></el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="small" icon="el-icon-search" round @click="searchHandle"
              >搜索</el-button
            >
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box">
        <el-button
          v-if="checkPermission('AddMallApply')"
          type="primary"
          plain
          @click="addProjectApply"
          >申请开通BI项目组</el-button
        >
        <el-button
          v-if="checkPermission('ExportMallApply')"
          icon="el-icon-download"
          plain
          size="small"
          type="primary"
          @click="exportHandle"
        >
          导出
        </el-button>
      </div>

      <div class="hasloading">
        <LoadingArea v-show="this.table.listLoading" />
        <el-table v-if="table.pageData.length" :data="table.pageData" ref="multipleTable" stripe>
          <el-table-column prop="projectId" label="BI项目组ID" width="100">
            <template slot-scope="scope">
              <p>{{ scope.row.projectId &lt;= 0 ? "" : scope.row.projectId }}</p>
            </template></el-table-column
          >
          <el-table-column prop="applyName" label="BI项目组名称" width="150"></el-table-column>
          <el-table-column prop="mallIds" label="绑定的项目ID" width="150"></el-table-column>
          <el-table-column prop="creater" label="申请人账号" min-width="150"></el-table-column>
          <el-table-column
            prop="applicantName"
            label="申请人姓名"
            min-width="140"
          ></el-table-column>
          <el-table-column prop="createTime" label="创建时间" min-width="200"></el-table-column>
          <el-table-column prop="custManager" label="运营经理" min-width="140"></el-table-column>
          <el-table-column prop="signArea" label="客户主责区域" min-width="140"></el-table-column>
          <el-table-column prop="optArea" label="运营区域" min-width="140"></el-table-column>
          <el-table-column prop="approveStatus" label="审核状态" width="200">
            <template slot-scope="scope">
              <p>{{ showEnumData.projectApproveStatus[scope.row.approveStatus] }}</p>
            </template>
          </el-table-column>
          <el-table-column prop="openStatus" label="开通状态" width="200"> </el-table-column>
          <el-table-column label="操作" width="240" fixed="right">
            <template slot-scope="scope">
              <el-button
                type="text"
                size="small"
                v-if="
                  (scope.row.approveStatus == 1 || scope.row.approveStatus == 0) &&
                    checkPermission('UpdateMallApply')
                "
                @click="edit(scope.row)"
                >编辑</el-button
              >
              <el-button
                type="text"
                size="small"
                v-if="scope.row.approveStatus == 4 && checkPermission('QueryMallApply')"
                @click="detail(scope.row)"
                >查看</el-button
              >
              <el-button
                type="text"
                size="small"
                v-if="hasAuditPermission(scope.row)"
                @click="approval(scope.row)"
                >审核</el-button
              >
              <el-button
                type="text"
                size="small"
                v-if="scope.row.approveStatus > 0 && checkPermission('MallApplyAuditHistory')"
                @click="auditHistory(scope.row)"
                >审核历史</el-button
              >
              <el-button
                type="text"
                size="small"
                v-if="
                  scope.row.approveStatus == 4 &&
                    scope.row.projectId > 0 &&
                    checkPermission('UpdateProject')
                "
                @click="update(scope.row)"
                >编辑</el-button
              >
              <el-button
                type="text"
                size="small"
                v-if="
                  scope.row.approveStatus == 4 &&
                    scope.row.projectId > 0 &&
                    checkPermission('BindMall')
                "
                @click="bind(scope.row)"
                >绑定项目</el-button
              >
              <el-button
                type="text"
                size="small"
                v-if="
                  scope.row.approveStatus == 4 &&
                    scope.row.openStatus == '开通失败' &&
                    checkPermission('ProAndOperAudit')
                "
                @click="reTry(scope.row)"
                >重试开通</el-button
              >
            </template>
          </el-table-column>
        </el-table>
      </div>
      <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
    </div>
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

    <el-dialog
      title="审核历史"
      :visible.sync="dialogAuditVisible"
      width="59.5%"
      @close="dialogAuditVisible = false"
    >
      <el-table
        ref="auditHistoryTable"
        :data="auditHistoryTable.pageData"
        v-loading="auditHistoryTable.listLoading"
      >
        <el-table-column prop="approveTime" label="审核时间" width="200" />
        <el-table-column prop="approveStatus" label="审核节点" width="200">
          <template slot-scope="scope">
            <span>{{ showEnumData.projectAuditStatus[scope.row.approveStatus] }} </span>
          </template>
        </el-table-column>
        <el-table-column prop="approver" label="审核人" width="200"> </el-table-column>
        <el-table-column prop="remark" label="审核状态" width="150">
          <template slot-scope="scope">
            <span v-if="scope.row.approveStatus % 2 == 0">
              <span style="color: #67c23a">通过</span>
            </span>
            <span v-else>
              <span style="color: #f56c6c">驳回</span>
            </span>
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="审核意见" width="300"> </el-table-column>
      </el-table>
    </el-dialog>
  </div>
</template>

<script>
import { getList, getSelectedList, reTry } from "@/api/projectapply";
import { getMallBriList } from "@/api/service";
import { getAuditPageList } from "@/api/audit";
import enumData from "@/utils/enum";
import config from "@/utils/config";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { Message } from "element-ui";
export default {
  name: "projectApplyList",
  components: {
    Pagination,
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      searchData: {
        createTime: null,
        createTimeStart: null,
        createTimeEnd: null
      },
      table: {
        pageIndex: 1,
        pageSize: 5,
        total: 1,
        pageData: [],
        listLoading: false
      },
      projectList: [],
      mallList: [],
      dialogVisible: 0,
      showEnumData: "",
      dialogAuditVisible: false,
      auditHistoryTable: {
        pageIndex: 1,
        pageSize: 5,
        total: 0,
        pageData: [],
        listLoading: false
      }
    };
  },
  created() {
    this.showEnumData = enumData;
  },
  mounted() {
    this.getProjectList();
    this.getMallList();
    this.searchHandle();
  },
  computed: {},
  methods: {
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getProjectApplyList();
    },
    async getProjectApplyList() {
      let submitdata = { ...this.searchData, ...this.table };
      if (submitdata.createTime != null) {
        submitdata.createDateStart = submitdata.createTime[0];
        submitdata.createDateEnd = submitdata.createTime[1];
      }
      let res = await getList(submitdata);
      let result = res.d || {};
      let { bizCode, data, msg, totalCount } = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data || [];
      this.table.total = totalCount || 0;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getProjectApplyList();
    },
    // 用于下拉列表
    async getProjectList() {
      let submitdata = {};
      let res = await getSelectedList(submitdata);
      this.projectList = res.d.data || {};
    },
    async getMallList() {
      let submitdata = {};
      let res = await getMallBriList(submitdata);
      this.mallList = res.d.data || {};
    },
    //创建
    addProjectApply() {
      this.$router.push({
        name: "projectApplyAdd"
      });
    },
    // 编辑
    edit(row) {
      this.$router.push({
        name: "projectApplyEdit",
        query: { id: row.id, curactive: 0 }
      });
    },
    // 查看详情
    detail(row) {
      this.$router.push({
        name: "projectApplyDetail",
        query: { id: row.id }
      });
    },
    // 审核
    approval(row) {
      this.$router.push({
        name: "projectApplyApproval",
        query: { id: row.id, curactive: row.approveStatus - 1 }
      });
    },
    // 审核历史
    auditHistory(row) {
      if (row) {
        this.auditHistoryTable.listLoading = true;
        var req = {
          refId: row.id,
          bizType: 4,
          pageSize: 99,
          pageIndex: 1
        };
        getAuditPageList(req).then(res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            this.auditHistoryTable.pageData = res.d.data.data;
            this.auditHistoryTable.total = res.d.totalCount;
            this.dialogAuditVisible = true;
          }
        });
      }
      this.auditHistoryTable.listLoading = false;
    },
    hasAuditPermission(row) {
      let isAudit = row.approveStatus >= 2 && row.approveStatus <= 3;
      if (!isAudit) {
        return false;
      }

      let role = "";
      if (row.approveStatus == 2) {
        role = "SalesAudit";
      } else if (row.approveStatus == 3) {
        role = "ProAndOperAudit";
      }
      return this.checkPermission(role);
    },
    // 导出excel
    async exportHandle() {
      let submitdata = { ...this.searchData };
      if (submitdata.createTime != null) {
        submitdata.createTimeStart = submitdata.createTime[0];
        submitdata.createTimeEnd = submitdata.createTime[1];
      }

      location.href = `${config.pmsApi}/project/apply/getProjectApplyExcel${this.obj2Param(submitdata)}`;
    },
    // 把参数拼接成url
    obj2Param(obj) {
      var url = "";
      for (var key in obj) {
        if (obj[key] != null) {
          url += "&" + key + "=" + obj[key];
        }
      }
      if (url != "") {
        url.slice(0, 1);
        url = "?" + url;
      }
      console.log(url);
      return url;
    },
    // 更新
    update(row) {
      this.$router.push({
        name: "projectUpdate",
        query: { id: row.id }
      });
    },
    // 绑定项目
    bind(row) {
      this.$router.push({
        name: "projectBind",
        query: { id: row.id }
      });
    },
    // 绑定项目
    async reTry(row) {
      var res = await reTry(row.id);
      if (res.m == 1 && res.d.bizCode == 1) {
        Message.success("重新提交成功，请稍后查询开通状态！");
      } else {
        Message.error(res.d.msg);
      }
    }
  }
};
</script>

<template>
  <div>
    <div class="mg-con-box">
      <div class="mg-search-box">
        <el-form ref="form" label-width="130px" size="large" class="search-form">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="申请项目">
                <el-select
                  v-model="searchData.mallApplyId"
                  style="width: 100%"
                  clearable
                  placeholder="请选择"
                  filterable
                >
                  <el-option
                    v-for="item in mallApplyBriList"
                    :key="item.id"
                    :label="
                      item.mallId > 0 ? '[' + item.mallId + ']' + item.mallName : item.mallName
                    "
                    :value="item.id"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="城市">
                <el-select
                  v-model="searchData.mallCityId"
                  style="width: 100%"
                  clearable
                  placeholder="请选择"
                  filterable
                >
                  <el-option
                    v-for="item in cityList"
                    :key="item.mallCityId"
                    :label="'[' + item.mallCityId + ']' + item.mallCity"
                    :value="item.mallCityId"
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
                  <el-option :value="3" label="项目审核"></el-option>
                  <el-option :value="4" label="运营审核"></el-option>
                  <el-option :value="5" label="审核通过"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="申请时间">
                <el-date-picker
                  v-model="searchData.createTime"
                  type="daterange"
                  range-separator="至"
                  style="width: 100%"
                  value-format="yyyy-MM-dd"
                ></el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="使用环境">
                <el-select v-model="searchData.mallEntType" style="width: 100%" clearable>
                  <el-option value="" label="全部"></el-option>
                  <el-option :value="1" label="正式"></el-option>
                  <el-option :value="2" label="测试"></el-option>
                </el-select>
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
        <el-button type="primary" v-if="checkPermission('AddMallApply')" plain @click="showAddDilog"
          >申请开通项目</el-button
        >
        <el-button
          icon="el-icon-download"
          v-if="checkPermission('ExportMallApply')"
          plain
          size="small"
          type="primary"
          @click="exportHandle"
        >
          导出
        </el-button>
      </div>

      <el-dialog
        :title="'选择'"
        :visible="dialogAddVisible"
        width="30%"
        @close="dialogAddVisible = false"
      >
        <el-form label-width="130px">
          <el-form-item label="请选择使用环境">
            <el-radio-group v-model="mallEntType">
              <el-radio :label="1">正式</el-radio>
              <el-radio :label="2">测试</el-radio>
            </el-radio-group>
          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button style="margin-right: 70px" @click="dialogAddVisible = false">取消</el-button>
          <el-button style="margin-right: 70px" type="primary" @click="gotoAdd">确认</el-button>
        </div>
      </el-dialog>

      <div class="hasloading">
        <LoadingArea v-show="this.table.listLoading" />
        <el-table v-if="table.pageData.length" :data="table.pageData" ref="multipleTable" stripe>
          <el-table-column prop="mallId" label="ID" width="100">
            <template slot-scope="scope">
              <p>{{ scope.row.mallId == 0 ? "" : scope.row.mallId }}</p>
            </template>
          </el-table-column>
          <el-table-column prop="mallName" label="项目名称" width="250"></el-table-column>
          <el-table-column prop="mallCity" label="城市" width="100"></el-table-column>
          <el-table-column prop="creater" label="申请人账号" min-width="140"></el-table-column>
          <el-table-column
            prop="applicantName"
            label="申请人姓名"
            min-width="140"
          ></el-table-column>
          <el-table-column prop="createTime" label="申请时间" min-width="200"></el-table-column>
          <el-table-column prop="mallEntType" label="使用环境" width="120">
            <template slot-scope="scope">
              <p>{{ showEnumData.mallEntType[scope.row.mallEntType] }}</p>
            </template>
          </el-table-column>
          <el-table-column prop="approveStatus" label="审核状态" width="120">
            <template slot-scope="scope">
              <p>{{ showEnumData.mallApproveStatus[scope.row.approveStatus] }}</p>
            </template>
          </el-table-column>

          <el-table-column label="操作" width="120" fixed="right">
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
                v-if="scope.row.approveStatus == 5 && checkPermission('QueryMallApply')"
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
                v-if="
                  scope.row.approveStatus > 0 &&
                    scope.row.mallEntType != 2 &&
                    checkPermission('MallApplyAuditHistory')
                "
                @click="auditHistory(scope.row)"
                >审核历史</el-button
              >
              <el-button
                type="text"
                size="small"
                v-if="
                  (scope.row.approveStatus == 0 || scope.row.approveStatus == 1) &&
                    checkPermission('DeleteMallApply')
                "
                @click="deleteMallApply(scope.row)"
                >删除</el-button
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
            <span>{{ showEnumData.mallAuditStatus[scope.row.approveStatus] }} </span>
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
import {
  getMallApplyList,
  getCityList,
  getMallApplyBriList,
  deleteMallApplyInfo
} from "@/api/mallapply";
import { getAuditPageList } from "@/api/audit";
import enumData from "@/utils/enum";
import config from "@/utils/config";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
export default {
  name: "mallApplyList",
  components: {
    Pagination,
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      searchData: {
        mallCityId: "",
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
      auditHistoryTable: {
        pageIndex: 1,
        pageSize: 5,
        total: 0,
        pageData: [],
        listLoading: false
      },
      mallList: [],
      mallApplyBriList: [],
      cityList: [],
      dialogVisible: 0,
      showEnumData: "",
      //开通弹窗
      dialogAddVisible: false,
      // 审核历史弹窗
      dialogAuditVisible: false,
      //选择开通类型
      mallEntType: 1
    };
  },
  created() {
    this.showEnumData = enumData;
  },
  mounted() {
    this.getMalApplylBriList();
    this.getCityList();
    this.searchHandle();
  },
  computed: {},
  methods: {
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getMallApplyList();
    },
    async getMallApplyList() {
      let submitdata = { ...this.searchData, ...this.table };
      if (submitdata.createTime != null) {
        submitdata.createTimeStart = submitdata.createTime[0];
        submitdata.createTimeEnd = submitdata.createTime[1];
      }
      let res = await getMallApplyList(submitdata);
      let result = res.d || {};
      let { bizCode, data, msg, totalCount } = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data;
      this.table.total = totalCount;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getMallApplyList();
    },
    async getCityList() {
      let submitdata = {};
      let res = await getCityList(submitdata);
      this.cityList = res.d.data || {};
    },
    async getMalApplylBriList() {
      let res = await getMallApplyBriList();
      this.mallApplyBriList = res.d.data || {};
    },
    resultCallback(res, info) {
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success(info == null ? "操作成功" : info);
        this.getProductList();
      } else {
        this.$message.error(msg);
      }
    },
    //打开开通选择弹窗
    showAddDilog() {
      this.dialogAddVisible = true;
    },
    //跳转到项目开通页
    gotoAdd() {
      if (this.mallEntType == 1) {
        // 正式
        this.$router.push({
          name: "mallApplyAddFormal",
          query: { mallEntType: this.mallEntType }
        });
      } else {
        // 测试
        this.$router.push({
          name: "mallApplyAdd",
          query: { mallEntType: this.mallEntType }
        });
      }
    },
    // 编辑 如过是驳回，则进addformal，如果是未提交，则判断项目使用环境
    edit(row) {
      if (row.approveStatus == 1) {
        // 已驳回
        this.$router.push({
          name: "mallApplyAddFormal",
          query: { id: row.id, curactive: 0, mallEntType: 1 }
        });
      } else if (row.mallEntType == 1) {
        // 正式
        this.$router.push({
          name: "mallApplyAddFormal",
          query: { id: row.id, curactive: 0, mallEntType: 1 }
        });
      } else {
        // 测试
        this.$router.push({
          name: "mallApplyAdd",
          query: { id: row.id, curactive: 0, mallEntType: 2 }
        });
      }
    },
    // 查看详情
    detail(row) {
      this.$router.push({
        name: "mallApplyDetail",
        query: { id: row.id }
      });
    },
    // 审核
    approval(row) {
      this.$router.push({
        name: "mallApplyAddFormal",
        query: { id: row.id, curactive: row.approveStatus - 1 }
      });
    },
    // 审核历史
    auditHistory(row) {
      if (row) {
        this.auditHistoryTable.listLoading = true;
        var req = {
          refId: row.id,
          bizType: 3,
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
      let isAudit = row.approveStatus >= 2 && row.approveStatus <= 4;
      if (!isAudit) {
        return false;
      }

      let role = "";
      if (row.approveStatus == 2) {
        role = "SalesAudit";
      } else if (row.approveStatus == 3) {
        role = "ProjectAudit";
      } else if (row.approveStatus == 4) {
        role = "OperateAudit";
      }
      return this.checkPermission(role);
    },
    async deleteMallApply(row) {
      var req = { id: row.id };
      await deleteMallApplyInfo(req).then(res => {
        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("删除成功");
          this.getMallApplyList();
        } else {
          this.$message.error(msg);
        }
      });
    },
    // 导出excel
    async exportHandle() {
      let submitdata = { ...this.searchData };
      if (submitdata.createTime != null) {
        submitdata.createTimeStart = submitdata.createTime[0];
        submitdata.createTimeEnd = submitdata.createTime[1];
      }

      location.href = `${config.pmsApi}/mall/apply/getMallApplyExcel${this.obj2Param(
        submitdata
      )}`;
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
      return url;
    }
  }
};
</script>

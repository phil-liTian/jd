<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="130px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="工单编号">
                  <el-input
                    v-model="searchData.orderNo"
                    placeholder="请输入工单编号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="订单编号">
                  <el-input
                    v-model="searchData.orderItemNo"
                    placeholder="请输入订单编号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目">
                  <el-select
                    v-model="searchData.mallId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择项目"
                    filterable
                  >
                    <el-option
                      v-for="item in mallBriList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                      :disabled="item.status == 0"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="BI项目组">
                  <el-select
                    v-model="searchData.projectId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择BI项目组"
                    filterable
                  >
                    <el-option
                      v-for="item in projectBriList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="集团">
                  <el-select
                    v-model="searchData.groupId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择集团"
                    filterable
                  >
                    <el-option
                      v-for="item in groupBriList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品">
                  <el-select
                    v-model="searchData.prodId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择产品"
                    filterable
                  >
                    <el-option
                      v-for="item in prodBriList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.prodName"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="审核状态">
                  <el-select
                    v-model="searchData.approveStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择审核状态"
                  >
                    <el-option :value="1" label="销管审核"></el-option>
                    <el-option :value="2" label="已通过"></el-option>
                    <el-option :value="3" label="已驳回"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="申请人">
                  <el-input
                    v-model="searchData.applyUser"
                    placeholder="请输入申请人"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="申请时间">
                  <el-date-picker
                    v-model="searchData.applyDate"
                    type="daterange"
                    range-separator="至"
                    style="width: 100%"
                    value-format="yyyy-MM-dd"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="开通状态">
                  <el-select
                    v-model="searchData.onlineStatus"
                    style="width: 100%"
                    clearable
                    filterable
                  >
                    <el-option :value="1" label="已开通"></el-option>
                    <el-option :value="0" label="未开通"></el-option>
                    <el-option :value="2" label="重复开通"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="使用方式">
                  <el-select
                    v-model="searchData.orderType"
                    style="width: 100%"
                    clearable
                    filterable
                  >
                    <el-option :value="1" label="试用"></el-option>
                    <el-option :value="2" label="付费"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="使用环境">
                  <el-select v-model="searchData.mallType" style="width: 100%" clearable filterable>
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="2" label="测试"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="上线状态">
                  <el-select
                    v-model="searchData.confirmStatus"
                    style="width: 100%"
                    clearable
                    filterable
                  >
                    <el-option :value="1" label="已确认"></el-option>
                    <el-option :value="0" label="未确认"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="终验状态">
                  <el-select
                    v-model="searchData.checkStatus"
                    style="width: 100%"
                    clearable
                    filterable
                  >
                    <el-option :value="1" label="已确认"></el-option>
                    <el-option :value="0" label="未确认"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="合同编号">
                  <el-input
                    v-model="searchData.contractNo"
                    placeholder="请输入合同编号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchFuc"
                >查询</el-button
              >
              <el-button type="text" round @click="clearSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            v-if="checkPermission('AddOrder')"
            plain
            size="small"
            type="primary"
            @click="showAddDilog"
            >申请开通产品</el-button
          >
          <el-button plain size="small" type="primary" @click="exportHandle">导出</el-button>
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            v-if="table.pageData.length"
            :data="table.pageData"
          >
            <el-table-column prop="prodOrderNo" label="工单编号" width="200" />
            <el-table-column prop="orderType" label="使用方式" width="80">
              <template slot-scope="scope">
                <span v-if="scope.row.orderType == 1">试用</span>
                <span v-else>付费</span>
              </template>
            </el-table-column>
            <el-table-column prop="feeType" label="合同外赠送" width="90">
              <template slot-scope="scope">
                <span v-if="scope.row.feeType == 1">是</span>
                <span v-else>否</span>
              </template>
            </el-table-column>
            <el-table-column prop="orderNo" label="订单编号" width="200" />
            <el-table-column prop="prodId" label="产品ID" width="80" />
            <el-table-column prop="prodName" label="产品名称" width="160" />
            <el-table-column prop="mallId" label="项目ID" width="80">
              <template slot-scope="scope">
                <div v-html="scope.row.mallId > 0 ? scope.row.mallId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="mallName" label="项目名称" width="160" />
            <el-table-column prop="mallType" label="使用环境" width="80">
              <template slot-scope="scope">
                <span v-if="scope.row.mallType == null">-</span>
                <span v-if="scope.row.mallType == 1">正式</span>
                <span v-if="scope.row.mallType == 2">测试</span>
              </template>
            </el-table-column>
            <el-table-column prop="groupId" label="集团ID" width="80">
              <template slot-scope="scope">
                <div v-html="scope.row.groupId > 0 ? scope.row.groupId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="groupName" label="集团名称" width="160" />
            <el-table-column prop="projectId" label="BI项目组ID" width="100">
              <template slot-scope="scope">
                <div v-html="scope.row.projectId > 0 ? scope.row.projectId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="projectName" label="BI项目组名称" width="200" />
            <el-table-column prop="createTime" label="申请时间" width="160" />
            <el-table-column prop="creater" label="申请人账号" width="160" />
            <el-table-column prop="applicantName" label="申请人姓名" width="160" />
            <el-table-column prop="contractNo" label="合同编号" width="160" />
            <el-table-column label="最后操作" width="300">
              <template slot-scope="scope">
                <div v-html="scope.row.updateTime + '；' + scope.row.updater" />
              </template>
            </el-table-column>
            <el-table-column prop="approveStatus" label="审核状态" width="80">
              <template slot-scope="scope">
                <span v-if="scope.row.approveStatus == 0 || scope.row.approveStatus == 1"
                  >销管审核</span
                >
                <span v-if="scope.row.approveStatus == 2">已通过</span>
                <span v-if="scope.row.approveStatus == 3">已驳回</span>
              </template>
            </el-table-column>
            <el-table-column prop="onlineStatus" label="开通状态" width="80" fixed="right">
              <template slot-scope="scope">
                <span v-if="scope.row.onlineStatus == 0" style="color: #f56c6c">未开通</span>
                <span v-if="scope.row.onlineStatus == 1" style="color: #67c23a">已开通</span>
                <span v-if="scope.row.onlineStatus == 2" style="color: rgb(52 53 58 / 53%)"
                  >重复开通</span
                >
              </template>
            </el-table-column>
            <el-table-column prop="onlineTime" label="开通时间" width="160" />
            <el-table-column prop="confirmStatus" label="上线状态" width="80">
              <template slot-scope="scope">
                <span v-if="scope.row.confirmStatus == 0" style="color: #f56c6c">未确认</span>
                <span v-if="scope.row.confirmStatus == 1" style="color: #67c23a">已确认</span>
              </template>
            </el-table-column>
            <el-table-column prop="confirmTime" label="上线确认时间" width="160" />
            <el-table-column prop="checkStatus" label="终验状态" width="80">
              <template slot-scope="scope">
                <span v-if="scope.row.checkStatus == 0" style="color: #f56c6c">未确认</span>
                <span v-if="scope.row.checkStatus == 1" style="color: #67c23a">已确认</span>
              </template>
            </el-table-column>
            <el-table-column prop="checkTime" label="终验确认时间" width="160" />
            <el-table-column label="操作" width="200" fixed="right">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="showDilagConfirm(scope.row, 1)"
                  v-if="
                    scope.row.approveStatus == 2 &&
                    scope.row.onlineStatus == 0 &&
                    checkPermission('ConfirmOnline')
                  "
                  >开通确认</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="showDilagConfirm(scope.row, 2)"
                  v-if="
                    scope.row.approveStatus == 2 &&
                    scope.row.onlineStatus == 1 &&
                    checkPermission('OnlineConfirm')
                  "
                  >上线确认</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="showDilagConfirm(scope.row, 3)"
                  v-if="
                    scope.row.approveStatus == 2 &&
                    scope.row.onlineStatus == 1 &&
                    checkPermission('CheckConfirm')
                  "
                  >终验确认</el-button
                >
                <el-button type="text" size="small" @click="showAuditDilag(scope.row)"
                  >审核历史</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.onlineStatus == 2"
                  @click="getOrderItemRepeat(scope.row)"
                  >查看原订单</el-button
                >
              </template>
            </el-table-column>
          </el-table>
          <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
        </div>
        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :autoScroll="false"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFuncOrder"
          />
        </div>
      </div>
    </div>

    <el-dialog
      :title="dialogConfirmTitle + '确认'"
      :visible="dialogConfirmVisible"
      width="40%"
      @close="dialogConfirmVisible = false"
    >
      <el-form label-width="200px" ref="confirmForm" :model="confirmForm" :rules="confirmFormRules">
        <div v-if="dialogConfirmType == 1" style="margin-left: 130px; margin-bottom: 20px">
          <span
            >确认将<span style="color: red">{{ onlineRow.prodName }}</span
            >上线到<span style="color: red">{{
              onlineRow.mallName + onlineRow.groupName + onlineRow.projectName
            }}</span
            >?</span
          >
        </div>
        <el-form-item prop="confirmTime" :label="dialogConfirmTitle + '时间'">
          <el-date-picker
            type="datetime"
            value-format="yyyy-MM-dd HH:mm:ss"
            v-model="confirmForm.confirmTime"
            placeholder="选择日期"
            :disabled="confirmForm.confirmTime"
          >
          </el-date-picker>
        </el-form-item>
        <el-form-item
          prop="fileList"
          :label="dialogConfirmTitle + '确认单'"
          v-if="dialogConfirmType == 2 || dialogConfirmType == 3"
        >
          <el-upload
            action="#"
            :multiple="true"
            :limit="10"
            :file-list="confirmForm.fileList"
            :on-change="changeFileHandle"
            :on-remove="removeFileHandle"
          >
            <el-button size="small" type="primary">点击上传</el-button>
          </el-upload>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogConfirmVisible = false">取消</el-button>
        <el-button type="primary" @click="confirmOnLine">保存</el-button>
      </div>
    </el-dialog>

    <el-dialog
      title="审核历史"
      :visible.sync="dialogAuditVisible"
      width="65.5%"
      @close="dialogAuditVisible = false"
    >
      <el-table
        ref="auditHistoryTable"
        :data="auditHistoryTable.pageData"
        v-loading="auditHistoryTable.listLoading"
      >
        <el-table-column prop="approveTime" label="审核时间" width="200" />
        <el-table-column prop="approveStatus" label="审核结果" width="200">
          <template slot-scope="scope">
            <span v-if="scope.row.approveStatus == 2">
              <span style="color: #67c23a">通过</span>
            </span>
            <span v-else>
              <span style="color: #f56c6c">驳回</span>
            </span>
          </template>
        </el-table-column>
        <el-table-column prop="refName" label="工单编号" width="200" />
        <el-table-column prop="approver" label="审核人" width="200"> </el-table-column>
        <el-table-column prop="remark" label="审核意见" width="300" />
      </el-table>
    </el-dialog>

    <el-dialog
      :title="'选择'"
      :visible="dialogAddVisible"
      width="35%"
      @close="dialogAddVisible = false"
    >
      <el-form label-width="100px">
        <el-form-item label="请选择开通">
          <el-radio-group v-model="addType">
            <el-radio :label="1">项目产品</el-radio>
            <el-radio :label="2">集团产品</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button style="margin-right: 70px" @click="dialogAddVisible = false">取消</el-button>
        <el-button style="margin-right: 70px" type="primary" @click="gotoAdd">确认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import EmptyArea from "@/components/MP/empty";
import { uploadImg } from "@/utils/img";
import {
  getOrderItemPageList,
  updateOnLineStatus,
  getProdOrderItemListCount,
  confirmOnLine,
  confirmCheck,
  getOrderItemFileList
} from "@/api/order";
import { getProductBriList } from "@/api/product";
import { getMallBriList, getGroupBriList, getProjectBriList } from "@/api/service";
import config from "@/utils/config";
import { getAuditPageList } from "@/api/audit";
export default {
  components: { Pagination, EmptyArea },
  data() {
    return {
      searchData: {
        orderNo: "",
        orderItemNo: "",
        mallId: null,
        projectId: null,
        groupId: null,
        prodId: null,
        approveStatus: null,
        applyUser: "",
        applyStart: null,
        applyEnd: null,
        applyDate: null,
        onlineStatus: null,
        oederType: null,
        mallType: null,
        confirmStatus: null,
        checkStatus: null,
        contractNo: ""
      },
      mallBriList: [],
      groupBriList: [],
      projectBriList: [],
      prodBriList: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },

      dialogConfirmType: 1,
      dialogConfirmVisible: false,
      dialogConfirmTitle: "",
      confirmForm: {
        confirmTime: null,
        fileList: []
      },
      confirmFormRules: {
        fileList: [{ required: true, message: "请上传确认文件", trigger: "blur" }],
        confirmTime: [{ required: true, message: "请选择确认时间", trigger: "blur" }]
      },

      onlineRow: {},
      dialogAddVisible: false,
      addType: 1,

      dialogAuditVisible: false,
      auditHistoryTable: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false
      }
    };
  },
  created() {
    var orderNo = this.$route.query.orderNo;
    if (orderNo) {
      this.searchData.orderNo = orderNo;
    }
    var orderItemNo = this.$route.query.orderItemNo;
    if (orderItemNo) {
      this.searchData.orderItemNo = orderItemNo;
    }
    this.LoadSelectData();
    this.searchFuc();
  },
  methods: {
    //加载下拉框数据
    LoadSelectData() {
      //加载产品下拉数据
      getProductBriList({}).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.prodBriList = res.d.data;
        }
      });
      //加载项目下拉数据
      getMallBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.mallBriList = res.d.data;
        }
      });
      //加载集团下拉数据
      getGroupBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.groupBriList = res.d.data;
        }
      });
      //加载BI项目组下拉数据
      getProjectBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.projectBriList = res.d.data;
        }
      });
    },
    getApproveText(approveStatus) {
      switch (approveStatus) {
        case 0:
          return "未提交";
        case 1:
          return "销管审核";
        case 2:
          return "已通过";
        case 3:
          return "已驳回";
        default:
          return "";
      }
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    //主订单翻页
    paginationFuncOrder(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    clearSearchData() {
      this.searchData = {};
      this.searchFuc();
    },
    //查询主订单列表
    async getList() {
      this.table.listLoading = true;
      var req = {
        ...this.searchData,
        ...{ pageSize: this.table.pageSize, pageIndex: this.table.pageIndex }
      };
      if (req.applyDate != null) {
        req.applyStart = req.applyDate[0] + " 00:00:00";
        req.applyEnd = req.applyDate[1] + " 23:59:59";
      }
      var res = await getOrderItemPageList(req);
      if (res.m == 1 && res.d.bizCode == 1) {
        var orderList = res.d.data.data;
        for (let index = 0; index < orderList.length; index++) {
          const element = orderList[index];
          element.itemTable = {
            pageIndex: 1,
            pageSize: 5,
            total: 0,
            pageData: [],
            listLoading: false
          };
        }
        this.table.pageData = orderList;
        this.table.total = res.d.data.totalCount;
        this.expandRows = [];
      }
      this.table.listLoading = false;
    },
    getOrderItemRepeat(row) {
      this.searchData={}
      this.searchData.prodId = row.prodId;
      this.searchData.mallId = row.mallId > 0 ? row.mallId : null;
      this.searchData.groupId = row.groupId > 0 ? row.groupId : null;
      this.searchData.projectId = row.projectId > 0 ? row.projectId : null;
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    //打开选择开通事件对话框
   async showDilagConfirm(row, type) {
      if (row.id > 0) {
        this.onlineRow = row;
      } else {
        this.onlineRow = {};
      }
      switch (type) {
        case 1:
          this.dialogConfirmTitle = "开通";
          this.confirmForm.confirmTime = this.getNowFormat();
          break;
        case 2:
          this.dialogConfirmTitle = "上线";
          this.confirmForm.confirmTime = row.confirmTime;
          break;
        case 3:
          this.dialogConfirmTitle = "终验";
          this.confirmForm.confirmTime = row.checkTime;
          break;
      }
      this.dialogConfirmType = type;
      this.confirmForm.fileList = [];
      if (type != 1 && this.confirmForm.confirmTime != null) {
        var fileRes = await getOrderItemFileList({ orderItemId: row.id, bizType: type });
        if (fileRes.m=1 && fileRes.d.data.length) {
          this.confirmForm.fileList = fileRes.d.data;
        }
      }
      this.dialogConfirmVisible = true;
    },

    //确认开通
    async confirmOnLine() {
      var onlineIds = [];
      if (this.onlineRow.id > 0) {
        onlineIds = [this.onlineRow.id];
      }
      if (onlineIds.length == 0) {
        this.$message.error("请选择开通子订单");
        return;
      }

      var validated = false;
      this.$refs.confirmForm.validate(async val => {
        validated = val;
      });
      if (!validated) return;

      var req = {
        orderId: this.onlineRow.prodOrderId,
        orderItemIdList: onlineIds,
        onlineStatus: 1,
        onlineTime: this.confirmForm.confirmTime,
        isSingle:true,
        ...this.confirmForm
      };
      var res = {};
      switch (this.dialogConfirmType) {
        case 1:
          res = await updateOnLineStatus(req);
          break;
        case 2:
          res = await confirmOnLine(req);
          break;
        case 3:
          res = await confirmCheck(req);
          break;
      }
      if (res.m == 1 && res.d.bizCode == 1) {
        this.$message({
          message: "保存成功！",
          type: "success"
        });
        this.dialogConfirmVisible = false;
        this.dialogTableVisible = false;
        var that = this;
        setTimeout(async function () {
          await that.getList();
        }, 300);
      } else {
        this.$message.error("保存失败！");
      }
    },

    async changeFileHandle(data, datalist) {
      if (data.status == "ready") return;
      await uploadImg(data.raw).then(res => {
        if (res.err) {
          this.$message({
            type: "error",
            message: "不支持的文件类型!"
          });
          return;
        }
        if (!this.confirmForm.fileList) {
          this.confirmForm.fileList = [];
        }
        this.confirmForm.fileList.push({
          name: res.fileName + "." + res.fileType,
          url: res.fullPath
        });
      });
    },
    removeFileHandle(data, fileList) {
      this.confirmForm.fileList = fileList;
    },

    //打开审核历史弹窗
    showAuditDilag(row) {
      if (row) {
        this.auditHistoryTable.listLoading = true;
        var req = {
          refId: row.prodOrderId,
          bizType: 1,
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
    //打开开通选择弹窗
    showAddDilog() {
      this.dialogAddVisible = true;
    },
    //跳转到产品开通页
    gotoAdd() {
      this.$router.push({ name: "orderAdd", query: { addType: this.addType } });
    },
    // 导出excel
    async exportHandle() {
      var req = {
        ...this.searchData
      };
      if (req.applyDate != null) {
        req.applyStart = req.applyDate[0] + " 00:00:00";
        req.applyEnd = req.applyDate[1] + " 23:59:59";
      }

      let res = await getProdOrderItemListCount(req);
      let result = res.d || {};
      if (result.data > 1000) {
        this.$message.error("导出数据数量大于一千，请缩小查询范围");
        return;
      }

      location.href = `${config.pmsApi}/product/order/exportProdOrderItemList${this.obj2Param(req)}`;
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
    },
    getNowFormat() {
      var _this = this;
      let yyyy = new Date().getFullYear();
      let mm = new Date().getMonth() + 1;
      if (mm < 10) mm = "0" + mm;
      let dd = new Date().getDate();
      if (dd < 10) dd = "0" + dd;
      return yyyy + "-" + mm + "-" + dd + " 00:00:00";
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .el-table__expanded-cell[class*="cell"] {
  padding: 12px;
}
::v-deep .el-table__expand-icon {
  background: url("../../assets/icon-pluls.png") center center no-repeat;
  .el-icon-arrow-right {
    &::before {
      display: none;
    }
  }
}
::v-deep .el-table__expand-icon--expanded {
  transform: rotate(0deg);
  background: url("../../assets/icon-minus.png") center center no-repeat;
}
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>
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
                <el-form-item label="使用方式">
                  <el-select
                    v-model="searchData.orderType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择使用方式"
                  >
                    <el-option :value="2" label="付费"></el-option>
                    <el-option :value="1" label="试用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="申请人账号">
                  <el-input
                    v-model="searchData.applyUser"
                    placeholder="请输入申请人账号"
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
              <el-col :span="8">
                <el-form-item label="合同外赠送">
                  <el-select
                    v-model="searchData.feeType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="是"></el-option>
                    <el-option :value="0" label="否"></el-option>
                  </el-select>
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
          <el-button plain size="small" type="primary" @click="gotoItemList()"
            >产品订单管理</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            v-if="table.pageData.length"
            :data="table.pageData"
          >
            <el-table-column prop="orderNo" width="200" label="工单编号" />
            <el-table-column prop="createTime" width="160" label="申请时间" />
            <el-table-column prop="creater" width="160" label="申请人账号"> </el-table-column>
            <el-table-column prop="applicantName" width="160" label="申请人姓名"> </el-table-column>
            <el-table-column prop="orderType" label="使用方式">
              <template slot-scope="scope">
                <span v-if="scope.row.orderType == 1">试用</span>
                <span v-else>付费</span>
              </template>
            </el-table-column>
            <el-table-column prop="feeType" width="160" label="合同外赠送">
              <template slot-scope="scope">
                <span v-if="scope.row.feeType == 1">是</span>
                <span v-else>否</span>
              </template>
            </el-table-column>
            <el-table-column label="最后操作" width="400">
              <template slot-scope="scope">
                <div v-html="scope.row.updateTime + '；' + scope.row.updater" />
              </template>
            </el-table-column>
            <el-table-column prop="approveStatus" label="审核状态" width="100">
              <template slot-scope="scope">
                <div v-html="getApproveText(scope.row.approveStatus)" />
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200" fixed="right">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.approveStatus == 3 && checkPermission('UpdateOrder')"
                  @click="$router.push({ name: 'orderEdit', query: { orderId: scope.row.id } })"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="showDilagTable(scope.row, 1)"
                  v-if="
                    scope.row.approveStatus == 2 &&
                    scope.row.onLineCount > 0 &&
                    checkPermission('ConfirmOnline')
                  "
                  >确认开通</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.approveStatus == 1 && checkPermission('ApproveOrder')"
                  @click="$router.push({ name: 'orderApprove', query: { orderId: scope.row.id } })"
                  >审核</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.approveStatus == 2 && checkPermission('GetOrderInfo')"
                  @click="$router.push({ name: 'orderDetail', query: { orderId: scope.row.id } })"
                  >查看</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="
                    (scope.row.approveStatus == 1 ||
                      scope.row.approveStatus == 2 ||
                      scope.row.approveStatus == 3) &&
                    checkPermission('OrderAuditHistory')
                  "
                  @click="showAuditDilag(scope.row)"
                  >审核历史</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="$router.push({ name: 'itemlist', query: { orderNo: scope.row.orderNo } })"
                  >查看订单</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="showDilagTable(scope.row, 2)"
                  v-if="
                    scope.row.approveStatus == 2 &&
                    scope.row.confirmCount > 0 &&
                    checkPermission('OnlineConfirm')
                  "
                  >上线确认</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="showDilagTable(scope.row, 3)"
                  v-if="
                    scope.row.approveStatus == 2 &&
                    scope.row.checkCount > 0 &&
                    checkPermission('CheckConfirm')
                  "
                  >终验确认</el-button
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
      :visible.sync="dialogTableVisible"
      width="83.5%"
      @close="dialogTableVisible = false"
    >
      <el-table ref="dialogTable" :data="dialogTable.pageData" v-loading="dialogTable.listLoading">
        <el-table-column type="selection" :selectable="checkboxSelect" width="30" />
        <el-table-column prop="orderNo" label="订单编号" width="200" />
        <el-table-column prop="prodId" label="产品ID" width="80" />
        <el-table-column prop="prodName" label="产品名称" width="200" />
        <el-table-column prop="mallId" label="项目ID" width="80">
          <template slot-scope="scope">
            <div v-html="scope.row.mallId > 0 ? scope.row.mallId : '-'" />
          </template>
        </el-table-column>
        <el-table-column prop="mallName" label="项目名称" width="180" />
        <el-table-column prop="groupId" label="集团ID" width="80">
          <template slot-scope="scope">
            <div v-html="scope.row.groupId > 0 ? scope.row.groupId : '-'" />
          </template>
        </el-table-column>
        <el-table-column prop="groupName" label="集团名称" width="180" />
        <el-table-column prop="projectId" label="BI项目组ID" width="100">
          <template slot-scope="scope">
            <div v-html="scope.row.projectId > 0 ? scope.row.projectId : '-'" />
          </template>
        </el-table-column>
        <el-table-column prop="projectName" label="BI项目组名称" width="180" />
        <el-table-column
          key="onlineStatus"
          v-if="dialogConfirmType == 1"
          prop="onlineStatus"
          label="开通状态"
          width="80"
          fixed="right"
        >
          <template slot-scope="scope">
            <span v-if="scope.row.onlineStatus == 1">
              <span style="color: #00b46d">已开通</span>
            </span>
            <span v-else>
              <span style="color: #d75c89">未开通</span>
            </span>
          </template>
        </el-table-column>
        <el-table-column
          key="confirmStatus"
          v-if="dialogConfirmType == 2"
          prop="confirmStatus"
          label="上线状态"
          width="80"
          fixed="right"
        >
          <template slot-scope="scope">
            <span v-if="scope.row.confirmStatus == 1">
              <span style="color: #00b46d">已确认</span>
            </span>
            <span v-else>
              <span style="color: #d75c89">未确认</span>
            </span>
          </template>
        </el-table-column>
        <el-table-column
          key="checkStatus"
          v-if="dialogConfirmType == 3"
          prop="checkStatus"
          label="终验状态"
          width="80"
          fixed="right"
        >
          <template slot-scope="scope">
            <span v-if="scope.row.checkStatus == 1">
              <span style="color: #00b46d">已确认</span>
            </span>
            <span v-else>
              <span style="color: #d75c89">未确认</span>
            </span>
          </template>
        </el-table-column>
        <el-table-column
          key="onlineTime"
          v-if="dialogConfirmType == 1"
          prop="onlineTime"
          label="开通时间"
          width="165"
          fixed="right"
        />
        <el-table-column
          key="confirmTime"
          v-if="dialogConfirmType == 2"
          prop="confirmTime"
          label="确认时间"
          width="165"
          fixed="right"
        />
        <el-table-column
          key="checkTime"
          v-if="dialogConfirmType == 3"
          prop="checkTime"
          label="确认时间"
          width="165"
          fixed="right"
        />
      </el-table>
      <div class="mg-pagination-box">
        <pagination
          v-show="dialogTable.total > 0"
          :total="dialogTable.total"
          :page.sync="dialogTable.pageIndex"
          :limit.sync="dialogTable.pageSize"
          @pagination="paginationFuncDilog"
        />
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogTableVisible = false">取消</el-button>
        <el-button type="primary" @click="showDilagConfirm">下一步</el-button>
      </div>
    </el-dialog>
    <el-dialog
      :title="dialogConfirmTitle + '确认'"
      :visible="dialogConfirmVisible"
      width="40%"
      @close="dialogConfirmVisible = false"
    >
      <el-form label-width="200px" ref="confirmForm" :model="confirmForm" :rules="confirmFormRules">
        <el-form-item prop="confirmTime" :label="dialogConfirmTitle + '时间'">
          <el-date-picker
            type="datetime"
            value-format="yyyy-MM-dd HH:mm:ss"
            v-model="confirmForm.confirmTime"
            placeholder="选择日期"
            :disabled="dialogConfirmType == 1"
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
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import EmptyArea from "@/components/MP/empty";
import { uploadImg } from "@/utils/img";
import {
  getOrderPageList,
  getOrderItemPageList,
  updateOnLineStatus,
  confirmOnLine,
  confirmCheck
} from "@/api/order";
import { getAuditPageList } from "@/api/audit";
export default {
  components: { Pagination, EmptyArea },
  data() {
    return {
      searchData: {
        orderNo: "",
        approveStatus: null,
        orderType: null,
        feeType:null,
        applyUser: "",
        applyStart: null,
        applyEnd: null,
        applyDate: null
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false
      },
      selectRow: null,
      dialogTable: {
        pageIndex: 1,
        pageSize: 5,
        total: 0,
        pageData: [],
        listLoading: false
      },
      dialogTableVisible: false,
      //1-开通确认、2-上线确认、3-终验确认
      dialogConfirmType: 1,
      dialogConfirmTitle: "",
      dialogConfirmVisible: false,
      confirmForm: {
        confirmTime: null,
        fileList: []
      },
      confirmFormRules: {
        fileList: [{ required: true, message: "请上传确认文件", trigger: "blur" }],
        confirmTime: [{ required: true, message: "请选择确认时间", trigger: "blur" }]
      },

      //选中的子订单数据
      checkRowIds: [],
      checkAll: false,

      //开通弹窗
      dialogAddVisible: false,
      //选择开通类型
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
    this.searchFuc();
  },
  methods: {
    getApproveText(approveStatus) {
      switch (approveStatus) {
        case 0:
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
    //弹窗翻页
    paginationFuncDilog(e) {
      this.dialogTable.pageIndex = e.page;
      this.dialogTable.pageSize = e.limit;
      this.dialogTable.listLoading = true;
      this.getOrderItemList3();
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
      var res = await getOrderPageList(req);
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
      }
      this.table.listLoading = false;
    },

    //打开审核历史弹窗
    showAuditDilag(row) {
      if (row) {
        this.auditHistoryTable.listLoading = true;
        var req = {
          refId: row.id,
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

    //打开确认开通弹窗
    async showDilagTable(row, type) {
      if (row) {
        this.selectRow = row;
      } else {
        row = this.selectRow;
      }
      switch (type) {
        case 1:
          this.dialogConfirmTitle = "开通";
          break;
        case 2:
          this.dialogConfirmTitle = "上线";
          break;
        case 3:
          this.dialogConfirmTitle = "终验";
          break;
      }

      this.dialogTable.pageData = [];
      this.dialogTable.total = 0;
      this.dialogTableVisible = true;
      this.dialogConfirmType = type;
      await this.getOrderItemList3(row);
    },
    //查询子订单列表 - 弹窗调用
    async getOrderItemList3(row) {
      if (row) {
        this.selectRow = row;
      } else {
        row = this.selectRow;
      }
      var req = {
        prodOrderId: row.id,
        ...this.dialogTable
      }
      switch(this.dialogConfirmType){
        case 1:
          req.onlineStatus = 0;
          break;
        case 2:
          req.onlineStatus = 1;
          req.confirmStatus = 0;
          break;
        case 3:
          req.onlineStatus =1;
          req.checkStatus = 0;
          break;
      }
      var res = await getOrderItemPageList(req);
      if (res.m == 1 && res.d.bizCode == 1) {
        this.dialogTable.pageData = res.d.data.data;
        this.dialogTable.total = res.d.data.totalCount;
      }
      this.dialogTable.listLoading = false;
    },
    //CheckBox禁用启用
    checkboxSelect(row, rowIndex) {
      if (
        (this.dialogConfirmType == 1 && row.onlineStatus == 1) ||
        (this.dialogConfirmType == 2 && row.confirmStatus == 1) ||
        (this.dialogConfirmType == 3 && row.checkStatus == 1)
      ) {
        return false; // 禁用
      } else {
        return true; // 不禁用
      }
    },

    //打开选择开通时间对话框
    showDilagConfirm(row) {
      this.confirmForm.fileList = [];
      if (this.dialogConfirmType == 1) {
        this.confirmForm.confirmTime = this.getNowFormat();
      } else {
        this.confirmForm.confirmTime = null;
      }
      this.dialogConfirmVisible = true;
    },

    //确认开通
    async confirmOnLine() {
      var selectRows = this.$refs.dialogTable.selection;
      if (selectRows.length <= 0) {
        this.$message.error("请选择子订单");
        return;
      }
      var selectIds = selectRows.map(function (x) {
        return x.id;
      });
      var validated = false;
      this.$refs.confirmForm.validate(async val => {
        validated = val;
      });
      if (!validated) return;

      var req = {
        orderId: this.selectRow.id,
        orderItemIdList: selectIds,
        onlineStatus: 1,
        onlineTime: this.confirmForm.confirmTime,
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

    //打开开通选择弹窗
    showAddDilog() {
      this.dialogAddVisible = true;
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

    //跳转到产品开通页
    gotoAdd() {
      this.$router.push({ name: "orderAdd", query: { addType: this.addType } });
    },
    gotoItemList() {
      this.$router.push({ name: "itemlist" });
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
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="130px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="子订单编号">
                  <el-input v-model="searchData.orderNo" placeholder="请输入" clearable></el-input>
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
                    <el-option :value="0" label="无需审核"></el-option>
                    <el-option :value="1" label="待审核"></el-option>
                    <el-option :value="2" label="已通过"></el-option>
                    <el-option :value="3" label="已驳回"></el-option>
                    <el-option :value="4" label="已作废"></el-option>
                    <el-option :value="5" label="计划中"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="使用方式">
                  <el-select
                    v-model="searchData.useType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="试用"></el-option>
                    <el-option :value="2" label="付费"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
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
                    />
                  </el-select>
                </el-form-item>
              </el-col>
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
                      :label="item.prodName"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="申请人">
                  <el-input
                    v-model="searchData.applyUser"
                    placeholder="请输入"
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
                <el-form-item label="延期原因分类">
                  <el-select
                    v-model="searchData.delayReasonId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择延期原因分类"
                    filterable
                  >
                    <el-option
                      v-for="item in delayReasonList"
                      :key="item.code"
                      :label="item.name"
                      :value="Number(item.code)"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="操作类型">
                  <el-select
                    v-model="searchData.actionType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="0" label="试用"></el-option>
                    <el-option :value="3" label="试用续订"></el-option>
                    <el-option :value="12" label="赠送"></el-option>
                    <el-option :value="1" label="开通"></el-option>
                    <el-option :value="4" label="续保"></el-option>
                    <el-option :value="2" label="调整时间"></el-option>
                    <el-option :value="5" label="维保延期"></el-option>
                    <el-option :value="6" label="启用"></el-option>
                    <el-option :value="7" label="停用"></el-option>
                    <el-option :value="8" label="紧急延期"></el-option>
                    <el-option :value="9" label="待维保确认"></el-option>
                    <el-option :value="10" label="维保计划生效"></el-option>
                    <el-option :value="11" label="维保计划延期"></el-option>
                  </el-select>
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
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="维保合同编号">
                  <el-input
                    v-model="searchData.contractNo"
                    placeholder="请输入"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="使用环境">
                  <el-select
                    v-model="searchData.mallType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="2" label="测试"></el-option>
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
          <el-button plain size="small" type="primary" @click="exportHandle">导出</el-button>
        </div>

        <div class="mg-result-box">
          <el-table
            stripe
            v-loading="table.listLoading"
            :data="table.pageData"
            v-if="table.pageData.length"
          >
            <el-table-column prop="orderNo" label="子订单编号" width="200" />
            <el-table-column prop="prodId" label="产品ID" width="100" />
            <el-table-column prop="prodName" label="产品名称" width="150" />
            <el-table-column prop="useType" label="使用方式" width="150">
              <template slot-scope="scope">
                <span v-if="scope.row.useType == 1">试用</span>
                <span v-if="scope.row.useType == 2">付费</span>
              </template>
            </el-table-column>
            <el-table-column prop="feeType" label="合同外赠送" width="120">
              <template slot-scope="scope">
                <div v-html="scope.row.feeType == 0 ? '否' : '是'" />
              </template>
            </el-table-column>
            <el-table-column prop="mallId" label="项目ID" width="100">
              <template slot-scope="scope">
                <div v-html="scope.row.mallId > 0 ? scope.row.mallId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="mallName" label="项目名称" width="200" />
            <el-table-column prop="groupId" label="集团ID" width="100">
              <template slot-scope="scope">
                <div v-html="scope.row.groupId > 0 ? scope.row.groupId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="groupName" label="集团名称" width="200" />
            <el-table-column prop="projectId" label="BI项目组ID" width="100">
              <template slot-scope="scope">
                <div v-html="scope.row.projectId > 0 ? scope.row.projectId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="projectName" label="BI项目组名称" width="200" />
            <el-table-column prop="creater" label="申请人" width="150" />
            <el-table-column prop="createTime" label="申请时间" width="150" />
            <el-table-column label="申请维保时段" width="300">
              <template slot-scope="scope">
                <div v-html="scope.row.startTime + '~' + getEndTimeView(scope.row.endTime)" />
              </template>
            </el-table-column>
            <el-table-column prop="actionType" label="操作类型" width="150">
              <template slot-scope="scope">
                <span v-if="scope.row.actionType == 0">试用</span>
                <span v-if="scope.row.actionType == 3">试用续订</span>
                <span v-if="scope.row.actionType == 12">赠送</span>
                <span v-if="scope.row.actionType == 1">开通</span>
                <span v-if="scope.row.actionType == 2">调整时间</span>
                <span v-if="scope.row.actionType == 4">续保</span>
                <span v-if="scope.row.actionType == 5">延期</span>
                <span v-if="scope.row.actionType == 6">启用</span>
                <span v-if="scope.row.actionType == 7">停用</span>
                <span v-if="scope.row.actionType == 8">紧急延期</span>
                <span v-if="scope.row.actionType == 9">待维保确认</span>
                <span v-if="scope.row.actionType == 10">维保计划生效</span>
                <span v-if="scope.row.actionType == 11">维保计划延期</span>
              </template>
            </el-table-column>
            <el-table-column prop="remark" label="操作备注" width="300" />
            <el-table-column prop="contractDays" label="使用周期" width="150">
              <template slot-scope="scope">
                <span v-if="scope.row.contractDays > 0"> {{ scope.row.contractDays }} 天 </span>
                <span v-else> - </span>
              </template>
            </el-table-column>
            <el-table-column prop="amount" label="付费金额" width="150">
              <template slot-scope="scope">
                <div v-html="scope.row.amount > 0 ? scope.row.amount + ' 元' : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="contractNo" label="合同编号" width="150" />
            <el-table-column prop="approver" label="审核人" width="150" />
            <el-table-column prop="approveTime" label="审核时间" width="150" />
            <el-table-column prop="approveStatus" label="审核状态" width="150">
              <template slot-scope="scope">
                <span v-if="scope.row.approveStatus == 0">无需审核</span>
                <span v-if="scope.row.approveStatus == 1">待审核</span>
                <span v-if="scope.row.approveStatus == 2">已通过</span>
                <span v-if="scope.row.approveStatus == 3">已驳回</span>
                <span v-if="scope.row.approveStatus == 4">已作废</span>
                <span v-if="scope.row.approveStatus == 5">计划中</span>
              </template>
            </el-table-column>
            <el-table-column prop="approveRemark" label="审核备注" width="150" />
            <el-table-column
              prop="delayReasons"
              label="延期原因"
              width="150"
              show-overflow-tooltip
            />
            <el-table-column label="操作" width="200" fixed="right">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.approveStatus == 1 && checkPermission('ApproveMaint')"
                  @click="$router.push({ name: 'approve', query: { id: scope.row.id } })"
                  >审核</el-button
                >

                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.feeType == 0 &&
                    scope.row.useType == 2 &&
                    (scope.row.actionType == 1 ||
                      scope.row.actionType == 2 ||
                      scope.row.actionType == 4) &&
                    (scope.row.approveStatus == 0 ||
                      scope.row.approveStatus == 2 ||
                      scope.row.approveStatus == 5) &&
                    checkPermission('MaintPlanAdd')
                  "
                  @click="$router.push({ name: 'maintPlanAdd', query: { orderId: scope.row.id } })"
                  >新建维保计划</el-button
                >

                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.feeType == 0 &&
                    scope.row.useType == 2 &&
                    (scope.row.actionType == 1 ||
                      scope.row.actionType == 2 ||
                      scope.row.actionType == 4) &&
                    (scope.row.approveStatus == 0 ||
                      scope.row.approveStatus == 2 ||
                      scope.row.approveStatus == 5) &&
                    checkPermission('MaintPlanAdd')
                  "
                  @click="showUpdateOrderTimeDilag(scope.row)"
                  >调整维保时段</el-button
                >

                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.feeType == 0 &&
                    scope.row.useType == 2 &&
                    (scope.row.actionType == 1 ||
                      scope.row.actionType == 2 ||
                      scope.row.actionType == 4) &&
                    (scope.row.approveStatus == 0 ||
                      scope.row.approveStatus == 2 ||
                      scope.row.approveStatus == 5) &&
                    checkPermission('EditContractTime')
                  "
                  @click="showUpdateContractTimeDilag(scope.row)"
                  >双签日期</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
    <UpdateOrderTimeDilag
      ref="UpdateOrderTimeDilag"
      :visible.sync="dialogUpdateOrderTimeVisable"
    ></UpdateOrderTimeDilag>
    <UpdateContractTimeDilag
      ref="UpdateContractTimeDilag"
      :visible.sync="dialogUpdateContractTimeVisable"
    ></UpdateContractTimeDilag>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import EmptyArea from "@/components/MP/empty";
import UpdateOrderTimeDilag from "./components/updateOrderTime";
import UpdateContractTimeDilag from "./components/updateContractTime";
import { getMaintOrderPageList, getExportMaintOrderListCount } from "@/api/maintorder";
import { getMallBriList, getGroupBriList, getProjectBriList, getBasicData } from "@/api/service";
import { getProductBriList } from "@/api/product";
import config from "@/utils/config";
export default {
  components: { Pagination, EmptyArea, UpdateOrderTimeDilag, UpdateContractTimeDilag },
  data() {
    return {
      searchData: {},
      mallBriList: [],
      groupBriList: [],
      projectBriList: [],
      prodBriList: [],
      signAreaList: [],
      optAreaList: [],
      delayReasonList: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false
      },

      dialogUpdateOrderTimeVisable: false,
      dialogUpdateContractTimeVisable: false
    };
  },
  created() {
    this.maintId = this.$route.query.maintId;
    this.LoadSelectData();
    this.getList();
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
      // 加载项目下拉数据
      getProjectBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.projectBriList = res.d.data;
        }
      });
      // 加载延期原因分类数据
      getBasicData({ code: 24 }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.delayReasonList = res.d.data;
        }
      });
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    clearSearchData() {
      this.searchData = {};
      this.table.listLoading = true;
      this.searchFuc();
    },
    async getList() {
      var req = {
        ...this.searchData,
        ...{ maintId: this.maintId, pageSize: this.table.pageSize, pageIndex: this.table.pageIndex }
      };
      if (this.searchData.applyDate != null) {
        req.applyStart = this.searchData.applyDate[0];
        req.applyEnd = this.searchData.applyDate[1];
      }
      await getMaintOrderPageList(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.table.pageData = res.d.data.data;
          this.table.total = res.d.data.totalCount;
        }
      });
      this.table.listLoading = false;
    },

    //打开调整维保时间弹窗
    showUpdateOrderTimeDilag(row) {
      this.dialogUpdateOrderTimeVisable = true;
      this.$refs.UpdateOrderTimeDilag.onOpen(row);
    },

    //打开调整双签日期弹窗
    showUpdateContractTimeDilag(row) {
      this.dialogUpdateContractTimeVisable = true;
      this.$refs.UpdateContractTimeDilag.onOpen(row);
    },

    // 导出excel
    async exportHandle() {
      var req = {
        ...this.searchData,
        ...{ maintId: this.maintId }
      };

      if (this.searchData.applyDate != null) {
        req.applyStart = this.searchData.applyDate[0];
        req.applyEnd = this.searchData.applyDate[1];
      }

      let res = await getExportMaintOrderListCount(req);
      let result = res.d || {};
      if (result.data > 1000) {
        this.$message.error("导出数据数量大于一千，请缩小查询范围");
        return;
      }

      location.href = `${config.pmsApi}/maint/order/exportMaintOrderList${this.obj2Param(req)}`;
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
    ///获取结束时间的显示文案
    getEndTimeView(endTime) {
      var time = new Date(endTime);
      var compareTime = new Date("2099-12-31 23:59:59");
      if (time >= compareTime) {
        return "";
      }
      return endTime;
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
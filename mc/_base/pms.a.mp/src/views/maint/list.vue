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
                <el-form-item label="订单编号">
                  <el-input
                    v-model="searchData.orderNo"
                    placeholder="请输入订单编号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目状态">
                  <el-select
                    v-model="searchData.mallStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="正常"></el-option>
                    <el-option :value="0" label="冻结"></el-option>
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
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="客户主责区域">
                  <el-select
                    v-model="searchData.signAreaId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    filterable
                  >
                    <el-option
                      v-for="item in signAreaList"
                      :key="item.code"
                      :label="item.name"
                      :value="item.code"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="运营区域">
                  <el-select
                    v-model="searchData.optAreaId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    filterable
                  >
                    <el-option
                      v-for="item in optAreaList"
                      :key="item.code"
                      :label="item.name"
                      :value="item.code"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="产品使用状态">
                  <el-select
                    v-model="searchData.prodStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="0" label="未开始"></el-option>
                    <el-option :value="1" label="已启用"></el-option>
                    <el-option :value="2" label="已过期"></el-option>
                    <el-option :value="3" label="已停用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="维保状态">
                  <el-select
                    v-model="searchData.maintStatus"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option :value="0" label="待确认"></el-option>
                    <el-option :value="1" label="正常"></el-option>
                    <el-option :value="2" label="即将到期"></el-option>
                    <el-option :value="3" label="已延期"></el-option>
                    <el-option :value="4" label="已过期"></el-option>
                    <el-option :value="5" label="已停用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="紧急延期">
                  <el-select
                    v-model="searchData.operateFlag"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option :value="1" label="是"></el-option>
                    <el-option :value="0" label="否"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="当前生效时段">
                  <el-date-picker
                    v-model="searchData.effectTime"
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
                <el-form-item label="当前使用方式">
                  <el-select
                    v-model="searchData.useType"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option :value="2" label="付费"></el-option>
                    <el-option :value="1" label="试用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="使用环境">
                  <el-select
                    v-model="searchData.mallEntType"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="2" label="测试"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="是否合同外赠送">
                  <el-select
                    v-model="searchData.feeType"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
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
            plain
            size="small"
            type="primary"
            @click="$router.push({ name: 'maintOrderList' })"
            v-if="checkPermission('GetMaintOrderList')"
            >维保明细</el-button
          >
          <el-button
            plain
            size="small"
            type="danger"
            @click="$router.push({ name: 'maintPlanList' })"
            v-if="checkPermission('MaintPlanList')"
            >维保计划</el-button
          >
          <el-button
            v-if="checkPermission('BatchApplyMaint')"
            plain
            size="small"
            type="primary"
            @click="$router.push({ name: 'batchApply' })"
            >批量续保</el-button
          >
          <!-- <el-button
            v-if="checkPermission('DelayMaint')"
            plain
            size="small"
            type="primary"
            @click="$router.push({ name: 'batchDelay' })"
            >批量延期</el-button
          > -->
          <el-button
            v-if="checkPermission('ConfirmMaint')"
            plain
            size="small"
            type="primary"
            @click="$router.push({ name: 'batchConfirm' })"
            >批量维保确认</el-button
          >
          <!-- <el-button
            v-if="checkPermission('BatchApproveMaint')"
            plain
            size="small"
            type="primary"
            @click="$router.push({ name: 'maintBatchList' })"
            >批量审核</el-button
          > -->
          <el-button plain size="small" type="primary" @click="exportHandle">导出</el-button>
        </div>

        <div class="mg-result-box">
          <el-table
            stripe
            v-loading="table.listLoading"
            :data="table.pageData"
            v-if="table.pageData.length"
          >
            <el-table-column prop="orderNo" label="订单编号" width="220" />
            <el-table-column prop="prodId" label="产品ID" width="100" />
            <el-table-column prop="prodId" label="产品名称" width="200">
              <template slot-scope="scope">
                <span>{{ getProdName(scope.row.prodId) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="mallId" label="项目ID" width="100">
              <template slot-scope="scope">
                <div v-html="scope.row.mallId > 0 ? scope.row.mallId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="mallName" label="项目名称" width="260" />
            <el-table-column prop="mallStatus" label="项目状态" width="150">
              <template slot-scope="scope">
                <span v-if="scope.row.mallStatus == 1">正常</span>
                <span v-if="scope.row.mallStatus == 0">冻结</span>
                <span v-if="scope.row.mallStatus == null">-</span>
              </template>
            </el-table-column>
            <el-table-column label="当前生效时段" width="300">
              <template slot-scope="scope">
                <div
                  v-if="scope.row.prodStatus == 1 && scope.row.maintStatus != 6"
                  v-html="scope.row.startTime + '~' + getEndTimeView(scope.row.endTime)"
                />
                <div v-if="scope.row.maintStatus == 6" v-html="scope.row.startTime + '~'" />
              </template>
            </el-table-column>
            <el-table-column prop="maintTime" label="维保时段" width="300" show-overflow-tooltip>
              <template slot-scope="scope">
                <el-popover
                  v-if="scope.row.planOrderList && scope.row.planOrderList.length > 0"
                  placement="top"
                  width="100%"
                  trigger="hover"
                >
                  <p class="tipck" v-for="(item, i) in scope.row.planOrderList" :key="i">
                    {{ item.startTime + "~" + item.endTime }}
                  </p>
                  <span slot="reference"
                    >{{ scope.row.planOrderList[0].startTime }}~{{
                      scope.row.planOrderList[0].endTime
                    }}</span
                  >
                </el-popover>
              </template>
            </el-table-column>
            <el-table-column prop="firstTime" label="上线时间" width="150">
              <template slot-scope="scope">
                <span v-if="scope.row.firstTime">{{ scope.row.firstTime }}</span>
                <span v-else>-</span>
              </template>
            </el-table-column>
            <el-table-column prop="prodStatus" label="产品使用状态" width="150">
              <template slot-scope="scope">
                <span v-if="scope.row.prodStatus == 0">未开始</span>
                <span v-if="scope.row.prodStatus == 1">已启用</span>
                <span v-if="scope.row.prodStatus == 2">已过期</span>
                <span v-if="scope.row.prodStatus == 3">已停用</span>
              </template>
            </el-table-column>
            <el-table-column prop="maintStatus" label="维保状态" width="100">
              <template slot-scope="scope">
                <span v-if="scope.row.maintStatus == 0">未开始</span>
                <span v-if="scope.row.maintStatus == 1">正常</span>
                <span v-if="scope.row.maintStatus == 2">即将到期</span>
                <span v-if="scope.row.maintStatus == 3">已延期</span>
                <span v-if="scope.row.maintStatus == 4">已过期</span>
                <span v-if="scope.row.maintStatus == 5">已停用</span>
              </template>
            </el-table-column>
            <el-table-column prop="useType" label="当前使用方式" width="150">
              <template slot-scope="scope">
                <span v-if="scope.row.useType == 1">试用</span>
                <span v-else>付费</span>
              </template>
            </el-table-column>
            <el-table-column prop="feeType" label="合同外赠送" width="120">
              <template slot-scope="scope">
                <div v-html="scope.row.feeType == 0 ? '否' : '是'" />
              </template>
            </el-table-column>
            <el-table-column prop="signArea" label="客户主责区域" width="100">
              <template slot-scope="scope">
                <span>{{ getAreaName(scope.row.signAreaId) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="optArea" label="运营区域" width="100">
              <template slot-scope="scope">
                <span>{{ getAreaName(scope.row.optAreaId) }}</span>
              </template>
            </el-table-column>

            <el-table-column prop="mallCity" label="城市" width="150" />
            <el-table-column prop="groupId" label="集团ID" width="100">
              <template slot-scope="scope">
                <div v-html="scope.row.groupId > 0 ? scope.row.groupId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="groupName" label="集团名称" width="260" />
            <el-table-column prop="projectId" label="BI项目组ID" width="100">
              <template slot-scope="scope">
                <div v-html="scope.row.projectId > 0 ? scope.row.projectId : '-'" />
              </template>
            </el-table-column>
            <el-table-column prop="projectName" label="BI项目组名称" width="260" />
            <el-table-column prop="signType" label="签约类型" width="150">
              <template slot-scope="scope">
                <span v-if="scope.row.signType == 0 || scope.row.useType == 1">-</span>
                <span v-if="scope.row.signType == 1 && scope.row.useType == 2">双签</span>
                <span v-if="scope.row.signType == 2 && scope.row.useType == 2">无合同</span>
                <span v-if="scope.row.signType == 3 && scope.row.useType == 2">无收入</span>
              </template>
            </el-table-column>
            <el-table-column prop="projectManager" label="项目经理" width="150" />
            <el-table-column prop="custManager" label="运营经理" width="150" />
            <el-table-column prop="managerName" label="客户负责人" width="150" />
            <el-table-column prop="managerPhone" label="负责人电话" width="150" />
            <el-table-column prop="managerEmail" label="负责人邮箱" width="200" />
            <el-table-column prop="alertDays" label="维保到期预警" width="150" />
            <el-table-column prop="operateFlag" label="紧急延期" width="100">
              <template slot-scope="scope">
                <div v-html="scope.row.operateFlag == 1 ? '是' : '否'" />
              </template>
            </el-table-column>
            <el-table-column label="操作" width="300" fixed="right">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.useType == 1"
                  @click="showRenewFreeDilag(scope.row)"
                  >试用延期</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="
                    (scope.row.maintStatus == 1 ||
                      scope.row.maintStatus == 2 ||
                      scope.row.maintStatus == 3) &&
                      checkPermission('DisableMaint')
                  "
                  @click="showUpdateEnableDilag(scope.row)"
                  >停用</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.maintStatus == 5"
                  @click="showUpdateEnableDilag(scope.row)"
                  >启用</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.useType == 1 || scope.row.feeType == 1"
                  @click="$router.push({ name: 'orderAdd', query: { addType: 1 } })"
                  >开通付费</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.useType == 2 &&
                      scope.row.feeType == 0 &&
                      scope.row.maintStatus == 0 &&
                      checkPermission('ConfirmMaint')
                  "
                  @click="showMaintConfirmDilag(scope.row)"
                  >维保确认</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.useType == 2 &&
                      scope.row.maintStatus != 0 &&
                      checkPermission('UpdateAlertDays')
                  "
                  @click="showUpdateDilag(scope.row)"
                  >调整预警</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.useType == 2 &&
                      scope.row.maintStatus != 0 &&
                      checkPermission('RenewMaint')
                  "
                  @click="showRenewFeeDilag(scope.row)"
                  >申请续保</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.useType == 2 &&
                      scope.row.maintStatus != 0 &&
                      !(scope.row.planCount > 0) &&
                      checkPermission('DelayMaint')
                  "
                  @click="showDelayDilag(scope.row)"
                  >申请延期</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.useType == 2 &&
                      !(scope.row.planCount > 0) &&
                      checkPermission('UpdateMaintTime')
                  "
                  @click="showUpdateTimeDilag(scope.row)"
                  >调整维保时间</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.useType == 1 && checkPermission('UpdateMaintTime')"
                  @click="showUpdateTimeDilag(scope.row)"
                  >调整时间</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="
                    $router.push({ name: 'maintOrderList', query: { maintId: scope.row.id } })
                  "
                  v-if="checkPermission('GetMaintOrderList')"
                  >维保明细</el-button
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
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>

    <MaintConfirmDilag
      ref="MaintConfirmDilag"
      :visible.sync="dialogMaintConfirmVisable"
    ></MaintConfirmDilag>

    <RenewFreeDilag ref="RenewFreeDilag" :visible.sync="dialogRenewFreeVisable"></RenewFreeDilag>

    <RenewFeeDilag ref="RenewFeeDilag" :visible.sync="dialogRenewFeeVisable"></RenewFeeDilag>

    <UpdateDilag ref="UpdateDilag" :visible.sync="dialogUpdateVisable"></UpdateDilag>

    <UpdateEnableDilag
      ref="UpdateEnableDilag"
      :visible.sync="dialogUpdateEnableVisable"
    ></UpdateEnableDilag>

    <DelayDilag ref="DelayDilag" :visible.sync="dialogDelayVisable"></DelayDilag>

    <UpdateTimeDilag
      ref="UpdateTimeDilag"
      :visible.sync="dialogUpdateTimeVisable"
    ></UpdateTimeDilag>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import EmptyArea from "@/components/MP/empty";
import RenewFreeDilag from "./components/renewFree";
import MaintConfirmDilag from "./components/maintConfirm";
import UpdateDilag from "./components/update";
import UpdateEnableDilag from "./components/updateEnable";
import RenewFeeDilag from "./components/renewFee";
import DelayDilag from "./components/delay";
import UpdateTimeDilag from "./components/updateTime";

import { getMaintPageList, getExportMaintListCount } from "@/api/maint";
import { getMallBriList, getGroupBriList, getProjectBriList, getBasicData } from "@/api/service";
import { getProductBriList } from "@/api/product";
import config from "@/utils/config";
export default {
  components: {
    Pagination,
    EmptyArea,
    MaintConfirmDilag,
    RenewFreeDilag,
    RenewFeeDilag,
    UpdateDilag,
    UpdateEnableDilag,
    DelayDilag,
    UpdateTimeDilag
  },
  data() {
    return {
      searchData: {
        mallId: null,
        groupId: null,
        projectId: null,
        prodId: null
      },

      mallBriList: [],
      groupBriList: [],
      projectBriList: [],
      prodBriList: [],
      signAreaList: [],
      optAreaList: [],

      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },

      dialogMaintConfirmVisable: false,
      dialogRenewFreeVisable: false,
      dialogRenewFeeVisable: false,
      dialogUpdateVisable: false,
      dialogUpdateEnableVisable: false,
      dialogDelayVisable: false,
      dialogUpdateTimeVisable: false
    };
  },
  created() {
    //this.LoadSelectData();
    //this.getList();
  },
  async mounted() {
    await this.LoadSelectData();
    var mid = this.$route.query.mid;
    if (mid) {
      this.searchData.mallId = mid;
    }
    var gid = this.$route.query.gid;
    if (gid) {
      this.searchData.groupId = gid;
    }
    var pjId = this.$route.query.pjId;
    if (pjId) {
      this.searchData.projectId = pjId;
    }
    var pid = this.$route.query.pid;
    if (pid) {
      this.searchData.prodId = pid;
    }
    await this.getList();
  },
  methods: {
    //加载下拉框数据
    async LoadSelectData() {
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
      //加载区域
      getBasicData({ code: 1 }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.signAreaList = res.d.data;
          this.optAreaList = res.d.data;
        }
      });
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    paginationFunc(e) {
      this.table.listLoading = true;
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    },
    clearSearchData() {
      this.searchData = {};
      this.searchFuc();
    },
    async getList() {
      this.table.listLoading = true;
      var req = {
        ...this.searchData,
        ...{ pageSize: this.table.pageSize, pageIndex: this.table.pageIndex }
      };
      if (this.searchData.effectTime != null) {
        req.effectStart = this.searchData.effectTime[0] + " 0:00:00";
        req.effectEnd = this.searchData.effectTime[1] + " 23:59:59";
      }
      await getMaintPageList(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.table.pageData = res.d.data.data;
          this.table.total = res.d.data.totalCount;
        }
      });
      this.table.listLoading = false;
    },

    //打开维保确认弹窗
    showMaintConfirmDilag(row) {
      this.dialogMaintConfirmVisable = true;
      this.$refs.MaintConfirmDilag.onOpen(row);
    },
    //打开试用续订弹窗
    showRenewFreeDilag(row) {
      this.dialogRenewFreeVisable = true;
      this.$refs.RenewFreeDilag.onOpen(row);
    },
    //打开付费续保弹窗
    showRenewFeeDilag(row) {
      this.dialogRenewFeeVisable = true;
      this.$refs.RenewFeeDilag.onOpen(row);
    },
    //打开编辑弹窗
    showUpdateDilag(row) {
      this.dialogUpdateVisable = true;
      this.$refs.UpdateDilag.onOpen(row);
    },
    //打开启用禁用弹窗
    showUpdateEnableDilag(row) {
      this.dialogUpdateEnableVisable = true;
      this.$refs.UpdateEnableDilag.onOpen(row);
    },
    //打开紧急延期弹窗
    showDelayDilag(row) {
      this.dialogDelayVisable = true;
      this.$refs.DelayDilag.onOpen(row);
    },
    //打开调整维保时间弹窗
    showUpdateTimeDilag(row) {
      this.dialogUpdateTimeVisable = true;
      this.$refs.UpdateTimeDilag.onOpen(row);
    },
    getProdName(prodId) {
      var pord = this.prodBriList.filter(obj => {
        return obj.id == prodId;
      });
      if (pord.length > 0) {
        return pord[0].prodName;
      } else {
        return "";
      }
    },
    getAreaName(areaId) {
      var area = this.signAreaList.filter(obj => {
        return obj.code == areaId;
      });
      if (area != null && area.length > 0) {
        return area[0].name;
      }
    },
    // 导出excel
    async exportHandle() {
      var req = {
        ...this.searchData
      };
      if (this.searchData.effectTime != null) {
        req.effectStart = this.searchData.effectTime[0] + " 0:00:00";
        req.effectEnd = this.searchData.effectTime[1] + " 23:59:59";
      }

      let res = await getExportMaintListCount(req);
      let result = res.d || {};
      if (result.data > 1000) {
        this.$message.error("导出数据数量大于一千，请缩小查询范围");
        return;
      }

      location.href = `${config.pmsApi}/maint/exportMaintList${this.obj2Param(req)}`;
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
        return "待维保确认";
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

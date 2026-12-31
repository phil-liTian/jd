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
            </el-row>
            <el-row :gutter="24">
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
                <el-form-item label="运营经理">
                  <el-input
                    v-model="searchData.custManager"
                    placeholder="请输入"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="是否流失">
                  <el-select
                    v-model="searchData.lossStatus"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option :value="1" label="未流失"></el-option>
                    <el-option :value="2" label="已流失"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="后台到期时间">
                  <el-date-picker
                    v-model="searchData.expiredTime"
                    type="daterange"
                    range-separator="至"
                    style="width: 100%"
                    value-format="yyyy-MM-dd"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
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
                <el-form-item label="计划状态">
                  <el-select
                    v-model="searchData.planStatus"
                    clearable
                    placeholder="请选择"
                    style="width: 100%"
                  >
                    <el-option :value="0" label="待生效"></el-option>
                    <el-option :value="1" label="已生效"></el-option>
                    <el-option :value="2" label="已过期"></el-option>
                    <el-option :value="3" label="已延期"></el-option>
                    <el-option :value="4" label="已回款"></el-option>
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
            v-if="checkPermission('MaintPlanDelay')"
            @click="$router.push({ name: 'maintPlanBatchDelay' })"
            >批量延期</el-button
          >
          <el-button
            plain
            size="small"
            type="primary"
            v-if="checkPermission('MaintPlanList')"
            @click="exportHandle"
            >导出</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            stripe
            v-loading="table.listLoading"
            :data="table.pageData"
            v-if="table.pageData.length"
          >
            <el-table-column label="项目信息" align="center" label-class-name="first-col">
              <el-table-column prop="orderNo" label="订单编号" width="220" />
              <el-table-column prop="mallId" label="项目ID" width="100">
                <template slot-scope="scope">
                  <div v-html="scope.row.mallId > 0 ? scope.row.mallId : '-'" />
                </template>
              </el-table-column>
              <el-table-column prop="mallName" label="项目名称" width="260" />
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

              <el-table-column prop="optArea" label="运营区域" width="100">
                <template slot-scope="scope">
                  <span>{{ getAreaName(scope.row.optAreaId) }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="optAreaCity" label="运营片区" width="100">
                <template slot-scope="scope">
                  <span>{{ getAreaCityName(scope.row.signAreaId) }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="custManager" label="运营经理" width="150" />
              <el-table-column prop="lossStatus" label="是否流失" width="150">
                <template slot-scope="scope">
                  <span v-if="scope.row.lossStatus == 1">未流失</span>
                  <span v-if="scope.row.lossStatus == 2">已流失</span>
                </template>
              </el-table-column>
              <el-table-column prop="prodName" label="维保产品" width="200">
                <template slot-scope="scope">
                  <span>{{ getProdName(scope.row.prodId) }}</span>
                </template>
              </el-table-column>
            </el-table-column>
            <el-table-column label="合同信息" align="center" label-class-name="second-col">
              <el-table-column prop="contractNo" label="合同编号" width="160" />
              <el-table-column prop="planNo" label="维保计划编号" width="200" />
              <el-table-column prop="firstTime" label="首次上线时间" width="160" />
              <el-table-column prop="contractTime" label="双签日期" width="160" />
              <el-table-column prop="orderStartTime" label="维保开始时间" width="160" />
              <el-table-column prop="orderEndTime" label="维保结束时间" width="160" />
              <el-table-column prop="startTime" label="计划开始时间" width="160" />
              <el-table-column prop="endTime" label="计划结束时间" width="160" />
              <el-table-column prop="planAmountTime" label="应缴时间" width="160" />
              <el-table-column prop="planAmount" label="应缴费用" width="150">
                <template slot-scope="scope">
                  <span>{{ parseFloat(scope.row.planAmount).toFixed(2) }} 元</span>
                </template>
              </el-table-column>
            </el-table-column>
            <el-table-column label="回款信息" align="center" label-class-name="third-col">
              <el-table-column prop="payAmount" label="实缴费用" width="160">
                <template slot-scope="scope">
                  <span v-if="scope.row.payAmount"
                    >{{ parseFloat(scope.row.payAmount).toFixed(2) }} 元</span
                  >
                </template>
              </el-table-column>

              <el-table-column prop="payAmountTime" label="实缴时间" width="160" />
              <el-table-column prop="" label="剩余待缴费用" width="150">
                <template slot-scope="scope">
                  <span>{{ getRestAmoount(scope.row.planAmount, scope.row.payAmount) }}</span>
                </template>
              </el-table-column>
            </el-table-column>
            <el-table-column prop="" label="逾期时长" width="150">
              <template slot-scope="scope">
                <span>{{ getExpiredDays(scope.row.planAmountTime, scope.row.payAmountTime) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="expiredTime" label="后台到期时间" width="160" />
            <el-table-column prop="planStatus" label="维保计划状态" width="150">
              <template slot-scope="scope">
                <span v-if="scope.row.planStatus == 0">待生效</span>
                <span v-if="scope.row.planStatus == 1">已生效</span>
                <span v-if="scope.row.planStatus == 2">已过期</span>
                <span v-if="scope.row.planStatus == 3">已延期</span>
                <span v-if="scope.row.planStatus == 4">已回款</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="300" fixed="right">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.planStatus != 0 &&
                      scope.row.planStatus != 4 &&
                      checkPermission('MaintPlanPay')
                  "
                  @click="showPayDilag(scope.row)"
                  >回款</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="
                    scope.row.planStatus != 0 &&
                      scope.row.planStatus != 4 &&
                      checkPermission('MaintPlanDelay')
                  "
                  @click="showDelayDilag(scope.row)"
                  >延期</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.planStatus != 4 && checkPermission('MaintPlanEdit')"
                  @click="showUpdateDilag(scope.row, 1)"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.planStatus != 4 && checkPermission('MaintPlanEdit')"
                  @click="showUpdateDilag(scope.row, 2)"
                  >调整应缴时间</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="scope.row.planStatus == 0 && checkPermission('MaintPlanDelete')"
                  @click="deletePlan(scope.row)"
                  >删除</el-button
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

    <DelayDilag ref="DelayDilag" :visible.sync="delayDilagVisable"></DelayDilag>

    <PayDilag ref="PayDilag" :visible.sync="payDilagVisable"></PayDilag>

    <UpdateDilag ref="UpdateDilag" :visible.sync="updateDilagVisable"></UpdateDilag>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import EmptyArea from "@/components/MP/empty";
import DelayDilag from "./components/delay";
import UpdateDilag from "./components/update";
import PayDilag from "./components/pay";

import { getMaintPlanPageList, deleteMaintPlan } from "@/api/maintplan";
import { getMallBriList, getGroupBriList, getProjectBriList, getBasicData } from "@/api/service";
import { getProductBriList } from "@/api/product";
import config from "@/utils/config";
export default {
  components: {
    Pagination,
    EmptyArea,
    DelayDilag,
    UpdateDilag,
    PayDilag
  },
  data() {
    return {
      searchData: {},

      mallBriList: [],
      groupBriList: [],
      projectBriList: [],
      prodBriList: [],
      optAreaList: [],
      signAreaList: [],
      optAreaCityList: [],

      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      delayDilagVisable: false,
      payDilagVisable: false,
      updateDilagVisable: false
    };
  },
  created() {
    this.LoadSelectData();
    this.getList();
  },
  methods: {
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
      // 加载BI项目组下拉数据
      getProjectBriList().then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.projectBriList = res.d.data;
        }
      });
      //加载运营区域
      getBasicData({ code: 1 }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.optAreaList = res.d.data;
          this.signAreaList = res.d.data;
        }
      });
      //加载运营片区
      getBasicData({ code: 12 }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.optAreaCityList = res.d.data;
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
      if (this.searchData.expiredTime != null) {
        req.expiredTimeStart = this.searchData.expiredTime[0] + " 0:00:00";
        req.expiredTimeEnd = this.searchData.expiredTime[1] + " 23:59:59";
      }
      await getMaintPlanPageList(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.table.pageData = res.d.data.data;
          this.table.total = res.d.data.totalCount;
        }
      });
      this.table.listLoading = false;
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
      var area = this.optAreaList.filter(obj => {
        return obj.code == areaId;
      });
      if (area != null && area.length > 0) {
        return area[0].name;
      }
    },
    getAreaCityName(areaId) {
      var area = this.optAreaCityList.filter(obj => {
        return obj.code == areaId;
      });
      if (area != null && area.length > 0) {
        return area[0].name;
      }
    },

    //打开回款确认弹窗
    showPayDilag(row) {
      this.payDilagVisable = true;
      this.$refs.PayDilag.onOpen(row);
    },
    //打开延期弹窗
    showDelayDilag(row) {
      this.delayDilagVisable = true;
      this.$refs.DelayDilag.onOpen(row);
    },
    //打开编辑弹窗
    showUpdateDilag(row, type) {
      this.updateDilagVisable = true;
      this.$refs.UpdateDilag.onOpen(row, type);
    },
    deletePlan(row) {
      this.$confirm("确认删除计划吗?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
        center: true
      })
        .then(async () => {
          var req = { planId: row.id };
          var res = await deleteMaintPlan(req);
          var success = res.m == 1 && res.d.bizCode == 1;
          var message = res.m != 1 ? res.e : res.d.msg;
          var that = this;
          if (success) {
            that.$message({
              type: "success",
              message: "删除成功!"
            });
            await this.getList();
          } else {
            that.$message({
              type: "error",
              message: "删除失败!"
            });
            console.log(message);
          }
        })
        .catch(e => {
          console.log(e);
        });
    },

    // 导出excel
    async exportHandle() {
      var req = this.searchData;
      if (this.searchData.expiredTime != null) {
        req.expiredTimeStart = this.searchData.expiredTime[0] + " 0:00:00";
        req.expiredTimeEnd = this.searchData.expiredTime[1] + " 23:59:59";
      }
      if ((this, this.table.totalCount > 1000)) {
        this.$message.error("导出数据数量大于一千，请缩小查询范围");
        return;
      }

      location.href = `${config.pmsApi}/maint/plan/exportMaintPlanList${this.obj2Param(
        req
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
    },
    ///获取结束时间的显示文案
    getEndTimeView(endTime) {
      var time = new Date(endTime);
      var compareTime = new Date("2099-12-31 23:59:59");
      if (time >= compareTime) {
        return "待维保确认";
      }
      return endTime;
    },
    getRestAmoount(planAmount, payAmount) {
      if (payAmount >= planAmount) return "-";
      else {
        let realVal = parseFloat(planAmount - payAmount).toFixed(2);
        return realVal + " 元";
      }
    },
    getExpiredDays(planAmountTime, payAmountTime) {
      var now = new Date();
      var time1 = new Date(planAmountTime);
      if (now < time1) {
        return "-";
      }
      var time2 = now;
      if (payAmountTime != null) time2 = new Date(payAmountTime);
      if (time2 <= time1) {
        return "-";
      }
      var differDay = Math.abs(time1 - time2) / 1000 / 60 / 60 / 24;
      return Math.ceil(differDay) + "天";
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .el-table {
  thead.is-group {
    .first-col {
      background: #8ccdfb;
    }
    .second-col {
      background: #95de64;
    }
    .third-col {
      background: #f7fe2e;
    }
  }
}
</style>

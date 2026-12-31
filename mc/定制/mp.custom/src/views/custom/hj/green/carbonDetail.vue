<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box pm-con">
        <div class="mg-search-box">
          <el-form
            ref="searchDataRef"
            :model="searchData"
            label-width="150px"
            size="large"
            class="search-form"
          >
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="任务">
                  <el-input
                    v-model="searchData.taskNo"
                    style="width: 80%"
                    placeholder="请输入任务ID或任务名称"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员">
                  <el-input
                    v-model="searchData.userMobile"
                    style="width: 80%"
                    placeholder="请输入用户ID或手机号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="任务明细ID">
                  <el-input
                    v-model="searchData.recordNo"
                    style="width: 80%"
                    placeholder="请输入任务明细ID"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="发放状态">
                  <el-select
                    v-model="searchData.grantStatus"
                    style="width: 80%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option value="" label="全部"></el-option>
                    <el-option value="1" label="发放成功"></el-option>
                    <el-option value="2" label="发放失败"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="更新时间">
                  <el-date-picker
                    value-format="yyyy-MM-dd HH:mm:ss"
                    v-model="updateTime"
                    :picker-options="pickerOptions"
                    @change="datetimeChange"
                    type="datetimerange"
                    range-separator="-"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    style="width:80%"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="search" round @click="searchFuc">查询</el-button>
              <el-button size="small" round @click="resetSearchData">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            v-if="table.pageData.length && checkPermission('HJ_ENERGY_TASK_CARBON_LIST_EXPORT')"
            type="primary"
            @click="listExport"
            >导出明细</el-button
          >
        </div>
        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="carbonNo" width="160" label="碳明细ID" />
            <el-table-column prop="taskRecordNo" width="160" label="任务明细ID" />
            <el-table-column prop="userId" width="160" label="用户ID" />
            <el-table-column prop="mobile" width="160" label="手机号" />
            <el-table-column prop="taskNo" width="160" label="任务ID" />
            <el-table-column prop="taskName" width="100" label="任务名称" />
            <el-table-column prop="taskFormDes" width="110" label="任务形式" />
            <el-table-column prop="achievementValue" width="100" label="达成值" />
            <el-table-column prop="carbonValue" width="100" label="碳值" />
            <el-table-column width="110" label="发放状态">
              <template v-slot="scope">
                <span v-if="scope.row.grantStatus == 1">发放成功</span>
                <span v-else-if="scope.row.grantStatus == 2">发放失败</span>
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" width="160" label="最后更新时间" />
            <el-table-column label="操作" width="150" fixed="right">
              <template v-slot="scope" v-if="checkPermission('HJ_ENERGY_TASK_CARBON_RETRY')">
                <el-button type="text" size="small" @click="carbonRetry(scope.row.id)"
                  >重试</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFuncOrder"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { GetCarbonList, CarbonRetry } from "@/api/hj-energy-api";
import { mapGetters } from "vuex";
import moment from "moment";

export default {
  components: { Pagination },
  computed: { ...mapGetters(["mallId"]) },
  data() {
    return {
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
      updateTime: [moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),moment(new Date()).format('YYYY-MM-DD 23:59:59')],
      searchData: {
        taskNo: "",
        userMobile: "",
        taskClassification: "",
        recordNo: "",
        timeStart: moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59'),
        grantStatus: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
        emptyShow: false
      }
    };
  },
  watch: {
    // 监听开始时间和结束时间的变化，校验时间跨度
    'searchData.timeStart': {
      handler() {
        this.validateDateRange()
      },
      immediate: false
    },
    'searchData.timeEnd': {
      handler() {
        this.validateDateRange()
      },
      immediate: false
    }
  },  
  methods: {
    // 校验日期范围是否超过1年
    validateDateRange() {
      if (this.searchData.timeStart && this.searchData.timeEnd) {
        const startDate = moment(this.searchData.timeStart)
        const endDate = moment(this.searchData.timeEnd)
        
        // 计算时间差，单位为年
        const yearsDiff = endDate.diff(startDate, 'years', true)
        
        if (yearsDiff > 1) {
          this.$message.warning('查询时间范围不能超过1年，请重新选择日期范围')
          return false
        }
      }
      return true
    },        
    datetimeChange(data) {
      this.searchData.timeStart = data ? data[0] : "";
      this.searchData.timeEnd = data ? data[1] : "";
    },
    paginationFuncOrder(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.getList();
    },
    resetSearchData() {
      this.searchData.taskNo = "";
      this.searchData.userMobile = "";
      this.searchData.taskClassification = "";
      this.searchData.recordNo = "";
      this.searchData.grantStatus = "";
      this.updateTime = [moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),moment(new Date()).format('YYYY-MM-DD 23:59:59')];
      this.searchData.timeStart = moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00');
      this.searchData.timeEnd = moment(new Date()).format('YYYY-MM-DD 23:59:59');
      this.searchFuc();
    },

    listExport() {
      var req = {
        ...this.searchData,
        ...{ pageSize: this.table.pageSize, pageIndex: this.table.pageIndex, mallID: this.mallId }
      };
      location.href = `${process.env.VUE_APP_CustomV3}/HJEnergy/ExportCarbonList${this.obj2Param(
        req
      )}`;
    },
    obj2Param(obj) {
      var url = "";
      for (var key in obj) {
        if (obj[key]) {
          url += "&" + key + "=" + obj[key];
        }
      }
      if (url != "") {
        url = "?" + url.slice(1, url.length);
      }
      return url;
    },

    getList() {
      this.table.emptyShow = false;
      this.table.listLoading = true;
      var req = {
        ...this.searchData,
        ...{ pageSize: this.table.pageSize, pageIndex: this.table.pageIndex }
      };
      GetCarbonList(req).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.table.pageData = res.d.data.data;
          this.table.total = res.d.data.totalCount;
        } else if (res.m == 1 && res.d.bizCode == 0) {
          // 处理业务错误，显示警告消息
          this.$message.warning(res.d.msg || '查询失败，请稍后重试');
          this.table.pageData = [];
          this.table.total = 0;
        } else {
          // 处理其他错误情况
          this.$message.error(res.e || '系统错误，请稍后重试');
          this.table.pageData = [];
          this.table.total = 0;
        }
        this.table.listLoading = false;
      }).catch(error => {
        // 处理网络请求错误
        this.$message.error('网络请求失败，请检查网络连接');
        this.table.pageData = [];
        this.table.total = 0;
        this.table.listLoading = false;
      });
    },
    carbonRetry(id) {
      CarbonRetry({ id }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            this.$message.success("发碳成功");
            this.getList();
            return;
          }
          this.$message.error(res.d.msg);
        } else {
          this.$message.error(res.e);
        }
      });
    }
  },
  mounted() {
    this.getList();
  }
};
</script>
<style scoped></style>

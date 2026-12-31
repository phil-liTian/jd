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
                <el-form-item label="订单编号">
                  <el-input
                    v-model="searchData.exchangeNo"
                    style="width: 80%"
                    placeholder="请输入订单编号"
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
                <el-form-item label="兑换类型">
                  <el-select
                    v-model="searchData.exchangeType"
                    style="width: 80%"
                    clearable
                    placeholder="请选择任务形式"
                  >
                    <el-option value="" label="全部"></el-option>
                    <el-option value="1" label="兑换树苗"></el-option>
                    <el-option value="3" label="兑换积分"></el-option>
                    <el-option value="4" label="兑换礼品"></el-option>
                    <el-option value="2" label="兑换碳"></el-option>
                    <el-option value="5" label="兑换公益金"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="兑换内容">
                  <el-input
                    v-model="searchData.exchangeContent"
                    style="width: 80%"
                    placeholder="兑换内容"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="兑换时间">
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
            v-if="table.pageData.length && checkPermission('HJ_ENERGY_TASK_EXCHANGE_LIST_EXPORT')"
            type="primary"
            @click="listExport"
            >导出订单</el-button
          >
        </div>
        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="exchangeNo" width="210" label="订单编号" />
            <el-table-column prop="userId" width="210" label="用户ID" />
            <el-table-column prop="mobile" width="210" label="手机号" />
            <el-table-column prop="exchangeTypeDes" width="210" label="兑换类型" />
            <el-table-column prop="exchangeContent" width="210" label="兑换内容" />
            <el-table-column prop="energyValue" width="200" label="能量值" />
            <el-table-column prop="exchangeValue" width="200" label="兑换值" />
            <el-table-column prop="exchangeTime" width="200" label="兑换时间" />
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
import { GetExchangeOrderList } from "@/api/hj-energy-api";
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
        exchangeNo: "",
        userMobile: "",
        exchangeType: "",
        exchangeContent: "",
        timeStart: moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59')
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
      this.searchData.exchangeNo = "";
      this.searchData.userMobile = "";
      this.searchData.exchangeType = "";
      this.searchData.exchangeContent = "";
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
      location.href = `${
        process.env.VUE_APP_CustomV3
      }/HJEnergy/ExportExchangeOrderList${this.obj2Param(req)}`;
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
      GetExchangeOrderList(req).then(res => {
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
    datetimeChange(data) {
      this.searchData.timeStart = data ? data[0] : "";
      this.searchData.timeEnd = data ? data[1] : "";
    }
  },
  mounted() {
    this.getList();
  }
};
</script>
<style scoped></style>

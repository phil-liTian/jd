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
                <el-form-item label="积累绿能值">
                  <el-input
                    v-model="searchData.totalEnergyStart"
                    style="width: 35%"
                    clearable
                  ></el-input>
                  <span style="color: #ddd;"> —— </span>
                  <el-input
                    v-model="searchData.totalEnergyEnd"
                    style="width: 36%"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="剩余绿能值">
                  <el-input
                    v-model="searchData.remainingEnergyStart"
                    style="width: 35%"
                    clearable
                  ></el-input>
                  <span style="color: #ddd;"> —— </span>
                  <el-input
                    v-model="searchData.remainingEnergyEnd"
                    style="width: 36%"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="碳值">
                  <el-select
                    v-model="searchData.carbonType"
                    style="width: 80%"
                    clearable
                    placeholder="请选择任务形式"
                  >
                    <el-option value="" label="全部"></el-option>
                    <el-option value="1" label="有"></el-option>
                    <el-option value="2" label="无"></el-option>
                  </el-select>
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
                    <el-option value="13" label="兑换树苗或积分"></el-option>
                    <el-option value="14" label="兑换树苗和积分"></el-option>
                    <el-option value="5" label="兑换公益金"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="激活时间">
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
          <!-- <el-button
            plain
            size="small"
            v-if="table.pageData.length && checkPermission('HJ_ENERGY_TASK_USER_ENERGY_EXPORT')"
            type="primary"
            @click="listExport"
            >导出账户</el-button
          > -->
          <el-button
            plain
            size="small"
            v-if="table.pageData.length && checkPermission('HJ_ENERGY_TASK_USER_ENERGY_EXPORT')"
            type="primary"
            @click="Export"
            >导出绿能账户</el-button
          >
        </div>
        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="userId" width="160" label="用户ID" />
            <el-table-column prop="mobile" width="160" label="手机号" />
            <el-table-column prop="totalEnergyValue" width="100" label="积累能量值" />
            <el-table-column prop="remainingEnergyValue" width="100" label="剩余能量值" />
            <el-table-column prop="totalCarbonValue" width="100" label="碳总量" />
            <el-table-column prop="walkingCarbonValue" width="100" label="步行碳值" />
            <el-table-column prop="walkingCount" width="100" label="步行次数" />
            <el-table-column prop="cupCarbonValue" width="100" label="自带杯碳值" />
            <el-table-column prop="cupCount" width="100" label="自带杯次数" />
            <el-table-column prop="exchangeCarbonValue" width="100" label="兑换碳值" />
            <el-table-column prop="exchangeCount" width="100" label="兑换次数" />
            <el-table-column prop="exchangeSapling" width="100" label="兑换树苗" />
            <el-table-column prop="exchangePoints" width="100" label="兑换积分" />
            <el-table-column prop="activationTime" width="160" label="激活时间" />
            <el-table-column prop="updateTime" width="160" label="最近更新时间" />
            <el-table-column
              label="操作"
              width="150"
              fixed="right"
              v-if="checkPermission('HJ_ENERGY_TASK_USER_ENERGY_MODIFY')"
            >
              <template v-slot="scope">
                <el-button type="text" size="small" @click="modify(scope.row.id)"
                  >调整绿能</el-button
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
    <el-dialog
      title="调整绿能"
      :visible.sync="modifyVisible"
      v-if="modifyVisible"
      width="30%"
      @close="modifyClose"
    >
      <el-form ref="modifyData" :model="modifyData" :rules="rules">
        <el-form-item label="增减绿能" prop="type" label-width="120px">
          <el-radio-group v-model="modifyData.type">
            <el-radio :label="1">增加</el-radio>
            <el-radio :label="2">减少</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="调整数量" prop="value" label-width="120px">
          <el-input
            v-model="modifyData.value"
            style="width: 80%"
            placeholder="请填写数量"
            @input="numberCheck"
            clearable
          ></el-input>
        </el-form-item>
        <el-form-item label="调整原因" prop="reason" label-width="120px">
          <el-input
            v-model="modifyData.reason"
            style="width: 80%"
            placeholder="请填写原因"
            clearable
          ></el-input>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="modifyClose">取消</el-button>
          <el-button type="primary" @click="modifySubmit">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { GetUserEnergyList, ModifyEnergyByID, ExportUserEnergyListV2 } from "@/api/hj-energy-api";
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
          }
        ]
      },
      updateTime: [moment(new Date()).add('month', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),moment(new Date()).format('YYYY-MM-DD 23:59:59')],
      searchData: {
        userMobile: "",
        totalEnergyStart: "",
        totalEnergyEnd: "",
        remainingEnergyStart: "",
        remainingEnergyEnd: "",
        carbonType: "",
        exchangeType: "",
        timeStart: moment(new Date()).add('month', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59')
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
        emptyShow: false
      },
      modifyVisible: false,
      modifyData: {
        id: "",
        type: "",
        reason: "",
        value: ""
      },
      rules: {
        type: [{ required: true, trigger: "blur", message: "请选择增减" }],
        reason: [{ required: true, trigger: "blur", message: "请填写调整原因" }],
        value: [{ required: true, trigger: "blur", message: "请填写调整数量" }]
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
    // 校验日期范围是否超过1个月
    validateDateRange() {
      if (this.searchData.timeStart && this.searchData.timeEnd) {
        const startDate = moment(this.searchData.timeStart)
        const endDate = moment(this.searchData.timeEnd)
        
        // 计算时间差，单位为月
        const monthsDiff = endDate.diff(startDate, 'months', true)
        
        if (monthsDiff > 1) {
          this.$message.warning('查询时间范围不能超过1个月，请重新选择日期范围')
          return false
        }
      }
      return true
    },   
    numberCheck(e) {
      this.modifyData.value = e.replace(/\D/g, "");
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
      this.searchData.userMobile = "";
      this.searchData.totalEnergyStart = "";
      this.searchData.totalEnergyEnd = "";
      this.searchData.remainingEnergyStart = "";
      this.searchData.remainingEnergyEnd = "";
      this.searchData.carbonType = "";
      this.searchData.exchangeType = "";
      this.updateTime = [moment(new Date()).add('month', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),moment(new Date()).format('YYYY-MM-DD 23:59:59')];
      this.searchData.timeStart = moment(new Date()).add('month', -1).add('day', 1).format('YYYY-MM-DD 00:00:00');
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
      }/HJEnergy/ExportUserEnergyList${this.obj2Param(req)}`;
    },
    Export() {
      debugger
      ExportUserEnergyListV2(this.searchData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this
              .$confirm("导出成功,请前往下载中心下载?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
              })
              .then(() => {
                let gourl = process.env.VUE_APP_LOCAL + 'a/home/export/mlist?mallID=' + this.mallId + "&groupID=6";
                console.log(gourl)
                window.open(gourl);
              })
              .catch(() => { });

          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      });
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
      GetUserEnergyList(req).then(res => {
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
    },
    modify(id) {
      this.modifyData.id = id;
      this.modifyVisible = true;
    },
    modifyClose() {
      this.modifyData.id = "";
      this.modifyData.reason = "";
      this.modifyData.type = "";
      this.modifyData.value = "";
      this.modifyVisible = false;
    },
    modifySubmit() {
      this.$refs.modifyData.validate(async valid => {
        if (valid) {
          let req = {
            id: this.modifyData.id,
            reason: this.modifyData.reason,
            value: this.modifyData.type == 2 ? "-" + this.modifyData.value : this.modifyData.value
          };
          ModifyEnergyByID(req).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.getList();
                this.modifyClose();
                return;
              }
              this.$message({
                type: "error",
                message: res.d.msg
              });
              return;
            }
            this.$message({
              type: "error",
              message: res.e
            });
          });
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

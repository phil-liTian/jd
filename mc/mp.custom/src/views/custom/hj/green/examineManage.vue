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
                <!-- <el-form-item label="任务明细ID">
                  <el-input
                    v-model="searchData.recordNo"
                    style="width: 80%"
                    placeholder="请输入任务明细ID"
                    clearable
                  ></el-input>
                </el-form-item> -->
                <el-form-item label="审核时间">
                  <el-date-picker
                    value-format="yyyy-MM-dd HH:mm:ss"
                    v-model="auditTime"
                    :picker-options="pickerOptions"
                    @change="auditDatetimeChange"
                    type="datetimerange"
                    range-separator="-"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    style="width:80%"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              
              <el-col :span="8">
                <el-form-item label="审核状态">
                  <el-select
                    v-model="searchData.auditStatus"
                    style="width: 80%"
                    clearable
                    placeholder="请选择审核状态"
                  >
                    <el-option :value="0" label="待审核"></el-option>
                    <el-option :value="1" label="审核通过"></el-option>
                    <el-option :value="2" label="驳回"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="审核人">
                  <el-input
                    v-model="searchData.auditUser"
                    style="width: 80%"
                    placeholder="请输入审核人"
                    clearable
                  ></el-input>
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
              <el-col :span="8">
                <el-form-item label="任务形式">
                  <el-select
                    v-model="searchData.taskForm"
                    style="width: 80%"
                    clearable
                    placeholder="请选择任务形式"
                  >
                    <el-option :value="1" label="升级联名会员"></el-option>
                    <el-option :value="2" label="邀请"></el-option>
                    <el-option :value="3" label="步行"></el-option>
                    <el-option :value="4" label="绑定新能源车牌"></el-option>
                    <el-option :value="5" label="新能源车缴费"></el-option>
                    <el-option :value="6" label="计时阅读"></el-option>
                    <el-option :value="7" label="参与活动"></el-option>
                    <el-option :value="8" label="拍照上传"></el-option>
                    <el-option :value="9" label="扫码打卡"></el-option>
                    <el-option :value="10" label="绿色消费"></el-option>
                    <el-option :value="11" label="签到"></el-option>
                    <el-option :value="12" label="自带杯"></el-option>
                    <el-option :value="13" label="循环使用"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input
                    v-model="searchData.userMobile"
                    style="width: 80%"
                    placeholder="请输入用户手机号"
                    clearable
                  ></el-input>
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
            v-if="table.pageData.length && checkPermission('HJ_ENERGY_TASK_PROGRESS_LIST_EXPORT')"
            type="primary"
            @click="listExport"
            >导出明细</el-button
          >
        </div>
        <div class="mg-result-box">
          <el-table v-if="!table.emptyShow" v-loading="table.listLoading" :data="table.pageData">
            <el-table-column prop="recordNo" width="120" label="任务明细ID" />
            <el-table-column prop="taskNo" width="120" label="任务ID" />
            <el-table-column prop="taskName" width="160" label="任务名称" />
            <el-table-column prop="taskFormDes" width="160" label="任务形式" />
            <el-table-column prop="mobile" width="160" label="手机号" />
            <el-table-column prop="achievementValue" width="120" label="达成值" />
            <el-table-column prop="auditStatusDes" width="120" label="审核状态" />
            <el-table-column prop="consumptionAmount" width="100" label="金额" />
            <el-table-column prop="reason" width="160" label="说明" />
            <el-table-column prop="createTime" width="160" label="创建时间" />
            <el-table-column prop="updateTime" width="160" label="更新时间" />
            <el-table-column width="160" label="审核人/审核时间">
              <template v-slot="scope">
                <span>{{ scope.row.auditor }},<br />{{ scope.row.auditTime }}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="120" fixed="right">
              <template v-slot="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="getTaskProgressDetail(scope.row.id, 0)"
                  v-if="scope.row.auditStatus == 1 || scope.row.auditStatus == 2"
                  >查看</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="getTaskProgressDetail(scope.row.id, 1)"
                  v-if="
                    scope.row.auditStatus == 0 && checkPermission('HJ_ENERGY_TASK_AUDIT_STATUS')
                  "
                  >审核</el-button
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
      :title="examineData.disabled ? '查看' : '审核'"
      :visible.sync="examineVisible"
      width="35%"
      @close="examineClose"
    >
      <el-form ref="examineData" :model="examineData" :rules="rules">
        <!-- <el-form-item label="任务ID" label-width="120px">
          <span>{{ examineData.taskNo }}</span>
        </el-form-item>
        <el-form-item label="任务分类" label-width="120px">
          <span>{{ examineData.taskClassificationDes }}</span>
        </el-form-item> -->
        <div style="display: flex;">
          <el-form-item label="任务形式" label-width="120px">
            <span>{{ examineData.taskFormDes }}</span>
          </el-form-item>
          <el-form-item label="任务名称" label-width="120px">
            <span>{{ examineData.taskName }}</span>
          </el-form-item>
          <el-form-item label="达成值" label-width="120px">
            <span>{{ examineData.achievementValue }}</span>
          </el-form-item>
        </div>
        <el-form-item label="照片" label-width="120px">
          <el-image
            style="width: 400px; height: 300px"
            :src="formatImgUrl(examineData.achievementValueDes, 0, 0)"
            :preview-src-list="[formatImgUrl(examineData.achievementValueDes, 0, 0)]"
          ></el-image>
        </el-form-item>
        <el-form-item label="参考图" label-width="120px">
          <el-image
            v-if="examineData.referencePhotoList.length"
            style="width: 100px; height: 100px"
            :src="examineData.referencePhotoList[0]"
            :preview-src-list="examineData.referencePhotoList"
          ></el-image>
          <el-image
            v-else-if="examineData.referencePhoto"
            style="width: 100px; height: 100px"
            :src="examineData.referencePhoto"
            :preview-src-list="[examineData.referencePhoto]"
          ></el-image>
        </el-form-item>
        <!-- <el-link
          v-if="examineData.referencePhoto"
          style="margin: 0 0 20px 120px;"
          type="primary"
          :href="formatImgUrl(examineData.referencePhoto, 0, 0)"
          target="_blank"
          >查看参考图</el-link
        > -->
        <el-form-item
          label="金额："
          prop="amount"
          label-width="120px"
          v-if="examineData.taskForm == 10"
        >
          <el-input
            v-model="examineData.amount"
            style="width: 50%"
            placeholder="请输入金额"
            :disabled="examineData.disabled"
            clearable
          ></el-input>
        </el-form-item>
        <el-form-item label="说明：" prop="reason" label-width="120px">
          <el-input
            v-model="examineData.reason"
            style="width: 50%"
            :disabled="examineData.disabled"
            clearable
          ></el-input>
        </el-form-item>
      </el-form>
      <template #footer v-if="!examineData.disabled">
        <span class="dialog-footer">
          <el-button type="danger" @click="reject">驳回</el-button>
          <el-button type="primary" @click="examineSubmit">通过</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { GetTaskAuditList, GetTaskProgressDetail, AuditTaskProgress } from "@/api/hj-energy-api";
import { formatImgUrl } from "@/utils";
import moment from "moment";

export default {
  components: { Pagination },
  computed: {},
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
      auditTime:"",
      searchData: {
        taskNo: "",
        recordNo: "",
        auditUser: "",
        userMobile: "",
        auditStatus: 0,
        timeStart: moment(new Date()).add('month', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59'),
        auditTimeStart: "",
        auditTimeEnd: "",
        taskForm: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
        emptyShow: false
      },
      examineData: {
        disabled: false,
        id: "",
        taskNo: "",
        taskClassification: "",
        taskClassificationDes: "",
        taskForm: "",
        taskFormDes: "",
        taskName: "",
        taskNo: "",
        achievementValue: "",
        achievementValueDes: "",
        amount: "",
        reason: "",
        referencePhoto: "",
        referencePhotoList: []
      },
      examineVisible: false,
      rules: {
        amount: [{ required: false, trigger: "blur", message: "请填写金额" }]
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
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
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
      this.searchData.recordNo = "";
      this.searchData.auditStatus = 0;
      this.searchData.auditUser = "";
      this.searchData.userMobile = "";
      this.updateTime = [moment(new Date()).add('month', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),moment(new Date()).format('YYYY-MM-DD 23:59:59')];
      this.searchData.timeStart = moment(new Date()).add('month', -1).add('day', 1).format('YYYY-MM-DD 00:00:00');
      this.searchData.timeEnd = moment(new Date()).format('YYYY-MM-DD 23:59:59');
      this.searchData.taskForm = "";
      this.searchFuc();
    },
    listExport() {
      var req = {
        ...this.searchData,
        ...{ pageSize: this.table.pageSize, pageIndex: this.table.pageIndex, mallID: this.mallId }
      };
      location.href = `${process.env.VUE_APP_CustomV3}/HJEnergy/ExportTaskAuditList${this.obj2Param(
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
      GetTaskAuditList(req).then(res => {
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
    auditDatetimeChange(data) {
      this.searchData.auditTimeStart = data ? data[0] : "";
      this.searchData.auditTimeEnd = data ? data[1] : "";
    },
    getTaskProgressDetail(id, type) {
      GetTaskProgressDetail({ id }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            this.examineData.disabled = type == 0;
            this.examineData.id = id;
            this.examineData.taskNo = res.d.data.taskNo;
            this.examineData.taskForm = res.d.data.taskForm;
            this.examineData.taskFormDes = res.d.data.taskFormDes;
            this.examineData.taskClassification = res.d.data.taskClassification;
            this.examineData.taskClassificationDes = res.d.data.taskClassificationDes;
            this.examineData.achievementValueDes = res.d.data.achievementValueDes;
            this.examineData.achievementValue = res.d.data.achievementValue;
            this.examineData.taskName = res.d.data.taskName;
            if (res.d.data.referencePhoto) {
              this.examineData.referencePhoto = formatImgUrl(res.d.data.referencePhoto, 0, 0);
            }
            if (res.d.data.referencePhotoList?.length) {
              res.d.data.referencePhotoList.forEach(ele => {
                this.examineData.referencePhotoList.push(formatImgUrl(ele, 0, 0));
              });
            }
            if (type == 0) {
              this.examineData.amount = res.d.data.consumptionAmount;
              this.examineData.reason = res.d.data.reason;
            }
            this.examineVisible = true;
            this.rules.amount[0].required = this.examineData.taskClassification == 4;
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    examineClose() {
      this.examineVisible = false;
      this.examineData.disabled = false;
      this.examineData.id = "";
      this.examineData.taskNo = "";
      this.examineData.taskForm = "";
      this.examineData.taskFormDes = "";
      this.examineData.taskClassification = "";
      this.examineData.taskClassificationDes = "";
      this.examineData.achievementValue = "";
      this.examineData.achievementValueDes = "";
      this.examineData.amount = "";
      this.examineData.reason = "";
      this.examineData.referencePhoto = "";
      this.examineData.referencePhotoList = [];
    },
    examineSubmit() {
      this.$refs.examineData.validate(async valid => {
        if (valid) {
          this.auditTaskProgress(1);
        }
      });
    },
    reject() {
      if (!this.examineData.reason) {
        this.$message({
          type: "error",
          message: `请填写说明内容`
        });
        return;
      }
      this.auditTaskProgress(2);
    },
    auditTaskProgress(auditStatus) {
      let postData = {
        id: this.examineData.id,
        amount: this.examineData.amount ? this.examineData.amount : "",
        reason: this.examineData.reason ? this.examineData.reason : "",
        auditStatus
      };
      AuditTaskProgress(postData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1 && res.d.data) {
            this.$message.success(auditStatus == 1 ? "审核成功" : "驳回成功");
            this.examineClose();
            this.getList();
            return;
          }
          this.$message.error(res.d.msg);
          return;
        }
        this.$message.error(res.e);
      });
    }
  },
  mounted() {
    this.getList();
  }
};
</script>
<style scoped></style>

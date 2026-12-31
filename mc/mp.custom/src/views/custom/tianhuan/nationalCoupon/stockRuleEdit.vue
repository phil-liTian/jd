<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box" v-if="!loading">
          <el-form ref="formData" :model="formData" label-width="180px">
            <el-form-item label="任务名称：" prop="RuleName" class="wd-600"
              :rules="[{ required: true, message: '请填写任务名称', trigger: 'blur' }]">
              <el-input v-model="formData.RuleName" placeholder="请填写任务名称"></el-input>
            </el-form-item>
            <el-form-item label="选择券活动：" prop="ActivityId" class="wd-600"
              :rules="[{ required: true, message: '请选择券活动', trigger: 'change' }]" v-if="formData.Id <= 0">
              <el-button plain size="small" @click="add()" type="primary">选择券活动</el-button>
            </el-form-item>
            <el-form-item label="券活动Id：" class="wd-600" v-if="formData.ActivityId">
              {{ formData.ActivityId }}
            </el-form-item>
            <el-form-item label="券活动名称：" class="wd-600"v-if="formData.ActivityName">
              {{ formData.ActivityName }}
            </el-form-item>
            <el-form-item label="循环模式：" prop="RuleType"
              :rules="[{ required: true, message: '请选择循环模式', trigger: 'blur' }]">
              <el-select v-model="formData.RuleType" filterable clearable placeholder="请选择" :disabled="formData.Id > 0" >
                <el-option label="每年" :value="1"> </el-option>
                <el-option label="每月" :value="2"> </el-option>
                <el-option label="每周" :value="3"> </el-option>
                <el-option label="无循环" :value="4"> </el-option>
              </el-select>

            </el-form-item>
            <el-form-item prop="Years" label="循环时间：" :rules="[{ required: true, message: '请选择循环时间', trigger: 'blur' }]"
              v-if="formData.RuleType == 1">
              <month-day-picker v-model="formData.Years" :disabled="formData.Id > 0" />
            </el-form-item>
            <el-form-item prop="Months" label="循环时间：" :rules="[{ required: true, message: '请选择循环时间', trigger: 'blur' }]"
              v-if="formData.RuleType == 2">
              <el-select v-model="formData.Months" filterable clearable placeholder="请选择" :disabled="formData.Id > 0"
                multiple>
                <el-option v-for="item in 31" :key="item" :label="item + '日'" :value="item">
                </el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="Weeks" label="循环时间：" :rules="[{ required: true, message: '请选择循环时间', trigger: 'blur' }]"
              v-if="formData.RuleType == 3">
              <el-select v-model="formData.Weeks" filterable clearable placeholder="请选择" :disabled="formData.Id > 0"
                multiple>
                <el-option :key="1" label="周一" :value="'1'"></el-option>
                <el-option :key="2" label="周二" :value="'2'"></el-option>
                <el-option :key="3" label="周三" :value="'3'"></el-option>
                <el-option :key="4" label="周四" :value="'4'"></el-option>
                <el-option :key="5" label="周五" :value="'5'"></el-option>
                <el-option :key="6" label="周六" :value="'6'"></el-option>
                <el-option :key="7" label="周日" :value="'7'"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="FixedTimes" label="循环时间："
              :rules="[{ required: true, message: '请选择循环时间', trigger: 'blur' }]" v-if="formData.RuleType == 4">
              <el-date-picker type="dates" v-model="formData.FixedTimes" placeholder="选择一个或多个日期"
                :disabled="formData.Id > 0" value-format="yyyy-MM-dd">
              </el-date-picker>
            </el-form-item>
            <el-form-item prop="ExecuteTime" label="执行时间："
              :rules="[{ required: true, message: '请选择执行时间', trigger: 'blur' }]">
              <el-time-select v-model="formData.ExecuteTime" :picker-options="{
                start: '00:00',
                step: '00:30',
                end: '23:30'
              }" placeholder="选择时间" :disabled="formData.Id > 0">
              </el-time-select>
            </el-form-item>
            <el-form-item label="释放总数：" prop="AllStockCount" class="wd-600"
              :rules="[{ required: true, message: '请填写库存', trigger: 'blur' }]" v-if="formData.Id <= 0">
              <el-input-number v-model="formData.AllStockCount" placeholder="请填写库存" :min="1" :step="1"
                :precision="0"></el-input-number>
            </el-form-item>
            <el-form-item label="释放总数：" prop="AllStockCount" class="wd-600" v-else>
              {{ formData.AllStockCount }}
            </el-form-item>
            <el-form-item label="剩余释放总数：" prop="AllRemainStockCount" class="wd-600" v-if="formData.Id > 0">
              {{ formData.AllRemainStockCount }}
            </el-form-item>
            <el-form-item label="释放规则：" prop="StockReleaseType" class="wd-600"
              :rules="[{ required: true, message: '请选择释放规则', trigger: 'blur' }]">
              <el-radio-group v-model="formData.StockReleaseType" class="el-custom-radio-group"
                :disabled="formData.Id > 0">
                <el-radio :label="1">固定数量
                  <el-form-item style="display: inline-block; margin-left: 10px" prop="StockCount"
                    :rules="[{ validator: validateStockCountInteger, trigger: 'change' }]">
                    <el-input-number v-model="formData.StockCount" type="date" placeholder="" size="small" :step="1"
                      :precision="0" :disabled="formData.Id > 0"></el-input-number>
                  </el-form-item>
                </el-radio>
                <el-radio :label="2">随机数
                  <el-form-item style="display: inline-block; margin: 0 10px" prop="MinStockCount"
                    :rules="[{ validator: validateMinStockCountInteger, trigger: 'change' },{ validator: validateMinStockCountInteger, trigger: 'blur' }]">
                    <el-input-number v-model="formData.MinStockCount" size="small" :precision="0" :step="1"
                      :disabled="formData.Id > 0"></el-input-number>

                  </el-form-item>
                  ~
                  <el-form-item style="display: inline-block; margin: 0 10px" prop="MaxStockCount"
                    :rules="[{ validator: validateMaxStockCountInteger, trigger: 'change' },{ validator: validateMaxStockCountInteger, trigger: 'blur' }]">
                    <el-input-number v-model="formData.MaxStockCount" size="small" :precision="0" :step="1"
                      :min="formData.MinStockCount" :disabled="formData.Id > 0"></el-input-number>

                  </el-form-item>
                  无限规则均填0
                </el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog title="选择券活动" :visible.sync="dialogTableVisible" width="90%" v-if="dialogTableVisible">
      <el-table :data="dialogTableData" v-loading="dialogTable.listLoading">
        <el-table-column prop="Id" label="编号" width="50"></el-table-column>
        <el-table-column prop="Name" label="券名称"></el-table-column>
        <el-table-column prop="CardTypeNames" label="适用卡等级"> </el-table-column>
        <el-table-column prop="PaymentMethodName" label="支付方式" width="140"></el-table-column>
        <el-table-column prop="Bonus" label="所需积分" width="100"></el-table-column>
        <el-table-column prop="StockCount" label="总库存" width="100"></el-table-column>
        <el-table-column prop="UsableCount" label="可用库存" width="100"></el-table-column>
        <el-table-column label="操作" width="80" align="center">
          <template slot-scope="{ row }">
            <el-button type="text" size="small" @click="doSelect(row)">选择</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div class="mg-pagination-box">
        <pagination v-show="dialogTable.total > 0" :total="dialogTable.total" :page.sync="dialogTable.pageIndex"
          :limit.sync="dialogTable.pageSize" @pagination="dialogTablePaginationFunc" />
      </div>
    </el-dialog>
  </div>
</template>
<script>
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import customUpload from "@/components/customUpload/customCropper";
import customBatchUpload from "@/components/customBatchUpload";
import MonthDayPicker from "@/components/MonthDayPicker";
import { MemberCardConfig } from "@/api/common";
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import { updateStockRule, getStockRule, getMallBITag, getActivitySelectPageList } from "@/api/tianhuan-api";

export default {
  components: {
    customDateTime,
    QuillEditor,
    customUpload,
    customBatchUpload, MonthDayPicker, Pagination
  },
  data() {
    return {
      loading: false,
      formData: {
        Id: 0,
        StockReleaseType: 1,
        Years: [],
        Months: [],
        ActivityId:null
      },
      BITag: [],
      memberCardConfigData: [],
      dialogSearchData: {
        pageIndex: 1,
        pageSize: 10
      },
      dialogTable: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      dialogTableData: [],
      dialogTableVisible: false,
    };
  },
  mounted() {
    this.formData.Id = this.$route.query.id || 0;
    if (this.formData.Id > 0) {
      getStockRule({ id: this.formData.Id, MallID: this.mallId })
        .then(response => {
          if (response.m == 1) {
            if (response.d.bizCode == 1 && response.d.data) {
              this.formData = response.d.data;
              this.formData.RemainStockCount = this.formData.AllRemainStockCount
              this.formData.UpdateStockCount = 0
            } else {
              this.$message.error(response.d.msg);
            }
          } else {
            this.$message.error(response.e);
          }
        })
        .catch(() => { });
    }
    //this.getExchangeConfig();
    this.getMemberCardConfig();
    getMallBITag({ MallID: this.mallId }).then(res => {
      if (res.d && res.d.data) {
        this.BITag = res.d.data;
      }
    });
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    validateMinStockCountInteger(rule, value, callback) {
      if (this.formData.StockReleaseType == 2) {
        debugger
        console.log("=====================validateMinStockCountInteger==============")
        console.log(value)
        // 校验是否为有效的港币金额
        if (value === undefined) {
          callback("请输入最小数量");
        }else {
          callback();
        }
      }else{
        callback();
      }
    },
    validateMaxStockCountInteger(rule, value, callback) {
      if (this.formData.StockReleaseType == 2) {
        debugger
          console.log("=====================validateMaxStockCountInteger==============")
        console.log(value)
        // 校验是否为有效的港币金额
        if (value === undefined) {
          callback("请输入最大数量");
        } else {
          callback();
        }
      }else{
        callback();
      }
    },
    validateStockCountInteger(rule, value, callback) {
      if (this.formData.StockReleaseType == 1) {
        console.log("=====================validateStockCountInteger==============")
        console.log(value)
        // 校验是否为有效的港币金额
        if (!value) {
          callback("请输入固定数量");
        }else {
          callback();
        }
      }else{
        callback();
      }
    },
    remainStockCountChange() {
      this.formData.UpdateStockCount = this.formData.RemainStockCount - this.formData.AllRemainStockCount
    },
    doSelect(row) {
      this.formData.ActivityId = row.Id
      this.formData.ActivityName = row.Name
      this.dialogTableVisible = false;
    },
    dialogTablePaginationFunc(e) {
      this.dialogTable.pageIndex = e.page;
      this.dialogTable.pageSize = e.limit;
      this.dialogTable.listLoading = true;
      this.dialogSearchData.pageIndex = this.dialogTable.pageIndex;
      this.dialogSearchData.pageSize = this.dialogTable.pageSize;
      this.dialogTable.listLoading = true;
      getActivitySelectPageList(this.dialogSearchData).then(response => {
        if (response.m == 1) {
          this.dialogTableData = response.d.data.data;
          this.dialogTable.total = response.d.data.totalCount;
        }
        this.dialogTable.listLoading = false;
      });
    },
    add() {
      this.dialogTable.listLoading = true;
      getActivitySelectPageList(this.dialogSearchData).then(response => {
        if (response.m == 1) {
          this.dialogTableData = response.d.data.data;
          this.dialogTable.total = response.d.data.totalCount;
        }
        this.dialogTable.listLoading = false;
      });
      this.dialogTableVisible = true;
    },
    getMemberCardConfig() {
      MemberCardConfig({}).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.memberCardConfigData = res.d.data.sort((a, b) => {
            return a.CardLevel - b.CardLevel;
          });
        }
      });
    },
    validatePositiveInteger(rule, value, callback) {
      // 校验是否为正整数
      // 校验是否为正整数
      if (!value) {
        callback();
      } else if (!/^[1-9]\d*$/.test(value)) {
        // 正整数的正则表达式：不能以0开头，必须是数字
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    validateAmount(rule, value, callback) {
      // 校验是否为有效的港币金额
      if (!value) {
        callback();
      } else if (!/^\d+(\.\d{1,2})?$/.test(value)) {
        callback(new Error(rule.message));
      } else {
        callback();
      }
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          console.log("this.formData", this.formData);
          if (!this.formData.IsCardTypeLimit) {
            this.formData.CardTypeIds = [];
          }
          if (!this.formData.IsBITagLimit) {
            this.formData.BITagLimit = [];
          }
          if (!this.formData.IsExchangeLimit) {
            this.formData.ExchangeLimit = null;
          }
          this.formData.MallID = this.mallId;
          updateStockRule(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.$router.go(-1);
                  }
                });
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    }
  }
};
</script>
<style scoped>
.portlet-title {
  margin-bottom: 10px;
  padding: 0 10px;
  background: #eee;
  color: #666;
  font-size: 16px;
  line-height: 40px;
}

.el-checkbox-button {
  margin: 20px 20px 20px 0;
}

.el-checkbox-button /deep/ .el-checkbox-button__inner {
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
  display: inline-block;
  border: 1px solid #dcdfe6;
}

.help-block {
  font-size: 14px;
  color: #999;
  margin-left: 10px;
  display: inline-block;
}
</style>

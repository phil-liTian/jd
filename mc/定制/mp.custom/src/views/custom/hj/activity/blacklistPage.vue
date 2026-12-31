<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getBlacklistPage" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="手机号" v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="违规类型">
                  <el-select v-model="searchData.violationType" clearable placeholder="请选择" style="width: 100%">
                    <el-option v-for="item in violationTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="限制状态">
                  <el-select v-model="searchData.restrictionStatus" clearable placeholder="请选择" style="width: 100%">
                    <el-option v-for="item in restrictionStatusTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="加入方式">
                  <el-select v-model="searchData.addType" clearable placeholder="请选择" style="width: 100%">
                    <el-option v-for="item in addTypes" :key="item.value" :label="item.label" :value="item.value">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="加入时间">
                  <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="timeStart"
                    endKey="timeEnd"></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" v-if="checkPermission('HJActivityBlacklist')" @click="exportBlacklist()" type="primary">导出</el-button>
          <el-button plain size="small" v-if="checkPermission('HJActivityBlacklist')" @click="refreshList()" type="primary">刷新</el-button>
          <el-button plain size="small" v-if="checkPermission('HJActivityBlacklist')" @click="setBlacklistRule()" type="primary">设置黑名单规则</el-button>
          <el-button plain size="small" v-if="checkPermission('HJActivityBlacklist')" @click="removeBlacklistUser()" type="primary">添加黑名单用户</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="recordNo" width="160" label="黑名单记录号"></el-table-column>
          <el-table-column prop="mobile" width="140" label="用户手机号"></el-table-column>
          <el-table-column prop="nickName" width="140" label="黑名单用户昵称"></el-table-column>
          <el-table-column prop="createTime" width="180" label="加入黑名单时间"></el-table-column>
          <el-table-column prop="releaseTime" width="180" label="排号限制解除时间"></el-table-column>
          <el-table-column prop="violationType" width="150" label="违规类型">
            <template slot-scope="{ row }">
              <el-tag v-if="row.violationType != null" effect="plain" :type="violationTypeCssInit(row.violationType)">{{
                violationTypeInit(row.violationType)
                }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="addType" width="120" label="黑名单加入方式">
            <template slot-scope="{ row }">
              <el-tag v-if="row.addType != null" effect="plain" :type="addTypeCssInit(row.addType)">{{
                addTypeInit(row.addType)
                }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="restrictionPeriod" width="200" label="违规限号限制周期（月）"></el-table-column>
          <el-table-column prop="restrictionStatus" width="120" label="限制状态">
            <template slot-scope="{ row }">
              <el-tag v-if="row.restrictionStatus != null" :type="restrictionStatusCssInit(row.restrictionStatus)">{{ restrictionStatusInit(row.restrictionStatus) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="operation" width="280" label="操作" fixed="right">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showLogs(row.id)">查看日志</el-button>
              <el-button type="text" size="small" v-if="row.restrictionStatus == 1" @click="removeFromBlacklist(row.id)">移出黑名单</el-button>
              <el-button type="text" size="small" @click="viewDetails(row.remarks)">查看备注</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog title="日志记录" :visible.sync="dialogLogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>

    <el-dialog title="黑名单规则设置" :visible.sync="dialogRuleVisible" width="800px" :close-on-click-modal="false">
      <el-form :model="ruleForm" label-width="180px" ref="ruleForm" :rules="rules">
        <div>
          <h3 style="margin-bottom: 20px;">自动加入黑名单规则设置</h3>
          <el-form-item prop="missedCallLimit">
            <template slot="label">
              <span>每自然月内过号超过</span>
            </template>
            <div style="display: flex; align-items: center;">
              <el-input-number v-model="ruleForm.missedCallLimit" :min="0" :max="12" style="width: 150px;"></el-input-number>
              <span style="margin: 0 10px;">次，自动加入黑名单并限制排号</span>
              <el-input-number v-model="ruleForm.queueRestrictionCount" :min="0" :max="12" style="width: 150px;"></el-input-number>
              <span style="margin-left: 10px;">个月</span>
            </div>
          </el-form-item>
        </div>

        <div style="margin-top: 30px;">
          <h3 style="margin-bottom: 20px;">手动加入黑名单违规等级设置</h3>
          <el-form-item label="一般违规限制排号：" prop="minorViolationLimit">
            <div style="display: flex; align-items: center;">
              <el-input-number v-model="ruleForm.minorViolationLimit" :min="0" :max="12" style="width: 150px;"></el-input-number>
              <span style="margin-left: 10px;">个月</span>
            </div>
          </el-form-item>

          <el-form-item label="严重违规限制排号：" prop="seriousViolationLimit">
            <div style="display: flex; align-items: center;">
              <el-input-number v-model="ruleForm.seriousViolationLimit" :min="0" :max="12" style="width: 150px;"></el-input-number>
              <span style="margin-left: 10px;">个月</span>
            </div>
          </el-form-item>

          <el-form-item label="永久禁止排号：">
            <span style="color: #909399;">永久禁止排号，只能后台手动从黑名单中取消</span>
          </el-form-item>

          <el-form-item label="客服电话：" prop="customerService">
            <el-input
              v-model="ruleForm.customerService"
              placeholder="请输入客服电话"
              style="width: 300px;">
            </el-input>
          </el-form-item>
        </div>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogRuleVisible = false">取消</el-button>
        <el-button type="primary" @click="saveRule()">保存</el-button>
      </div>
    </el-dialog>

    <el-dialog title="添加黑名单用户" :visible.sync="dialogAddVisible" width="800px" :close-on-click-modal="false">
      <el-form :model="addForm" label-width="140px" ref="addForm" :rules="addRules">
        <el-form-item label="用户手机号：" prop="mobile">
          <el-input v-model="addForm.mobile" placeholder="请输入用户手机号"></el-input>
        </el-form-item>
        <el-form-item label="违规类型：" prop="violationType">
          <el-select v-model="addForm.violationType" placeholder="请选择违规类型" @change="handleViolationTypeChange">
            <el-option v-for="item in manualViolationTypes" :key="item.value" :label="item.label" :value="item.value">
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="限制排号：">
          <span>{{ restrictionPeriodText }}</span>
        </el-form-item>
        <el-form-item label="填写备注：" prop="remarks">
          <el-input
            type="textarea"
            v-model="addForm.remarks"
            :rows="4"
            :maxlength="60"
            show-word-limit
            placeholder="请输入备注信息">
          </el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogAddVisible = false">取消</el-button>
        <el-button type="primary" @click="addBlacklist()">加入黑名单</el-button>
      </div>
    </el-dialog>

    <!-- 备注信息展示对话框 -->
    <el-dialog title="备注信息" :visible.sync="dialogRemarksVisible" width="500px">
      <div style="word-break: break-all; white-space: pre-wrap;">{{ currentRemarks || '无备注信息' }}</div>
    </el-dialog>
  </div>
</template>
<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import moment from "moment";

import { mapGetters } from "vuex";
import {
  GetBlacklistPage,
  GetBlacklistConfig,
  UpdateBlacklistConfig,
  AddBlacklist,
  RemoveBlacklist,
  GetLogs
} from "@/api/hjactivity-api";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      rules: {
        missedCallLimit: [
          {
            required: true,
            message: '过号次数上限必填',
            trigger: 'blur',
          }
        ],
        queueRestrictionCount: [
          {
            required: true,
            message: '限制排号周期必填',
            trigger: 'blur',
          }
        ],
        minorViolationLimit: [
          {
            required: true,
            message: '一般违规限制周期必填',
            trigger: 'blur',
          }
        ],
        seriousViolationLimit: [
          {
            required: true,
            message: '严重违规限制周期必填',
            trigger: 'blur',
          }
        ],
        customerService: [
          {
            required: true,
            message: '客服电话必填',
            trigger: 'blur',
          }
        ],
        // customerService: [
        //   {
        //     pattern: /^1[3-9]\d{9}$|^0\d{2,3}-\d{7,8}$/,
        //     message: '请输入正确的电话号码格式',
        //     trigger: 'blur'
        //   }
        // ]
      },
      addRules: {
        mobile: [
          {
            required: true,
            message: '用户手机号必填',
            trigger: 'blur',
          }
        ],
        violationType: [
          {
            required: true,
            message: '违规类型必填',
            trigger: 'blur',
          }
        ],
        remarks: [
          {
            required: true,
            message: '备注信息必填',
            trigger: 'blur',
          }
        ]
      },
      dialogRuleVisible: false,
      dialogAddVisible: false,
      ruleForm: {
        missedCallLimit: null,
        queueRestrictionCount: null,
        minorViolationLimit: null,
        seriousViolationLimit: null,
        customerService: ''
      },
      addForm: {
        mobile: '',
        violationType: null,
        remarks: ''
      },
      restrictionPeriodText: '',
      violationTypes: [
        {
          value: 1,
          label: "过号违规"
        },
        {
          value: 2,
          label: "一般违规"
        },
        {
          value: 3,
          label: "严重违规"
        },
        {
          value: 4,
          label: "永久禁止排号"
        }
      ],
      manualViolationTypes: [
        {
          value: 2,
          label: "一般违规"
        },
        {
          value: 3,
          label: "严重违规"
        },
        {
          value: 4,
          label: "永久禁止排号"
        }
      ],
      restrictionStatusTypes: [
        {
          value: 1,
          label: "限制中"
        },
        {
          value: 2,
          label: "已解除（手动）"
        },
        {
          value: 3,
          label: "已解除（自动）"
        }
      ],
      addTypes: [
        {
          value: 1,
          label: "自动加入"
        },
        {
          value: 2,
          label: "手动加入"
        }
      ],
      dialogLogVisible: false,
      dialogRemarksVisible: false, // 控制备注对话框的显示/隐藏
      currentRemarks: '', // 存储当前查看的备注内容
      logsData: [],
      searchData: {
        mobile: "",
        violationType: null,
        restrictionStatus: null,
        addType: null,
        timeStart: moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59'),
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getBlacklistConfig();
  },
  methods: {
    handleViolationTypeChange() {
      // 根据选择的违规类型设置限制排号周期文本
      if (this.addForm.violationType === 2) { // 一般违规
        this.restrictionPeriodText = this.ruleForm.minorViolationLimit + " 个月";
      } else if (this.addForm.violationType === 3) { // 严重违规
        this.restrictionPeriodText = this.ruleForm.seriousViolationLimit + " 个月";
      } else if (this.addForm.violationType === 4) { // 永久禁止排号
        this.restrictionPeriodText = "永久";
      } else {
        this.restrictionPeriodText = "";
      }
    },
    getBlacklistPage: GetBlacklistPage,
    violationTypeInit(type) {
      if (type == 1) return "过号违规";
      else if (type == 2) return "一般违规";
      else if (type == 3) return "严重违规";
      else if (type == 4) return "永久禁止排号";
      else return "";
    },
    violationTypeCssInit(type) {
      if (type == 1) return "info";
      else if (type == 2) return "warning";
      else if (type == 3) return "warning";
      else if (type == 4) return "danger";
      else return "";
    },
    addTypeInit(type) {
      if (type == 1) return "自动加入";
      else if (type == 2) return "手动加入";
      else return "";
    },
    addTypeCssInit(type) {
      if (type == 1) return "";
      else if (type == 2) return "success";
      else return "";
    },
    restrictionStatusInit(status) {
      if (status == 1) return "限制中";
      else if (status == 2) return "已解除（手动）";
      else if (status == 3) return "已解除（自动）";
      else return "";
    },
    restrictionStatusCssInit(status) {
      if (status == 1) return "danger";
      else if (status == 2) return "info";
      else if (status == 3) return "info";
      else return "";
    },
    exportBlacklist() {
      let data = { ...this.searchData };
      let dataList = Object.entries(data);
      let _resResult = dataList.map(item => {
        if (item[1]) {
          return item[0] + "=" + item[1];
        } else {
          return "";
        }
      });
      _resResult = _resResult.filter(item => item);
      let parm = _resResult.join("&");
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/HJActivity/ExportBlacklist?${parm}`;
    },
    showLogs(oid) {
      GetLogs({ id: oid }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialogLogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    removeFromBlacklist(id) {
      this.$confirm("确定要将该用户移出黑名单吗?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        RemoveBlacklist({ id: id }).then(response => {
          if (response.m == 1 && response.d) {
            if (response.d.bizCode == 1) {
              this.$message({
                message: "移出黑名单成功",
                type: "success"
              });
              this.$refs.customTab.getList();
            } else {
              this.$message.error(response.d.msg || "网络异常，请稍后重试");
            }
          } else {
            this.$message.error(response.e || "网络异常，请稍后重试");
          }
        });
      }).catch(() => {});
    },
    viewDetails(remarks) {
      // 设置当前查看的备注内容
      this.currentRemarks = remarks || '无备注信息';
      // 显示备注对话框
      this.dialogRemarksVisible = true;
    },
    refreshList() {
      this.$refs.customTab.getList();
    },
    setBlacklistRule() {
      GetBlacklistConfig({}).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            // 设置黑名单规则表单数据
            const data = response.d.data || {};
            this.ruleForm = {
              missedCallLimit: data.missedCallLimit || 0,
              queueRestrictionCount: data.queueRestrictionCount || 0,
              minorViolationLimit: data.minorViolationLimit || 0,
              seriousViolationLimit: data.seriousViolationLimit || 0,
              customerService: data.customerService || ''
            };
            this.dialogRuleVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    getBlacklistConfig(){
      GetBlacklistConfig({}).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            // 设置黑名单规则表单数据
            const data = response.d.data || {};
            this.ruleForm = {
              missedCallLimit: data.missedCallLimit || 0,
              queueRestrictionCount: data.queueRestrictionCount || 0,
              minorViolationLimit: data.minorViolationLimit || 0,
              seriousViolationLimit: data.seriousViolationLimit || 0,
              customerService: data.customerService || ''
            };
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    removeBlacklistUser() {
      // 重置表单
      this.addForm = {
        mobile: '',
        violationType: null,
        remarks: ''
      };
      this.restrictionPeriodText = '';
      this.dialogAddVisible = true;
    },
    saveRule() {
      this.$refs.ruleForm.validate(valid => {
        if(valid){

          UpdateBlacklistConfig(this.ruleForm).then(response => {
            if (response.m == 1 && response.d) {
              if (response.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success"
                });
                this.dialogRuleVisible = false;
              } else {
                this.$message.error(response.d.msg || "网络异常，请稍后重试");
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试");
            }
          });
          
        }

      });
      
    },
    addBlacklist() {
      this.$refs.addForm.validate(valid => {
        if (valid) {
          // 构建提交数据，包含备注信息
          AddBlacklist(this.addForm).then(response => {
            if (response.m == 1 && response.d) {
              if (response.d.bizCode == 1) {
                this.$message({
                  message: "添加黑名单成功",
                  type: "success"
                });
                this.dialogAddVisible = false;
                this.$refs.customTab.getList();
              } else {
                this.$message.error(response.d.msg || "网络异常，请稍后重试");
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试");
            }
          });
        } else {
          return false;
        }
      });
    },
    resetFun() {
      this.searchData = {
        mobile: "",
        violationType: null,
        restrictionStatus: null,
        addType: null,
        timeStart: moment(new Date()).add('year', -1).add('day', 1).format('YYYY-MM-DD 00:00:00'),
        timeEnd: moment(new Date()).format('YYYY-MM-DD 23:59:59')
      };
    }
  }
};
</script>
<style lang="scss" scoped></style>
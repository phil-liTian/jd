<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form :model="searchForm" label-width="120px" :rules="rules">
            <el-row :span="24">
              <el-col v-if="level == 0" :span="8">
                <el-form-item label="积分池" prop="bonusPoolId">
                  <el-select v-model="searchForm.bonusPoolId" placeholder="请选择积分池" clearable>
                    <el-option
                      v-for="item in bonusPoolOptions"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="报表统计时间" prop="statementTime">
                  <el-date-picker
                    v-model="searchForm.statementTime"
                    style="width: 100%"
                    clearable
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始时间"
                    end-placeholder="结束时间"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    :default-time="['00:00:00', '23:59:59']"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态" prop="statementStatus">
                  <el-select
                    v-model="searchForm.statementStatus"
                    placeholder="请选择状态"
                    clearable
                  >
                    <el-option
                      v-for="item in statementStatusOptions"
                      :key="item[0]"
                      :label="item[1]"
                      :value="item[0]"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item>
                  <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                    >搜索</el-button
                  >
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
          <div class="btns-box" style="padding: 5px 0; margin: 0" />
          <el-button
            v-if="showGlobalConfig && checkPermission('BonusStatementGlobalConfigView')"
            size="small"
            round
            @click="globalConfigHandle"
            >全局配置</el-button
          >
          <el-button
            v-if="checkPermission('BonusStatementRateConfigList')"
            size="small"
            round
            @click="rateConfigHandle"
            >设置活动生产积分分摊比例</el-button
          >
          <div class="hasloading" style="padding-top: 10px">
            <LoadingArea v-show="loading" />
            <transition name="fade">
              <el-table ref="table" :data="tableData" stripe>
                <el-table-column v-if="level == 0" label="积分池">
                  <template slot-scope="scope">
                    {{ bonusPoolOptions.find(t => t.value == scope.row.bonusPoolId).label }}
                  </template>
                </el-table-column>
                <el-table-column prop="id" label="结算单编号" />
                <el-table-column label="报表统计时间">
                  <template slot-scope="scope">
                    <span>{{ scope.row.statementStartTime }} - </span>
                    <span>{{ scope.row.statementEndTime }}</span>
                    <span>{{ issueDesc(scope.row) }}</span>
                  </template>
                </el-table-column>

                <el-table-column prop="statementStatus" label="状态">
                  <template slot-scope="scope">
                    <span :class="statementStatusClass[scope.row.statementStatus]">
                      {{ statementStatus[scope.row.statementStatus] }}
                    </span>
                  </template>
                </el-table-column>
                <el-table-column label="操作" fixed="right" width="120">
                  <template slot-scope="scope">
                    <el-button
                      v-if="
                        scope.row.statementStatus == 2 && checkPermission('BonusStatementExport')
                      "
                      type="text"
                      size="small"
                      @click="exportBonusStatementHandle(scope.row)"
                      >下载</el-button
                    >
                    <el-button
                      v-if="
                        scope.row.statementStatus == 2 &&
                        !scope.row.hasLocked &&
                        checkPermission('BonusStatementRec')
                      "
                      type="text"
                      size="small"
                      @click="reCalculteBonusStatementHandle(scope.row.id)"
                      >重新生成</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </transition>
          </div>
          <div class="pg-pagination-box">
            <el-pagination
              :current-page.sync="pageIndex"
              :page-size="pageSize"
              layout="total, prev, pager, next"
              :total="total"
              @current-change="handleCurrentChange"
            />
          </div>
        </div>
      </div>
    </div>

    <el-dialog
      title="全局配置"
      :visible.sync="globalConfigDialogVisible"
      width="30%"
      :before-close="globalConfigDialogHandleClose"
      :close-on-click-modal="false"
    >
      <template slot="title">
        <span>全局配置</span>

        <el-tooltip placement="top">
          <div slot="content">
            全局配置第一次点保存后将自动生成历史积分结算单，且无法对历史积分结算单进行重算，请先配置好积分结算单位以及活动生产积分分摊比例之后再保存全局配置。
          </div>
          <i class="el-icon-question" />
        </el-tooltip>
      </template>
      <el-form
        ref="globalConfigForm"
        :model="globalConfigForm"
        label-width="180px"
        :rules="globalConfigFormRules"
      >
        <el-form-item v-if="level == 0" label="积分池：" prop="bonusPoolId">
          <el-select
            v-model="globalConfigForm.bonusPoolId"
            clearable
            @change="changebonusPoolHandle"
          >
            <el-option
              v-for="item in bonusPoolOptions"
              :key="item.value"
              :value="item.value"
              :label="item.label"
            />
          </el-select>
        </el-form-item>
        <el-form-item label="账单结算日：" prop="statementDate">
          <span>每月的 </span>
          <el-input-number
            v-model="globalConfigForm.statementDate"
            placeholder=""
            :controls="false"
            :min="1"
            :max="31"
          />
          <span> 日</span>
        </el-form-item>
        <el-form-item label="积分换算：" prop="bonusValue">
          <span>1积分等于 </span>
          <el-input-number
            v-model="globalConfigForm.bonusValue"
            placeholder=""
            :controls="false"
            :precision="5"
            :min="0"
            :max="9999"
          />
          <span> 元</span>
        </el-form-item>
        <el-form-item
          v-if="globalConfigForm.id == 0"
          label="初期结算截至："
          prop="firstIssueEndTime"
        >
          <span slot="label">
            <el-tooltip placement="top">
              <div slot="content">
                指初始化时，历史积分结算数据量较大，为了确保数据的完整性，支持设置一段时间范围（可跨年），作为第一期的积分结算单，后续按正常每月生成报表。
                <br />
                举例：若项目下第一笔积分发生的时间为1941年3月1日，而“初期积分结算截止日”
                设置为2010年3月1日，则从1941年3月1日到2010年3月1日生成整期报表，而2010年3月1日之后的账单按每月正常生成。
              </div>
              <i class="el-icon-question" />
            </el-tooltip>
            <span>初期结算截至：</span>
          </span>

          <el-date-picker
            v-model="globalConfigForm.firstIssueEndTime"
            type="date"
            placeholder="选择日期"
          />
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="globalConfigDialogHandleClose">取 消</el-button>
        <el-button
          v-if="checkPermission('BonusStatementGlobalConfigEdit')"
          type="primary"
          @click="globalConfigSaveHandle"
          >保 存</el-button
        >
      </span>
    </el-dialog>

    <el-dialog
      title="设置活动生产积分分摊比例"
      :visible.sync="rateConfigDialogVisible"
      width="60%"
      :before-close="rateConfigDialogHandleClose"
      :close-on-click-modal="false"
    >
      <el-form
        ref="rateConfigForm"
        :model="rateConfigForm"
        label-width="60px"
        :rules="rateConfigFormRules"
      >
        <el-form-item v-if="level == 0" label="项目">
          <el-select
            v-model="rateConfigForm.projectId"
            clearable
            @change="changeProjectHandle"
            @clear="changeProjectHandle"
          >
            <el-option
              v-for="item in projectOptions"
              :key="item.id"
              :value="item.id"
              :label="item.name"
            />
          </el-select>
        </el-form-item>
        <el-table ref="table" :data="tableUnitData" stripe>
          <el-table-column label="项目名称" prop="projectName" />
          <el-table-column prop="name" label="积分结算单位" />
          <el-table-column label="积分结算单位ID" prop="id">
            <template slot-scope="{ row }">
              <span v-if="row.unitType == 2">{{ row.id }}</span>
              <span v-else />
            </template>
          </el-table-column>
          <el-table-column prop="rate" label="活动生产积分分摊比例">
            <template slot-scope="{ $index }">
              <el-input-number
                v-model="tableUnitData[$index].rate"
                size="small"
                :controls="false"
                :precision="2"
                :min="0"
                :max="9999"
                :disabled="tableUnitData[$index].unitType == 1"
                @change="rateInputHangle"
              />
            </template>
          </el-table-column>
        </el-table>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="rateConfigDialogHandleClose">取 消</el-button>
        <el-button
          v-if="checkPermission('BonusStatementRateConfigEdit')"
          type="primary"
          @click="rateConfigSaveHandle"
          >保 存</el-button
        >
      </span>
    </el-dialog>

    <el-dialog
      title="下载积分结算单"
      :visible.sync="exportDialogVisible"
      width="25%"
      :before-close="exportDialogHandleClose"
      :close-on-click-modal="false"
    >
      <div>
        <el-checkbox
          v-model="checkAll"
          :indeterminate="isIndeterminate"
          @change="handleCheckAllChange"
          >全选</el-checkbox
        >
        <div style="margin: 15px 0" />
        <el-checkbox-group v-model="checkedtables" @change="CheckedTablesChangeHandle">
          <el-row>
            <el-col v-for="item in checkOptions" :key="item" style="margin: 5px 0">
              <el-checkbox :label="item">{{ tablesTypeData[item] }}</el-checkbox>
            </el-col>
          </el-row>
        </el-checkbox-group>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="exportDialogHandleClose">关 闭</el-button>
        <el-button type="primary" @click="exportSaveHandle">下 载</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getGroupPool } from "@/api/project/index";
import { statementStatus, statementStatusClass } from "@/utils/enum.js";
import {
  getBonusStatementList,
  saveGlobalConfig,
  getGlobalConfig,
  reCalculteBonusStatement,
  getBonusStatementUnitList,
  saveStatementUnitRateConfig,
  exportExcelsBonusStatement
} from "@/api/bonusstatement/index";
import { getProjectOptions } from "@/api/memberpool/index";
export default {
  name: "BonusStatement", // 积分结算单位
  components: {},
  props: {},
  data() {
    return {
      searchForm: {},
      loading: false,
      tableData: [],
      tableUnitData: [],
      total: 0,
      pageIndex: 0,
      pageSize: 10,
      bonusPoolOptions: [],
      projectOptions: [],
      statementStatusOptions: Object.entries(statementStatus),
      rules: {},
      globalConfigDialogVisible: false,
      globalConfigForm: {
        id: 0,
        statementDate: 1,
        bonusValue: 0
      },
      globalConfigFormRules: {
        bonusPoolId: [{ required: true, message: "请选择积分池", trigger: "blur" }],
        statementDate: [{ required: true, message: "请输入账单结算日", trigger: "blur" }],
        bonusValue: [{ required: true, message: "请输入积分换算", trigger: "blur" }],
        firstIssueEndTime: [{ required: true, message: "请选择初期结算日期", trigger: "blur" }]
      },
      rateConfigDialogVisible: false,
      rateConfigForm: {
        id: 0,
        statementDate: null,
        bonusValue: null
      },
      rateConfigFormRules: {},
      statementStatus,
      statementStatusClass,
      exportDialogVisible: false,
      checkOptions: [1, 2, 3, 4, 5, 6, 7],
      tablesTypeData: {
        1: "积分明细总表",
        2: "积分对账单明细表",
        3: "活动生产积分汇总表",
        4: "消费生产积分汇总表",
        5: "积分结算表",
        6: "历史出账表",
        7: "结算单位表"
      },
      checkedtables: [],
      checkAll: false,
      exportForm: {},
      isIndeterminate: true
    };
  },
  created() {},
  async mounted() {
    await this.initBonusPoolList();
    this.searchHandle();
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
    // 所在层级 0：积分池层，1：项目层
    level: function () {
      const { projectId } = this.$route.query;
      return projectId && projectId != "" ? 1 : 0;
    },
    showGlobalConfig: function () {
      if (this.level == 0) {
        return true;
      }

      const basicSetting = this.$store.getters.projectInfo[this.projectId];

      return basicSetting.businessPoolType == 3;
    }
  },
  methods: {
    async initBonusPoolList() {
      await getGroupPool({ groupId: this.groupId }).then(res => {
        if (res && res.bizCode == 1) {
          const poolList = res.data;
          poolList.forEach(pool => {
            if (pool.businessType != 1) {
              this.bonusPoolOptions.push({
                label: pool.name,
                value: pool.id
              });
            }
          });
        }
      });
    },
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.getList();
    },
    searchHandle() {
      this.pageIndex = 1;
      this.prePageIndex = 1;
      this.total = 0;
      this.tableData = [];
      this.getList();
    },
    // 列表查询
    getList(data) {
      this.loading = true;

      const { pageIndex, pageSize } = this,
        submitdata = {
          ...this.searchForm,
          groupId: this.groupId,
          // projectId: this.projectId,
          pageIndex,
          pageSize
        };

      const bonusPoolId =
        this.projectId != ""
          ? this.$store.state.user.projectInfo[this.projectId].bonusPoolId
          : this.searchForm.bonusPoolId;
      submitdata.bonusPoolId = bonusPoolId;
      if (submitdata.statementTime != null) {
        submitdata.statementStartTime = submitdata.statementTime[0];
        submitdata.statementEndTime = submitdata.statementTime[1];
      }
      data = data || submitdata;
      getBonusStatementList(data).then(res => {
        this.loading = false;
        if (res && res.bizCode == 1) {
          this.tableData = res.data.list;
          this.total = res.data.totalCount;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    globalConfigHandle() {
      this.globalConfigDialogVisible = true;
      if (this.level == 1) {
        this.globalConfigForm.bonusPoolId =
          this.$store.state.user.projectInfo[this.projectId].bonusPoolId;
        this.changebonusPoolHandle(this.globalConfigForm.bonusPoolId);
      }
    },
    globalConfigSaveHandle() {
      this.$refs["globalConfigForm"].validate(async valid => {
        if (valid) {
          const data = {
            id: 0,
            groupId: this.groupId,
            projectId: 0,
            crmType: 3,
            ...this.globalConfigForm
          };

          if (data.id == 0) {
            this.$confirm("初期积分结算截止日保存后无法进行修改，确定要保存吗?", "提示", {
              confirmButtonText: "确定",
              cancelButtonText: "取消",
              type: "warning"
            })
              .then(() => {
                saveGlobalConfig(data).then(res => {
                  if (res && res.bizCode == 1) {
                    this.$message.success("保存成功");
                    this.globalConfigDialogVisible = false;
                    this.resetGlobalConfigForm(true);
                  } else {
                    this.$message.error(res.msg);
                  }
                });
              })
              .catch(() => {
                this.$message({
                  type: "info",
                  message: "已取消"
                });
              });
          } else {
            saveGlobalConfig(data).then(res => {
              if (res && res.bizCode == 1) {
                this.$message.success("保存成功");
                this.globalConfigDialogVisible = false;
                this.resetGlobalConfigForm(true);
              } else {
                this.$message.error(res.msg);
              }
            });
          }
        }
      });
    },
    changebonusPoolHandle(bonusPoolId) {
      if (!bonusPoolId) {
        this.resetGlobalConfigForm(false);
        return;
      }
      const submitData = {
        groupId: this.groupId,
        bonusPoolId: bonusPoolId,
        projectId: 0
      };
      getGlobalConfig(submitData).then(res => {
        if (res && res.bizCode == 1) {
          const data = res.data;
          if (data == null) {
            this.resetGlobalConfigForm(false);
          } else {
            this.globalConfigForm.id = res.data.id;
            this.globalConfigForm.bonusValue = res.data.bonusValue;
            this.globalConfigForm.statementDate = res.data.statementDate;
          }
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    resetGlobalConfigForm(isReSetBonusPoolId) {
      if (isReSetBonusPoolId) {
        this.globalConfigForm.bonusPoolId = "";
      }

      this.globalConfigForm.id = 0;
      this.globalConfigForm.bonusValue = 0;
      this.globalConfigForm.statementDate = 1;
    },
    globalConfigDialogHandleClose() {
      this.globalConfigDialogVisible = false;
      this.resetGlobalConfigForm(true);
    },
    issueDesc(item) {
      if (item == null) {
        return "";
      }

      if (item.statementStatus == 2 && !item.hasLocked) {
        return "（本期）";
      }
      return "";
    },
    reCalculteBonusStatementHandle(id) {
      this.$confirm("是否重新生成积分结算单?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          const data = { id: id };
          reCalculteBonusStatement(data).then(res => {
            if (res && res.bizCode == 1) {
              this.$message.success("提交成功");
              this.globalConfigDialogVisible = false;
              this.searchHandle();
            } else {
              this.$message.error(res.msg);
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消"
          });
        });
    },
    rateConfigHandle() {
      this.rateConfigForm.projectId = null;
      this.tableUnitData = [];

      getProjectOptions({ groupId: this.groupId }).then(res => {
        if (res && res.bizCode == 1) {
          const data = res.data;
          if (data != null) {
            this.projectOptions = res.data;
          }
          if (this.level == 1) {
            this.changeProjectHandle(this.projectId);
          }
        } else {
          this.$message.error(res.msg);
        }
      });

      this.rateConfigDialogVisible = true;
    },
    rateConfigDialogHandleClose() {
      this.rateConfigDialogVisible = false;
    },
    rateConfigSaveHandle() {
      if (this.tableUnitData == null || this.tableUnitData.length == 0) {
        this.$message.error("未获取到提交数据");
        return;
      }

      const rateConfigList = [];
      this.tableUnitData.forEach(unit => {
        rateConfigList.push({
          unitId: unit.id,
          unitType: unit.unitType,
          rate: unit.rate
        });
      });
      const data = {
        groupId: this.groupId,
        projectId: this.tableUnitData[0].projectId,
        rateConfigList: rateConfigList
      };
      // 保存结算单位分摊比例配置
      saveStatementUnitRateConfig(data).then(res => {
        if (res.bizCode == 1) {
          this.$message.success("保存成功");
          this.rateConfigDialogVisible = false;
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    changeProjectHandle(projectId) {
      if (!projectId) {
        this.tableUnitData = [];
        return;
      }
      const projectName = this.projectOptions.find(t => t.id == projectId).name;
      const data = {
        groupId: this.groupId,
        projectId: projectId,
        pageIndex: 1,
        pageSize: 5000
      };

      // 获取积分结算单元列表
      getBonusStatementUnitList(data)
        .then(res => {
          this.loading = false;
          if (res && res.bizCode == 1) {
            this.tableUnitData = res.data.list;
            this.tableUnitData.forEach(item => {
              item.projectName = projectName;
            });
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(error => {
          this.loading = false;
        });
    },
    // 活动生产积分分摊比例变更
    rateInputHangle(val, oldVal) {
      let otherTotalRate = 0;
      this.tableUnitData.forEach((item, index) => {
        if (item.unitType != 1) {
          otherTotalRate += Number(item.rate);
        }
      });
      this.tableUnitData[0].rate = 100 - otherTotalRate;
    },
    // 导出弹窗
    exportBonusStatementHandle(obj) {
      this.exportForm.bonusPoolId = obj.bonusPoolId;
      this.exportForm.id = obj.id;
      this.exportDialogVisible = true;
    },
    exportDialogHandleClose() {
      this.checkedtables = [];
      this.exportDialogVisible = false;
      this.isIndeterminate = true;
    },
    CheckedTablesChangeHandle(value) {
      const checkedCount = value.length;
      this.checkAll = checkedCount === this.checkOptions.length;
      this.isIndeterminate = checkedCount > 0 && checkedCount < this.checkOptions.length;
    },
    handleCheckAllChange(val) {
      this.isIndeterminate = false;
      this.checkedtables = val ? this.checkOptions : [];
    },
    exportSaveHandle() {
      if (this.checkedtables.length == 0) {
        this.$message.error("请先选择需要下载的列表");
        return;
      }

      const data = {
        bonusStatementId: this.exportForm.id,
        groupId: this.groupId,
        bonusPoolId: this.exportForm.bonusPoolId,
        projectId: this.projectId > 0 ? this.projectId : 0,
        exportFiles: this.checkedtables
      };

      exportExcelsBonusStatement(data).then(res => {
        if (res && res.bizCode == 1) {
          this.$message.success("下载生成，请稍候去下载中心查看");
          this.exportDialogHandleClose();
        } else {
          this.$message.error(res.msg);
        }
      });
    }
  }
};
</script>

<style>
</style>

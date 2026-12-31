<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form ref="form" :model="form" label-width="170px" class="search-form" size="large">
            <el-row>
              <!-- <el-col :span="8">
                <el-form-item label="集团">
                  <el-select
                    v-model="form.groupId"
                    style="width: 100%"
                    filterable
                    clearable
                    :filter-method="filterGroup"
                    placeholder="请输入集团ID或名称搜索"
                    @change="groupIdChange"
                  >
                    <el-option
                      v-for="item in tempGroupList"
                      :key="item.id"
                      :label="`[${item.id}] ${item.name}`"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col> -->
              <el-col :span="8">
                <el-form-item v-if="isGroupPage" label="项目">
                  <el-select v-model="form.projectId" style="width: 100%" filterable clearable :disabled="isProjectPage"
                    :filter-method="filterProject" placeholder="请输入项目ID或名称搜索" @change="projectIdChange">
                    <el-option v-for="item in tempProjectList" :key="item.id" :label="`[${item.id}] ${item.name}`"
                      :value="item.id" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业务实体ID">
                  <el-input v-model="form.bizRefId" maxlength="50" placeholder="请输入业务实体ID" clearable />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="表名">
                  <el-select v-model="form.tableName" placeholder="请输入或选择表名" allow-create filterable clearable
                    style="width: 100%">
                    <el-option v-for="item in tableList" :key="item.value" :label="item.label" :value="item.value" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8" class="custom-datetime">
                <el-form-item label="操作时间">
                  <el-date-picker v-model="form.operateTime" style="width: 100%" type="datetimerange"
                    :picker-options="pickerOptions" value-format="yyyy-MM-dd HH:mm:ss" range-separator="至"
                    start-placeholder="开始时间" end-placeholder="结束时间" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="操作人名称">
                  <el-input v-model="form.operator" maxlength="50" placeholder="请输入操作人名称" clearable />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button icon="el-icon-search" round size="small" @click="searchHandle">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="pg-operation-box" />
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="table" :data="tableData" stripe>
              <el-table-column prop="groupId" label="集团ID" width="80px" fixed />
              <el-table-column prop="groupName" label="集团名称" />
              <el-table-column prop="projectId" label="项目ID" width="100px">
                <template slot-scope="scope">
                  <span v-if="scope.row.projectId && scope.row.projectId > 0">
                    {{ scope.row.projectId }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column prop="projectName" label="项目名称" />
              <el-table-column prop="bizRefId" label="业务实体ID" />
              <el-table-column prop="tableName" label="表名" width="200px" />
              <el-table-column prop="tableNameCN" label="表中文名" />
              <el-table-column prop="operatorId" label="操作人ID" width="80px">
                <template slot-scope="scope">
                  <span v-if="scope.row.operatorId && scope.row.operatorId > 0">
                    {{ scope.row.operatorId }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column prop="operator" label="操作人名称" />
              <el-table-column prop="operateTime" label="操作时间" width="180px" />
              <el-table-column label="操作" width="220px" fixed="right">
                <template slot-scope="scope">
                  <el-button type="text" size="small" @click="handleDetailClick(scope.row)">查看明细</el-button>
                  <el-button type="text" size="small" @click="handleDefaultDiffClick(scope.row)">操作明细</el-button>
                  <el-button type="text" size="small" @click="handleCustomDiffClick(scope.row)">自定义对比</el-button>
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!loading && !tableData.length" />
        </div>
        <div v-if="total" class="pg-pagination-box">
          <el-pagination :current-page.sync="page.pageIndex" :page-size="page.pageSize"
            layout="total, prev, pager, next" :total="total" @current-change="handleCurrentChange" />
        </div>
      </div>
    </div>
    <el-dialog title="日志详情" :visible.sync="dialog.detail.visible" :append-to-body="true" :destroy-on-close="true">
      <OplogDetail v-model="dialog.detail.data" />
    </el-dialog>
    <el-dialog title="日志对比" :visible.sync="dialog.diff.visible" :append-to-body="true" :destroy-on-close="true">
      <OplogDiffDetail v-model="dialog.diff.data" />
    </el-dialog>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getAllGroups, getAllProjects } from "@/api/group/index";
import { getGroupProjects } from "@/api/project/index";
import { getOpLogs, getOpLogDetail, getDefaultDiff } from "@/api/oplog/index";
import OplogDetail from "./detail";
import OplogDiffDetail from "./diffdetail";

export default {
  components: { OplogDetail, OplogDiffDetail },
  data () {
    return {
      form: {
        groupId: null,
        projectId: null,
        tableName: "",
        bizRefId: null,
        operator: null,
        // operateTimeStart: null,
        // operateTimeEnd: null,
        operateTime: []
      },
      loading: false,
      tableData: [],
      groupList: [],
      tempGroupList: [],
      projectList: [],
      tempProjectList: [],
      total: 0,
      page: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10
      },
      pickerOptions: {
        shortcuts: [
          {
            text: "最近一周",
            onClick (picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近一个月",
            onClick (picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近三个月",
            onClick (picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
              picker.$emit("pick", [start, end]);
            }
          }
        ]
      },
      dialog: {
        detail: { visible: false, data: {} },
        diff: { visible: false, data: [{}] }
      },
      tableList: [
        { value: "active_bonus_rule", label: "active_bonus_rule（活跃积分规则）" },
        { value: "app_key", label: "app_key（open接口验签）" },
        { value: "bonus_activity_rule", label: "bonus_activity_rule（消费积分活动规则）" },
        { value: "bonus_clear_remind_inform", label: "bonus_clear_remind_inform（积分清零提醒）" },
        { value: "bonus_config", label: "bonus_config（积分配置）" },
        { value: "bonus_limit", label: "bonus_limit（积分上限）" },
        { value: "bonus_limit_shop", label: "bonus_limit_shop（积分上限（单商户））" },
        { value: "bonus_rule", label: "bonus_rule（消费积分规则）" },
        { value: "bonus_rule_setting", label: "bonus_rule_setting（消费积分活动规则配置）" },
        { value: "business_pool", label: "business_pool（业务池）" },
        { value: "category", label: "category（业态）" },
        { value: "grade_change_rule", label: "grade_change_rule（会员升降级规则）" },
        { value: "grade_condition", label: "grade_condition（升降级规则条件）" },
        { value: "member_card_config", label: "member_card_config（会员卡等级）" },
        { value: "member_pool_config", label: "member_pool_config（会员池配置）" },
        {
          value: "member_upde_remind_setting",
          label: "member_upde_remind_setting（升降级预提醒设置）"
        },
        { value: "open_config", label: "open_config（开放平台配置 ）" },
        { value: "organize", label: "organize（集团）" },
        { value: "project", label: "project（项目）" },
        { value: "region", label: "region（区域表（省市区））" },
        { value: "return_bonus_rule", label: "return_bonus_rule（退货退积分规则）" },
        { value: "risk_bonus_rule", label: "risk_bonus_rule（异常积分规则 ）" },
        { value: "risk_setting", label: "risk_setting（风控基础设置）" },
        { value: "shop", label: "shop（商户）" },
        { value: "sms_sender_config", label: "sms_sender_config（短信发送配置 ）" }
      ]
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
    isGroupPage: function () {
      return this.$route.query.appId && this.$route.query.appId == 9;
    },
    isProjectPage: function () {
      return this.$route.query.appId && this.$route.query.appId == 5;
    }
  },
  activated () {
    this.form.groupId = this.groupId;
    this.form.projectId = this.projectId;
    this.getGroupProjects(this.groupId);
    // this.getAllGroups();
    this.getOpLogs();
  },
  created () { },
  mounted () {
    this.form.groupId = this.groupId;
    this.form.projectId = this.projectId;
    this.getGroupProjects(this.groupId);
    // this.getAllGroups();
    this.getOpLogs();
  },
  methods: {
    // 获取所有项目
    getAllProjects () {
      getAllProjects({}).then(res => {
        const { data } = res || {};
        this.projectList = this.tempProjectList = data;
      });
    },
    // 获取所有项目
    getAllGroups () {
      getAllGroups().then(res => {
        const { data } = res || {};
        this.groupList = this.tempGroupList = data;
      });
    },
    // 获取集团下的项目
    getGroupProjects (groupId) {
      getGroupProjects({ groupId }).then(res => {
        const { data } = res || {};
        this.projectList = this.tempProjectList = data;
        // 清空项目下拉组件数据
        this.form.groupId = this.groupId;
        this.form.projectId = this.projectId;
      });
    },
    // 集团ID选中值变化时
    groupIdChange (val) {
      if (val == "") {
        this.getAllProjects();
      } else {
        this.getGroupProjects(val);
      }
      this.tempGroupList = this.groupList;
    },
    // 项目ID选中值变化时
    projectIdChange (val) {
      this.tempProjectList = this.projectList;
    },
    handleCurrentChange (currentpage) {
      this.page.prePageIndex = currentpage;
      this.page.pageIndex = currentpage;
      this.getOpLogs();
    },
    // 过滤集团
    filterGroup (val) {
      if (val) {
        this.tempGroupList = this.groupList.filter(item => {
          if (!!~item.id.toString().indexOf(val) || !!~item.name.indexOf(val)) {
            return true;
          }
        });
      } else {
        this.tempGroupList = this.groupList;
      }
    },
    // 过滤项目
    filterProject (val) {
      if (val) {
        this.tempProjectList = this.projectList.filter(item => {
          if (!!~item.id.toString().indexOf(val) || !!~item.name.indexOf(val)) {
            return true;
          }
        });
      } else {
        this.tempProjectList = this.projectList;
      }
    },
    // 搜索
    searchHandle () {
      this.total = 0;
      this.tableData = [];
      this.page.prePageIndex = 1;
      this.page.pageIndex = 1;
      this.getOpLogs();
    },
    getOpLogs () {
      this.loading = true;

      const submitData = {
        ...this.page,
        groupId: this.form.groupId,
        projectId: this.form.projectId,
        tableName: this.form.tableName,
        bizRefId: this.form.bizRefId,
        operator: this.form.operator
      };
      if (this.form.operateTime && this.form.operateTime.length === 2) {
        submitData.operateTimeStart = this.form.operateTime[0];
        submitData.operateTimeEnd = this.form.operateTime[1];
      }

      getOpLogs(submitData).then(res => {
        let { bizCode, data, msg } = res || {},
          { list, totalCount } = data || {};

        this.total = totalCount;
        this.tableData = list;
        this.loading = false;

        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
      });
    },
    getDefaultDiff (val) {
      const submitData = {
        id: val.id,
        operateTime: val.operateTime,
        tableName: val.tableName,
        bizRefId: val.bizRefId
      };
      getDefaultDiff(submitData).then(res => {
        const { bizCode, data, msg } = res || {};

        this.dialog.diff.data = data;

        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
      });
    },
    // 查询操作日志详情
    handleDetailClick (val) {
      this.dialog.detail.visible = true;
      this.dialog.detail.data = val;
    },
    // 查询操作明细
    handleDefaultDiffClick (val) {
      this.getDefaultDiff(val);
      this.$nextTick(() => {
        this.dialog.diff.visible = true;
      });
    },
    // 跳转到自定义对比列表页
    handleCustomDiffClick (val) {
      const appId = this.$route.query.appId;
      const path = this.$route.path;
      if (path == "/oplog/list") {
        this.$router.push({
          path: `/oplog/difflist`,
          query: {
            orgId: val.groupId,
            projectId: val.projectId,
            tableName: val.tableName,
            bizRefId: val.bizRefId,
            appId
          }
        });
      } else {
        this.$router.push({
          path: `/oplog/project/difflist`,
          query: {
            orgId: val.groupId,
            projectId: val.projectId,
            tableName: val.tableName,
            bizRefId: val.bizRefId,
            appId
          }
        });
      }
    }
  }
};
</script>
<style scoped>
.custom-datetime>>>.el-range-editor .el-range-input {
  font-size: 12px;
}
</style>

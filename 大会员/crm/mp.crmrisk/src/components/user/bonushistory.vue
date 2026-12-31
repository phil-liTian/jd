<template>
  <div>
    <el-form ref="form" size="large" label-width="130px" class="mg-b-20">
      <el-row>
        <el-col :span="8">
          <el-form-item label="可用项目">
            <el-select
              style="width: 100%"
              v-model="searchData.projectId"
              clearable
              filterable
              placeholder="请选择项目"
            >
              <el-option
                :value="item.id"
                :label="item.name"
                v-for="item in groupProjects"
                :key="item.id"
              ></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8" v-if="!projectId">
          <el-form-item label="积分池">
            <el-select
              v-model="searchData.bonusPoolId"
              style="width: 100%"
              clearable
              placeholder="请选择状态"
            >
              <el-option
                :value="item.id"
                :label="item.name"
                v-for="item in bonusPools"
                :key="item.id"
              ></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="积分类型">
            <el-select
              v-model="searchData.bonusAction"
              style="width: 100%"
              clearable
              placeholder="请选择状态"
            >
              <el-option
                :value="item.code"
                :label="item.desc"
                v-for="item in bonusActions"
                :key="item.code"
              ></el-option>
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12" v-if="projectId">
          <el-form-item label="积分变更时间">
            <el-date-picker
              v-model="bonusTime"
              type="daterange"
              value-format="yyyy-MM-dd HH:mm:ss"
              :default-time="['00:00:00', '23:59:59']"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              @change="bonusPickHandle"
            ></el-date-picker>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="8">
          <el-form-item>
            <el-button size="small" @click="searchHandle" icon="el-icon-search" round>搜索</el-button>
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>
    <el-table v-loading="history.loading" :data="history.tableData" ref="multipleTable" stripe>
      <el-table-column prop="projectName" label="项目"></el-table-column>/*项目层里的会员详情页没有积分池，集团层里用户详情页有积分池（共用一个积分变更记录组件）*/
      <template v-if="!projectId">
        <el-table-column prop="bonusPoolName" label="积分池"></el-table-column>
      </template>
      <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
      <el-table-column prop="mobile" label="手机号"></el-table-column>
      <el-table-column prop="bonus" label="变动积分值">
        <template slot-scope="{row}">
          <span :class="row.bonus>0?'status-green':'status-red'">{{row.bonus}}</span>
        </template>
      </el-table-column>
      <el-table-column prop="actionName" label="积分变更类型"></el-table-column>
      <el-table-column prop="bonusTime" label="积分变更时间"></el-table-column>
      <el-table-column prop="bhuDesc" label="积分变更备注"></el-table-column>
      <el-table-column label="状态">
        <template slot-scope="scope">
          <span :class="statusClass[scope.row.auditStatus]">
            {{
            auditStatus[scope.row.auditStatus]
            }}
          </span>
        </template>
      </el-table-column>
    </el-table>
    <div class="pg-pagination-box" v-if="history.total">
      <el-pagination
        @current-change="handleCurrentChange"
        :current-page.sync="history.currentPage"
        :page-size="history.pageSize"
        layout="total, prev, pager, next"
        :total="history.total"
      ></el-pagination>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { auditStatus, statusClass } from "@/utils/enum";
import { getBonusHistory, getBonusActions } from "@/api/user/index";
export default {
  name: "BonusHistory",
  props: {
    groupProjects: {
      type: Array,
      value: [],
    },
    bonusPools: {
      type: Array,
      value: [],
    },
    isGroup: {
      type: Boolean,
      value: false,
    },
  },
  data() {
    return {
      searchData: {
        projectId: "",
      },
      bonusActions: [],
      bonusTime: [],
      history: {
        pageIndex: 1,
        pageSize: 10,
        currentPage: 1,
        prePageIndex: 1,
        total: 0,
        loading: true,
        tableData: [],
      },
      statusClass,
      auditStatus,
    };
  },
  mounted() {
    if (!this.isGroup) {
      this.searchData.projectId = this.projectId;
    }
    this.getBonusHistory();
    this.getBonusActions();
  },
  computed: {
    ...mapGetters(["groupId", "projectId", "userId", "memberId"]),
  },
  methods: {
    bonusPickHandle(res) {
      this.searchData.bonusTimeStart = (res && res[0]) || "";
      this.searchData.bonusTimeEnd = (res && res[1]) || "";
    },
    handleCurrentChange(currentpage) {
      this.history.pageIndex = currentpage;
      this.history.prePageIndex = currentpage;
      this.getBonusHistory();
    },
    searchHandle() {
      this.history.total = 0;
      this.history.loading = true;
      this.history.tableData = [];
      this.history.prePageIndex = 1;
      this.history.pageIndex = 1;
      this.getBonusHistory();
    },
    //获取积分变更记录
    getBonusHistory() {
      let { userId, memberId, groupId, projectId, isGroup } = this,
        { pageIndex, pageSize, prePageIndex } = this.history,
        data = {
          pageIndex,
          pageSize,
          prePageIndex,
          userId,
          memberId,
          groupId,
          ...this.searchData,
        };
      data = isGroup ? data : { ...data, projectId };

      getBonusHistory(data).then((res) => {
        let { bizCode, data, msg } = res || {},
          { list, totalCount } = data || {};
        this.history.tableData = list;
        this.history.total = totalCount;
        this.history.loading = false;
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning",
          });
        }
      });
    },
    getBonusActions() {
      getBonusActions({}).then((res) => {
        let { data } = res || {};
        this.bonusActions = data || [];
      });
    },
  },
};
</script>
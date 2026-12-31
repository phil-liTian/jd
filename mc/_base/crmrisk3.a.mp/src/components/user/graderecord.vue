<template>
  <div>
    <el-form ref="form" size="large" label-width="130px" class="mg-b-20">
      <el-row>
        <el-col :span="8" v-if="!projectId">
          <el-form-item label="会员池">
            <el-select
              v-model="searchData.memberPoolId"
              style="width: 100%"
              clearable
              placeholder="请选择状态"
            >
              <el-option
                :value="item.id"
                :label="item.name"
                v-for="item in memberPools"
                :key="item.id"
              ></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="等级变更类型">
            <el-select
              v-model.number="searchData.gradeChangeType"
              style="width: 100%"
              clearable
              placeholder="请选择状态"
            >
              <el-option :value="1" label="自动升降级"></el-option>
              <el-option :value="2" label="手动调整"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="12" v-if="projectId">
          <el-form-item label="变更时间">
            <el-date-picker
              v-model="gradeTime"
              type="daterange"
              value-format="yyyy-MM-dd HH:mm:ss"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              @change="gradePickHandle"
              :default-time="['00:00:00', '23:59:59']"
            ></el-date-picker>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item>
            <el-button size="small" @click="searchHandle" icon="el-icon-search" round>搜索</el-button>
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>
    <el-table v-loading="history.loading" :data="history.tableData" ref="multipleTable" stripe>
      <el-table-column prop="memberPoolName" label="会员池"></el-table-column>
      <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
      <el-table-column prop="mobile" label="手机号"></el-table-column>
      <el-table-column prop="gradeChangeType" label="等级变更类型">
        <template slot-scope="scope">{{ gradeChangeType[scope.row.gradeChangeType] }}</template>
      </el-table-column>
      <el-table-column prop="titleBefore" label="变更前等级"></el-table-column>
      <el-table-column prop="titleAfter" label="变更后等级"></el-table-column>
      <el-table-column prop="createTime" label="等级变更时间"></el-table-column>
      <el-table-column prop="remark" label="等级变更备注"></el-table-column>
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
import { getMemberGradeRecord } from "@/api/user/index";
import { gradeChangeType } from "@/utils/enum";
export default {
  name: "GradeRecord",
  props: {
    memberPools: {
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
        createTimeStart: "",
        createTimeEnd: "",
      },
      gradeTime: [],
      gradeChangeType,
      history: {
        pageIndex: 1,
        pageSize: 10,
        currentPage: 1,
        prePageIndex: 1,
        total: 0,
        loading: true,
        tableData: [],
      },
    };
  },
  mounted() {
    this.getMemberGradeRecord();
  },
  computed: {
    ...mapGetters(["groupId", "userId", "projectId", "memberId"]),
  },
  methods: {
    gradePickHandle(res = []) {
      this.searchData.createTimeStart = (res && res[0]) || "";
      this.searchData.createTimeEnd = (res && res[1]) || "";
    },
    handleCurrentChange(currentpage) {
      this.history.pageIndex = currentpage;
      this.history.prePageIndex = currentpage;
      this.getMemberGradeRecord();
    },
    searchHandle() {
      this.history.total = 0;
      this.history.loading = true;
      this.history.tableData = [];
      this.history.prePageIndex = 1;
      this.history.pageIndex = 1;
      this.getMemberGradeRecord();
    },
    getMemberGradeRecord() {
      let { userId, groupId, memberId, projectId, isGroup } = this,
        { pageIndex, pageSize, prePageIndex } = this.history,
        data = {
          pageIndex,
          pageSize,
          prePageIndex,
          userId,
          groupId,
          memberId,
          ...this.searchData,
        };
      data = isGroup ? data : { ...data, projectId };
      
      getMemberGradeRecord(data).then((res) => {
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
  },
};
</script>
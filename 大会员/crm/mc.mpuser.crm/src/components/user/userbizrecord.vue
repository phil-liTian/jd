<template>
  <div>
    <div class="pg-result-box">
      <el-table
        v-loading="history.loading"
        :data="history.tableData"
        ref="multipleTable"
        stripe
      >
        <el-table-column prop="userId" label="用户Id"></el-table-column>
        <el-table-column prop="mobile" label="手机号"></el-table-column>
        <el-table-column label="操作类型">
          <template slot-scope="scope">{{
            busStatus[scope.row.busStatus]
          }}</template>
        </el-table-column>
        <el-table-column prop="creater" label="操作人"></el-table-column>
        <el-table-column prop="createTime" label="操作时间"></el-table-column>
        <el-table-column prop="remark" label="操作备注"></el-table-column>
      </el-table>
    </div>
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
import { getUserBizRecord } from "@/api/user/index";
import { busStatus } from "@/utils/enum";
export default {
  name: "UserBizRecord",
  data() {
    return {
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
  computed: {
    ...mapGetters(["userId"]),
    busStatus() {
      return busStatus;
    },
  },
  mounted() {
    this.getUserBizRecord();
  },
  methods: {
    handleCurrentChange() {
      this.history.pageIndex = currentpage;
      this.history.prePageIndex = currentpage;
      this.getUserBizRecord();
    },
    getUserBizRecord() {
      let { userId } = this,
        data = { ...this.history, userId };
      getUserBizRecord(data).then((res) => {
        let { bizCode, data, msg } = res || {},
          { list, totalCount } = data || {};

        this.history.tableData = list;
        this.history.total = totalCount;
        this.history.loading = false;
      });
    },
  },
};
</script>
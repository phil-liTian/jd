<template>
  <div>
    <el-table
      v-loading="history.loading"
      :data="history.tableData"
      ref="multipleTable"
      stripe
    >
      <el-table-column prop="newMobile" label="变更后手机"></el-table-column>
      <el-table-column prop="oldMobile" label="变更前手机"></el-table-column>
      <el-table-column prop="updateTime" label="变更时间"></el-table-column>
      <el-table-column prop="updater" label="操作人"></el-table-column>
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
import { getChangeMobileHistory } from "@/api/user/index";
export default {
  name: "ChangeMobileHistory",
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
  },
  mounted() {
    this.getChangeMobileHistory();
  },
  methods: {
    handleCurrentChange(currentpage) {
      this.history.pageIndex = currentpage;
      this.history.prePageIndex = currentpage;
      this.getChangeMobileHistory();
    },
    getChangeMobileHistory() {
      let { userId } = this,
        data = { ...this.history, userId };
      getChangeMobileHistory(data).then((res) => {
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
<template>
  <div>
    <div class="pg-result-box">
      <el-table
        v-loading="history.loading"
        :data="history.tableData"
        ref="multipleTable"
        stripe
      >
        <el-table-column prop="clearBonus" label="即将清零积分"></el-table-column>
        <el-table-column prop="clearTime" label="清零时间"></el-table-column>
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
import { getPoints } from "@/api/user/index";
export default {
  name: "BonusClear",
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
    ...mapGetters(["userId","projectId","groupId"]),
  },
  mounted() {
    this.getPoints();
  },
  methods: {
    handleCurrentChange() {
      this.history.pageIndex = currentpage;
      this.history.prePageIndex = currentpage;
      this.getPoints();
    },
    getPoints() {
      let bonusPoolId=this.$store.state.user.projectInfo[this.projectId].bonusPoolId;
      let { groupId,userId } = this,
        submitdata = {
          ...this.history,
          bonusPoolId,
          groupId,
          userId
        };
      getPoints(submitdata).then(res => {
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
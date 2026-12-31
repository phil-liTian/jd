<template>
  <div>
    <el-table
      v-loading="biz.loading"
      :data="biz.tableData"
      ref="multipleTable"
      stripe
    >
      <el-table-column prop="memberPoolName" label="会员池"></el-table-column>
      <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
      <el-table-column prop="mobile" label="手机号"></el-table-column>
      <el-table-column label="操作类型">
        <template slot-scope="scope">{{
          busStatus[scope.row.busStatus]
        }}</template>
      </el-table-column>
      <el-table-column label="操作人" prop="creater"></el-table-column>
      <el-table-column label="操作时间" prop="createTime"></el-table-column>
      <el-table-column label="操作备注" prop="remark"></el-table-column>
    </el-table>
    <div class="pg-pagination-box" v-if="biz.total">
      <el-pagination
        @current-change="bizhandleCurrentChange"
        :current-page.sync="biz.currentPage"
        :page-size="biz.pageSize"
        layout="total, prev, pager, next"
        :total="biz.total"
      ></el-pagination>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getMemberBizRecord } from "@/api/user/index";
import { busStatus } from "@/utils/enum";
export default {
  name: "MemberBizRecord",
  data() {
    return {
      biz: {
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
    ...mapGetters(["userId","memberId"]),
    busStatus() {
      return busStatus;
    },
  },
  mounted() {
    this.getMemberBizRecord();
  },
  methods: {
    //冻结解冻记录
    bizhandleCurrentChange() {
      this.biz.pageIndex = currentpage;
      this.biz.searchData.prePageIndex = currentpage;
      this.getMemberBizRecord();
    },
    //获取冻结解冻记录
    getMemberBizRecord() {
      let memberId = this.$route.query.memberId || this.memberId,
        { pageIndex, pageSize, prePageIndex } = this.biz,
        data = {
          pageIndex,
          pageSize,
          prePageIndex,
          memberId: Number(memberId),
        };
      getMemberBizRecord(data).then((res) => {
        let { bizCode, data, msg } = res,
          { totalCount, list } = data || {};

        this.biz.tableData = list;
        this.biz.total = totalCount;
        this.biz.loading = false;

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

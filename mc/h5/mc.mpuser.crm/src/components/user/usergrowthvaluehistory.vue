<template>
  <div>
    <el-table
      v-loading="loading"
      :data="tableData"
      ref="multipleTable"
      stripe
    >
      <el-table-column prop="projectName" label="项目"/>
      <el-table-column prop="memberPoolId" label="会员池ID"/>
      <el-table-column prop="memberPoolName" label="会员池名称"/>
      <el-table-column label="变动类型">
        <template slot-scope="scope">
          {{ changeTypeEnum[scope.row.changeType] }}
        </template>
      </el-table-column>
      <el-table-column prop="growthValue" label="变动成长值"/>
      <el-table-column prop="createTime" label="变动时间"/>
      <el-table-column prop="expireTime" label="过期时间"/>
      <el-table-column prop="consumeSceneName" label="消费场景"/>
    </el-table>
    <div class="pg-pagination-box" v-if="total">
      <el-pagination
        :current-page.sync="currentPage"
        :page-size="pageSize"
        layout="total, prev, pager, next"
        :total="total"
        @current-change="handleCurrentChange"
      />
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getUserHistorys} from "@/api/growthvalue/index";
import { statusClass } from "@/utils/enum";

export default {
  name: "GvHistoryList",
  data() {
    return {
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      total: 0,
      loading: true,
      tableData: [],
      statusClass,
      // 变动类型枚举
      changeTypeEnum: {
        1: '消费',
        2: '不动产',
        3: '过期-消费',
        4: '过期-不动产',
        5: '退回-消费',
        6: '退回-不动产'
      },
      // 逻辑状态枚举
      bizStatusEnum: {
        0: '未设置',
        1: '正常',
        2: '冻结',
        3: '删除'
      }
    };
  },
  activated() {
    this.getHistoryList();
  },
  mounted() {
    this.getHistoryList();
  },
  computed: {
    ...mapGetters(["groupId","userId"])
  },
  methods: {
    async getHistoryList() {
      let { prePageIndex, pageIndex, pageSize,groupId, userId} = this,
        submitdata = {
          groupId: groupId,
          userId:  userId,
          prePageIndex,
          pageIndex,
          pageSize
        };

      try {
        let res = await getUserHistorys(submitdata),
        { bizCode, data, msg } = res || {},
        { list, totalCount } = data || {};

        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
        this.loading = false;
        this.total = totalCount;
        this.tableData = list || [];
      } catch (error) {
        this.loading = false;
        this.tableData = [];
        this.$message({
          message: "获取数据失败",
          type: "error"
        });
      }
    },
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.prePageIndex = currentpage;
      this.loading = true;
      this.getHistoryList();
    }
  }
};
</script>

<style lang="scss" scoped>
::v-deep.el-input-number .el-input__inner {
  text-align: left;
}
</style>
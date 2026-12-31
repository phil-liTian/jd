<template>
  <div>
    <el-row :gutter="0" style="margin-top: 15px">
      <el-form label-width="110px" size="large">
        <el-col :span="7">
          <el-form-item label="活动名称">
            <el-input placeholder="请输入活动名称" v-model="form.Name"></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="9">
          <el-form-item label="活动时间">
            <el-date-picker
              v-model="form.startTimeblock"
              type="datetimerange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              style="width: 100%"
              value-format="yyyy-MM-dd HH:mm:ss"
            ></el-date-picker>
          </el-form-item>
        </el-col>
        <el-col :span="6" style="margin-left: 20px; padding-top: 2px">
          <el-button size="medium" icon="el-icon-search" @click="getGiftRuleInfoList"
            >搜索</el-button
          ></el-col
        >
      </el-form>
    </el-row>
    <el-row :gutter="24">
      <div>
        <el-table
          :data="this.table.pageData"
          v-loading="this.table.listLoading"
          ref="multipleTable"
          highlight-current-row
          @current-change="handleCurrentChange"
        >
          <el-table-column label="选择" width="80">
            <template scope="scope">
              <el-radio :key="scope.row.IBRID" :label="scope.row.IBRID" v-model="radio">{{
                ""
              }}</el-radio>
            </template>
          </el-table-column>
          <el-table-column prop="IBRID" label="活动ID"></el-table-column>
          <el-table-column prop="IBRName" label="活动名称"></el-table-column>
          <el-table-column label="活动时间">
            <template slot-scope="scope">
              <div>{{ scope.row.EnableBeginTime }}</div>
              <div>{{ scope.row.EnableEndTime }}</div>
            </template>
          </el-table-column>
          <el-table-column label="展示时间">
            <template slot-scope="scope">
              <div>{{ scope.row.ShowBeginTime }}</div>
              <div>{{ scope.row.ShowEndTime }}</div>
            </template>
          </el-table-column>
          <el-table-column prop="CalcuRuleDesc" label="计算规则"></el-table-column>
          <el-table-column prop="CalcuWayDesc" label="计算方式"></el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination
          v-show="table.totalCount > 0"
          :total="table.totalCount"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="pagination"
        />
      </div>
    </el-row>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { getGiftRuleInfoList } from "@/api/prize";
import handleClipboard from "@/utils/clipboard";
export default {
  components: { Pagination },
  props: {
    tabIndex: {
      type: Number,
      default: 0
    }
  },
  data() {
    return {
      table: {
        pageIndex: 1,
        pageSize: 5,
        totalCount: 0,
        pageData: [],
        listLoading: false
      },
      form: {
        startTimeblock: []
      },
      radio: 0
    };
  },
  watch: {
    tabIndex(val) {
      if (val == 3) {
        this.getGiftRuleInfoList();
      }
    }
  },
  mounted() {},
  methods: {
    handleCurrentChange(val) {
      this.radio = val?.IBRID ?? 0;
      this.$emit("getselectrow", val);
    },
    async getGiftRuleInfoList() {
      var searchData = {
        MallID: this.$route.query.mallID,
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        Name: this.form.Name,
        StartTime: this.form.startTimeblock != null ? this.form.startTimeblock[0] : undefined,
        EndTime: this.form.startTimeblock?.length > 1 ? this.form.startTimeblock[1] : undefined
      };
      this.table.listLoading = true;
      await getGiftRuleInfoList(searchData)
        .then(res => {
          this.table.listLoading = false;
          if (res.m == 1) {
            this.table.pageData = res.d.data;
            this.table.totalCount = res.d.totalCount;
          } else {
            this.table.pageData = [];
            this.table.totalCount = 0;
          }
        })
        .catch(async () => {
          this.table.listLoading = false;
        });
    },
    copyLotteryUrl(url, event) {
      handleClipboard(url, event);
    },
    pagination(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getGiftRuleInfoList();
    }
  }
};
</script>

<style scoped>
</style>

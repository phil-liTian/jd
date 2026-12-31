<template>
  <div>
    <el-row :gutter="0" style="margin-top: 15px">
      <el-form label-width="110px" size="large">
        <el-col :span="7">
          <el-form-item label="活动名称">
            <el-input placeholder="请输入活动名称" v-model="form.Name"></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="6" style="margin-left: 20px; padding-top: 2px">
          <el-button size="medium" icon="el-icon-search" @click="getTuanRuleInfoList"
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
              <el-radio :key="scope.row.ID" :label="scope.row.ID" v-model="radio">{{
                ""
              }}</el-radio>
            </template>
          </el-table-column>
          <el-table-column prop="ID" label="营销活动ID"></el-table-column>
          <el-table-column prop="Name" label="活动名称"></el-table-column>
          <el-table-column label="活动规则">
            <template scope="scope">
              {{ ConvertType(scope.row.Type) }}
            </template>
          </el-table-column>
          <el-table-column prop="TagName" label="活动标签"></el-table-column>
          <el-table-column prop="GoodsNumber" label="活动商品数"></el-table-column>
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
import { getTuanRuleInfoList } from "@/api/prize";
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
      form: {},
      radio: 0
    };
  },
  watch: {
    tabIndex(val) {
      if (val == 4) {
        this.getTuanRuleInfoList();
      }
    }
  },
  mounted() {},
  methods: {
    handleCurrentChange(val) {
      this.radio = val?.ID ?? 0;
      this.$emit("getselectrow", val);
    },
    ConvertType(type) {
      return type == 1 ? "全局限量购买" : "循环开团";
    },
    async getTuanRuleInfoList() {
      var searchData = {
        MallID: this.$route.query.mallID,
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        Name: this.form.Name
      };
      this.table.listLoading = true;
      await getTuanRuleInfoList(searchData)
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
      this.getTuanRuleInfoList();
    }
  }
};
</script>

<style scoped>
</style>

<template>
  <div>
    <el-row :gutter="0" style="margin-top: 15px">
      <el-form label-width="110px" size="large">
        <el-col :span="7">
          <el-form-item label="活动名称">
            <el-input placeholder="请输入活动名称" v-model="lottery.LotteryName"></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="7">
          <el-form-item label="游戏类型">
            <el-select
              v-model="lottery.LotteryType"
              style="width: 100%"
              placeholder="请选择游戏类型"
              @change="getLotteryInfoList"
            >
              <el-option
                v-for="item in lottery.lotteryTypeList"
                :key="item.Code"
                :label="item.Name"
                :value="item.Code"
              >
              </el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8" style="margin-left: 20px; padding-top: 2px">
          <el-button size="medium" icon="el-icon-search" @click="getLotteryInfoList"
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
              <el-radio :key="scope.row.LotteryID" :label="scope.row.LotteryID" v-model="radio">{{
                ""
              }}</el-radio>
            </template>
          </el-table-column>
          <el-table-column prop="LotteryTypeName" label="类型游戏"></el-table-column>
          <el-table-column prop="LotteryID" label="游戏ID"></el-table-column>
          <el-table-column prop="LotteryName" label="抽奖名称"></el-table-column>
          <el-table-column prop="LotteryTime" label="有效期" width="300"></el-table-column>
          <el-table-column label="操作">
            <template slot-scope="scope">
              <el-button type="text" @click="copyLotteryUrl(scope.row.Url, $event)"
                >复制链接</el-button
              >
            </template>
          </el-table-column>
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
import { getLotteryTypeList, getLotteryInfoList } from "@/api/prize";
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
      lottery: {
        lotteryTypeList: []
      },
      radio: 0
    };
  },
  watch: {
    tabIndex(val) {
      if (val == 2) {
        this.getLotteryTypeList();
      }
    }
  },
  mounted() {},
  methods: {
    handleCurrentChange(val) {
      this.radio = val?.LotteryID ?? 0;
      this.$emit("getselectrow", val);
    },
    async getLotteryTypeList() {
      var res = await getLotteryTypeList({ MallID: this.$route.query.mallID });
      if (res.m == 1) {
        this.lottery.lotteryTypeList = res.d;
      }
    },
    async getLotteryInfoList() {
      if (this.lottery.LotteryType == null) {
        this.$message.error("请选择游戏类型");
        return;
      }
      var searchData = {
        MallID: this.$route.query.mallID,
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        LotteryName: this.lottery.LotteryName,
        LotteryType: this.lottery.LotteryType
      };
      this.table.listLoading = true;
      await getLotteryInfoList(searchData)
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
      this.getLotteryInfoList();
    }
  }
};
</script>

<style scoped>
</style>

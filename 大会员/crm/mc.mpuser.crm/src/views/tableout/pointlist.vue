<template>
  <div class="app-container">
    <div class="pg-box memberpool-list-main">
      <page-head name="积分清零预计算报表生成记录"></page-head>
      <el-form
        class="memberpool-search-form search-form"
        v-model="formData"
        label-width="170px"
      >
        <el-row>
          <el-col :span="8">
            <el-form-item label="积分池" prop="bonusPoolId">
              <el-select
                v-model="formData.bonusPoolId"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option
                  v-for="(item, index) in poolsOptions"
                  :key="index"
                  :label="item.name"
                  :value="item.id"
                >
                </el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="导出时间" prop="createTime">
              <el-date-picker
                style="width: 420px"
                v-model="formData.createTime"
                clearable
                type="datetimerange"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
              >
              </el-date-picker>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item label="" prop="">
              <el-button
                round
                size="small"
                icon="el-icon-search"
                @click="searchTable()"
                >搜索</el-button
              >
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div class="pg-result-box" v-if="table.data.length">
        <el-row>
          <el-col :span="8" style="margin-bottom: 20px">
            <el-button type="primary" size="small" plain>下载</el-button>
          </el-col>
        </el-row>
        <el-table
          v-loading="table.loading"
          :data="table.data"
          ref="multipleTable"
          stripe
        >
          <el-table-column prop="id" label="导出编号"></el-table-column>
          <el-table-column prop="creater" label="导出账号"></el-table-column>
          <el-table-column prop="bonusPoolId" label="积分池">
            <template slot-scope="{ row }">
              <span v-show="row.bonusPoolName">{{ row.bonusPoolName }}</span>
              <span v-show="row.bonusPoolName">( {{ row.bonusPoolId }} )</span>
            </template>
          </el-table-column>
          <el-table-column prop="beginTime" label="统计时间">
            <template slot-scope="{ row }">
              <span v-show="row.beginTime">{{ row.beginTime }}</span>
              <span v-show="row.endTime"> - {{ row.endTime }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" label="导出时间"></el-table-column>
          <el-table-column prop="bizStatus" label="状态">
            <template slot-scope="{ row }">
              <state-tag :type="statusCode(row.bizStatus)">{{
                row.bizStatus | statusFilter
              }}</state-tag>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <EmptyArea v-else></EmptyArea>
      <div class="pg-pagination-box">
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="pageIndex"
          :limit.sync="pageSize"
          @pagination="pagination"
        />
      </div>
    </div>
  </div>
</template>

<script>
import { getGrouppoolsList, getPointloglist } from "@/api/logs";
import { parseTime } from "@/utils/index";
import stateTag from "@/components/statetag";
import Pagination from "@/components/Pagination";

export default {
  name: "group-list",
  components: {
    stateTag,
    Pagination,
  },
  data() {
    return {
      formData: {
        bonusPoolId: "",
        createTime: "",
      },
      poolsOptions: [],
      pageIndex: 1,
      pageSize: 10,
      pagePreIndex: 1,
      table: {
        loading: false,
        data: [],
        total: 0,
      },
    };
  },
  created() {
    this.getOptions();
    this.getList();
  },
  methods: {
    getOptions() {
      getGrouppoolsList({
        groupId: this.$store.getters.groupId,
      }).then((res) => {
        // console.log(res)
        if (res && res.bizCode == 1) {
          this.poolsOptions = res.data.filter(
            (f) => f.businessType == 2 || f.businessType == 3
          );
        }
      });
    },
    pagination(val) {
      this.pageSize = val.limit;
      this.pageIndex = val.page;
      this.getList();
    },
    searchTable() {
      this.pageIndex = 1;
      this.pageSize = 10;
      this.getList();
    },
    getList() {
      this.table.loading = true;
      let createTimeStart =
        this.formData.createTime && this.formData.createTime[0]
          ? parseTime(this.formData.createTime[0], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      let createTimeEnd =
        this.formData.createTime && this.formData.createTime[1]
          ? parseTime(this.formData.createTime[1], "{y}-{m}-{d} {h}:{i}:{s}")
          : "";
      getPointloglist({
        bonusPoolId: this.formData.bonusPoolId,
        createTimeEnd: createTimeEnd,
        createTimeStart: createTimeStart,
        groupId: this.$store.getters.groupId,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        prePageIndex: this.pagePreIndex,
      })
        .then((res) => {
          // console.log(res)
          this.table.loading = false;
          if (res && res.bizCode == 1) {
            this.pagePreIndex = this.pageIndex;
            this.table.data = res.data.list;
            this.table.total = res.data.totalCount;
          }
        })
        .catch((err) => {
          this.table.loading = false;
          this.table.data = [];
          this.table.total = 0;
        });
    },
    statusCode(val) {
      return {
        0: "info",
        1: "success",
        2: "danger",
        3: "info",
      }[val];
    },
  },
  filters: {
    statusFilter(val) {
      if (!val) return "";
      return {
        1: "正常",
        2: "冻结",
        3: "删除",
      }[val];
    },
  },
};
</script>

<style lang="scss" scoped>
.memberpool-list-main {
  .memberpool-search-form {
    padding-top: 20px;
    padding-right: 20px;
  }
  .under-line {
    color: #409eff;
    text-decoration: underline;
  }
}
</style>
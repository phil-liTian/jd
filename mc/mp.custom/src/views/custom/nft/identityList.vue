<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="searchform" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input
                    v-model="searchData.Mobile"
                    clearable
                    placeholder="请输入手机号"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="认证时间">
                  <el-date-picker
                    v-model="searchData.SaleTime"
                    type="daterange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    value-format="yyyy-MM-dd"
                    end-placeholder="结束日期"
                    clearable
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="search">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
            size="small"
            highlight-current-row
          >
            <el-table-column prop="UserName" label="用户名"></el-table-column>
            <el-table-column prop="Mobile" label="手机号"></el-table-column>
            <el-table-column prop="IDCard" label="身份证"></el-table-column>
            <el-table-column label="认证时间" prop="IdentityTime"> </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.totalCount > 0"
            :total="table.totalCount"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="doPagination"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { IdentityUserList } from "@/api/wuyeu-api";
import { mapGetters } from "vuex";
export default {
  components: {
    Pagination
  },
  data() {
    return {
      table: {
        pageIndex: 1,
        pageSize: 10,
        totalCount: 0,
        pageData: [],
        listLoading: true
      },
      searchData: { Status: "" }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    async search() {
      this.table.pageIndex = 1;
      await this.getList();
    },
    async getList() {
      this.table.listLoading = true;
      this.searchData.pageSize = this.table.pageSize;
      if (this.searchData.SaleTime && this.searchData.SaleTime.length > 0) {
        this.searchData.StartTime = this.searchData.SaleTime[0] + " 00:00:00";
        this.searchData.EndTime = this.searchData.SaleTime[1] + " 23:59:59";
      }
      this.searchData.pageIndex = this.table.pageIndex;
      await IdentityUserList(this.searchData)
        .then(res => {
          this.table.listLoading = false;
          if (res != null && res.m == 1) {
            this.table.pageData = res.d;
            this.table.totalCount = res.c;
          } else {
            this.table.pageData = [];
            this.table.totalCount = 0;
          }
        })
        .catch(async () => {
          this.table.listLoading = false;
        });
    },
    doPagination(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    }
  },
  mounted() {
    this.getList();
  }
};
</script>
<style scoped>
</style>

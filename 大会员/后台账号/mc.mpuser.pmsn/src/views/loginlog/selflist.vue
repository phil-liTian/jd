<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form
            ref="searchData"
            :model="searchData"
            label-width="170px"
            size="large"
          >
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="记录时间">
                  <el-date-picker
                    v-model="searchData.date"
                    type="daterange"
                    range-separator="至"
                    style="width: 100%"
                    value-format="yyyy-MM-dd"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                size="small"
                icon="el-icon-search"
                round
                @click="searchFuc"
                >搜索</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-result-box hasloading">
          <LoadingArea v-show="table.listLoading" />
          <transition name="fade">
            <el-table
              v-if="table.pageData.length"
              ref="multipleTable"
              :data="table.pageData"
              stripe
            >
              <el-table-column prop="userId" label="账号ID" min-width="5%" />
              <el-table-column prop="name" label="账号" min-width="8%" />
              <el-table-column prop="nickName" label="昵称" min-width="8%" />
              <el-table-column prop="logType" label="操作" min-width="5%">
                <template slot-scope="scope">
                  <span
                    :class="
                      scope.row.logType == 1 ? 'status-green' : 'status-orange'
                    "
                    >{{ scope.row.logType == 1 ? "登录" : "登出" }}</span
                  >
                </template>
              </el-table-column>
              <el-table-column
                prop="loginTime"
                label="记录时间"
                min-width="10%"
              />
              <el-table-column prop="loginIp" label="IP地址" min-width="8%" />
            </el-table>
          </transition>
          <EmptyArea v-show="!table.listLoading && !table.pageData.length" />
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            layout="total, prev, pager, next,jumper"
            :current-page.sync="table.pageIndex"
            @current-change="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getSelfPageListApi } from "@/api/loginlog/login";
export default {
  data() {
    return {
      form: {},
      searchData: {},
      formData: {}, // 表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
    };
  },
  created() {
    this.getPageList();
  },
  mounted() {
    // this.getActivity()
  },
  methods: {
    onSubmit() {},
    handleAvatarSuccess() {},
    async getPageList() {
      const requestData = {
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
      };
      if (this.searchData.date) {
        requestData.startTime = this.searchData.date[0];
        requestData.endTime = this.searchData.date[1];
      }
      this.table.listLoading = true;
      try {
        const res = await getSelfPageListApi(requestData);
        if (res.d) {
          this.table.pageData = res.d.data;
          this.table.total = res.d.totalCount;
        }
      } catch (e) {
        this.table.listLoading = false;
        this.table.pageData = [];
        this.table.total = 0;
      }
      this.table.listLoading = false;
    },
    async searchFuc() {
      this.table.pageIndex = 1;
      this.table.pageSize = 10;
      this.table.pageData = [];
      this.getPageList();
    },
    paginationFunc(currentpage) {
      this.table.pageIndex = currentpage;
      this.getPageList();
    },
  },
};
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>

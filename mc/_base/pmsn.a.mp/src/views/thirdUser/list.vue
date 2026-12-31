<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <!-- TODO: 配置 ThirdUserList 权限点后恢复 v-if="checkPermission('ThirdUserList')" -->
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form
            :inline="true"
            :model="searchParams"
            :rules="rules"
            label-width="120px"
            size="large"
            class="search-form"
            ref="form"
          >
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="姓名">
                  <el-input
                    v-model="searchParams.name"
                    placeholder="请输入姓名"
                    clearable
                    @clear="onInputClear"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="工号">
                  <el-input
                    v-model="searchParams.jobNum"
                    placeholder="请输入工号"
                    clearable
                    @clear="onInputClear"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机" prop="mobile">
                  <el-input
                    v-model="searchParams.mobile"
                    placeholder="请输入手机"
                    :maxlength="11"
                    clearable
                    @clear="onInputClear"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                style="margin-left: 120px;"
                size="small"
                icon="el-icon-search"
                round
                @click="onSearch" v-if="checkPermission('ThirdUserList')"
                >查询</el-button
              >
              <el-button
                size="small"
                icon="el-icon-search"
                round
                @click="onClear" v-if="checkPermission('ThirdUserList')"
                >重置</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-result-box hasloading">
          <el-table :data="tableData" style="width: 100%">
            <el-table-column prop="jobNum" label="工号" />
            <el-table-column prop="realName" label="姓名" />
            <el-table-column prop="mobile" label="手机" />
            <el-table-column prop="createTime" label="同步时间" />
            <el-table-column prop="activatedTime" label="激活时间" align="center">
              <template slot-scope="scope">
                {{ scope.row.activatedTime || "-" }}
              </template>
            </el-table-column>
            <el-table-column label="激活状态">
              <template slot-scope="scope">
                <el-tag :type="scope.row.isActivated === 1 ? 'success' : 'warning'" style="padding: 0 10px;">{{
                  scope.row.statusDesc
                }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column label="人员状态">
              <template slot-scope="scope">
                <el-tag :type="personnelStatusType(scope.row.personnelStatus)" style="padding: 0 10px;">{{
                  scope.row.personnelStatusDesc
                }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作" width="100">
              <template slot-scope="scope">
                <!-- TODO: 配置 ThirdUserActivate 权限点后恢复 && checkPermission('ThirdUserActivate') -->
                <el-button type="text" size="small" v-if="scope.row.isActivated === 0 && scope.row.personnelStatus !== 6" @click="addData(scope.row)"
                  >激活账号</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="pages.total > 0"
            :total="pages.total"
            :page.sync="pages.pageIndex"
            layout="total, prev, pager, next,jumper"
            :limit.sync="pages.pageSize"
            :current-page.sync="pages.pageIndex"
            @current-change="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { getDetailApi, getlistApi } from "@/api/thirdUser/thirdUser";
export default {
  data() {
    return {
      listLoading: true,
      searchParams: {
        name: "",
        jobNum: "",
        mobile: "",
      },
      rules: {
        mobile: [
          { pattern: /^1[3-9]\d{9}$/, message: '请输入正确的手机号', trigger: 'blur' }
        ]
      },
      tableData: [],
      pages: {
        total: 0,
        pageIndex: 1,
        pageSize: 10,
      },
    };
  },
  methods: {
    // 人员状态 tag 类型：离职为 danger，其它在职状态为 success，未知为 info
    personnelStatusType(status) {
      if (status === 6) return "danger";
      if (status && status > 0) return "success";
      return "info";
    },
    async addData(row) {
      const res = await getDetailApi({ id: row.id });
      if (res.d) {
        const d = res.d;
        window.localStorage.setItem("_third_account", d.jobNum || "");
        window.localStorage.setItem("_third_mobile", d.mobile || "");
        window.localStorage.setItem("_third_realName", d.realName || "");
        window.localStorage.setItem("_third_activate_id", String(row.id));
        this.$router.push({ name: "accountEdit" });
      } else {
        this.$message({ message: "未查询到该用户详情", type: "warning" });
      }
    },
    onSearch() {
      this.$refs.form.validate((valid) => {
        if (valid) {
          this.pages.pageIndex = 1;
          this.getPageList();
        }
      });
    },
    onClear() {
      this.searchParams.name = "";
      this.searchParams.jobNum = "";
      this.searchParams.mobile = "";
      this.$refs.form.clearValidate();
      this.onSearch();
    },
    onInputClear() {
      // 单个输入框点击清除按钮后，回到第一页重新查询
      this.pages.pageIndex = 1;
      this.getPageList();
    },
    paginationFunc(page) {
      this.pages.pageIndex = page;
      this.getPageList();
    },
    async getPageList() {
      // checkPermission 挂载在 Vue.prototype 上，组件内通过 this 调用
      if (!this.checkPermission('ThirdUserList')) { return; }
      const requestData = {
        pageIndex: this.pages.pageIndex,
        pageSize: this.pages.pageSize,
        name: this.searchParams.name,
        jobNum: this.searchParams.jobNum,
        mobile: this.searchParams.mobile,
      };
      const res = await getlistApi(requestData);
      if (res.d && res.d.data) {
        this.tableData = res.d.data;
        this.pages.total = res.d.totalCount;
      } else {
        this.tableData = [];
        this.pages.total = 0;
      }
    },
  },
  created() {
    this.getPageList();
  },
};
</script>

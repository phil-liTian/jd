<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form
            ref="form"
            :model="searchData"
            label-width="170px"
            size="large"
            class="search-form"
          >
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="用户类型">
                  <el-select
                    v-model="searchData.authOrganizationType"
                    style="width: 100%"
                    clearable
                    placeholder="全部"
                  >
                    <el-option :value="1" label="集团项目用户" />
                    <el-option :value="2" label="单项目用户" />
                    <el-option :value="3" label="单商家用户" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="集团/项目ID">
                  <el-input
                    v-model="searchData.organizationId"
                    placeholder="集团或项目ID"
                    clearable
                    type="number"
                    on-keypress="return (/[\d]/.test(String.fromCharCode(event.keyCode)))"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="集团/项目名">
                  <el-input
                    v-model="searchData.organizationName"
                    placeholder="集团或项目名称"
                    clearable
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="是否闲置登出">
                  <el-select
                    v-model="searchData.autoLogout"
                    style="width: 100%"
                    clearable
                    placeholder="全部"
                  >
                    <el-option :value="true" label="开启" />
                    <el-option :value="false" label="关闭" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="是否开启二次验证">
                  <el-select
                    v-model="searchData.auth"
                    style="width: 100%"
                    clearable
                    placeholder="全部"
                  >
                    <el-option :value="true" label="开启" />
                    <el-option :value="false" label="关闭" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="二次验证类型">
                  <el-select
                    v-model="searchData.authType"
                    style="width: 100%"
                    clearable
                    placeholder="全部"
                  >
                    <el-option :value="1" label="手机验证码" />
                    <el-option :value="2" label="安全令牌" />
                  </el-select>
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
              <!-- <el-button type="text" size="small" round @click="clearSearchFuc">清空</el-button> -->
            </el-form-item>
          </el-form>
        </div>
        <div
          v-show="checkPermission('AuthConfigEdit')"
          class="mg-operation-box"
        >
          <el-button
            v-if="checkPermission('AuthConfigEdit')"
            type="primary"
            plain
            @click="doAdd"
            >新建登录配置</el-button
          >
        </div>
        <div class="mg-result-box hasloading">
          <LoadingArea v-show="table.listLoading" />
          <transition name="fade">
            <el-table
              v-if="table.pageData && table.pageData.length"
              ref="multipleTable"
              :data="table.pageData"
              stripe
            >
              <el-table-column prop="id" label="编号" min-width="5%" />
              <el-table-column
                prop="organizationId"
                label="集团/项目ID"
                min-width="8%"
              />
              <el-table-column
                prop="organizationName"
                label="集团/项目名"
                min-width="15%"
              />
              <el-table-column prop="userType" label="用户类型" min-width="8%">
                <template slot-scope="scope">
                  {{ convertUserType(scope.row.userType) }}
                </template>
              </el-table-column>

              <el-table-column
                prop="autoLogout"
                label="是否开启闲置登出"
                min-width="10%"
              >
                <template slot-scope="scope">
                  {{ scope.row.autoLogout ? "开启" : "关闭" }}
                </template>
              </el-table-column>
              <el-table-column
                prop="auth"
                label="是否开启二次验证"
                min-width="10%"
              >
                <template slot-scope="scope">
                  {{ scope.row.auth ? "开启" : "关闭" }}
                </template>
              </el-table-column>
              <el-table-column
                prop="authType"
                label="二次验证类型"
                min-width="8%"
              >
                <template slot-scope="scope">
                  {{ convertAuthType(scope.row.authType) }}
                </template>
              </el-table-column>
              <el-table-column
                prop="lastModify"
                label="最近修改"
                min-width="20%"
              >
                <template slot-scope="scope">{{
                  scope.row.updateTime + " " + scope.row.updator
                }}</template>
              </el-table-column>
              <el-table-column
                v-if="checkPermission('AuthConfigEdit')"
                prop="operation"
                label="操作"
                min-width="5%"
              >
                <template slot-scope="scope">
                  <el-button
                    type="text"
                    size="small"
                    @click="editHandle(scope.row)"
                    >编辑</el-button
                  >
                </template>
              </el-table-column>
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
import { getPageListApi } from "@/api/authconfig/login";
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
    if (this.$store.getters.userType === 3) {
      this.$router.push({
        name:"noauth",
      });
    }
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
        authOrganizationType: this.searchData.authOrganizationType,
        organizationId: this.searchData.organizationId,
        organizationName: this.searchData.organizationName,
        autoLogout: this.searchData.autoLogout,
        auth: this.searchData.auth,
        authType: this.searchData.authType,
        groupIds: [],
        mallIds: [],
      };
      this.table.listLoading = true;
      try {
        const res = await getPageListApi(requestData);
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
    async clearSearchFuc() {
      this.searchData = {};
    },
    paginationFunc(currentPage) {
      this.table.pageIndex = currentPage;
      this.getPageList();
    },
    doAdd() {
      window.localStorage.removeItem("authconfig_edit");
      this.$router.push({
        name: "authConfigEdit",
        query: { mallID: this.$store.getters.mallInfo.MallID },
      });
    },
    editHandle(row) {
      window.localStorage.setItem("authconfig_edit", JSON.stringify(row));
      this.$router.push({
        name: "authConfigEdit",
        query: { mallID: this.$route.query.mallID },
      });
    },
    convertUserType(satus) {
      switch (satus) {
        case 1:
          return "集团项目用户";
        case 2:
          return "单项目用户";
        case 3:
          return "单商家用户";
        default:
          return "未知";
      }
    },
    convertAuthType(satus) {
      switch (satus) {
        case 1:
          return "手机验证码";
        case 2:
          return "安全令牌";
        default:
          return "无";
      }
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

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
                <el-form-item label="商场名称">
                  <el-select
                    v-model="searchData.mallId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择商场"
                    filterable
                    @change="getShopList"
                  >
                    <el-option
                      v-for="item in mallList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商家名称">
                  <el-select
                    v-model="searchData.shopId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择商家"
                    filterable
                  >
                    <el-option
                      v-for="item in shopList"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input
                    v-model="searchData.keyword"
                    placeholder="用户名、昵称、真实姓名"
                    clearable
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="账户类型">
                  <el-select
                    v-model="searchData.userType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择账户类型"
                    filterable
                  >
                    <el-option
                      v-for="item in userTypes"
                      :key="item.code"
                      :label="item.desc"
                      :value="item.code"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.status"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="正常" />
                    <el-option :value="0" label="冻结" />
                    <el-option :value="-1" label="未激活" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="是否存在安全风险">
                  <el-select
                    v-model="searchData.flag"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="3" label="是" />
                    <el-option :value="0" label="否" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                size="small"
                icon="el-icon-search"
                :disabled="table.listLoading"
                round
                @click="searchFuc"
                >搜索</el-button
              >
              <!-- <el-button type="text" round @click="clearSearchFuc">清空</el-button> -->
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            v-if="checkPermission('CMSUserAdd')"
            type="primary"
            plain
            size="small"
            @click="addHandle()"
            >开设账号</el-button
          >
          <el-button
            v-if="checkPermission('CMSUserList')"
            type="primary"
            plain
            @click="doExport()"
            >导出账号</el-button
          >
          <el-button
            v-if="hasBatch()"
            type="primary"
            plain
            @click="batchHandle()"
            >批量开账号</el-button
          >
          <el-button
            v-if="hasBatchAddMall()"
            type="primary"
            plain
            @click="batchAddMallHandle()"
            >批量添加商场</el-button
          >
          <el-button
            v-if="hasBatch()"
            type="primary"
            plain
            @click="exportOpenUser()"
            >导出开户二维码</el-button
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
              <el-table-column prop="name" label="账号" min-width="10%" />
              <el-table-column prop="nickName" label="昵称" min-width="12%" />
              <el-table-column
                prop="userTypeDesc"
                label="用户类型"
                min-width="8%"
              />
              <el-table-column prop="orgName" label="所属组织" min-width="15%">
                <template slot-scope="scope">
                  <projectSetting
                    v-if="scope.row.userType === 6 || scope.row.userType === 8"
                    :org-id-list="scope.row.orgIdList"
                    :mall-id-list="scope.row.mallIdList"
                    :group-id-list="scope.row.groupIdList"
                    :org-name="scope.row.orgName"
                    :user-id="scope.row.id"
                    :readonly="true"
                  />
                  <span v-else>{{ scope.row.mallName }}</span>
                </template>
              </el-table-column>
              <el-table-column
                prop="ShopName"
                label="商家权限"
                min-width="15%"
                show-overflow-tooltip
              >
                <template slot-scope="scope">
                  <span v-if="scope.row.shopName === ''" />
                  <span v-else>{{ scope.row.shopName }}</span>
                </template>
              </el-table-column>
              <el-table-column
                prop="RoleName"
                label="功能角色"
                min-width="15%"
                show-overflow-tooltip
              >
                <template slot-scope="scope">
                  <span v-if="scope.row.RoleName === ''" />
                  <span v-else>{{ scope.row.roleName }}</span>
                </template>
              </el-table-column>
              <el-table-column
                prop="createTime"
                label="创建时间"
                min-width="15%"
              />
              <el-table-column
                prop="lastLoginTime"
                label="上次登录时间"
                min-width="15%"
              />
              <el-table-column prop="flag" min-width="15%">
                <template v-slot:header>
                  是否存在安全风险
                  <el-tooltip
                    class="item"
                    effect="dark"
                    content="用户密码强度较低或存在泄露的风险，请尽快修改密码"
                    placement="top"
                  >
                    <i class="el-icon-question" />
                  </el-tooltip>
                </template>
                <template slot-scope="scope">
                  <span v-if="scope.row.flag === 3">是</span>
                  <span v-else>否</span>
                </template>
              </el-table-column>
              <el-table-column prop="statusDesc" label="状态" min-width="8%">
                <template slot-scope="scope">
                  <span
                    v-if="
                      scope.row.canModifyStatus === false ||
                        scope.row.isActivation === 1
                    "
                    :class="statusClass[scope.row.isActivation]"
                    >{{ scope.row.statusDesc }}</span
                  >
                  <el-tag
                    v-if="
                      scope.row.canModifyStatus === true &&
                        scope.row.status == 1
                    "
                    type="success"
                    effect="dark"
                    style="cursor: pointer"
                    @click="modifyStatus(scope.row, 0)"
                    >正常</el-tag
                  >

                  <el-tag
                    v-if="
                      scope.row.canModifyStatus === true &&
                        scope.row.status == 0
                    "
                    type="danger"
                    effect="dark"
                    style="cursor: pointer"
                    @click="modifyStatus(scope.row, 1)"
                    >冻结</el-tag
                  >
                </template>
              </el-table-column>
              <el-table-column prop="operation" label="操作" min-width="20%">
                <template slot-scope="scope">
                  <el-button
                    v-if="scope.row.canEdit === true"
                    type="text"
                    size="small"
                    @click="editHandle(scope.row)"
                    >编辑</el-button
                  >
                  <el-button
                    v-if="scope.row.canDelete === true"
                    type="text"
                    size="small"
                    @click="deleteUser(scope.row)"
                    >删除</el-button
                  >
                  <el-button
                    v-if="
                      scope.row.canDelete === true &&
                        scope.row.googleAuthSecretKey
                    "
                    type="text"
                    size="small"
                    @click="doUnbindAuthkey(scope.row)"
                    >令牌解绑</el-button
                  >
                  <el-button
                    v-if="scope.row.canCopy === true"
                    type="text"
                    size="small"
                    @click="copyHandle(scope.row)"
                    >复制</el-button
                  >
                  <el-button
                    v-if="
                      scope.row.canEdit === true &&
                        hasBatch() &&
                        scope.row.userType == 3 &&
                        scope.row.isActivation == 1 &&
                        scope.row.flag == 2
                    "
                    type="text"
                    size="small"
                    @click="exportOpenUser(scope.row)"
                    >开户二维码</el-button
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
            layout="total, prev, pager, next,jumper"
            :limit.sync="table.pageSize"
            :current-page.sync="table.pageIndex"
            @current-change="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import projectSetting from "./components/projectSetting";
import {
  getlistApi, // 列表接口
  getCurrentMallApi, // 加载商场
  searchShopApi, // 加载商户
  getUserTypesApi, // 加载账户类型
  updateStatus, // 更改状态
  deleteUser, // 删除用户
  unbindAuthKey,
  exportOpenUserApi,
} from "@/api/account/list";
import { MessageBox } from "element-ui";
export default {
  components: {
    projectSetting,
  },
  data() {
    return {
      dialogTableVisible: false,
      form: {},
      searchData: {},
      platFormSearchData: {
        pageIndex: 1,
        pageSize: 2000,
      },
      formData: {}, // 表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      mallList: [],
      shopList: [],
      userTypes: [],
      statusClass: {
        0: "status-green",
        1: "status-red",
        2: "status-green",
      },
    };
  },
  created() {
    if (this.$store.getters.userType === 3) {
      this.$router.push({
        name: "noauth",
      });
    }
    this.getPageList();
    this.getMallList();
    this.getUserTypes();
  },
  methods: {
    onSubmit() {},
    handleAvatarSuccess() {},
    async getPageList() {
      const requestData = {
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        mallId: this.searchData.mallId,
        shopId: this.searchData.shopId,
        keyword: this.searchData.keyword,
        userType: this.searchData.userType,
        status: this.searchData.status,
        flag: this.searchData.flag,
        authType: this.searchData.authType,
      };
      this.table.listLoading = true;
      try {
        const res = await getlistApi(requestData);
        if (res.d && res.d.data) {
          this.table.pageData = res.d.data;
          this.table.total = res.d.totalCount;
        } else {
          this.table.total = 0;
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
      this.table.pageData = [];
      this.getPageList();
    },
    async clearSearchFuc() {
      this.searchData = {};
    },
    paginationFunc(page) {
      this.table.pageIndex = page;
      this.getPageList();
    },
    addHandle() {
      this.$router.push({
        name: "accountEdit",
      });
    },
    batchHandle() {
      this.$router.push({
        name: "accountBatch",
      });
    },
    hasBatch() {
      return [2, 4, 6, 8].includes(this.$store.getters.userType);
      // return this.$store.getters.userType === 6;
    },
    batchAddMallHandle() {
      this.$router.push({
        name: "operateList",
      });
    },
    // 与C#账号列表入口一致：有MallListAdd权限点且是内部用户
    hasBatchAddMall() {
      return (
        this.checkPermission("MallListAdd") &&
        this.$store.getters.userType === 1
      );
    },
    editHandle(row) {
      window.localStorage.setItem("_user_id", JSON.stringify(row.id));
      window.localStorage.setItem("_user_name", row.name);
      this.$router.push({
        name: "accountEdit",
      });
    },
    copyHandle(row) {
      window.localStorage.setItem("iscopy", JSON.stringify(true));
      window.localStorage.setItem("_user_id", JSON.stringify(row.id));
      window.localStorage.setItem("_user_name", row.name);
      this.$router.push({
        name: "accountEdit",
      });
    },
    async getMallList() {
      try {
        const res = await getCurrentMallApi(this.platFormSearchData);
        if (res.m === 1) {
          this.mallList = res.d;
        }
      } catch (e) {
        this.mallList = [];
      }
    },
    async getShopList() {
      try {
        this.platFormSearchData.mallIds = [this.searchData.mallId];
        const res = await searchShopApi(this.platFormSearchData);
        if (res.m === 1) {
          this.shopList = res.d;
        }
      } catch (e) {
        this.shopList = [];
      }
    },
    async getUserTypes() {
      try {
        const res = await getUserTypesApi();
        if (res.d) {
          this.userTypes = res.d;
        }
      } catch (e) {
        this.userTypes = [];
      }
    },
    doExport() {
      var params = "?a=1";
      if (this.searchData.mallId) {
        params += "&mid=" + this.searchData.mallId;
      }
      if (this.searchData.shopId) {
        params += "&sid=" + this.searchData.shopId;
      }
      if (this.searchData.status) {
        params += "&status=" + this.searchData.status;
      }
      if (this.searchData.flag) {
        params += "&flag=" + this.searchData.flag;
      }
      if (this.searchData.userType) {
        params += "&userType=" + this.searchData.userType;
      }
      if (this.searchData.keyword) {
        params += "&keyword=" + this.searchData.keyword;
      }
      var baseUrl = process.env.VUE_APP_ROOT;
      var router = "api/pmsn/account/export";
      var url = baseUrl + router + params;
      window.location.href = url;
    },
    async modifyStatus(data, status) {
      var optionDesc = status === 1 ? "【解冻】”" : "【冻结】";
      var confimStatusDesc = status === 1 ? "【正常】" : "【冻结】";
      var text =
        "确认要" +
        optionDesc +
        "用户【" +
        data.name +
        "】吗？确认后该用户将变成" +
        confimStatusDesc +
        "状态";
      this.$confirm(text, "用户状态变更", {
        confirmButtonText: "确认",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(async () => {
          try {
            const res = await updateStatus({
              userId: data.id,
              status: status,
            });
            if (res && res.d) {
              if (res.d.bizCode == 1) {
                this.getPageList();
              } else {
                MessageBox.alert(res.d.msg);
              }
            }
          } catch (e) {
            // doSomething
          }
        })
        .catch(() => {});
    },
    async deleteUser(data) {
      var text = "确认要【删除】用户【" + data.name + "】吗？删除后不可恢复！";
      this.$confirm(text, "删除用户", {
        confirmButtonText: "确认",
        cancelButtonText: "取消",
        type: "warning",
      }).then(async () => {
        try {
          const res = await deleteUser({
            userId: data.id,
          });
          if (res.d === true) {
            this.getPageList();
          }
        } catch (e) {
          // doSomething
        }
      });
    },
    async doUnbindAuthkey(data) {
      var text =
        "确认要解绑用户【" +
        data.name +
        "】的授权令牌吗？解绑后登录需重新扫码绑定！";
      this.$confirm(text, "令牌解绑", {
        confirmButtonText: "确认",
        cancelButtonText: "取消",
        type: "warning",
      }).then(async () => {
        try {
          const res = await unbindAuthKey({
            userId: data.id,
          });
          if (res.d === true) {
            this.$message({
              type: "success",
              message: "解绑成功!",
            });
            this.getPageList();
          }
        } catch (e) {
          console.log(e);
          // doSomething
        }
      });
    },
    async exportOpenUser(data) {
      var params = "?a=1";
      var mallId = "";
      if (data && data.mallIdList) {
        mallId = data.mallIdList[0];
      } else {
        mallId = this.searchData.mallId;
      }
      if (!mallId) {
        this.$message({
          message: "请选择要导出的商场",
          type: "warning",
        });
        return;
      }
      params += "&mallId=" + mallId;
      if (data) {
        params += "&userId=" + data.id;
      }
      var baseUrl = process.env.VUE_APP_ROOT;
      var router = "api/pmsn/account/exportOpenUser";
      var url = baseUrl + router + params;
      try {
        const res = await exportOpenUserApi(url);
        if (res.m !== 1 || !res.d || !res.d.msg) return;
        await MessageBox.alert(res.d.msg, "提示", {
          confirmButtonText: "确定",
        });
        window.location.href = baseUrl.replace(/\/$/, "") + "/Export/ExportExcelList?mallID=" + mallId + "&groupID=6";
      } catch (e) {
        // 请求失败或关闭提示框时留在当前页面。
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

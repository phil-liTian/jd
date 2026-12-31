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
                <el-form-item label="角色类型">
                  <el-select
                    v-model="searchData.roleType"
                    style="width: 100%"
                    clearable
                    placeholder="全部"
                  >
                    <el-option :value="1" label="通用角色" />
                    <el-option
                      v-show="roleGroupShow"
                      :value="2"
                      label="集团角色"
                    />
                    <el-option :value="3" label="商场角色" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商场">
                  <el-select
                    v-model="searchData.mallId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    filterable
                  >
                    <el-option
                      v-for="item in mallIds"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="集团">
                  <el-select
                    v-model="searchData.groupId"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    filterable
                  >
                    <el-option
                      v-for="item in groupIds"
                      :key="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input
                    v-model="searchData.keyword"
                    placeholder="关键字"
                    clearable
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                icon="el-icon-search"
                size="small"
                plain
                round
                @click="searchFuc"
                >搜索</el-button
              >
              <!-- <el-button type="text" size="small" round @click="clearSearchFuc">清空</el-button> -->
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            v-show="checkPermission('RoleEdit')"
            type="primary"
            plain
            @click="doAdd"
            >自定义角色</el-button
          >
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
              <el-table-column prop="id" label="#" min-width="5%" />
              <el-table-column prop="name" label="角色名称" min-width="8%" />
              <el-table-column prop="desc" label="描述" min-width="15%" />
              <el-table-column prop="roleType" label="角色类型" min-width="8%">
                <template slot-scope="scope">
                  {{ convertRoleType(scope.row.roleType) }}
                </template>
              </el-table-column>

              <el-table-column
                prop="roleBelong"
                label="角色所属"
                min-width="10%"
              >
                <template slot-scope="scope">
                  {{ getRoleBelong(scope.row) }}
                </template>
              </el-table-column>
              <el-table-column
                prop="cmsUserName"
                label="创建者"
                min-width="8%"
              />
              <el-table-column
                prop="createTime"
                label="创建时间"
                min-width="8%"
              />
              <el-table-column prop="operation" label="操作" min-width="8%">
                <template slot-scope="scope">
                  <el-button
                    v-if="
                      checkPermission('RoleEdit') &&
                      checkDataPermission(scope.row)
                    "
                    type="text"
                    size="small"
                    @click="editHandle(scope.row)"
                    >编辑</el-button
                  >
                  <el-button
                    v-if="
                      checkPermission('RoleEdit') &&
                      checkDataPermission(scope.row)
                    "
                    type="text"
                    size="small"
                    @click="delRole(scope.row)"
                    >删除</el-button
                  >
                  <el-button
                    v-if="
                      checkPermission('RoleEdit') &&
                      checkDataPermission(scope.row)
                    "
                    type="text"
                    size="small"
                    @click="copyHandle(scope.row)"
                    >复制</el-button
                  >
                  <span
                    v-if="
                      !(
                        checkPermission('RoleEdit') &&
                        checkDataPermission(scope.row)
                      )
                    "
                    >无</span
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
import { getMallListApi, getGroupListApi } from "@/api/authconfig/login";
import { getRoleListApi, deleteRoleApi } from "@/api/role/role";
import { Message } from "element-ui";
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
      groupIds: [],
      mallIds: [],
      roleGroupShow: true,
    };
  },
  created() {
    if (this.$store.getters.userType === 3) {
      this.$router.push({
        name:"noauth",
      });
    }
    this.getGroupList();
    this.getMallList();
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
        roleType: this.searchData.roleType,
        groupId: this.searchData.groupId,
        mallId: this.searchData.mallId,
        keyword: this.searchData.keyword,
      };
      this.table.listLoading = true;
      try {
        const res = await getRoleListApi(requestData);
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
    paginationFunc(currentpage) {
      this.table.pageIndex = currentpage;
      this.getPageList();
    },
    async getGroupList() {
      try {
        const res = await getGroupListApi();
        if (res.d) {
          this.groupIds = res.d;
        }
      } catch (e) {
        this.groupIds = [];
      }
    },
    async getMallList() {
      try {
        const res = await getMallListApi();
        if (res.d) {
          this.mallIds = res.d;
        }
      } catch (e) {
        this.mallIds = [];
      }
    },
    checkDataPermission(role) {
      // 超级管理员拥有所有数据权限
      if (this.$store.getters.userInfo.ID === 1) {
        return true;
      }
      // 非超级管理员用户不可操作超级管理员角色
      if (role.id === 1) {
        return false;
      }
      var currentUserType = this.$store.getters.userType;
      // 内部用户拥有所有角色权限（超级管理员已排除）
      if (currentUserType === 1) {
        return true;
      }
      // 其他用户不可操作通用角色
      if (role.roleType === 1) {
        return false;
      }
      // 运营用户可操作除通用角色外的所有角色（即集团角色和商场角色）
      if (currentUserType === 6) {
        return true;
      }
      // 集团用户仅可操作集团角色 、 商场角色
      if (currentUserType === 8) {
        return true;
      }
      // 再其他用户（只剩商场用户了）仅可操作商场角色
      return role.roleType === 3;
    },
    doAdd() {
      this.$router.push({
        name: "roleEdit2",
      });
    },
    editHandle(row) {
      this.$router.push({
        name: "roleEdit2",
        query: { ID: row.id },
      });
    },
    copyHandle(row) {
      this.$router.push({
        name: "roleEdit2",
        query: { ID: row.id, IsCopy: 1 },
      });
    },
    async doDelRole(id) {
      const res = await deleteRoleApi(id);
      if (res.m === 1) {
        Message({
          message: "删除成功",
          type: "success",
          duration: 2 * 1000,
        });
        this.getPageList();
      }
    },
    delRole(row) {
      this.$confirm("确定要删除该角色?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          this.doDelRole(row.id);
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除",
          });
        });
    },
    convertRoleType(roleType) {
      switch (roleType) {
        case 1:
          return "通用角色";
        case 2:
          return "集团角色";
        case 3:
          return "商场角色";
        default:
          return "未知";
      }
    },
    getRoleBelong(row) {
      switch (row.roleType) {
        case 1:
          return "通用角色";
        case 2: {
          const group = this.groupIds.find((it) => it.id === row.groupId);
          if (group) return group.name;
          else return "";
        }
        case 3: {
          const mall = this.mallIds.find((it) => it.id === row.mallId);
          if (mall) return mall.name;
          else return "";
        }
        default:
          return "";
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

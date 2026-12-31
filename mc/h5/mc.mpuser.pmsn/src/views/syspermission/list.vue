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
                <el-form-item label="权限类型">
                  <el-select
                    v-model="searchData.permissionType"
                    style="width: 100%"
                    clearable
                    placeholder="全部"
                  >
                    <el-option :value="1" label="标准" />
                    <el-option :value="2" label="定制" />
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
            <el-form-item>
              <el-button
                icon="el-icon-search"
                size="small"
                plain
                round
                @click="searchFuc"
                >搜索</el-button
              >
              <el-button type="text" size="small" round @click="clearSearchFuc"
                >重置</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            type="primary"
            @click="$router.push({ name: 'syspermissionListAdd' })"
            >新增定制权限</el-button
          >
        </div>
        <div class="mg-result-box hasloading">
          <LoadingArea v-show="table.listLoading" />

          <el-table
            v-if="table.pageData.length"
            ref="multipleTable"
            :data="table.pageData"
            stripe
          >
            <el-table-column prop="id" label="ID" min-width="5%" />
            <el-table-column
              prop="permissionType"
              label="权限类型"
              min-width="8%"
            >
              <template slot-scope="scope">
                <span v-if="scope.row.permissionType == 1">标准</span>
                <span v-if="scope.row.permissionType == 2">定制</span>
              </template>
            </el-table-column>
            <el-table-column
              prop="mallGroupName"
              label="所属集团"
              min-width="15%"
            />
            <el-table-column prop="mallName" label="所属商场" min-width="15%" />
            <el-table-column prop="updator" label="最近修改" min-width="30%">
              <template slot-scope="scope">
                {{ scope.row.updator }};{{ scope.row.updateTime }}
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作" min-width="8%">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="
                    $router.push({
                      name: 'syspermissionListAdd',
                      query: { configId: scope.row.id },
                    })
                  "
                  >编辑</el-button
                >
              </template>
            </el-table-column>
          </el-table>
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
import { getSysPermissionConfigList } from "@/api/syspermission";
export default {
  data() {
    return {
      searchData: {},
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
    this.getGroupList();
    this.getMallList();
    this.getPageList();
  },
  mounted() {},
  methods: {
    async getPageList() {
      // const requestData = this.searchData;
      const requestData = {
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        mallGroupId: this.searchData.groupId,
        mallId: this.searchData.mallId,
        permissionType: this.searchData.permissionType,
      };
      this.table.listLoading = true;
      try {
        const res = await getSysPermissionConfigList(requestData);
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
  },
};
</script>
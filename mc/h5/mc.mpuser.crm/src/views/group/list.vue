<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form ref="form" label-width="170px" class="search-form" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input
                    v-model="searchData.keyword"
                    maxlength="20"
                    placeholder="请输入集团ID、名称搜索"
                    clearable
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="包含项目">
                  <el-select
                    v-model="searchData.projectId"
                    style="width: 100%"
                    clearable
                    filterable
                    placeholder="请选择"
                  >
                    <el-option
                      v-for="item in allProjects"
                      :key="item.id"
                      :value="item.id"
                      :label="item.name"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="是否空集团">
                  <el-select v-model="searchData.isEmpty" style="width: 100%">
                    <el-option :value="2" label="不限" />
                    <el-option :value="1" label="是" />
                    <el-option :value="0" label="否" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button
                v-if="checkPermission('GroupList')"
                icon="el-icon-search"
                round
                size="small"
                @click="searchHandle"
                >搜索</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div v-if="checkPermission('GroupEdit')" class="pg-operation-box">
          <el-button v-if="false" type="primary" plain @click="createGroup">创建集团</el-button>
        </div>

        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="id" label="集团ID" width="120" fixed />
              <el-table-column prop="name" label="集团名称" fixed />
              <el-table-column label="包含项目">
                <template slot-scope="scope">
                  <p>{{ projectHandle(scope.row.projects) }}</p>
                </template>
              </el-table-column>
              <el-table-column label="操作" width="120" fixed="right">
                <template slot-scope="scope">
                  <el-button type="text" size="small" @click="showGroup(scope.row.id)"
                    >管理</el-button
                  >
                  <el-button v-if="false" type="text" size="small" @click="editGroup(scope.row.id)"
                    >集团设置</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!loading && !tableData.length" />
        </div>
        <div v-if="total" class="pg-pagination-box">
          <el-pagination
            :current-page.sync="page.pageIndex"
            :page-size="page.pageSize"
            layout="total, prev, pager, next"
            :total="total"
            @current-change="handleCurrentChange"
          />
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getGroups, getAllProjects } from "@/api/group/index";
import { getGroupProjects } from "@/api/project/index";
import { projectHandle } from "@/utils/enum.js";
import EmptyArea from "@/components/user/empty";
import LoadingArea from "@/components/user/loading";

export default {
  name: "GroupList",
  components: {
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      searchData: {
        keyword: "",
        isEmpty: 0,
        bizStatus: "",
        projectId: ""
      },
      page: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10
      },
      allProjects: [],
      total: 0,
      loading: true,
      tableData: []
    };
  },
  beforeRouteLeave(to, from, next) {
    if (to.name == "detailGroup") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }
    next();
  },
  activated() {
    this.getAllProjects();
    this.getGroupList();
  },
  mounted() {
    this.getAllProjects();
    this.getGroupList();
  },
  computed: {
    ...mapGetters(["groupId"])
  },
  methods: {
    // 获取所有项目
    getAllProjects() {
      getAllProjects({}).then(res => {
        const { data } = res || {};
        this.allProjects = data;
      });
    },
    searchHandle() {
      this.total = 0;
      this.loading = true;
      this.tableData = [];
      this.page.prePageIndex = 1;
      this.page.pageIndex = 1;
      this.getGroupList();
    },
    getGroupList() {
      const submitdata = { ...this.searchData, ...this.page };
      getGroups(submitdata).then(res => {
        let { bizCode, data, msg } = res || {},
          { list, totalCount } = data || {};

        this.total = totalCount;
        this.tableData = list;
        this.loading = false;

        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
      });
    },
    handleCurrentChange(currentpage) {
      this.page.prePageIndex = currentpage;
      this.page.pageIndex = currentpage;
      this.getGroupList();
    },
    createGroup() {
      this.$router.push({
        name: "addGroup"
      });
    },
    showGroup(groupId) {
      this.$router.push({
        path: "/middle",
        query: { orgId: groupId, appId: 9 }
      });
    },
    editGroup(groupId) {
      const keytime = this.$route.query.keytime;
      this.$router.push({
        name: "detailGroup",
        query: { orgId: groupId, keytime }
      });
    },
    projectHandle
  }
};
</script>

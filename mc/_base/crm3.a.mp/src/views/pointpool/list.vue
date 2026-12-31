<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form ref="form" label-width="170px" size="large" class="search-form">
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="名称">
                  <el-input v-model="searchData.name" placeholder="请输入积分池名称" clearable />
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
                      v-for="item in this.projects"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item v-if="checkPermission('BonusPoolList')">
              <el-button icon="el-icon-search" round size="small" @click="search">搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="id" label="积分池池ID" width="120" />
              <el-table-column prop="name" label="积分池名称" />
              <el-table-column label="状态" width="120">
                <template slot-scope="scope">
                  <span :class="getStatusClass(scope.row.bizStatus)">
                    {{ scope.row.bizStatusDesc }}
                  </span>
                </template>
              </el-table-column>
              <el-table-column label="包含项目">
                <template slot-scope="scope">
                  <p>{{ projectHandle(scope.row.projects) }}</p>
                </template>
              </el-table-column>
              <el-table-column label="操作" fixed="right" width="100">
                <template slot-scope="scope">
                  <el-button
                    v-if="checkPermission('BonusPoolList')"
                    type="text"
                    size="small"
                    @click="settingClick(scope.row.id)"
                    >管理</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!loading && !tableData.length" />
        </div>
        <div v-if="total" class="pg-pagination-box">
          <el-pagination
            :current-page.sync="currentPage"
            :page-size="pageSize"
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
import { getBonusPoolPage, getPoolProjects } from "@/api/pointpool/index";
import EmptyArea from "@/components/user/empty";
export default {
  name: "PointPoolList",
  components: {
    EmptyArea
  },
  data() {
    return {
      searchData: {
        name: "",
        projectId: ""
      },
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      total: 0,
      loading: true,
      tableData: [],
      projects: []
    };
  },
  beforeRouteLeave(to, from, next) {
    if (to.name == "pointPoolMange") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }

    next();
  },
  activated() {
    this.getPoolProjectsAsync();
    this.getBonusPoolPageAsync();
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  mounted() {
    this.getPoolProjectsAsync();
    this.getBonusPoolPageAsync();
  },
  methods: {
    // 获取状态样式
    getStatusClass(bizStatus) {
      if (bizStatus === 1) {
        return "status-green";
      } else if (bizStatus === 2) {
        return "status-orange";
      } else {
        return "status-red";
      }
    },
    async getPoolProjectsAsync() {
      const res = await getPoolProjects({ groupId: this.groupId });
      this.projects = res && res.data;
    },
    async getBonusPoolPageAsync() {
      const res = await getBonusPoolPage({
        groupId: this.groupId,
        projectId: this.projectId,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        ...this.searchData
      });

      if (res && res.bizCode === 1) {
        this.total = res.data.totalCount;
        this.tableData = res.data.list;
      } else {
        this.$message.error((res && res.msg) || "");
      }
      this.loading = false;
    },
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.getBonusPoolPageAsync();
    },
    // 搜索
    search() {
      this.loading = true;
      this.tableData = [];
      this.pageIndex = 1;
      this.currentPage = 1;
      this.getBonusPoolPageAsync();
    },
    settingClick(bonusPoolId) {
      this.$router.push({
        name: "pointPoolMange",
        query: { orgId: this.groupId, bonusPoolId: bonusPoolId }
      });
    },
    // 项目展示处理
    projectHandle(val) {
      if (!val || !val.length) return "";
      if (val.length <= 3) {
        return val.map(m => m.name).join("、");
      } else {
        return (
          val
            .slice(0, 3)
            .map(m => m.name)
            .join("、") + `...共${val.length}个`
        );
      }
    }
  }
};
</script>

<template>
  <div class="app-container">
    <div class="memberpool-list-main pg-box" v-if="checkPermission('BusinessPoolList')">
      <page-head name="会员池管理"></page-head>
      <el-form
        class="memberpool-search-form search-form"
        size="large"
        v-model="formData"
        label-width="170px"
      >
        <el-row>
          <el-col :span="8">
            <el-form-item label="名称" prop="name">
              <el-input v-model="formData.name" maxlength="20" placeholder="请输入" clearable></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="包含项目" prop="projects">
              <el-select
                v-model="formData.projects"
                placeholder="请选择"
                filterable
                clearable
                style="width: 100%"
              >
                <el-option
                  v-for="(item, index) in projectOptions"
                  :key="index"
                  :label="item.name"
                  :value="item.id"
                ></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8">
            <el-form-item label prop>
              <el-button round size="small" icon="el-icon-search" @click="searchTable()">搜索</el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div class="pg-result-box hasloading">
        <LoadingArea v-show="table.loading" />
        <transition name="fade">
          <el-table
            v-if="table.data && table.data.length"
            :data="table.data"
            ref="multipleTable"
            stripe
          >
            <el-table-column prop="id" label="会员池ID" width="80"></el-table-column>
            <el-table-column prop="name" label="会员池名称"></el-table-column>
            <el-table-column prop="bizStatus" label="状态" width="120">
              <template slot-scope="{ row }">
                <state-tag type="success" v-if="row.bizStatus == 1">
                  {{
                  row.bizStatus | statusHandle
                  }}
                </state-tag>
                <state-tag type="danger" v-if="row.bizStatus == 2">
                  {{
                  row.bizStatus | statusHandle
                  }}
                </state-tag>
              </template>
            </el-table-column>
            <el-table-column prop="projects" label="包含项目">
              <template slot-scope="{ row }">{{ row.projects | projectsHandle }}</template>
            </el-table-column>
            <el-table-column prop="operation" label="操作" fixed="right" width="160">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="goManageHandle(row)">管理</el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="
                    $router.push(
                      `/user/memberlist?groupId=${$store.getters.groupId}&memberPoolId=${row.id}`
                    )
                  "
                >查看会员卡</el-button>
              </template>
            </el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>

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
import Pagination from "@/components/Pagination";
import { getMemberpoolList, getProjectOptions } from "@/api/memberpool";
import { bizStatus } from "@/utils/enum";
import stateTag from "@/components/statetag";

export default {
  name: "memberpoolList",
  components: {
    Pagination,
    stateTag,
  },
  data() {
    return {
      formData: {
        name: "",
        projects: "",
      },
      projectOptions: [],
      table: {
        loading: true,
        data: [],
        total: 0,
      },
      pageIndex: 1,
      pageSize: 10,
      pagePreIndex: 1,
    };
  },
  beforeRouteLeave(to, from, next) {
    if (to.name == "memberpoolManage") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }

    next();
  },
  activated() {
    this.getOptions();
    this.getList();
  },
  created() {
    this.getOptions();
    this.getList();
  },
  methods: {
    pagination(val) {
      this.pageSize = val.limit;
      this.pageIndex = val.page;
      this.getList();
    },
    goManageHandle(row) {
      const groupId = this.$store.getters.groupId;
      const keytime = this.$route.query.keytime;
      const url = keytime
        ? `/memberpool/manage?id=${row.id}&groupId=${groupId}&keytime=${this.$route.query.keytime}&fromList=1`
        : `/memberpool/manage?id=${row.id}&groupId=${groupId}&fromList=1`;
      this.$router.push(url);
    },
    getOptions() {
      getProjectOptions({
        groupId: this.$store.getters.groupId || this.$route.query.groupId,
      })
        .then((res) => {
          // console.log(res)
          if (res && res.bizCode == 1) {
            this.projectOptions = res.data;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch((err) => {});
    },
    searchTable() {
      this.table.data = [];
      this.pageIndex = 1;
      this.pageSize = 10;
      this.getList();
    },
    getList() {
      this.table.loading = true;
      getMemberpoolList({
        businessPoolType: 1,
        groupId: this.$store.getters.groupId || this.$route.query.groupId,
        keyword: this.formData.name,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        prePageIndex: this.pagePreIndex,
        projectId: this.formData.projects,
      })
        .then((res) => {
          // console.log(res)
          this.table.loading = false;
          if (res && res.bizCode == 1) {
            this.pagePreIndex = this.pageIndex;
            this.table.data = res.data.list;
            this.table.total = res.data.totalCount;
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch((err) => {
          this.table.loading = false;
          this.table.data = [];
          this.table.total = 0;
        });
    },
  },
  filters: {
    projectsHandle(val) {
      if (!val || !val.length) return "";
      if (val.length <= 3) {
        return val.map((m) => m.name).join("、");
      } else {
        return (
          val
            .slice(0, 3)
            .map((m) => m.name)
            .join("、") + `...共${val.length}个`
        );
      }
    },
    statusHandle(val) {
      if (!val) return;
      return bizStatus[val];
    },
  },
};
</script>

<style lang="scss" scoped>
.memberpool-list-main {
  .memberpool-search-form {
    padding-top: 20px;
  }
  .under-line {
    color: #409eff;
    text-decoration: underline;
  }
}
</style>
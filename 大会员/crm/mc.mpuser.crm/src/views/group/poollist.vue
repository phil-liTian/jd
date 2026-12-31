<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box">
          <el-form
            ref="form"
            label-width="170px"
            size="large"
            class="search-form"
          >
            <el-row>
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input
                    v-model="searchData.keyword"
                    placeholder="请输入业务池ID、名称搜索"
                    maxlength="20"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业务类型">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.businessPoolType"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="会员池"></el-option>
                    <el-option :value="2" label="积分池"></el-option>
                    <el-option :value="3" label="会员积分池"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="所属集团" prop="groupId">
                  <el-select
                    v-model="searchData.groupId"
                    style="width: 100%"
                    clearable
                    filterable
                  >
                    <el-option
                      v-for="item in groupList"
                      :key="item.id"
                      :value="item.id"
                      value-key="id"
                      :label="item.name"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="包含项目">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.projectId"
                    clearable
                    filterable
                    placeholder="请选择"
                  >
                    <el-option
                      :value="item.id"
                      :label="item.name"
                      v-for="item in allProjects"
                      :key="item.id"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                v-if="checkPermission('BusinessPoolList')"
                size="small"
                @click="searchHandle"
                icon="el-icon-search"
                round
                >搜索</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div
          class="pg-operation-box"
          v-if="checkPermission('BusinessPoolInsert')"
        >
          <el-button type="primary" plain @click="createPool"
            >创建业务池</el-button
          >
        </div>
         <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <el-table
            v-if="tableData.length"
            :data="tableData"
            ref="multipleTable"
            stripe
          >
            <el-table-column prop="name" label="业务池名称" fixed width="160"></el-table-column>
            <el-table-column prop="id" label="池ID" fixed width="120"></el-table-column>
            <el-table-column
              prop="groupName"
              label="所属集团"
               min-width='220'
            ></el-table-column>
            <el-table-column prop="groupId" label="集团ID" width="120"></el-table-column>
            <el-table-column label="业务类型" width="160">
              <template slot-scope="scope">
                <p>{{ businessType[scope.row.businessType] }}</p>
              </template>
            </el-table-column>
            <el-table-column label="包含项目" min-width='220'>
              <template slot-scope="scope">
                <p>{{ projectHandle(scope.row.projects) }}</p>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="160" fixed="right">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="editPool(scope.row.id, scope.row.groupId)"
                  >管理</el-button
                >
              </template>
            </el-table-column>
          </el-table>
         </div>
          <EmptyArea v-show="!loading && !tableData.length" />

        </div>
        <div class="pg-pagination-box" v-if="total">
          <el-pagination
            @current-change="handleCurrentChange"
            :current-page.sync="page.pageIndex"
            :page-size="page.pageSize"
            layout="total, prev, pager, next"
            :total="total"
          ></el-pagination>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getPools, getAllProjects } from "@/api/group/index";
import { getGroupList } from "@/api/project/index";
import { businessType, projectHandle } from "@/utils/enum";
import EmptyArea from "@/components/user/empty";
import LoadingArea from "@/components/user/loading";
export default {
  name:'listPool',
  components: {
    EmptyArea,
    LoadingArea,
  },
  data() {
    return {
      searchData: {
        keyword: "",
        businessPoolType: "",
        groupId: "",
        projectId: "",
      },
      page: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10,
      },
      groupList: [],
      allProjects: [],
      businessType,
      total: 0,
      loading: true,
      tableData: [],
    };
  },
    beforeRouteLeave(to, from, next) {
    if (to.name == "detailPool") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }
    next();
  },
  activated() {
    this.getAllProjects();
    this.getGroupList();
    this.getPools();
  },
  mounted() {
    this.getAllProjects();
    this.getGroupList();
    this.getPools();
  },
  computed: {
    ...mapGetters(["groupId"]),
  },
  methods: {
    //获取集团列表
    getGroupList() {
      getGroupList({}).then((result) => {
        this.groupList = result.data || [];
      });
    },
    //获取所有项目
    getAllProjects() {
      getAllProjects({}).then((res) => {
        let { data } = res || {};
        this.allProjects = data;
      });
    },
    searchHandle() {
      this.total = 0;
      this.loading = true;
      this.tableData = [];
      this.page.prePageIndex = 1;
      this.page.pageIndex = 1;
      this.getPools();
    },
    getPools() {
      let submitdata = { ...this.searchData, ...this.page };
      getPools(submitdata).then((res) => {
        let { bizCode, data, msg } = res || {},
          { list, totalCount } = data || {};
        this.loading = false;
        this.total = totalCount;
        this.tableData = list;
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning",
          });
        }
      });
    },
    handleCurrentChange(currentpage) {
      this.page.prePageIndex = currentpage;
      this.page.pageIndex = currentpage;
      this.getPools();
    },
    //创建业务池
    createPool() {
      this.$router.push({
        name: "addPool",
      });
    },
    //管理查看业务池
    editPool(poolId, groupId) {
      const keytime = this.$route.query.keytime;
      this.$router.push({
        name: "detailPool",
        query: { groupId, poolId, from: 2, keytime }
      });
    },
    projectHandle,
  },
};
</script>

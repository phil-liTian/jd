<template>
  <div class="app-container">
    <div class="mg-box">
      <pageHead :name="this.$route.meta.title"></pageHead>
      <!-- <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div> -->
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large" class="search-form">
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
                    v-model="searchData.businessType"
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
                  <el-select v-model="searchData.groupId" style="width: 100%" clearable filterable>
                    <el-option
                      v-for="item in groupList"
                      :key="item.id"
                      :value="item.id"
                      value-key="id"
                      :label="'[' + item.id + ']' + item.name"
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
                    v-model="searchData.mallId"
                    clearable
                    filterable
                    placeholder="请选择"
                  >
                    <el-option
                      :value="item.id"
                      :label="'[' + item.id + ']' + item.name"
                      v-for="item in allProjects"
                      :key="item.id"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                v-if="checkPermission('BusinessPoolList') || true"
                size="small"
                @click="searchHandle"
                icon="el-icon-search"
                round
                >搜索</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box" v-if="checkPermission('BusinessPoolAdd') || true">
          <el-button v-if="checkPermission('BusinessPoolAdd')" type="primary" plain @click="addPool">创建业务池</el-button>
        </div>

        <div class="mg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <el-table v-if="tableData.length" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="id" label="业务ID" fixed width="120"></el-table-column>
            <el-table-column prop="name" label="业务池名称" fixed width="160"></el-table-column>
            <el-table-column prop="groupId" label="集团ID" width="120"></el-table-column>
            <el-table-column label="所属集团" min-width="220">
              <template slot-scope="scope">
                <p>{{ showGroupName(scope.row.groupId) }}</p>
              </template>
            </el-table-column>
            <el-table-column label="业务类型" width="160">
              <template slot-scope="scope">
                <p>{{ showEnumData.userBusinessPoolType[scope.row.businessType] }}</p>
              </template>
            </el-table-column>
            <el-table-column label="包含项目" min-width="220">
              <template slot-scope="scope">
                <p>{{ showProjectName(scope.row.idList) }}</p>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="160" fixed="right">
              <template slot-scope="scope">
                <el-button
                v-if="checkPermission('BusinessPoolEdit')"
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

      <div class="mg-pagination-box" v-if="total">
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
</template>

<script>
import { mapGetters } from "vuex";
import { getGroupBriList } from "@/api/group/groupapi";
import { getMallBriList } from "@/api/mall/mallapi";
import { getPoolList } from "@/api/pool/poolapi";
import { projectHandle } from "@/utils/common";
import enumData from "@/utils/enum";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import pageHead from "@/components/pagehead";
export default {
  name: "poolList",
  components: {
    EmptyArea,
    LoadingArea,
    pageHead
  },
  data() {
    return {
      searchData: {
        keyword: "",
        businessType: "",
        groupId: "",
        mallId: ""
      },
      page: {
        pageIndex: 1,
        prePageIndex: 1,
        pageSize: 10
      },
      groupList: [],
      allProjects: [],
      total: 0,
      loading: true,
      tableData: [],

      showEnumData: ""
    };
  },
  beforeRouteLeave(to, from, next) {
    if (to.name == "pooledit") {
      this.$store.dispatch("app/cacheComponent", [from.name]);
    } else {
      this.$store.dispatch("app/cacheComponent", []);
    }
    next();
  },
  activated() {
    this.getMallBriList();
    this.getGroupBriList();
    this.getPoolList();
  },
  created() {
    this.showEnumData = enumData;
  },
  mounted() {
    this.getMallBriList();
    this.getGroupBriList();
    this.getPoolList();
  },
  computed: {
    ...mapGetters(["groupId"])
  },
  methods: {
    //获取集团列表
    getGroupBriList() {
      getGroupBriList({}).then(res => {
        this.groupList = res.d.data || [];
      });
    },
    //获取所有项目
    getMallBriList() {
      getMallBriList({}).then(res => {
        let { data } = res.d || {};
        this.allProjects = data;
      });
    },
    searchHandle() {
      this.total = 0;
      this.loading = true;
      this.tableData = [];
      this.page.prePageIndex = 1;
      this.page.pageIndex = 1;
      this.getPoolList();
    },
    getPoolList() {
      let submitdata = { ...this.searchData, ...this.page };
      getPoolList(submitdata).then(res => {
        let { bizCode, data, msg } = res.d || {},
          { data: list, totalCount } = data || {};
        this.loading = false;
        this.total = totalCount;
        this.tableData = list;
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
      this.getPoolList();
    },
    //创建业务池
    addPool() {
      this.$router.push({
        name: "PoolAdd"
      });
    },
    //管理业务池
    editPool(poolId, groupId) {
      const keytime = this.$route.query.keytime;
      this.$router.push({
        name: "PoolEdit",
        query: { groupId, poolId, from: 2, keytime }
      });
    },
    showGroupName(groupId) {
      let group = this.groupList.find(x => {
        return x.id == groupId;
      });
      return group && group.name;
    },

    showProjectName(idList) {
      if (idList != null) {
        let groups = this.allProjects.filter(x => {
          return idList.includes(x.id);
        });

        return projectHandle(groups, 3);
      }
      return "";
    }
  }
};
</script>

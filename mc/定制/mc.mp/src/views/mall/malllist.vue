<template>
  <div class="app-container">
    <div class="mg-box">
      <pageHead :name="this.$route.meta.title"></pageHead>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large" class="search-form">
            <el-row>
              <el-col :span="8">
                <el-form-item label="使用环境">
                  <el-select style="width: 100%" v-model="searchData.mallType" clearable placeholder="请选择">
                    <el-option :value="1" label="正式"></el-option>
                    <el-option :value="2" label="测试"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="运营平台上线确认状态">
                  <el-select style="width: 100%" v-model="searchData.isOnline" clearable placeholder="请选择">
                    <el-option :value="1" label="已确认"></el-option>
                    <el-option :value="0" label="未确认"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>

              <el-col :span="8">
                <el-form-item label="项目状态">
                  <el-select style="width: 100%" v-model="searchData.status" clearable placeholder="请选择" @change="onStatusChange">
                    <el-option :value="1" label="正常"></el-option>
                    <el-option :value="0" label="冻结"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="城市">
                  <el-select style="width: 100%" v-model="searchData.city" clearable filterable placeholder="请选择">
                    <el-option :value="item.city" :label="item.city" v-for="item in cityList" :key="item.city"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="关键字">
                  <el-input v-model="searchData.keywords" placeholder="名称/ID" maxlength="20" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button v-if="checkPermission('MallList')" size="small" @click="searchHandle" icon="el-icon-search" round>查询</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box" v-if="checkPermission('AddMallApply')">
          <el-button type="primary" plain @click="addMallApply">申请开通项目</el-button>
        </div>

        <div class="hasloading">
          <LoadingArea v-show="this.table.listLoading" />
          <el-table v-if="table.pageData.length" :data="table.pageData" ref="multipleTable" stripe>
            <el-table-column prop="id" label="ID" fixed width="120"></el-table-column>
            <el-table-column prop="name" label="项目名称" fixed width="300"></el-table-column>
            <el-table-column prop="city" label="城市" width="150"></el-table-column>
            <el-table-column prop="creator" label="创建人" width="200"></el-table-column>
            <el-table-column prop="createTime" label="创建时间" width="200"></el-table-column>
            <el-table-column label="使用环境" min-width="120">
              <template slot-scope="scope">
                <p>{{ showEnumData.mallType[scope.row.mallType] }}</p>
              </template>
            </el-table-column>
            <el-table-column label="运营平台上线确认状态" min-width="120">
              <template slot-scope="scope">
                <p>{{ showEnumData.onlineType[scope.row.isOnline] }}</p>
              </template>
            </el-table-column>
            <el-table-column label="项目状态" min-width="120">
              <template slot-scope="scope">
                <p>{{ showEnumData.statusType[scope.row.status] }}</p>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200" fixed="right">
              <template slot-scope="scope">
                <el-button v-if="checkPermission('MallEdit')" type="text" size="small" @click="manageMall(scope.row.id)">管理项目</el-button>
                <el-button v-if="checkPermission('MallEdit')" type="text" size="small" @click="editMall(scope.row.id)">编辑</el-button>
                <el-button v-if="checkPermission('MallBulletinBoard')" type="text" size="small" @click="goProjBoard(scope.row.id)">项目看板</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
      </div>

      <div class="mg-pagination-box">
        <Pagination v-show="table.total > 0" :total="table.total" :autoScroll="false" :page.sync="table.pageIndex" :limit.sync="table.pageSize" @pagination="paginationFunc" />
      </div>
    </div>
  </div>
</template>

<script>
import { getMallList, getCityList } from "@/api/mall/mallapi";
import enumData from "@/utils/enum";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination";
import config from "@/utils/config";
export default {
  name: "poolList",
  components: {
    EmptyArea,
    LoadingArea,
    Pagination
  },
  data() {
    return {
      searchData: {
        mallType: 1,
        isOnline: "",
        status: "",
        statusList: [],
        city: "",
        keywords: "",
        fields: [
          "_id",
          "Name",
          "City",
          "MallType",
          "IsOnline",
          "Status",
          "CreatorID",
          "Creator",
          "CreateTime"
        ]
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      cityList: [],
      showEnumData: ""
    };
  },
  created() {
    this.showEnumData = enumData;
  },
  mounted() {
    this.getCityList();
    this.getMallList();
  },
  computed: {},
  methods: {
    //获取城市列表
    async getCityList() {
      let res = await getCityList({});
      this.cityList = res.d.data || [];
    },
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getMallList();
    },
    //获取项目列表
    async getMallList() {
      let submitdata = { ...this.searchData, ...this.table };
      let res = await getMallList(submitdata);
      let { bizCode, data, msg } = res.d || {},
        { data: list, totalCount } = data || {};
      if (bizCode == 1) {
        this.table.pageData = list;
        this.table.total = totalCount;
      } else {
        this.table.pageData = [];
        this.table.total = 0;
      }
      this.table.listLoading = false;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getMallList();
    },
    onStatusChange() {
      let status = parseInt(this.searchData.status);
      let arr = new Array();
      if (status >= 0) {
        arr.push(status);
        this.searchData.statusList = arr;
      } else {
        this.searchData.statusList = [];
      }
    },
    //申请开通项目
    addMallApply() {
      window.open(`${config.mpBase}/a/pms/mall/apply/list/`);
    },
    //管理项目
    manageMall(mallId) {
      //window.open(process.env.VUE_APP_ROOT + "Mall?mallID=" + mallId);
      window.open(`${config.mpBase}/a/home/mall/index?mallID=${mallId}`);
    },
    //编辑项目
    editMall(mallId) {
      window.open(config.mpAdminUrl + "/Mall/BasicSetting?mallID=" + mallId + "&groupID=4");
    },
    goProjBoard(mallId) {
      window.open(
        `${config.mpBase}/a/pms2/projectboard/index?mallId=${mallId}`,
        "_blank"
      );
    }
  }
};
</script>

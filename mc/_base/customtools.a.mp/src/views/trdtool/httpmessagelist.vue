<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="项目">
                <el-select v-model="searchData.MallID" placeholder="请选择" clearable filterable>
                  <el-option
                    v-for="item in mallList"
                    :key="item.MallID"
                    :label="'[' + item.MallID + ']' + item.MallName"
                    :value="item.MallID"
                  >
                  </el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="接口名称">
                <el-input v-model="searchData.Method" placeholder="请输入接口名称"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="供应商">
                <el-input v-model="searchData.Supplier" placeholder="请输入供应商"> </el-input>
              </el-form-item>
            </el-col>
            <!-- <el-col :span="8">
              <el-form-item label="第三方接口名称">
                <el-input v-model="searchData.ThirdMethodName" placeholder="请输入第三方接口名称">
                </el-input>
              </el-form-item>
            </el-col> -->
            <el-col :span="8">
              <el-form-item label="接口地址">
                <el-input v-model="searchData.Url" placeholder="请输入接口地址"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="状态">
                <el-select v-model="searchData.status" clearable>
                  <el-option :value="1" label="启用"></el-option>
                  <el-option :value="0" label="冻结"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="small" icon="el-icon-search" @click="getList()" type="primary" plain>查询</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-result-box">
        <el-table v-loading="table.listLoading" :data="tableData" stripe>
          <el-table-column prop="MallID" label="MallID" width="80" align="center"></el-table-column>
          <el-table-column prop="MallName" show-overflow-tooltip label="项目名称"></el-table-column>
          <el-table-column
            prop="Method"
            show-overflow-tooltip
            label="接口名称"
            width="200"
          ></el-table-column>
          <el-table-column prop="Url" show-overflow-tooltip label="接口请求地址"></el-table-column>
          <!-- <el-table-column
            prop="ThirdMethodName"
            show-overflow-tooltip="true"
            label="第三方的接口名称"
            width="180"
          ></el-table-column> -->
          <el-table-column prop="Desc" label="接口描述" show-overflow-tooltip></el-table-column>
          <el-table-column prop="Supplier" label="供应商" width="80"></el-table-column>
          <el-table-column prop="status" label="状态" width="80">
            <template slot-scope="{ row }">
              <el-button
                :type="row.Status === 0 ? 'warning' : 'success'"
                @click="updateChange(row.ID, row.Status == 0 ? 1 : 0)"
                >{{ row.StatusStr }}</el-button
              >
            </template>
          </el-table-column>
          <el-table-column prop="UpdateTime" label="修改时间" width="150"></el-table-column>
          <el-table-column prop="Updator" label="修改人" width="130"></el-table-column>
          <el-table-column prop="operation" label="操作" width="140" fixed="right" align="center">
            <template slot-scope="{ row }" v-if="checkPermission('HttpMessageList')">
              <!-- <el-button type="text" size="small" @click="addSP(row.ID)">编辑</el-button>
              <el-button
                type="text"
                size="small"
                v-if="row.Status == 0"
                @click="updateChange(row.ID, -1)"
                >删除</el-button
              > -->
              <el-button type="text" size="small" @click="tohttpconfiglist(row.MallID)"
                >修改接口地址</el-button
              >
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { GetHttpMessageList } from "@/api/thirdtool";
import { GetMallList } from "@/api/customtools";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        pageInfo: {
          pageIndex: 1,
          pageSize: 10
        }
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        pageData: [],
        listLoading: true
      },
      tableData: [],
      mallList: []
    };
  },
  mounted() {
    this.getList();
    this.getInitData();
  },

  methods: {
    getInitData() {
      GetMallList({}).then(response => {
        if (response.m == 1) {
          this.mallList = response.d;
        }
      });
    },
    getList(c) {
      if (c) {
        this.searchData.pageInfo.pageIndex = 1;
      }
      GetHttpMessageList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d;
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = this.searchData.pageInfo.pageIndex = e.page;
      this.table.pageSize = this.searchData.pageInfo.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    tohttpconfiglist(id) {
      this.$router.push("/trdtool/httpconfiglist?mallid=" + id);
    },
    batchAddTempls() {
      this.dialogVisible = true;
    }
  },
  filters: {
    ellipsis(value) {
      if (!value) return "";
      if (value.length > 13) {
        return value.slice(0, 13) + "...";
      }
      return value;
    }
  }
};
</script>
<style scoped>
</style>
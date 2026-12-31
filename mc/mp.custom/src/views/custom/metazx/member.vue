<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large" :model="searchData">
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input v-model="searchData.Mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="openId">
                  <el-input v-model="searchData.MiniOpenId" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="是否绑定">
                  <el-select v-model="searchData.IsBind" placeholder="请选择" clearable>
                    <el-option label="是" :value="true"></el-option>
                    <el-option label="否" :value="false"></el-option>
                    </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <!-- <div>
              <el-button slot="trigger" size="small" type="primary" plain @click="addRow()"
                >新增</el-button
              >
            </div> -->
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column label="旧系统" align="center">
              <el-table-column prop="OldUserId" label="用户Id"> </el-table-column>
              <el-table-column prop="OldCreateTime" label="创建时间"> </el-table-column>
              <el-table-column prop="OldCardTitle" label="卡等级名称"> </el-table-column>
              <el-table-column prop="MiniOpenId" label="OpenId"> </el-table-column>
            </el-table-column>
            <el-table-column label="绑定信息" align="center">
              <el-table-column prop="Mobile" label="手机号"> </el-table-column>
              <el-table-column prop="IsBind" label="是否绑定"> 
                <template slot-scope="scope">
                  {{ scope.row.IsBind?"是":"否"}}
                </template>
              </el-table-column>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
            :limit.sync="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
  import Pagination from "@/components/Pagination";
  import {
    getPageList
  } from "@/api/metazx-api";
  import { mapGetters } from "vuex";
  import { uploadFile } from "@/utils";
  export default {
    components: { Pagination },
    data() {
      return {
        searchData: {
          pageIndex: 1,
          pageSize: 10,
          Mobile: "",
          MiniOpenId: "",
          IsBind:null,
        },
        table: {
          pageIndex: 1,
          pageSize: 10,
          total: 0,
          listLoading: true
        },
        tableData: [],
      };
    },
    computed: {
      ...mapGetters(["mallId"])
    },
    mounted() {
      this.getList();
    },
    methods: {
      getList(c) {
        if (c) {
          this.searchData.pageIndex = 1;
          this.searchData.pageSize = 10;
        }
        this.table.listLoading = true;
        getPageList(this.searchData).then(response => {
          if (response.m == 1 && response.d) {
            if (response.d.bizCode == 1) {
              this.tableData = response.d.data.data;
              this.table.total = response.d.data.totalCount;
              if (c) {
                this.table.pageIndex = 1;
                this.table.pageSize = 10;
              }
            } else {
              this.$message.error(response.d.msg || "网络异常，请稍后重试");
            }
          } else {
            this.$message.error(response.e || "网络异常，请稍后重试");
          }
          this.table.listLoading = false;
        });
      },
      paginationFunc(e) {
        this.table.pageIndex = e.page;
        this.table.pageSize = e.limit;
        // this.table.listLoading = true;
        this.searchData.pageIndex = this.table.pageIndex;
        this.searchData.pageSize = this.table.pageSize;
        this.getList();
      }
    }
  };
  </script>
<style scoped>
.top20 {
  margin-top: 20px;
}

.max {
  width: 100%;
}

.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}

.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>
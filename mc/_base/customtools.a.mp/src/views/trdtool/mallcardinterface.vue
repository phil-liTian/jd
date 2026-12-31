<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="10">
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
          </el-row>
          <el-row :gutter="24">
            <el-col :span="10">
              <el-form-item label="请求时间">
                <div class="block">
                  <el-date-picker
                    v-model="selectTime"
                    type="datetimerange"
                    :picker-options="pickerOptions"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    align="right"
                    format="yyyy-MM-dd HH:mm:ss"
                    value-format="yyyy-MM-dd HH:mm:ss"
                  >
                  </el-date-picker>
                </div>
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
          <el-table-column type="expand">
            <template slot-scope="props">
              <el-form label-position="left" inline class="demo-table-expand">
                <el-form-item label="请求参数">
                  <el-tag
                    style="margin-right: 4px"
                    v-for="item in props.row.Parameters"
                    :key="item"
                    :value="item"
                    size="medium"
                    effect="plain"
                  >
                    {{ item }}
                  </el-tag>
                </el-form-item>
              </el-form>
            </template>
          </el-table-column>
          <el-table-column prop="MallID" label="MallID" width="80" align="center"></el-table-column>
          <el-table-column prop="Method" show-overflow-tooltip label="接口名称"></el-table-column>
          <el-table-column prop="CreateTime" label="请求时间"></el-table-column>
          <el-table-column prop="IsHandle" label="是否处理">
            <template slot-scope="{ row }">
              {{ row.IsHandle ? "是" : "否" }}
            </template>
          </el-table-column>
          <el-table-column prop="Handler" label="处理人"></el-table-column>
          <el-table-column prop="HandleTime" label="处理时间"></el-table-column>
          <el-table-column
            prop="HandleResult"
            label="处理结果"
            show-overflow-tooltip
          ></el-table-column>
          <el-table-column prop="operation" label="操作" fixed="right" align="center">
            <template slot-scope="{ row }" v-if="checkPermission('MallCardInterFaceManage')">
              <el-button type="text" size="small" @click="interfaceRetry(row.ID)">重试</el-button>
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
import { GetMallCardInterFaceList, InterfaceRetry } from "@/api/thirdtool";
import { GetMallList } from "@/api/customtools";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        pageInfo: {
          pageIndex: 1,
          pageSize: 10
        },
        StartTime: null,
        EndTime: null
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        pageData: [],
        listLoading: true
      },
      tableData: [],
      mallList: [],
      selectTime: [
        new Date(new Date().getTime() - 3600 * 1000 * 24),
        new Date(new Date().getTime())
      ],
      pickerOptions: {
        shortcuts: [
          {
            text: "最近一周",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近一个月",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近三个月",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
              picker.$emit("pick", [start, end]);
            }
          }
        ]
      }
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
      this.searchData.StartTime = this.selectTime[0];
      this.searchData.EndTime = this.selectTime[1];
      GetMallCardInterFaceList(this.searchData).then(response => {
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
    interfaceRetry(id) {
      InterfaceRetry({ ID: id }).then(response => {
        this.$message({
          message: response.e,
          type: response.m == 1 ? "success" : "erro",
          onClose: () => {
            this.getList();
          },
          duration: 700
        });
      });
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
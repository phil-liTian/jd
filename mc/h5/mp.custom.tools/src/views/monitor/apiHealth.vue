<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" label-width="120px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="商场">
                <mall-select v-model="searchData.MallID"></mall-select>
                <!-- <el-select v-model="searchData.MallID" placeholder="请选择" clearable filterable>
                  <el-option v-for="item in mallList" :key="item.MallID"
                    :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                  </el-option>
                </el-select> -->
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="接口名称">
                <el-select filterable v-model="searchData.Method" clearable allow-create placeholder="请选择">
                  <el-option v-for="item in apiList" :key="item.ApiCode" :label="item.ApiCode" :value="item.ApiCode">
                    <span style="float: left">{{ item.ApiCode }}</span>
                    <span style="float: right; color: #8492a6; font-size: 13px">{{ item.ApiName }}</span>
                  </el-option>
                </el-select>
              </el-form-item>
            </el-col>

            <el-col :span="8">
              <el-form-item label="接口域名">
                    <template #label>
                      接口域名
                      <el-tooltip content="访问接口的域名，不需要端口号" placement="top">
                      <i class="el-icon-question" style="cursor: pointer;"></i>
                      </el-tooltip>
                    </template>
                <el-input v-model="searchData.ServerHost" placeholder="请输入接口域名"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="健康度">
                <el-select v-model="searchData.HealthStatus" clearable>
                  <el-option :value="1" label="健康"></el-option>
                  <el-option :value="2" label="亚健康"></el-option>
                  <el-option :value="3" label="警告"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="状态">
                <el-select v-model="searchData.Status" clearable>
                  <el-option :value="1" label="正常"></el-option>
                  <el-option :value="0" label="冻结"></el-option>
                  <el-option :value="2" label="禁用"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="small" icon="el-icon-search" @click="getList" type="primary" plain>查询</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box" v-if="checkPermission('BantchDisabled')">
        <el-button plain size="small" icon="el-icon-folder-delete" type="primary"
          @click="batchForbidonOrRestore(2)">批量禁用</el-button>
        <el-button plain size="small" icon="el-icon-folder-checked" type="primary"
          @click="batchForbidonOrRestore(1)">批量恢复</el-button>
      </div>
      <div class="mg-result-box">
        <el-table v-loading="table.listLoading" :data="tableData" stripe @selection-change="handleSelectionChange">
          <el-table-column type="selection" width="55">
          </el-table-column>
          <el-table-column prop="MallID" label="商场ID" width="70"></el-table-column>
          <el-table-column prop="MallName" label="商场名称" width="200"></el-table-column>
          <el-table-column prop="Method" label="接口名称"></el-table-column>
          <el-table-column label="CRM接口名称">
            <template slot-scope="{ row }">
              {{ row.ThirdMethod }}
            </template>
          </el-table-column>
          <el-table-column label="接口功能">
            <template slot-scope="{ row }">
              <el-tooltip effect="light" :content="row.Description" placement="top-start">
                <span>{{ row.Description | ellipsis(40) }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column label="健康度">
            <template slot="header" slot-scope="scope">
              <el-tooltip class="item" effect="dark" content="This is the date column" placement="top">
                <div slot="content">
                  <p>最近30分钟内接口调用情况</p>
                  <p>健康:成功率>=90%</p>
                  <p>亚健康：成功率>=80%</p>
                  <p>警告:成功率< 80%</p>
                </div>
                <span>健康度<i class="el-icon-question"></i></span>
              </el-tooltip>
            </template>
            <template slot-scope="{ row }">
              <span v-if="row.Status == 1" style="color:#67C23A;">健康</span>
              <span v-else-if="row.Status == 2" style="color:#E6A23C;">亚健康</span>
              <span v-else-if="row.Status == 3" style="color:#F56C6C;">警告</span>
            </template>
          </el-table-column>
          <el-table-column label="状态">
            <template slot-scope="{ row }">
              <el-button v-if="row.FreezeStatus == 0" type="success">正常</el-button>
              <el-button v-else-if="row.FreezeStatus == 1" type="warning">冻结</el-button>
              <el-button v-else-if="row.FreezeStatus == 3" type="danger">禁用</el-button>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作" width="150" align="center">
            <template slot-scope="{ row }" v-if="checkPermission('InterfaceRecord')">
              <el-button v-if="row.FreezeStatus == 3" type="text" @click="reStoreMethod(row)"
                size="small">恢复</el-button>
              <!-- <el-button v-if="row.FreezeStatus != 3" type="text" size="small">禁用</el-button> -->
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
          :limit.sync="table.pageSize" @pagination="paginationFunc" />
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import MallSelect from "@/components/mallSelect";
import {
  ApiHealthList, MethodRestore, MethodsForbidonOrRestore
} from "@/api/monitor";
import { GetMallList, GetCommonApiList } from "@/api/customtools";
export default {
  components: { Pagination , MallSelect},
  data() {
    return {
      searchData: {
        pageInfo: {
          PageIndex: 1,
          PageSize: 20
        },
        MallID: null
      },
      table: {
        pageIndex: 1,
        pageSize: 20,
        total: 20,
        pageData: [],
        listLoading: true
      },
      tableData: [],
      apiList: [],
      mallList: [],
      forbidonRows: []
    };
  },
  mounted() {
    if (this.$route.query.mallid) {
      this.searchData.MallID = parseInt(this.$route.query.mallid)
    }
    this.getInitData();
  },

  methods: {
    getInitData() {
      GetMallList({}).then(response => {
        if (response.m == 1) {
          this.mallList = response.d;
          
        }
      });
      GetCommonApiList({}).then(response => {
        if (response.m == 1) {
          this.apiList = response.d;
        }
      });

      this.getList();
    },
    getList(c) {
      if (c) {
        this.searchData.pageInfo.PageIndex = 1;
      }
      ApiHealthList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d;
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = this.searchData.pageInfo.PageIndex = e.page;
      this.table.pageSize = this.searchData.pageInfo.PageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    reStoreMethod(row) {
      // 接口恢复
      this.$confirm('此操作将会恢复该接口, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        MethodRestore({ MallID: row.MallID, Method: row.Method }).then(response => {
          if (response.m == 1) {
            this.$message({
              type: 'success',
              message: '恢复成功!'
            });
            this.getList();
          }
          else {
            this.$message({
              type: 'error',
              message: response.e
            });
          }
        });

      }).catch(() => {
      });
    },
    handleSelectionChange(val) {
      console.log(val)
      this.forbidonRows = val
    },
    batchForbidonOrRestore(type) {
      var op = type == 2 ? '禁用' : '恢复'
      if (this.forbidonRows == null || this.forbidonRows.length == 0) {
        this.$message({
          type: 'warning',
          message: '请选择需' + op + '的接口!'
        });
        return;
      }

      // 接口恢复
      this.$confirm('此操作将会' + op + '选中的接口, 是否继续?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(() => {
        MethodsForbidonOrRestore({ Status: type, Methods: this.forbidonRows }).then(response => {
          if (response.m == 1) {
            this.$message({
              type: 'success',
              message: op + '成功!'
            });
            this.getList();
          }
          else {
            this.$message({
              type: 'error',
              message: response.e
            });
          }
        });

      }).catch(() => {
      });
    }
  },
  filters: {
    ellipsis(value, len) {
      if (!value) return "";
      if (value.length > len) {
        return value.slice(0, len) + "...";
      }
      return value;
    }
  }
};
</script>
<style scoped></style>

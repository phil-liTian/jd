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
                <!-- <el-select v-model="searchData.MallID" placeholder="请选择" clearable filterable>
                  <el-option
                    v-for="item in mallList"
                    :key="item.MallID"
                    :label="'[' + item.MallID + ']' + item.MallName"
                    :value="item.MallID"
                  >
                  </el-option>
                </el-select> -->
                <mall-select v-model="searchData.MallID"></mall-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="业务模块">
                <el-select v-model="searchData.Business" placeholder="请选择" clearable>
                  <el-option
                    v-for="item in businessList"
                    :key="item.Value"
                    :label="item.Name"
                    :value="item.Value"
                  >
                  </el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="服务商名称">
                <el-select
                  v-model="searchData.ServiceProvider"
                  placeholder="请选择"
                  clearable
                  filterable
                >
                  <el-option
                    v-for="item in providerList"
                    :key="item.Value"
                    :label="item.Name"
                    :value="item.Value"
                  >
                  </el-option>
                </el-select>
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
            <el-button size="small" icon="el-icon-search" @click="getList" type="primary" plain>查询</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box" v-if="checkPermission('MallServiceManage')">
        <el-button
          v-for="item in businessList"
          :key="item.Value"
          plain
          size="small"
          icon="el-icon-plus"
          type="primary"
          @click="addSP(0,item.Value)"
          >{{ item.Name }}</el-button
        >
      </div>
      <div class="mg-result-box">
        <el-table v-loading="table.listLoading" :data="tableData" stripe>
          <el-table-column prop="MallID" label="商场ID" width="70"></el-table-column>
          <el-table-column prop="MallName" label="商场名称"></el-table-column>
          <el-table-column prop="BusinessStr" label="开通业务" width="140"></el-table-column>
          <el-table-column prop="ProviderList" label="开通服务">
            <template slot-scope="{ row }">
              <el-tooltip effect="light" :content="row.ProviderList" placement="top-start">
                <span>{{ row.ProviderList | ellipsis }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column prop="ProcessStatus" label="开通状态" width="200">
            <template slot-scope="{ row }">
              <el-tag :type="row.ProcessStatus === 2 ? 'success' : 'warning'">{{
                row.ProcessStatusStr
              }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column prop="Status" label="状态" width="100">
            <template slot-scope="{ row }">
              <el-button
                v-if="checkPermission('MallServiceManage')"
                :type="row.Status === 0 ? 'warning' : 'success'"
                @click="updateChange(row.ID, row.Status == 0 ? 1 : 0)"
                >{{ row.StatusStr }}</el-button
              >
              <span v-else>{{ row.StatusStr }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="UpdateTime" label="修改时间" width="160"></el-table-column>
          <el-table-column prop="Updator" label="修改人" width="160"></el-table-column>
          <el-table-column prop="operation" label="操作" width="120" fixed="right" align="center">
            <template slot-scope="{ row }" v-if="checkPermission('MallServiceManage')">
              <el-button type="text" size="small" @click="addSP(row.ID,row.Business)">编辑</el-button>
              <el-button
                type="text"
                size="small"
                v-if="row.Status == 0"
                @click="updateChange(row.ID, -1)"
                >删除</el-button
              >
              <!-- <el-button type="text" size="small" @click="monitorInvoke(row.MallID,row.Business,row.ID)">模拟调用</el-button> -->
             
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
import MallSelect from "@/components/mallSelect";
import {
  MallOpenServiceList,
  GetBusinessList,
  GetLittleProviderList,
  ChangeMallServiceStatus
} from "@/api/thirdtool";
import { GetMallList } from "@/api/customtools";
export default {
  components: { Pagination ,MallSelect},
  data() {
    return {
      searchData: {
        MallID:null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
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
      businessList: [],
      providerList: [],
      mallList: []
    };
  },
  mounted() {
    this.getInitData();
  },

  methods: {
    async getInitData() {
      GetBusinessList({Type:1}).then(response => {
        this.businessList = response.d;
      });
      GetLittleProviderList({}).then(response => {
        this.providerList = response.d;
      });
      let response = await GetMallList({})
      if (response.m == 1) {
        this.mallList = response.d;
        if(response.d!=null&&response.d.length>0)
            this.searchData.MallID=response.d[0].MallID
      }
      this.getList();
    },
    getList(c) {
      if (c) {
        this.searchData.pageInfo.pageIndex = 1;
      }
      MallOpenServiceList(this.searchData).then(response => {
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
    addSP(id,type) {
      if(type == 1000)//其他
      {
        this.$router.push("/trdtool/mallopenserviceotheredit?id=" + id+"&type="+type);
      }
      else
        this.$router.push("/trdtool/mallopenserviceedit?id=" + id+"&type="+type);
    },
    updateChange(id, s) {
      var msg = "是否确定启用商场服务";
      if (s == 0) {
        msg = "是否确定冻结商场服务";
      } else if (s == -1) {
        msg = "是否确定删除商场服务";
      }
      this.$confirm(msg, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          ChangeMallServiceStatus({ ID: id, Status: s }).then(response => {
            if (response.m == 1) {
              this.$message({
                message: "操作成功",
                type: "success",
                onClose: () => {
                  this.table.pageIndex = this.searchData.pageInfo.pageIndex = 1;
                  this.getList();
                },
                duration: 500
              });
            }
          });
        })
        .catch(() => {});
    },
    monitorInvoke(mallid,business,id){
      var href = process.env.VUE_APP_TRDAPI_MPHost
      if(business == 100)// 会员
        window.open(href +="MallCardTool/QueryUser?mallid="+mallid, '_blank');
      else
        this.$router.push("/trdtool/mallopenserviceinvoke?id="+id);
    }
  },
  filters: {
    ellipsis(value) {
      if (!value) return "";
      if (value.length > 18) {
        return value.slice(0, 18) + "...";
      }
      return value;
    }
  }
};
</script>
<style scoped>
</style>

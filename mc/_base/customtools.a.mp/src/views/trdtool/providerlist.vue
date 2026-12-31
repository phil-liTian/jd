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
      <div class="mg-operation-box">
        <el-button plain size="small" icon="el-icon-plus" type="primary" @click="addSP(0)"
          >新增服务商</el-button
        >
      </div>
      <div class="mg-result-box">
        <el-table v-loading="table.listLoading" :data="tableData" stripe>
          <el-table-column type="expand">
            <template slot-scope="props">
              <el-form label-position="left" inline class="demo-table-expand">
                <el-form-item label="使用项目">
                  <el-tag
                    style="margin-right:4px;"
                    v-for="item in props.row.Malls"
                    :key="item.MallID"
                    :value="item.MallName"
                    size="medium"
                    effect="plain"
                  >
                    {{ item.MallID }}-{{ item.MallName }}
                  </el-tag>
                </el-form-item>
              </el-form>
            </template>
          </el-table-column>
          <el-table-column prop="ID" label="ID" width="50"></el-table-column>
          <el-table-column prop="BusinessStr" label="业务模块"></el-table-column>
          <el-table-column prop="ServiceProviderStr" label="服务商(编码)" width="200">
            <template slot-scope="{ row }">
              {{row.ServiceProviderStr}}（{{ row.ServiceProvider }}）
            </template>
          </el-table-column>
          <el-table-column prop="ServiceVersionStr" label="服务版本"></el-table-column>
          <el-table-column prop="MallsCount" label="使用项目"></el-table-column>
          <el-table-column prop="IsInterFace" label="接口模板">
            <template slot-scope="{ row }">
              <el-button :type="row.IsInterFace ? 'success' : 'warning'">{{
                row.InterFaceStr
              }}</el-button>
            </template>
          </el-table-column>
          <el-table-column prop="status" label="状态">
            <template slot-scope="{ row }">
              <el-button
                :type="row.Status === 0 ? 'warning' : 'success'"
                @click="updateChange(row.ID, row.Status == 0 ? 1 : 0)"
                >{{ row.StatusStr }}</el-button
              >
            </template>
          </el-table-column>
          <el-table-column prop="Remark" label="服务商说明" width="180">
            <template slot-scope="{ row }">
              <span v-html="row.Remark"></span>
            </template>
          </el-table-column>
          <el-table-column prop="UpdateTime" label="修改时间" width="160"></el-table-column>
          <el-table-column prop="Updator" label="修改人"></el-table-column>
          <el-table-column prop="operation" label="操作" width="140" fixed="right" align="center">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="addSP(row.ID)">编辑</el-button>
              <el-button
                type="text"
                size="small"
                v-if="row.Status == 0"
                @click="updateChange(row.ID, -1)"
                >删除</el-button
              >
              <el-button type="text" size="small" @click="toInerface(row.ID)"
                >接口模板配置</el-button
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
import {
  ProviderList,
  GetBusinessList,
  GetLittleProviderList,
  ChangeProviderStatus,
  RefreshServiceProvider
} from "@/api/thirdtool";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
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
      providerList: []
    };
  },
  mounted() {
    this.getList();
    this.getInitData();
  },

  methods: {
    getInitData() {
      GetBusinessList({}).then(response => {
        this.businessList = response.d;
      });
      GetLittleProviderList({}).then(response => {
        this.providerList = response.d;
      });
      // RefreshServiceProvider().then(response => {
      //   this.businessList = response.d;
      // });
    },
    getList(c) {
      if (c) {
        this.searchData.pageInfo.pageIndex = 1;
      }
      ProviderList(this.searchData).then(response => {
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
    addSP(id) {
      this.$router.push("/trdtool/provideredit?id=" + id);
    },
    toInerface(id) {
      this.$router.push("/trdtool/interfacelist?providerId=" + id);
    },
    updateChange(id, s) {
      var msg = "是否确定启用该服务商";
      if (s == 0) {
        msg = "是否确定冻结该服务商";
      } else if (s == -1) {
        msg = "是否确定删除该服务商";
      }
      this.$confirm(msg, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          ChangeProviderStatus({ ID: id, Status: s }).then(response => {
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
    }
  }
};
</script>
<style scoped>
</style>

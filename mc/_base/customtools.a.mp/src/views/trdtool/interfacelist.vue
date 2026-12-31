<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          <span style="color: red"
            >({{ provider.BusinessStr }}-{{ provider.ServiceProviderStr }}-{{provider.ServiceVersionStr}})</span
          >{{ this.$route.meta.title }}
        </h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" label-width="150px" size="large">
          <el-row>
            <el-col :span="8">
              <el-form-item label="接口名称">
                <el-select
                  v-model="searchData.MethodName"
                  clearable
                  filterable
                  allow-create
                  default-first-option
                  placeholder="请选择"
                >
                  <el-option
                    v-for="item in methodNameList"
                    :key="item.Name"
                    :label="item.Name"
                    :value="item.Name"
                  >
                    <span style="float: left">{{ item.Name }}</span>
                    <span style="float: right; color: #8492a6; font-size: 13px">{{
                      item.Desc
                    }}</span>
                  </el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="第三方接口名称">
                <el-input v-model="searchData.ThirdMethodName" placeholder="请输入第三方接口名称">
                </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="供应商">
                <el-input v-model="searchData.Supplier" placeholder="请输入供应商"> </el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="8">
              <el-form-item
                label="接口地址"
                prop="Url"
                :rules="{ required: false, message: '请输入接口地址', trigger: 'blur' }"
              >
                <el-input v-model="searchData.Url" placeholder="请输入接口地址"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item prop="Status" label="状态">
                <el-select v-model="searchData.Status" style="width: 100%" clearable>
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
        <el-button plain size="small" type="primary" @click="addInterface(0)"
          >新增接口模板</el-button
        >
        <el-button plain size="small" type="primary" @click="toproviderlist()"
          >服务商列表</el-button
        >
        <el-button plain size="small" type="primary" @click="batchAddTempls()">批量新增</el-button>
      </div>
      <div class="mg-result-box">
        <el-table v-loading="table.listLoading" :data="tableData" stripe>
          <el-table-column prop="ID" label="ID" width="50"></el-table-column>
          <el-table-column prop="Supplier" label="供应商" width="110">
            <template slot-scope="{ row }">
              <span>{{ row.Supplier }}({{ row.ServiceVersionStr }})</span>
            </template>
          </el-table-column>
          <el-table-column prop="MethodName" label="接口名称" width="180"></el-table-column>
          <el-table-column prop="ThirdMethodName" label="外部接口名称" width="160">
            <template slot-scope="{ row }">
              <el-tooltip effect="light" :content="row.ThirdMethodName" placement="top-start">
                <span>{{ row.ThirdMethodName | ellipsis }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column prop="Url" label="接口地址" width="140">
            <template slot-scope="{ row }">
              <el-tooltip effect="light" :content="row.Url" placement="top-start">
                <span>{{ row.Url | ellipsis }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column prop="InterfaceTypeStr" label="请求类型"></el-table-column>
          <el-table-column prop="Description" label="接口描述" width="140">
            <template slot-scope="{ row }">
              <el-tooltip effect="light" :content="row.Description" placement="top-start">
                <span>{{ row.Description | ellipsis }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column prop="TimeOut" label="超时时间"></el-table-column>
          <el-table-column prop="UpdateTime" label="修改时间" width="160"></el-table-column>
          <el-table-column prop="Updator" label="修改人" width="140"></el-table-column>
          <el-table-column prop="Status" label="状态" width="80">
            <template slot-scope="{ row }">
              <el-button
                :type="row.Status === 0 ? 'warning' : 'success'"
                @click="updateChange(row.ID, row.Status == 0 ? 1 : 0)"
                >{{ row.Status == 0 ? "冻结" : "启用" }}</el-button
              >
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作" width="120" fixed="right" align="center">
            <template slot-scope="{ row }">
              <el-button type="text" @click="addInterface(row.ID)">编辑</el-button>
              <el-button type="text" @click="cloneInterface(row.ID)">克隆</el-button>
              <el-button
                type="text"
                size="small"
                v-if="row.Status == 0"
                @click="updateChange(row.ID, -1)"
                >删除</el-button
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
    <el-dialog title="批量导入接口模板" :visible.sync="dialogVisible" width="30%">
      <div>
        将把项目MallID为
        <el-input v-model="bitData.SrcMallID" placeholder="" style="width:120px;"></el-input>
         供应商为
        <el-input v-model="bitData.Supplier" placeholder="" style="width:120px;"></el-input>
      </div>
     
      <div style="padding-top:20px;">
        的接口批量导入为<span style="color: red"
            > “{{ provider.BusinessStr }}-{{ provider.ServiceProviderStr }}-{{provider.ServiceVersionStr}}”</span> 的接口模板
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="doBatchAdd">确定导入</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
  InterfaceList,
  ChangeInterface,
  GetProviderDetail,
  GetMethodName,
  CloneInterfaceTemplate,
  SetInterfaceTemplate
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
      providerList: [],
      providerId: 0,
      provider: {},
      methodNameList: [],
      dialogVisible: false,
      bitData: {
        SrcMallID: null
      }
    };
  },
  mounted() {
    this.providerId = this.$route.query.providerId || "0";
    this.searchData.ProviderId = this.providerId;
    this.getList();
    this.getInitData();
  },

  methods: {
    getInitData() {
      GetProviderDetail({ ID: this.providerId }).then(response => {
        if (response.m == 1) {
          this.provider = response.d;
        }
      });
      GetMethodName({}).then(response => {
        this.methodNameList = response.d;
      });
    },
    getList(c) {
      if (c) {
        this.searchData.pageInfo.pageIndex = 1;
      }
      InterfaceList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d;
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    cloneInterface(id) {
      CloneInterfaceTemplate({ ID: id }).then(response => {
        if (response.m == 1) {
          this.getList();
        } else {
          this.$message({
            message: response.e,
            type: "error",
            onClose: () => {},
            duration: 700
          });
        }
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = this.searchData.pageInfo.pageIndex = e.page;
      this.table.pageSize = this.searchData.pageInfo.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    addInterface(id) {
      this.$router.push("/trdtool/interfaceedit?providerId=" + this.providerId + "&id=" + id);
    },
    toproviderlist() {
      this.$router.push("/trdtool/providerlist");
    },
    batchAddTempls() {
      this.dialogVisible = true;
    },
    doBatchAdd(){
      console.log(this.bitData)
      this.bitData.ServiceProviderID=this.providerId
      if(!this.bitData.SrcMallID){
          this.$message({
            message: "选择项目",
            type: "error",
            duration: 700
          });
          return;
      }
      if(!this.bitData.Supplier){
          this.$message({
            message: "输入供应商",
            type: "error",
            duration: 700
          });
          return;
      }
      SetInterfaceTemplate(this.bitData).then(response => {
            if (response.m == 1) {
              this.$message({
                message: "操作成功",
                type: "success",
                onClose: () => {
                  this.dialogVisible = false;
                  this.getList(1);
                },
                duration: 500
              });
            }
          });
    },
    updateChange(id, s) {
      var msg = "是否确定启用接口配置";
      if (s == 0) {
        msg = "是否确定冻结接口配置";
      } else if (s == -1) {
        msg = "是否确定删除接口配置";
      }
      this.$confirm(msg, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          ChangeInterface({ ID: id, Status: s }).then(response => {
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

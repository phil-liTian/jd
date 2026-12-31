<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="账号名称">
                  <el-input placeholder="请输入" v-model="searchData.accountName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="账号类型">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.accountType"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="集团账号"></el-option>
                    <el-option :value="2" label="单商场账号"></el-option>
                    <el-option :value="4" label="多商场账号"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.accountStatus"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="待激活"></el-option>
                    <el-option :value="2" label="已激活"></el-option>
                    <el-option :value="-1" label="激活失败"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
              <el-button size="small" round @click="reset">重 置</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="addAccount" type="primary">新增账号</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="AccountName" label="账号名称"></el-table-column>
            <el-table-column prop="RealName" label="姓名"></el-table-column>
            <el-table-column prop="AccountTypeStr" label="账号类型"></el-table-column>
            <el-table-column prop="MallNames" label="所属商场"></el-table-column>
            <el-table-column prop="RoleNames" label="角色"></el-table-column>
            <el-table-column prop="StatusStr" label="状态"></el-table-column>
            <el-table-column prop="CreateTime" label="创建时间"></el-table-column>
            <el-table-column fixed="right" label="操作" width="100">
              <template slot-scope="scope">
                <el-button @click="editAccount(scope.row)" type="text" size="small">编辑</el-button>
                <el-button @click="delAccount(scope.row)" type="text" size="small">删除</el-button>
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
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { ThirdAccountList, DeleteAccount } from "@/api/custom";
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
        listLoading: true
      },
      tableData: []
    };
  },
  mounted() {
    this.getList();
  },
  methods: {
    reset() {
      this.searchData = {
        accountName: null,
        accountType: null,
        accountStatus: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      };
    },
    async getList(c) {
      let then = this;
      if (c) {
        this.searchData.pageInfo = {
          PageIndex: 1,
          PageSize: 10
        };
      }
      ThirdAccountList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d;
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageInfo = { pageIndex: this.table.pageIndex, pageSize: this.table.pageSize };
      this.getList();
    },
    editAccount(row) {
      console.log(row);
      this.$router.push({ path: "/a/custom/jindi/addAccount", query: { id: row.ID } });
    },
    delAccount(row) {
      console.log(row);
      this.$confirm("此操作将会删除该用户, 是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          DeleteAccount({ id: row.ID }).then(response => {
            if (response.m == 1) {
              this.$message({
                type: "success",
                message: "删除成功!"
              });
              this.getList(1)
            }
            else{
              this.$message({
                type: "fail",
                message: response.e
              });
            }
          });
        })
        .catch(() => {});
    },
    addAccount() {
      // this.$router.push({ path: '/a/custom/jindi/addAccount', query: { id: 0 } })
      this.$router.push({ path: "/a/custom/jindi/addAccount" });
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
</style>

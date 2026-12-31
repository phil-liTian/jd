<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="配置内容：">
                  <el-input
                    v-model="searchData.checkValue"
                    placeholder="请输入"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="配置类型：">
                  <el-select
                    v-model="searchData.checkType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    filterable
                  >
                    <el-option :value="1" label="白名单" />
                    <el-option :value="2" label="黑名单" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态：">
                  <el-select
                    v-model="searchData.status"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="正常" />
                    <el-option :value="2" label="冻结" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchFuc"
                >搜索</el-button
              >
              <el-button type="text" round @click="clearSearchFuc">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            type="primary"
            v-if="checkPermission('CheckConfigEdit')"
            @click="showUpdateDilag"
            >新增配置</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            v-if="table.pageData && table.pageData.length"
            ref="multipleTable"
            :data="table.pageData"
            stripe
          >
            <el-table-column prop="id" label="ID" min-width="5%" />
            <el-table-column prop="checkValue" label="配置内容" min-width="20%" />
            <el-table-column prop="checkType" label="配置类型" min-width="10%">
              <template slot-scope="scope">
                <span v-if="scope.row.checkType == 1">白名单</span>
                <span v-if="scope.row.checkType == 2">黑名单</span>
              </template>
            </el-table-column>
            <el-table-column prop="businessType" label="业务类型" min-width="10%">
              <template slot-scope="scope">
                <span v-if="scope.row.businessType == 1">Referer拦截</span>
              </template>
            </el-table-column>
            <el-table-column prop="desc" label="描述" min-width="20%" />
            <el-table-column prop="updator" label="最近修改" min-width="20%">
              <template slot-scope="scope">
                <div v-html="scope.row.updator + ';' + scope.row.updateTime" />
              </template>
            </el-table-column>
            <el-table-column prop="status" label="状态" min-width="5%">
              <template slot-scope="scope">
                <span v-if="scope.row.status == 1">正常</span>
                <span v-if="scope.row.status == 0">冻结</span>
                <span v-if="scope.row.status == -1">删除</span>
              </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作" min-width="10%">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  v-if="checkPermission('CheckConfigEdit')"
                  @click="showUpdateDilag(scope.row)"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  v-if="checkPermission('CheckConfigEdit')"
                  @click="deleteConfig(scope.row)"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
          <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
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

    <UpdateDilag ref="UpdateDilag" :visible.sync="dialogUpdateVisable"></UpdateDilag>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import EmptyArea from "@/components/MP/empty";
import { getPage, save } from "@/api/checkConfig";
import UpdateDilag from "./components/update";
export default {
  components: { Pagination, EmptyArea, UpdateDilag },
  data() {
    return {
      searchData: {},
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true
      },
      dialogUpdateVisable: false
    };
  },
  created() {
    this.searchFuc();
  },
  methods: {
    //初始化查询
    async searchFuc() {
      this.table.pageIndex = 1;
      this.table.pageData = [];
      this.getPage();
    },
    //翻页
    paginationFunc(page) {
      this.table.pageIndex = page.page;
      this.getPage();
    },
    //查询集团列表
    async getPage() {
      const requestData = {
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        checkValue: this.searchData.checkValue,
        checkType: this.searchData.checkType,
        status: this.searchData.status
      };
      this.table.listLoading = true;
      try {
        const res = await getPage(requestData);
        if (res.d && res.d.data) {
          this.table.pageData = res.d.data.data;
          this.table.total = res.d.data.totalCount;
        } else {
          this.table.total = 0;
        }
      } catch (e) {
        this.table.listLoading = false;
        this.table.pageData = [];
        this.table.total = 0;
      }
      this.table.listLoading = false;
    },
    //清空查询条件
    async clearSearchFuc() {
      this.searchData = {};
    },
    //打开编辑弹窗
    showUpdateDilag(row) {
      this.dialogUpdateVisable = true;
      this.$refs.UpdateDilag.onOpen(row);
    },
    deleteConfig(row) {
      this.$confirm("确认删除该条配置吗?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        row.status = -1;
        save(row).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.$message({
              message: "保存成功！",
              type: "success"
            });
            this.getPage();
          } else {
            this.$message.error("保存失败！");
            console.log(res);
          }
        });
      });
    }
  }
};
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}
</style>
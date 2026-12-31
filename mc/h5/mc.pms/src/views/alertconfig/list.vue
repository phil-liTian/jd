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
                <el-form-item label="手机号">
                  <el-input
                    v-model="searchData.account"
                    placeholder="请输入手机号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业务类型">
                  <el-select
                    v-model="searchData.bizType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="销管审核"></el-option>
                    <el-option :value="2" label="项目审核"></el-option>
                    <el-option :value="3" label="运营审核"></el-option>
                    <el-option :value="4" label="维保确认"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                >搜索</el-button
              >
              <el-button type="text" round @click="resetSearch">重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button type="primary" v-if="checkPermission('AlertConfigEdit')" @click="ShowAdd"
            >新增</el-button
          >
        </div>
        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            v-if="table.pageData.length"
            :data="table.pageData"
          >
            <el-table-column prop="msgType" label="发送类型">
              <template slot-scope="scope">
                <span v-if="scope.row.msgType == 1">短信</span>
              </template>
            </el-table-column>
            <el-table-column prop="account" label="接收人" />
            <el-table-column prop="bizType" label="业务类型">
              <template slot-scope="scope">
                <span v-if="scope.row.bizType == 1">销管审核</span>
                <span v-if="scope.row.bizType == 2">项目审核</span>
                <span v-if="scope.row.bizType == 3">运营审核</span>
                <span v-if="scope.row.bizType == 4">维保确认</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="200">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  v-if="checkPermission('AlertConfigEdit')"
                  size="small"
                  @click="showEdit(scope.row)"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  v-if="checkPermission('AlertConfigDelete')"
                  size="small"
                  @click="del(scope.row)"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
          <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
        </div>
        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :autoScroll="false"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
    <el-dialog
      :title="'新增'"
      :visible="dialogAddVisible"
      width="40%"
      @close="dialogAddVisible = false"
    >
      <el-form label-width="100px">
        <el-form-item label="手机号">
          <el-input
            style="width: 50%"
            v-model="addForm.account"
            clearable
            placeholder="请输入手机号"
          />
        </el-form-item>
        <el-form-item label="业务类型">
          <el-select v-model="addForm.bizType" style="width: 50%" clearable placeholder="请选择">
            <el-option :value="1" label="销管审核"></el-option>
            <el-option :value="2" label="项目审核"></el-option>
            <el-option :value="3" label="运营审核"></el-option>
            <el-option :value="4" label="维保确认"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="内容模板">
          <el-input
            type="textarea"
            style="width: 90%"
            v-model="addForm.tempContent"
            :autosize="{ minRows: 2, maxRows: 10 }"
            maxlength="200"
            show-word-limit
          />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogAddVisible = false">取消</el-button>
        <el-button type="primary" @click="saveConfig">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { getAlertConfigList, save, del } from "@/api/alertconfig";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
export default {
  name: "productList",
  components: {
    Pagination,
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      searchData: {},
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      dialogAddVisible: false,
      addForm: {}
    };
  },
  created() {},
  async mounted() {
    await this.searchHandle();
  },
  methods: {
    async searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getList();
    },
    async resetSearch() {
      (this.searchData = {}), this.searchHandle();
    },

    async getList() {
      let submitdata = { ...this.searchData, ...this.table };
      let res = await getAlertConfigList(submitdata);
      let { bizCode, data, msg, totalCount } = res.d.data || {};
      this.table.listLoading = false;
      this.table.pageData = data;
      this.table.total = totalCount;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getAlertConfigList();
    },
    ShowAdd() {
      this.addForm = {};
      this.dialogAddVisible = true;
    },
    showEdit(row) {
      this.addForm = row;
      this.dialogAddVisible = true;
    },
    async saveConfig() {
      var req = this.addForm;
      var res = await save(req);
      var success = res.m == 1 && res.d.bizCode == 1;
      var message = res.m != 1 ? res.e : res.d.msg;
      if (success) {
        var that = this;
        that.$message({
          type: "success",
          message: "提交成功!"
        });
        this.dialogAddVisible = false;
        setTimeout(function() {
          that.getList();
        }, 300);
      } else {
        this.$message({
          type: "error",
          message: message
        });
        console.log(message);
      }
    },
    del(row) {
      this.$confirm("此操作将永久删除该数据, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(async () => {
        var res = await del({ id: row.id });
        var success = res.m == 1 && res.d.bizCode == 1;
        var message = res.m != 1 ? res.e : res.d.msg;
        debugger;
        if (success) {
          var that = this;
          that.$message({
            type: "success",
            message: "删除成功!"
          });
          setTimeout(function() {
            that.getList();
          }, 300);
        } else {
          this.$message({
            type: "error",
            message: message
          });
          console.log(message);
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
::v-deep .el-table {
  thead.is-group {
    .first-col {
      background: #8ccdfb;
    }
    .second-col {
      background: #95de64;
    }
    .third-col {
      background: #d7d7d7;
    }
  }
}
</style>

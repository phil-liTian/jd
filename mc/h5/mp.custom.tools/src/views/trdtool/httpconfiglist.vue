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
              <el-form-item label="名称">
                <el-input v-model="searchData.Method" placeholder="请输入名称"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="接口地址">
                <el-input v-model="searchData.Url" placeholder="请输入接口地址"> </el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="small" icon="el-icon-search" @click="getList" type="primary" plain>查询</el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-result-box">
        <el-table v-loading="table.listLoading" :data="tableData" stripe>
          <el-table-column prop="Name" label="名称" align="center"></el-table-column>
          <el-table-column prop="TestValue" show-overflow-tooltip label="测试值"></el-table-column>
          <el-table-column
            prop="ProdcutValue"
            show-overflow-tooltip
            label="正式值"
          ></el-table-column>
          <el-table-column
            prop="Description"
            label="接口地址描述"
            show-overflow-tooltip
          ></el-table-column>
          <el-table-column prop="UpdateTime" label="修改时间" width="150"></el-table-column>
          <el-table-column prop="Updator" label="修改人" width="100"></el-table-column>
          <el-table-column prop="operation" label="操作" width="140" fixed="right" align="center">
            <template slot-scope="{ row }">
              <el-button
                type="text"
                v-if="checkPermission('HttpMessageManage')"
                size="small"
                @click="dialogForm(row.ID)"
                >修改</el-button
              >
              <el-button
                type="text"
                v-if="checkPermission('HttpMessageList')"
                size="small"
                @click="dialogTable(row.ID)"
                >修改记录</el-button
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
    <el-dialog title="接口地址" :visible.sync="dialogFormVisible">
      <el-form ref="form" :model="form">
        <el-row :gutter="24">
          <el-col>
            <el-form-item
              prop="Url"
              label="接口地址"
              :label-width="formLabelWidth"
              :rules="{ required: true, message: '请输入接口地址', trigger: 'blur' }"
            >
              <el-input
                v-model="form.Url"
                placeholder="请输入接口地址"
                autocomplete="off"
              ></el-input>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogFormVisible = false">取 消</el-button>
        <el-button type="primary" @click="onSubmitHttpConfig()">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog title="修改记录" :visible.sync="dialogTableVisible" width="85%">
      <el-table :data="modifyLogList">
        <el-table-column property="TestValue" label="测试值"></el-table-column>
        <el-table-column property="ProdcutValue" label="生产值"></el-table-column>
        <el-table-column property="ModifyValue" label="修改值"></el-table-column>
        <el-table-column property="UpdateTime" label="修改时间" width="150"></el-table-column>
        <el-table-column property="Updator" label="修改人" width="120"></el-table-column>
        <el-table-column prop="operation" label="操作" width="80" fixed="right" align="center">
          <template slot-scope="{ row }" v-if="checkPermission('HttpMessageManage')">
            <el-button type="text" size="small" @click="onSubmitReductionHttpConfig(row.ID)"
              >还原</el-button
            >
          </template>
        </el-table-column>
      </el-table>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
  GetHttpConfigList,
  UpdateHttpConfig,
  GetHttpConfigModifyLogList,
  ReductionHttpConfig
} from "@/api/thirdtool";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        },
        MallID: 0
      },
      form: {
        ID: null,
        Url: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        pageData: [],
        listLoading: true
      },
      tableData: [],
      mallid: 0,
      dialogFormVisible: false,
      formLabelWidth: "120px",
      dialogTableVisible: false,
      httpConfigID: null,
      modifyLogList: [],
      innerVisible: false
    };
  },
  mounted() {
    this.mallid = this.$route.query.mallid || 0;
    this.searchData.MallID = this.mallid;
    this.getList();
    this.getInitData();
  },
  methods: {
    getInitData() {},
    getList(c) {
      if (c) {
        this.searchData.pageInfo.pageIndex = 1;
      }
      GetHttpConfigList(this.searchData).then(response => {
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
    dialogForm(id) {
      this.form.ID = id;
      this.dialogFormVisible = true;
    },
    onSubmitHttpConfig() {
      this.$refs["form"].validate(valid => {
        if (valid) {
          var postData = this.form;
          console.log(postData);
          UpdateHttpConfig(postData).then(response => {
            if (response.m == 1 && response.d == true) {
              this.$message({
                message: "保存成功",
                type: "success",
                onClose: () => {
                  this.getList();
                },
                duration: 700
              });
            }
          });
        }
      });
      this.dialogFormVisible = false;
    },
    getModifyLogList(id) {
      GetHttpConfigModifyLogList({ ID: id }).then(response => {
        if (response.m == 1) {
          this.modifyLogList = response.d;
        }
      });
    },
    dialogTable(id) {
      this.getModifyLogList(id);
      this.httpConfigID = id;
      this.dialogTableVisible = true;
    },
    onSubmitReductionHttpConfig(id) {
      var postData = {
        ID: this.httpConfigID,
        LogID: id
      };
      console.info(postData);
      this.$confirm("此操作将还原本次修改, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          ReductionHttpConfig(postData).then(response => {
            if (response.m == 1 && response.d == true) {
              this.$message({
                message: "保存成功",
                type: "success",
                onClose: () => {
                  this.getList();
                },
                duration: 700
              });
            }
            this.dialogTableVisible = false;
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消",
            duration: 1500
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

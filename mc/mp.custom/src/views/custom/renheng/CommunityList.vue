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
                <el-form-item label="城市">
                  <el-input v-model="searchData.CityName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="社区">
                  <el-input v-model="searchData.CommunityName" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <div>
            <el-button slot="trigger" size="small" type="primary" plain @click="addRow()"
              >新增</el-button
            >
            <el-upload
              class="upload-demo"
              ref="uploadFile"
              accept=".xls,.xlsx"
              action=""
              :multiple="false"
              :on-change="handleChange"
              :auto-upload="false"
              :limit="1"
              :show-file-list="false"
            >
              <el-button slot="trigger" size="small" type="primary" plain>批量新增</el-button>
            </el-upload>
            <el-button size="small" @click="downloadTemp()" style="margin-left: 10px"
              ><i class="el-icon-download"></i>下载批量新增模板</el-button
            >
            <el-link type="danger" disabled style="color: #f56c6c; margin-left: 10px"
              >一次性处理不超过2000条数据</el-link
            >
          </div>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="CityName" label="城市" width="180"> </el-table-column>
            <el-table-column prop="CommunityName" label="社区"> </el-table-column>
            <el-table-column label="操作" width="250" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="updateRow(row)">编辑</el-button>
                <el-button type="text" size="small" @click="deleteRow(row)">删除 </el-button>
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
    <el-dialog
      :title="dialogFormData.title"
      :visible.sync="editDialogVisible"
      v-if="editDialogVisible"
      width="800px"
    >
      <el-form :model="dialogFormData" label-width="150px" ref="dialogFormData">
        <el-form-item
          label="城市"
          :rules="[{ required: true, message: '请填写城市名称', trigger: 'blur' }]"
          prop="CityName"
        >
          <el-input v-model="dialogFormData.CityName" clearable></el-input>
        </el-form-item>
        <el-form-item
          label="社区"
          :rules="[{ required: true, message: '请填写社区名称', trigger: 'blur' }]"
          prop="CommunityName"
        >
          <el-input v-model="dialogFormData.CommunityName" clearable></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="editDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="doUpdateRow">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
  
  <script>
import Pagination from "@/components/Pagination";
import {
  getCommunityInfoList,
  updateCommunityInfo,
  batchImportCommunityInfo,
  deleteCommunityInfo
} from "@/api/renheng-api";
import { mapGetters } from "vuex";
import { uploadFile } from "@/utils";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        CityName: "",
        CommunityName: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      dialogFormData: {
        CityName: "",
        CommunityName: "",
        Id: 0,
        title: "新增社区"
      },
      editDialogVisible: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    doUpdateRow() {
      this.$refs["dialogFormData"].validate(valid => {
        if (valid) {
          updateCommunityInfo({ ...this.dialogFormData })
            .then(response => {
              if (response.m == 1) {
                if (response.d.bizCode == 1) {
                  this.editDialogVisible = false;
                  this.$message.success("操作成功");
                  this.getList();
                } else {
                  this.$message.error(response.d.msg || "网络异常，请稍后重试");
                }
              } else {
                this.$message.error(response.e || "网络异常，请稍后重试");
              }
            })
            .catch(err => {
              this.$message.error(err.e || "网络异常，请稍后重试");
            });
        }
      });
    },
    updateRow(row) {
      this.dialogFormData = _.cloneDeep({
        ...row,
        title: "编辑社区"
      });
      this.editDialogVisible = true;
    },
    deleteRow(row) {
      this.$confirm(`是否删除【${row.CommunityName}】社区?`, '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
              deleteCommunityInfo({ id: row.Id }).then(res => {
                  debugger
                    if (res.d.bizCode==1) {
                      this.getList();
                        this.$message({
                            type: 'success',
                            message: '删除成功!'
                        });
                    } else {
                        this.$message({
                            type: 'error',
                            message: res.d.msg
                        });
                    }
                })

            }).catch(() => {
                this.$message({
                    type: 'info',
                    message: '已取消删除'
                });
            });
    },
    addRow() {
      this.dialogFormData = _.cloneDeep({
        CityName: "",
        CommunityName: "",
        Id: 0,
        title: "新增社区"
      });
      this.editDialogVisible = true;
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      this.table.listLoading = true;
      getCommunityInfoList(this.searchData).then(response => {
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
    },
    downloadTemp() {
      window.open(
        `https://oss.mallcoo.cn/public/78kf2c5a-1cc0-4e3e-a91d-7e60410c37dc.xlsx?alias=%e7%a4%be%e5%8c%ba%e6%a8%a1%e6%9d%bf.xlsx`
      );
    },
    handleChange(file) {
      if (file) {
        uploadFile({ file: file.raw }).then(res => {
          if (res.m == 1) {
            batchImportCommunityInfo({ FileUrl: res.d, FileName: file.name }).then(response => {
              if (response.m == 1 && response.d) {
                if (response.d.bizCode == 1) {
                  this.$message({
                    message: "异步导入中，请刷新列表加在！！！",
                    type: "success"
                  });
                  this.getList();
                } else {
                  this.$message.error(response.d.msg || "网络异常，请稍后重试");
                }
              } else {
                this.$message.error(response.e || "网络异常，请稍后重试");
              }
            });
          } else {
            this.$message.error(response.d.msg || "上传文件失败");
          }
        });
        this.$refs.uploadFile.clearFiles();
      }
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
  
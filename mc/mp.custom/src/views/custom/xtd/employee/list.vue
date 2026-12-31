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
                <el-form-item label="员工工号">
                  <el-input v-model="searchData.WorkNumber" clearable></el-input>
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
            <el-button size="small" @click="goReceiveRecord()"
              >领取记录</el-button
            >
          <el-button size="small" @click="goImportRecord()"
              >导入记录</el-button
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
              <el-button slot="trigger" size="small" type="primary" plain>导入员工</el-button>
            </el-upload>
            <el-button size="small" @click="downloadTemp()" style="margin-left: 10px"
              ><i class="el-icon-download"></i>下载模板</el-button
            >
            <el-link type="danger" disabled style="color: #f56c6c; margin-left: 10px"
              >一次性处理不超过5000条数据</el-link
            >
          </div>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="WorkNumber" label="员工工号">
            </el-table-column>
            <el-table-column prop="IDCardLastSixDigits" label="身份证后六位">
            </el-table-column>
            <el-table-column prop="CreateTime" label="添加时间">
            </el-table-column>
            <el-table-column prop="Creator" label="添加人"></el-table-column>
            <!-- <el-table-column prop="creator" label="创建人" width="150"></el-table-column>
            <el-table-column prop="updateTime" label="最后更新时间" width="150">
              <template slot-scope="{ row }">
                {{ $moment(row.updateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column> -->
            <el-table-column label="操作" width="100" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="del(row.Id)">删除</el-button>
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
    <el-dialog title="操作记录" :visible.sync="dialoglogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { getEmployeePage, importEmployee,deleteEmployee } from "@/api/xtd-api";
import { mapGetters } from "vuex";
import { uploadFile } from "@/utils";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        datetime: "",
        createTimeStart: "",
        createTimeEnd: "",
        type: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      logsData: [],
      tableData: [],
      dialoglogVisible: false,
      processingStatus: {
        "-1": "处理失败",
        0: "未执行",
        1: "执行中",
        2: "处理成功"
      },
      typeEnums: [
        {
          key: 1,
          value: "延长保级"
        },
        {
          key: 2,
          value: "调整卡级"
        }
      ],
      typeStatus: {
        1: "延长保级",
        2: "调整卡级"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    del(id) {
      this.$confirm("此操作将会删除该员工信息, 是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          deleteEmployee({ id: id,MallID:this.mallId }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "删除成功!"
              });
              this.getList(1);
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => {});
    },
    handleChange(file) {
      if (file) {
        uploadFile({ file: file.raw }).then(res => {
          if (res.m == 1) {
            importEmployee({ fileName: file.name, fileUrl: res.d }).then(response => {
              if (response.m == 1 && response.d) {
                if (response.d.bizCode == 1) {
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
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      this.table.listLoading = true;
      getEmployeePage(this.searchData).then(response => {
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
        `https://oss.mallcoo.cn/public/73y5y933-d419-4d16-b53e-fc7dc11b7466.xlsx?alias=%e5%af%bc%e5%85%a5%e5%91%98%e5%b7%a5%e6%a8%a1%e6%9d%bf.xlsx`
      );
    },
    goImportRecord(){
      this.$router.push({
        path: "/a/custom/xtd/importRecord",
        query: { mallId: this.mallId}
      });
    } ,
    goReceiveRecord(){
      this.$router.push({
        path: "/a/custom/xtd/employee/receiveRecord",
        query: { mallId: this.mallId}
      });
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

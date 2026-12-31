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
                <el-form-item label="问题">
                  <el-input
                    v-model="searchData.Question"
                    clearable
                    placeholder="模糊搜索问题"
                  ></el-input>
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
          </div>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="Question" label="问" width="350"> </el-table-column>
            <el-table-column prop="Answer" label="答">
              <template slot-scope="{ row }">
                <pre class="content-font">{{ row.Answer }}</pre>
              </template>
            </el-table-column>
            <el-table-column prop="ResolvedCount" label="已解决" width="80">
              <template slot-scope="{ row }">
                <el-link type="primary" v-if="row.ResolvedCount>0" @click="showResolved(row.Id,1)">{{row.ResolvedCount}}</el-link>
                <span v-else>{{row.ResolvedCount}}</span>
              </template>
            </el-table-column>
            <el-table-column prop="UnresolvedCount" label="未解决" width="80"> 
              <template slot-scope="{ row }">
                <el-link type="primary" v-if="row.UnresolvedCount>0" @click="showResolved(row.Id,2)">{{row.UnresolvedCount}}</el-link>
                <span v-else>{{row.UnresolvedCount}}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="250" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="updateRow(row)">编辑</el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="updateRowStatus(row, 2)"
                  v-if="row.Status != 2"
                  >隐藏
                </el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="updateRowStatus(row, 1)"
                  v-if="row.Status != 1"
                  >展示
                </el-button>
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
      <el-form :model="dialogFormData" label-width="60px" ref="dialogFormData">
        <el-form-item
          label="问"
          :rules="[{ required: true, message: '请填写问题', trigger: 'blur' }]"
          prop="Question"
        >
          <el-input v-model="dialogFormData.Question" clearable></el-input>
        </el-form-item>
        <el-form-item
          label="答"
          :rules="[{ required: true, message: '请填写回答', trigger: 'blur' }]"
          prop="Answer"
        >
          <el-input v-model="dialogFormData.Answer" clearable type="textarea" :rows="10"></el-input>
        </el-form-item>
        <el-form-item label="关键字" prop="Keywords">
          <el-select
            v-model="dialogFormData.Keywords"
            multiple
            filterable
            allow-create
            default-first-option
            placeholder="请输入关键字"
            style="width: 100%"
          >
          </el-select>
          <el-option
            v-for="item in dialogFormData.Keywords"
            :key="item"
            :label="item"
            :value="item"
          >
          </el-option>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="editDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="doUpdateRow">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog title="评论记录" :visible.sync="dialogResolvedVisible">
      <el-table :data="resolvedTableData">
        <el-table-column property="UserId" label="用户ID" width="200">
        </el-table-column>
        <el-table-column property="CardNo" label="会员卡号">
        </el-table-column>
        <el-table-column property="updateTime" label="时间">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
      </el-table>
      <div class="mg-pagination-box">
          <pagination
            v-show="resolvedTable.total > 0"
            :total="resolvedTable.total"
            :page.sync="resolvedTable.pageIndex"
            :limit.sync="resolvedTable.pageSize"
            @pagination="paginationRecordFunc"
          />
        </div>
    </el-dialog>
  </div>
</template>
    
    <script>
import Pagination from "@/components/Pagination";
import {
  getUsualProblemList,
  updateUsualProblem,
  updateUsualProblemStatus,
  getUsualProblemScoreRecordList
} from "@/api/xinghe-api";
import { mapGetters } from "vuex";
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
        Question: "",
        Answer: "",
        Id: 0,
        title: "新增问答",
        Keywords: []
      },
      editDialogVisible: false,
      resolvedSearchData:{
         
      },
      resolvedTable:{
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      resolvedTableData:{
         
      },
      dialogResolvedVisible:false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    showResolved(id,type){
      debugger
        this.resolvedSearchData.Id=id
        this.resolvedSearchData.CommentType=type
        this.getUsualProblemScoreRecordList();
    },
    paginationRecordFunc(e)
    {
      debugger
      this.resolvedTable.pageIndex = e.page;
      this.resolvedTable.pageSize = e.limit;
      this.resolvedSearchData.pageIndex = this.table.pageIndex;
      this.resolvedSearchData.pageSize = this.table.pageSize;
    },
    getUsualProblemScoreRecordList(c){
      debugger
      getUsualProblemScoreRecordList({...this.resolvedSearchData }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.resolvedTableData = response.d.data.data;
            this.resolvedTable.total = response.d.data.totalCount;
            if (c) {
              this.resolvedTable.pageIndex = 1;
              this.resolvedTable.pageSize = 10;
            }
            this.dialogResolvedVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    doUpdateRow() {
      this.$refs["dialogFormData"].validate(valid => {
        if (valid) {
          updateUsualProblem({ ...this.dialogFormData })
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
        title: "编辑问答"
      });
      this.editDialogVisible = true;
    },
    updateRowStatus(row, status) {
      var message = "";
      if (status == 1) {
        message = "此操作将会在前端展示该问题，是否确认？";
      } else if (status == 2) {
        message = "此操作将会在前端隐藏该问题，是否确认？";
      } else {
        this.$message.error("参数异常");
        return;
      }
      this.$confirm(message, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateUsualProblemStatus({ id: row.Id, status }).then(res => {
            if (res.d.bizCode) {
              this.getList();
              this.$message({
                type: "success",
                message: "操作成功!"
              });
            } else {
              this.$message({
                type: "error",
                message: res.d.msg
              });
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除"
          });
        });
    },
    addRow() {
      this.dialogFormData = _.cloneDeep({
        Question: "",
        Answer: "",
        Id: 0,
        title: "新增问答",
        Keywords: []
      });
      this.editDialogVisible = true;
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      this.table.listLoading = true;
      getUsualProblemList(this.searchData).then(response => {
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
    }
  }
};
</script>
<style scoped>
pre {
  font-family: Helvetica Neue, Helvetica, PingFang SC, Hiragino Sans GB, Microsoft YaHei, Arial,
    sans-serif;
  white-space: pre-wrap; /* 保留空白符序列，并正常进行换行 */
  white-space: -moz-pre-wrap; /* 兼容火狐浏览器 */
  white-space: -webkit-pre-wrap; /* 兼容谷歌浏览器 */
  white-space: -o-pre-wrap; /* 兼容opera浏览器 */
  word-wrap: break-word; /* 允许字母、url地址换行 */
}
</style>
    
  
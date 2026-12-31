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
                <el-form-item label="榜单名称">
                  <el-input v-model="searchData.Name" clearable placeholder="榜单名称"></el-input>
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
            <el-table-column prop="Name" label="榜单名称"> </el-table-column>
            <el-table-column prop="Type" label="榜单类型" width="80">
              <template slot-scope="{ row }">
                <pre class="content-font">{{ typeEnum[row.Type] }}</pre>
              </template>
            </el-table-column>
            <el-table-column prop="DataType" label="数据类型" width="240">
              <template slot-scope="{ row }">
                <pre class="content-font">{{ getType(row) }}</pre>
              </template>
            </el-table-column>
            <el-table-column prop="TimeType" label="时间" width="240">
              <template slot-scope="{ row }">
                <pre class="content-font">{{
                  row.TimeType ? timeTypeEnum[row.TimeType] : "-"
                }}</pre>
              </template>
            </el-table-column>
            <el-table-column prop="Status" label="状态" width="80">
              <template slot-scope="{ row }">
                <pre class="content-font">{{ statusEnum[row.Status] }}</pre>
              </template>
            </el-table-column>
            <el-table-column prop="Rank" label="权重" width="80"> </el-table-column>
            <el-table-column label="操作" width="350" fixed="right">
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
                <el-button type="text" size="small" @click="updateRowStatus(row, -1)"
                  >删除
                </el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="showRowDetails(row)"
                  v-if="row.DataType == 0"
                  >榜单内容
                </el-button>
                <el-button type="text" size="small" @click="copyUrl(row,$event)"
                  >复制地址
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
      <el-form :model="dialogFormData" label-width="120px" ref="dialogFormData">
        <el-form-item
          label="榜单名称"
          :rules="[{ required: true, message: '请填写榜单名称', trigger: 'blur' }]"
          prop="Name"
        >
          <el-input v-model="dialogFormData.Name" clearable size="20"></el-input>
        </el-form-item>
        <el-form-item label="榜单类型" prop="Type" v-if="dialogFormData.Id > 0">
          {{ typeEnum[dialogFormData.Type] }}
        </el-form-item>
        <el-form-item
          label="榜单类型"
          :rules="[{ required: true, message: '请填写榜单类型', trigger: 'blur' }]"
          prop="Type"
          v-else
        >
          <el-select v-model="dialogFormData.Type" placeholder="请选择" @change="typeChange">
            <el-option
              v-for="(value, key) in typeEnum"
              :key="key"
              :label="value"
              :value="parseInt(key)"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="数据类型" prop="DataType" v-if="dialogFormData.Id > 0">
          {{ dataTypeEnum[dialogFormData.DataType] }}
        </el-form-item>
        <el-form-item
          label="数据类型"
          :rules="[{ required: true, message: '请选择数据类型', trigger: 'blur' }]"
          prop="DataType"
          v-else
        >
          <el-select v-model="dialogFormData.DataType" placeholder="请选择">
            <el-option
              v-for="(value, key) in dataTypeEnum"
              :key="key"
              :label="value"
              :value="parseInt(key)"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          label="时间"
          prop="TimeType"
          v-if="dialogFormData.Id > 0 && dialogFormData.DataType"
        >
          {{ timeTypeEnum[dialogFormData.TimeType] }}
        </el-form-item>
        <el-form-item
          label="时间"
          :rules="[{ required: true, message: '请选择时间', trigger: 'blur' }]"
          prop="TimeType"
          v-if="dialogFormData.Id <= 0 && dialogFormData.DataType"
        >
          <el-select v-model="dialogFormData.TimeType" placeholder="请选择">
            <el-option
              v-for="(value, key) in timeTypeEnum"
              :key="key"
              :label="value"
              :value="parseInt(key)"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="权重" prop="Rank">
          <el-input-number
            v-model="dialogFormData.Rank"
            :min="0"
            placeholder="权重越大，越靠前"
            clearable
          ></el-input-number>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="editDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="doUpdateRow">确 定</el-button>
      </div>
    </el-dialog>
    <list-details
      :row="showRow"
      :visible="showListDetails"
      @Close="showListDetails = false"
    ></list-details>
  </div>
</template>
      
<script>
import handleClipboard from "@/utils/clipboard";
import Pagination from "@/components/Pagination";
import listDetails from "@/views/custom/xinghe/billboard/components/list-details";
import { updateBillboard, getBillboardList, updateBillboardStatus } from "@/api/xinghe-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, listDetails },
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
      dialogFormData: {},
      typeEnum: {
        1: "商品榜单",
        2: "商户榜单",
        3: "礼品榜单"
      },
      dataTypeEnum: {
        0: "手动"
      },
      shopAutomaticTypeEnum: {
        1: "店铺销售额排名"
      },
      shoppingAutomaticTypeEnum: {
        1: "单品销量排名",
        2: "单品销售额排名"
      },
      giftAutomaticTypeEnum: {
        1: "单品兑换数量排名"
      },
      timeTypeEnum: {
        1: "三个月内",
        2: "一个月内",
        3: "一周内"
      },
      statusEnum: {
        1: "展示",
        2: "隐藏"
      },
      editDialogVisible: false,
      showRow: null,
      showListDetails: false
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    copyUrl(row,event){
      handleClipboard(
        `${process.env.VUE_APP_MHost}a/custom/${this.mallId}/XHJT/ranking?id=${row.Id}`,
        event
      );
    },
    getType(row) {
      var dataTypeEnum = { 0: "手动" };
      if (row.Type == 1) {
        dataTypeEnum = {
          ...dataTypeEnum,
          ...this.shoppingAutomaticTypeEnum
        };
      } else if (row.Type == 2) {
        dataTypeEnum = {
          ...dataTypeEnum,
          ...this.shopAutomaticTypeEnum
        };
      } else if (row.Type == 3) {
        dataTypeEnum = {
          ...dataTypeEnum,
          ...this.giftAutomaticTypeEnum
        };
      }
      return dataTypeEnum[row.DataType];
    },
    typeChange(row) {
      if (row == 1) {
        this.dataTypeEnum = {
          0: "手动",
          ...this.shoppingAutomaticTypeEnum
        };
      } else if (row == 2) {
        this.dataTypeEnum = {
          0: "手动",
          ...this.shopAutomaticTypeEnum
        };
      } else if (row == 3) {
        this.dataTypeEnum = {
          0: "手动",
          ...this.giftAutomaticTypeEnum
        };
      }
      if (this.dialogFormData.DataType) {
        this.dialogFormData.DataType = "";
      }
    },
    showRowDetails(row) {
      this.showRow = row;
      this.showListDetails = true;
    },
    showResolved(id, type) {
      debugger;
      this.resolvedSearchData.Id = id;
      this.resolvedSearchData.CommentType = type;
      this.getUsualProblemScoreRecordList();
    },
    paginationRecordFunc(e) {
      debugger;
      this.resolvedTable.pageIndex = e.page;
      this.resolvedTable.pageSize = e.limit;
      this.resolvedSearchData.pageIndex = this.table.pageIndex;
      this.resolvedSearchData.pageSize = this.table.pageSize;
    },
    getUsualProblemScoreRecordList(c) {
      debugger;
      getUsualProblemScoreRecordList({ ...this.resolvedSearchData }).then(response => {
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
          updateBillboard({ ...this.dialogFormData })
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
      this.typeChange(row.DataType);
      this.dialogFormData = _.cloneDeep({
        ...row,
        title: "编辑榜单"
      });
      this.editDialogVisible = true;
    },
    updateRowStatus(row, status) {
      var message = "";
      if (status == 1) {
        message = "此操作将会在前端展示该榜单，是否确认？";
      } else if (status == 2) {
        message = "此操作将会在前端隐藏该榜单，是否确认？";
      } else if (status == -1) {
        message = "此操作将会永久删除榜单，是否确认？";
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
          updateBillboardStatus({ id: row.Id, status }).then(res => {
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
            message: "已取消操作"
          });
        });
    },
    addRow() {
      this.dialogFormData = _.cloneDeep({
        Name: "",
        Type: "",
        Id: 0,
        title: "新增榜单"
      });
      (this.dataTypeEnum = {
        0: "手动"
      }),
        (this.editDialogVisible = true);
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      this.table.listLoading = true;
      getBillboardList(this.searchData).then(response => {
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
      
    
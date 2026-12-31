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
                <el-form-item label="标签名称">
                  <el-input placeholder="请输入" v-model="searchData.Name" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.Status" clearable>
                    <el-option :label="'启用'" :value="1"></el-option>
                    <el-option :label="'禁用'" :value="0"></el-option>
                  </el-select>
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
          <el-button plain size="small" @click="addLabel" type="primary">添加</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="id" label="标签D"></el-table-column>
            <el-table-column prop="Name" label="标签名称"></el-table-column>
            <el-table-column prop="Rank" label="权重">
              <template slot-scope="{ row }">
                <el-link type="primary" @click="modifyRank(row.id)">
                  {{ row.Rank || "0" }}<i class="el-icon-edit"></i
                ></el-link>
              </template>
            </el-table-column>
            <el-table-column prop="Status" label="状态">
              <template slot-scope="{ row }">
                <el-button type="success" v-if="row.Status == 1" @click="updateStatus(row.id, 0)"
                  >启用</el-button
                >
                <el-button type="danger" v-if="row.Status == 0" @click="updateStatus(row.id, 1)"
                  >禁用</el-button
                >
              </template>
            </el-table-column>
            <el-table-column prop="creator" label="创建人"></el-table-column>
            <el-table-column prop="createTime" label="创建时间"></el-table-column>
            <el-table-column label="操作" width="250" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="edit(row.id)">编辑</el-button>
                <el-button type="text" size="small" @click="delLabel(row.id)">删除</el-button>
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
      :title="dialogTitle"
      :visible.sync="isShowEditDialog"
      width="60%"
      v-if="isShowEditDialog"
    >
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item
          label="标签ID："
          prop="Id"
          class="wd-700"
          v-if="dialogFormData.Id && dialogFormData.Id > 0"
        >
          {{ dialogFormData.Id }}
        </el-form-item>
        <el-form-item
          label="标签名称："
          prop="Name"
          class="wd-700"
          :rules="[{ required: true, message: '请填写标签名称', trigger: 'blur' }]"
          v-if="!dialogFormData.IsModifyRank"
        >
          <el-input v-model="dialogFormData.Name"></el-input>
        </el-form-item>
        <el-form-item label="标签名称：" prop="Name" class="wd-700" v-else>
          {{ dialogFormData.Name }}
        </el-form-item>
        <el-form-item label="权重：" prop="Rank" class="wd-700">
          <el-input-number v-model="dialogFormData.Rank" :min="0" :max="99999"></el-input-number>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="saveLabel">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
  GetLabelPageList,
  UpdateLabel,
  GetLabel,
  UpdateRank,
  updateLabelStatus
} from "@/api/hj-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        Name: "",
        Status: "",
        pageIndex: 1,
        pageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      isShowEditDialog: false,
      isShowEditRankDialog: false,
      dialogFormData: {
        Name: "",
        Id: "",
        Rank: "",
        IsModifyRank: false
      },
      dialogTitle: ""
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    reset() {
      this.searchData.pageIndex = 1;
      this.searchData.pageSize = 10;
    },
    async getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      GetLabelPageList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      debugger
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    updateStatus(id, status) {
      if (status != 0 && status != 1) {
        this.$message({
          type: "success",
          message: "参数异常!"
        });
      }
      this.$confirm(`是否确认${status == 0 ? "禁用":"启用"}该标签?`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateLabelStatus({ id: id, status: status }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: `${status == 0 ? "启用" : "禁用"}成功!`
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
    delLabel(id) {
      this.$confirm("此操作将会删除该标签, 是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateLabelStatus({ id: id, status: -1 }).then(response => {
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
    addLabel() {
      this.dialogFormData = {
        Name: "",
        Id: "",
        Rank: "",
        IsModifyRank: false
      };
      this.isShowEditDialog = true;
      this.dialogTitle = "新增标签";
    },
    saveLabel() {
      this.$refs.dialogFormData.validate(async valid => {
        if (valid) {
          if (this.dialogFormData.IsModifyRank) {
            UpdateRank(this.dialogFormData).then(res => {
              if (res.m == 1) {
                if (res.d.bizCode == 1) {
                  this.$message.success("保存成功");
                  this.getList();
                  this.isShowEditDialog = false;
                } else {
                  this.$message.error(res.d.msg);
                }
              } else {
                this.$message.error(res.m);
              }
            });
          } else {
            UpdateLabel(this.dialogFormData).then(res => {
              if (res.m == 1) {
                if (res.d.bizCode == 1) {
                  this.$message.success("保存成功");
                  this.getList();
                  this.isShowEditDialog = false;
                } else {
                  this.$message.error(res.d.msg);
                }
              } else {
                this.$message.error(res.m);
              }
            });
          }
        }
      });
    },
    modifyRank(id) {
      GetLabel({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = {
            Name: res.d.data.Name,
            Id: res.d.data.id,
            Rank: res.d.data.Rank,
            IsModifyRank: true
          };
          this.isShowEditDialog = true;
          this.dialogTitle = "修改权重";
        } else {
          this.$message({
            type: "fail",
            message: res.e || res.d.msg
          });
        }
      });
    },
    edit(id) {
      GetLabel({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = {
            Name: res.d.data.Name,
            Id: res.d.data.id,
            Rank: res.d.data.Rank,
            IsModifyRank: false
          };
          this.isShowEditDialog = true;
          this.dialogTitle = "编辑标签";
        } else {
          this.$message({
            type: "fail",
            message: res.e || res.d.msg
          });
        }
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
</style>

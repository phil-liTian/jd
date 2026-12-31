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
                  <el-form-item label="频道名称">
                    <el-input placeholder="频道名称、频道id" v-model="searchData.Name" clearable> </el-input>
                  </el-form-item>
                </el-col>
                <el-col :span="8">
                <el-form-item label="所属大标签">
                  <el-input placeholder="标签名、标签id" v-model="searchData.LabelName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
                <el-col :span="8">
                  <el-form-item label="状态">
                  <el-select v-model="searchData.Status" clearable>
                    <el-option
                      v-for="item in statusData"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    ></el-option>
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
          <el-button plain size="small" @click="addLabel" type="primary">新增</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="ID" label="频道id"></el-table-column>
            <el-table-column prop="Name" label="频道名称"></el-table-column>
            <el-table-column prop="Rank" label="权重">
              <template slot-scope="{ row }">
                <el-link icon="el-icon-edit" type="primary" @click="modifyRank(row.ID)">
                  {{ row.Rank }}
                </el-link>
              </template>
            </el-table-column>
            <el-table-column prop="LabelName" label="所属大标签"></el-table-column>
            <el-table-column prop="LabelId" label="大标签id"></el-table-column>
            <el-table-column prop="Status" label="状态">
              <template slot-scope="{ row }">
                <el-link :type="statusTypeData[row.Status]">
                  {{ getStatusName(row.Status) }}
                </el-link>
              </template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="创建时间">
              <template slot-scope="{ row }">
                {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column prop="UpdateTime" label="更新时间/操作人" width="250">
              <template slot-scope="{ row }">
                {{ $moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss") }}/{{ row.Updator }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="120" fixed="right">
              <template slot-scope="{ row }">
                 <el-button type="text" size="small" @click="edit(row.ID)">编辑</el-button>
                 <el-button type="text" size="small" @click="bindLabel(row.ID)" v-if="!row.LabelId||row.LabelId<=0">管理</el-button>
                 <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.ID, 0)"
                  v-if="row.Status == 1"
                  >停用</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.ID, 1)"
                  v-if="(row.Status == 0)"
                  >恢复</el-button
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
    </div>
    <el-dialog
      :title="dialogTitle"
      :visible.sync="isShowEditDialog"
      width="600px"
      v-if="isShowEditDialog"
    >
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item v-if="dialogFormData.IsModifyRank||dialogFormData.IsBindLabel" label="频道名称：" prop="Name">
          {{ dialogFormData.Name }}
        </el-form-item>
        <el-form-item
          v-else
          label="频道名称："
          prop="Name"
          :rules="[{ required: true, message: '请填写频道名称', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.Name" style="width: 220px"></el-input>
        </el-form-item>
        <el-form-item
          v-if="!dialogFormData.ID || dialogFormData.ID <= 0||dialogFormData.IsBindLabel"
          label="所属大标签："
          prop="LabelId"
          :rules="[{ required: true, message: '请选择所属大标签', trigger: 'blur' }]"
        >
          <el-select v-model="dialogFormData.LabelId" style="width: 220px">
            <el-option
              v-for="item in labelData"
              :key="item.Id"
              :label="`${item.Name}【${item.Id}】`"
              :value="item.Id"
            ></el-option>
          </el-select>
        </el-form-item>
        <div v-else>
          <el-form-item label="大标签id：" prop="LabelId">
            {{ dialogFormData.LabelId }}
          </el-form-item>
          <el-form-item label="大标签名称：" prop="LabelName">
            {{ dialogFormData.LabelName }}
          </el-form-item>
        </div>
        <el-form-item
          label="权重："
          prop="Rank"
          :rules="[{ required: true, message: '请填写权重', trigger: 'blur' }]"
          v-if="!dialogFormData.IsBindLabel"
        >
          <el-input v-model="dialogFormData.Rank" type="number" style="width: 220px"></el-input>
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
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import {
  getCommunityChannelList,
  addCommunityChannel,
  getSelectLabel,
  getCommunityChannel,
  updateChannelRank,
  updateCommunityChannel,
  updateChannelStatus,
  bindChannelLabel
} from "@/api/community-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customUpload },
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
        labelId: "",
        Rank: 0,
        Id: ""
      },
      dialogTitle: "",
      labelData: [],
      statusData: [
        { key: 0, value: "冻结" },
        { key: 1, value: "正常" }
      ],
      statusTypeData: {
        0: "danger",
        1: "success"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
    this.getSelectLabel();
  },
  methods: {
    bindLabel(id){
      getCommunityChannel({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = { ...res.d.data, ...{ IsBindLabel: true } };
          this.isShowEditDialog = true;
          this.dialogTitle = "绑定大标签";
        } else {
          this.$message({
            type: "fail",
            message: res.e || res.d.msg
          });
        }
      });
    },
    getStatusName(key) {
      var statusItem = this.statusData.find(x => x.key == key);
      if (statusItem != null) {
        return statusItem.value;
      }
      return "未知";
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    reset() {
      this.searchData.pageIndex = 1;
      this.searchData.pageSize = 10;
    },
    async getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getCommunityChannelList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      debugger;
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
      this.$confirm(`是否确认${status == 0 ? "停用" : "恢复"}该频道?`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateChannelStatus({ id: id, status: status }).then(response => {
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
      (this.dialogFormData = {
        Name: "",
        labelId: "",
        Rank: 0,
        Id: ""
      }),
        (this.isShowEditDialog = true);
      this.dialogTitle = "新增频道";
    },
    saveLabel() {
      this.$refs.dialogFormData.validate(async valid => {
        if (valid) {
          if (this.dialogFormData.IsModifyRank) {
            updateChannelRank({ ...this.dialogFormData }).then(res => {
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
          } else if(this.dialogFormData.IsBindLabel){
            bindChannelLabel({ ...this.dialogFormData }).then(res => {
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
            })
          }else if(this.dialogFormData.ID&&this.dialogFormData.ID>0){
            updateCommunityChannel({ ...this.dialogFormData }).then(res => {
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
          }else{
            addCommunityChannel({ ...this.dialogFormData }).then(res => {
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
      getCommunityChannel({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = { ...res.d.data, ...{ IsModifyRank: true } };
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
      getCommunityChannel({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = _.cloneDeep(res.d.data);
          this.isShowEditDialog = true;
          this.dialogTitle = "编辑标签";
        } else {
          this.$message({
            type: "fail",
            message: res.e || res.d.msg
          });
        }
      });
    },
    getSelectLabel() {
      getSelectLabel({ Type: 1 }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
          this.labelData = _.cloneDeep(res.d.data);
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
  
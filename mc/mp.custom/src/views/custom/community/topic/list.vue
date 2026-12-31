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
                <el-form-item label="话题名称">
                  <el-input placeholder="话题名称、话题id" v-model="searchData.Name" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="所属小标签">
                  <el-input placeholder="标签名、标签id" v-model="searchData.LabelName" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="关联状态">
                  <el-select v-model="searchData.RelationStatus" clearable>
                    <el-option :label="'未关联'" :value="0"></el-option>
                    <el-option :label="'已关联'" :value="1"></el-option>
                  </el-select>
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
          <el-button plain size="small" @click="recommendTopic" type="primary"
            >设置推荐话题</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="ID" label="话题id"></el-table-column>
            <el-table-column prop="Name" label="话题名称"></el-table-column>
            <el-table-column prop="LabelName" label="所属小标签"></el-table-column>
            <el-table-column prop="LabelId" label="小标签id"></el-table-column>
            <el-table-column prop="RelationStatus" label="关联状态">
              <template slot-scope="{ row }">
                <el-link :type="getRelationStatusType(row.LabelId)">
                  {{ row.LabelId > 0 ? "已关联" : "未关联" }}
                </el-link>
              </template>
            </el-table-column>
            <el-table-column prop="Status" label="状态">
              <template slot-scope="{ row }">
                <el-link :type="statusTypeData[row.Status]" v-if="(row.Status!=2)">
                  {{ getStatusName(row.Status) }}
                </el-link>
                <el-link :type="statusTypeData[row.Status]" v-else>
                  {{ getStatusName(row.Status) }}<i class="el-icon-star-on"></i>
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
            <el-table-column label="操作" width="100" fixed="right">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="small"
                  @click="bindLabel(row.ID)"
                  v-if="row.LabelId <= 0&&(row.Status == 1||row.Status == 2)"
                  >管理</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.ID,0)"
                  v-if="(row.Status == 1||row.Status == 2)"
                  >停用</el-button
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
        <el-form-item v-if="dialogFormData.ID&&dialogFormData.ID>0"   label="话题名称："
          prop="Name">
            {{dialogFormData.Name}}
        </el-form-item>
        <el-form-item 
           v-else
          label="话题名称："
          prop="Name"
          :rules="[{ required: true, message: '请填写话题名称', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.Name" style="width: 220px"></el-input>
        </el-form-item>
        <el-form-item
          label="所属小标签："
          prop="LabelId"
          :rules="[{ required: true, message: '请选择所属小标签', trigger: 'blur' }]"
        >
          <el-select v-model="dialogFormData.LabelId" style="width: 220px" filterable clearable>
            <el-option
              v-for="item in labelData"
              :key="item.Id"
              :label="`${item.Name}【${item.Id}】`"
              :value="item.Id"
            ></el-option>
          </el-select>
        </el-form-item>
        <!-- <el-form-item
          label="权重："
          prop="Rank"
          :rules="[{ required: true, message: '请填写权重', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.Rank" type="number" style="width: 220px"></el-input>
        </el-form-item> -->
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="saveLabel">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog
      title="推荐话题"
      :visible.sync="isShowRecommendDialog"
      width="600px"
      v-if="isShowRecommendDialog"
    >
      <el-form :model="recommendFormData" label-width="180px" ref="dialogRecommendFormData">
        <el-form-item
          label="话题名称："
          prop="TopicId"
          :rules="[{ required: true, message: '请填写话题名称', trigger: 'blur' }]"
        >
          <el-select
            v-model="recommendFormData.TopicId"
            filterable
            clearable
            remote
            reserve-keyword
            placeholder="请输入关键词"
            :remote-method="searchTopic"
            :loading="recommendFormData.loading"
          >
            <el-option
              v-for="item in topicData"
              :key="item.ID"
              :label="`${item.Name}【${item.ID}】`"
              :value="item.ID"
            >
            </el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowRecommendDialog = false">取 消</el-button>
        <el-button type="primary" @click="doRecommendTopic">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
  
  <script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import {
  getTopicList,
  addTopic,
  getSelectLabel,
  getTopic,
  bindLabel,
  updateTopicStatus
} from "@/api/community-api";
import { mapGetters } from "vuex";
import { re } from "mathjs/lib/entry/pureFunctionsAny.generated";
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
        LabelId: "",
        Rank: 0,
        Id: ""
      },
      dialogTitle: "",
      labelData: [],
      statusData: [
        { key: 0, value: "冻结" },
        { key: 1, value: "正常" },
        { key: 2, value: "推荐" }
      ],
      statusTypeData: {
        0: "danger",
        1: "success",
        2: "success"
      },
      topicData: [],
      recommendFormData: {
        loading:false,
        TopicId: ""
      },
      isShowRecommendDialog: false,
      loading:false,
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
    doRecommendTopic() {
      this.$refs.dialogRecommendFormData.validate(async valid => {
        if (valid) {
          updateTopicStatus({ id: this.recommendFormData.TopicId, status: 2 }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                  this.$message.success("操作成功");
                  this.getList();
                  this.isShowRecommendDialog = false;
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    },
    recommendTopic() {
      this.recommendFormData=_.cloneDeep({
        loading:false,
        TopicId: ""
      }),
      this.topicData=[]
      this.isShowRecommendDialog = true;
    },
    searchTopic(name) {
      if (name) {
        var searchData = {
          Name: name,
          Status:1,
          pageIndex: 1,
          pageSize: 10
        };
        this.recommendFormData.loading=true
        getTopicList(searchData).then(response => {
          if (response.m == 1) {
            this.topicData = response.d.data.data;
          }
          this.recommendFormData.loading=false
        });
      } else {
        this.topicData = [];
      }
    },
    bindLabel(id) {
      this.getSelectLabel();
      getTopic({ id }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.dialogFormData = _.cloneDeep(res.d.data);
            this.dialogFormData.LabelId = this.dialogFormData.LabelId || "";
            this.isShowEditDialog = true;
            this.dialogTitle = "管理话题";
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    getRelationStatus(lableId) {
      if (lableId) {
        return "已关联";
      } else {
        return "未关联";
      }
    },
    getRelationStatusType(lableId) {
      if (lableId) {
        return "success";
      } else {
        return "danger";
      }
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
      getTopicList(this.searchData).then(response => {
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
      if (status !=0) {
        this.$message({
          type: "fail",
          message: "参数异常!"
        });
        return
      }
      this.$confirm(`是否确认停用该话题?`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateTopicStatus({ id: id, status: status }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: `停用成功!`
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
      this.getSelectLabel();
      this.dialogFormData = {
        Name: "",
        LabelId: "",
        Rank: 0,
        ID: ""
      };
      this.isShowEditDialog = true;
      this.dialogTitle = "新增话题";
    },
    saveLabel() {
      this.$refs.dialogFormData.validate(async valid => {
        if (valid) {
          if (this.dialogFormData && this.dialogFormData.ID > 0) {
            bindLabel({ ...this.dialogFormData }).then(res => {
              if (res.m == 1) {
                if (res.d.bizCode == 1) {
                  this.$message.success("操作成功");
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
            addTopic({ ...this.dialogFormData }).then(res => {
              if (res.m == 1) {
                if (res.d.bizCode == 1) {
                  this.$message.success("操作成功");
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
      getLabel({ id: id }).then(res => {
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
      getSelectLabel({ Type: 2 }).then(res => {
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
  
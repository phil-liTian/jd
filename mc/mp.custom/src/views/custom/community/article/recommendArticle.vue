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
                <el-form-item label="帖id/标题">
                  <el-input placeholder="帖id或者标题" v-model="searchData.ArticleTitle" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="推荐位">
                  <el-select v-model="searchData.RecommendedType" clearable>
                    <el-option v-for="item in recommendedTypeData" :key="item.key" :label="item.value"
                      :value="item.key"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="所属频道">
                  <el-select v-model="searchData.ChannelId" clearable filterable>
                    <el-option v-for="item in channelData" :key="item.Id" :label="`${item.Name}【${item.Id}】`"
                      :value="item.Id"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <!-- <el-button plain size="small" @click="addLabel" type="primary">新增</el-button> -->
          <el-button plain size="small" @click="batchDel" type="primary">批量删除</el-button>
          <el-button plain size="small" @click="changeThermalValueSort" type="primary">自动推荐热力值取值</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable"       stripe
            @selection-change="handleSelectionChange">
            <el-table-column type="selection"  width="50">
            </el-table-column>
            <el-table-column prop="ArticleId" label="帖id" width="50"></el-table-column>
            <el-table-column prop="ArticleTitle" label="帖标题"></el-table-column>
            <el-table-column prop="UserId" label="发帖人id"></el-table-column>
            <el-table-column prop="NickName" label="发帖人昵称"></el-table-column>
            <el-table-column prop="RecommendedType" label="推荐位">
              <template slot-scope="{ row }">
                {{ getRecommendedTypeName(row.RecommendedType) }}
              </template>
            </el-table-column>
            <el-table-column prop="RecommendedType" label="所属频道">
              <template slot-scope="{ row }">
                {{ row.RecommendedType == 1 ? "推荐" : `${row.ChannelName}【${row.ChannelId}】` }}
              </template>
            </el-table-column>
            <el-table-column prop="Rank" label="权重" width="100">
              <template slot-scope="{ row }">
                <el-link icon="el-icon-edit" type="primary" @click="modifyRank(row)">
                  {{ row.Rank }}
                </el-link>
              </template>
            </el-table-column>
            <el-table-column prop="UpdateTime" label="操作时间/操作人" width="250">
              <template slot-scope="{ row }">
                {{ $moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss") }}/{{ row.Updator }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="120" fixed="right" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="updateStatus(row.ID, -1)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
            :limit.sync="table.pageSize" @pagination="paginationFunc" />
        </div>
      </div>
    </div>
    <el-dialog :title="dialogTitle" :visible.sync="isShowEditDialog" width="600px" v-if="isShowEditDialog">
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item label="帖：" v-if="!dialogFormData.IsModifyRank" prop="ArticleId" :rules="[{ required: true, message: '请选择贴', trigger: 'blur' }]">
          <el-select v-model="dialogFormData.ArticleId" filterable remote reserve-keyword placeholder="请输入贴标题"
            :remote-method="articleRemoteMethod">
            <el-option v-for="item in articleData" :key="item.Id" :label="`${item.Title}【${item.ArticleNo}】`"
              :value="item.Id">
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="推荐位：" v-if="!dialogFormData.IsModifyRank" prop="">
          <el-select v-model="dialogFormData.RecommendedType">
            <el-option v-for="item in recommendedTypeData" :key="item.key" :label="item.value"
              :value="item.key"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="所属频道" v-if="dialogFormData.RecommendedType == 2&&!dialogFormData.IsModifyRank" prop="">
          <el-select v-model="dialogFormData.ChannelId" clearable filterable>
            <el-option v-for="item in channelData" :key="item.Id" :label="`${item.Name}【${item.Id}】`"
              :value="item.Id"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="权重：" prop="Rank" :rules="[{ required: true, message: '请填写权重', trigger: 'blur' }]">
          <el-input v-model="dialogFormData.Rank" type="number" style="width: 220px"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="saveLabel">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog title="自动推荐帖热力值取值范围" :visible.sync="isShowThermalValueSortDialog" width="600px" v-if="isShowThermalValueSortDialog">
      <el-form :model="dialogThermalValueSortFormData" label-width="20px" ref="dialogThermalValueSortFormData">
          <el-form-item label="" prop="ThermalValueRange">
          <el-radio-group v-model="dialogThermalValueSortFormData.ThermalValueRange">
            <el-radio :label="3">3天</el-radio>
            <el-radio :label="2">2天</el-radio>
            <el-radio :label="1">1天</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowThermalValueSortDialog = false">取 消</el-button>
        <el-button type="primary" @click="doChangeThermalValueSort">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
    
<script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import {
  getRecommendArticlePage,
  getArticlePage,
  addRecommendArticle,
  getSelectChannel,
  getCommunityChannel,
  updateCommunityChannel,
  updateRecommendArticleStatus,
  updateRecommendArticleRank,
  updateThermalValueRange,
  getConfig
} from "@/api/community-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customUpload },
  data() {
    return {
      searchData: {
        ArticleTitle: "",
        RecommendedType: "",
        ChannelId: "",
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
        ArticleId: "",
        RecommendedType: 1,
        Rank: 0,
        Id: "",
        ChannelId: ""
      },
      dialogTitle: "",
      channelData: [],
      recommendedTypeData: [
        { key: 1, value: "推荐" },
        { key: 2, value: "频道" }
      ],
      statusTypeData: {
        0: "danger",
        1: "success"
      },
      articleData: [],
      delIds:[],
      isShowThermalValueSortDialog:false,
      dialogThermalValueSortFormData:{}
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
    this.getSelectChannel();
  },
  methods: {
    //热力值排序
    changeThermalValueSort(){
       
         getConfig({ MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.dialogThermalValueSortFormData ={
                ThermalValueRange:res.d.data.ThermalValueRange||3
              };
            }
            this.loading = false;
            this.isShowThermalValueSortDialog=true
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    doChangeThermalValueSort(){
      updateThermalValueRange({ ...this.dialogThermalValueSortFormData }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message({
                  type: "success",
                  message: "设置成功!"
                });
            this.isShowThermalValueSortDialog=false
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    batchDel() {
      //批量删除
      if (!this.delIds || this.delIds.length <= 0) {
        this.$message.error("请选择需要删除的推荐帖");
      } else {
        this.$confirm("此操作将会删除所有选择的推荐帖, 且无法恢复，是否确认删除?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            updateRecommendArticleStatus({ ids: this.delIds, status: -1, id: 0 }).then(response => {
              if (response.m == 1 && response.d.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: "删除成功!"
                });
                this.getList();
              } else {
                this.$message({
                  type: "fail",
                  message: response.e || response.d.msg
                });
              }
            });
          })
          .catch(() => {});
      }
    },
    handleSelectionChange(val) {
      if (val) {
        this.delIds = val.map(item => item.ID);
      } else {
        this.delIds = [];
      }
    },
    articleRemoteMethod(title) {
      if (title) {
        getArticlePage({ pageIndex: 1, pageSize: 10, Title: title }).then(res => {
          if (res.d && res.d.data && res.d.data.data) {
            this.articleData = res.d.data.data.map(item => { return { Id: item.ID, Title: item.Title, ArticleNo: item.ArticleNo } }) || []
          } else {
            this.articleData = []
          }
        })
      } else {
        this.articleData = []
      }
    },
    getRecommendedTypeName(key) {
      var item = this.recommendedTypeData.find(x => x.key == key);
      if (item != null) {
        return item.value;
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
      getRecommendArticlePage(this.searchData).then(response => {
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
      if (status != -1) {
        this.$message({
          type: "success",
          message: "参数异常!"
        });
      }
      this.$confirm(`是否确认${status == -1 ? "删除":""}该推荐帖?`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateRecommendArticleStatus({ id: id, status: status }).then(response => {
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
        .catch(() => { });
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
        .catch(() => { });
    },
    addLabel() {
      this.dialogFormData = {
        ArticleId: "",
        RecommendedType: 1,
        Rank: 0,
        Id: "",
        ChannelId: ""
      }
      this.isShowEditDialog = true
      this.dialogTitle = "新增推荐帖";
    },
    saveLabel() {
      this.$refs.dialogFormData.validate(async valid => {
        if (valid) {
          if (this.dialogFormData.IsModifyRank) {
            updateRecommendArticleRank({ id:this.dialogFormData.ID,rank:this.dialogFormData.Rank }).then(res => {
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
          } else if (this.dialogFormData.ID && this.dialogFormData.ID > 0) {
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
          } else {
            addRecommendArticle({ ...this.dialogFormData }).then(res => {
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
    modifyRank(row) {
      this.dialogFormData = { ...row, ...{ IsModifyRank: true } };
          this.isShowEditDialog = true;
          this.dialogTitle = "修改权重";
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
    getSelectChannel() {
      getSelectChannel({}).then(res => {
        if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
          this.channelData = _.cloneDeep(res.d.data);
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
    
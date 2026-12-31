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
                <el-form-item label="帖编号、id、标题">
                  <el-input
                    v-model="searchData.ArticleNo"
                    clearable
                    placeholder="帖编号、id或标题"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="所属塘">
                  <el-input
                    v-model="searchData.CircleName"
                    clearable
                    placeholder="所属塘的名称、id或编号"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="所属频道">
                  <el-input
                    v-model="searchData.ChannelName"
                    clearable
                    placeholder="所属频道的名称、id或编号"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="创建时间">
                  <custom-date-time
                    ref="showTimeStr"
                    v-model="searchData"
                    beginKey="CreateTimeStart"
                    endKey="CreateTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="编辑时间">
                  <custom-date-time
                    ref="showTimeStr"
                    v-model="searchData"
                    beginKey="UpdateArticleTimeStart"
                    endKey="UpdateArticleTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="更新时间">
                  <custom-date-time
                    ref="showTimeStr"
                    v-model="searchData"
                    beginKey="UpdateTimeStart"
                    endKey="UpdateTimeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.Status"
                    placeholder="状态"
                    clearable
                    style="width: 100%"
                  >
                    <el-option label="正常" value="1"> </el-option>
                    <el-option label="置顶" value="2"> </el-option>
                    <el-option label="冻结" value="-1"> </el-option>
                    <el-option label="删除" value="-2"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="自动审核状态">
                  <el-select
                    v-model="searchData.AutoReviewStatus"
                    placeholder="自动审核状态"
                    clearable
                    style="width: 100%"
                  >
                    <el-option label="正常" value="1"> </el-option>
                    <el-option label="风险" value="2"> </el-option>
                    <el-option label="人工" value="3"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="人工审核状态">
                  <el-select
                    v-model="searchData.ManualReviewStatus"
                    placeholder="人工审核状态"
                    clearable
                    style="width: 100%"
                  >
                    <el-option label="未审核" value="0"> </el-option>
                    <el-option label="待审核" value="1"> </el-option>
                    <el-option label="审核通过" value="2"> </el-option>
                    <el-option label="不通过" value="3"> </el-option>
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
          <el-button plain size="small" @click="batchDel" type="primary">批量删除</el-button>
          <el-button plain size="small" @click="goRecommendArticle" type="primary"
            >帖推荐管理</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            stripe
            @selection-change="handleSelectionChange"
          >
            <el-table-column type="selection" :selectable="selectAble" width="55">
            </el-table-column>
            <el-table-column prop="ID" label="帖id" align="center" width="80"></el-table-column>
            <el-table-column
              prop="ArticleNo"
              label="帖编号"
              align="center"
              width="100"
            ></el-table-column>
            <el-table-column
              prop="Title"
              label="帖标题"
              width="250"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column prop="UserId" label="发帖人id" align="center"></el-table-column>
            <el-table-column
              prop="NickName"
              label="发帖人昵称"
              align="center"
              width="120"
            ></el-table-column>
            <el-table-column prop="CircleNeme" label="所属塘" width="150">
              <template slot-scope="{ row }">
                {{ row.CircleInfo.Name }}
              </template>
            </el-table-column>
            <el-table-column prop="ChannelName" label="所属频道" align="center" width="150">
            </el-table-column>
            <el-table-column prop="CreateTime" label="创建时间" width="150">
              <template slot-scope="{ row }">
                {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column prop="Status" label="状态">
              <template slot-scope="{ row }">
                <el-link :type="statusTypeData[row.Status]">{{ statusData[row.Status] }}</el-link>
              </template>
            </el-table-column>
            <el-table-column prop="UpdateArticleTime" label="编辑时间" width="150">
              <template slot-scope="{ row }">
                {{ $moment(row.UpdateArticleTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column
              prop="HasUploadVideo"
              label="评论/收藏/阅读/转发/点赞"
              width="200"
              align="center"
            >
              <template slot-scope="{ row }">
                {{ row.CommentCount || 0 }}/{{ row.CollectionCount || 0 }}/{{
                  row.ReadCount || 0
                }}/{{ row.ShareCount || 0 }}/
                <el-link icon="el-icon-edit" type="primary" @click="modifyBaseLikeCount(row)">
                  {{ row.LikeCount || 0 }}+ {{ row.BaseLikeCount || 0 }}
                </el-link>
              </template>
            </el-table-column>
            <el-table-column
              prop="AutoReviewStatus"
              label="自动审核状态"
              width="150"
              align="center"
            >
              <template slot-scope="{ row }">
                <el-link :type="autoReviewStatusTypeData[row.AutoReviewStatus]">{{
                  autoReviewStatusData[row.AutoReviewStatus]
                }}</el-link>
              </template>
            </el-table-column>
            <el-table-column
              prop="ManualReviewStatus"
              label="人工审核状态"
              width="150"
              align="center"
            >
              <template slot-scope="{ row }">
                <el-link :type="manualReviewStatusTypeData[row.ManualReviewStatus]">{{
                  manualReviewStatusData[row.ManualReviewStatus]
                }}</el-link>
              </template>
            </el-table-column>
            <el-table-column prop="UpdateTime" label="更新时间/操作人/操作" width="280">
              <template slot-scope="{ row }">
                <span v-if="row.ManualLog">
                  {{ $moment(row.ManualLog.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}/{{
                    row.ManualLog.operatorName
                  }}/{{ row.ManualLog.remarks }}
                </span>
                <span v-else> -- </span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="180" fixed="right" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="del(row.ID)" v-if="row.Status != -2"
                  >删除
                </el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="edit(row.ID)"
                  v-if="row.Status == 0 || row.Status == 1"
                  >管理</el-button
                >
                <el-button type="text" size="small" @click="edit(row.ID)" v-else>查看 </el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="recommendArticle(row)"
                  v-if="
                    (row.AutoReviewStatus == 1 &&
                      (row.ManualReviewStatus == 2 || row.ManualReviewStatus == 0)) ||
                    (row.AutoReviewStatus == 2 &&
                      (row.ManualReviewStatus == 2 || row.ManualReviewStatus == 0)) ||
                    (row.AutoReviewStatus == 3 && row.ManualReviewStatus == 2)
                  "
                  >推荐管理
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
      title="推荐管理"
      :visible.sync="isShowEditDialog"
      width="600px"
      v-if="isShowEditDialog"
    >
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item label="帖id：">
          {{ dialogFormData.ArticleId }}
        </el-form-item>
        <el-form-item label="帖标题：">
          {{ dialogFormData.ArticleTitle }}
        </el-form-item>
        <el-form-item label="所属频道：">
          {{ dialogFormData.ChannelName }}【{{ dialogFormData.ChannelId }}】
        </el-form-item>
        <el-form-item label="推荐位：" prop="">
          <el-radio-group v-model="dialogFormData.RecommendedType">
            <el-radio :label="1">推荐</el-radio>
            <el-radio :label="2">频道</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item
          label="权重："
          prop="Rank"
          :rules="[{ required: true, message: '请填写权重', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.Rank" type="number" style="width: 220px"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="doRecommendArticle">确 定</el-button>
      </div>
    </el-dialog>

    <el-dialog
      title="点赞量管理"
      :visible.sync="isShowModifyBaseLikeCountDialog"
      width="600px"
      v-if="isShowModifyBaseLikeCountDialog"
    >
      <el-form
        :model="modifyBaseLikeCountFormData"
        label-width="180px"
        ref="dialogModifyBaseLikeCountFormData"
      >
        <el-form-item label="帖id：">
          {{ modifyBaseLikeCountFormData.ArticleId }}
        </el-form-item>
        <el-form-item label="帖标题：">
          {{ modifyBaseLikeCountFormData.ArticleTitle }}
        </el-form-item>
        <el-form-item label="实际点赞数：">
          {{modifyBaseLikeCountFormData.LikeCount}}
        </el-form-item>
        <el-form-item label="增量点赞数：" prop="BaseLikeCount">
          <el-input v-model="modifyBaseLikeCountFormData.BaseLikeCount"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowModifyBaseLikeCountDialog = false">取 消</el-button>
        <el-button type="primary" @click="doModifyBaseLikeCount">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
  
<script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import customSystem from "@/components/custom-system";
import { formatImgUrl } from "@/utils";
import {
  getArticlePage,
  delArticle,
  getSelectTag,
  getCircle,
  getSelectCircle,
  updateHasUploadVideo,
  addRecommendArticle,
  updateArticleBaseLikeCount
} from "@/api/community-api";
import { GetShops } from "@/api/shjl-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customUpload, customSystem, customDateTime },
  data() {
    return {
      searchData: {
        ArticleNo: "",
        Title: "",
        CircleName: "",
        TagId: "",
        CreateTimeStart: "",
        CreateTimeEnd: "",
        UpdateTimeStart: "",
        UpdateTimeEnd: "",
        Status: "",
        AutoReviewStatus: "",
        ManualReviewStatus: "",
        UpdateArticleTimeStart: "",
        UpdateArticleTimeEnd: "",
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
      dialogFormData: {},
      dialogTitle: "",
      shopData: [],
      typeData: {
        1: "玩家塘",
        2: "店铺塘",
        3: "店铺分塘"
      },
      statusData: {
        "-2": "•删除",
        "-1": "•冻结",
        1: "•正常",
        2: "•置顶"
      },
      autoReviewStatusData: {
        0: "•审核中",
        1: "•正常",
        2: "•风险",
        3: "•人工"
      },
      statusTypeData: {
        "-2": "danger",
        "-1": "info",
        1: "success",
        2: "primary"
      },
      autoReviewStatusTypeData: {
        0: "",
        1: "success",
        2: "primary",
        3: "danger"
      },
      manualReviewStatusData: {
        0: "•未审核",
        1: "•待审核",
        2: "•审核通过",
        3: "•不通过"
      },
      manualReviewStatusTypeData: {
        0: "primary",
        1: "warning",
        2: "success",
        3: "danger"
      },
      tagData: [],
      delIds: [],
      editItemData: {},
      circleData: [],
      dialogVisible: false,
      selectloading: false,
      isShowEditDialog: false,
      isShowModifyBaseLikeCountDialog: false,
      modifyBaseLikeCountFormData:null,
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
    this.getSelectTag();
  },
  methods: {
    doModifyBaseLikeCount() {
      updateArticleBaseLikeCount({id:this.modifyBaseLikeCountFormData.ArticleId,baseLikeCount: this.modifyBaseLikeCountFormData.BaseLikeCount}).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message.success("设置成功");
            this.isShowModifyBaseLikeCountDialog = false;
            this.getList();
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    modifyBaseLikeCount(row) {
      this.modifyBaseLikeCountFormData = _.cloneDeep({
        ArticleId: row.ID,
        ArticleTitle: row.Title,
        ArticleNo: row.ArticleNo,
        LikeCount: row.LikeCount,
        BaseLikeCount: row.BaseLikeCount || 0
      });
      this.isShowModifyBaseLikeCountDialog = true;
    },
    recommendArticle(row) {
      this.dialogFormData = _.cloneDeep({
        ArticleId: row.ID,
        ArticleTitle: row.Title,
        ArticleNo: row.ArticleNo,
        ChannelId: row.ChannelId,
        ChannelName: row.ChannelName,
        Rank: 0,
        RecommendedType: 2
      });
      this.isShowEditDialog = true;
    },
    doRecommendArticle() {
      addRecommendArticle({ ...this.dialogFormData }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message.success("设置推荐成功");
            this.isShowEditDialog = false;
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    goRecommendArticle() {
      let routeUrl = this.$router.resolve(`recommendArticle?mallid=${this.mallId}`);
      window.open(routeUrl.href, "_blank");
    },
    batchDel() {
      //批量删除
      if (!this.delIds || this.delIds.length <= 0) {
        this.$message.error("请选择需要删除的帖子");
      } else {
        this.$confirm("此操作将会删除所有选择帖子, 且无法恢复，是否确认删除?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            delArticle({ ids: this.delIds, status: 0, id: 0 }).then(response => {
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
    selectAble(item) {
      if (item.Status == 1 || item.Status == 2) {
        return true;
      } else {
        return false;
      }
    },
    handleSelectionChange(val) {
      if (val) {
        this.delIds = val.map(item => item.ID);
      } else {
        this.delIds = [];
      }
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
      getArticlePage(this.searchData).then(response => {
        if (response.m == 1) {
          this.delIds = [];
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
    edit(id) {
      this.$router.push(`articleEdit?mallid=${this.mallId}&id=${id}`);
    },
    getSelectTag() {
      getSelectTag({ MallID: this.mallId }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            if (res.d.data) {
              this.tagData = _.cloneDeep(res.d.data);
            }
          } else {
            this.tagData = [];
          }
        } else {
          this.tagData = [];
        }
      });
    },
    del(id) {
      this.$confirm("此操作将会删除该帖子, 且无法恢复，是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          delArticle({ id: id, status: 0 }).then(response => {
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
    },
    updateHasUploadVideo() {
      this.editItemData = _.cloneDeep({
        id: "",
        name: "",
        circleNo: "",
        HasUploadVideo: false
      });
      this.dialogVisible = true;
    },
    doUpdateHasUploadVideo() {
      this.$refs.editItemData.validate(async valid => {
        if (valid) {
          updateHasUploadVideo({ ...this.editItemData }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "删除成功!"
              });
              this.getList(1);
              this.dialogVisible = false;
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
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
  
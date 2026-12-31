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
                <el-form-item label="塘编号、id">
                  <el-input
                    v-model="searchData.CircleNo"
                    clearable
                    placeholder="塘编号或id"
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="塘名称">
                  <el-input v-model="searchData.CircleName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="商户名称、id">
                  <el-input
                    v-model="searchData.ShopName"
                    clearable
                    placeholder="商户名称或id"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="塘类型">
                  <el-select
                    v-model="searchData.Type"
                    placeholder="塘类型"
                    clearable
                    style="width: 100%"
                  >
                    <el-option label="玩家塘" value="1"> </el-option>
                    <el-option label="店铺塘" value="2"> </el-option>
                    <el-option label="店铺分塘" value="3"> </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.Status"
                    placeholder="状态"
                    clearable
                    style="width: 100%"
                  >
                    <el-option label="删除" value="0"> </el-option>
                    <el-option label="正常" value="1"> </el-option>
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
            <el-table-column prop="ID" label="塘id" align="center" width="100"></el-table-column>
            <el-table-column
              prop="CircleNo"
              label="塘编号"
              align="center"
              width="100"
            ></el-table-column>
            <el-table-column
              prop="Name"
              label="塘名称"
              align="center"
              width="100"
            ></el-table-column>
            <el-table-column prop="UserId" label="塘主id" align="center"></el-table-column>
            <el-table-column
              prop="NickName"
              label="塘主昵称"
              align="center"
              width="120"
            ></el-table-column>
            <el-table-column prop="Type" label="塘类型" align="center" width="100">
              <template slot-scope="{ row }">
                {{ typeData[row.Type] }}
              </template>
            </el-table-column>
            <el-table-column prop="ShopId" label="商户id">
              <template slot-scope="{ row }">
                {{ row.ShopInfo ? row.ShopInfo.Id : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="ShopName" label="商户名称" width="160">
              <template slot-scope="{ row }">
                {{ row.ShopInfo ? row.ShopInfo.Name : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="Status" label="状态">
              <template slot-scope="{ row }">
                <el-link :type="statusTypeData[row.Status]">{{ statusData[row.Status] }}</el-link>
              </template>
            </el-table-column>
            <el-table-column
              prop="HasManageComment"
              label="评论管理"
              width="180"
              align="center"
            >
              <template slot-scope="{ row ,$index}">
                <el-switch v-model="row.HasManageComment" v-if="row.Type==1" @change="hasManageCommentChange($event,$index,row)"></el-switch>
                {{ row.Type==1?"":row.HasManageComment ? "是" : "否" }}
              </template>
            </el-table-column>
            <el-table-column
              prop="HasUploadVideo"
              label="订阅/点赞/收藏/评论/转发/阅读"
              width="200"
              align="center"
            >
              <template slot-scope="{ row }">
                {{
                  row.SubscriptionCount || 0
                }}/{{ row.LikeCount || 0 }}/{{ row.CollectionCount || 0 }}/{{ row.CommentCount || 0 }}/{{ row.ShareCount || 0 }}/{{ row.ReadCount || 0 }}
              </template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="创建时间" width="150">
              <template slot-scope="{ row }">
                {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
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
            <el-table-column label="操作" width="150" fixed="right" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="del(row.ID)" v-if="row.Status == 1"
                  >删除</el-button
                >
                <template v-if="row.Status == 1&&(row.Type == 2 || row.Type == 3)">
                  <el-button
                    type="text"
                    size="small"
                    @click="changeShop(row.ID,row.Name, row.ShopInfo)"
                    v-if="row.ShopInfo && row.ShopInfo.Id"
                    >变更店铺</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="changeShop(row.ID,row.Name, row.ShopInfo)"
                    v-else
                    >绑定店铺</el-button
                  >
                </template>
                <el-button type="text" size="small" @click="edit(row.ID)">查看</el-button>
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
      :visible.sync="dialogVisible"
      title="
管理视频上传权限"
      v-if="dialogVisible"
    >
      <el-form :model="editItemData" label-position="right" label-width="180px" ref="editItemData">
        <el-form-item
          label="塘："
          prop="id"
          style="width: 85%"
          :rules="[{ required: true, message: '请选择塘', trigger: 'blur' }]"
        >
          <el-select
            v-model="editItemData.id"
            filterable
            remote
            reserve-keyword
            placeholder="请输入塘Id或者塘名称"
            :remote-method="getSelectCircle"
            :loading="selectloading"
            @change="changeCircle"
          >
            <el-option
              v-for="item in circleData"
              :key="item.CircleId"
              :label="`${item.CircleName}【${item.CircleNo}】`"
              :value="item.CircleId"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="塘Id：" prop="circleNo" style="width: 85%" v-if="editItemData.id">
          {{ editItemData.circleNo }}
        </el-form-item>
        <el-form-item label="塘名称：" prop="name" style="width: 85%" v-if="editItemData.id">
          {{ editItemData.name }}
        </el-form-item>
        <el-form-item label="是否支持上传视频:" v-if="editItemData.id">
          <el-switch v-model="editItemData.HasUploadVideo"> </el-switch>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" size="small" @click="doUpdateHasUploadVideo()" :loading="isButtonLoading">修改</el-button>
          <el-button size="small" @click="dialogVisible = false" :loading="isButtonLoading">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
    <el-dialog
      :title="dialogShopData.title"
      :visible.sync="isShowShopDialog"
      width="60%"
      v-if="isShowShopDialog"
      :close-on-click-modal="false"
      :close-on-press-escape	="false"
    >
      <el-form :model="dialogShopData" label-width="180px">
        <el-form-item label="塘名称：">
            {{dialogShopData.name}}
        </el-form-item>
        <el-form-item label="商户名称：">
          <el-select v-model="dialogShopData.shopId" clearable filterable @change="selectShop">
            <el-option
              v-for="item in shopData"
              :value="item.id"
              :label="`${item.name}【${item.id}】`"
              :key="item.id"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="商户Id：" v-if="dialogShopData.shopId">
          {{ dialogShopData.shopId }}
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowShopDialog = false" :loading="isButtonLoading">取 消</el-button>
        <el-button type="primary" @click="submitShopForm" :loading="isButtonLoading">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import customSystem from "@/components/custom-system";
import { formatImgUrl } from "@/utils";
import {
  getCirclePage,
  delCircle,
  getSelectTag,
  getCircle,
  getSelectCircle,
  updateManageComment,
  changeCircleShop
} from "@/api/community-api";
import { GetShops } from "@/api/shjl-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customUpload, customSystem },
  data() {
    return {
      searchData: {
        CircleNo: "",
        CircleName: "",
        ShopName: "",
        Status: "",
        Type: "",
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
        Thumbnail: "",
        TagNo: "",
        Id: ""
      },
      dialogTitle: "",
      shopData: [],
      typeData: {
        1: "玩家塘",
        2: "店铺塘",
        3: "店铺分塘"
      },
      statusData: {
        0: "•删除",
        1: "•正常"
      },
      statusTypeData: {
        0: "danger",
        1: "success"
      },
      tagData: [],
      delIds: [],
      editItemData: {},
      circleData: [],
      dialogVisible: false,
      selectloading: false,
      isShowShopDialog: false,
      dialogShopData: {},
      shopData: [],
      isButtonLoading:false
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
    selectShop(id) {
      if (id) {
        var shop = this.shopData.find(x => x.id == id);
        if (shop) {
          this.dialogShopData.shopId = shop.id;
          this.dialogShopData.shopName = shop.name;
        }
      } else {
        this.dialogShopData.shopId = "";
        this.dialogShopData.shopName = "";
      }
    },
    changeShop(id, Name,shopInfo) {
      shopInfo = shopInfo || {
        shopId: "",
        shopName: "",
      };
      GetShops({}).then(response => {
        console.log(this);
        this.isShowShopDialog = true;
        this.dialogShopData = {
          Id: id,
          shopId: shopInfo.Id || "",
          shopName: shopInfo.Name | "",
          name:Name,
        };
        this.shopData = response.data.data;
      });
    },
    submitShopForm() {
      this.isButtonLoading=true;
      var formData = {
        ID: this.dialogShopData.Id,
        ShopInfo: {
          Id: this.dialogShopData.shopId,
          Name: this.dialogShopData.shopName
        }
      };
      if (this.dialogShopData.shopId) {
        this.doChangeShop(formData);
      } else {
        this.$confirm("当前塘尚未选择店铺，是否确认通过?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            this.doChangeShop(formData);
          })
          .catch(() => {
            this.isButtonLoading=false;
          });
      }
    },
    doChangeShop(formData) {
      changeCircleShop(formData).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$message({
              message: "保存成功",
              type: "success",
              onClose: () => {
                this.getList();
                this.isShowShopDialog = false;
                this.isButtonLoading=false;
              }
            });
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.m);
        }
      });
    },
    changeCircle(e) {
      if (e) {
        var circle = this.circleData.find(x => x.CircleId == e);
        this.editItemData.id = circle.CircleId;
        this.editItemData.name = circle.CircleName;
        this.editItemData.circleNo = circle.CircleNo;
      } else {
        this.editItemData.id = null;
        this.editItemData.name = "";
        this.editItemData.circleNo = "";
        this.editItemData.HasUploadVideo = false;
      }
      if (this.editItemData.id) {
        getCircle({ id: this.editItemData.id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                this.editItemData.HasUploadVideo = response.d.data.HasUploadVideo;
              } else {
                this.editItemData.id = "";
              }
            } else {
              this.editItemData.id = "";
            }
          })
          .catch(() => {});
      }
    },
    getSelectCircle(keyword) {
      if (keyword) {
        this.selectloading = true;
        getSelectCircle({ MallID: this.mallId, Keyword: keyword, Type: 1 }).then(res => {
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              if (res.d.data && res.d.data.data) {
                this.circleData = _.cloneDeep(res.d.data.data);
                console.log(this.circleData);
              }
            } else {
              this.circleData = [];
            }
          } else {
            this.circleData = [];
          }
          this.selectloading = false;
        });
      } else {
        this.circleData = [];
      }
    },
    batchDel() {
      //批量删除
      if (!this.delIds || this.delIds.length <= 0) {
        this.$message.error("请选择需要删除的塘");
      } else {
        this.$confirm("此操作将会删除所有选择塘, 且无法恢复，是否确认删除?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            delCircle({ ids: this.delIds, status: 0, id: 0 }).then(response => {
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
      if (item.Status == 1) {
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
      getCirclePage(this.searchData).then(response => {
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
      this.$router.push(`circleEdit?mallid=${this.mallId}&id=${id}`);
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
      this.$confirm("此操作将会删除该塘, 且无法恢复，是否确认删除?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          delCircle({ id: id, status: 0 }).then(response => {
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
          this.isButtonLoading=true;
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
            this.isButtonLoading=false;
          });
        }
      });
    },
    hasManageCommentChange(hasManageComment,index,row){
      this.$confirm(`确认变更【${row.Name}】的评论管理状态为：${hasManageComment?"是":"否"}？`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateManageComment({ id: row.ID, HasManageComment: hasManageComment }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "变更成功!"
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

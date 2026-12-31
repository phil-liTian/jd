<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" :model="formData" label-width="180px">
            <span>发帖人信息</span>
            <el-row>
              <el-col :span="8">
                <el-row>
                  <el-form-item label="用户Id：" class="wd-600"
                    >  <el-link type="primary" :href="`${VUE_APP_USERCENTER_MP}Member/UserInfoDetail?userid=${formData.UserId}&mallID=${mallId}&groupID=5`" target="_blank">{{ formData.UserId }}</el-link>
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="用户昵称：" class="wd-600">
                    {{ formData.NickName }}</el-form-item
                  >
                </el-row>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号：" class="wd-600">
          
                  <el-link type="primary" :href="`${VUE_APP_USERCENTER_MP}Member/MallMemberDetail/${formData.CardId}?mallID=${mallId}&groupID=5`" target="_blank"> {{ formData.CardNo }}</el-link>
                  </el-form-item
                >
                <el-form-item label="卡等级：" class="wd-600">
                  {{ formData.CardTitle }}</el-form-item
                >
              </el-col>
              <el-col :span="8">
                <el-form-item label="头像：" class="wd-600">
                  <img :src="formatImgUrl(formData.Avatar, 0, 0)" style="width: 80px" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-divider></el-divider>
            <span>帖信息</span>
            <el-row>
              <el-col :span="12">
                <el-row>
                  <el-form-item label="所属频道：" class="wd-600">
                    {{
                      formData.ChannelId
                        ? `${formData.ChannelName}【${formData.ChannelId || ""}】`
                        : ""
                    }}
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="所属塘：" class="wd-600">
                    {{
                      formData.CircleInfo
                        ? `${formData.CircleInfo.Name}【${formData.CircleInfo.CircleNo || ""}】`
                        : ""
                    }}
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="帖标题：" class="wd-600">
                    {{ formData.Title }}
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="帖内容：" class="wd-600">
                    {{ formData.Content }}
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="视频：" class="wd-600" v-if="formData.videoUrl">
                        <video :src="formData.videoUrl" width="320" height="240" controls></video>
                  </el-form-item>
                  <el-form-item label="图片：" class="wd-600" v-else>
                    <el-carousel style="width: 375px" height="375px" :autoplay="false">
                      <el-carousel-item
                        v-for="item in formData.Pictures"
                        :key="item"
                        style="text-align: center"
                      >
                        <el-image
                          style="height: 375px"
                          :src="item"
                          :preview-src-list="formData.Pictures"
                        >
                        </el-image>
                      </el-carousel-item>
                    </el-carousel>
                  </el-form-item>
                </el-row>
              </el-col>
              <el-col :span="12">
                <el-row>
                  <el-form-item label="贴关联话题：" class="wd-600">
                    <el-tag type="info"
             v-for="item in formData.Topics"
             style="margin-left: 10px;"
                :key="item.Id">{{ `${item.Name}【${item.Id}】` }}</el-tag>
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="帖链接内容：" class="wd-600">
                    <el-table :data="formData.ExternalLinks" style="width: 100%">
                      <el-table-column prop="Type" label="类型">
                        <template slot-scope="{ row }">
                          {{ externalLinkTypeData[row.Type] }}
                        </template>
                      </el-table-column>
                      <el-table-column prop="Title" label="标题"> </el-table-column>
                      <el-table-column prop="Id" label="id"> </el-table-column>
                    </el-table>
                  </el-form-item>
                </el-row>
              </el-col>
            </el-row>
            <el-divider></el-divider>
            <span>帖关联信息</span>
            <el-tabs v-model="activeName">
              <el-tab-pane label="审核" name="audit">
                <el-form-item label="帖状态：" class="wd-600">
                  {{ statusData[formData.Status] }}
                </el-form-item>
                <el-form-item label="自动审核状态：" class="wd-600">
                  {{ autoReviewStatusData[formData.AutoReviewStatus] }}
                </el-form-item>
                <el-form-item label="人工审核状态：" class="wd-600">
                  {{ manualReviewStatusData[formData.ManualReviewStatus] }}
                </el-form-item>
                <el-form-item label="人工审核信息：" class="wd-600" v-if="formData.ManualReviewStatus==3">
                       {{ formData.ManualLog.remarks }}
                </el-form-item>
              </el-tab-pane>
              <el-tab-pane label="评论列表" name="comment">
                <el-table
                  v-loading="table.listLoading"
                  :data="tableData"
                  ref="multipleTable"
                  stripe
                >
                  <el-table-column
                    prop="ID"
                    label="id"
                    align="center"
                    width="100"
                  ></el-table-column>
                  <el-table-column prop="Content" label="评论内容" width="300"></el-table-column>
                  <el-table-column
                    prop="ArticleNo"
                    label="帖id"
                    align="center"
                    width="100"
                  ></el-table-column>
                  <el-table-column
                    prop="UserId"
                    label="评论人id"
                    align="center"
                    width="120"
                  ></el-table-column>
                  <el-table-column
                    prop="NickName"
                    label="评论人昵称"
                    align="center"
                    width="120"
                  ></el-table-column>
                  <el-table-column
                    prop="BeCommentNickName"
                    label="被评论昵称"
                    align="center"
                    width="120"
                  >
                    <template slot-scope="{ row }">
                      {{ row.BeCommentNickName || "--" }}
                    </template>
                  </el-table-column>
                  <el-table-column prop="Status" label="状态">
                    <template slot-scope="{ row }">
                      <el-link :type="commentStatusTypeData[row.Status]">{{
                        commentStatusData[row.Status]
                      }}</el-link>
                    </template>
                  </el-table-column>
                  <el-table-column prop="CreateTime" label="创建时间" width="150">
                    <template slot-scope="{ row }">
                      {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
                    </template>
                  </el-table-column>
                  <el-table-column prop="UpdateTime" label="操作时间/操作人" width="300">
                    <template slot-scope="{ row }">
                      <span v-if="row.manualLog">
                        {{ $moment(row.manualLog.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}/{{
                          row.manualLog.operatorName
                        }}/{{ row.manualLog.remarks }}
                      </span>
                      <span v-else> -- </span>
                    </template>
                  </el-table-column>
                </el-table>
                <div class="mg-pagination-box">
                  <pagination
                    v-show="table.total > 0"
                    :total="table.total"
                    :page.sync="table.pageIndex"
                    :limit.sync="table.pageSize"
                    @pagination="paginationFunc"
                  />
                </div>
              </el-tab-pane>
            </el-tabs>
            <el-form-item style="margin-top: 20px">
              <el-button
                size="medium"
                type="primary"
                @click="audit"
                v-if="
                  formData.Status != -2 &&
                  (formData.ManualReviewStatus == 0 || formData.ManualReviewStatus == 1)
                "
                >审核</el-button
              >
              <el-button size="medium" type="primary" @click="next" v-if="formData.NextId"
                >下一帖</el-button
              >
              <el-button size="medium" type="primary" @click="$router.back()">返回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog
      title="审核管理"
      :visible.sync="isShowEditDialog"
      width="60%"
      v-if="isShowEditDialog"
    >
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item label="审核结果：">
          <el-radio-group v-model="dialogFormData.status">
            <el-radio :label="2">通过</el-radio>
            <el-radio :label="3">不通过</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item
          label="驳回原因："
          v-if="dialogFormData.status == 3"
          :rules="[{ required: true, message: '请填写驳回原因', trigger: 'blur' }]"
        >
          <el-input
            type="textarea"
            :rows="5"
            placeholder="请填写驳回原因"
            v-model="dialogFormData.remarks"
          >
          </el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="submitForm(1)">提交并返回</el-button>
        <el-button type="primary" @click="submitForm(2)">提交并继续</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import Pagination from "@/components/Pagination";
import { mapGetters } from "vuex";
import { GetShops } from "@/api/shjl-api";
import { formatImgUrl,formatVideoUrl } from "@/utils";

import { getArticle, auditArticle, getCommentPage } from "@/api/community-api";

export default {
  components: {
    customUpload,
    customDateTime,
    Pagination
  },
  data() {
    return {
      searchData: {
        ArticleNo: "",
        pageIndex: 1,
        pageSize: 10
      },
      formData: {},
      activeName: "audit",
      isShowEditDialog: false,
      dialogFormData: {},
      shopData: [],
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      externalLinkTypeData: {
        0: "第三方链接",
        1: "电商",
        2: "活动",
        3: "优惠",
        4: "团购"
      },
      statusData: {
        "-2": "删除",
        "-1": "冻结",
        1: "正常",
        2: "置顶"
      },
      manualReviewStatusData: {
        0: "未审核",
        1: "待审核",
        2: "审核通过",
        3: "不通过"
      },
      autoReviewStatusData: {
        1: "正常",
        2: "风险",
        3: "人工"
      },
      tableData: [],
      commentStatusData: {
        0: "•删除",
        1: "•正常",
        2: "•置顶"
      },
      commentStatusTypeData: {
        0: "danger",
        1: "primary",
        2: "success"
      },
      VUE_APP_USERCENTER_MP:process.env.VUE_APP_USERCENTER_MP
    };
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getArticle();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    next() {
      this.$router.push(`articleEdit?mallid=${this.mallId}&id=${this.formData.NextId}`);
    },
    changeShop(id) {
      if (id) {
        var shop = this.shopData.find(x => x.id == id);
        if (shop) {
          this.dialogFormData.shopId = shop.id;
          this.dialogFormData.shopName = shop.name;
        }
      } else {
        this.dialogFormData.shopId = "";
        this.dialogFormData.shopName = "";
      }
    },
    audit() {
      this.dialogFormData = _.cloneDeep({
        id: this.formData.ID,
        status: 2,
        remarks: ""
      });
      this.isShowEditDialog = true;
    },
    getShopData() {
      GetShops({}).then(response => {
        this.shopData = response.data.data;
      });
    },
    getArticle() {
      var self = this;
      if (self.formData.id > 0) {
        getArticle({ id: self.formData.id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.formData = _.cloneDeep(response.d.data);
                var formData = self.formData;
                if (formData.Pictures) {
                  formData.Pictures = formData.Pictures.map((item, index) => {
                    var endIndex=item.lastIndexOf("?");
                    var startIndex=item.lastIndexOf(".");
                    var _folder="";
                    if(endIndex>startIndex){
                       _folder=item.substring(startIndex+1,endIndex).toLowerCase()
                    }else{
                      var _folder=item.substring(startIndex+1).toLowerCase()
                    }
                   
                    var isVideo=["mp4","webm","ogg"].some(a=>{return _folder==a});
                    if(isVideo)
                    {
                      formData.videoUrl=formatVideoUrl(item)
                    }
                    return formatImgUrl(item, 0, 0);
                  });
                  console.log(formData,"formData.videoUrl")
                  formData.Picture = formData.Pictures[0];
                }
                self.formData = _.cloneDeep(formData);
                this.searchData.ArticleNo = formData.ArticleNo;
                this.getList();
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          })
          .catch(() => {});
      } else {
        self.$message.error("操作异常");
      }
    },
    submitForm(type) {
      this.$refs.dialogFormData.validate(valid => {
        if (valid) {
          this.dialogFormData.mallId = this.mallId;
          var formData = {
            ...this.dialogFormData,Type:type
          };
          auditArticle(formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    var nextId=res.d.data;
                   if(type==2){
                    if(nextId){
                       this.$router.replace(`articleEdit?mallid=${this.mallId}&id=${id}`);
                    }else{
                      this.$message.error('当前无更多需要审核的帖')
                    }
                   }else{
                    this.$router.back()
                   }
                  }
                });
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    },
    async getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getCommentPage(this.searchData).then(response => {
        if (response.m == 1) {
          this.delIds = [];
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    }
  }
};
</script>
<style scoped>
.el-carousel /deep/ .el-carousel__indicators {
  display: none;
}
</style>

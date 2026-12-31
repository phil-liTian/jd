<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" :model="formData" label-width="150px">
            <span>塘主信息</span>
            <el-row>
              <el-col :span="8">
                <el-row>
                  <el-form-item label="用户Id：" class="wd-600"
                    >  <el-link type="primary" :href="`${VUE_APP_USERCENTER_MP}Member/UserInfoDetail?userid=${formData.UserId}&mallID=${mallId}&groupID=5`" target="_blank">{{ formData.UserId }}</el-link>
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="用户昵称：" class="wd-600">
                    {{ formData.NickName }}</el-form-item>
                </el-row>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员卡号：" class="wd-600">
          
          <el-link type="primary" :href="`${VUE_APP_USERCENTER_MP}Member/MallMemberDetail/${formData.CardId}?mallID=${mallId}&groupID=5`" target="_blank"> {{ formData.CardNo }}</el-link>
          </el-form-item
        >
                <el-form-item label="卡等级：" class="wd-600"> {{ formData.CardTitle }}</el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="头像：" class="wd-600">
                  <img :src="formatImgUrl(formData.Avatar, 0, 0)" style="width: 80px" />
                </el-form-item>
              </el-col>
            </el-row>
            <el-divider></el-divider>
            <span>塘信息</span>
            <el-row>
              <el-col :span="12">
                <el-row>
                  <el-form-item label="塘名称：" class="wd-600">
                    {{ formData.Name }}
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="塘类型：" class="wd-600">
                    {{ typeData[formData.Type] }}
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="关联商户：" class="wd-600" v-if="formData.Type != 1 && formData.ShopInfo">
                    {{ formData.ShopInfo.Name }}【{{ formData.ShopInfo.Id }}】
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="是否管理评论：" class="wd-600">
                    {{ formData.HasManageComment ? "是" : "否" }}
                  </el-form-item>
                </el-row>
                <el-row>
                  <el-form-item label="塘简介：" class="wd-600">
                    {{ formData.BriefIntro }}
                  </el-form-item>
                </el-row>
              </el-col>
              <el-col :span="12">
                <el-row>
                  <el-form-item label="背景图片：" class="wd-600">
                    <el-image style="width: 80px" :src="formatImgUrl(formData.Background, 0, 0)"
                      :preview-src-list="[formatImgUrl(formData.Background, 0, 0)]"></el-image>
                  </el-form-item>
                </el-row>
              </el-col>
            </el-row>
            <el-divider></el-divider>
            <span>塘数据</span>
            <el-form-item label="数据：">
              <el-descriptions title="" direction="vertical" :column="9" border>
                <el-descriptions-item label="订阅量">{{ formData.SubscriptionCount }}</el-descriptions-item>
                <el-descriptions-item label="点赞量">{{ formData.LikeCount }}</el-descriptions-item>
                <el-descriptions-item label="收藏量">{{ formData.CollectionCount }}</el-descriptions-item>
                <el-descriptions-item label="评论量">{{ formData.CommentCount }}</el-descriptions-item>
                <el-descriptions-item label="转发量">{{ formData.ShareCount }}</el-descriptions-item>
                <el-descriptions-item label="阅读量">{{ formData.ReadCount }}</el-descriptions-item>
                <el-descriptions-item label="月度热力值">{{ formData.MonthlyThermalValue }}</el-descriptions-item>
                <el-descriptions-item label="年度热力值">{{ formData.YearThermalValue }}</el-descriptions-item>
                <el-descriptions-item label="总热热力值">{{ formData.ThermalValue }}</el-descriptions-item>
              </el-descriptions>
            </el-form-item>
            <el-form-item label="关联频道：" class="wd-600">
              <el-tag type="info"
                v-for="item in formData.ChannelData"
                style="margin-left: 10px;" :key="item.ExternalId"
           >{{ `${item.ExternalName}【${item.ExternalId}】` }}</el-tag>
             
            </el-form-item>
            <el-form-item label="关联话题：" class="wd-600"> <el-tag type="info"
             v-for="item in formData.TopicData"
             style="margin-left: 10px;"
                :key="item.ExternalId">{{ `${item.ExternalName}【${item.ExternalId}】` }}</el-tag>
             </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="$router.back()">返回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import { mapGetters } from "vuex";
import { GetShops } from "@/api/shjl-api";

import { getCircle, getCircleRelationship } from "@/api/community-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor
  },
  data() {
    return {
      formData: {},
      typeData: {
        1: "玩家塘",
        2: "店铺塘",
        3: "店铺分塘"
      },
      isShowEditDialog: false,
      dialogFormData: {},
      shopData: [],
      VUE_APP_USERCENTER_MP:process.env.VUE_APP_USERCENTER_MP
    };
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getCircle();
  
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getCircleRelationship() {
      if (this.formData.ID > 0) {
        getCircleRelationship({ id: this.formData.ID })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                debugger
                var data = response.d.data || []
                var formData= this.formData;
                formData.ChannelData = data.filter(x => x.Type == 1) || []
                formData.TopicData = data.filter(x => x.Type == 2) || []
                this.formData = _.cloneDeep(formData);
                console.log(this.formData)
              }
            }
          })
          .catch(() => { });
      }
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
      this.getShopData();
      this.dialogFormData = _.cloneDeep({
        id: this.formData.ID,
        status: 1,
        shopId: "",
        shopName: "",
        remarks: ""
      });
      this.isShowEditDialog = true;
    },
    getShopData() {
      GetShops({}).then(response => {
        this.shopData = response.data.data;
      });
    },
    getCircle() {
      var self = this;
      if (self.formData.id > 0) {
        getCircle({ id: self.formData.id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                self.formData = _.cloneDeep(response.d.data);
                self.getCircleRelationship();
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          })
          .catch(() => { });
      } else {
        self.$message.error("操作异常");
      }
    },
    submitForm() {
      this.$refs.dialogFormData.validate(valid => {
        if (valid) {
          this.dialogFormData.mallId = this.mallId;
          var formData = {
            ...this.dialogFormData
          };
          if (formData.status == 1) {
            formData.ShopInfo = {
              Id: formData.shopId,
              Name: formData.shopName
            };
          } else if (formData.status == -1) {
            formData.ShopInfo = {};
          } else {
            this.$message.error("参数异常");
          }
          auditDraftCircle(formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    location.reload();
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
    }
  }
};
</script>

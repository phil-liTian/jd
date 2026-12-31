<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          <h1>{{ this.$route.meta.title }}</h1>
        </h1>
      </div>

      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" :rules="rules" :model="formData" label-width="180px" v-if="!loading">
            <el-form-item label="活动名称：" prop="title" style="width: 700px">
              <el-input v-model="formData.title" placeholder="例如：邀您开黑卡" type="text" maxlength="40"
                show-word-limit></el-input>
            </el-form-item>


            <el-form-item label="活动有效期：" prop="startTime" style="width: 700px">
              <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="startTime" endKey="endTime"
                style="width: 100%"></custom-date-time>
            </el-form-item>

            <el-form-item label="目标卡级：" prop="cardLevel" style="width: 700px">
              <el-select v-model="formData.cardLevel" clearable placeholder="请选择目标会员卡级" style="width: 100%"
                @change="changeConfig">
                <el-option v-for="item in memberCardList" :key="item.cardLevel" :label="item.title"
                  :value="item.cardLevel">
                </el-option>
              </el-select>
            </el-form-item>


            <el-form-item label="邀新名额：" prop="limitCount" style="width: 700px">
              <el-input v-model="formData.limitCount" type="number" min="0" minlength="1" maxlength="20"
                show-word-limit></el-input>
            </el-form-item>

            <el-form-item label="参与数量：" prop="joinCount" style="width: 700px">
              <span>{{ formData.joinCount }}</span>
            </el-form-item>


            <el-form-item label="活动规则/详情：" prop="activityRules" style="width: 700px">
              <quill-editor id="ydg01" ref="text" maxlength="15000" :value="formData.activityRules"
                v-model="formData.activityRules" class="myQuillEditor wd-700" />
            </el-form-item>


            <el-form-item label="同等级/高等级保级一年：" prop="hasProtection" style="width: 700px">
              <el-switch v-model="formData.hasProtection"></el-switch>
            </el-form-item>

            <el-form-item label="发券奖励：" prop="hasRewardCoupon" style="width: 700px">
              <el-switch v-model="formData.hasRewardCoupon"></el-switch>
            </el-form-item>
            <el-form-item label="奖励券：" v-if="formData.hasRewardCoupon" prop="rewardCouponInfoList" style="width: 700px">
              <el-button size="small" icon="el-icon-plus" @click="showSelectRewardCouponClick()"
                type="primary">选择券</el-button>
            </el-form-item>
            <el-form-item prop="rewardCouponInfoList" v-if="formData.hasRewardCoupon" style="width: 1000px">
              <el-table :data="formData.rewardCouponInfoList" class="list-table" stripe>
                <el-table-column prop="typeName" label="种类" min-width="50"></el-table-column>
                <el-table-column prop="ruleNo" label="券编号" min-width="80"></el-table-column>
                <el-table-column prop="couponName" label="券名称" min-width="60"></el-table-column>
                <el-table-column prop="storeCount" label="总库存" min-width="50"></el-table-column>
                <el-table-column prop="storeOverCount" label="总可用" min-width="50"></el-table-column>

                <el-table-column prop="sendCount" label="单次发放" min-width="80">
                  <template slot-scope="{ row }">
                    <el-input-number v-model="row.sendCount" controls-position="right" size="mini" :step="1"
                      :step-strictly="true" :controls="false" @change="rewardCountChange(row)"
                      :min="1"></el-input-number>
                  </template>
                </el-table-column>

                <el-table-column prop="" label="操作" min-width="60" fixed="right">
                  <template slot-scope="{ $index }">
                    <el-button type="text" size="small"
                      @click="formData.rewardCouponInfoList.splice($index, 1)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <!-- <el-form-item label="活动背景图：" prop="detailImage">
              <custom-upload :height="dImage.height" :width="dImage.width" :check="false" :ShowSty="{
                width: dImage.width / 2,
                height: dImage.height / 2
              }" fKey="detailImage" v-model="formData"></custom-upload>
              <span class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传尺寸为{{
                  dImage.width }}*{{ dImage.height }}PX的图片</span>
            </el-form-item> -->

            <el-form-item style="margin-top: 20px">
              <el-button size="medium" class="wd-80" type="primary" @click="submitForm()">保存</el-button>
              <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>


    <el-dialog width="80%" height="800px" title="选择券" :visible.sync="showSelectRewardCoupon"
      v-if="showSelectRewardCoupon" append-to-body>
      <coupon :obj="objRewardConfig" :height="'600px'" @getSelectCoupon="SelectRewardCoupon"> </coupon>
    </el-dialog>

  </div>
</template>


<script>
import QuillEditor from "@/components/QuillEditor";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import coupon from "@/components/Coupon";
import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import { GetActivityDetail, SaveActivityConfig } from "@/api/dfxtd-api";
import { GetMemberCardConfig } from "@/api/shangjia-api";

export default {
  components: {
    coupon,
    QuillEditor,
    customUpload,
    customDateTime
  },
  data() {
    return {
      loading: true,
      memberCardList: [],
      dImage: {
        width: 686,
        height: 384
      },
      showSelectRewardCoupon: false,
      objRewardConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          '&platformsToShow=1&orgurl='
      },
      formData: {
        id: 0,
        title: "",
        cardTypeID: null,
        cardLevel: null,
        cardTitle: "",
        limitCount: null,
        joinCount: null,
        detailImage: "",
        activityRules: "",
        startTime: "",
        endTime: "",
        hasRewardCoupon: false,
        rewardCouponInfoList: null,
        hasProtection: false,
        status: null,
      },
      imageFile: null,
      rules: {
        title: [{ required: true, message: "请输入活动名称", trigger: "blur" }],
        limitCount: [{ required: true, message: "请输入邀新名额", trigger: "blur" }],
        cardLevel: [{ required: true, message: "请选择目标卡级", trigger: "blur" }]
      //detailImage: [{ required: true, message: "请上传活动背景图", trigger: "blur" }]
      }

    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getMemberCardConfig()
    this.getDetail();
  },
  methods: {
    showSelectRewardCouponClick() {
      if (this.formData.rewardCouponInfoList != null && this.formData.rewardCouponInfoList.length >= 1) {
        // this.$message.warning("最多可赠送一张券");
        // return;
      }
      this.showSelectRewardCoupon = true;
    },
    rewardCountChange(row) {
      debugger;
      var putInCount = row.putInCount != null ? row.putInCount : 0;
      if (row.sendCount * this.formData.limitCount - putInCount > row.storeOverCount) {
        this.$message.warning("[邀新名额*单次发放量]不能超过券总可用");
        return;
      }
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },

    changeConfig(e) {
      console.log(e);
      debugger;
      this.memberCardList.forEach(element => {
        if (element.cardLevel == e) {
          this.formData.cardLevel = element.cardLevel;
          this.formData.cardTitle = element.title;
          this.formData.cardTypeID = element.id;
        }
      });
    },
    getMemberCardConfig() {
      GetMemberCardConfig({ MallID: this.mallId })
        .then(response => {
          if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
            this.memberCardList = response.d.data;
          }
        })
        .catch(() => { });
    },
    getDetail() {
      var self = this;
      if (this.formData.id <= 0) {
        self.loading = false;
        return;
      }
      GetActivityDetail({ id: this.formData.id }).then(response => {
        self.loading = false;
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          self.formData = response.d.data;
        }
      });
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {

          if (this.formData.hasRewardCoupon) {
            if (this.formData.rewardCouponInfoList == null || this.formData.rewardCouponInfoList.length === 0) {
              this.$message.warning("请选择奖励券");
              return false;
            }
            this.formData.rewardCouponInfo = this.formData.rewardCouponInfoList[0];
            //控制、校验 券库存
            for (let row of this.formData.rewardCouponInfoList) {
              var putInCount = row.putInCount != null ? row.putInCount : 0;
              if (row.sendCount * this.formData.limitCount - putInCount > row.storeOverCount) {
                this.$message.warning("[邀新名额*单次发放量]不能超过券总可用");
                return;
              }
            }
          }
          this.loading = true;
          this.formData.mallID = this.mallId;

          SaveActivityConfig(this.formData).then(res => {
            this.loading = false;
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    // this.$router.go(-1);
                    this.$router.push(`activityList?mallid=${this.mallId}`);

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
    SelectRewardCoupon(data) {

      if (!data || !data.returnItem) {
        this.$message.error("请选择券");
        return;
      }
      console.log("选择奖励券信息：", data.returnItem);
      var couponInfo = data.returnItem;
      if (this.formData.rewardCouponInfoList == null) {
        this.formData.rewardCouponInfoList = [];
      }
      if (this.formData.rewardCouponInfoList.some(item => item.ruleID == couponInfo.ID)) {
        this.$message.error("该券已添加，请勿重复选择");
        return;
      }
      this.showSelectRewardCoupon = false;

      this.editCouponInfo = {
        ruleNo: couponInfo.RuleNo,
        putID: "",
        ruleID: couponInfo.ID, //券模板ID
        couponName: couponInfo.Name,
        storeCount: couponInfo.StoreCount,
        storeOverCount: couponInfo.StoreOverCount,
        subName: couponInfo.Subtitle,
        typeName: couponInfo.TypeName,
        type: couponInfo.Type,
        couponYXQ: couponInfo.YXQ,
        hasPwdForVerify: couponInfo.IsPwdForVerify,
        putInCount: "",
        remainCount: "",
        mallOrShopName: couponInfo.MallOrShopName,
        rewardCount: 0,
        sendCount: 1
      };
      console.log("整理券信息：", this.editCouponInfo);
      this.formData.rewardCouponInfoList.push(this.editCouponInfo);
    },



  }
};
</script>
<style lang="scss" scoped></style>
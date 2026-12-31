<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.pageTitle }}
        </h1>
      </div>

      <div class="mg-con-box">
        <el-form
          ref="formData"
          :rules="rules"
          :model="formData"
          label-width="180px"
          v-if="!loading"
        >
          <el-form-item label="标题：" prop="name" style="width: 700px">
            <el-input v-model="formData.name"></el-input>
          </el-form-item>

          <el-form-item label="Icon：" prop="icon">
            <custom-upload
              :height="160"
              :width="160"
              :check="false"
              :ShowSty="{
                width: 100,
                height: 100
              }"
              fKey="icon"
              v-model="formData"
            ></custom-upload>
            <span
              class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
              >建议上传尺寸为160PX*160PX的图片</span
            >
          </el-form-item>

          <el-form-item label="展示图：" prop="photo">
            <custom-upload
              :height="348"
              :width="464"
              :check="false"
              :ShowSty="{
                width: 150,
                height: 140
              }"
              fKey="photo"
              v-model="formData"
            ></custom-upload>
            <span
              class="el-upload__tip"
              style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
              >建议上传尺寸为464PX*368PX的图片</span
            >
          </el-form-item>

          <el-form-item label="敬请期待：" style="width: 700px" prop="noDetail">
            <el-switch v-model="formData.noDetail"></el-switch>
          </el-form-item>

          <el-form-item label="总库存：" prop="inventoryCount" style="width: 700px">
            <el-input
              type="number"
              min="0"
              v-model="formData.inventoryCount"
              :disabled="formData.id > 0"
            ></el-input>
          </el-form-item>

          <el-form-item
            label="剩余库存："
            v-if="formData.id > 0"
            prop="inventory"
            style="width: 700px"
          >
            <el-input v-model="formData.inventory" disabled></el-input>
          </el-form-item>

          <el-form-item label="支付金额：" v-show="memberCardList.length > 0" prop="memberCardList">
            <el-row v-for="(item, index) in memberCardList" :key="index">
              <el-col :span="2">{{ item.title }}:</el-col>
              <el-col :span="4">
                <el-input
                  type="number"
                  min="0"
                  v-model="item.amount"
                  :disabled="formData.id > 0"
                ></el-input>
              </el-col>
              <el-col :span="1"> 元 或</el-col>
              <el-col :span="4">
                <el-input
                  type="number"
                  min="0"
                  v-model="item.bonus"
                  :disabled="formData.id > 0"
                ></el-input>
              </el-col>
              <el-col :span="1"> 积分 </el-col>
            </el-row>
          </el-form-item>

          <el-form-item label="引导升级页地址：" prop="upgradeUrl" style="width: 700px">
            <el-input v-model="formData.upgradeUrl"></el-input>
          </el-form-item>

          <el-form-item label="券列表：" prop="couponList" style="width: 700px">
            <el-button
              size="small"
              icon="el-icon-plus"
              @click="showSelectCouponView()"
              type="primary"
              :disabled="formData.id > 0"
              >选择券</el-button
            >
          </el-form-item>

          <el-form-item prop="couponList" style="width: 65%">
            <el-table :data="formData.couponInfoList" class="list-table" stripe>
              <el-table-column
                prop="mallOrShopName"
                label="发放方名称"
                width="150"
              ></el-table-column>
              <el-table-column prop="ruleNo" label="券编号" width="180"></el-table-column>
              <el-table-column prop="couponName" label="券名称" min-width="160"></el-table-column>
              <el-table-column prop="storeCount" label="总库存" width="80"></el-table-column>
              <el-table-column prop="storeOverCount" label="总可用" width="80"></el-table-column>
              <el-table-column prop="" label="操作" width="80" fixed="right">
                <template slot-scope="{ $index }">
                  <el-button
                    type="text"
                    size="default"
                    @click="removeHandle($index)"
                    :disabled="formData.id > 0"
                    >删除</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>

          <el-form-item label="客服台地址：" prop="address" style="width: 700px">
            <el-input v-model="formData.address"></el-input>
          </el-form-item>

          <el-form-item label="客服台地址外链：" prop="sysID">
            <custom-system
              ref="editSys"
              :sysId="formData.sysID"
              v-model="formData.sysID"
            ></custom-system>
          </el-form-item>

          <el-form-item label="领取限制：" prop="receiveLimit" style="width: 700px">
            <el-row>
              <el-col :span="14">
                <el-input
                  type="number"
                  min="0"
                  v-model="formData.receiveLimit"
                  :disabled="formData.id > 0"
                ></el-input>
              </el-col>

              <el-col :span="6"> 个/每人每天</el-col>
            </el-row>
          </el-form-item>

          <el-form-item label="服务详情：" prop="itemRemark">
            <quill-editor
              id="ydg01"
              ref="text"
              :value="formData.itemRemark"
              v-model="formData.itemRemark"
              class="myQuillEditor wd-700"
            />
          </el-form-item>

          <el-form-item style="margin-top: 20px">
            <el-button size="medium" class="wd-80" type="primary" @click="submitForm()">保存</el-button>
            <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>

    <el-dialog
      width="80%"
      height="800px"
      title="选择券"
      :visible.sync="showSelectCoupon"
      append-to-body
    >
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="SelectCoupon"> </coupon>
    </el-dialog>
  </div>
</template>
<script>
import QuillEditor from "@/components/QuillEditor";
import customSystem from "@/components/custom-system";
import customUpload from "@/components/customUpload";
import coupon from "@/components/Coupon";

import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import {
  GetReceiveServiceItemInfoDetail,
  GetMemberCardConfig,
  SaveReceiveServiceItemInfo
} from "@/api/hj-api";

export default {
  components: {
    customUpload,
    QuillEditor,
    customSystem,
    coupon
  },
  data() {
    return {
      pageTitle: "",
      formData: {
        id: 0,
        type: 1,
        title: "",
        photo: "",
        icon:"",
        inventoryCount: 0,
        inventory: 0,
        couponInfoList: [],
        upgradeUrl: "",
        // rank: 0,
        address: "",
        url: "",
        sysID: "",
        receiveLimit: 0,
        itemRemark: "",
        memberCardConfigList: []
      },
      loading: true,
      memberCardList: [],
      rules: {
        name: [{ required: true, message: "请输入标题", trigger: "blur" }],
        inventoryCount: [{ required: true, message: "请输入总库存", trigger: "blur" }],
        address: [{ required: true, message: "请输入客服台地址", trigger: "blur" }],
        upgradeUrl: [{ required: true, message: "请输入引导升级页地址", trigger: "blur" }],
        receiveLimit: [{ required: true, message: "请输入领取限制", trigger: "blur" }]
        // photo: [{ required: true, message: "请上传展示图", trigger: "blur" }]
      },
      updateRow: null,
      UpdatePutInCount: 0,
      UpPutInCount: false,
      showSelectCoupon: false,
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          '&platformsToShow="1,3"&orgurl='
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.formData.type = this.$route.query.type || "1";
    this.pageTitle =
      this.formData.type == 1 ? "物品编辑" : this.formData.type == 2 ? "礼品包装编辑" : "";
    if (this.formData.id <= 0) {
      this.getMemberCardConfig();
      this.pageTitle =
        this.formData.type == 1
          ? "新增物品编辑"
          : this.formData.type == 2
          ? "新增礼品包装编辑"
          : "";
    } else {
      this.getReceiveServiceItemInfoDetail();
    }
    document.title = this.pageTitle;
  },
  methods: {
    showSelectCouponView() {
      if (this.formData.couponInfoList.length >= 1) {
        this.$message.error("只可以配置一张券");
        return false;
      }
      this.showSelectCoupon = true;
    },
    removeHandle(index) {
      this.formData.couponInfoList.splice(index, 1);
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    getMemberCardConfig() {
      GetMemberCardConfig({}).then(response => {
        this.loading = false;
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.memberCardList = response.d.data;
        }
      });
    },
    getReceiveServiceItemInfoDetail() {
      var self = this;
      if (self.formData.id <= 0) {
        return;
      }
      GetReceiveServiceItemInfoDetail({ id: self.formData.id }).then(response => {
        this.loading = false;
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          self.formData = response.d.data;

          if (
            self.formData.memberCardConfigList != null &&
            self.formData.memberCardConfigList.length > 0
          ) {
            self.memberCardList = response.d.data.memberCardConfigList;
          }
        }
      });
    },
    SelectCoupon(data) {
      console.log("选择券信息：", data.returnItem);
      debugger;
      this.showSelectCoupon = false;
      var couponInfo = data.returnItem;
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
        isPwdForVerify: couponInfo.IsPwdForVerify,
        putInCount: "",
        remainCount: "",
        mallOrShopName: couponInfo.MallOrShopName,
        rewardCount: 0
      };
      console.log("整理券信息：", this.editCouponInfo);
      // this.dialogEditCouponInfoVisible = true;
      this.formData.couponInfoList.push(this.editCouponInfo);
    },
    async submitForm() {
         var sysData = await this.$refs.editSys.getSysfunctionData();
         this.formData.url = sysData.Url;
         this.formData.sysID = sysData.SysId;

      this.$refs.formData.validate(valid => {
        if (valid) {
          if (this.formData.couponInfoList.length <= 0) {
            this.$message.error("请选择要投放的券");

            return false;
          }
          this.formData.mallID = this.mallId;
          this.formData.memberCardConfigList = this.memberCardList;
          this.formData.inventory = this.formData.inventoryCount;

          console.log("卡级信息：", this.memberCardList);
          console.log("券信息：", this.formData.couponInfoList);

          debugger;
          SaveReceiveServiceItemInfo(this.formData).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    this.$router.go(-1);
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
<style lang="scss" scoped>
</style>
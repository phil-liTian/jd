<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-steps :active="tab" align-center>
          <el-step title="基本设置"></el-step>
          <el-step title="奖励设置"></el-step>
        </el-steps>
        <div class="mg-edit-box">
          <el-form
            ref="baseFormData"
            :model="formData"
            label-width="180px"
            v-if="tab == 1"
          >
            <el-form-item
              label="活动名称："
              prop="name"
              class="wd-600"
            >
             {{formData.name}}
            </el-form-item>
            <el-form-item label="备注：" prop="remarks" class="wd-600">
              {{formData.remarks}}
            </el-form-item>
            <el-form-item
              label="展示时间："
              prop="showStartTime"
            >
               {{formData.showStartTime}}至 {{formData.showEndTime}}
            </el-form-item>
            <el-form-item
              label="有效期："
              prop="startTime"
            >
               {{formData.startTime}}至 {{formData.endTime}}
            </el-form-item>
            <el-form-item label="权重：" prop="rank" class="wd-600">
              {{formData.rank}}
            </el-form-item>
            <el-form-item label="距离限制：" prop="distanceLimit" class="wd-600">
                {{ formData.distanceLimit ? `${formData.distanceLimit}KM` : "不限" }}
            </el-form-item>
            <el-form-item label="超时未审核自动通过" prop="expireAutomaticAudit">
             {{formData.expireAutomaticAudit?"是":"否"}}
            </el-form-item>
            <el-form-item
              label="审核截止时间："
              prop="auditCutOffTime"
              v-if="formData.expireAutomaticAudit"
            >
             {{formData.auditCutOffTime}}
            </el-form-item>
            <!-- <el-form-item
              label="介绍说明："
              prop="explain"
              :rules="[{ required: true, message: '请填写介绍说明', trigger: 'change' }]"
            >
              <quill-editor
                id="ydg01"
                ref="text"
                v-model="formData.explain"
                class="myQuillEditor wd-800"
                :height="220"
               :disabled="true"
              ></quill-editor>
            </el-form-item> -->
            <el-form-item label="列表图：" prop="thumbnail">
                
            <img
              :src="formatImgUrl(formData.thumbnail,343, 155)"
              :style="{
                '--width': (343) + 'px',
                '--height': (155) + 'px'
              }"
            />
            </el-form-item>
            <el-form-item label="头图：" prop="picture">
                 <img
              :src="formatImgUrl(formData.picture,375, 375)"
              :style="{
                '--width': (375) + 'px',
                '--height': (375) + 'px'
              }"
            />
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="tab++">下一步</el-button>
            </el-form-item>
          </el-form>
          <el-form v-if="tab == 2" ref="formData" :model="formData" label-width="180px">
            <el-form-item label="是否奖励积分" class="wd-600" prop="isRewardBonus">
              {{formData.isRewardBonus?"是":"否"}}
            </el-form-item>
            <el-form-item
              label="奖励积分"
              class="wd-600"
              v-if="formData.isRewardBonus"
              prop="rewardBonus"
            >
             {{formData.rewardBonus}}
            </el-form-item>
            <el-form-item label="是否奖励券" class="wd-600" prop="isRewardCoupon">
             {{formData.isRewardCoupon?"是":"否"}}
            </el-form-item>
            <el-form-item
              label="预打卡数量"
              class="wd-600"
              prop="estimatePunchInCount"
            >
              {{formData.estimatePunchInCount}}
            </el-form-item>
            <el-form-item
              label="剩余预打卡数量"
              class="wd-600"
              prop="remainEstimatePunchInCount"
            >
              {{ formData.remainEstimatePunchInCount }}
            </el-form-item>
            <el-form-item label="券" v-if="formData.isRewardCoupon">
              <el-table
                :data="formData.couponRuleList"
                style="width: 90%"
                empty-text="暂未配置参数"
              >
                <el-table-column label="券编号" align="center">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.ruleID }}
                    </el-form-item>
                  </template>
                </el-table-column>

                <el-table-column label="券名称" align="center">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.name }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="券类型">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.typeName }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="库存">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.storeCount }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="可用库存">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.storeOverCount }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="单次发放量" width="150">
                  <template slot-scope="{ row }">
                      {{ row.rewardCount }}
                  </template>
                </el-table-column>
                <el-table-column label="活动投放量">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.putInCount }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="活动剩余量">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.remainCount }}
                    </el-form-item>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" @click="tab--">上一步</el-button>
              <el-button size="medium" @click="$router.go(-1)">取消</el-button>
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
import coupon from "@/components/Coupon";
import { formatImgUrl, uploadSuccess } from "@/utils";
import { mapGetters } from "vuex";

import { GetPunchInActivity, UpdatePunchInActivity } from "@/api/wy-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor,
    coupon
  },
  data() {
    return {
      formData: {
        id: 0,
        name: "",
        remarks: "",
        showStartTime: "",
        showEndTime: "",
        startTime: "",
        endTime: "",
        showTimeStr: "",
        distanceLimit: "",
        rank: "",
        expireAutomaticAudit: false,
        auditCutOffTime: "",
        picture: "",
        thumbnail: "",
        explain: "",
        isRewardBonus: false,
        rewardBonus: "",
        isRewardCoupon: false,
        couponRuleList: [],
        deleteCouponRuleList: [],
        isUpdateCoupon: false
      },
      tab: 1,
      modifyDialogVisible: false,
      modifyFormData: {
        title: "",
        type: 0,
        count: 0,
        index: null
      },
      rules: {
        image: [{ required: true, message: "请上传背景图", trigger: "blur" }],
        startTimeStr: [{ required: true, message: "请选择活动开始时间", trigger: "blur" }],
        endTimeStr: [{ required: true, message: "请选择活动结束时间", trigger: "blur" }],
        clearTimeStr: [{ required: true, message: "请选择积分清零时间", trigger: "blur" }]
      },
      showSelectCouponVisible: false,
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          "&platformsToShow=1&orgurl="
      }
    };
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getPunchInActivity();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getPunchInActivity() {
      var self = this;
      if (self.formData.id > 0) {
        GetPunchInActivity({ id: self.formData.id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                response.d.data.isUpdateCoupon = response.d.data.isRewardCoupon;
                response.d.data.deleteCouponRuleList = [];
                self.formData = response.d.data;
              } else {
                self.$message.error(response.d.msg);
              }
            } else {
              self.$message.error(response.e);
            }
          })
          .catch(() => {});
      }else{
         this.$message.error("参数异常");
      }
    },
        formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
  }
};
</script>

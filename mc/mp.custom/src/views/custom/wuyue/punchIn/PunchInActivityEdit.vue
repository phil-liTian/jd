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
            :rules="rules"
            :model="formData"
            label-width="180px"
            v-if="tab == 1"
          >
            <el-form-item
              label="活动名称："
              prop="name"
              class="wd-600"
              :rules="[{ required: true, message: '请填写活动名称', trigger: 'blur' }]"
            >
              <el-input v-model="formData.name" placeholder="请输入活动标题"></el-input>
            </el-form-item>
            <el-form-item label="备注：" prop="remarks" class="wd-600">
              <el-input
                v-model="formData.remarks"
                placeholder=""
              ></el-input>
            </el-form-item> 
            <el-form-item label="线下地址：" prop="offlineAddress" class="wd-600">
              <el-input
                v-model="formData.offlineAddress"
                placeholder=""
              ></el-input>
            </el-form-item>
            <el-form-item
              label="展示时间："
              prop="showStartTime"
              :rules="[{ required: true, message: '请选择展示时间', trigger: 'change' }]"
            >
              <custom-date-time
                ref="showTimeStr"
                v-model="formData"
                beginKey="showStartTime"
                endKey="showEndTime"
              ></custom-date-time>
            </el-form-item>
            <el-form-item
              label="有效期："
              prop="startTime"
              :rules="[{ required: true, message: '请选择有效期', trigger: 'change' }]"
            >
              <custom-date-time
                ref="startTimeStr"
                v-model="formData"
                beginKey="startTime"
                endKey="endTime"
              ></custom-date-time>
            </el-form-item>
            <el-form-item label="权重：" prop="rank" class="wd-600">
              <el-input v-model="formData.rank" placeholder="" type="Number"></el-input>
            </el-form-item>
            <el-form-item label="距离限制：" prop="distanceLimit" class="wd-600">
              <el-input
                v-model="formData.distanceLimit"
                placeholder="不填则代表不限制"
                style="width: 380px"
              ></el-input>
              KM内
            </el-form-item>
            <el-form-item label="超时未审核自动通过" prop="expireAutomaticAudit">
              <el-switch v-model="formData.expireAutomaticAudit"> </el-switch>
            </el-form-item>
            <el-form-item
              label="审核截止时间："
              prop="auditCutOffTime"
              v-if="formData.expireAutomaticAudit"
              :rules="[{ required: true, message: '请选择审核截止时间', trigger: 'blur' }]"
            >
              <el-date-picker
                v-model="formData.auditCutOffTime"
                type="datetime"
                placeholder="选择日期时间"
                value-format="yyyy-MM-dd HH:mm:ss"
              >
              </el-date-picker>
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
              ></quill-editor>
            </el-form-item> -->
            <el-form-item label="列表图：" prop="thumbnail"  :rules="[{ required: true, message: '请选择列表图', trigger: 'change' }]">
              <custom-upload
                :height="310"
                :width="686"
                :check="false"
                :ShowSty="{
                  width: 343,
                  height: 155
                }"
                fKey="thumbnail"
                v-model="formData"
              ></custom-upload>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >建议上传图片宽度尺寸为686PX*310PX的图片</span
              >
            </el-form-item>
            <el-form-item label="头图：" prop="picture"  :rules="[{ required: true, message: '请选择头图', trigger: 'change' }]">
              <custom-upload
                :height="750"
                :width="750"
                :check="false"
                :ShowSty="{
                  width: 375,
                  height: 375
                }"
                fKey="picture"
                v-model="formData"
              ></custom-upload>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >建议上传图片宽度尺寸为750PX*750PX的图片</span
              >
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="nextStep">下一步</el-button>
            </el-form-item>
          </el-form>
          <el-form v-if="tab == 2" ref="formData" :model="formData" label-width="180px">
            <el-form-item label="是否奖励积分" class="wd-600" prop="isRewardBonus">
              <el-switch v-model="formData.isRewardBonus"> </el-switch>
            </el-form-item>
            <el-form-item
              label="奖励积分"
              class="wd-600"
              v-if="formData.isRewardBonus"
              prop="rewardBonus"
              :rules="[{ required: true, message: '请填写积分', trigger: 'blur' }]"
            >
              <el-input v-model="formData.rewardBonus" placeholder="积分" type="Number"></el-input>
            </el-form-item>
            <el-form-item label="是否奖励券" class="wd-600" prop="isRewardCoupon">
              <el-switch v-model="formData.isRewardCoupon"> </el-switch>
            </el-form-item>
            <el-form-item
              label="预打卡数量"
              class="wd-600"
              prop="estimatePunchInCount"
               :rules="[{ required: true, message: '请填写预打卡数量', trigger: 'blur' }]"
              v-if="formData.isRewardCoupon && !formData.isUpdateCoupon"
            >
              <el-input
                v-model="formData.estimatePunchInCount"
                placeholder=""
                type="Number"
              ></el-input>
            </el-form-item>
            <el-form-item
              v-if="formData.isRewardCoupon && formData.isUpdateCoupon"
              label="预打卡数量"
              class="wd-600"
              prop="estimatePunchInCount"
            >
              <el-link type="primary" @click="showModify(1, 0)"
                >{{ formData.estimatePunchInCount }} &nbsp;&nbsp;<i class="el-icon-edit"></i
              ></el-link>
            </el-form-item>
            <el-form-item
              label="剩余预打卡数量"
              class="wd-600"
              prop="estimatePunchInCount"
              v-if="formData.isRewardCoupon && formData.isUpdateCoupon"
            >
              {{ formData.remainEstimatePunchInCount }}
            </el-form-item>
            <el-form-item
              label="券"
              v-if="formData.isRewardCoupon"
              :rules="[{ required: true, message: '请选择券', trigger: 'change' }]"
              prop="couponRuleList"
            >
              <el-button @click="selectCoupon()" type="primary">选择券</el-button>
            </el-form-item>
            <el-form-item label="" v-if="formData.isRewardCoupon">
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
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      v-if="row.putID <= 0"
                      :prop="'couponRuleList[' + $index + '].rewardCount'"
                      :rules="{ required: true, message: '请输入单次发放量', trigger: 'blur' }"
                      style="margin-bottom: 0px"
                    >
                      <el-input
                        v-model="row.rewardCount"
                        placeholder="请输入单次发放量"
                        style="width: 100px"
                        type="number"
                        @change="rewardCountChange($index)"
                      ></el-input>
                    </el-form-item>
                    <el-form-item style="margin-bottom: 0px" v-else>
                      <el-link type="primary" @click="showModify(2, $index)"
                        >{{ row.rewardCount }} &nbsp;&nbsp;<i class="el-icon-edit"></i
                      ></el-link>
                    </el-form-item>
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
                <el-table-column
                  prop="operation"
                  label="操作"
                  width="180"
                  fixed="right"
                  align="center"
                >
                  <template slot-scope="{ $index }">
                    <el-button type="text" size="small" @click="delCoupon($index)">删除</el-button>
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" @click="tab--">上一步</el-button>
              <el-button size="medium" type="primary" @click="submitForm()">保存</el-button>
              <el-button size="medium" @click="$router.go(-1)">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <el-dialog width="80%" title="选择券" :visible.sync="showSelectCouponVisible" append-to-body>
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="doSelectCoupon"> </coupon>
    </el-dialog>

    <el-dialog
      width="30%"
      title="修改预打卡数量"
      :visible.sync="modifyDialogVisible"
      append-to-body
    >
      <el-input-number v-model="modifyFormData.count"></el-input-number>
      <span slot="footer" class="dialog-footer">
        <el-button
          @click="
            modifyDialogVisible = false;
            formData.modifyEstimatePunchInCount = 0;
          "
          >取 消</el-button
        >
        <el-button type="primary" @click="doModify">确 定</el-button>
      </span>
    </el-dialog>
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
        isUpdateCoupon: false,
        offlineAddress:""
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
    showModify(type, index) {
      if (type != 1 && type != 2) {
        return;
      }
      this.modifyFormData = {
        title: type == 1 ? "调整预打卡数量" : "调整单次发放量",
        type: type,
        count: 0,
        index: index
      };
      this.modifyDialogVisible = true;
    },
    doModify() {
      if (!this.modifyFormData.count || this.modifyFormData.count == 0) {
        this.$message.error("请填写调整数量");
        return;
      }
      if (this.modifyFormData.type == 1) {
        var couponRuleList = JSON.parse(JSON.stringify(this.formData.couponRuleList));
        var message = "";
        couponRuleList.forEach(coupon => {
          var modifyPutInCount = this.modifyFormData.count * coupon.rewardCount;
          if (modifyPutInCount > coupon.storeOverCount) {
            message = `调整失败:[${coupon.name}]库存不够`;
            return;
          }
          coupon.remainCount = coupon.remainCount + modifyPutInCount;
          coupon.putInCount = coupon.putInCount + modifyPutInCount;
        });
        if (message) {
          this.$message.error(message);
          return;
        }
        this.formData.couponRuleList = couponRuleList;
        this.formData.remainEstimatePunchInCount =
          this.formData.remainEstimatePunchInCount + this.modifyFormData.count;
        this.formData.estimatePunchInCount =
          this.formData.estimatePunchInCount + this.modifyFormData.count;
        this.formData.modifyEstimatePunchInCount =
          this.formData.modifyEstimatePunchInCount + this.modifyFormData.count;
      } else if (this.modifyFormData.type == 2) {
        if (
          this.modifyFormData.index == null ||
          this.formData.couponRuleList.count <= this.modifyFormData.index
        ) {
          this.$message.error("参数异常");
          return;
        }
        var coupon = this.formData.couponRuleList[this.modifyFormData.index];
        if (coupon == null) {
          this.$message.error("参数异常");
          return;
        }
        var modifyPutInCount = this.modifyFormData.count * this.formData.remainEstimatePunchInCount;
        if (modifyPutInCount > coupon.storeOverCount) {
          this.$message.error("库存不够");
          return;
        }
        coupon.remainCount = coupon.remainCount + modifyPutInCount;
        coupon.putInCount = coupon.putInCount + modifyPutInCount;
        coupon.rewardCount = coupon.rewardCount + this.modifyFormData.count;
        coupon.modifyRewardCount = coupon.modifyRewardCount || 0;
        coupon.modifyRewardCount = coupon.modifyRewardCount + this.modifyFormData.count;
      } else {
        this.$message.error("参数异常");
        return;
      }
      this.modifyDialogVisible = false;
    },
    delCoupon(index) {
      var coupon = this.formData.couponRuleList[index];
      if (coupon != null) {
        this.formData.couponRuleList.splice(index, 1);
        if (coupon.putID && coupon.putID > 0) {
          coupon.isDel = true;
          this.formData.deleteCouponRuleList.push(coupon);
        }
      }
    },
    rewardModifyRewardCount(index) {
      var coupon = this.formData.couponRuleList[index];
      if (coupon != null) {
        var rewardCount = coupon.rewardCount + coupon.modifyRewardCount;
        var putInCount = rewardCount * this.formData.estimatePunchInCount;
        if (putInCount > coupon.storeOverCount) {
          this.$message.error("该券库存不够");
          coupon.modifyRewardCount = "";
          return;
        }
        coupon.rewardCount = rewardCount;
        coupon.putInCount = coupon.rewardCount * this.formData.estimatePunchInCount;
        coupon.remainCount = coupon.rewardCount * this.formData.estimatePunchInCount;
      }
    },
    rewardCountChange(index) {
      var coupon = this.formData.couponRuleList[index];
      if (coupon != null) {
        var putInCount = 0;
        if (this.formData.isUpdateCoupon) {
          var putInCount = coupon.rewardCount * this.formData.remainEstimatePunchInCount;
        } else {
          var putInCount = coupon.rewardCount * this.formData.estimatePunchInCount;
        }
        if (putInCount > coupon.storeOverCount) {
          this.$message.error("该券库存不够");
          coupon.rewardCount = "";
          return;
        }
        coupon.putInCount = putInCount;
        coupon.remainCount = putInCount;
      }
    },
    nextStep() {
      console.log(this.formData);
      this.$refs.baseFormData.validate(valid => {
        if (valid) {
          this.tab++;
        }
      });
    },
    doSelectCoupon(data) {
      if (!data || !data.returnItem) {
        this.$message.error("请选择券");
        return;
      }
      var couponInfo = data.returnItem;
      if (this.formData.couponRuleList.some(item => item.ruleID == couponInfo.ID)) {
        this.$message.error("该券已添加，请勿重复选择");
        return;
      }
      var delCouponIndex = this.formData.deleteCouponRuleList.findIndex(
        item => item.ruleID == couponInfo.ID
      );
      if (delCouponIndex > -1) {
        var coupon = this.formData.deleteCouponRuleList[delCouponIndex];
        coupon.isDel = false;
        var modifyPutInCount = 0;
        if (this.formData.modifyEstimatePunchInCount > 0) {
          modifyPutInCount =
            modifyPutInCount +
            this.formData.modifyEstimatePunchInCount *
              (coupon.rewardCount - (coupon.modifyRewardCount || 0));
        }
        if (coupon.modifyRewardCount && coupon.modifyRewardCount > 0) {
          modifyPutInCount =
            modifyPutInCount + this.formData.remainEstimatePunchInCount * coupon.modifyRewardCount;
        }
        if (modifyPutInCount > coupon.storeOverCount) {
          message = `库存不够`;
          return;
        }
        coupon.remainCount = coupon.metaRemainCount + modifyPutInCount;
        coupon.putInCount = coupon.metaPutInCount + modifyPutInCount;
        this.formData.couponRuleList.push(coupon);
        this.formData.deleteCouponRuleList.splice(delCouponIndex, 1);
        this.showSelectCouponVisible = false;
        return;
      }
      if (this.formData.isUpdateCoupon) {
        if (couponInfo.StoreOverCount < this.formData.remainEstimatePunchInCount) {
          this.$message.error("该券库存不够");
        }
      } else {
        if (couponInfo.StoreOverCount < this.formData.estimatePunchInCount) {
          this.$message.error("该券库存不够");
          return;
        }
      }
      this.formData.couponRuleList.push({
        putID: 0,
        ruleID: couponInfo.ID, //券模板ID
        name: couponInfo.Name,
        storeCount: couponInfo.StoreCount,
        storeOverCount: couponInfo.StoreOverCount,
        type: couponInfo.Type,
        typeName: couponInfo.TypeName,
        putInCount: "",
        remainCount: "",
        rewardCount: "",
        isDel: false
      });
      console.log("整理券信息：", this.editCouponInfo);
      this.showSelectCouponVisible = false;
    },
    selectCoupon() {
      if (!this.formData.estimatePunchInCount || this.formData.estimatePunchInCount <= 0) {
        this.$message.error("请选输入预打卡数量");
        return;
      }
      this.showSelectCouponVisible = true;
    },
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
      }
    },
    addBonusBand() {
      // var mall = this.form.MallList[index];
      this.formData.bonusBandList.push({ identifier: "", minBonus: "", maxBonus: "" });
    },
    delBonusBand(index) {
      this.formData.bonusBandList.splice(index, 1);
    },
    checkArrayObjectValueRepeat(dataArr, key, keyCN, checkVoid = false) {
      let arr = [];
      let check = "";
      dataArr.some(item => {
        if (arr.includes(item[key])) return (check = `${keyCN}${item[key]}不能重复`);
        arr.push(item[key]);
        return false;
      });
      return check;
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        debugger;
        if (valid) {
          this.formData.mallId = this.mallId;
          var formData={...this.formData};
          formData.couponRuleList=this.formData.couponRuleList.concat(this.formData.deleteCouponRuleList)
          if(formData.id&&formData.id>0&&!formData.isUpdateCoupon&&formData.isRewardCoupon){
             formData.modifyEstimatePunchInCount=formData.estimatePunchInCount
          }
          UpdatePunchInActivity(formData).then(res => {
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

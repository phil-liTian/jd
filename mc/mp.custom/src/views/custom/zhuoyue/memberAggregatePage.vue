<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ "查询" }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" :model="formData" label-width="0px">
            <el-form-item label="" prop="">
              <el-button type="primary" @click="gotoPage(15)">新增会员</el-button>
            </el-form-item>
            <el-form-item label="" prop="" class="wd-600">
              <el-input placeholder="" v-model="formData.KeyWord" class="input-with-select">
                <el-select v-model="formData.Type" slot="prepend" placeholder="请选择">
                  <el-option label="手机号" :value="1"></el-option>
                  <el-option label="会员卡号" :value="2"></el-option>
                </el-select>
                <el-button slot="append" icon="el-icon-search" @click="search"></el-button>
                <!-- <el-button size="medium" type="primary" @click="submitForm" slot="append" style="    color: #FFF;
    background-color: #409EFF;
    border-color: #409EFF;padding-left: 20px;">保存</el-button> -->
              </el-input>
            </el-form-item>
          </el-form>
          <el-form ref="memberData" :model="memberData" label-width="90px" v-if="isShow">
            <el-row :gutter="24">
              <el-col :span="12">
                <span style="color: #666666; font-size: 20px">会员信息</span>
                <el-divider></el-divider>
                <el-row :gutter="24">
                  <el-col :span="12" style="max-width: 260px">
                    <el-form-item prop="UserName" label="姓名：">
                      {{ memberData.UserName }}
                    </el-form-item>
                    <el-form-item prop="NickName" label="昵称：">
                      {{ memberData.NickName }}
                    </el-form-item>
                    <el-form-item prop="Gender" label="性别：">
                      {{ memberData.Gender }}
                    </el-form-item>
                    <el-form-item prop="Age" label="年龄：">
                      {{ memberData.Age }}
                    </el-form-item>
                    <el-form-item prop="Mobile" label="手机号码：">
                      {{
                        memberData.Mobile
                          ? memberData.Mobile.replace(/(\d{3})\d{4}(\d{4})/, "$1****$2")
                          : ""
                      }}
                    </el-form-item>
                    <el-form-item prop="Birthday" label="出生日期：">
                      {{
                        memberData.Birthday ? $moment(memberData.Birthday).format("YYYY-MM-DD") : ""
                      }}
                    </el-form-item>
                    <el-form-item prop="CredentialsType" label="证件类型：">
                      {{ memberData.CredentialsType }}
                    </el-form-item>
                    <el-form-item prop="Credentials" label="证件号码：">
                      {{ memberData.Credentials }}
                    </el-form-item>
                    <el-form-item prop="Email" label="电子邮箱：">
                      {{ memberData.Email }}
                    </el-form-item>
                    <el-form-item prop="CarNO" label="车牌号：">
                      {{ memberData.CarNO }}
                    </el-form-item>
                  </el-col>
                  <el-col :span="12" style="min-width: 340px">
                    <el-form-item prop="CardNo" label="会员卡号：" label-width="180px">
                      {{ memberData.CardNo }}
                    </el-form-item>
                    <el-form-item prop="UserId" label="用户ID：" label-width="180px">
                      {{ memberData.UserId }}
                    </el-form-item>
                    <el-form-item prop="ApplyTime" label="开卡日期：" label-width="180px">
                      {{ memberData.CardStatus ? memberData.ApplyTime : "" }}
                    </el-form-item>
                    <el-form-item prop="SourceMallName" label="注册项目：" label-width="180px">
                      {{ memberData.SourceMallName }}
                    </el-form-item>
                    <el-form-item prop="CardTitle" label="会员等级：" label-width="180px">
                      {{ memberData.CardTitle }}
                    </el-form-item>
                    <el-form-item prop="Bonus" label="会员积分：" label-width="180px">
                      {{ memberData.Bonus }}{{ memberData.Bonus ? "分" : "" }}
                    </el-form-item>
                    <el-form-item prop="CardStatus" label="卡状态：" label-width="180px">
                      {{ memberData.CardStatus ? "正常" : "冻结" }}
                    </el-form-item>
                    <el-form-item prop="" label="最近一次卡等级变更时间：" label-width="180px">
                      {{
                        memberData.LastGradeTime
                          ? $moment(memberData.LastGradeTime).format("YYYY-MM-DD")
                          : ""
                      }}
                    </el-form-item>
                    <el-form-item prop="" label="最近一次消费时间：" label-width="180px">
                      {{
                        memberData.LastConsumeTime
                          ? $moment(memberData.LastConsumeTime).format("YYYY-MM-DD")
                          : ""
                      }}
                    </el-form-item>
                    <el-form-item prop="" label="最近一次消费项目：" label-width="180px">
                      {{ memberData.LastConsumeMallName }}
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-form-item prop="Address" label="住址：">
                  {{ memberData.Address }}
                </el-form-item>

                <el-form-item prop="Remarks" label="备注：" style="margin-bottom: 24px">
                  <div style="line-height: normal">
                    <!-- <span
                      style="color: #d2d2d2; cursor: pointer; display: inline-block"
                      @click="saveRemarks"
                      v-if="isEditRemarks"
                      >点击保存备注</span
                    > -->
                    <i
                      class="el-icon-edit"
                      v-if="isEditRemarks"
                      @click="saveRemarks"
                      style="color: #409eff; cursor: pointer"
                      >点击保存备注</i
                    >
                    <i
                      class="el-icon-delete"
                      v-if="isEditRemarks"
                      @click="isEditRemarks = false"
                      style="color: #409eff; float: right; cursor: pointer"
                      >取消编辑备注</i
                    >
                    <!-- <span
                      style="color: #d2d2d2; cursor: pointer; display: inline-block; float: right"
                      @click="isEditRemarks = false"
                      v-if="isEditRemarks"
                      >取消编辑备注</span
                    > -->
                    <i
                      class="el-icon-edit"
                      v-if="!isEditRemarks"
                      @click="showEditRemarks"
                      style="color: #409eff; cursor: pointer"
                      >点击编辑备注</i
                    >
                    <!-- <span
                      style="color: #d2d2d2; cursor: pointer; display: inline-block"
                      @click="showEditRemarks"
                      v-if="!isEditRemarks"
                      >点击编辑备注</span
                    > -->
                    <el-divider style="margin: 0px" class="el-remarks-divider"></el-divider>
                  </div>
                  <el-input
                    v-if="isEditRemarks"
                    type="textarea"
                    :rows="3"
                    placeholder="人工备注使用，系统不对此内容进行BI取数，分析使用。此处内容可反复修订，不限定字数"
                    v-model="memberData.Remarks"
                  >
                  </el-input>
                  <span v-else>{{ memberData.MemberRemarks || "无" }}</span>
                </el-form-item>
                <el-form-item prop="" label="跳转链接：" class="custom_link">
                  <el-button type="primary" style="margin-left: 10px" @click="gotoPage(1)"
                    >客服台积分</el-button
                  >
                  <el-button type="primary" @click="gotoPage(2)">积分变更记录</el-button>
                  <el-button type="primary" @click="gotoPage(3)">消费积分记录</el-button>
                  <el-button type="primary" @click="gotoPage(4)">异常积分审核</el-button>
                  <el-button type="primary" @click="gotoPage(5)">升降级记录</el-button>
                  <el-button type="primary" @click="gotoPage(6)">退货退积分记录</el-button>
                  <el-button type="primary" @click="gotoPage(7)">券明细</el-button>
                  <el-button type="primary" @click="gotoPage(8)">券核销</el-button>
                  <el-button type="primary" @click="gotoPage(9)">券转赠记录</el-button>
                  <el-button type="primary" @click="gotoPage(10)">会员消费记录</el-button>
                  <el-button type="primary" @click="gotoPage(11)">客服台兑礼</el-button>
                  <el-button type="primary" @click="gotoPage(12)">团购订单</el-button>
                  <el-button type="primary" @click="gotoPage(13)">团购退单</el-button>
                  <el-button type="primary" @click="gotoPage(14)">活动订单列表</el-button>
                  <el-button type="primary" @click="gotoPage(16)">更换手机号</el-button>
                  <el-button type="primary" @click="gotoPage(17)">手机号变更记录</el-button>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <span style="color: #666666; font-size: 20px" v-if="memberData.CardStatus"
                  >积分信息</span
                >
                <el-divider v-if="memberData.CardStatus"></el-divider>
                <el-row :gutter="24" v-if="memberData.CardStatus" style="margin-bottom: 20px">
                  <el-col :span="12">
                    <el-form-item
                      v-if="memberCardConfigData && memberCardConfigData.length > 0"
                      label-width="0"
                    >
                      <span style="font-weight: bold">当前等级:</span>
                      <el-row :gutter="24">
                        <el-col
                          v-for="memberData in memberCardConfigData"
                          :key="memberData.ID"
                          :span="24 / memberCardConfigData.length"
                          :style="
                            memberData.isSelect
                              ? 'color:#f2a32a;text-align: center;'
                              : 'text-align: center;'
                          "
                          >{{ memberData.Title }}</el-col
                        >
                      </el-row>
                      <el-progress
                        :percentage="memberPercentage"
                        :show-text="false"
                        :color="percentageColor"
                      ></el-progress>
                    </el-form-item>
                    <el-form-item label-width="0" v-if="mallCardPreDeDetail">
                      <el-row :gutter="24">
                        <el-col :span="20">
                          <span style="font-weight: bold">保级条件：</span>
                          <span
                            >再消费{{
                              mallCardPreDeDetail.ConditionValue -
                              mallCardPreDeDetail.MallCardConditionValue
                            }}元</span
                          ></el-col
                        >
                        <el-col :span="4" style="text-align: right">{{
                          mallCardPreDeDetail.ConditionValue
                        }}</el-col>
                      </el-row>
                      <el-progress
                        :percentage="
                          (mallCardPreDeDetail.MallCardConditionValue /
                            mallCardPreDeDetail.ConditionValue) *
                          100
                        "
                        :show-text="false"
                        :color="percentageColor"
                      ></el-progress>
                    </el-form-item>
                    <el-form-item label-width="0" v-if="expiredData">
                      <el-row :gutter="24">
                        <el-col :span="20">
                          <span style="font-weight: bold">积分清理：</span>
                          <span v-if="expiredData"
                            >{{ expiredData.Bonus }}积分将于{{
                              $moment(expiredData.ClearTime).format("YYYY-MM-DD")
                            }}清理</span
                          ></el-col
                        >
                        <el-col :span="4" style="text-align: right"> {{ memberData.Bonus }}</el-col>
                      </el-row>
                      <el-progress
                        :percentage="bonusPercentage"
                        :show-text="false"
                        :color="percentageColor"
                      ></el-progress>
                    </el-form-item>
                  </el-col>
                  <el-col :span="12">
                    <el-form-item
                      label-width="0"
                      v-if="gradeConditionList && gradeConditionList.length > 0"
                    >
                      <el-form-item
                        label-width="0"
                        v-for="gradeConditionItem in gradeConditionList"
                        :key="gradeConditionItem.index"
                      >
                        <span style="font-weight: bold" v-if="gradeConditionItem.index == 0"
                          >升级条件:</span
                        >
                        <el-row :gutter="24">
                          <el-col :span="20">
                            <span>{{ gradeConditionItem.ConditionTitle }}：</span>
                            <span v-if="gradeConditionItem.UpGradeCondition == 1"
                              >再消费{{ gradeConditionItem.ConditionValue }}元</span
                            >
                            <span v-if="gradeConditionItem.BonusGreater == 2"
                              >再积分{{ gradeConditionItem.ConditionValue }}</span
                            >
                            <span v-if="gradeConditionItem.BonusGreater == 3"
                              >再消费积分{{ gradeConditionItem.ConditionValue }}</span
                            >
                          </el-col>
                          <el-col :span="4" style="text-align: right">
                            {{ gradeConditionItem.ConditionSumValue }}</el-col
                          >
                        </el-row>
                        <el-progress
                          :percentage="gradeConditionItem.ProgressRate"
                          :show-text="false"
                          :color="percentageColor"
                        ></el-progress>
                      </el-form-item>
                    </el-form-item>
                  </el-col>
                </el-row>
                <span style="color: #666666; display: inline-block; font-size: 20px">标签管理</span>
                <el-divider></el-divider>
                <el-form-item label-width="0">
                  <span style="font-weight: bold; display: block">项目级别标签:</span>
                  <div v-if="!mallUserTags || mallUserTags.length <= 0">无</div>
                  <div v-for="(item, index) in mallUserTags" :key="index" v-else>
                    <span style="display: block">{{ item.category }}</span>
                    <el-divider></el-divider>
                    <!-- <el-form-item
                      :label="`${subItem.group}：`"
                      v-for="(subItem, subIndex) in item.groupTags"
                      :key="subIndex"
                    > -->
                      <el-tooltip
                        class="item"
                        effect="dark"
                        :content="tagInfo.tag_name"
                        placement="top-start"
                        v-for="(tagInfo, tagIndex) in item.tags"
                        :key="tagIndex"
                      >
                        <el-tag type="info" class="el-custom-tag">{{ tagInfo.tag_name }}</el-tag>
                      </el-tooltip>
                    <!-- </el-form-item> -->
                  </div>
                </el-form-item>
                <el-form-item label-width="0">
                  <span style="font-weight: bold; display: block">集团级别标签:</span>
                  <div v-if="!groupUserTags || groupUserTags.length <= 0">无</div>
                  <div v-for="(item, index) in groupUserTags" :key="index" v-else>
                    <span style="display: block">{{ item.category }}</span>
                    <el-divider></el-divider>
                    <!-- <el-form-item
                      :label="`${subItem.group}：`"
                      v-for="(subItem, subIndex) in item.groupTags"
                      :key="subIndex"
                    > -->
                      <el-tooltip
                        class="item"
                        effect="dark"
                        :content="tagInfo.tag_name"
                        placement="top-start"
                        v-for="(tagInfo, tagIndex) in item.tags"
                        :key="tagIndex"
                      >
                        <el-tag type="info" class="el-custom-tag">{{ tagInfo.tag_name }}</el-tag>
                      </el-tooltip>
                    <!-- </el-form-item> -->
                  </div>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
          <el-empty :description="message" v-else></el-empty>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import {
  getUserAndMallCard,
  getUserExpiredBouns,
  getMallCardUpCondition,
  getMallCardPreDeCondition,
  getUserTags,
  updateMemberExt
} from "@/api/zhuoyue-api";
import { MemberCardConfig } from "@/api/common";

export default {
  components: {},
  data() {
    return {
      formData: {
        KeyWord: "",
        Type: 1
      },
      memberData: {
        //用户信息
        UserName: "",
        NickName: "",
        Gender: "",
        Age: "",
        Mobile: "",
        Birthday: "",
        Education: "",
        Credentials: "",
        Email: "",
        CarNO: "",
        Address: "",
        //会员信息
        CardNo: "",
        UserId: "",
        ApplyTime: "",
        SourceMallName: "",
        CardTitle: "",
        Bonus: ""
      },
      isShow: false,
      message: "",
      memberCardConfigData: [],
      memberPercentage: 0,
      percentageColor: "#feb25c",
      expiredData: null,
      bonusPercentage: 0,
      gradeConditionList: [],
      mallCardPreDeDetail: null,
      mallUserTags: [],
      groupUserTags: [],
      isEditRemarks: false
    };
  },
  mounted() {
    this.getMemberCardConfig();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    saveRemarks() {
      updateMemberExt({ Id: this.memberData.UserId, Remarks: this.memberData.Remarks }).then(
        res => {
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              this.memberData.MemberRemarks = this.memberData.Remarks;
              this.isEditRemarks = false;
            } else {
              this.$message.error(res.d.msg || "网络异常，请稍后再试");
            }
          } else {
            this.$message.error(res.e || "网络异常，请稍后再试");
          }
        }
      );
    },
    showEditRemarks() {
      this.isEditRemarks = true;
      this.memberData.Remarks = this.memberData.MemberRemarks;
    },
    search() {
      if (!this.formData.KeyWord) {
        this.$message.error(`请输入${this.formData.Type == 1 ? "手机号" : "会员卡号"}`);
        return;
      }
      const loading = this.$loading({
        lock: true,
        text: "Loading",
        spinner: "el-icon-loading",
        background: "rgba(0, 0, 0, 0.7)"
      });
      this.memberData = null;
      this.isShow = false;
      this.mallUserTags = [];
      this.groupUserTags = [];
      this.memberPercentage = 0;
      this.expiredData = null;
      this.bonusPercentage = 0;
      this.gradeConditionList = [];
      this.mallCardPreDeDetail = null;
      getUserAndMallCard({ ...this.formData })
        .then(res => {
          loading.close();
          if (res.m == 1) {
            if (res.d.bizCode == 1) {
              res.d.data.Remarks = res.d.data.MemberRemarks;
              this.memberData = _.cloneDeep(res.d.data);
              //计算卡等级
              var memberCardConfigData = this.memberCardConfigData;

              memberCardConfigData.forEach((res, index) => {
                if (res.ID == this.memberData.CardTypeID) {
                  res.isSelect = true;
                  this.memberPercentage = ((index + 1) / memberCardConfigData.length) * 100;
                } else {
                  res.isSelect = false;
                }
              });
              this.memberCardConfigData = memberCardConfigData;
              this.isShow = true;
              if (this.memberData.CardStatus) {
                this.getUserExpiredBouns(this.memberData.UserId);
                this.getMallCardUpCondition(this.memberData.UserId);
                this.getMallCardPreDeCondition(this.memberData.UserId);
              }

              this.getUserTags(this.memberData.UserId, false);
              this.getUserTags(this.memberData.UserId, true);
            } else {
              this.$message.error(res.d.msg || "网络异常，请稍后重试");
              this.message = res.d.msg || "网络异常，请稍后重试";
              this.isShow = false;
            }
          } else {
            this.$message.error(res.e || "网络异常，请稍后重试");
            this.message = res.e || "网络异常，请稍后重试";
            this.isShow = false;
          }
        })
        .catch(res => {
          loading.close();
        });
    },
    getMemberCardConfig() {
      MemberCardConfig({}).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.memberCardConfigData = res.d.data.sort((a, b) => {
            return a.CardLevel - b.CardLevel;
          });
        }
      });
    },
    getUserExpiredBouns(userId) {
      getUserExpiredBouns({ Id: userId }).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.expiredData = res.d.data;
          this.bonusPercentage = this.memberData.Bonus
            ? this.expiredData.Bonus / this.memberData.Bonus
            : 0;
        }
      });
    },
    getMallCardUpCondition(userId) {
      getMallCardUpCondition({ Id: userId }).then(res => {
        if (
          res.m == 1 &&
          res.d &&
          res.d.bizCode == 1 &&
          res.d.data &&
          res.d.data.GradeConditionList
        ) {
          var gradeCondition = res.d.data.GradeConditionList;
          gradeCondition.forEach((item, index) => {
            var conditionTitle = "";
            switch (item.UpGradeTimeCondition) {
              case 1:
                if (item.UpGradeCondition == 2) {
                  conditionTitle = "累计积分";
                } else if (item.UpGradeCondition == 1) {
                  conditionTitle = "累计消费";
                } else if (item.UpGradeCondition == 3) {
                  conditionTitle = "累计消费积分";
                }
                break;
              case 3:
                if (item.UpGradeCondition == 2) {
                  conditionTitle = "当日积分";
                } else if (item.UpGradeCondition == 1) {
                  conditionTitle = "当日消费";
                } else if (item.UpGradeCondition == 3) {
                  conditionTitle = "当日消费积分";
                }
                break;
              case 4:
                if (item.UpGradeCondition == 2) {
                  conditionTitle = "月积分";
                } else if (item.UpGradeCondition == 1) {
                  conditionTitle = "月消费";
                } else if (item.UpGradeCondition == 3) {
                  conditionTitle = "月消费积分";
                }
                break;
              case 7:
                if (item.UpGradeCondition == 2) {
                  conditionTitle = `年积分`;
                } else if (item.UpGradeCondition == 1) {
                  conditionTitle = `年消费`;
                } else if (item.UpGradeCondition == 3) {
                  conditionTitle = `年消费积分`;
                }
                break;
              case 5:
                if (item.UpGradeCondition == 2) {
                  conditionTitle = "本财年积分";
                } else if (item.UpGradeCondition == 1) {
                  conditionTitle = "本财年消费";
                } else if (item.UpGradeCondition == 3) {
                  conditionTitle = "本财年消费积分";
                }
                break;
              case 11:
                if (item.UpGradeCondition == 2) {
                  conditionTitle = "连续三个月积分";
                } else if (item.UpGradeCondition == 1) {
                  conditionTitle = "连续三个月消费";
                } else if (item.UpGradeCondition == 3) {
                  conditionTitle = "连续三个月消费积分";
                }
                break;
              case 9:
                if (item.UpGradeCondition == 2) {
                  conditionTitle = "最近90天积分";
                } else if (item.UpGradeCondition == 1) {
                  conditionTitle = "最近90天消费";
                } else if (item.UpGradeCondition == 3) {
                  conditionTitle = "最近90天消费积分";
                }
                break;
              case 8:
                if (item.UpGradeCondition == 2) {
                  conditionTitle = "最近30天积分";
                } else if (item.UpGradeCondition == 1) {
                  conditionTitle = "最近30天消费";
                } else if (item.UpGradeCondition == 3) {
                  conditionTitle = "最近30天消费积分";
                }
                break;
              case 2:
                if (item.UpGradeCondition == 2) {
                  conditionTitle = "最近一年积分";
                } else if (item.UpGradeCondition == 1) {
                  conditionTitle = "最近一年消费";
                } else if (item.UpGradeCondition == 3) {
                  conditionTitle = "最近一年消费积分";
                }
                break;
              case 6:
                if (item.UpGradeCondition == 2) {
                  conditionTitle = `办卡之日起${item.GradeYearCondition}内积分`;
                } else if (item.UpGradeCondition == 1) {
                  conditionTitle = `办卡之日起${item.GradeYearCondition}内消费`;
                } else if (item.UpGradeCondition == 3) {
                  conditionTitle = `办卡之日起${item.GradeYearCondition}内消费积分`;
                }
                break;
            }
            item.ConditionTitle = conditionTitle;
            item.index = index;
          });
          this.gradeConditionList = gradeCondition;
        }
      });
    },
    getMallCardPreDeCondition(userId) {
      getMallCardPreDeCondition({ Id: userId }).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.mallCardPreDeDetail = res.d.data;
        }
      });
    },
    gotoPage(code) {
      if (code == 1) {
        window.open(
          `https://user.${process.env.VUE_APP_COOKIE_DOMAIN}/Pos/CsTicketBonusEdit?mallID=${this.mallId}&groupID=5&cardno=${this.memberData.CardNo}`
        );
      } else if (code == 2) {
        // https://crm.mp.mallcoo.cn/Bonus/UserHistoryList?mallID=12039&groupID=5
         //crm3.0
         //https://crm.mp.mallcoo.cn/a/crm3/point/changeloglist?projectId=11960&groupID=5
        window.open(
          `https://crm.${process.env.VUE_APP_COOKIE_DOMAIN}/a/crm3/point/changeloglist?projectId=${this.mallId}&groupID=5&cardno=${this.memberData.CardNo}`
        );
      } else if (code == 3) {
        // https://crm.mp-t.mallcoo.cn/Consume/UserConsumeAdd?mallID=10307&groupID=5
        //crm3.0
        //https://crm.mp.mallcoo.cn/a/crm3/point/consumeloglist?projectId=11960&groupID=5
        window.open(
          `https://crm.${process.env.VUE_APP_COOKIE_DOMAIN}/a/crm3/point/consumeloglist?projectId=${this.mallId}&groupID=5&cardno=${this.memberData.CardNo}`
        );
      } else if (code == 4) {
        //crm3.0
       // https://crm.mp.mallcoo.cn/a/crm3/point/abnormallist?projectId=11960&groupID=5&cardno=20230000603550
        window.open(
          `https://crm.${process.env.VUE_APP_COOKIE_DOMAIN}/a/crm3/point/abnormallist?projectId=${this.mallId}&groupID=5&cardno=${this.memberData.CardNo}`
        );
      } else if (code == 5) {
        //https://crm.mp.mallcoo.cn/a/crm3/member/log?projectId=11960&groupID=5
        window.open(
          `https://crm.${process.env.VUE_APP_COOKIE_DOMAIN}/a/crm3/member/log?projectId=${this.mallId}&groupID=5&cardno=${this.memberData.CardNo}`
        );
      } else if (code == 6) {
        window.open(
          `https://user.${process.env.VUE_APP_COOKIE_DOMAIN}/Bonus/ReturnBonusHistoryList?mallID=${this.mallId}&groupID=5&cardno=${this.memberData.CardNo}`
        );
      } else if (code == 7) {
        window.open(
          `https://coupon.${process.env.VUE_APP_COOKIE_DOMAIN}/CardVoucher/VoucherDetailsList?mallID=${this.mallId}&groupID=1&uid=${this.memberData.UserId}`
        );
      } else if (code == 8) {
        window.open(
          `https://coupon.${process.env.VUE_APP_COOKIE_DOMAIN}/CardVoucher/CardVoucherVerification?mallID=${this.mallId}&groupID=1&uid=${this.memberData.UserId}`
        );
      } else if (code == 9) {
        window.open(
          `https://coupon.${process.env.VUE_APP_COOKIE_DOMAIN}/CouponDonation/List?mallID=${this.mallId}&groupID=1&uid=${this.memberData.UserId}`
        );
      } else if (code == 10) {
        //https://crm.mp.mallcoo.cn/a/crm3/point/consumeloglist?projectId=11960&groupID=5
        window.open(
          `https://crm.${process.env.VUE_APP_COOKIE_DOMAIN}/a/crm3/point/consumeloglist?projectId=${this.mallId}&groupID=5&cardno=${this.memberData.CardNo}`
        );
      } else if (code == 11) {
        window.open(
          `https://gift.${process.env.VUE_APP_COOKIE_DOMAIN}/Gift/GiftExchange/List?mallID=${this.mallId}&groupID=3`
        );
      } else if (code == 12) {
        window.open(
          `https://tuan.${process.env.VUE_APP_COOKIE_DOMAIN}/Order/OrderList?mallID=${this.mallId}&groupID=3&mobile=${this.memberData.Mobile}`
        );
      } else if (code == 13) {
        window.open(
          `https://tuan.${process.env.VUE_APP_COOKIE_DOMAIN}/Order/RefundOrderList?mallID=${this.mallId}&groupID=3&mobile=${this.memberData.Mobile}`
        );
      } else if (code == 14) {
        window.open(
          `https://${process.env.VUE_APP_COOKIE_DOMAIN}/Activity/OrderList/?mallID=${this.mallId}&groupID=1&mobile=${this.memberData.Mobile}`
        );
      } else if (code == 15) {
        window.open(
          `https://user.${process.env.VUE_APP_COOKIE_DOMAIN}/Member/MallMemberEdit?mallID=${this.mallId}&groupID=5`
        );
      } else if (code == 16) {
        window.open(
          `https://user.${process.env.VUE_APP_COOKIE_DOMAIN}/Member/ChangeMobileHistory?userid=${this.memberData.UserId}&mallID=${this.mallId}&layout=1&groupID=5`
        );
      } else if (code == 17) {
        window.open(
          `https://user.${process.env.VUE_APP_COOKIE_DOMAIN}/Member/ChangeMobileHistoryListView?userid=${this.memberData.UserId}&mallID=${this.mallId}&groupID=5`
        );
      }
    },
    getUserTags(userId, isGroup) {
      getUserTags({ Id: userId, group: isGroup }).then(res => {
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          var tagResult = [];
          var mallTagCategory = [
            "粉丝信息",
            "会员消费",
            "会员消费（高化）",
            "团购购买",
            "异常积分",
            "客群圈定",
            "第三方标签",
            "自定义标签"
          ];
          var groupUserCategory = ["基础属性", "RFM模型标签", "会员生命周期类", "自定义标签"];
          if (res.d.data) {
            res.d.data.forEach(item => {
              var groupKey = item.tag_category;
              if (isGroup) {
                //集团
                if(!groupUserCategory.some(categoryItem=>categoryItem==groupKey)){
                    return
                }
              } else {
                if(!mallTagCategory.some(categoryItem=>categoryItem==groupKey)){
                    return
                }
              }
              var groupItem = tagResult.find(x => x.category == groupKey); // 根据需要的分组条件获取分组键
              if (!groupItem) {
                groupItem = {
                  category: groupKey,
                  tags: []
                };
                tagResult.push(groupItem);
              }
              groupItem.tags.push(item);
            });
          }
          // if (tagResult.length > 0) {
          //   tagResult = tagResult.map(item => {
          //     var tags = item.tags;
          //     var groupTags = [];
          //     tags.forEach(item => {
          //       var groupKey = item.tag_group;
          //       var groupItem = groupTags.find(x => x.group == groupKey); // 根据需要的分组条件获取分组键
          //       if (!groupItem) {
          //         groupItem = {
          //           group: groupKey,
          //           tags: []
          //         };
          //         groupTags.push(groupItem);
          //       }
          //       groupItem.tags.push(item);
          //     });
          //     item.groupTags = groupTags;
          //     return item;
          //   });
          // }
          if (isGroup) {
            //集团
            this.groupUserTags = tagResult;
          } else {
            this.mallUserTags = tagResult;
          }
        }
      });
    }
  }
};
</script>
<style scoped>
.input-with-select /deep/ .el-select .el-input {
  width: 130px !important;
}

.input-with-select .el-input-group__prepend {
  background-color: #fff;
}

.el-divider--horizontal {
  margin: 0 0 24px 0;
}

.el-divider {
  background-color: #eeeeee;
}

.custom_link /deep/ .el-button {
  width: 116px;
  margin-top: 10px;
}

.card-tab /deep/ .el-tabs__nav-wrap::after {
  height: 0px;
}

.card-tab /deep/ .el-tabs__header {
  margin: 0px;
}

.card-tab /deep/ .el-tabs__content {
  padding: 0px 0px;
}

.el-remarks-divider {
  margin: 0px;
}

.el-custom-tag {
  margin-right: 10px;
  width: 100px;
  text-overflow: ellipsis;
  overflow: hidden;
  white-space: nowrap;
  padding-left: 15px;
  padding-right: 15px;
  border-radius: 50px;
  text-align: center;
}
</style>
  
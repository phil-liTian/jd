<template>
  <div class="app-container">
    <div class="mmp-m-main pg-box">
      <page-head :name="`积分管理 - ${name}`" :link="-1" />
      <div class="m-tabs">
        <div class="set-main">
          <el-form ref="formData" :model="formData" size="large" label-width="200px" :rules="rules">
            <el-row>
              <el-col :span="24">
                <div class="title secondlevel-title">
                  <strong>会员信息</strong>
                </div>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="16">
                <el-form-item label="消费项目">
                  <span>{{ formData.consumeProject }}</span>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item
                  ref="account"
                  prop="account"
                  label="会员手机号/会员卡号"
                  :class="{ 'is-error': showErr }"
                >
                  <div style="position: relative">
                    <el-input
                      v-model="formData.account"
                      placeholder="请输入"
                      maxlength="20"
                      @blur="getMessage"
                    />
                    <div v-if="showErr" class="el-form-item__error">未找到会员信息</div>
                  </div>
                  <div v-show="showMsg" class="info">
                    <div v-for="(item, index) in infos" :key="index" class="items">
                      <span class="lab">{{ item.label }}:</span>
                      <span class="val">{{ item.value }}</span>
                    </div>
                  </div>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <div class="title secondlevel-title">
                  <strong>积分信息</strong>
                </div>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item prop="changeType" label="调整积分值">
                  <div class="inner-flex-box">
                    <el-select v-model="formData.changeType" style="width: 160px">
                      <el-option
                        v-for="(item, index) in options"
                        :key="index"
                        :value="item.value"
                        :label="item.label"
                      />
                    </el-select>
                    <div class="with-after">
                      <el-input
                        v-model="formData.bonusValue"
                        placeholder="请输入"
                        maxlength="9"
                        style="width: 100%"
                      />
                    </div>
                  </div>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item prop="bonusScene" label="积分场景">
                  <div class="inner-flex-box">
                    <el-select v-model="formData.bonusScene" style="width: 160px;width: 100%">
                      <el-option
                        v-for="(item, index) in bonusScenes"
                        :key="index"
                        :value="item.value"
                        :label="item.label"
                      />
                    </el-select>
                  </div>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item prop="time" label="积分时间">
                  <el-date-picker
                    v-model="formData.time"
                    style="width: 100%"
                    type="datetime"
                    :picker-options="pickerOptions"
                    placeholder="选择日期时间"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <div class="title secondlevel-title">
                  <strong>其他</strong>
                </div>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item prop="remark" label="备注">
                  <el-input
                    v-model="formData.remark"
                    type="textarea"
                    placeholder="请输入"
                    maxlength="150"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <div class="title" />
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="24">
                <el-form-item prop label>
                  <el-button size="large" type="primary" :loading="loading" @click="submitHandle"
                    >提 交</el-button
                  >
                  <el-button size="large" v-if="showCancel" @click="$router.go(-1)">取 消</el-button>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getProjecDetail, getMessageByMember, changeBonus } from "@/api/memberpool";
import { getDictionaryCode } from "@/api/dictionary";
import { parseTime } from "@/utils/index";
import bonus from "../../../router/modules/bonus";
export default {
  name: "BonusChange",
  data() {
    return {
      name: "手动调整积分",
      formData: {
        consumeProject: "",
        account: "",
        changeType: "",
        bonusValue: "",
        time: "",
        remark: ""
      },
      showMsg: false,
      rules: {
        account: [
          {
            required: true,
            trigger: "blur",
            message: "请输入会员手机号/会员卡号"
          }
        ],
        changeType: [
          { required: true, trigger: "change", message: "请选择调整类型" },
          {
            validator: (rule, value, callback) => {
              const patternNum = /^\+?[1-9]\d*$/;
              if (!this.formData.bonusValue) {
                callback(new Error("请输入调整积分值"));
              } else if (!patternNum.test(this.formData.bonusValue)) {
                callback(new Error("请输入正确的积分值"));
              }
              callback();
            }
          }
        ],
        bonusScene: [
          { required: true, trigger: "change", message: "请选择积分场景" }
        ],
        time: [{ required: true, trigger: "change", message: "请选择消费时间" }]
      },
      infos: [
        // { label: "用户id", value: "", prop: "userId" },
        { label: "手机号", value: "", prop: "mobile" },
        { label: "会员卡号", value: "", prop: "cardNo" },
        { label: "会员等级", value: "", prop: "title" },
        { label: "可用积分", value: "", prop: "bonus" },
        { label: "开卡时间", value: "", prop: "createTime" }
      ],
      options: [
        { label: "增加", value: "+" },
        { label: "扣减", value: "-" }
      ],
      userId: "",
      memberId: "",
      loading: false,
      showErr: false,
      showCancel:true,
      pickerOptions: {
        disabledDate(time) {
          return time.getTime() > Date.now();
        }
      },
      bonusScenes: []
    };
  },
  created() {
    this.getBonusScenes();
    this.getProjecDetail();
    if (this.$route.query.account) {
      this.formData.account = this.$route.query.account;
      this.getMessage();
    }
    if(this.$route.query.msd){
      this.showCancel=false;
    }
  },
  methods: {
    getBonusScenes(){
      getDictionaryCode(99)
        .then(res => {
          if (res && res.bizCode == 1) {
            this.bonusScenes = res.data.map(m => {
              return {
                value: m.value,
                label: m.label
              }
            });
          }
        })
        .catch(res => {});
    },
    getProjecDetail() {
      getProjecDetail({ id: this.$store.getters.projectId })
        .then(res => {
          if (res && res.bizCode == 1) {
            this.formData.consumeProject = res.data.pjName;
          }
        })
        .catch(err => {});
    },
    getMessage() {
      this.showErr = false;
      if (!this.formData.account) return;
      getMessageByMember({
        mobileOrCardNo: this.formData.account,
        projectId: this.$store.getters.projectId
      })
        .then(res => {
          if (res && res.bizCode == 1 && res.data) {
            this.infos.forEach(f => {
              f.value = res.data[f.prop];
            });
            this.userId = res.data.userId;
            this.memberId = res.data.id;
            this.showMsg = true;
            this.showErr = false;
          } else {
            this.showMsg = false;
            this.showErr = true;
          }
        })
        .catch(err => {
          this.showMsg = false;
          this.showErr = true;
        });
    },
    submitHandle() {
      this.$refs.formData.validate(val => {
        if (val) {
          if (!this.showMsg) {
            this.$message.error("未找到会员信息, 请输入正确的会员手机号/卡号");
            return false;
          }
          let flag = true;
          if (Number(this.formData.bonusValue) >= 100000) {
            this.$confirm("您输入的积分值较大，确认要继续吗?", "提示", {
              confirmButtonText: "确定",
              cancelButtonText: "取消",
              type: "warning"
            })
              .then(() => {
                flag = true;
                this.loading = true;
                changeBonus({
                  userId: this.userId,
                  memberId: this.memberId,
                  bonus: Number(this.formData.changeType + this.formData.bonusValue),
                  bonusTime: parseTime(this.formData.time),
                  remark: this.formData.remark,
                  bonusScene: this.formData.bonusScene,
                  projectId: this.$store.getters.projectId
                })
                  .then(res => {
                    this.loading = false;
                    const myCode = 3002;
                    if (res && (res.bizCode == 1 || res.bizCode == myCode)) {
                      this.$message({
                        message: res.bizCode == myCode ? res.msg : "提交成功",
                        type: "success",
                        duration: 900,
                        onClose: () => {
                          this.formData.bonusValue=null;
                          this.$refs.formData.resetFields();
                           this.getMessage();
                          this.$router.go(-1);
                        }
                      });
                    } else {
                      this.$message.error(res.msg);
                    }
                  })
                  .catch(err => {
                    this.loading = false;
                  });
              })
              .catch(() => {
                flag = false;
              });
          } else {
            this.loading = true;
            changeBonus({
              userId: this.userId,
              memberId: this.memberId,
              bonus: Number(this.formData.changeType + this.formData.bonusValue),
              bonusTime: parseTime(this.formData.time),
              remark: this.formData.remark,
              bonusScene: this.formData.bonusScene,
              projectId: this.$store.getters.projectId
            })
              .then(res => {
                this.loading = false;
                const myCode = 3002;
                if (res && (res.bizCode == 1 || res.bizCode == myCode)) {
                  this.$message({
                    message: res.bizCode == myCode ? res.msg : "提交成功",
                    type: "success"
                  });
                  setTimeout(() => {
                    this.formData.bonusValue=null;
                    this.$refs.formData.resetFields();
                     this.getMessage();
                    this.$router.go(-1);
                  }, 500);
                } else {
                  this.$message.error(res.msg);
                }
              })
              .catch(err => {
                this.loading = false;
              });
          }
        }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
@import "../customerservice/components/setmain.scss";
.mmp-m-main {
  padding: 10px 0px;
  .m-title {
    display: flex;
    justify-content: space-between;
    strong {
      font-size: 18px;
      line-height: 46px;
    }
  }
  .m-tabs {
    margin-top: 20px;
    padding: 0 20px;
  }
}
</style>

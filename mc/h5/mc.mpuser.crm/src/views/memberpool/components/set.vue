<template>
  <div class="set-main">
    <el-form ref="setFormModel" :model="setFormData" label-width="170px" :rules="rules">
      <el-row>
        <el-col :span="24">
          <div class="title">
            <strong>会员池信息</strong>
          </div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item label="会员池id" prop="memberPoolId">
            <span>{{ setFormData.memberPoolId }}</span>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item label="会员池名称" prop="memberPoolName">
            <!-- <el-input v-model="setFormData.memberPoolName" placeholder="请输入" @change="formatName"></el-input> -->
            <span>{{ setFormData.memberPoolName }}</span>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <div class="title">
            <strong>会员卡号生成规则</strong>
          </div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="12">
          <el-form-item label="会员卡号生成规则" prop="isCardnoDefault">
            <el-radio-group
              v-model="setFormData.isCardnoDefault"
              :disabled="disabled"
              @change="cardNoChangeHandle"
            >
              <el-radio :label="1">默认</el-radio>
              <el-radio :label="0">自定义</el-radio>
            </el-radio-group>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="18">
          <el-form-item ref="cardRule" label="卡号规则" prop="cardRule">
            <div v-if="setFormData.isCardnoDefault == 0" class="inner-flex-box">
              <el-input
                v-model="setFormData.cardnoPre"
                :disabled="disabled"
                placeholder="输入会员卡号前缀"
                style="width: 200px"
                maxlength="10"
              />
              <span class="em">+</span>
              <el-input-number
                v-model="setFormData.cardnoLength"
                :disabled="disabled"
                controls-position="right"
                :min="7"
                :max="10"
              />
              <span class="em">位数字</span>
            </div>
            <div v-else>
              <span>年份+10位数字（按照创建顺序递增，与年份无关），如：20160000002301</span>
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <div class="title">
            <strong>财年设置</strong>
          </div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="18">
          <el-form-item label="财年设置" prop="fiscalStartMonth">
            <div class="inner-flex-box">
              <span>每年的</span>
              <!-- <el-input class="em" v-model="setFormData.fiscalStartMonth" placeholder="请输入月份" style="width: 100px"></el-input> -->
              <el-select
                v-model="setFormData.fiscalStartMonth"
                class="em"
                placeholder="请选择月份"
                style="width: 100px"
                :disabled="disabled"
              >
                <el-option v-for="item in 12" :key="item" :value="item" :label="item" />
              </el-select>
              <span>月1日为升降级财年开始时间，12个月为一财年周期</span>
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <div class="title">
            <strong>升级</strong>
          </div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="18">
          <el-form-item label="升级执行开关" prop="isAutoUpgrade">
            <div class="inner-text">
              <el-switch
                v-model="setFormData.isAutoUpgrade"
                :disabled="disabled"
                :inactive-value="0"
                :active-value="1"
              />
              <span>开关开启后，系统会根据升级级规则执行升级</span>
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row v-if="!isCustomizedHiden">
        <el-col :span="18">
          <el-form-item label="定制升级规则开关" prop="isCustomizedUpgrade">
            <div class="inner-text">
              <el-switch
                v-model="setFormData.isCustomizedUpgrade"
                :disabled="disabled"
                :inactive-value="0"
                :active-value="1"
              />
              <span />
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row v-if="setFormData.isCustomizedUpgrade">
        <el-col :span="8">
          <el-form-item label="定制规则地址" prop="customizedUrl">
            <div class="inner-text">
              <el-input v-model="setFormData.customizedUrl" placeholder="" :disabled="disabled" />
              <span />
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <div class="title">
            <strong>降级</strong>
          </div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="18">
          <el-form-item label="降级计算开关" prop="isDegradeCalculate">
            <div class="inner-text">
              <el-switch
                v-model="setFormData.isDegradeCalculate"
                :disabled="disabled"
                :inactive-value="0"
                :active-value="1"
                @change="degradeChangeHandle"
              />
              <span>开关开启后，系统会根据降级规则执行降级预计算</span>
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="18">
          <el-form-item label="降级执行开关" prop="isAutoDegrade">
            <div class="inner-text">
              <el-switch
                v-model="setFormData.isAutoDegrade"
                :inactive-value="0"
                :active-value="1"
                :disabled="disabled || disabledDegrade"
              />
              <span>开关开启后，系统会根据降级预计算结果执行降级/保级</span>
            </div>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row style="margin-top: 20px">
        <el-col v-if="!disabled" :span="12">
          <el-form-item v-if="checkPermission('MemberPoolConfigEdit')" label prop>
            <el-button type="primary" :loading="submitLoading" size="middel" @click="submitForm()"
              >提 交</el-button
            >
            <el-button v-if="$route.query.fromList" plain size="middel" @click="reload()"
              >取 消</el-button
            >
          </el-form-item>
        </el-col>
      </el-row>
      <el-row style="margin-top: 20px">
        <el-col :span="24">
          <div class="title">
            <strong>会员池包含项目</strong>
          </div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="24">
          <div v-if="setFormData.projects.length" class="text-area-box">
            <el-tag
              v-for="(item, index) in setFormData.projects"
              :key="index"
              type="info"
              size="medium"
              >{{ item.name }}</el-tag
            >
          </div>
          <p>共{{ setFormData.projects.length }}个项目</p>
        </el-col>
      </el-row>
    </el-form>
  </div>
</template>

<script>
import { getMemberSet, updateMMPConfig } from "@/api/memberpool";
export default {
  name: "Set",
  props: ["id", "disabled"],
  data() {
    return {
      setFormData: {
        id: "",
        memberPoolId: "",
        memberPoolName: "",
        isCardnoDefault: 1,
        cardnoPre: "",
        cardnoLength: "",
        fiscalStartMonth: "",
        isAutoUpgrade: false,
        isDegradeCalculate: false,
        isAutoDegrade: false,
        isCustomizedUpgrade: false,
        customizedUrl: "",
        projects: [],
        cardRule: null
      },
      rules: {
        cardRule: [
          {
            validator: (rule, value, callback) => {
              if (this.setFormData.isCardnoDefault == 0) {
                const pattern = /^[0-9a-zA-Z]{1,6}$/g;
                const patternNum = /^[0-9]*$/g;
                if (this.setFormData.cardnoPre && !pattern.test(this.setFormData.cardnoPre)) {
                  callback(new Error("前缀可为字母或数字，区分大小写，不超过6字符"));
                } else if (!patternNum.test(this.setFormData.cardnoLength)) {
                  console.log(this.setFormData.cardnoLength);
                  callback(new Error("请输入正确的卡号长度(数字)"));
                } else {
                  callback();
                }
              } else {
                callback();
              }
            }
          }
        ],
        customizedUrl: [{ required: true, trigger: "blur", message: "请输入定制规则地址" }]
      },
      disabledDegrade: false,
      submitLoading: false,
      isCustomizedHiden:false,
    };
  },
  watch: {},
  created() {
    this.getMemberSet();
  },
  mounted() {
    this.isCustomizedHiden = window.MallcooApi.isCustomizedHiden;
  },
  methods: {
    reload() {
      const fromList = this.$route.query.fromList;
      if (fromList) {
        this.$router.back();
      } else {
        location.reload();
      }
    },
    formatName(value) {
      this.setFormData.memberPoolName = value.replace(/^\s+|\s+$/g, "");
    },
    degradeChangeHandle(val) {
      if (val == 1) {
        this.disabledDegrade = false;
      } else {
        this.disabledDegrade = true;
        this.setFormData.isAutoDegrade = 0;
      }
    },
    cardNoChangeHandle() {
      this.$refs["cardRule"].resetField();
    },
    getMemberSet() {
      getMemberSet({ memberPoolId: this.id })
        .then(res => {
          if (res && res.bizCode == 1) {
            // this.setFormData = res.data
            Object.assign(this.setFormData, res.data);

            // 初始化降级计算开关是关着的，降级执行开关就不能操作
            if (this.setFormData.isDegradeCalculate == 0) {
              this.disabledDegrade = true;
              this.setFormData.isAutoDegrade = 0;
            }
          } else {
            this.$message.error(res.msg);
          }
        })
        .catch(err => {});
    },
    submitForm() {
      this.$message.closeAll();
      this.$refs["setFormModel"].validate(val => {
        if (val) {
          this.submitLoading = true;
          const _data = this.setFormData;
          updateMMPConfig({
            memberPoolId: _data.memberPoolId,
            memberPoolName: _data.memberPoolName,
            cardnoLength: _data.cardnoLength,
            cardnoPre: _data.cardnoPre,
            fiscalStartMonth: _data.fiscalStartMonth,
            groupId: this.$store.getters.groupId,
            projectId: this.$store.getters.projectId,
            id: _data.id,
            isAutoDegrade: _data.isAutoDegrade,
            isAutoUpgrade: _data.isAutoUpgrade,
            isCardnoDefault: _data.isCardnoDefault,
            isDegradeCalculate: _data.isDegradeCalculate,
            isCustomizedUpgrade: _data.isCustomizedUpgrade,
            customizedUrl: _data.customizedUrl
          })
            .then(res => {
              this.submitLoading = false;
              if (res && res.bizCode == 1) {
                this.$message({
                  message: "提交成功",
                  type: "success",
                  onClose: () => {
                    const fromList = this.$route.query.fromList;
                    if (fromList) {
                      this.$router.back();
                    } else {
                      location.reload();
                    }
                  }
                });
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch(err => {
              this.submitLoading = false;
            });
        }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
.set-main {
  .title {
    margin: 20px 0 20px 0;
    font-family: PingFangSC-Medium;
    font-size: 16px;
    color: #303133;
    line-height: 18px;
  }
  .inner-flex-box {
    display: flex;
    .em {
      margin: 0 12px;
    }
  }
  .inner-text {
    span {
      margin-left: 12px;
      color: #999;
    }
  }
  .text-area-box {
    border: 1px solid #dcdfe6;
    border-radius: 4px;
    padding: 5px;
    margin-bottom: 10px;
    span {
      margin-right: 10px;
    }
  }
  .el-form-item--small.el-form-item {
    margin-bottom: 0px;
  }
}
</style>

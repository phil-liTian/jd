<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" :model="formData" label-width="180px">
            <el-form-item
              label="规则名称："
              prop="RuleName"
              class="wd-600"
              :rules="[{ required: true, message: '请填写项目名称', trigger: 'blur' }]"
            >
              <el-input v-model="formData.RuleName" placeholder="请填写项目名称"></el-input>
            </el-form-item>
            <el-form-item
              label="有效期："
              prop="StartTime"
              class="wd-600"
              :rules="[{ required: true, message: '请选择有效期', trigger: 'change' }]"
            >
              <custom-date-time
                ref="custombeginEnd"
                v-model="formData"
                beginKey="StartTime"
                endKey="EndTime"
              ></custom-date-time>
            </el-form-item>
            <el-form-item
              label="功能："
              prop="Module"
              class="wd-600"
              :rules="[{ required: true, message: '请选择功能', trigger: 'blur' }]"
            >
              <span v-if="formData.Id > 0">{{ moduleEnum[formData.Module] }} </span>
              <el-select
                v-else
                v-model="formData.Module"
                placeholder="请选择对应功能"
                style="width: 100%"
                @change="moduleChange"
              >
                <el-option
                  v-for="(value, key) in moduleEnum"
                  :key="key"
                  :value="parseInt(key)"
                  :label="value"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item
              :label="`${formData.Module == 3 ? '活动' : '礼品'}ID：`"
              prop="BusinessId"
              class="wd-600"
              v-if="formData.BusinessId"
            >
              {{ formData.BusinessId }}
            </el-form-item>
            <el-form-item
              label="活动："
              prop="BusinessId"
              class="wd-600"
              v-if="formData.Module == 3"
              :rules="[{ required: true, message: '请选择活动', trigger: 'change' }]"
            >
              <span v-if="formData.Id > 0">{{ formData.BusinessTitle }} </span>
              <el-input
                v-else
                v-model="formData.BusinessTitle"
                placeholder="请选择活动"
                @focus="showSelectActivity = true"
              ></el-input>
            </el-form-item>
            <el-form-item
              label="礼品："
              prop="BusinessId"
              class="wd-600"
              pr
              v-if="formData.Module == 4"
              :rules="[{ required: true, message: '请选择礼品', trigger: 'change' }]"
            >
              <span v-if="formData.Id > 0">{{ formData.BusinessTitle }} </span>
              <el-input
                v-else
                v-model="formData.BusinessTitle"
                placeholder="请选择礼品"
                @focus="showSelectGift = true"
              ></el-input>
            </el-form-item>
            <el-form-item label="权益是否可叠加：" prop="HasDiscountOverlay" class="wd-600">
              <el-switch v-model="formData.HasDiscountOverlay"> </el-switch>
            </el-form-item>
            <el-form-item
              label="权益："
              prop="MedalDiscounts"
              class="wd-600"
              :rules="[{ required: true, message: '请选择权益', trigger: 'change' }]"
            >
              <el-button size="medium" type="primary" @click="showSelectMedal = true"
                >新增</el-button
              >
            </el-form-item>
            <el-form-item label="" style="width: 90%">
              <el-table
                :data="formData.MedalDiscounts"
                style="width: 100%"
                empty-text="暂未配置参数"
              >
              <el-table-column label="权益编号" align="center">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px" width="80">
                      {{ row.Id }}
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="勋章ID" align="center">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px" width="80">
                      {{ row.MedalId }}
                    </el-form-item>
                  </template>
                </el-table-column>

                <el-table-column label="勋章名称" align="center">
                  <template slot-scope="{ row }">
                    <el-form-item style="margin-bottom: 0px">
                      {{ row.MedalName }}
                    </el-form-item>
                  </template>
                </el-table-column>

                <el-table-column label="权益抵扣" align="center">
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      width="500"
                      :prop="'MedalDiscounts[' + $index + '].Bonus'"
                      :rules="{ required: true, message: '请输入权益抵扣积分数', trigger: 'blur' }"
                      style="margin-bottom: 0px"
                    >
                      <el-input
                        v-model="row.Bonus"
                        placeholder="请输入权益抵扣积分数"
                        style="width: 200px"
                        type="number"
                      ></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="120" align="center">
                  <template slot-scope="{ $index }">
                    <el-button
                      type="text"
                      size="small"
                      @click="formData.MedalDiscounts.splice($index, 1)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item style="margin-top: 20px">
              <el-button size="medium" type="primary" @click="submitForm">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
    <select-activity
      :visible="showSelectActivity"
      v-if="showSelectActivity"
      @SelectRow="doSelectActivity"
      @Close="showSelectActivity = false"
    ></select-activity>
    <select-gift
      :visible="showSelectGift"
      v-if="showSelectGift"
      @SelectRow="doSelectGift"
      @Close="showSelectGift = false"
    ></select-gift>
    <select-medal
      :visible="showSelectMedal"
      v-if="showSelectMedal"
      @SelectRow="doSelectMedal"
      @Close="showSelectMedal = false"
    ></select-medal>
  </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import SelectActivity from "@/components/SelectActivity";
import SelectGift from "@/components/SelectGift";
import SelectMedal from "@/components/SelectMedal";
import coupon from "@/components/Coupon";
import { mapGetters } from "vuex";

import { updateMedalDiscountRule, getMedalDiscountRule } from "@/api/ifs-api";

export default {
  components: {
    customUpload,
    customDateTime,
    SelectActivity,
    SelectGift,
    SelectMedal,
    coupon
  },
  data() {
    return {
      formData: {
        Id: 0,
        RuleName: "",
        Module: null,
        BusinessId: "",
        BusinessTitle: "",
        HasDiscountOverlay: false,
        StartTime: "",
        EndTime: "",
        MedalDiscounts: []
      },
      selectMedalForm: {
        medalId: ""
      },
      moduleEnum: {
        3: "活动报名",
        4: "积分换礼"
      },
      showSelectActivity: false,
      showSelectGift: false,
      showSelectMedal: false
    };
  },
  mounted() {
    this.formData.Id = this.$route.query.id || "0";
    this.getMedalDiscountRule();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    doSelectActivity(row) {
      if (row) {
        this.formData.BusinessId = row.ID;
        this.formData.BusinessTitle = row.Name;
        this.showSelectActivity = false;
      } else {
        this.$message.error("请选择活动");
      }
    },
    doSelectGift(row) {
      if (row) {
        this.formData.BusinessId = row.ID;
        this.formData.BusinessTitle = row.Name;
        this.showSelectGift = false;
      } else {
        this.$message.error("请选择礼品！");
      }
    },
    doSelectMedal(row) {
      if (row) {
        var medal = this.formData.MedalDiscounts.find(item => item.MedalId == row.id);
        if (medal) {
          medal.MedalName = row.name;
          this.$message.error("该勋章已被选择请勿重复选择！");
          return;
        }
        this.formData.MedalDiscounts.push({
          MedalId: row.id,
          MedalName: row.name,
          Bonus: ""
        });
        this.showSelectMedal = false;
      } else {
        this.$message.error("请选择勋章!");
      }
    },
    moduleChange(e) {
      this.formData.BusinessId = "";
      this.formData.BusinessTitle = "";
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    getMedalDiscountRule() {
      if (this.formData.Id > 0) {
        getMedalDiscountRule({ Id: this.formData.Id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
                this.formData = _.cloneDeep(response.d.data);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e);
            }
          })
          .catch(() => {});
      }
    },
    submitForm() {
      this.$refs.formData.validate(valid => {
        if (valid) {
          updateMedalDiscountRule({ ...this.formData }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message({
                  message: "保存成功",
                  type: "success",
                  onClose: () => {
                    if (window.sessionStorage.firstUrl === window.location.href) {
                      this.$router.push(`ruleList?mallid=${this.mallId}`);
                    } else {
                      window.history.go(-1);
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
    }
  }
};
</script>
  <style scoped>
.certificate-item {
  width: 346px;
  height: 242px;
  margin-top: 38px;
  position: relative;
}
.certificate-item img {
  width: 346px;
  height: 242px;
}
.certificate-item-content {
  position: absolute;
  top: 62px;
  left: 0;
}
.certificate-item-content .nickname {
  padding: 0 32px 10px;
  font-size: 12px;
  color: #000000;
  line-height: 18px;
  font-weight: 400;
}
.certificate-item-content .text {
  font-family: PingFangSC-Regular;
  font-size: 10px;
  color: #000000;
  line-height: 14px;
  font-weight: 400;
  padding: 0 18px;
  text-indent: 14px;
  margin-top: 5px;
}
</style>
  
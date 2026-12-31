<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>基础信息管理</h1>
      </div>

      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form ref="formData" :rules="rules" :model="formData" label-width="180px">
            <el-form-item label="活动标题：" prop="title" style="width: 606px">
              <el-input v-model="formData.name" placeholder="请输入活动标题"></el-input>
            </el-form-item>
            <el-form-item label="活动时间：" prop="startTimeStr">
              <custom-date-time
                ref="custombeginEnd"
                v-model="formData"
                beginKey="startTimeStr"
                endKey="endTimeStr"
              ></custom-date-time>
            </el-form-item>

            <el-form-item label="积分清零时间：" prop="clearTimeStr">
              <el-date-picker
                v-model="formData.clearTimeStr"
                type="datetime"
                placeholder="选择日期时间"
                value-format="yyyy-MM-dd HH:mm:ss"
              >
              </el-date-picker>
            </el-form-item>

            <el-form-item label="背景图：" prop="image">
              <custom-upload 
                :height="1663"
                :width="750"
                :check="false"
                :ShowSty="{
                  width: 200,
                  height: 440
                }"
                fKey="image"
                v-model="formData"
              ></custom-upload>
              <span
                class="el-upload__tip"
                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
                >建议上传图片宽度尺寸为750PX*1663PX的图片</span
              >
            </el-form-item>

            <el-form-item label="活动规则：" prop="exchangeRules">
              <quill-editor
                id="ydg01"
                ref="text"
                v-model="formData.exchangeRules"
                class="myQuillEditor wd-500"
                :height="220"
              ></quill-editor>
            </el-form-item>

            <el-form-item label="兑礼详情：" prop="describe">
              <quill-editor
                id="ydg02"
                ref="text"
                v-model="formData.describe"
                class="myQuillEditor wd-500"
                :height="220"
              ></quill-editor>
            </el-form-item>

            <el-form-item label="兑换区间积分：" prop="bonusBandList">
              <el-button type="primary" @click="addBonusBand" icon="el-icon-plus" size="small"
                >增加兑换区间</el-button
              >
              <el-table :data="formData.bonusBandList" style="width: 50%" empty-text="暂未配置参数">
                <el-table-column label="积分兑换区间标识">
                  <template slot-scope="{ row }">
                    <el-form-item style="width: 150px; height: 32px">
                      <span style="font-size: 13px; display: inline-block; line-height: 15px">{{
                        row.identifier
                      }}</span>
                    </el-form-item>
                  </template>
                </el-table-column>

                <el-table-column label="最小兑换积分">
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      :prop="'bonusBandList[' + $index + '].minBonus'"
                      :rules="{ required: true, message: '请输入最小兑换积分', trigger: 'blur' }"
                      style="height: 32px"
                    >
                      <el-input v-model="row.identifier" v-show="false"></el-input>
                      <el-input
                        v-model="row.minBonus"
                        placeholder="请输入最小兑换积分"
                        style="width: 150px"
                        type="number"
                      ></el-input>
                    </el-form-item>
                  </template>
                </el-table-column>
                <el-table-column label="最大兑换积分">
                  <template slot-scope="{ row, $index }">
                    <el-form-item
                      :prop="'bonusBandList[' + $index + '].maxBonus'"
                      :rules="{ required: true, message: '请输入最大兑换积分', trigger: 'blur' }"
                      style="height: 32px"
                    >
                      <el-input
                        v-model="row.maxBonus"
                        placeholder="请输入最大兑换积分"
                        style="width: 150px"
                        type="number"
                      ></el-input>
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
                  <template slot-scope="{ row, $index }">
                    <el-button
                      v-if="row.identifier == ''"
                      type="text"
                      size="small"
                      @click="delBonusBand($index)"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
              </el-table>
            </el-form-item>

            <!-- <div class="mg-tit-bar">
              <h1>礼品信息管理</h1>
            </div> -->

            <el-form-item style="margin-top: 20px">
              <el-button size="medium" class="wd-80" type="primary" @click="submitForm()">保存</el-button>
              <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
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
import { formatImgUrl, uploadSuccess } from "@/utils";
import { mapGetters } from "vuex";

import { GetGiftActivityDetail, SaveGiftActivityConfig } from "@/api/dlsdgc-api";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor
  },
  data() {
    return {
      formData: {
        mallId: 0,
        id: 0,
        name: "",
        rank: 0,
        startTime: "",
        startTimeStr: "",
        endTime: "",
        endTimeStr: "",
        clearTime: "",
        clearTimeStr: "",
        describe: "",
        exchangeRules: "",
        image: "",
        bonusBandList: []
      },
      rules: {
        image: [{ required: true, message: "请上传背景图", trigger: "blur" }],
        startTimeStr: [{ required: true, message: "请选择活动开始时间", trigger: "blur" }],
        endTimeStr: [{ required: true, message: "请选择活动结束时间", trigger: "blur" }],
        clearTimeStr: [{ required: true, message: "请选择积分清零时间", trigger: "blur" }]
      }
    };
  },
  mounted() {
    this.formData.id = this.$route.query.id || "0";
    this.getGiftActivityDetail();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    getGiftActivityDetail() {
      var self = this;
      if (self.formData.id > 0) {
        GetGiftActivityDetail({ activityId: self.formData.id })
          .then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1 && response.d.data) {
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
        if (valid) {
          this.formData.mallID = this.mallId;
          // console.log(this.formData.detailImageList)
          // if(this.formData.shopRentalType == 2 && (this.formData.detailImage == null || String.prototype.trim.call(this.formData.detailImage) === "")) {
          //     this.$message.error("请上传大图");
          //     return false;
          // }
          //验证bonusBandList min max
          if (this.formData.bonusBandList && this.formData.bonusBandList.length > 0) {
            var checkMsg = this.checkArrayObjectValueRepeat(
              this.formData.bonusBandList,
              "minBonus",
              "最小兑换积分",
              true
            );
            if (checkMsg != "") {
              this.$message.error(checkMsg);
              return false;
            }
            checkMsg = this.checkArrayObjectValueRepeat(
              this.formData.bonusBandList,
              "maxBonus",
              "最大兑换积分",
              true
            );
            if (checkMsg != "") {
              this.$message.error(checkMsg);
              return false;
            }
            for (var i = 0; i < this.formData.bonusBandList.length; i++) {
              var bonusInfo = this.formData.bonusBandList[i];
              if (Number(bonusInfo.minBonus) >= Number(bonusInfo.maxBonus)) {
                this.$message.error(
                  `积分区间配置最小积分${bonusInfo.minBonus}大于等于最大积分${bonusInfo.maxBonus}`
                );
                return false;
              }
            }
          }
          SaveGiftActivityConfig(this.formData).then(res => {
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

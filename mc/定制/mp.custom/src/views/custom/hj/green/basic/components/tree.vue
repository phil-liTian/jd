<template>
  <div class="app-container">
    <div class="mg-box">
      <el-container>
        <template v-for="(item, index) in treeSaplingModelList">
          <el-header
            >{{ index == 0 ? "基础树种" : "树种编号"
            }}<span v-if="index != 0" style="margin-left: 30px;">{{ index + 1 }}</span>
            <el-button
              type="danger"
              plain
              style="float:right;margin-top: 15px;"
              v-if="index != 0 && !item.disabled"
              @click="treeDel(index)"
              >删除树种</el-button
            >
          </el-header>
          <el-main>
            <el-form :model="item" label-width="80px" class="form" label-position="left">
              <el-form-item label="树种名称" prop="treeName">
                <el-input
                  v-model="item.treeName"
                  :disabled="item.disabled"
                  class="input-lay"
                ></el-input>
                <div v-if="invalidate && !item.treeName" style="color: #F56C6C;">
                  请填写树种名称
                </div>
              </el-form-item>

              <el-form-item label="树苗阶段" prop="saplingEnergy" class="el-form-label-ex">
                <div class="stage_lay">
                  <div v-if="index != 0">
                    <span>达到</span>
                    <el-input
                      v-model="item.saplingEnergy"
                      :disabled="item.disabled"
                      class="input-lay mar"
                      @input="numberCheck($event, 'saplingEnergy', index)"
                      @change="energyChange($event, 'saplingEnergy', index)"
                    ></el-input>
                    <span>绿能，解锁当前阶段</span>
                  </div>
                  <span v-if="index == 0">新用户默认进入该阶段</span>
                  <div class="pic_lay">
                    <custom-upload
                      :height="96"
                      :width="96"
                      :check="false"
                      :showCheckTip="false"
                      :ShowSty="{
                        width: 96,
                        height: 96
                      }"
                      fKey="saplingImage"
                      v-model="treeSaplingModelList[index]"
                    ></custom-upload>
                    <span class="el-upload__tip" style="color: #999;"
                      >建议上传96PX *96 PX ，大小在4M以内的图片；仅支持上传png/jpeg/jpg格式</span
                    >
                    <span v-if="invalidate && !item.saplingImage" class="error-txt pic"
                      >请选择图片</span
                    >
                  </div>
                </div>
                <span class="error-txt" v-if="index != 0 && invalidate && !item.saplingEnergy"
                  >请填写绿能值</span
                >
              </el-form-item>
              <el-form-item label="幼树阶段" prop="youngTreeEnergy" class="el-form-label-ex">
                <div class="stage_lay">
                  <div>
                    <span>达到</span>
                    <el-input
                      v-model="item.youngTreeEnergy"
                      :disabled="item.disabled"
                      class="input-lay mar"
                      @input="numberCheck($event, 'youngTreeEnergy', index)"
                      @change="energyChange($event, 'youngTreeEnergy', index)"
                    ></el-input>
                    <span>绿能，解锁当前阶段</span>
                  </div>
                  <div class="pic_lay">
                    <custom-upload
                      :height="96"
                      :width="96"
                      :check="false"
                      :showCheckTip="false"
                      :ShowSty="{
                        width: 96,
                        height: 96
                      }"
                      fKey="youngTreeImage"
                      v-model="treeSaplingModelList[index]"
                    ></custom-upload>
                    <span class="el-upload__tip" style="color: #999;"
                      >建议上传96PX *96 PX ，大小在4M以内的图片；仅支持上传png/jpeg/jpg格式</span
                    >
                    <span v-if="invalidate && !item.youngTreeImage" class="error-txt pic"
                      >请选择图片</span
                    >
                  </div>
                </div>
                <span v-if="invalidate && !item.youngTreeEnergy" class="error-txt"
                  >请填写绿能值</span
                >
              </el-form-item>
              <el-form-item label="大树阶段" prop="treeEnergy" class="el-form-label-ex">
                <div class="stage_lay">
                  <div>
                    <span>达到</span>
                    <el-input
                      v-model="item.treeEnergy"
                      class="input-lay mar"
                      :disabled="item.disabled"
                      @input="numberCheck($event, 'treeEnergy', index)"
                      @change="energyChange($event, 'treeEnergy', index)"
                    ></el-input>
                    <span>绿能，解锁当前阶段</span>
                  </div>
                  <div class="pic_lay">
                    <custom-upload
                      :height="96"
                      :width="96"
                      :check="false"
                      :showCheckTip="false"
                      :ShowSty="{
                        width: 96,
                        height: 96
                      }"
                      fKey="treeImage"
                      v-model="treeSaplingModelList[index]"
                    ></custom-upload>
                    <span class="el-upload__tip" style="color: #999;"
                      >建议上传96PX *96 PX ，大小在4M以内的图片；仅支持上传png/jpeg/jpg格式</span
                    >
                    <span v-if="invalidate && !item.treeImage" class="error-txt pic"
                      >请选择图片</span
                    >
                  </div>
                </div>
                <span v-if="invalidate && !item.treeEnergy" class="error-txt">请填写绿能值</span>
              </el-form-item>
              <el-form-item label="" prop="">
                <el-checkbox v-model="item.checked" @change="checkChange(index)"
                  >解锁大树后开启奖励</el-checkbox
                >
                <div v-if="invalidate && item.checked && !item.rewardType" style="color: #F56C6C;">
                  请选择奖励
                </div>
              </el-form-item>
              <el-form-item label="" prop="rewardType" v-if="item.checked">
                <el-radio-group
                  v-model="item.rewardType"
                  class="radio-lay"
                  @change="radioChange($event, index)"
                >
                  <el-radio class="item" :label="1">
                    <el-input
                      v-model="item.rewardEnergy"
                      style="width: 10%;margin-right: 10px;"
                    ></el-input>
                    <span style="color: #606266;margin-right: 10px;">绿能</span>
                    <div
                      style="color: #F56C6C;margin: 10px 0 0 22px;"
                      v-if="invalidate && item.rewardType == 1 && !item.rewardEnergy"
                    >
                      请填写绿能值
                    </div>
                    <div class="reward-lay" v-if="item.rewardType == 1">
                      <span style="margin-bottom: 10px;color: #606266;">请手动设置奖励</span>
                      <el-input
                        v-model="item.rewardTitle"
                        placeholder="奖励名称"
                        style="width: 10%;margin-bottom: 10px;"
                      ></el-input>
                      <span
                        style="color: #F56C6C;margin-bottom: 10px;"
                        v-if="invalidate && item.rewardType == 1 && !item.rewardTitle"
                        >请填写奖励名称</span
                      >
                      <el-input
                        v-model="item.rewardSubTitle"
                        placeholder="奖励副标题"
                        style="width: 20%;margin-bottom: 10px;"
                      ></el-input>
                      <span
                        style="color: #F56C6C;"
                        v-if="invalidate && item.rewardType == 1 && !item.rewardSubTitle"
                        >请填写副标题</span
                      >
                    </div>
                  </el-radio>
                  <el-radio class="item" :label="2"
                    >实体树苗
                    <div class="reward-lay" v-if="item.rewardType == 2">
                      <span style="margin-bottom: 10px;color: #606266;">请手动设置奖励</span>
                      <el-input
                        v-model="item.rewardTitle"
                        placeholder="奖励名称"
                        style="width: 10%;margin-bottom: 10px;"
                      ></el-input>
                      <span
                        style="color: #F56C6C;margin-bottom: 10px;"
                        v-if="invalidate && item.rewardType == 2 && !item.rewardTitle"
                        >请填写奖励名称</span
                      >
                      <el-input
                        v-model="item.rewardSubTitle"
                        placeholder="奖励副标题"
                        style="width: 20%;margin-bottom: 10px;"
                      ></el-input>
                      <span
                        style="color: #F56C6C;"
                        v-if="invalidate && item.rewardType == 2 && !item.rewardSubTitle"
                        >请填写副标题</span
                      >
                    </div></el-radio
                  >
                  <el-radio class="item" :label="3">
                    <span style="color: #606266;">实体奖励</span>
                    <el-input
                      v-model="item.rewardTitle"
                      placeholder="奖励名称"
                      style="width: 10%;margin-left: 10px;"
                      v-if="item.rewardType == 3"
                    ></el-input>
                    <div
                      style="color: #F56C6C;margin: 10px 0 0 90px;"
                      v-if="invalidate && item.rewardType == 3 && !item.rewardTitle"
                    >
                      请填写实体奖励
                    </div>
                    <div style="margin: 10px 0 10px 23px;" v-if="item.rewardType == 3">
                      <span style="color: #606266;margin-right:10px">奖励券</span>
                      <el-button
                        size="small"
                        icon="el-icon-plus"
                        @click="selectCoupon(index)"
                        v-if="!item.couponInfoList?.length"
                        type="primary"
                        >选择券</el-button
                      >
                    </div>
                    <el-table
                      :data="item.couponInfoList"
                      class="list-table"
                      stripe
                      v-if="item.rewardType == 3 && item.couponInfoList"
                    >
                      <el-table-column
                        prop="mallOrShopName"
                        label="发放方名称"
                        width="150"
                      ></el-table-column>
                      <el-table-column prop="ruleNo" label="券编号" width="180"></el-table-column>
                      <el-table-column
                        prop="couponName"
                        label="券名称"
                        min-width="160"
                      ></el-table-column>
                      <el-table-column
                        prop=""
                        label="投放量"
                        width="80"
                        v-if="!item.couponInfoList[0]?.putID"
                      >
                        <template slot-scope="scope">
                          <el-button type="text" size="default" @click="couponPutIn(index)">{{
                            scope.row.putInCount ? scope.row.putInCount : "投放"
                          }}</el-button>
                        </template>
                      </el-table-column>
                      <el-table-column
                        prop="remainCount"
                        label="剩余投放量"
                        width="100"
                        v-if="item.couponInfoList[0]?.putID"
                        ><template slot-scope="scope">
                          <span>{{ scope.row.remainCount + scope.row.updatePutInCount }}</span>
                        </template>
                      </el-table-column>
                      <el-table-column
                        prop=""
                        label="调整投放量"
                        width="100"
                        v-if="item.couponInfoList[0]?.putID"
                      >
                        <template slot-scope="scope">
                          <el-button type="text" size="default" @click="updatePutIn(index)"
                            >调整</el-button
                          >
                        </template>
                      </el-table-column>
                      <el-table-column
                        prop="storeCount"
                        label="总库存"
                        width="80"
                      ></el-table-column>
                      <el-table-column
                        prop="storeOverCount"
                        label="总可用"
                        width="80"
                      ></el-table-column>
                      <el-table-column prop="" label="操作" width="80" fixed="right">
                        <template slot-scope="scope">
                          <el-button type="text" size="default" @click="removeHandle(index)"
                            >删除</el-button
                          >
                        </template>
                      </el-table-column>
                    </el-table>
                    <div
                      style="color: #F56C6C;margin: 10px 0 0 10px;"
                      v-if="invalidate && item.rewardType == 3 && !item.couponInfoList?.length"
                    >
                      请选择券
                    </div>
                    <div
                      style="color: #E6A23C;margin: 10px 0 0 575px;"
                      v-if="
                        item.rewardType == 3 &&
                          item.couponInfoList.length &&
                          item.couponInfoList[0].updatePutInCount
                      "
                    >
                      保存后生效
                    </div>
                    <div
                      style="color: #F56C6C;margin: 10px 0 0 680px;"
                      v-if="
                        invalidate &&
                          item.rewardType == 3 &&
                          item.couponInfoList.length &&
                          !item.couponInfoList[0].putInCount &&
                          !item.couponInfoList[0].putID
                      "
                    >
                      请填写投放量
                    </div>
                  </el-radio>
                </el-radio-group>
              </el-form-item>
            </el-form>
          </el-main>
        </template>
      </el-container>
      <el-button type="primary" plain @click="treeAdd">添加树种</el-button>
      <el-button type="primary" @click="saveConfig">保存</el-button>
    </div>
    <el-dialog
      width="80%"
      height="800px"
      title="选择券"
      :visible.sync="showSelectCouponVisible"
      append-to-body
    >
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="doSelectCoupon"> </coupon>
    </el-dialog>
    <el-dialog
      :title="putInData.isUpdate ? '调整投放量' : '投放管理'"
      :visible.sync="putInVisible"
      width="25%"
      @close="putInVisible = false"
    >
      <el-form ref="putInDataRef" :model="putInData" :rules="putInRules">
        <el-form-item
          label="投放量："
          prop="putInCount"
          label-width="120px"
          v-if="!putInData.isUpdate"
        >
          <el-input-number
            v-model="putInData.putInCount"
            :precision="0"
            :controls="false"
            :min="1"
            :max="putInData.maxCount"
            placeholder="请输入投放量"
            clearable
            style="width: 50%;"
          />
        </el-form-item>
        <el-form-item
          label="调整投放量："
          prop="updatePutInCount"
          label-width="140px"
          v-if="putInData.isUpdate"
        >
          <el-input-number
            v-model="putInData.updatePutInCount"
            :precision="0"
            :min="putInData.minCount"
            :max="putInData.maxCount"
            placeholder="请输入更新数量"
            clearable
            style="width: 50%;"
          />
        </el-form-item>
        <el-form-item
          label="调整后剩余投放量："
          prop=""
          label-width="140px"
          v-if="putInData.isUpdate"
        >
          <span>{{ -putInData.minCount + putInData.updatePutInCount }}</span>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="putInVisible = false">取消</el-button>
          <el-button type="primary" @click="putInSave">保存</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script>
import { UpdateSaplingConfig } from "@/api/hj-energy-api";
import customUpload from "@/components/customUpload";
import coupon from "@/components/Coupon";
import { mapGetters } from "vuex";
export default {
  components: { customUpload, coupon },
  computed: { ...mapGetters(["mallId"]) },
  props: ["config"],
  data() {
    return {
      treeSaplingModelList: [
        {
          treeName: "", //树名
          saplingEnergy: "", //树苗绿能
          saplingImage: "", //树苗 图片"
          youngTreeEnergy: "", //幼树 小树 绿能
          youngTreeImage: "", //幼树 小树 图片
          treeEnergy: "", //大树 所需能量
          treeImage: "", //大树 图片
          rewardType: "", //奖励类型 0无奖励 1绿能奖励 2树苗奖励 3券奖励
          rewardTitle: "", //奖励名称
          rewardSubTitle: "", //奖励副标题
          rewardEnergy: "", //奖励绿能值
          rewardCouponInfo: {}, //赠送券配置 - 投放渠道
          checked: false,
          couponInfoList: [], //赠送券展示
          disabled: false
        }
      ],
      invalidate: false,
      showSelectCouponVisible: false,
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          "&ruleType=1&blevelType=2&orgurl="
      },
      treeIndex: 0,
      putInVisible: false,
      putInData: {
        putInCount: "",
        maxCount: "",
        minCount: "",
        updatePutInCount: "",
        isUpdate: false
      },
      putInRules: {
        putInCount: [{ required: true, trigger: "blur", message: "请输入投放量" }],
        updatePutInCount: [{ required: true, trigger: "blur", message: "请输入更新投放量" }]
      }
    };
  },
  watch: {
    config(value) {
      if (value.treeSaplingModelList) {
        this.treeSaplingModelList = [];
        value.treeSaplingModelList.forEach(ele => {
          ele.couponInfoList = [];
          ele.disabled = true;
          ele.checked = ele.rewardType > 0;
          if (ele.rewardType == 3 && ele.rewardCouponInfo) {
            ele.couponInfoList = [ele.rewardCouponInfo];
          }
          this.treeSaplingModelList.push(JSON.parse(JSON.stringify(ele)));
        });
      }
    }
  },
  methods: {
    treeAdd() {
      this.treeSaplingModelList.push({
        treeName: "", //树名
        saplingEnergy: "", //树苗绿能
        saplingImage: "", //树苗 图片"
        youngTreeEnergy: "", //幼树 小树 绿能
        youngTreeImage: "", //幼树 小树 图片
        treeEnergy: "", //大树 所需能量
        treeImage: "", //大树 图片
        rewardType: "", //奖励类型 0无奖励 1绿能奖励 2树苗奖励 3券奖励
        rewardTitle: "", //奖励名称
        rewardSubTitle: "", //奖励副标题
        rewardEnergy: "", //奖励绿能值
        rewardCouponInfo: {}, //赠送券配置 - 投放渠道
        checked: false,
        couponInfoList: [] //赠送券展示
      });
    },
    treeDel(index) {
      this.treeSaplingModelList.splice(index, 1);
    },
    numberCheck(e, v, index) {
      this.treeSaplingModelList[index][v] = e.replace(/\D/g, "");
    },
    energyChange(energyValue, energyType, index) {
      // 如果 energyValue 为空，直接返回
      if (!energyValue) {
        return;
      }

      // 遍历树苗模型列表，进行绿能值校验
      this.treeSaplingModelList.forEach((tree, idx) => {
        const saplingEnergy = tree.saplingEnergy ? +tree.saplingEnergy : null;
        const youngTreeEnergy = tree.youngTreeEnergy ? +tree.youngTreeEnergy : null;
        const treeEnergy = tree.treeEnergy ? +tree.treeEnergy : null;

        // 根据 energyType 进行不同的校验逻辑
        switch (energyType) {
          case "saplingEnergy":
            this.validateSaplingEnergy(
              energyValue,
              index,
              idx,
              saplingEnergy,
              youngTreeEnergy,
              treeEnergy
            );
            break;
          case "youngTreeEnergy":
            this.validateYoungTreeEnergy(
              energyValue,
              index,
              idx,
              saplingEnergy,
              youngTreeEnergy,
              treeEnergy
            );
            break;
          case "treeEnergy":
            this.validateTreeEnergy(
              energyValue,
              index,
              idx,
              saplingEnergy,
              youngTreeEnergy,
              treeEnergy
            );
            break;
        }
      });
    },

    // 校验树苗阶段的绿能值
    validateSaplingEnergy(
      energyValue,
      currentIndex,
      treeIndex,
      saplingEnergy,
      youngTreeEnergy,
      treeEnergy
    ) {
      if (
        treeIndex < currentIndex &&
        ((saplingEnergy && saplingEnergy >= +energyValue) ||
          (youngTreeEnergy && youngTreeEnergy >= +energyValue) ||
          (treeEnergy && treeEnergy > +energyValue))
        // this.isEnergyInvalid(energyValue, saplingEnergy, youngTreeEnergy, treeEnergy, ">=")
      ) {
        this.showError("该阶段绿能值不能低于之前树种各阶段绿能值", currentIndex, "saplingEnergy");
      }
      if (
        treeIndex === currentIndex &&
        this.isEnergyInvalid(energyValue, youngTreeEnergy, treeEnergy, null, "<=")
      ) {
        this.showError("该阶段绿能值需低于本树种其它阶段绿能值", currentIndex, "saplingEnergy");
      }
      if (
        treeIndex > currentIndex &&
        this.isEnergyInvalid(energyValue, saplingEnergy, youngTreeEnergy, treeEnergy, "<=")
      ) {
        this.showError("该阶段绿能值需低于之后树种各阶段绿能值", currentIndex, "saplingEnergy");
      }
    },

    // 校验幼树阶段的绿能值
    validateYoungTreeEnergy(
      energyValue,
      currentIndex,
      treeIndex,
      saplingEnergy,
      youngTreeEnergy,
      treeEnergy
    ) {
      if (
        treeIndex < currentIndex &&
        this.isEnergyInvalid(energyValue, saplingEnergy, youngTreeEnergy, treeEnergy, ">=")
      ) {
        this.showError("该阶段绿能值不能低于之前树种各阶段绿能值", currentIndex, "youngTreeEnergy");
      }
      if (treeIndex === currentIndex && saplingEnergy && saplingEnergy >= +energyValue) {
        this.showError("该阶段绿能值不能低于本树种树苗阶段绿能值", currentIndex, "youngTreeEnergy");
      }
      if (treeIndex === currentIndex && treeEnergy && treeEnergy <= +energyValue) {
        this.showError("该阶段绿能值需低于本树种大树阶段绿能值", currentIndex, "youngTreeEnergy");
      }
      if (
        treeIndex > currentIndex &&
        this.isEnergyInvalid(energyValue, saplingEnergy, youngTreeEnergy, treeEnergy, "<=")
      ) {
        this.showError("该阶段绿能值需低于之后树种各阶段绿能值", currentIndex, "youngTreeEnergy");
      }
    },

    // 校验大树阶段的绿能值
    validateTreeEnergy(
      energyValue,
      currentIndex,
      treeIndex,
      saplingEnergy,
      youngTreeEnergy,
      treeEnergy
    ) {
      if (
        treeIndex < currentIndex &&
        this.isEnergyInvalid(energyValue, saplingEnergy, youngTreeEnergy, treeEnergy, ">=")
      ) {
        this.showError("该阶段绿能值不能低于之前树种各阶段绿能值", currentIndex, "treeEnergy");
      }
      if (
        treeIndex === currentIndex &&
        this.isEnergyInvalid(energyValue, youngTreeEnergy, saplingEnergy, null, ">=")
      ) {
        this.showError("该阶段绿能值不能低于本树种其它阶段绿能值", currentIndex, "treeEnergy");
      }
      if (
        treeIndex > currentIndex &&
        ((youngTreeEnergy && youngTreeEnergy <= +energyValue) ||
          (treeEnergy && treeEnergy <= +energyValue) ||
          (saplingEnergy && saplingEnergy < +energyValue))
        // this.isEnergyInvalid(energyValue, saplingEnergy, youngTreeEnergy, treeEnergy, "<=")
      ) {
        this.showError("该阶段绿能值不能高于之后树种各阶段绿能值", currentIndex, "treeEnergy");
      }
    },

    // 判断绿能值是否无效
    isEnergyInvalid(energyValue, energy1, energy2, energy3, operator) {
      const energyValues = [energy1, energy2, energy3].filter(energy => energy !== null);
      return energyValues.some(energy => {
        if (operator === ">=") {
          return energy >= +energyValue;
        } else if (operator === "<=") {
          return energy <= +energyValue;
        }
        return false;
      });
    },

    // 显示错误信息并重置绿能值
    showError(message, index, energyType) {
      this.$message.error(message);
      this.treeSaplingModelList[index][energyType] = "";
    },

    selectCoupon(index) {
      this.showSelectCouponVisible = true;
      this.treeIndex = index;
    },
    couponPutIn(index) {
      this.treeIndex = index;
      let couponInfo = this.treeSaplingModelList[index].couponInfoList[0];
      this.putInData.maxCount = couponInfo.storeOverCount;
      this.putInData.putInCount = couponInfo.putInCount;
      this.putInData.isUpdate = false;
      this.putInVisible = true;
    },
    updatePutIn(index) {
      this.treeIndex = index;
      let couponInfo = this.treeSaplingModelList[index].couponInfoList[0];
      this.putInData.maxCount = couponInfo.storeOverCount - couponInfo.remainCount;
      this.putInData.minCount = -couponInfo.remainCount;
      this.putInData.updatePutInCount = couponInfo.updatePutInCount;
      this.putInData.isUpdate = true;
      this.putInVisible = true;
    },
    putInSave() {
      this.$refs.putInDataRef.validate(async valid => {
        if (valid) {
          let couponInfo = this.treeSaplingModelList[this.treeIndex].couponInfoList[0];
          if (!this.putInData.isUpdate) {
            couponInfo.putInCount = this.putInData.putInCount;
            couponInfo.remainCount = this.putInData.putInCount;
          } else {
            couponInfo.updatePutInCount = this.putInData.updatePutInCount;
          }
          this.putInVisible = false;
        }
      });
    },

    removeHandle(index) {
      this.treeSaplingModelList[index].rewardCouponInfo = {};
      this.treeSaplingModelList[index].couponInfoList = [];
    },
    checkChange(index) {
      this.treeSaplingModelList[index].rewardType = "";
      this.treeSaplingModelList[index].rewardEnergy = "";
      this.treeSaplingModelList[index].rewardSubTitle = "";
      this.treeSaplingModelList[index].rewardTitle = "";
      this.treeSaplingModelList[index].rewardCouponInfo = {};
      this.treeSaplingModelList[index].couponInfoList = [];
    },
    radioChange(e, index) {
      this.treeSaplingModelList[index].rewardSubTitle = "";
      this.treeSaplingModelList[index].rewardCouponInfo = {};
      this.treeSaplingModelList[index].couponInfoList = [];
      switch (e) {
        case 2:
        case 3:
          this.treeSaplingModelList[index].rewardEnergy = "";
          this.treeSaplingModelList[index].rewardTitle = "";
          break;
      }
    },

    doSelectCoupon(data) {
      if (!data || !data.returnItem) {
        this.$message.error("请选择券");
        return;
      }
      this.treeSaplingModelList[this.treeIndex].couponInfoList.push({
        ruleID: data.returnItem.ID,
        ruleNo: data.returnItem.RuleNo,
        type: data.returnItem.Type,
        typeName: data.returnItem.TypeName,
        couponName: data.returnItem.Name,
        subName: data.returnItem.Subtitle,
        putInCount: "",
        remainCount: "",
        mallOrShopName: data.returnItem.MallOrShopName,
        storeCount: data.returnItem.StoreCount,
        storeOverCount: data.returnItem.StoreOverCount,
        rewardCount: 0,
        putID: "",
        ruleID: data.returnItem.ID,
        hasPwdForVerify: data.returnItem.IsPwdForVerify,
        couponYXQ: data.returnItem.YXQ,
        updatePutInCount: "",
        sendCount: 1
      });
      this.showSelectCouponVisible = false;
    },

    saveConfig() {
      this.invalidate = this.checkData();
      if (this.invalidate) {
        this.$message.error("请填写完整数据");
        return;
      }
      let postData = JSON.parse(JSON.stringify(this.treeSaplingModelList));
      postData.forEach(ele => {
        if (ele.rewardType == 3 && ele.couponInfoList?.length) {
          ele.rewardCouponInfo = JSON.parse(JSON.stringify(ele.couponInfoList[0]));
        }
        delete ele.couponInfoList;
        delete ele.checked;
        delete ele.disabled;
      });
      UpdateSaplingConfig({ treeSaplingModelList: postData }).then(res => {
        if (res.m == 1) {
          if (res.d.bizCode == 1) {
            this.$router.push({
              path: "/a/custom/hj/green/basic/config",
              query: { type: 3, mallid: this.mallId }
            });
            this.$message.success("保存成功");
          }
        } else {
          this.$message.error(res.e);
        }
      });
    },
    checkData() {
      // 使用更具描述性的变量名，提高代码可读性
      let hasEmptyData = false;

      // 遍历树苗模型列表，检查每个元素的数据是否完整
      this.treeSaplingModelList.forEach((sapling, index) => {
        // 检查基础数据是否为空
        if (this.isBasicDataMissing(sapling, index)) {
          hasEmptyData = true;
          return;
        }

        // 如果奖励被选中，进一步检查奖励数据是否完整
        if (sapling.checked && this.isRewardDataMissing(sapling)) {
          hasEmptyData = true;
          return;
        }
      });

      return hasEmptyData;
    },

    // 检查树苗基础数据是否缺失
    isBasicDataMissing(sapling, index) {
      const requiredFields = [
        "saplingEnergy",
        "treeName",
        "saplingImage",
        "youngTreeEnergy",
        "youngTreeImage",
        "treeEnergy",
        "treeImage"
      ];
      if (index == 0) {
        requiredFields.shift();
      }

      // 使用数组的some方法检查是否有字段为空
      return requiredFields.some(field => !sapling[field]);
    },

    // 检查树苗奖励数据是否缺失
    isRewardDataMissing(sapling) {
      const { rewardType, rewardEnergy, rewardTitle, rewardSubTitle, couponInfoList } = sapling;

      // 根据奖励类型检查相应的字段是否为空
      switch (rewardType) {
        case 1:
          return !rewardEnergy || !rewardTitle || !rewardSubTitle;
        case 2:
          return !rewardTitle || !rewardSubTitle;
        case 3:
          return (
            !couponInfoList.length ||
            (couponInfoList.length && !couponInfoList[0].putInCount && !couponInfoList[0].putID)
          );
        default:
          return true; // 如果奖励类型未定义，视为数据缺失
      }
    }
  },
  mounted() {}
};
</script>
<style scoped>
.input-lay {
  width: 80px;
  &.mar {
    margin: 0 10px;
    width: 110px;
  }
}
.radio-lay {
  display: flex;
  flex-direction: column;
  .item {
    margin-bottom: 15px;
    .reward-lay {
      display: flex;
      flex-direction: column;
      margin: 10px 0 0 23px;
    }
  }
}
::v-deep .el-form-label-ex .el-form-item__label {
  margin-top: 52px;
}
.el-container {
  width: 70%;
  text-align: left;
}
.el-header {
  background-color: #eae3da;
  text-align: left;
  line-height: 60px;
}

.el-main {
  text-align: left;
  line-height: 160px;
}
.stage_lay {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.pic_lay {
  display: flex;
  flex-direction: column;
  align-items: center;
  position: relative;
}
.error-txt {
  position: absolute;
  top: 90px;
  left: 40px;
  color: #f56c6c;
  &.pic {
    left: 50%;
    transform: translateX(-50%);
  }
}
</style>

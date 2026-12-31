<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-form :model="entity" :rules="rules" ref="entity" label-width="170px" class="form">
        <div class="mg-tit-bar-h2">
          <h3>商品属性</h3>
        </div>

        <el-form-item label="商品名称：" prop="title">
          <el-input
            maxlength="50"
            v-model="entity.title"
            placeholder="请输入商品名称"
            :disabled="entity.status != null"
          ></el-input>
        </el-form-item>
        <el-form-item label="备注：" prop="remarks">
          <el-input v-model="entity.remarks" placeholder="请输入备注"></el-input>
        </el-form-item>

        <el-form-item label="展示时间：" prop="showStartTime">
          <custom-date-time
            ref="custombeginEnd"
            v-model="entity"
            beginKey="showStartTime"
            endKey="showEndTime"
            :disabled="entity.status != null"
          ></custom-date-time>
        </el-form-item>

        <el-form-item label="预约时间：" prop="startTime">
          <custom-date-time
            ref="custombeginEnd"
            v-model="entity"
            beginKey="startTime"
            endKey="endTime"
            :disabled="entity.status != null"
          ></custom-date-time>
        </el-form-item>

        <el-form-item label="开奖时间：" prop="drawTime">
          <el-date-picker
            value-format="yyyy-MM-dd HH:mm:ss"
            v-model="entity.drawTime"
            type="datetime"
            placeholder="开奖时间"
            :disabled="entity.status != null"
            clearable
          >
          </el-date-picker>
        </el-form-item>

        <el-form-item label="是否支持白名单兑换：" prop="hasWhiteList">
          <el-switch v-model="entity.hasWhiteList"></el-switch>
        </el-form-item>

        <el-form-item label="所需积分：" prop="bonus">
          <el-input
            v-model="entity.bonus"
            placeholder="请输入兑换所需积分"
            type="text"
            min="0"
            maxlength="8"
            oninput="value=value.replace(/^(0+)|[^\d]+/g,'')"
            :disabled="entity.status != null"
          ></el-input>
        </el-form-item>

        <el-form-item label="等级限制：" prop="memberCardConfigList">
          <el-checkbox-group v-model="entity.memberCardConfigList">
            <el-checkbox
              v-for="cardInfo in memberCardList"
              :label="cardInfo.id"
              :key="cardInfo.id"
              :disabled="entity.status != null"
              >{{ cardInfo.title }}</el-checkbox
            >
          </el-checkbox-group>
        </el-form-item>

        <el-form-item label="权重：" prop="rank">
          <el-input-number v-model="entity.rank" :min="1" label="请输入权重"></el-input-number>
        </el-form-item>

        <el-form-item label="列表图片：" prop="image">
          <custom-upload
            :height="330"
            :width="330"
            :check="false"
            :ShowSty="{
              width: 200,
              height: 200
            }"
            fKey="image"
            v-model="entity"
          ></custom-upload>
          <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >建议上传图片宽度尺寸为330PX的图片</span
          >
        </el-form-item>
        <el-form-item label="详情头图：" prop="detailImage">
          <custom-upload
            :height="750"
            :width="750"
            :check="false"
            :ShowSty="{
              width: 350,
              height: 350
            }"
            fKey="detailImage"
            v-model="entity"
          ></custom-upload>
          <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >建议上传图片宽度尺寸为750PX的图片</span
          >
        </el-form-item>

        <el-form-item label="商品介绍：" prop="detail">
          <quill-editor :height="220" v-model="entity.detail"></quill-editor>
        </el-form-item>

        <div class="mg-tit-bar-h2">
          <h3>商品规格</h3>
        </div>
                <el-form-item label="一级规格展示名称：" prop="oneSpecName">
          <el-input
            maxlength="15"
            v-model="entity.oneSpecName"
            placeholder="请输入一级规格展示名称"
            :disabled="entity.status != null"
          ></el-input>
        </el-form-item>

         <el-form-item label="二级规格展示名称：" prop="twoSpecName">
          <el-input
            maxlength="15"
            v-model="entity.twoSpecName"
            placeholder="请输入二级规格展示名称"
            :disabled="entity.status != null"
          ></el-input>
        </el-form-item>

        <el-form-item label="商品规格：" prop="couponList">
          <el-button
            type="text"
            icon="el-icon-plus"
            @click="showAddSpecView(true, 0)"
            :disabled="entity.status != null"
            >添加商品规格</el-button
          >
        </el-form-item>

        <el-form-item prop="goodsSpecList" style="width: 100%">
          <el-table
            :data="goodsSpecList"
            class="list-table"
            border
            stripe
            :span-method="objectSpanMethod"
          >
            <el-table-column prop="oneSpecName" label="一级规格"></el-table-column>
            <el-table-column prop="twoSpecName" label="二级规格"></el-table-column>
            <el-table-column prop="specNum" label="库存">
              <template slot-scope="{ row }">
                <el-input
                  v-if="entity.status == 0"
                  type="number"
                  min="0"
                  v-model="row.specNum"
                  placeholder="请输入库存"
                  oninput="value=value.replace(/^(0+)|[^\d]+/g,'')"
                  @change="specNumChange(row)"
                ></el-input>
                <span v-else>{{ row.specNum }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="" label="操作" width="120" fixed="right">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="default"
                  @click="showAddSpecView(false, row.oneSpecIndex)"
                  :disabled="entity.status != null"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="default"
                  @click="removeSpec(row.oneSpecIndex)"
                  :disabled="entity.status != null"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>

        <el-form-item label="总投放库存：" prop="storeCount">
          <el-input disabled type="number" min="0" v-model="entity.storeCount"></el-input>
        </el-form-item>

        <el-form-item label="券列表：" prop="couponList">
          <el-button
            size="small"
            icon="el-icon-plus"
            @click="showSelectCouponView()"
            type="primary"
            :disabled="entity.status != null"
            >选择券</el-button
          >
        </el-form-item>

        <el-form-item prop="couponList" style="width: 100%">
          <el-table :data="couponInfoList" class="list-table" stripe>
            <el-table-column prop="mallOrShopName" label="发放方名称" width="100"></el-table-column>
            <el-table-column prop="ruleNo" label="券编号" max-width="200"></el-table-column>
            <el-table-column prop="couponName" label="券名称" max-width="250"></el-table-column>
            <el-table-column prop="storeCount" label="总库存" width="80"></el-table-column>
            <el-table-column prop="storeOverCount" label="总可用" width="80"></el-table-column>
            <el-table-column prop="" label="操作" width="80" fixed="right">
              <template slot-scope="{ $index }">
                <el-button
                  type="text"
                  size="default"
                  @click="removeHandle($index)"
                  :disabled="entity.status != null"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>

        <div class="mg-tit-bar-h2">
          <h3>分享配置</h3>
        </div>
        <el-form-item label="小程序分享图：" prop="shareImage">
          <custom-upload
            :height="330"
            :width="330"
            :check="false"
            :ShowSty="{
              width: 200,
              height: 200
            }"
            fKey="shareImage"
            v-model="entity"
          ></custom-upload>
          <span
            class="el-upload__tip"
            style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px"
            >建议上传图片宽度尺寸为330PX的图片</span
          >
        </el-form-item>
        <el-form-item label="转发标题：" prop="shareTitle">
          <el-input v-model="entity.shareTitle" placeholder="请输入转发标题"></el-input>
        </el-form-item>
        <el-form-item label="转发内容：" prop="shareContent">
          <el-input v-model="entity.shareContent" placeholder="请输入转发内容"></el-input>
        </el-form-item>

        <el-form-item>
          <el-button @click="Save" type="primary" size="medium" class="wd-80">提交</el-button>
          <el-button @click="cancelForm()" size="medium" plain class="wd-80">取消</el-button>
        </el-form-item>
      </el-form>
    </div>

    <!-- 券 弹框 -->
    <el-dialog
      width="80%"
      height="800px"
      title="选择券"
      :visible.sync="showSelectCoupon"
      append-to-body
    >
      <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="SelectCoupon"> </coupon>
    </el-dialog>

    <!-- 商品规格弹框 -->
    <el-dialog
      width="40%"
      height="800px"
      title="商品一级规格"
      :visible.sync="dialogShowAddSpecVisible"
      v-if="dialogShowAddSpecVisible"
      append-to-body
    >
      <el-form
        label-position="right"
        label-width="150px"
        :model="editOneSpecModel"
        ref="editOneSpecModel"
      >
        <el-form-item
          label="规格名称："
          prop="specName"
          :rules="{ required: true, message: '请输入规格名称', trigger: 'change' }"
        >
          <el-input v-model="editOneSpecModel.specName" placeholder="请输入规格名称"></el-input>
        </el-form-item>

        <el-form-item label="开启二级规格：" prop="hasSecondSpec">
          <el-switch v-model="editOneSpecModel.hasSecondSpec"></el-switch>
        </el-form-item>

        <el-form-item
          label="库存："
          prop="specNum"
          v-if="editOneSpecModel.hasSecondSpec != true"
          :rules="{ required: true, message: '请输入库存', trigger: 'change' }"
        >
          <el-input
            type="text"
            min="0"
            v-model="editOneSpecModel.specNum"
            oninput="value=value.replace(/^(0+)|[^\d]+/g,'')"
            placeholder="请输入库存"
          ></el-input>
        </el-form-item>

        <el-form-item label="" prop="secondSpec" v-if="editOneSpecModel.hasSecondSpec == true">
          <el-button
            type="text"
            icon="el-icon-plus"
            @click="addSecondSpec()"
            :disabled="entity.status != null"
            >新增规格</el-button
          >

          <el-table :data="editOneSpecModel.secondSpec" class="list-table" stripe>
            <el-table-column prop="specId" label="规格标识" width="120"></el-table-column>
            <el-table-column prop="specName" label="规格名">
              <template slot-scope="{ row }">
                <el-input
                  v-model="row.specName"
                  placeholder="规格名称"
                  autocomplete="off"
                  style="width: 90%"
                ></el-input>
              </template>
            </el-table-column>
            <el-table-column prop="specNum" label="库存">
              <template slot-scope="{ row }">
                <el-input
                  type="text"
                  min="0"
                  v-model="row.specNum"
                  oninput="value=value.replace(/^(0+)|[^\d]+/g,'')"
                  placeholder="库存"
                  style="width: 90%"
                ></el-input>
              </template>
            </el-table-column>
            <el-table-column
              prop=""
              label="操作"
              fixed="right"
              width="60"
              v-if="entity.status == null"
            >
              <template slot-scope="{ row, $index }">
                <el-button type="text" size="default" @click="delSecondSpec(row.id, $index)"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>

        <el-form-item>
          <el-button size="small" type="primary" @click="doSaveSpec()">保存</el-button>
          <el-button size="small" @click="dialogShowAddSpecVisible = false">取消</el-button>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>

<script>
import { GetDrawLotsDetail, SaveDrawLotsInfo } from "@/api/wy-api";
import { GetMemberCardConfig } from "@/api/hj-api";
import { mapGetters } from "vuex";
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import { formatImgUrl } from "@/utils";
import QuillEditor from "@/components/QuillEditor";
import coupon from "@/components/Coupon";

export default {
  components: {
    customUpload,
    customDateTime,
    QuillEditor,
    coupon
  },
  data() {
    return {
      objConfig: {
        url:
          process.env.VUE_APP_COUPON_MP +
          "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
          this.$store.getters.mallId +
          '&platformsToShow="1,3"&orgurl='
      },
      memberCardList: [],
      showSelectCoupon: false,
      dialogShowAddSpecVisible: false,
      CardList: [],
      selectCardList: [],
      rules: {
        title: [{ required: true, message: "请输入抽签商品标题", trigger: "blur" }],
        showStartTime: [{ required: true, message: "请输入展示时间段", trigger: "blur" }],
        showEndTime: [{ required: true, message: "请输入展示时间段", trigger: "blur" }],
        startTime: [{ required: true, message: "请输入预约时间段", trigger: "blur" }],
        endTime: [{ required: true, message: "请输入预约时间段", trigger: "blur" }],
        drawTime: [{ required: true, message: "请输入开奖时间", trigger: "blur" }],
        bonus: [{ required: true, message: "请输入所需积分", trigger: "blur" }],
        image: [{ required: true, message: "请上传列表图片", trigger: "blur" }],
        detailImage: [{ required: true, message: "请上传商品头图", trigger: "blur" }],
        detail: [{ required: true, message: "请输入潮物介绍", trigger: "blur" }]
        // goodsSpecList: [{ required: true, message: "请输入商品规格", trigger: "blur" }]
      },
      entity: {
        id: 0,
        couponInfo: null,
        memberCardConfigList: [],
        goodsSpecModelList: [],
        hasWhiteList: false,
        bonus: 0,
        rank: 0,
        storeCount: 0,
        updatePutInCount: 0,
        title: null,
        showStartTime: null,
        showEndTime: null,
        startTime: null,
        endTime: null,
        drawTime: null,
        image: null,
        detailImage: null,
        detail: null,
        oneSpecName: null,
        twoSpecName: null,
        shareImage: null,
        shareTitle: null,
        shareContent: null,
        status: null
      },
      oldStoreCount: 0,
      couponInfoList: [],
      goodsSpecList: [],
      editOneSpecModel: {
        specId: "",
        specName: "",
        specNum: "",
        hasSecondSpec: false,
        secondSpec: []
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.entity.id = this.$route.query.id || "0";
    if (this.$route.query.id) {
      GetDrawLotsDetail({ id: this.$route.query.id }).then(response => {
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.entity = response.d.data;
          this.oldStoreCount = this.entity.storeCount;
          if (this.entity.couponInfo != null) {
            this.couponInfoList.push(this.entity.couponInfo);
          }
          this.arrangeGoodsSpecModelList();
        }
      });
    }
    this.getMemberCardConfig();
  },
  methods: {
    formatImgUrl: formatImgUrl,
    specNumChange(row) {
      // debugger;
      // console.log(this.entity.goodsSpecModelList);
      this.entity.goodsSpecModelList.forEach((item, index) => {
        if (item.hasSecondSpec) {
          item.secondSpec.forEach((sModel, sIndex) => {
            if (sModel.specId == row.specId) {
              sModel.specNum = row.specNum;
            }
          });
        } else {
          item.specNum = row.specNum;
        }
      });
      this.arrangeGoodsSpecModelList();
    },
    arrangeGoodsSpecModelList() {
      if (this.entity.goodsSpecModelList != null && this.entity.goodsSpecModelList.length > 0) {
        //处理 列表
        this.goodsSpecList = [];
        this.entity.goodsSpecModelList.forEach((item, index) => {
          if (item.hasSecondSpec) {
            var secondLength = item.secondSpec.length;
            item.secondSpec.forEach((sModel, sIndex) => {
              var specModel = {
                oneSpecName: item.specName,
                oneSpecIndex: index,
                twoSpecName: sModel.specName,
                specNum: sModel.specNum,
                specId: sModel.specId,
                hasSecondSpec: true
              };
              if (sIndex == 0) {
                specModel.twoSpecLength = secondLength;
              }
              this.goodsSpecList.push(specModel);
            });
          } else {
            var specModel = {
              oneSpecName: item.specName,
              oneSpecIndex: index,
              twoSpecName: "--",
              specNum: item.specNum,
              specId: item.specId,
              hasSecondSpec: false
            };
            this.goodsSpecList.push(specModel);
          }
        });
        // 处理投放量
        this.entity.storeCount = 0;
        this.goodsSpecList.forEach(item => {
          this.entity.storeCount += parseInt(item.specNum);
        });
        //获取券投放变更数量
        this.entity.updatePutInCount = this.entity.storeCount - this.oldStoreCount;
      } else {
        this.entity.storeCount = 0;
        this.goodsSpecList = [];
        this.entity.goodsSpecModelList = [];
      }
    },
    removeSpec(rowIndex) {
      this.entity.goodsSpecModelList.splice(rowIndex, 1);
      this.arrangeGoodsSpecModelList();
    },
    showAddSpecView(isAdd, rowIndex) {
      debugger
      if (isAdd) {
        this.editOneSpecModel = {
          isAdd: true,
          specId: "",
          specName: "",
          specNum: "",
          hasSecondSpec: false,
          secondSpec: []
        };
        this.dialogShowAddSpecVisible = true;
      } else {
        if (
          this.entity.goodsSpecModelList != null &&
          this.entity.goodsSpecModelList.length >= rowIndex
        ) {
          var specModel = this.entity.goodsSpecModelList[rowIndex];
          this.editOneSpecModel = specModel;
          this.editOneSpecModel.isAdd = false;
          this.dialogShowAddSpecVisible = true;
        }
      }
    },
    objectSpanMethod({ row, column, rowIndex, columnIndex }) {
      // console.log(row);
      // console.log(column);
      // console.log("rowIndex =" + rowIndex + "-----" + columnIndex);
      // debugger;
      if ((columnIndex === 0 || columnIndex == 3) && row.hasSecondSpec) {
        if (row.twoSpecLength) {
          return {
            rowspan: row.twoSpecLength,
            colspan: 1
          };
        } else {
          return {
            rowspan: 0,
            colspan: 0
          };
        }
      }
    },
    doSaveSpec() {
      debugger;
      this.$refs.editOneSpecModel.validate(valid => {
        if (valid) {
          if (this.editOneSpecModel) {
            if (this.editOneSpecModel.hasSecondSpec) {
              if (
                this.editOneSpecModel.secondSpec == null ||
                this.editOneSpecModel.secondSpec.length <= 0
              ) {
                this.$message.error("请输入二级规格信息");
                this.dialogShowAddSpecVisible = true;
                return false;
              }
              for (let key in this.editOneSpecModel.secondSpec) {
                var item = this.editOneSpecModel.secondSpec[key];
                if (
                  item.specName == "" ||
                  item.specName == null ||
                  item.specNum == "" ||
                  item.specNum == null
                ) {
                  this.$message.error("请输入规格名称及库存");
                  this.dialogShowAddSpecVisible = true;
                  return false;
                }
              }
            } else {
              this.editOneSpecModel.secondSpec = [];
            }
          }

          if (this.entity.goodsSpecModelList == null) {
            this.entity.goodsSpecModelList = [];
          }
          debugger;
          if (this.editOneSpecModel.isAdd) {
            this.entity.goodsSpecModelList.push(this.editOneSpecModel);
          }
          this.dialogShowAddSpecVisible = false;
          this.arrangeGoodsSpecModelList();
        } else {
          this.dialogShowAddSpecVisible = true;
        }
      });
    },
    delSecondSpec(row, index) {
      this.editOneSpecModel.secondSpec.splice(index, 1);
    },
    addSecondSpec() {
      var second = {
        specId: "",
        specName: "",
        specNum: ""
      };
      this.editOneSpecModel.secondSpec.push(second);
    },
    removeHandle(index) {
      this.couponInfoList.splice(index, 1);
      this.entity.couponInfo = null;
    },
    showSelectCouponView() {
      if (this.couponInfoList.length >= 1) {
        this.$message.error("只可以配置一张券");
        return false;
      }
      this.showSelectCoupon = true;
    },
    getMemberCardConfig() {
      GetMemberCardConfig({}).then(response => {
        this.loading = false;
        if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
          this.memberCardList = response.d.data;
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
      this.couponInfoList.push(this.editCouponInfo);
      this.entity.couponInfo = this.editCouponInfo;
    },
    cancelForm() {
      this.$router.go(-1);
    },
    Save() {
      let self = this;
      self.$refs.entity.validate(valid => {
        if (valid) {
          debugger;
          //验证 规格不能为空
          if (
            self.entity.goodsSpecModelList == null ||
            self.entity.goodsSpecModelList.length <= 0
          ) {
            this.$message.error("请输入规格及库存信息");
            return false;
          }
          if (self.entity.couponInfo == null) {
            this.$message.error("请选择需要投放的券");
            return false;
          }
          if (self.oldStoreCount != self.entity.storeCount) {
            self.entity.updatePutInCount = self.entity.storeCount - self.oldStoreCount;
          }
          self.entity.mallID = self.mallId;
          SaveDrawLotsInfo(self.entity).then(res => {
            if (res.m == 1 && res.d.bizCode == 1) {
              self.$message.success({
                message: "保存成功！",
                onClose: () => {
                  setTimeout(() => {
                    self.$router.go(-1);
                  }, 500);
                }
              });
            } else {
              self.$message.error(res.d.msg);
            }
          });
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    }
  }
};
</script>
<style scoped lang="scss">
.form {
  margin-left: 60px;
  margin-top: 20px;
  width: 880px;
}
.line {
  position: relative;
}
.mg-tit-bar-h2 {
  display: flex;
  justify-content: space-between;
  height: 35px;
  line-height: 35px;
  padding: 0px 20px;
  background-color: #eeeeee;
  margin-bottom: 10px;
  h2 {
    margin: 0px;
    font-size: 15px;
    color: #303133;
  }
  .text-btn {
    font-size: 16px;
    color: #409eff;
    cursor: pointer;
    i {
      font-size: 18px;
      margin-right: 3px;
    }
  }
  .act {
    margin: 9px 15px 0 0;
  }
}
</style>
<template>
  <div class="app-container">
    <el-row class="top">
      <el-col :span="5"><span class="totalTip">
          本次消费金额<span class="content">{{ TotalAmount }}<span>元</span></span>
        </span></el-col>
      <el-col :span="6" v-if="canAction">
        <span class="totalTip">
          剩余活动库存<span class="content">{{ surplus }}<span>次</span></span>
        </span>
      </el-col>
    </el-row>

    <el-row v-for="(item, index) in entity.Consumes" :key="index" class="Consumecontent"
      :style="{ 'margin-top': index == 0 ? '' : '10px' }">
      <el-row>
        <el-col :span="24">
          <div class="contentTop">第{{ index + 1 }}笔消费</div>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="7">
          <div class="grid-content bg-purple">
            <customUpload :needPre="!canAction" :style="{
        width: '450px',
        height: '500px',
        transform: `rotate(${item.transform}deg)`
      }" v-model="entity.Consumes[index]" fKey="Photo" :ShowSty="{
        width: '450',
        height: '450'
      }" :check="false" :Iconfontsize="60" :PreviewSrcList="imgList(index)"
              :preSize="{ width: 2732, height: 2048 }">
            </customUpload>
            <!-- <div class="takpic">
              <i class="el-icon-refresh-left uppicbtn" @click="transform(item, -90)">向左旋转</i>
              <el-button
                :disabled="!canAction"
                class="uppicbtn"
                @click="
                  curritem = item;
                  $refs.camera.open();
                "
                type="primary"
                >拍照</el-button
              >
              <el-upload
                :disabled="!canAction"
                class="uppicbtn"
                action="#"
                :show-file-list="false"
                :http-request="
                  obj => {
                    return handleiconSuccess(obj, item);
                  }
                "
              >
                <el-button :disabled="!canAction" type="primary">上传</el-button>
              </el-upload>
              <i class="el-icon-refresh-right uppicbtn" @click="transform(item, 90)">向右旋转</i>
            </div> -->
          </div>
        </el-col>
        <el-col :offset="2" :span="14">
          <div class="grid-content bg-purple-light">
            <el-form :model="item" :rules="rules" :ref="`ruleForm_${index}`" label-width="130px">
              <el-form-item label="会员卡号/手机号" prop="Mobile">
                <el-input :disabled="item.orderId !== undefined" @blur="Mobileblur(item)" placeholder="会员卡号/手机号"
                  v-model="item.Mobile" clearable></el-input>
              </el-form-item>
              <el-form-item label="" v-if="item.cardID">
                <el-row>
                  <el-col :span="9">会员卡号：{{ item.CardNo }}({{ item.CardTitle }})</el-col>
                  <el-col :span="8">手机号码：{{ item.Mobile }} </el-col>
                </el-row>
                <el-row>
                  <el-col :span="9">会员姓名：{{ item.UserName }}</el-col>
                  <el-col :span="8"> 当前积分：{{ item.Bouns }}积分 </el-col>
                </el-row>
                <el-row>
                  <el-col :span="9">昵称：{{ item.NickName }}</el-col>
                  <el-col :span="8"> 开卡时间：{{ item.ApplyTime }} </el-col>
                </el-row>
              </el-form-item>
              <el-form-item label="消费时间" prop="ConsumeTime">
                <el-date-picker :disabled="item.orderId !== undefined" v-model="item.ConsumeTime"
                  :style="{ width: '100%' }" type="date" placeholder="消费时间" clearable>
                </el-date-picker>
              </el-form-item>
              <el-form-item label="消费金额" prop="Amount">
                <el-input-number :disabled="item.orderId !== undefined" v-model="item.Amount" :style="{ width: '100%' }"
                  placeholder="请输消费金额" :controls="false" @change="AmountChange" clearable></el-input-number>
              </el-form-item>
              <el-form-item label="商户" prop="ShopId">
                <CustomvagueInput :disabled="item.orderId !== undefined" @keyup="vagueInputKeyUp"
                  @SelctItem="ShopSelect(arguments, item)" :Options="ShopList" OptionKey="Name" v-model="item.ShopName"
                  placeholder="请选择商户" OptionValue="ID"></CustomvagueInput>
                <!-- <el-select
                  @change="ShopSelect(item)"
                  v-model="item.ShopId"
                  @focus="LoadShop('')"
                  filterable
                  clearable
                  remote
                  reserve-keyword
                  placeholder="请选择商户"
                  :remote-method="LoadShop"
                  :loading="LoadShoploading"
                  :style="{ width: '100%' }"
                >
                  <el-option
                    v-for="shop in ShopList"
                    :key="shop.ID"
                    :label="`${shop.Name}`"
                    :value="shop.ID"
                  >
                    <span style="float: left">
                      <el-image v-if="shop.Logo" :src="formatImgUrl(shop.Logo, 45, 45)"></el-image
                    ></span>
                    <span style="float: right; color: #8492a6; font-size: 13px"
                      >{{ shop.Name }}
                    </span>
                  </el-option>
                </el-select> -->
              </el-form-item>
              <el-form-item label="支付方式" prop="PayType">
                <el-select :disabled="item.orderId !== undefined" v-model="item.PayType" filterable clearable
                  reserve-keyword placeholder="请选择支付方式" :style="{ width: '100%' }">
                  <el-option v-for="pays in PyaTypes" :key="pays.value" :label="`${pays.Name}`" :value="pays.value">
                  </el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="交易流水号" prop="SerialNumber">
                <el-input :disabled="item.orderId !== undefined" v-model="item.SerialNumber" placeholder="交易流水号">
                </el-input>
              </el-form-item>
              <el-form-item label="备注" prop="Remark">
                <el-input :disabled="item.orderId !== undefined" type="textarea" :autosize="{ minRows: 3 }"
                  v-model="item.Remark" placeholder="备注"></el-input>
              </el-form-item>
              <el-form-item>
                <el-button type="primary" :disabled="item.orderId !== undefined"
                  v-if="entity.Consumes.length > 1 && canAction" @click="delItem(index)">删除
                </el-button>
                <el-button type="primary" :disabled="item.orderId !== undefined" @click="SaveItem(item, index)">保存
                </el-button>
              </el-form-item>
            </el-form>
          </div>
        </el-col>
      </el-row>
    </el-row>

    <el-row class="Consumecontent foot">
      <el-col :span="24">
        <el-row>
          <el-col class="bg-purple-dark" :span="18">
            <strong @click="addConsume" v-if="canAction">
              <i class="el-icon-circle-plus-outline"></i>添加一笔消费
            </strong>
          </el-col>
        </el-row>
        <el-divider></el-divider>
        <el-row>
          <el-col class="footaction" :span="18">
            <span> 优惠券： </span>
            <el-select @change="RuleSelect" v-model="entity.RuleId" filterable placeholder="请选择">
              <el-option v-for="rule in AllRules" :key="rule.Id" :value="rule.Id" :label="rule.Name" :disabled="!(
          TotalAmount >= rule.Amount &&
          (entity.Consumes.length <= rule.Count || rule.Count == 0)
        )
        "></el-option>
            </el-select>
            <el-button type="primary" v-if="canAction" @click="Save" class="submitbtn">提交
            </el-button>
          </el-col>
        </el-row>
      </el-col>
    </el-row>
    <!-- <camera-upload
      ref="camera"
      v-model="curritem"
      fKey="Photo"
      :width="400"
      :height="500"
    ></camera-upload> -->
    <el-dialog title="提示" :close-on-click-modal="false" :close-on-press-escape="false" :show-close="false"
      :visible.sync="showConfirm" width="30%">
      <span>请确认填写内容是否正确</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="cancelSub">取 消</el-button>
        <el-button :disabled="Confirmdisabled" :loading="submitbtnloading" type="primary" @click="ConfirmOk">{{ okText }}</el-button>
      </span>
    </el-dialog>




  </div>
</template>

<script>
import { mapGetters } from "vuex";
// import CameraUpload from "@/components/CameraUpload";
import customUpload from "@/components/customUpload";
import CustomvagueInput from "@/components/CustomvagueInput";

import {
  IFCConsumeGetConfig,
  SaveConsume,
  SendCoupon,
  IFCConsumeGetDetail
} from "@/api/ifc-api";
import { AuthBaseGetShopList, AuthBaseGetCheckUserBonusAdd } from "@/api/custom";
import { formatImgUrl, uploadSuccess } from "@/utils";

export default {
  components: {
    // CameraUpload,
    customUpload,
    CustomvagueInput
  },
  data() {
    return {
      surplus: null,
      canAction: true,
      LoadShoploading: false,
      PyaTypes: [
        { Name: "现金", value: 1 },
        { Name: "支付宝", value: 2 },
        { Name: "微信", value: 3 },
        { Name: "银行卡", value: 4 },
        { Name: "平安付", value: 5 },
        { Name: "点评", value: 6 },
        { Name: "其他", value: 7 },
        { Name: "QQ钱包", value: 8 },
        { Name: "银联云支付", value: 9 },
        { Name: "支票", value: 10 },
        { Name: "储值卡", value: 11 },
        { Name: "优惠券", value: 12 }
      ],
      AllRules: [],
      entity: {
        RuleName: "",
        RuleId: null,
        Consumes: [
          {
            cardID: null,
            Mobile: "",
            CardTitle: "金卡",
            NickName: null,
            CardNo: "",
            Bouns: null,
            ConsumeTime: new Date(),
            Amount: null,
            ShopId: null,
            ShopName: "",
            PayType: null,
            SerialNumber: "",
            Remark: "",
            Photo: "",
            transform: 0
          }
        ]
      },
      curritem: null,
      cameraImg: {
        path: ""
      },
      rules: {
        Mobile: [{ required: true, message: "请输入会员手机号", trigger: "blur" }],
        ConsumeTime: [{ required: true, message: "请选择消费日期", trigger: "blur" }],
        Amount: [{ required: true, message: "请输入消费金额", trigger: "blur" }],
        ShopId: [{ required: true, message: "请选择商户", trigger: "change" }],
        SerialNumber: [{ required: true, message: "请输入交易流水号", trigger: "change" }]
      },
      ShopList: [],
      orderId: null,
      notAdd: true,
      submitbtnloading: false,
      showConfirm: false,
      Confirmdisabled: false,
      seconds: 5,
      secondInterval: null,
      visibilityStatus: false,
      RuleSelectsetInterval: null
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    TotalAmount() {
      let temp = 0;
      this.entity.Consumes.forEach(x => {
        temp += x.Amount;
      });
      return temp;
    },
    okText(){
      return (this.seconds < 5)?`确 定(${this.seconds})`:"确 定"
    }
  },
  created() {
    document.addEventListener('visibilitychange', this.handleVisibilityChange);
    document.addEventListener('webkitvisibilitychange', this.handleVisibilityChange);
    document.addEventListener('mozvisibilitychange', this.handleVisibilityChange);
    document.addEventListener('msvisibilitychange', this.handleVisibilityChange);
  },
  beforeDestroy() {
    document.removeEventListener('visibilitychange', this.handleVisibilityChange);
    document.removeEventListener('webkitvisibilitychange', this.handleVisibilityChange);
    document.removeEventListener('mozvisibilitychange', this.handleVisibilityChange);
    document.removeEventListener('msvisibilitychange', this.handleVisibilityChange);
    if (this.RuleSelectsetInterval) {
      clearInterval(this.RuleSelectsetInterval)
    }
  },
  mounted() {
    this.getConfig();
    if (this.$route.query.id) {
      this.canAction = false;
      IFCConsumeGetDetail({ ID: this.$route.query.id }).then(res => {
        res.d.Consumes.forEach(x => {
          x.transform = 0;
          if (this.ShopList.filter(l => l.ID == x.ShopId).length == 0) {
            this.ShopList.push({
              ID: x.ShopId,
              Name: x.ShopName
            });
          }
        });
        this.entity = res.d;
      });
    } else {
      this.RuleSelectsetInterval = setInterval(() => {
        this.RuleSelect(this.entity.RuleId);
      }, 3000);
    }
  },
  methods: {
    SaveItem(item, index) {
      this.$refs[`ruleForm_${index}`][0].validate(valid => {
        if (!valid) {
          return false;
        }
        item.orderId = this.orderId
        SaveConsume(item).then(res => {
          if (res.m == 1) {
            this.orderId = res.d
            this.notAdd = false
          }
        })
      });
    },
    vagueInputKeyUp(ShopName) {
      this.LoadShop(ShopName);
    },
    async handleiconSuccess(obj, item) {
      console.info(obj);
      try {
        let res = await uploadSuccess(obj, {});
        item.Photo = res.path;
        return true;
      } catch (err) {
        this.$message({ message: err, type: "warning" });
      }
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    Mobileblur(item) {
      if (item.Mobile) {
        AuthBaseGetCheckUserBonusAdd({ SearchKey: item.Mobile }).then(res => {
          if (res.m == 1) {
            item.Mobile = res.d.Mobile;
            item.CardTitle = res.d.CardTitle;
            item.Bouns = res.d.bonus;
            item.cardID = res.d.cardID;
            item.CardNo = res.d.CardNo;
            item.UserName = res.d.UserName;
            item.NickName = res.d.NickName;
            item.CreateTime = res.d.CreateTime;
            item.ApplyTime = res.d.ApplyTime;
          } else {
            item.Mobile = null;
            item.CardTitle = null;
            item.Bouns = null;
            item.cardID = null;
            item.CardNo = null;
          }
        });
      }
    },
    transform(item, val) {
      item.transform += val;
      if (Math.abs(item.transform) == 360) {
        item.transform = 0;
      }
    },
    addConsume() {
      if (this.notAdd) {
        this.$message.warning("请先保存消费")
        return
      }
      this.notAdd = true;
      let addentity = {
        cardID: null,
        Mobile: "",
        CardTitle: "",
        CardNo: "",
        Bouns: null,
        ConsumeTime: new Date(),
        Amount: null,
        ShopId: null,
        ShopName: "",
        PayType: null,
        SerialNumber: "",
        Remark: "",
        Photo: "",
        transform: 0
      };
      if (this.entity.Consumes && this.entity.Consumes[0].CardNo) {
        addentity.Mobile = this.entity.Consumes[0].Mobile;
        addentity.CardTitle = this.entity.Consumes[0].CardTitle;
        addentity.CardNo = this.entity.Consumes[0].CardNo;
        addentity.Bouns = this.entity.Consumes[0].Bouns;
        addentity.cardID = this.entity.Consumes[0].cardID;
        addentity.NickName = this.entity.Consumes[0].NickName;
      }
      this.entity.Consumes.push(addentity);
    },
    LoadShop(query) {
      // if (query) {
      AuthBaseGetShopList({ SearchKey: query }).then(res => {
        this.ShopList = res.d;
      });
      // } else {
      //   this.options = [];
      // }
    },
    delItem(index) {
      this.entity.Consumes.pop(index);
      this.notAdd = false
    },
    ConfirmOk() {
      this.submitbtnloading = true;
      let { RuleName, RuleId } = { ...this.entity }
      SendCoupon({ RuleName: RuleName, RuleId: RuleId, orderId: this.orderId }).then(res => {
        if (res.d) {
          this.$message({
            message: "保存成功，请用户稍后去券包查看！",
            type: "success",
            onClose: () => {
              this.$router.go(-1);
            }
          });
        } else {
          this.submitbtnloading = false;
        }
        this.notAdd = false
      })
    },
    cancelSub() {
      this.showConfirm = false;
      this.submitbtnloading = false;
      this.seconds = 5
      this.Confirmdisabled = false
      clearInterval(this.secondInterval)
    },
    Save() {
      if (this.notAdd) {
        this.$message.warning("请先保存消费")
        return
      }
      let isok = true;
      for (let i = 0; i < this.entity.Consumes.length; i++) {
        this.$refs[`ruleForm_${i}`][0].validate(valid => {
          if (!valid) {
            isok = false;
            return false;
          }
        });
      }
      if (isok) {
        if (!this.entity.RuleId) {
          this.$message.error("请选择优惠券");
          return;
        }
        let that = this;
        that.Confirmdisabled = true
        this.showConfirm = true
        this.secondInterval = setInterval(() => {
          if (that.seconds > 1) {
            that.seconds -= 1
          } else {
            that.seconds = 5
            that.Confirmdisabled = false
            clearInterval(that.secondInterval)
          }
        }, 1000);
      } else {
        return false;
      }
    },
    ShopSelect(selectitem, item) {
      if (selectitem.length > 0) {
        let temp = this.ShopList.filter(x => {
          if (x.ID == selectitem[0].ID) {
            return true;
          }
        });
        item.ShopName = temp[0].Name;
        item.ShopId = temp[0].ID;
      }
    },
    RuleSelect(v1) {
      if (v1 && !this.visibilityStatus) {
        this.getConfig(() => {
          let temp = this.AllRules.filter(x => {
            if (x.Id == v1) {
              return true;
            }
          });
          if (temp.length == 1) {
            this.surplus = temp[0].Frequency;
          } else {
            this.surplus = null;
          }
        });
      }
    },
    getConfig(fun) {
      IFCConsumeGetConfig({}).then(res => {
        this.AllRules = res.d.Rules.filter(x => x.Status == 1);
        if (fun) {
          fun();
        }
      });
    },
    AmountChange() {
      this.AllRules.forEach(x => {
        x.distance = this.TotalAmount - x.Amount;
      });
      let tempRule = this.AllRules.filter(x => {
        return x.distance >= 0;
      });
      tempRule = tempRule.sort((a, b) => {
        return a.distance - b.distance;
      });
      if (tempRule.length > 0) {
        this.entity.RuleId = tempRule[0].Id;
        this.entity.RuleName = tempRule[0].Name;
        this.RuleSelect(this.entity.RuleId);
      } else {
        this.entity.RuleId = null;
        this.entity.RuleName = null;
        this.RuleSelect(this.entity.RuleId);
      }
    },
    imgList(index) {
      let temp = [];
      for (let i = index; i < this.entity.Consumes.length; i++) {
        if (this.entity.Consumes[i].Photo) {
          temp.push(this.entity.Consumes[i].Photo)
        }
      }
      for (let j = 0; j < index; j++) {
        if (this.entity.Consumes[j].Photo) {
          temp.push(this.entity.Consumes[j].Photo)
        }
      }
      return temp;
    },
    handleVisibilityChange() {
      if (document.hidden || document.webkitHidden || document.mozHidden || document.msHidden) {
        this.visibilityStatus = true;
      } else {
        this.visibilityStatus = false;
      }
    }
  }
};
</script>
<style scoped lang="scss">
.app-container {
  background-color: #fff;

  .top {
    z-index: 20;
    height: 100px;
    background: #eeeeee;
    position: fixed;
    width: 100%;
    top: 60px;

    .totalTip {
      float: left;
      color: #666666;
      margin: 40px 0px 0px 60px;
      font-size: 20px;

      .content {
        margin-left: 10px;
        font-size: 30px;
        font-weight: 540;
        color: #333333;

        span {
          font-weight: 550;
          font-size: 21px;
          margin-left: 5px;
        }
      }
    }
  }

  .Consumecontent {
    margin-top: 90px;
    width: 96%;
    margin-left: 2%;

    .contentTop {
      margin-top: 20px;
      text-align: center;
      font-size: 25px;
      font-weight: 540;
      height: 60px;
    }

    .bg-purple {
      // border: #eeeeee 1px solid;
      text-align: center;
    }

    .bg-purple-light {
      padding: 30px;
    }

    .grid-content {
      border-radius: 4px;
      min-height: 500px;
    }

    .takpic {
      width: 100%;
      float: left;
      margin-top: 10px;

      .uppicbtn {
        margin-left: 40px;
        float: left;
      }

      i {
        margin-top: 10px;
      }

      i:hover {
        color: #44a0df;
        cursor: pointer;
      }
    }
  }

  .foot {
    .bg-purple-dark {
      margin-top: 0px;
      text-align: center;
      color: #44a0df;
      font-size: 16px;
      font-family: "Helvetica Neue";

      strong:hover {
        cursor: pointer;
      }
    }

    margin-top: 0px;

    .footaction {
      text-align: center;
      height: 80px;

      span {
        font-weight: 550;
      }

      ::v-deep .el-select--small {
        width: 300px;

        .el-input--small {
          .el-input__inner {
            background-color: #e8f6ff;
            color: #44a0df;

            &::-webkit-input-placeholder {
              color: #44a0df;
            }
          }
        }
      }
    }

    .submitbtn {
      margin-left: 20px;
      margin-bottom: 30px;
    }
  }
}

.el-divider--horizontal {
  margin: 10px 0;
}
</style>
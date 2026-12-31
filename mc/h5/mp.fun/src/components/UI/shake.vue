<template>
  <div class="shake">
      <div>
        <div class="box-t1">
            <div class="t">界面设置</div>
        </div>
        <!-- 界面设置 -->
        <div class="interface">
            <div class="interface-left">
            <div class="name">界面预览</div>
            <div class="phone-mould">
              <div class="phone-mould-li" @click="selectMould(1)"><el-button type="primary" plain>模板一</el-button></div>
              <div class="phone-mould-li" @click="selectMould(2)"><el-button type="primary" plain>模板二</el-button></div>
              <div class="phone-mould-li" @click="selectMould(3)"><el-button type="primary" plain>模板三</el-button></div>
              <div class="phone-mould-li" @click="selectMould(4)"><el-button type="primary" plain>模板四</el-button></div>
            </div>
            <div class="phone">
                <div class="phone-home"></div>
                <div class="phone-content">
                <!-- 中奖记录 -->
                <div
                    class="prize"
                    :style="{ top: interfaceObj.WinButtonMarginTop + 'px' }"
                >
                    <img
                    :src="
                        formatImgUrl(
                        interfaceObj.WinButtonImg,
                        48,
                        100,
                        3,
                        100,
                        'png'
                        )
                    "
                    alt=""
                    />
                </div>
                <div
                    class="phone-main"
                    :style="{
                    backgroundImage: `url(${formatImgUrl(
                        interfaceObj.BackGroundImg,
                        750,
                        750,
                        3,
                        100,
                        'png'
                    )}`,
                    backgroundColor: interfaceObj.BackGroundColor,
                    }"
                >
                    <div
                    class="wheel-main-content"
                    :style="{
                        marginTop: interfaceObj.PrizeAreaImgMarginTop + 'px',
                    }"
                    >
                    <div class="shake-hand"><img :src="formatImgUrl(interfaceObj.PrizeAreaImg, 750, 750, 3, 90, 'png')" alt=""></div>
                    <div class="hand-tip" :style="{ marginTop: interfaceObj.CuttingLineImg + 'px' }">
                        <img
                        :src="
                            formatImgUrl(
                            interfaceObj.StartButtonImg,
                            542,
                            130,
                            3,
                            90,
                            'png'
                            )
                        "
                        alt=""
                        />
                    </div>
                    </div>
                    <div class="wheel-tips" >
                    <div class="tips-top">
                        <div
                        class="text"
                        :style="{
                            fontSize:
                            interfaceObj.ChanceFontStyle.StandardFontSize +
                            'px',
                            color:
                            interfaceObj.ChanceFontStyle.StandardFontColor,
                        }"
                        >
                        <div class="text1">
                            <div class="doit"></div>
                            今日还有
                            <span
                                :style="{
                                fontSize:
                                    interfaceObj.ChanceFontStyle.NumberFontSize +
                                    'px',
                                color:
                                    interfaceObj.ChanceFontStyle.NumberFontColor,
                                }"
                                >6</span
                            >
                            次抽奖机会
                        </div>

                          <div class="tips-bottom" 
                            :style="{
                              fontSize:
                              interfaceObj.ChanceFontStyle.StandardFontSize +
                              'px',
                              color:
                              interfaceObj.ChanceFontStyle.StandardFontColor,
                          }">
                            已有<span
                            :style="{
                                fontSize:
                                    interfaceObj.ChanceFontStyle.NumberFontSize +
                                    'px',
                                color:
                                    interfaceObj.ChanceFontStyle.NumberFontColor,
                                }"
                            >112</span
                            >人参与
                        </div>
                        </div>
                        <div class="edit-tips-one" @click="editText(1)">
                        <i class="el-icon-edit"></i>修改
                        </div>
                    </div>
                    
                    </div>
                </div>
                </div>
            </div>
            </div>
            <div class="interface-right">
            <div class="name">界面设置</div>
            <!-- 界面的每一个item -->
            <div class="interface-item">
                <div class="interface-title">
                <div class="title-name">页面背景</div>
                </div>
                <div class="interface-upload">
                <el-upload
                    action="#"
                    :show-file-list="false"
                    class="avatar-uploader"
                    :data="{ name: 'BackGroundImg' }"
                    :http-request="uploadSuccessImg"
                >
                    <img
                    v-if="interfaceObj.BackGroundImg"
                    :src="
                        formatImgUrl(
                        interfaceObj.BackGroundImg,
                        100,
                        100,
                        2,
                        90,
                        'png'
                        )
                    "
                    class="avatar"
                    alt
                    width="100%"
                    />
                    <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                    <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                </el-upload>
                <div class="interface-bg-color">
                  <el-color-picker
                      v-model="interfaceObj.BackGroundColor"
                      size="medium"
                  ></el-color-picker>
                </div>
                <el-tooltip
                    class="item"
                    effect="dark"
                    content="图片像素宽度建议为750px，格式为jpg\bmp\png"
                    placement="top-start"
                >
                    <div class="title-icon">?</div>
                </el-tooltip>
                </div>
            </div>
            <div class="interface-item">
                <div class="interface-title">
                <div class="title-name">中奖记录</div>
                </div>
                <div class="interface-upload">
                <el-upload
                    action="#"
                    :show-file-list="false"
                    class="avatar-uploader"
                    :data="{ name: 'WinButtonImg' }"
                    :http-request="uploadSuccessImg"
                >
                    <img
                    v-if="interfaceObj.WinButtonImg"
                    :src="
                        formatImgUrl(
                        interfaceObj.WinButtonImg,
                        100,
                        100,
                        2,
                        90,
                        'png'
                        )
                    "
                    class="avatar"
                    alt
                    width="100%"
                    />
                    <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                    <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                </el-upload>
                <div class="interface-winrecord-top">
                    <el-input
                    v-model="interfaceObj.WinButtonMarginTop"
                    ></el-input>
                    <div class="interface-f1">px 上边距</div>
                </div>
                <el-tooltip
                    class="item"
                    effect="dark"
                    content="图片像素宽度建议为 48px，格式为jpg\bmp\png"
                    placement="top-start"
                >
                    <div class="title-icon">?</div>
                </el-tooltip>
                </div>
            </div>
            <div class="interface-item">
                <div class="interface-title">
                <div class="title-name">摇一摇手势</div>
                </div>
                <div class="interface-upload">
                <el-upload
                    action="#"
                    :show-file-list="false"
                    class="avatar-uploader"
                    :data="{ name: 'PrizeAreaImg' }"
                    :http-request="uploadSuccessImg"
                >
                    <img
                    v-if="interfaceObj.PrizeAreaImg"
                    :src="
                        formatImgUrl(
                        interfaceObj.PrizeAreaImg,
                        750,
                        750,
                        3,
                        90,
                        'png'
                        )
                    "
                    class="avatar"
                    alt
                    width="100%"
                    />
                    <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                    <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                </el-upload>
                <div class="interface-winrecord-top">
                    <el-input
                    v-model="interfaceObj.PrizeAreaImgMarginTop"
                    ></el-input>
                    <div class="interface-f1">px 上边距</div>
                </div>
                <el-tooltip
                    class="item"
                    effect="dark"
                    content="图片像素建议为 609*626px，格式为jpg\bmp\png"
                    placement="top-start"
                >
                    <div class="title-icon">?</div>
                </el-tooltip>
                </div>
            </div>
            <div class="interface-item">
                <div class="interface-title">
                  <div class="title-name">底部文案提示</div>
                </div>
                <div class="interface-upload">
                <el-upload
                    action="#"
                    :show-file-list="false"
                    class="avatar-uploader"
                    :data="{ name: 'StartButtonImg' }"
                    :http-request="uploadSuccessImg"
                >
                    <img
                    v-if="interfaceObj.StartButtonImg"
                    :src="
                        formatImgUrl(
                        interfaceObj.StartButtonImg,
                        140,
                        180,
                        3,
                        90,
                        'png'
                        )
                    "
                    class="avatar"
                    alt
                    width="100%"
                    />
                    <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                    <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                </el-upload>
                <div class="interface-winrecord-top">
                    <el-input
                    v-model="interfaceObj.CuttingLineImg"
                    ></el-input>
                    <div class="interface-f1">px 上边距</div>
                </div>
                <el-tooltip
                      class="item"
                      effect="dark"
                      content="图片像素宽度建议为 542px，格式为jpg\bmp\png"
                      placement="top-start"
                  >
                      <div class="title-icon">?</div>
                  </el-tooltip>
                </div>
            </div>
            </div>
        </div>
        </div>
        <el-dialog
            title="编辑样式"
            :visible.sync="editTextStyle"
            style="width: 50%; margin: 0 auto"
            >
            <el-form :model="formData">
                <el-form-item label="标准文案" label-width="100px">
                <div class="edit-text-item">
                    <div>文字大小</div>
                    <div class="edit-text-ipt">
                    <el-input v-model="editTextStyleObj.StandardFontSize"></el-input>
                    </div>
                    <div>PX</div>
                </div>
                <div class="edit-text-item">
                    <div>文字颜色</div>
                    <div class="edit-text-ipt">
                    <el-color-picker
                        v-model="editTextStyleObj.StandardFontColor"
                    ></el-color-picker>
                    </div>
                </div>
                </el-form-item>
                <el-form-item label="数字文案" label-width="100px">
                <div class="edit-text-item">
                    <div>文字大小</div>
                    <div class="edit-text-ipt">
                    <el-input v-model="editTextStyleObj.NumberFontSize"></el-input>
                    </div>
                    <div>PX</div>
                </div>
                <div class="edit-text-item">
                    <div>文字颜色</div>
                    <div class="edit-text-ipt">
                    <el-color-picker
                        v-model="editTextStyleObj.NumberFontColor"
                    ></el-color-picker>
                    </div>
                </div>
                </el-form-item>
            </el-form>
        <div slot="footer" class="dialog-footer">
            <el-button @click="editTextStyle = false">取 消</el-button>
            <el-button type="primary" @click="saveEditText()">确 定</el-button>
        </div>
    </el-dialog>
  </div>
</template>

<script>
import {
  formatImgUrl,
  uploadSuccess,
} from "@/utils";
export default {
  name: 'shake',
  props: {
    msg: String,
    uiObj: {
      type: Object,
      default() {
        return {}
      }
    }
  },
  watch: {
    uiObj: {
      handler (val) {
        let uiObj = JSON.stringify(val)
        if(uiObj != '{}') {
          this.interfaceObj = Object.assign({}, JSON.parse(uiObj))
          console.log(val)
        }
      },
      deep: true
    }
  },
  created() {
    // let uiObj = JSON.stringify(this.uiObj)
    // if(uiObj != '{}') {
    //   this.interfaceObj = Object.assign({}, JSON.parse(uiObj))
    //   console.log(this.uiObj)
    // }
  },
  data() {
      return {
        formData: {
            MallID: this.$route.query.mallID,
            MallName: this.$store.getters.mallInfo.MallName,
            DateTime: [],
            Name: "",
            Content: "",
            Explain: "",
            ExpireTime: 7,
            PrizeName: "",
            Photo: "",
            ImgUrl: "",
            WeixinRelay: { Title: "", Content: "", Photo: "" },
            DayOfWeekList: [1, 2, 3, 4, 5, 6, 7],
            TimeList: [],
        },
        arr: [],
        interfaceObj: {
          PrizeAreaImg: "sp_mall/63/t0/g9/32-1bdb-42c9-8da7-eff00bee8b2e.png",
          PrizeAreaImgMarginTop: 230,
          WinButtonImg: "sp_mall/65/t9/g6/a9-8ae0-41a0-a6c1-a87f83d56885.png",
          WinButtonMarginTop: 145,
          BackGroundImg: "sp_mall/65/t2/g3/1c-c3b8-4c91-af4e-242bb11e583b.png",
          StartButtonImg: "sp_mall/68/t9/g8/f9-ad77-4b67-8aac-c1cc47bcde41.png",
          CuttingLineImg: "-36",
          BackGroundColor: "rgb(237 81 55)",
          ThanksImg: "sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png",
          JoinFontStyle: {
              StandardFontSize: 10,
              StandardFontColor: "#ffffff",
              NumberFontSize: 10,
              NumberFontColor: "#ffffff",
          },
          PrizeMultiImgList: [],
          ChanceFontStyle: {
              StandardFontSize: 12,
              StandardFontColor: "#ffffff",
              NumberFontSize: 12,
              NumberFontColor: "#ffffff",
          },
        },
        //模板组件数据
        mouldArr: [
          {
            PrizeAreaImg: "sp_mall/63/t0/g9/32-1bdb-42c9-8da7-eff00bee8b2e.png",
            PrizeAreaImgMarginTop: 230,
            WinButtonImg: "sp_mall/65/t9/g6/a9-8ae0-41a0-a6c1-a87f83d56885.png",
            WinButtonMarginTop: 145,
            BackGroundImg: "sp_mall/65/t2/g3/1c-c3b8-4c91-af4e-242bb11e583b.png",
            StartButtonImg: "sp_mall/68/t9/g8/f9-ad77-4b67-8aac-c1cc47bcde41.png",
            CuttingLineImg: "-36",
            BackGroundColor: "rgb(237 81 55)",
            ThanksImg: "sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png",
            JoinFontStyle: {
                StandardFontSize: 10,
                StandardFontColor: "#ffffff",
                NumberFontSize: 10,
                NumberFontColor: "#ffffff",
            },
            PrizeMultiImgList: [],
            ChanceFontStyle: {
                StandardFontSize: 12,
                StandardFontColor: "#ffffff",
                NumberFontSize: 12,
                NumberFontColor: "#ffffff",
            },
          },
          {
            PrizeAreaImg: 'sp_mall/6f/tf/kc/ac-2c4a-4b77-a112-83ac252d0d68.png',
            PrizeAreaImgMarginTop: 202,
            WinButtonImg: 'sp_mall/6d/t0/k5/8f-b88e-4f22-8555-68fd78c97a12.png',
            WinButtonMarginTop: 145,
            BackGroundImg: 'sp_mall/6e/t5/kb/5a-3ebb-4c01-81cc-6c77287da87e.png',
            StartButtonImg: 'sp_mall/68/te/k8/ca-5ad7-4366-9bba-52e7d880f06f.png',
            CuttingLineImg: "-36",
            BackGroundColor: 'rgb(214 39 45)',
            ThanksImg: 'sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png',
            JoinFontStyle: {
              StandardFontSize: 10,
              StandardFontColor: '#ffffff',
              NumberFontSize: 10,
              NumberFontColor: '#ffffff',
            },
            PrizeMultiImgList: [],
            ChanceFontStyle: {
              StandardFontSize: 12,
              StandardFontColor: '#ffffff',
              NumberFontSize: 12,
              NumberFontColor: '#ffffff',
            },
            CuttingLineLength: 100,
          },
          //模板三
          {
            PrizeAreaImg: 'sp_mall/61/t2/k7/40-328a-4c49-bfd7-fb46d3c77f4a.png',
            PrizeAreaImgMarginTop: 190,
            WinButtonImg: 'sp_mall/65/ta/kd/bd-3f45-4b29-9802-674a2f2bb375.png',
            WinButtonMarginTop: 145,
            BackGroundImg: 'sp_mall/68/t7/k5/02-4709-4be0-b2fe-688d7d76ae14.png',
            StartButtonImg: 'sp_mall/66/t7/ka/65-5a10-4fcf-99ac-46486e7267b8.png',
            CuttingLineImg: "-36",
            BackGroundColor: 'rgb(82 211 213)',
            ThanksImg: 'sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png',
            JoinFontStyle: {
              StandardFontSize: 10,
              StandardFontColor: '#ffffff',
              NumberFontSize: 10,
              NumberFontColor: '#ffffff',
            },
            PrizeMultiImgList: [],
            ChanceFontStyle: {
              StandardFontSize: 12,
              StandardFontColor: '#ffffff',
              NumberFontSize: 12,
              NumberFontColor: '#ffffff',
            },
            CuttingLineLength: 120,
          },
          //模板四
          {
            PrizeAreaImg: 'sp_mall/6a/tf/kf/f4-8f6a-4552-8ee8-07e6916d1710.png',
            PrizeAreaImgMarginTop: 280,
            WinButtonImg: 'sp_mall/60/t4/k3/52-a923-4b50-aae6-6a1c25b25f77.png',
            WinButtonMarginTop: 145,
            BackGroundImg: 'sp_mall/63/t1/x7/c3-e8be-4323-90ee-a436ffc90c75.png',
            StartButtonImg: 'sp_mall/6d/t6/xe/6b-465f-4e83-92c5-03cd1302b9be.png',
            CuttingLineImg: "-70",
            BackGroundColor: 'rgb(253 61 37)',
            ThanksImg: 'sp_mall/65/p3/pe/5f-654a-48f3-be1b-96137085ae29.png',
            JoinFontStyle: {
              StandardFontSize: 10,
              StandardFontColor: '#ffffff',
              NumberFontSize: 10,
              NumberFontColor: '#ffffff',
            },
            PrizeMultiImgList: [],
            ChanceFontStyle: {
              StandardFontSize: 12,
              StandardFontColor: '#ffffff',
              NumberFontSize: 12,
              NumberFontColor: '#ffffff',
            },
            CuttingLineLength: 120,
          },
        ],
        // 编辑文字样式弹窗
        editTextStyle: false,
        prizeOriginArray: [], //奖品原数据
        isDrawRecord: false,
        editTextStyleObj: {
            StandardFontSize: "",
            StandardFontColor: "",
            NumberFontSize: "",
            NumberFontColor: "",
        },
        uiLoading: false,
        isDrawRecord: false,
        lineStyle: "", //切割线的样式
      }
  },
  methods: {
    selectMould(index) {
      this.$confirm('更换模板将重置当前界面设置，保存后生效，是否继续?', '提示', {
        type: 'warning'
      }).then(() => {
        this.interfaceObj = JSON.parse(JSON.stringify(this.mouldArr[index - 1]))
      }).catch(() => {
        this.$message({
          type: 'info',
          message: '已取消修改'
        }); 
      })
    },
    formatImgUrl,
    testWidthHeight(obj) {
      if(obj.file) {
        let _URL = window.URL || window.webkitURL;
        let img = new Image();
        img.onload = function() {
          console.log(img.width)      //获取到width放在了file属性上
          console.log(img.height)    //获取到height放在了file属性上)
        };
        img.src = _URL.createObjectURL(obj.file);
      }
    },
    uploadSuccessImg(obj) {
      uploadSuccess(obj).then((res) => {
        this.testWidthHeight(obj)
        this.interfaceObj[obj.data.name] = res.path;
      });
    },
    editText(status) {
      this.editTextStyle = true;
      if (status == 2) {
        this.editTextStyleObj = JSON.parse(
          JSON.stringify(this.interfaceObj.JoinFontStyle)
        );
      } else {
        this.editTextStyleObj = JSON.parse(
          JSON.stringify(this.interfaceObj.ChanceFontStyle)
        );
      }
      this.editTextStatus = status;
    },
    saveEditText() {
      if (this.editTextStatus == 2) {
        this.interfaceObj.JoinFontStyle = JSON.parse(
          JSON.stringify(this.editTextStyleObj)
        );
      } else {
        this.interfaceObj.ChanceFontStyle = JSON.parse(
          JSON.stringify(this.editTextStyleObj)
        );
      }
      this.editTextStyle = false;
    },
    getUIData() {
      return this.interfaceObj
    }
  }
}
</script>

<!-- Add "scoped" attribute to limit CSS to this component only -->
<style scoped lang="scss">
// 界面设置
.interface {
  display: flex;
  margin: 20px 40px;
  .name {
    font-family: PingFangSC-Medium;
    font-size: 16px;
    color: #303133;
    line-height: 18px;
    margin-bottom: 20px;
    font-weight: 600;
  }
  .interface-left {
    flex: 0 0 600px;
    padding-top: 20px;
    .phone-mould{
      position: absolute;
      left: 432px;
      top: 95px;
      .phone-mould-li{
        padding-top: 20px;
      }
    }
    .phone {
      width: 417px;
      height: 959px;
      padding: 58px 20px;
      border: 1px solid #dcdfe6;
      border-radius: 50px;
      position: relative;
      overflow: auto;
      .phone-home {
        position: absolute;
        bottom: 15px;
        left: 50%;
        transform: translateX(-50%);
        width: 57px;
        height: 60px;
        border-radius: 50%;
        border: 1px solid #dcdfe6;
      }
      .phone-content {
        width: 375px;
        height: 812px;
        overflow: auto;
        position: relative;
        .prize {
          width: 24px;
          position: absolute;
          right: 0;
          top: 145px;
          img {
            width: 100%;
          }
        }
        .phone-main {
          min-height: 812px;
          width: 100%;
          background-repeat: no-repeat;
          background-size: 100% auto;
          overflow: hidden;
        }
      }
    }
  }
  .interface-right {
    flex: 1;
    background: #f3f3f3;
    border-radius: 4px;
    padding: 20px;
    .interface-right {
    }
  }
}
//转盘样式
.wheel-main-content {
  margin: 0 auto;
  width: 271px;
  height: auto;
  position: relative;
  margin-top: 200px;
  .lun-main {
    width: 100%;
    height: 100%;
    position: relative;
    .lun-bg {
      width: 100%;
      img {
        width: 100%;
      }
    }
    .lun-prize-list {
      width: 248.5px;
      height: 248.5px;
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
      .lun-ul {
        width: 100%;
        height: 100%;
        position: relative;
        .lun-li {
          display: flex;
          flex-direction: column;
          // justify-content: center;
          padding-top: 20px;
          align-items: center;
          width: 90px;
          position: absolute;
          // background: rgba($color: #000000, $alpha: .4);
          left: 50%;
          top: 0;
          height: 125px;
          transform-origin: 50% 100%;
          margin-left: -46px;
          .lun-title {
            font-family: PingFangSC-Regular;
            font-size: 10px;
            color: #000000;
            letter-spacing: 0;
            text-align: center;
          }
          .lun-li-line {
            display: block;
            content: "";
            width: 2px;
            height: 120px;
            position: absolute;
            left: 50%;
            bottom: 0;
            // transform: translateX(-50%) rotate(45deg);
            transform: rotate(30deg);
            transform-origin: bottom;
            background: #fffab8;
          }
          .lun-img {
            width: 50%;
            margin-top: 5px;
            img {
              width: 100%;
            }
          }
        }
      }
    }
  }
  .hand-tip {
    width: 271px;
    img {
      width: 100%;
    }
    margin: -36px auto 0 auto;
  }
}
.wheel-tips {
  display: flex;
  flex-direction: column;
  align-items: center;
  margin-top: 15.5px;
  .tips-top {
    padding: 7px 10px;
    background: rgba($color: #000000, $alpha: 0.13);
    border-radius: 16px;
    font-family: PingFangSC-Semibold;
    font-size: 12px;
    color: #fff1e4;
    letter-spacing: 0;
    text-align: center;
    display: flex;
    justify-content: center;
    align-items: center;
    margin-bottom: 6.5px;
    .doit {
      width: 4px;
      height: 4px;
      border-radius: 50%;
      background: #67c239;
      margin-right: 4px;
      position: absolute;
      left: 0;
      top: 50%;
      transform: translateY(-50%);
    }
    .text1{
      position: relative;
      padding-left: 10px;
    }
    .text {
      color: #fff1e4;
      position: relative;
    }
  }
  .tips-bottom {
    font-family: PingFangSC-Semibold;
    font-size: 10px;
    color: #fff1e4;
    letter-spacing: 0;
    margin-top: 2.5px;
  }
}
.interface-item {
  display: flex;
  margin-bottom: 20px;
  .interface-bg-color {
    margin-left: 10px;
    display: flex;
  }
  .interface-upload {
    // width: 100px;
    width: 100%;
    display: flex;
    margin-left: 15px;
    align-items: center;
    .avatar-uploader {
      width: 100px;
      height: 100px;
      .el-upload {
        width: 100%;
        height: 100%;
        .avatar {
          width: 100px;
          height: 100px;
          object-fit: contain;
        }
        .avatar-uploader-icon {
          width: 100px;
          height: 100px;
          line-height: 100px;
        }
      }
    }
    .interface-winrecord-top {
      // margin-top: 10px;
      display: flex;
      font-size: 14px;
      color: #606266;
      letter-spacing: 0;
      line-height: 14px;
      display: flex;
      align-items: center;
      width: 180px;
      margin-left: 10px;
      .interface-f1 {
        width: 130px;
        margin-left: 6px;
      }
    }
  }
  .interface-title {
    display: flex;
    align-items: center;
    width: 130px;
    justify-content: flex-end;
    .title-icon {
      width: 14px;
      height: 14px;
      background: #c0c4cc;
      text-align: center;
      line-height: 14px;
      color: #fff;
      border-radius: 50%;
      font-size: 10px;
    }
    .title-name {
      font-size: 14px;
      color: #606266;
      letter-spacing: 0;
      text-align: right;
      line-height: 14px;
      margin-left: 4px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
  }
}
.interface-text {
  font-size: 12px;
  color: #a5a5a5;
  letter-spacing: 0.08px;
  line-height: 17px;
  margin-bottom: 20px;
}
.tips-top {
  position: relative;
}
.tips-bottom {
  position: relative;
}
.edit-tips-one {
  font-family: PingFangSC-Medium;
  font-size: 10px;
  color: #409eff;
  width: 38px;
  height: 16px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: #fff;
  border-radius: 8px;
  cursor: pointer;
  position: absolute;
  right: -50px;
  top: 50%;
  transform: translateY(-50%);
}
.edit-text-item {
  display: flex;
  font-size: 14px;
  color: #606266;
  letter-spacing: 0;
  line-height: 14px;
  align-items: center;
  // margin-top: 20px;
  margin-bottom: 10px;
  .edit-text-ipt {
    margin: 0 7px;
    width: 80px;
  }
}
.shake-hand{
  width: 271px;
  // height: 313px;
  img{
    width: 100%;
  }
}
.title-icon {
  width: 14px;
  height: 14px;
  background: #c0c4cc;
  text-align: center;
  line-height: 14px;
  color: #fff;
  border-radius: 50%;
  font-size: 10px;
  margin-left: 10px;
}
</style>

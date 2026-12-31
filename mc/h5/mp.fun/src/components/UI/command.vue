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
              <!-- <div class="phone-mould-li" @click="selectMould(3)"><el-button type="primary" plain>模板三</el-button></div>
              <div class="phone-mould-li" @click="selectMould(4)"><el-button type="primary" plain>模板四</el-button></div> -->
            </div>
            <div class="phone">
                <div class="phone-home"></div>
                <div class="phone-content">

                <div
                    class="phone-main"
                    :style="{
                    backgroundImage: `url(${formatImgUrl(
                        interfaceObj.BackGroundImg,
                        750,
                        750,
                        3,
                        100,
                        ''
                    )}`,
                    backgroundColor: interfaceObj.BackGroundColor,
                    }"
                >
                    <div
                    class=""
                    :style="{
                        height: `${interfaceObj.PrizeAreaImg.height/2}px`,
                        width: '375px'
                    }"
                    >
                        <!-- 按钮集合 -->
                        <div class="position-list">
                            <!-- 活动介绍 -->
                            <div class="activity-btn" :style="{ top: interfaceObj.RuleMarginTop + 'px', left: interfaceObj.RuleMarginRight + 'px' }"><img :src="formatImgUrl(interfaceObj.RuleImg, 120, 120, 0, 0, 'png')" alt=""></div>
                            <!-- 奖品介绍 -->
                            <div class="prize-btn" :style="{ top: interfaceObj.PrizeMarginTop + 'px', left: interfaceObj.PrizeMarginRight + 'px' }"> <img :src="formatImgUrl(interfaceObj.PrizeImg, 120, 120, 0, 0, 'png')" alt=""></div>
                            <!-- 我的中奖 -->
                            <div class="prizelist-btn" :style="{ top: interfaceObj.WinButtonMarginTop + 'px', right: interfaceObj.WinButtonMarginRight + 'px' }"><img :src="formatImgUrl(interfaceObj.WinButtonImg, 120, 120, 0, 0, 'png')" alt=""></div>
                        </div>
                        <!-- 弹幕占位部分 -->
                        <div class="danmu"></div>
                        <!-- 下面的部分 -->
                        <div class="bottom-main" :style="{marginTop: interfaceObj.InputMarginTop + 'px'}">
                            <div class="bottom-ipt" ><input :style="{backgroundImage: `url(${formatImgUrl(interfaceObj.InputImg, 480, 96, 0, 0, 'png')})`}" placeholder="请输入口令" type="text"></div>
                            <div class="bottom-img" :style="{marginTop: interfaceObj.StartButtonImgWidth + 'px'}"><img :src="formatImgUrl(interfaceObj.StartButtonImg, 480, 96, 0, 0, 'png')" alt=""></div>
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
                    content="图片像素宽度建议为750px，格式为jpg\bmp\png\gif"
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
                <div class="interface-winrecord-top">
                    <el-input
                    v-model="interfaceObj.WinButtonMarginRight"
                    ></el-input>
                    <div class="interface-f1">px 侧边距</div>
                </div>
                <el-tooltip
                    class="item"
                    effect="dark"
                    content="图片像素建议为 120*120px，格式为jpg\bmp\png"
                    placement="top-start"
                >
                    <div class="title-icon">?</div>
                </el-tooltip>
                </div>
            </div>
            <div class="interface-item">
                <div class="interface-title">
                <div class="title-name">奖品介绍</div>
                </div>
                <div class="interface-upload">
                <el-upload
                    action="#"
                    :show-file-list="false"
                    class="avatar-uploader"
                    :data="{ name: 'PrizeImg' }"
                    :http-request="uploadSuccessImg"
                >
                    <img
                    v-if="interfaceObj.PrizeImg"
                    :src="
                        formatImgUrl(
                        interfaceObj.PrizeImg,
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
                    v-model="interfaceObj.PrizeMarginTop"
                    ></el-input>
                    <div class="interface-f1">px 上边距</div>
                </div>
                <div class="interface-winrecord-top">
                    <el-input
                    v-model="interfaceObj.PrizeMarginRight"
                    ></el-input>
                    <div class="interface-f1">px 侧边距</div>
                </div>
                <el-tooltip
                    class="item"
                    effect="dark"
                    content="图片像素建议为 120*120px，格式为jpg\bmp\png"
                    placement="top-start"
                >
                    <div class="title-icon">?</div>
                </el-tooltip>
                </div>
            </div>
            <div class="interface-item">
                <div class="interface-title">
                <div class="title-name">活动介绍</div>
                </div>
                <div class="interface-upload">
                <el-upload
                    action="#"
                    :show-file-list="false"
                    class="avatar-uploader"
                    :data="{ name: 'RuleImg' }"
                    :http-request="uploadSuccessImg"
                >
                    <img
                    v-if="interfaceObj.RuleImg"
                    :src="
                        formatImgUrl(
                        interfaceObj.RuleImg,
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
                    v-model="interfaceObj.RuleMarginTop"
                    ></el-input>
                    <div class="interface-f1">px 上边距</div>
                </div>
                <div class="interface-winrecord-top">
                    <el-input
                    v-model="interfaceObj.RuleMarginRight"
                    ></el-input>
                    <div class="interface-f1">px 侧边距</div>
                </div>
                <el-tooltip
                    class="item"
                    effect="dark"
                    content="图片像素建议为 120*120px，格式为jpg\bmp\png"
                    placement="top-start"
                >
                    <div class="title-icon">?</div>
                </el-tooltip>
                </div>
            </div>
            <div class="interface-item">
                <div class="interface-title">
                <div class="title-name">输入框</div>
                </div>
                <div class="interface-upload">
                <el-upload
                    action="#"
                    :show-file-list="false"
                    class="avatar-uploader"
                    :data="{ name: 'InputImg' }"
                    :http-request="uploadSuccessImg"
                >
                    <img
                    v-if="interfaceObj.InputImg"
                    :src="
                        formatImgUrl(
                        interfaceObj.InputImg,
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
                    v-model="interfaceObj.InputMarginTop"
                    ></el-input>
                    <div class="interface-f1">px 上边距</div>
                </div>
                <!-- <div class="interface-winrecord-top">
                    <el-input
                    v-model="interfaceObj.WinButtonMarginTop"
                    ></el-input>
                    <div class="interface-f1">px 侧边距</div>
                </div> -->
                <el-tooltip
                    class="item"
                    effect="dark"
                    content="图片像素建议为 480*96px，格式为jpg\bmp\png"
                    placement="top-start"
                >
                    <div class="title-icon">?</div>
                </el-tooltip>
                </div>
            </div>
            <div class="interface-item">
                <div class="interface-title">
                <div class="title-name">抽奖按钮</div>
                </div>
                <div class="interface-upload">
                <el-upload
                    action="#"
                    :show-file-list="false"
                    class="avatar-uploader"
                    :data="{ name: 'StartButtonImg'}"
                    :http-request="uploadSuccessImg"
                >
                    <img
                    v-if="interfaceObj.StartButtonImg"
                    :src="
                        formatImgUrl(
                        interfaceObj.StartButtonImg,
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
                    v-model="interfaceObj.StartButtonImgWidth"
                    ></el-input>
                    <div class="interface-f1">px 上边距</div>
                </div>
                <el-tooltip
                    class="item"
                    effect="dark"
                    content="图片像素建议为 480*96px，格式为jpg\bmp\png"
                    placement="top-start"
                >
                    <div class="title-icon">?</div>
                </el-tooltip>
                <!-- <el-tooltip
                    class="item"
                    effect="dark"
                    content="图片像素建议为 615*235px，格式为jpg\bmp\png"
                    placement="top-start"
                >
                    <div class="title-icon">?</div>
                </el-tooltip> -->
                </div>
            </div>
            </div>
        </div>
        </div>
  </div>
</template>

<script>
import {
  formatImgUrl,
  uploadSuccess,
} from "@/utils";
export default {
  name: 'scratch',
  props: {
    msg: String,
    uiObj: {
      type: Object,
      default() {
        return {}
      }
    },
    prizeList: {
      type: Array,
      default() {
        return []
      }
    },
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
    },
    prizeList: {
      handler (val) {
        if(val.length > 0) {
          this.prizeOriginArray = [...val]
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
    document.documentElement.style.fontSize = '50px'
  },
  data() {
      return {
        imgArr: [
                '/sp_mall/66/wc/c1/cf-9ef4-45d8-9ac9-91e6bd69f739.png',//活动介绍
                '/sp_mall/63/wd/c8/0f-8e61-4a7a-b921-8b831d6a7ba0.png',//奖品介绍
                '/sp_mall/65/w4/c8/f0-35c6-4ca6-bb13-485de380d88b.png',//我的中奖
                '/sp_mall/62/w0/c5/49-ac54-43cd-a8f2-baffc447c2df.png',//立即抽奖
                '/sp_mall/6e/wa/cf/05-a1f1-4436-807c-cdb15d38b275.png',//输入框背景
            ],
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
            RuleImg: 'sp_mall/66/wc/c1/cf-9ef4-45d8-9ac9-91e6bd69f739.png',//活动介绍
            RuleMarginTop: '216',//活动介绍上边距
            RuleMarginRight:'16',//活动介绍侧边距
            PrizeImg: 'sp_mall/63/wd/c8/0f-8e61-4a7a-b921-8b831d6a7ba0.png', //奖品介绍
            PrizeMarginTop: '148',//奖品介绍上边距
            PrizeMarginRight: '16',//奖品介绍侧边距
            InputImg: 'sp_mall/6e/wa/cf/05-a1f1-4436-807c-cdb15d38b275.png',//输入框的图片
            InputMarginTop: '326',//输入框上边距
            InputMarginRight: '0',//输入框侧边距
            WinButtonMarginRight: '16',//中奖纪录侧边距
            StartButtonImgWidth: '16',
            PrizeAreaImg: {
                    img: "sp_mall/66/ua/c0/f0-b4eb-49dd-ab08-e417e37b506b.png",
                    width: 689,
                    height: 701
            },
            PrizeAreaImgMarginTop: 230,
            WinButtonImg: "sp_mall/65/w4/c8/f0-35c6-4ca6-bb13-485de380d88b.png",
            WinButtonMarginTop: 145,
            BackGroundImg: "sp_mall/63/we/c5/93-60ec-4e81-834f-f8641acda8b9.gif",
            StartButtonImg: 'sp_mall/62/w0/c5/49-ac54-43cd-a8f2-baffc447c2df.png',
            StartButtonImgPad: '39',
            StartButtonImgMarginTop: '3',
            playButtonImg: {
                img: 'sp_mall/62/w0/c5/49-ac54-43cd-a8f2-baffc447c2df.png',
                width: '227',
                height: '67'
            },
            playButtonImgTop: '215',
            CuttingLineImg: "105",
            BackGroundColor: "#ffebc1",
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
            StartButtonImgWidth: '12',
        },
        //模板组件数据
        mouldArr: [
          {
            RuleImg: 'sp_mall/66/wc/c1/cf-9ef4-45d8-9ac9-91e6bd69f739.png',//活动介绍
            RuleMarginTop: '216',//活动介绍上边距
            RuleMarginRight:'16',//活动介绍侧边距
            PrizeImg: 'sp_mall/63/wd/c8/0f-8e61-4a7a-b921-8b831d6a7ba0.png', //奖品介绍
            PrizeMarginTop: '148',//奖品介绍上边距
            PrizeMarginRight: '16',//奖品介绍侧边距
            InputImg: 'sp_mall/6e/wa/cf/05-a1f1-4436-807c-cdb15d38b275.png',//输入框的图片
            InputMarginTop: '326',//输入框上边距
            InputMarginRight: '0',//输入框侧边距
            StartButtonImgWidth: '16',//中奖纪录侧边距
            WinButtonMarginRight: '16',//中奖纪录侧边距
            PrizeAreaImg: {
                    img: "sp_mall/66/ua/c0/f0-b4eb-49dd-ab08-e417e37b506b.png",
                    width: 689,
                    height: 701
            },
            PrizeAreaImgMarginTop: 230,
            WinButtonImg: "sp_mall/65/w4/c8/f0-35c6-4ca6-bb13-485de380d88b.png",
            WinButtonMarginTop: 145,
            BackGroundImg: "sp_mall/63/we/c5/93-60ec-4e81-834f-f8641acda8b9.gif",
            StartButtonImg: 'sp_mall/62/w0/c5/49-ac54-43cd-a8f2-baffc447c2df.png',
            StartButtonImgPad: '39',
            StartButtonImgMarginTop: '3',
            playButtonImg: {
                img: 'sp_mall/62/w0/c5/49-ac54-43cd-a8f2-baffc447c2df.png',
                width: '227',
                height: '67'
            },
            playButtonImgTop: '215',
            CuttingLineImg: "105",
            BackGroundColor: "#ffebc1",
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
            StartButtonImgWidth: '12',
          },
          {
            RuleImg: 'sp_mall/6f/w4/gf/84-cfd8-4a86-95ef-2531f7c6747f.png',//活动介绍
            RuleMarginTop: '154',//活动介绍上边距
            RuleMarginRight:'16',//活动介绍侧边距
            PrizeImg: 'sp_mall/68/w4/gf/be-b796-4acc-bbf4-9c59d6ecfced.png', //奖品介绍
            PrizeMarginTop: '90',//奖品介绍上边距
            PrizeMarginRight: '16',//奖品介绍侧边距
            InputImg: 'sp_mall/6d/w5/pd/85-52fa-4ff2-9f49-fdc32adcf8d1.png',//输入框的图片
            InputMarginTop: '326',//输入框上边距
            InputMarginRight: '0',//输入框侧边距
            StartButtonImgWidth: '16',//中奖纪录侧边距
            WinButtonMarginRight: '16',//中奖纪录侧边距
            PrizeAreaImg: {
                    img: "sp_mall/66/ua/c0/f0-b4eb-49dd-ab08-e417e37b506b.png",
                    width: 689,
                    height: 701
            },
            PrizeAreaImgMarginTop: 230,
            WinButtonImg: "sp_mall/66/w9/g4/8d-c09a-46e0-b8e1-844415ddedb5.png",
            WinButtonMarginTop: 90,
            BackGroundImg: "sp_mall/61/w5/g8/47-7c31-48bd-8736-ce5836742b0d.gif",
            StartButtonImg: 'sp_mall/62/w3/ia/00-a50d-4fe8-8813-3a93f30fad6d.png',
            StartButtonImgPad: '39',
            StartButtonImgMarginTop: '3',
            playButtonImg: {
                img: 'sp_mall/69/w9/g3/e2-efcb-4d61-ba9d-4560f436134c.png',
                width: '227',
                height: '67'
            },
            playButtonImgTop: '215',
            CuttingLineImg: "105",
            BackGroundColor: "rgb(255 104 83)",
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
            StartButtonImgWidth: '12',
          }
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
    changePrizeImg(obj) {
      uploadSuccess(obj).then((res) => {
        var arr = this.prizeOriginArray.map((item) => {
          if (item.PrizeMultiID == obj.data.id) {
            item.PrizeImg = res.path;
          }

          return item;
        });
        // this.handleOriginData(arr);
      });
    },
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
        return new Promise((res, rej) => {
            let _URL = window.URL || window.webkitURL;
            let img = new Image();
            img.onload = function() {
                res({
                    width: img.width,
                    height: img.height
                })
            };
            img.src = _URL.createObjectURL(obj.file);
        })
      }
    },
    uploadSuccessImg(obj) {
        // console.log(obj)
      uploadSuccess(obj).then((res) => {
        if(obj.data.type) {
            this.testWidthHeight(obj).then(item => {
                this.interfaceObj[obj.data.name]['img'] = res.path;
                this.interfaceObj[obj.data.name]['width'] = item.width;
                this.interfaceObj[obj.data.name]['height'] = item.height;
            })
        }else {
            this.interfaceObj[obj.data.name] = res.path;
        }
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
    },
    getUIPrizeList() {
      return this.PrizeMultiImgList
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
  min-height: 100px;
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
    overflow: auto;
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
.gua-bg{
  width: 271px;
  position: absolute;
  left: 50%;
  top: 0;
  transform: translateX(-50%);
  // height: 313px;
  img{
    width: 100%;
  }
}
.gua-img{
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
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
.prize-List-main{
  max-height: 500px;
  overflow: auto;
}
.gun-ul{
    display: flex;
    // padding: 10px;
    box-sizing: border-box;
    position: absolute;
    overflow: hidden;
    left: 50%;
    top: 0;
    transform: translateX(-50%);
    .gun-li{
        padding: 3px;
        position: relative;
        img{
            width: 100%;
        }
        .prize-img-list{
            width: 52px;
            position: absolute;
            left: 50%;
            top: 50%;
            height: 100%;
            object-fit: contain;
            transform: translate(-50%, -50%);
        }
    }
}
.play-btn{
    width: 227px;
    position: absolute;
    left: 50%;
    top: 215px;
    transform: translateX(-50%);
    display: flex;
    justify-content: center;
    img{
        width: 100%;
    }
}

.activity-btn{
    position: absolute;
    width: 1.2rem;
    height: 1.2rem;
    top: 4.32rem;
    left: .32rem;
    img{
        width: 100%;
        height: 100%;
    }
}
.prize-btn{
    position: absolute;
    width: 1.2rem;
    height: 1.2rem;
    top: 2.96rem;
    left: .32rem;
    img{
        width: 100%;
        height: 100%;
    }
}
.prizelist-btn{
    position: absolute;
    width: 1.2rem;
    height: 1.2rem;
    top: 2.96rem;
    right: .32rem;
    img{
        width: 100%;
        height: 100%;
    }
}
.bottom-main{
    margin: 6.5rem auto 0 auto;
    width: 4.8rem;
}
.bottom-ipt{
    width: 100%;
    height: .96rem;
    margin-bottom: .33rem;
    input{
        border: none;
        width: 100%;
        height: 100%;
        user-select: none;
        padding: 0 .4rem;
        color: #ccc;
        font-size: .25rem;
        background-size: 100% 100%;
        background-color: transparent;
        &:focus-visible{
            outline: none;
        }
    }
}
.detail-prize-main{
    margin-top: .46rem;
    max-height: 6rem;
    overflow: auto;
}
.detail-prize{
    display: flex;
    align-items: center;
    padding-bottom: .32rem;
    padding-top: .32rem;
    border-bottom: 0.01rem solid #ebebeb;
    overflow: auto;
    &:first-child{
        padding-top: 0;
    }
    &:last-child{
        margin-bottom: 0;
        padding-bottom: 0;
        border-bottom: none;
    }
    .left{
        width: 1.26rem;
        height: 1.26rem;
        margin-right: .24rem;
        img{
            width: 100%;
            border-radius: .1rem;
        }
    }
    .right{
        flex: 1;
        .line-one{
            font-family: PingFangSC-Medium;
            font-size: .28rem;
            color: #606266;
            letter-spacing: 0;
            line-height: .36rem;
            margin-bottom: .06rem;
            display: flex;
            justify-content: space-between;
            .line-one-fontcolor{
                color: #E6A23C;
            }
        }
        .line-two{
            font-family: PingFangSC-Medium;
            font-size: .24rem;
            color: #606266;
            letter-spacing: 0;
            line-height: .36rem;
        }
    }
}
.bottom-img{
    img{
        width: 100%;
    }
}
.danmu{
    height: 100px;
}
</style>

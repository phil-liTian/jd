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
              <div class="prize" :style="{ top: interfaceObj.WinButtonMarginTop + 'px' }">
                <img :src="formatImgUrl(interfaceObj.WinButtonImg, 48, 100, 3, 100, 'png')" alt="" />
              </div>
              <div class="phone-main" :style="{
                backgroundImage: `url(${formatImgUrl(interfaceObj.BackGroundImg, 750, 750, 3, 100, 'png')}`,
                backgroundColor: interfaceObj.BackGroundColor,
              }">
                <div class="wheel-main-content" :style="{
                  marginTop: interfaceObj.PrizeAreaImgMarginTop + 'px',
                  height: `${interfaceObj.PrizeAreaImg.height / 2}px`,
                }">
                  <div class="gua-bg"
                    :style="{ width: `${interfaceObj.PrizeAreaImg.width / 2}px`, height: `${interfaceObj.PrizeAreaImg.height / 2}px` }">
                    <img :src="formatImgUrl(interfaceObj.PrizeAreaImg.img, 750, 750, 3, 90, 'png')" alt="" />
                  </div>
                  <div class="gun-ul" :style="{
                    width: `${interfaceObj.PrizeAreaImg.width / 2}px`,
                    border: `${interfaceObj.StartButtonImgPad}px solid transparent`,
                    top: `${interfaceObj.StartButtonImgMarginTop}px`,
                  }">
                    <div class="gun-li">
                      <img :src="formatImgUrl(interfaceObj.StartButtonImg.img, 542, 130, 3, 90, 'png')" alt="" />
                      <img class="prize-img-list" :src="formatImgUrl(interfaceObj.ThanksImg, 542, 130, 3, 90, 'png')"
                        alt="" />
                    </div>
                    <div class="gun-li">
                      <img :src="formatImgUrl(interfaceObj.StartButtonImg.img, 542, 130, 3, 90, 'png')" alt="" />
                      <img class="prize-img-list" :src="formatImgUrl(interfaceObj.ThanksImg, 542, 130, 3, 90, 'png')"
                        alt="" />
                    </div>
                    <div class="gun-li">
                      <img :src="formatImgUrl(interfaceObj.StartButtonImg.img, 542, 130, 3, 90, 'png')" alt="" />
                      <img class="prize-img-list" :src="formatImgUrl(interfaceObj.ThanksImg, 542, 130, 3, 90, 'png')"
                        alt="" />
                    </div>
                  </div>
                  <div class="play-btn" :style="{ top: interfaceObj.PlayButtonImgTop + 'px' }">
                    <img :style="{ width: `${interfaceObj.PlayButtonImg.width}px` }"
                      :src="formatImgUrl(interfaceObj.PlayButtonImg.img, 542, 130, 3, 90, 'png')" alt="" />
                  </div>
                </div>
                <div class="wheel-tips" :style="{}">
                  <div class="tips-top">
                    <div class="text" :style="{
                      fontSize: interfaceObj.ChanceFontStyle.StandardFontSize + 'px',
                      color: interfaceObj.ChanceFontStyle.StandardFontColor,
                    }">
                      <div class="text1">
                        <div class="doit"></div>
                        今日还有
                        <span :style="{
                          fontSize: interfaceObj.ChanceFontStyle.NumberFontSize + 'px',
                          color: interfaceObj.ChanceFontStyle.NumberFontColor,
                        }">6</span>
                        次抽奖机会
                      </div>

                      <div class="tips-bottom" :style="{
                        fontSize: interfaceObj.ChanceFontStyle.StandardFontSize + 'px',
                        color: interfaceObj.ChanceFontStyle.StandardFontColor,
                      }">
                        已有<span :style="{
                          fontSize: interfaceObj.ChanceFontStyle.NumberFontSize + 'px',
                          color: interfaceObj.ChanceFontStyle.NumberFontColor,
                        }">112</span>人参与
                      </div>
                    </div>
                    <div class="edit-tips-one" @click="editText(1)"><i class="el-icon-edit"></i>修改</div>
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
              <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'BackGroundImg' }"
                :http-request="uploadSuccessImg">
                <img v-if="interfaceObj.BackGroundImg"
                  :src="formatImgUrl(interfaceObj.BackGroundImg, 100, 100, 2, 90, 'png')" class="avatar" alt
                  width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
              </el-upload>
              <div class="interface-bg-color">
                <el-color-picker v-model="interfaceObj.BackGroundColor" size="medium"></el-color-picker>
              </div>
              <el-tooltip class="item" effect="dark" content="图片像素宽度建议为750px，格式为jpg\bmp\png" placement="top-start">
                <div class="title-icon">?</div>
              </el-tooltip>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">中奖记录</div>
            </div>
            <div class="interface-upload">
              <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'WinButtonImg' }"
                :http-request="uploadSuccessImg">
                <img v-if="interfaceObj.WinButtonImg"
                  :src="formatImgUrl(interfaceObj.WinButtonImg, 100, 100, 2, 90, 'png')" class="avatar" alt
                  width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
              </el-upload>
              <div class="interface-winrecord-top">
                <el-input v-model="interfaceObj.WinButtonMarginTop"></el-input>
                <div class="interface-f1">px 上边距</div>
              </div>
              <el-tooltip class="item" effect="dark" content="图片像素宽度建议为 48px，格式为jpg\bmp\png" placement="top-start">
                <div class="title-icon">?</div>
              </el-tooltip>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">机身图</div>
            </div>
            <div class="interface-upload">
              <el-upload action="#" :show-file-list="false" class="avatar-uploader"
                :data="{ name: 'PrizeAreaImg', type: true }" :http-request="uploadSuccessImg">
                <img v-if="interfaceObj.PrizeAreaImg"
                  :src="formatImgUrl(interfaceObj.PrizeAreaImg.img, 750, 750, 3, 90, 'png')" class="avatar" alt
                  width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
              </el-upload>
              <div class="interface-winrecord-top">
                <el-input v-model="interfaceObj.PrizeAreaImgMarginTop"></el-input>
                <div class="interface-f1">px 上边距</div>
              </div>
              <el-tooltip class="item" effect="dark" content="图片像素建议宽度为 750px，格式为jpg\bmp\png" placement="top-start">
                <div class="title-icon">?</div>
              </el-tooltip>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">滚轮显示板</div>
            </div>
            <div class="interface-upload">
              <el-upload action="#" :show-file-list="false" class="avatar-uploader"
                :data="{ name: 'StartButtonImg', type: true }" :http-request="uploadSuccessImg">
                <img v-if="interfaceObj.StartButtonImg"
                  :src="formatImgUrl(interfaceObj.StartButtonImg.img, 140, 180, 3, 90, 'png')" class="avatar" alt
                  width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
              </el-upload>
              <div class="interface-winrecord-top">
                <el-input v-model="interfaceObj.StartButtonImgPad"></el-input>
                <div class="interface-f1">px 间距</div>
              </div>
              <el-tooltip class="item" effect="dark" content="图片像素建议为 104*202px，格式为jpg\bmp\png" placement="top-start">
                <div class="title-icon">?</div>
              </el-tooltip>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name" title="">显示板上边距</div>
            </div>
            <div class="interface-upload">
              <div class="interface-winrecord-top">
                <el-input v-model="interfaceObj.StartButtonImgMarginTop"></el-input>
                <div class="interface-f1">px 上边距</div>
              </div>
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
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">开始按钮</div>
            </div>
            <div class="interface-upload">
              <el-upload action="#" :show-file-list="false" class="avatar-uploader"
                :data="{ name: 'PlayButtonImg', type: true }" :http-request="uploadSuccessImg">
                <img v-if="interfaceObj.PlayButtonImg"
                  :src="formatImgUrl(interfaceObj.PlayButtonImg.img, 750, 750, 3, 90, 'png')" class="avatar" alt
                  width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
              </el-upload>
              <div class="interface-winrecord-top">
                <el-input v-model="interfaceObj.PlayButtonImgTop"></el-input>
                <div class="interface-f1">px 上边距</div>
              </div>
              <el-tooltip class="item" effect="dark" content="图片像素建议为宽度小于750px，格式为jpg\bmp\png" placement="top-start">
                <div class="title-icon">?</div>
              </el-tooltip>
            </div>
          </div>
          <div class="name">奖品图配置</div>
          <div class="interface-text">
            注意：请勿把谢谢参与设置为奖品图片，当用户已达到最多中奖次数或奖品数量为零时再抽奖会显示谢谢参与！
          </div>
          <div class="prize-List-main">
            <div class="interface-item" v-for="(item, index) in prizeOriginArray" :key="index">
              <div class="interface-title">
                <div class="title-name" :title="item.Name"><span v-if="item.type == 2" style="color: red">安慰奖：</span>{{
                  item.Name }}</div>
              </div>
              <div class="interface-upload">
                <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ id: item.PrizeMultiID }"
                  :http-request="changePrizeImg">
                  <img v-if="item.PrizeImg" :src="formatImgUrl(item.PrizeImg, 100, 100, 3, 90, 'png')" class="avatar"
                    alt width="100%" />
                  <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                  <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                </el-upload>
                <el-tooltip class="item" effect="dark" content="图片像素宽度建议为200px，格式为jpg\bmp\png" placement="top-start">
                  <div class="title-icon">?</div>
                </el-tooltip>
              </div>
            </div>
            <!-- 谢谢参与 -->
            <div class="interface-item">
              <div class="interface-title">
                <div class="title-name">谢谢参与</div>
              </div>
              <div class="interface-upload">
                <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'ThanksImg' }"
                  :http-request="uploadSuccessImg">
                  <img v-if="interfaceObj.ThanksImg" :src="formatImgUrl(interfaceObj.ThanksImg, 140, 140, 3, 90, 'png')"
                    class="avatar" alt width="100%" />
                  <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                  <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                </el-upload>
                <el-tooltip class="item" effect="dark" content="图片像素宽度建议为200px，格式为jpg\bmp\png" placement="top-start">
                  <div class="title-icon">?</div>
                </el-tooltip>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
    <el-dialog title="编辑样式" :visible.sync="editTextStyle" style="width: 50%; margin: 0 auto">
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
              <el-color-picker v-model="editTextStyleObj.StandardFontColor"></el-color-picker>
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
              <el-color-picker v-model="editTextStyleObj.NumberFontColor"></el-color-picker>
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
import { formatImgUrl, uploadSuccess } from '@/utils'
export default {
  name: 'scratch',
  props: {
    msg: String,
    uiObj: {
      type: Object,
      default () {
        return {}
      },
    },
    prizeList: {
      type: Array,
      default () {
        return []
      },
    },
  },
  watch: {
    uiObj: {
      handler (val) {
        let uiObj = JSON.stringify(val)
        if (uiObj != '{}') {
          this.interfaceObj = Object.assign({}, JSON.parse(uiObj))
          console.log(val)
        }
      },
      deep: true,
    },
    prizeList: {
      handler (val) {
        if (val.length > 0) {
          this.prizeOriginArray = [...val]
        }
      },
      deep: true,
    },
  },
  created () {
    // let uiObj = JSON.stringify(this.uiObj)
    // if(uiObj != '{}') {
    //   this.interfaceObj = Object.assign({}, JSON.parse(uiObj))
    //   console.log(this.uiObj)
    // }
  },
  data () {
    return {
      formData: {
        MallID: this.$route.query.mallID,
        MallName: this.$store.getters.mallInfo.MallName,
        DateTime: [],
        Name: '',
        Content: '',
        Explain: '',
        ExpireTime: 7,
        PrizeName: '',
        Photo: '',
        ImgUrl: '',
        WeixinRelay: { Title: '', Content: '', Photo: '' },
        DayOfWeekList: [1, 2, 3, 4, 5, 6, 7],
        TimeList: [],
      },
      arr: [],
      interfaceObj: {
        PrizeAreaImg: {
          img: 'sp_mall/66/ua/c0/f0-b4eb-49dd-ab08-e417e37b506b.png',
          width: 689,
          height: 701,
        },
        PrizeAreaImgMarginTop: 230,
        WinButtonImg: 'sp_mall/6a/u6/cc/39-8900-4c70-bb07-eb295a055120.png',
        WinButtonMarginTop: 145,
        BackGroundImg: 'sp_mall/6c/u2/cd/14-72d1-40ac-b636-7d9f18eb3d23.png',
        StartButtonImg: {
          img: 'sp_mall/64/ua/c9/83-1b6d-4ffc-8298-b1516ff29def.png',
          width: 526,
          height: 239,
        },
        StartButtonImgPad: '39',
        StartButtonImgMarginTop: '3',
        PlayButtonImg: {
          img: 'sp_mall/6d/u3/df/37-e78e-4b66-a170-98981bb5ed8d.png',
          width: '227',
          height: '67',
        },
        PlayButtonImgTop: '215',
        CuttingLineImg: '105',
        BackGroundColor: 'rgb(129 125 223)',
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
      },
      //模板组件数据
      mouldArr: [
        {
          PrizeAreaImg: {
            img: 'sp_mall/66/ua/c0/f0-b4eb-49dd-ab08-e417e37b506b.png',
            width: 689,
            height: 701,
          },
          PrizeAreaImgMarginTop: 230,
          WinButtonImg: 'sp_mall/6a/u6/cc/39-8900-4c70-bb07-eb295a055120.png',
          WinButtonMarginTop: 145,
          BackGroundImg: 'sp_mall/6c/u2/cd/14-72d1-40ac-b636-7d9f18eb3d23.png',
          StartButtonImg: {
            img: 'sp_mall/64/ua/c9/83-1b6d-4ffc-8298-b1516ff29def.png',
            width: 526,
            height: 239,
          },
          StartButtonImgPad: '39',
          StartButtonImgMarginTop: '3',
          PlayButtonImg: {
            img: 'sp_mall/6d/u3/df/37-e78e-4b66-a170-98981bb5ed8d.png',
            width: '227',
            height: '67',
          },
          PlayButtonImgTop: '215',
          CuttingLineImg: '105',
          BackGroundColor: 'rgb(129 125 223)',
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
        },
        {
          PrizeAreaImg: {
            img: 'sp_mall/6b/uc/f6/44-c851-4b80-b70e-a9ede610be0c.png',
            width: 750,
            height: 840,
          },
          PrizeAreaImgMarginTop: 230,
          WinButtonImg: 'sp_mall/69/u2/f7/6e-2264-4092-b362-4d03b44f969c.png',
          WinButtonMarginTop: 145,
          BackGroundImg: 'sp_mall/67/u6/f1/a9-2492-4b59-b4fe-035e62727d2a.png',
          StartButtonImg: {
            img: 'sp_mall/6d/u6/fa/67-58d1-4e57-ac0a-578bfe78fe98.png',
            width: 526,
            height: 239,
          },
          StartButtonImgMarginTop: '41',
          StartButtonImgPad: '70',
          PlayButtonImg: {
            img: 'sp_mall/6c/u4/ff/44-2f7f-4237-922f-bc2aa5be3c3e.png',
            width: '137',
            height: '50',
          },
          PlayButtonImgTop: '280',
          CuttingLineImg: '105',
          BackGroundColor: 'rgb(255 223 146)',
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
        },
        //模板三
        {
          PrizeAreaImg: {
            img: 'sp_mall/66/ub/f8/30-26d9-4dcf-a3d7-256d099f962f.png',
            width: 750,
            height: 840,
          },
          PrizeAreaImgMarginTop: 230,
          WinButtonImg: 'sp_mall/69/ue/fb/df-719a-43a9-8c29-22d0a1b1a83b.png',
          WinButtonMarginTop: 145,
          BackGroundImg: 'sp_mall/68/u3/f3/32-b2de-4efc-9b1a-9d4a7b9f2de8.png',
          StartButtonImg: {
            img: 'sp_mall/64/u3/fd/19-695d-4485-bacc-659e9d92f241.png',
            width: 526,
            height: 239,
          },
          StartButtonImgMarginTop: '48',
          StartButtonImgPad: '64',
          PlayButtonImg: {
            img: 'sp_mall/6d/u4/fd/45-5e1c-455d-88fa-c5126c942d9f.png',
            width: '156',
            height: '60',
          },
          PlayButtonImgTop: '250',
          CuttingLineImg: '105',
          BackGroundColor: 'rgb(249 56 139)',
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
        },
        //模板四
        {
          PrizeAreaImg: {
            img: 'sp_mall/6d/uc/f3/f4-7219-4598-9ba0-545878f87d12.png',
            width: 750,
            height: 840,
          },
          PrizeAreaImgMarginTop: 230,
          WinButtonImg: 'sp_mall/60/ua/ff/61-6154-4b7f-a979-b42e36fbc493.png',
          WinButtonMarginTop: 145,
          BackGroundImg: 'sp_mall/61/u2/f1/57-4ba1-4185-88d3-5e3011e0af5f.png',
          StartButtonImg: {
            img: 'sp_mall/67/u4/f1/83-9bec-40b1-a081-a4abc54deff8.png',
            width: 526,
            height: 239,
          },
          StartButtonImgMarginTop: '34',
          StartButtonImgPad: '65',
          PlayButtonImg: {
            img: 'sp_mall/6e/u3/f2/92-d4cb-4506-aada-5290141a6a3f.png',
            width: '165',
            height: '52',
          },
          PlayButtonImgTop: '265',
          CuttingLineImg: '105',
          BackGroundColor: 'rgb(102 46 215)',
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
        },
      ],
      // 编辑文字样式弹窗
      editTextStyle: false,
      prizeOriginArray: [], //奖品原数据
      isDrawRecord: false,
      editTextStyleObj: {
        StandardFontSize: '',
        StandardFontColor: '',
        NumberFontSize: '',
        NumberFontColor: '',
      },
      uiLoading: false,
      isDrawRecord: false,
      lineStyle: '', //切割线的样式
    }
  },
  methods: {
    changePrizeImg (obj) {
      uploadSuccess(obj).then(res => {
        var arr = this.prizeOriginArray.map(item => {
          if (item.PrizeMultiID == obj.data.id) {
            item.PrizeImg = res.path
          }

          return item
        })
        // this.handleOriginData(arr);
      })
    },
    selectMould (index) {
      this.$confirm('更换模板将重置当前界面设置，保存后生效，是否继续?', '提示', {
        type: 'warning',
      })
        .then(() => {
          this.interfaceObj = JSON.parse(JSON.stringify(this.mouldArr[index - 1]))
        })
        .catch(() => {
          this.$message({
            type: 'info',
            message: '已取消修改',
          })
        })
    },
    formatImgUrl,
    testWidthHeight (obj) {
      if (obj.file) {
        return new Promise((res, rej) => {
          let _URL = window.URL || window.webkitURL
          let img = new Image()
          img.onload = function () {
            res({
              width: img.width,
              height: img.height,
            })
          }
          img.src = _URL.createObjectURL(obj.file)
        })
      }
    },
    uploadSuccessImg (obj) {
      // console.log(obj)
      uploadSuccess(obj).then(res => {
        if (obj.data.type) {
          this.testWidthHeight(obj).then(item => {
            this.interfaceObj[obj.data.name]['img'] = res.path
            if (obj.data.name == 'PlayButtonImg') {
              item.width = item.width / 2
              item.height = item.height / 2
            }
            this.interfaceObj[obj.data.name]['width'] = item.width
            this.interfaceObj[obj.data.name]['height'] = item.height
          })
        } else {
          this.interfaceObj[obj.data.name] = res.path
        }
      })
    },
    editText (status) {
      this.editTextStyle = true
      if (status == 2) {
        this.editTextStyleObj = JSON.parse(JSON.stringify(this.interfaceObj.JoinFontStyle))
      } else {
        this.editTextStyleObj = JSON.parse(JSON.stringify(this.interfaceObj.ChanceFontStyle))
      }
      this.editTextStatus = status
    },
    saveEditText () {
      if (this.editTextStatus == 2) {
        this.interfaceObj.JoinFontStyle = JSON.parse(JSON.stringify(this.editTextStyleObj))
      } else {
        this.interfaceObj.ChanceFontStyle = JSON.parse(JSON.stringify(this.editTextStyleObj))
      }
      this.editTextStyle = false
    },
    getUIData () {
      return this.interfaceObj
    },
    getUIPrizeList () {
      return this.PrizeMultiImgList
    },
  },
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

    .phone-mould {
      position: absolute;
      left: 432px;
      top: 95px;

      .phone-mould-li {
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

    .interface-right {}
  }
}

//转盘样式
.wheel-main-content {
  margin: 0 auto;
  // width: 271px;
  width: 375px;
  height: auto;
  position: relative;
  margin-top: 200px;
  min-height: 100px;
  overflow: hidden;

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
            content: '';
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

    .text1 {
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

.gua-bg {
  width: 271px;
  position: absolute;
  left: 50%;
  top: 0;
  transform: translateX(-50%);

  // height: 313px;
  img {
    width: 100%;
  }
}

.gua-img {
  position: absolute;
  left: 50%;
  top: 50%;
  transform: translate(-50%, -50%);

  img {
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

.prize-List-main {
  max-height: 500px;
  overflow: auto;
}

.gun-ul {
  display: flex;
  // padding: 10px;
  box-sizing: border-box;
  position: absolute;
  overflow: hidden;
  left: 50%;
  top: 0;
  transform: translateX(-50%);

  .gun-li {
    padding: 3px;
    position: relative;

    img {
      width: 100%;
    }

    .prize-img-list {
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

.play-btn {
  width: 227px;
  position: absolute;
  left: 50%;
  top: 215px;
  transform: translateX(-50%);
  display: flex;
  justify-content: center;

  img {
    width: 100%;
  }
}
</style>

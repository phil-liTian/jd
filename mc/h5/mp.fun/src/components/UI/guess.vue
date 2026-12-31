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
          <div class="phone-mould"></div>
          <div class="phone">
            <div class="phone-home"></div>
            <div class="phone-content">
              <div
                class="ui-main-content"
                :style="{
                  backgroundImage: `url(${formatImgUrl(interfaceObj.BackGroundImg, 750, 1400, 0, 0, '')}`,
                  backgroundColor: interfaceObj.BackGroundColor,
                }"
              >
                <!-- 中奖记录 -->
                <div class="ui-main">
                  <div
                    class="ui-title"
                    :style="{
                      width: interfaceObj.PrizeAreaImgWidth + 'px',
                      height: interfaceObj.PrizeAreaImgHeight + 'px',
                      marginTop: interfaceObj.PrizeAreaImgMarginTop + 'px',
                    }"
                  >
                    <img :src="`${formatImgUrl(interfaceObj.PrizeAreaImg, 516, 128, 0, 0, 'png')}`" alt="" />
                  </div>
                  <!-- 竞猜活动说明 -->
                  <div class="text-area" :style="{ marginTop: interfaceObj2.TopicMarginTop + 'px' }">
                    <div
                      :style="{
                        backgroundImage: `url(${formatImgUrl(interfaceObj2.TitleBgPhoto, 651, 349, 0, 0, 'png')}`,
                      }"
                    >
                      <div
                        class="text-area-f"
                        :style="{
                          fontSize: interfaceObj2.TitleExplainStyle.StandardFontSize + 'px',
                          color: interfaceObj2.TitleExplainStyle.StandardFontColor,
                        }"
                      >
                        {{ interfaceObj2.TitleExplain }}
                      </div>
                    </div>
                    <div class="edit-tips-one" @click="editText(1, '')"><i class="el-icon-edit"></i>修改</div>
                  </div>
                  <!-- 竞猜列表 -->
                  <div class="guessing-list" :style="{ marginTop: interfaceObj2.ChoseMarginTop + 'px' }">
                    <ul class="guessing-ul">
                      <li
                        class="guessing-li"
                        v-for="(item, index) in interfaceObj2.OptionItems"
                        :key="index"
                        :style="{
                          backgroundImage: `url(${formatImgUrl(interfaceObj2.ChosePhoto, 651, 200, 0, 0, 'png')}`,
                        }"
                      >
                        <div class="left">
                          <div class="left-img">
                            <img :src="formatImgUrl(item.Photo)" alt="" />
                          </div>
                          <div class="left-text">
                            <div
                              class="left-text-f1"
                              :style="{
                                fontSize: item.NameStyle.StandardFontSize + 'px',
                                color: item.NameStyle.StandardFontColor,
                              }"
                            >
                              {{ item.Name }}
                              <div class="edit-tips-one" v-if="index == 0" @click="editText(2, index)"><i class="el-icon-edit"></i>修改</div>
                            </div>
                            <div
                              class="left-text-f2"
                              :style="{
                                fontSize: item.VirtualVotesStyle.StandardFontSize + 'px',
                                color: item.VirtualVotesStyle.StandardFontColor,
                              }"
                            >
                              已有<span
                                class="left-text-f3"
                                :style="{
                                  fontSize: item.VirtualVotesStyle.NumberFontSize + 'px',
                                  color: item.VirtualVotesStyle.NumberFontColor,
                                }"
                                >{{ item.VirtualVotes }}</span
                              >人支持
                              <div class="edit-tips-one" v-if="index == 0" @click="editText(3, index)"><i class="el-icon-edit"></i>修改</div>
                            </div>
                          </div>
                        </div>
                        <div class="right">
                          <img :src="`${formatImgUrl(interfaceObj2.SupportPhoto, 138, 66, 0, 0, 'png')}`" alt="" />
                        </div>
                      </li>
                    </ul>
                  </div>

                  <!-- 分享按钮 -->
                  <div class="share-btn" :style="{ marginTop: interfaceObj.InputMarginTop + 'px' }">
                    <img :src="`${formatImgUrl(interfaceObj.InputImg, 236, 64, 0, 0, 'png')}`" alt="" />
                  </div>
                </div>

                <div class="btn-list-fixed">
                  <div
                    class="btn-list-p btn-list-p1"
                    :style="{
                      top: interfaceObj.PrizeMarginTop + 'px',
                      right: interfaceObj.PrizeMarginRight + 'px',
                    }"
                  >
                    <img :src="`${formatImgUrl(interfaceObj.PrizeImg, 48, 136, 0, 0, 'png')}`" alt="" />
                  </div>
                  <div
                    class="btn-list-p btn-list-p2"
                    :style="{
                      top: interfaceObj.RuleMarginTop + 'px',
                      right: interfaceObj.RuleMarginRight + 'px',
                    }"
                  >
                    <img :src="`${formatImgUrl(interfaceObj.RuleImg, 48, 136, 0, 0, 'png')}`" />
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
              <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'BackGroundImg' }" :http-request="uploadSuccessImg">
                <img
                  v-if="interfaceObj.BackGroundImg"
                  :src="formatImgUrl(interfaceObj.BackGroundImg, 100, 100, 2, 90, 'png')"
                  class="avatar"
                  alt
                  width="100%"
                />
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
              <div class="title-name">活动标题</div>
            </div>
            <div class="interface-upload">
              <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'PrizeAreaImg' }" :http-request="uploadSuccessImg">
                <img v-if="interfaceObj.PrizeAreaImg" :src="formatImgUrl(interfaceObj.PrizeAreaImg, 100, 100, 2, 90, 'png')" class="avatar" alt width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
              </el-upload>
              <div class="interface-winrecord-top">
                <el-input-number v-Int :min="0" v-model="interfaceObj.PrizeAreaImgMarginTop" :controls="false"></el-input-number>
                <div class="interface-f1">px 上边距</div>
              </div>
              <el-tooltip class="item" effect="dark" content="图片像素建议为 516*127px，格式为jpg\bmp\png" placement="top-start">
                <div class="title-icon">?</div>
              </el-tooltip>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">活动介绍</div>
            </div>
            <div class="interface-upload">
              <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'RuleImg' }" :http-request="uploadSuccessImg">
                <img v-if="interfaceObj.RuleImg" :src="formatImgUrl(interfaceObj.RuleImg, 100, 100, 2, 90, 'png')" class="avatar" alt width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
              </el-upload>
              <div class="interface-winrecord-top">
                <el-input-number v-Int :min="0" v-model="interfaceObj.RuleMarginTop" :controls="false"></el-input-number>
                <div class="interface-f1">px 上边距</div>
              </div>
              <div class="interface-winrecord-top">
                <el-input-number v-Int :min="0" v-model="interfaceObj.RuleMarginRight" :controls="false"></el-input-number>
                <div class="interface-f1">px 侧边距</div>
              </div>
              <el-tooltip class="item" effect="dark" content="图片像素建议为 48*136px，格式为jpg\bmp\png" placement="top-start">
                <div class="title-icon">?</div>
              </el-tooltip>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">奖品介绍</div>
            </div>
            <div class="interface-upload">
              <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'PrizeImg' }" :http-request="uploadSuccessImg">
                <img v-if="interfaceObj.PrizeImg" :src="formatImgUrl(interfaceObj.PrizeImg, 100, 100, 2, 90, 'png')" class="avatar" alt width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
              </el-upload>
              <div class="interface-winrecord-top">
                <el-input-number v-Int :min="0" v-model="interfaceObj.PrizeMarginTop" :controls="false"></el-input-number>
                <div class="interface-f1">px 上边距</div>
              </div>
              <div class="interface-winrecord-top">
                <el-input-number v-Int :min="0" v-model="interfaceObj.PrizeMarginRight" :controls="false"></el-input-number>
                <div class="interface-f1">px 侧边距</div>
              </div>
              <el-tooltip class="item" effect="dark" content="图片像素建议为 48*136px，格式为jpg\bmp\png" placement="top-start">
                <div class="title-icon">?</div>
              </el-tooltip>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">分享引导按钮</div>
            </div>
            <div class="interface-upload">
              <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'InputImg' }" :http-request="uploadSuccessImg">
                <img v-if="interfaceObj.InputImg" :src="formatImgUrl(interfaceObj.InputImg, 100, 100, 2, 90, 'png')" class="avatar" alt width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
              </el-upload>
              <div class="interface-winrecord-top">
                <el-input-number v-Int :min="0" v-model="interfaceObj.InputMarginTop" :controls="false"></el-input-number>
                <div class="interface-f1">px 上边距</div>
              </div>
              <div class="interface-winrecord-top">
                <el-input-number v-Int :min="0" v-model="interfaceObj.InputMarginRight" :controls="false"></el-input-number>
                <div class="interface-f1">px 侧边距</div>
              </div>
              <el-tooltip class="item" effect="dark" content="图片像素建议为 236*64px，格式为jpg\bmp\png" placement="top-start">
                <div class="title-icon">?</div>
              </el-tooltip>
            </div>
          </div>

          <div class="name">题目设置</div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">题目上边距</div>
            </div>
            <div class="interface-upload">
              <div class="interface-winrecord-top">
                <el-input-number v-Int :min="0" v-model="interfaceObj2.TopicMarginTop" :controls="false"></el-input-number>
                <div class="interface-f1">px 上边距</div>
              </div>
              <div class="interface-winrecord-top">
                <el-checkbox v-model="interfaceObj2.IsSetBackGround">配置背景</el-checkbox>
                <el-checkbox v-model="interfaceObj2.IsSetText">配置文字</el-checkbox>
              </div>
            </div>
          </div>
          <div class="interface-item" v-if="interfaceObj2.IsSetBackGround">
            <div class="interface-title">
              <div class="title-name">竞猜题目背景图</div>
            </div>
            <div class="interface-upload">
              <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'TitleBgPhoto' }" :http-request="uploadSuccessImg2">
                <img
                  v-if="interfaceObj2.TitleBgPhoto"
                  :src="formatImgUrl(interfaceObj2.TitleBgPhoto, 100, 100, 2, 90, 'png')"
                  class="avatar"
                  alt
                  width="100%"
                />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
              </el-upload>
              <el-tooltip class="item" effect="dark" content="图片像素建议为 651*349px，格式为jpg\bmp\png" placement="top-start">
                <div class="title-icon">?</div>
              </el-tooltip>
            </div>
          </div>
          <div class="interface-item" v-if="interfaceObj2.IsSetText">
            <div class="interface-title">
              <div class="title-name">竞猜题目说明</div>
            </div>
            <div class="interface-upload">
              <el-input v-model="interfaceObj2.TitleExplain" type="textarea" :rows="3" placeholder="请输入内容" maxlength="80"></el-input>
            </div>
          </div>
          <div class="name">选项设置</div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">选项框底图</div>
            </div>
            <div class="interface-upload">
              <div class="interface-upload">
                <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'ChosePhoto' }" :http-request="uploadSuccessImg2">
                  <img v-if="interfaceObj2.ChosePhoto" :src="formatImgUrl(interfaceObj2.ChosePhoto, 100, 100, 2, 90, 'png')" class="avatar" alt width="100%" />
                  <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                  <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                </el-upload>
                <el-tooltip class="item" effect="dark" content="图片像素建议为 651*200px，格式为jpg\bmp\png" placement="top-start">
                  <div class="title-icon">?</div>
                </el-tooltip>
              </div>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">选项数量</div>
            </div>
            <div class="interface-upload">
              <el-select v-model="interfaceObj2.OptionCount" @change="changeCount">
                <el-option v-for="item in [2, 3, 4, 5, 6]" :label="item" :key="item" :value="item"></el-option>
              </el-select>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">正确选项</div>
            </div>
            <div class="interface-upload">
              <el-select v-model="interfaceObj2.CorrectOptionIndex">
                <el-option v-for="item in rightArr" :label="item" :key="item" :value="item"></el-option>
              </el-select>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">支持按钮</div>
            </div>
            <div class="interface-upload">
              <div class="interface-upload">
                <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'SupportPhoto' }" :http-request="uploadSuccessImg2">
                  <img
                    v-if="interfaceObj2.SupportPhoto"
                    :src="formatImgUrl(interfaceObj2.SupportPhoto, 100, 100, 2, 90, 'png')"
                    class="avatar"
                    alt
                    width="100%"
                  />
                  <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                  <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                </el-upload>
                <el-tooltip class="item" effect="dark" content="图片像素建议为 138*66px，格式为jpg\bmp\png" placement="top-start">
                  <div class="title-icon">?</div>
                </el-tooltip>
              </div>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">已支持按钮</div>
            </div>
            <div class="interface-upload">
              <div class="interface-upload">
                <el-upload action="#" :show-file-list="false" class="avatar-uploader" :data="{ name: 'IsSupportPhoto' }" :http-request="uploadSuccessImg2">
                  <img
                    v-if="interfaceObj2.IsSupportPhoto"
                    :src="formatImgUrl(interfaceObj2.IsSupportPhoto, 100, 100, 2, 90, 'png')"
                    class="avatar"
                    alt
                    width="100%"
                  />
                  <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                  <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                </el-upload>
                <el-tooltip class="item" effect="dark" content="图片像素建议为 138*66px，格式为jpg\bmp\png" placement="top-start">
                  <div class="title-icon">?</div>
                </el-tooltip>
              </div>
            </div>
          </div>
          <div class="interface-item">
            <div class="interface-title">
              <div class="title-name">选项上边距</div>
            </div>
            <div class="interface-upload">
              <div class="interface-upload"><el-input-number v-Int :min="0" v-model="interfaceObj2.ChoseMarginTop" :controls="false"></el-input-number>px</div>
            </div>
          </div>
          <div class="name">选项设置</div>
          <div v-for="(item, index) in interfaceObj2.OptionItems" :key="index">
            <div class="interface-item">
              <div class="interface-title">
                <div class="title-name">{{ item.OptionIndexName }}图片</div>
              </div>
              <div class="interface-upload">
                <el-upload
                  action="#"
                  :show-file-list="false"
                  class="avatar-uploader"
                  :data="{ name: 'Photo', index: index }"
                  :http-request="uploadSuccessImgOption"
                >
                  <img v-if="item.Photo" :src="formatImgUrl(item.Photo, 100, 100, 2, 90, 'png')" class="avatar" alt width="100%" />
                  <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                  <!-- <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，300x300</div> -->
                </el-upload>

                <el-tooltip class="item" effect="dark" content="图片像素建议为100*100px，格式为jpg\bmp\png" placement="top-start">
                  <div class="title-icon">?</div>
                </el-tooltip>
              </div>
            </div>
            <div class="interface-item">
              <div class="interface-title">
                <div class="title-name">{{ item.OptionIndexName }}名称</div>
              </div>
              <div class="interface-upload">
                <div><el-input maxlength="15" v-model="item.Name"></el-input></div>
              </div>
            </div>
            <div class="interface-item">
              <div class="interface-title">
                <div class="title-name">虚拟票数</div>
              </div>
              <div class="interface-upload">
                <div>
                  <el-input-number v-Int :min="0" v-model="item.VirtualVotes" :controls="false"></el-input-number>
                </div>
                <div class="title-name">虚拟票数不纳入开奖计算</div>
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
              <el-input-number v-Int :min="0" v-model="editTextStyleObj.StandardFontSize" :controls="false"></el-input-number>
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
        <el-form-item label="数字文案" label-width="100px" v-if="editTextStyleObj.NumberFontSize">
          <div class="edit-text-item">
            <div>文字大小</div>
            <div class="edit-text-ipt">
              <el-input-number v-Int :min="0" v-model="editTextStyleObj.NumberFontSize" :controls="false"></el-input-number>
            </div>
            <div>PX</div>
          </div>
          <div class="edit-text-item" v-if="editTextStyleObj.NumberFontSize">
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
      default() {
        return {}
      },
    },
    prizeList: {
      type: Array,
      default() {
        return []
      },
    },
  },
  watch: {
    uiObj: {
      handler(val) {
        let uiObj = JSON.stringify(val)
        if (uiObj != '{}') {
          var obj = Object.assign({}, JSON.parse(uiObj))
          this.interfaceObj = obj.uiObj
          this.interfaceObj2 = obj.itemsObj
          //   console.log(val)
          this.changeCount(this.interfaceObj2.OptionCount, true)
        }
      },
      deep: true,
    },
    prizeList: {
      handler(val) {
        if (val.length > 0) {
          this.prizeOriginArray = [...val]
        }
      },
      deep: true,
    },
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
      obj: {
        bgImg: 'sp_mall/61/xd/1d/03-d33c-454d-9670-694a6f2250f5.png',
        title: 'sp_mall/66/x4/10/e8-a84d-4a85-8223-08c39ce4084f.png',
        reactImg: 'sp_mall/6e/x0/19/9d-4c33-4444-90ac-0852fa2214d4.png',
        shareImg: 'sp_mall/6d/xe/19/cf-27f8-4ca7-92c2-84d827382d02.png',
        prizeImg: 'sp_mall/62/xd/14/4d-bc37-4d85-9479-07ceef67c3c9.png', //奖品介绍
        activityImg: 'sp_mall/6e/x6/13/6c-2519-442a-8e92-b7cf00c53f4e.png', //活动介绍
        textImg: 'sp_mall/68/x6/12/60-7654-4b33-b5bf-2d272561cb65.png', //
      },
      arr: [],
      interfaceObj: {
        BackGroundImg: 'sp_mall/61/xd/1d/03-d33c-454d-9670-694a6f2250f5.png',
        BackGroundColor: '#f6785e',
        PrizeAreaImg: 'sp_mall/66/x4/10/e8-a84d-4a85-8223-08c39ce4084f.png', //标题图片宽度
        PrizeAreaImgWidth: '258', //标题图片宽度
        PrizeAreaImgHeight: '64', //标题图片高度
        PrizeAreaImgMarginTop: '55', //标题图片上边距
        RuleImg: 'sp_mall/6e/x6/13/6c-2519-442a-8e92-b7cf00c53f4e.png', //竞猜活动介绍
        RuleMarginTop: '92', //活动介绍上边距
        RuleMarginRight: '0', //活动介绍侧边距
        PrizeImg: 'sp_mall/62/xd/14/4d-bc37-4d85-9479-07ceef67c3c9.png', //奖品介绍
        PrizeMarginTop: '12', //奖品介绍上边距
        PrizeMarginRight: '0', //奖品介绍侧边距
        InputImg: 'sp_mall/6d/xe/19/cf-27f8-4ca7-92c2-84d827382d02.png', //分享引导图片
        InputMarginTop: '0', //分享上边距
        InputMarginRight: '0', //分享侧边距
      },
      //题目剩余字段对象
      interfaceObj2: {
        CorrectOptionIndex: 1,
        CorrectOptionName: '选项一',
        TopicMarginTop: '55',
        IsSetBackGround: true,
        IsSetText: true,
        TitleBgPhoto: 'sp_mall/68/x6/12/60-7654-4b33-b5bf-2d272561cb65.png',
        TitleExplain: '活动说明：这里是竞猜题目说明，选择你支持的球队，点下“支持TA”按钮，即可参加本次竞猜活动。',
        TitleExplainStyle: {
          StandardFontSize: '14',
          StandardFontColor: '#fff',
          NumberFontSize: '',
          NumberFontColor: '',
        },
        ChosePhoto: 'sp_mall/6e/x0/19/9d-4c33-4444-90ac-0852fa2214d4.png', //
        OptionCount: '2', //选项的数量
        SupportPhoto: 'sp_mall/68/xb/5f/25-25e1-475c-b7cb-ee40f6e9e012.png', //支持按钮
        IsSupportPhoto: 'sp_mall/60/x6/90/e6-edb3-4ca3-a757-19847950c517.png', //已支持按钮
        ChoseMarginTop: '25', //选项上边距
        OptionItems: [
          {
            Name: '选项标题',
            OptionIndexName: '选项一',
            OptionIndex: '1',
            NameStyle: {
              StandardFontSize: '12',
              StandardFontColor: '#000',
              NumberFontSize: '',
              NumberFontColor: '',
            },
            Photo: 'sp_mall/60/x6/ue/98-6c16-4a6a-b9bc-b1927422a1ee.png',
            VirtualVotes: '0',
            VirtualVotesStyle: {
              StandardFontSize: '10',
              StandardFontColor: '#000',
              NumberFontSize: '10',
              NumberFontColor: '#F4A700',
            },
          },
          {
            Name: '选项标题',
            OptionIndexName: '选项二',
            OptionIndex: '2',
            NameStyle: {
              StandardFontSize: '12',
              StandardFontColor: '#000',
              NumberFontSize: '',
              NumberFontColor: '',
            },
            Photo: 'sp_mall/60/x6/ue/98-6c16-4a6a-b9bc-b1927422a1ee.png',
            VirtualVotes: '0',
            VirtualVotesStyle: {
              StandardFontSize: '10',
              StandardFontColor: '#000',
              NumberFontSize: '10',
              NumberFontColor: '#F4A700',
            },
          },
        ], //选项的值
      },
      optionItemObj: {
        Name: '选项标题',
        OptionIndexName: '',
        OptionIndex: '',
        NameStyle: {
          StandardFontSize: '12',
          StandardFontColor: '#000',
          NumberFontSize: '',
          NumberFontColor: '',
        },
        Photo: 'sp_mall/60/x6/ue/98-6c16-4a6a-b9bc-b1927422a1ee.png',
        VirtualVotes: '0',
        VirtualVotesStyle: {
          StandardFontSize: '10',
          StandardFontColor: '#000',
          NumberFontSize: '10',
          NumberFontColor: '#F4A700',
        },
      },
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
      checked: false,
      textarea: '',
      cnText: ['一', '二', '三', '四', '五', '六', '七', '八'],
      rightArr: [1, 2],
    }
  },
  methods: {
    changePrizeImg(obj) {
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
    selectMould(index) {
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
    testWidthHeight(obj) {
      if (obj.file) {
        return new Promise((res, rej) => {
          let _URL = window.URL || window.webkitURL
          let img = new Image()
          img.onload = function() {
            res({
              width: Math.floor(img.width),
              height: Math.floor(img.height),
            })
          }
          img.src = _URL.createObjectURL(obj.file)
        })
      }
    },
    uploadSuccessImg(obj) {
      uploadSuccess(obj).then(res => {
        if (obj.data.name == 'PrizeAreaImg') {
          this.testWidthHeight(obj).then(item => {
            this.interfaceObj[obj.data.name] = res.path
            this.interfaceObj.PrizeAreaImgWidth = Math.floor(item.width / 2)
            this.interfaceObj.PrizeAreaImgHeight = Math.floor(item.height / 2)
          })
        } else {
          this.interfaceObj[obj.data.name] = res.path
        }
      })
    },
    //选项的上传图片
    uploadSuccessImg2(obj) {
      uploadSuccess(obj).then(res => {
        this.interfaceObj2[obj.data.name] = res.path
      })
    },
    uploadSuccessImgOption(obj) {
      uploadSuccess(obj).then(res => {
        this.interfaceObj2.OptionItems[obj.data.index]['Photo'] = res.path
      })
    },
    changeCount(row, isFrist) {
      console.log('-----', row, isFrist)

      if (!isFrist) {
        this.interfaceObj2.CorrectOptionIndex = ''
      }

      if (this.interfaceObj2.OptionItems.length > row) {
        let len = this.interfaceObj2.OptionItems.length
        //删除多余元素
        for (let i = 0; i < len - row; i++) {
          this.interfaceObj2.OptionItems.pop()
          this.rightArr.pop()
        }
      } else {
        let len = this.interfaceObj2.OptionItems.length
        //加入元素
        for (let i = 0; i < row - len; i++) {
          let obj = JSON.parse(JSON.stringify(this.optionItemObj))
          obj.OptionIndexName = '选项' + this.cnText[i + len]
          obj.OptionIndex = i + len + 1
          obj.NameStyle = this.interfaceObj2.OptionItems[0].NameStyle
          obj.VirtualVotesStyle = this.interfaceObj2.OptionItems[0].VirtualVotesStyle
          this.interfaceObj2.OptionItems.push(obj)
          this.rightArr.push(i + len + 1)
        }
      }
      //判断是否是首次进入，首次进入重新计算数组的数量
      if (isFrist) {
        let len = this.interfaceObj2.OptionItems.length
        this.rightArr = []
        //加入元素
        for (let i = 0; i < len; i++) {
          this.rightArr.push(i + 1)
        }
      }
    },
    editText(status, index) {
      this.editTextStyle = true
      if (status == 2) {
        this.editTextStyleObj = JSON.parse(JSON.stringify(this.interfaceObj2.OptionItems[index].NameStyle))
      } else if (status == 3) {
        this.editTextStyleObj = JSON.parse(JSON.stringify(this.interfaceObj2.OptionItems[index].VirtualVotesStyle))
      } else {
        this.editTextStyleObj = JSON.parse(JSON.stringify(this.interfaceObj2.TitleExplainStyle))
      }
      this.editTextStatus = status
      this.editIndex = index
    },
    saveEditText() {
      if (this.editTextStatus == 2) {
        this.interfaceObj2.OptionItems = this.interfaceObj2.OptionItems.map(item => {
          item.NameStyle = JSON.parse(JSON.stringify(this.editTextStyleObj))
          return item
        })
      } else if (this.editTextStatus == 3) {
        this.interfaceObj2.OptionItems = this.interfaceObj2.OptionItems.map(item => {
          item.VirtualVotesStyle = JSON.parse(JSON.stringify(this.editTextStyleObj))
          return item
        })
      } else {
        this.interfaceObj2.TitleExplainStyle = JSON.parse(JSON.stringify(this.editTextStyleObj))
      }
      this.editTextStyle = false
      this.editIndex = -1
    },
    getUIData() {
      this.interfaceObj2.CorrectOptionName = this.interfaceObj2.CorrectOptionIndex
        ? this.interfaceObj2.OptionItems[this.interfaceObj2.CorrectOptionIndex - 1].OptionIndexName
        : ''
      return { uiObj: this.interfaceObj, itemsObj: this.interfaceObj2 }
    },
    getUIPrizeList() {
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
    height: 1036px;
    overflow: auto;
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
.text-area {
  position: relative;
}
.text-area .edit-tips-one {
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
  right: -20px;
  top: 50px;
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
.ui-main-content {
  background-size: 100% auto;
  background-repeat: no-repeat;
  overflow: auto;
  position: relative;
  min-height: 100%;
  img {
    width: 100%;
  }
}
.ui-main {
  .ui-title {
    width: 5.16rem;
    height: 1.28rem;
    margin: 0 auto;
    margin-top: 1.1rem;
  }
  .guessing-list {
    margin-top: 0.5rem;
    .guessing-ul {
      display: flex;
      justify-content: center;
      align-items: center;
      flex-wrap: wrap;
      .guessing-li {
        width: 6.51rem;
        height: 2rem;
        border-radius: 0.4rem;
        margin-bottom: 0.2rem;
        display: flex;
        justify-content: space-between;
        align-items: center;
        background-size: 100% 100%;
        padding: 0.21rem;
        .left {
          display: flex;
          align-items: center;
          .left-img {
            width: 1.6rem;
            height: 1.6rem;
            border-radius: 0.19rem;
            overflow: hidden;
            img {
              width: 100%;
              height: 100%;
              object-fit: contain;
            }
          }
          .left-text {
            margin-left: 0.2rem;
            .left-text-f1 {
              font-family: PingFangSC-Semibold;
              font-size: 0.24rem;
              color: #303133;
              letter-spacing: 0;
              font-weight: 600;
              line-height: 0.33rem;
              margin-bottom: 0.06rem;
              position: relative;
            }
            .left-text-f2 {
              font-family: PingFangSC-Regular;
              font-size: 0.2rem;
              color: #606266;
              letter-spacing: 0;
              font-weight: 400;
              line-height: 0.28rem;
              position: relative;
            }
            .left-text-f3 {
              font-family: PingFangSC-Semibold;
              font-size: 0.2rem;
              color: #f4a700;
              letter-spacing: 0;
              font-weight: 600;
              line-height: 0.28rem;
            }
          }
        }
        .right {
          width: 1.38rem;
          height: 0.66rem;
        }
      }
    }
  }
}
.share-btn {
  margin: 0 auto;
  width: 2.36rem;
  height: 0.64rem;
}
.details-main {
  width: 100vw;
  // height: 100vh;
  margin: 0;
  padding: 0;
  overflow: auto;
  background: rgb(233, 213, 213);
  background-size: 100% auto;
  background-repeat: no-repeat;
}
.btn-list-fixed {
  .btn-list-p {
    position: absolute;
    right: 0;
    width: 0.48rem;
    height: 1.36rem;
  }
  .btn-list-p1 {
    top: 0.24rem;
  }
  .btn-list-p2 {
    top: 1.84rem;
  }
}
.text-area {
  width: 6.51rem;
  height: 3.49rem;
  margin: 0 auto;
  margin-top: 1.1rem;
  & > div {
    width: 100%;
    height: 100%;
    background-size: 100% 100%;
    overflow: auto;
  }
  .text-area-f {
    font-family: PingFangSC-Medium;
    font-size: 0.28rem;
    color: #ffffff;
    line-height: 0.36rem;
    letter-spacing: 0;
    font-weight: 500;
    padding: 0.51rem;
    margin-top: 0.9rem;
  }
}
.detail-prize-main {
  margin-top: 0.46rem;
  max-height: 6rem;
  overflow: auto;
}
.detail-prize {
  display: flex;
  align-items: center;
  padding-bottom: 0.32rem;
  padding-top: 0.32rem;
  border-bottom: 0.01rem solid #ebebeb;
  overflow: auto;
  &:first-child {
    padding-top: 0;
  }
  &:last-child {
    margin-bottom: 0;
    padding-bottom: 0;
    border-bottom: none;
  }
  .left {
    width: 1.26rem;
    height: 1.26rem;
    margin-right: 0.24rem;
    img {
      width: 100%;
      border-radius: 0.1rem;
    }
  }
  .right {
    flex: 1;
    .line-one {
      font-family: PingFangSC-Medium;
      font-size: 0.28rem;
      color: #606266;
      letter-spacing: 0;
      line-height: 0.36rem;
      margin-bottom: 0.06rem;
      display: flex;
      justify-content: space-between;
      .line-one-fontcolor {
        color: #e6a23c;
      }
    }
    .line-two {
      font-family: PingFangSC-Medium;
      font-size: 0.24rem;
      color: #606266;
      letter-spacing: 0;
      line-height: 0.36rem;
    }
  }
}
.prize-bg {
  background-image: linear-gradient(-42deg, rgba(254, 236, 215, 0.8) 0%, #feecd7 100%) !important;
  background-color: #fff !important;
}
.prize-color {
  color: rgb(225 108 48) !important;
}
.prize-photo {
  border-radius: 50%;
  overflow: hidden;
}
</style>

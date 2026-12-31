<template>
  <div>
    <el-dialog title="添加附件" :visible="true" append-to-body width="700px" @close="handleClose">
      <div class="main">
        <el-form :label-position="labelPosition" ref="form" label-width="140px">
          <el-form-item label="附件类型">
            <el-radio-group v-model="type" @change="changeType" size="small">
              <el-radio :label="1">图片</el-radio>
              <el-radio :label="2">视频</el-radio>
              <el-radio :label="3">文件</el-radio>
              <el-radio :label="4">图文消息</el-radio>
              <el-radio :label="5">小程序消息</el-radio>
            </el-radio-group>
          </el-form-item>
        </el-form>
        <template v-if="type == 1">
          <el-form
            :model="form1"
            :label-position="labelPosition"
            :rules="rules1"
            ref="form1"
            label-width="140px"
          >
            <el-form-item label="图片内容" prop="src">
              <el-upload
                action="#"
                class="upload-demo"
                :file-list="form1.src"
                :limit="1"
                :on-remove="
                  file => {
                    uploadRemoveHandle(file, 'form1');
                  }
                "
                :http-request="
                  res => {
                    uploadFileHandle(res, 'form1');
                  }
                "
              >
                <el-button size="small" type="primary" plain>上传文件</el-button>
                <div slot="tip" class="keywords-tip wd-430">
                  仅支持PNG\JPEG\JPG\GIF格式格式，图片大小不超过10mb
                </div>
              </el-upload>
            </el-form-item>
          </el-form>
        </template>
        <template v-if="type == 2">
          <el-form
            :model="form2"
            :label-position="labelPosition"
            :rules="rules2"
            ref="form2"
            label-width="140px"
          >
            <el-form-item label="视频内容" prop="src">
              <el-upload
                action="#"
                class="upload-demo"
                :file-list="form2.src"
                :limit="1"
                :on-remove="
                  file => {
                    uploadRemoveHandle(file, 'form2');
                  }
                "
                :http-request="
                  res => {
                    uploadTextFile(res, 'form2');
                  }
                "
              >
                <el-button size="small" type="primary" plain>上传文件</el-button>
                <div slot="tip" class="keywords-tip wd-430">
                  仅支持MP4格式，视频大小不超过10mb
                </div>
              </el-upload>
            </el-form-item>
          </el-form>
        </template>
        <template v-if="type == 3">
          <el-form
            :model="form3"
            :label-position="labelPosition"
            :rules="rules3"
            ref="form3"
            label-width="140px"
          >
            <el-form-item label="文件" prop="src">
              <el-upload
                action="#"
                class="upload-demo"
                :file-list="form3.src"
                :limit="1"
                :on-remove="
                  file => {
                    uploadRemoveHandle(file, 'form3');
                  }
                "
                :http-request="
                  res => {
                    uploadTextFile(res, 'form3');
                  }
                "
              >
                <el-button size="small" type="primary" plain>上传文件</el-button>
                <div slot="tip" class="keywords-tip wd-430">
                  可传入word、ppt、excel、压缩文件格式等，不超过20mb
                </div>
              </el-upload>
            </el-form-item>
          </el-form>
        </template>
        <template v-if="type == 4">
          <el-form
            :model="form4"
            :label-position="labelPosition"
            :rules="rules4"
            ref="form4"
            label-width="140px"
          >
            <el-form-item label="图文信息标题" prop="title">
              <el-input
                placeholder="请输入图文消息标题，标题不超过64个汉字"
                v-model="form4.title"
                :maxlength="64"
              ></el-input>
            </el-form-item>
            <el-form-item label="图文链接" prop="url">
              <el-input placeholder="以http或https开头" v-model="form4.url"></el-input>
            </el-form-item>
            <el-form-item label="图文描述">
              <el-input
                :maxlength="256"
                placeholder="不多于256个汉字"
                v-model="form4.desc"
              ></el-input>
            </el-form-item>
            <el-form-item label="图文封面">
              <el-upload
                action="#"
                class="upload-demo"
                :file-list="form4.src"
                :limit="1"
                :on-remove="
                  file => {
                    uploadRemoveHandle(file, 'form4');
                  }
                "
                :http-request="
                  res => {
                    uploadFileHandle(res, 'form4');
                  }
                "
              >
                <el-button size="small" type="primary" plain>上传文件</el-button>
                <div slot="tip" class="keywords-tip wd-430">
                  仅支持PNG\JPEG\JPG\GIF格式，图片大小不超过2mb
                </div>
              </el-upload>
            </el-form-item>
          </el-form>
        </template>
        <template v-if="type == 5">
          <el-form
            :model="form5"
            :label-position="labelPosition"
            :rules="rules5"
            ref="form5"
            label-width="140px"
          >
            <el-form-item label="小程序消息标题" prop="title">
              <el-input
                placeholder="请输入图文消息标题，标题不超过64个汉字"
                v-model="form5.title"
                :maxlength="64"
              ></el-input>
            </el-form-item>
            <el-form-item label="小程序消息封面" prop="src">
              <el-upload
                action="#"
                class="upload-demo"
                :file-list="form5.src"
                :limit="1"
                :on-remove="
                  file => {
                    uploadRemoveHandle(file, 'form5');
                  }
                "
                :http-request="
                  res => {
                    uploadFileHandle(res, 'form5');
                  }
                "
              >
                <el-button size="small" type="primary" plain>上传文件</el-button>
                <div slot="tip" class="keywords-tip wd-430">
                  上传宽、高不超过800PX，宽高比例5:4，大小在 2MB
                  以内的图片。建议尺寸520PX*416PX,仅支持png/jpg/jpeg格式
                </div>
              </el-upload>
            </el-form-item>
            <el-form-item label="跳转环境" prop="navigateType">
              <el-select
                v-model="form5.navigateType"
                placeholder="请选择"
                class="wd-300"
                @change="typeChangeHandle"
              >
                <el-option
                  v-for="item in navigateoptions"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                >
                </el-option> </el-select
            ></el-form-item>
            <el-form-item label="微信小程序" prop="appid" v-if="form5.navigateType == 2">
              <el-select
                v-model="form5.appid"
                placeholder="请选择"
                class="wd-300"
                @change="appletChangeHandle()"
              >
                <el-option
                  v-for="(item, index) in appletoptions"
                  :key="index"
                  :label="`${item.name} (${item.appId}) `"
                  :value="item.appId"
                >
                </el-option> </el-select
            ></el-form-item>
            <el-form-item label="消息跳转地址">
              <system
                ref="editSys"
                :iscross="false"
                :isInline="false"
                :sysOption="sysOption"
                :isPianYi="true"
                :sysFuncId="funcId"
                :sysRes="resList[0]"
                :mallID="mallId"
                @typeHandle="typeHandle"
                tip="请选择消息跳转地址"
              ></system>
            </el-form-item>
            <el-form-item label="">
              <div>
                注：小程序需关联企业微信，需在企微后台应用管理添加对应小程序应用。系统功能、自定义链接默认为运营平台已绑定的项目小程序
              </div>
            </el-form-item>
          </el-form>
        </template>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="handleClose">取 消</el-button>
        <el-button type="primary" @click="getAppendIxData">确 认</el-button>
      </span>
    </el-dialog>
    <div v-if="isShowCropper">
      <el-dialog
        append-to-body
        title="选择图片"
        :visible.sync="isShowCropper"
        width="1000px"
        top="100px"
        class="mp-tpl-dialog"
      >
        <template v-if="isShowCropper">
          <div style="height: 650px">
            <VueCropper
              ref="vue_cropper"
              :img="cropper.img"
              :canScale="true"
              :autoCrop="true"
              :full="true"
              :autoCropWidth="750"
              :enlarge="imgEnlarge"
              :autoCropHeight="cropper.autoCropHeight"
              @realTime="debounce"
            ></VueCropper>
          </div>
          <span slot="footer" class="dialog-footer">
            <el-button @click="isShowCropper = false">取消</el-button>
            <el-button type="primary" @click="confirmCropperHandle">确 定</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import PicCanvas from "./pic-canvas";
import { uploadImg, uploadFileQW } from "../utils/img";
import { VueCropper } from "vue-cropper";
import System from "mp.sys";
import { getRes, updateRes } from "../api/system";
import { getMiniAppList } from "../api/message";
const sysOption = [
  { value: 1, text: "系统功能页面选择", show: true },
  { value: 2, text: "自定义地址输入（微信小程序其他页面）", show: true }
];
export default {
  name: "appendix",
  props: {
    mallID: {
      type: String | Number,
      default: ""
    },
    isEdit: {
      type: Boolean,
      default: false
    },
    appendixObj: {
      type: Object,
      default() {
        return {};
      }
    }
  },
  components: {
    PicCanvas,
    VueCropper,
    System
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  data() {
    return {
      imgEnlarge: 10,
      hasDefault: false,
      sysOption: [
        { value: 1, text: "系统功能页面选择", show: true },
        { value: 2, text: "自定义地址输入（微信小程序其他页面）", show: true },
        { value: 0, text: "不配置跳转地址", show: false },
        { value: 3, text: "小程序跳转", show: false }
      ],
      dialogVisible: true,
      labelPosition: "right",
      navigateoptions: [
        { label: "微信小程序", value: 2 },
        { label: "第三方小程序", value: 3 }
      ],
      funcId: "640741",
      resList: [{}],
      subform: {
        keylist: [],
        //跳转地址
        CmsType: "",
        navigateType: 2,
        wxMiniAppId: ""
      },
      type: 1,
      form1: {
        src: []
      },
      form2: {
        src: []
      },
      form3: {
        src: []
      },
      form4: {
        src: [],
        title: "",
        url: "",
        desc: ""
      },
      form5: {
        src: [],
        appid: "",
        title: "",
        link: "",
        desc: "",
        funcId: "",
        navigateType: 2
      },
      isShowCropper: false,
      cropper: {
        img: "",
        prop: "",
        fileName: ""
      },
      filetypes1: ["PNG", "JPEG", "JPG", "GIF"],
      filetypes2: ["MP4"],
      filetypes3: ["word", "ppt", "excel", "xlsx", "7z", "rar", "zip"],
      filetypes4: ["PNG", "JPEG", "JPG", "GIF"],
      filetypes5: ["PNG", "JPEG", "JPG"],
      size: {
        form1: 10 * 1024 * 1024,
        form2: 10 * 1024 * 1024,
        form3: 20 * 1024 * 1024,
        form4: 2 * 1024 * 1024,
        form5: 2 * 1024 * 1024
      },
      appletoptions: [],
      resIDList: [],
      rules1: {
        src: [
          { required: true, trigger: "change", message: "请选择图片" },
          {
            validator: (rule, value, callback) => {
              console.log(rule, value);
              if (!value || !value.length) {
                callback(new Error("请选择图片"));
              } else if (!value[0] || !value[0].src) {
                callback(new Error("请选择图片"));
              }
              callback();
            }
          }
        ]
      },
      rules2: {
        src: [
          { required: true, trigger: "change", message: "请选择视频" },
          {
            validator: (rule, value, callback) => {
              console.log(rule, value);
              if (!value || !value.length) {
                callback(new Error("请选择图片"));
              } else if (!value[0] || !value[0].fullPath) {
                callback(new Error("请选择图片"));
              }
              callback();
            }
          }
        ]
      },
      rules3: {
        src: [
          { required: true, trigger: "change", message: "请选择文件" },
          {
            validator: (rule, value, callback) => {
              console.log(rule, value);
              if (!value || !value.length) {
                callback(new Error("请选择文件"));
              } else if (!value[0] || !value[0].fullPath) {
                callback(new Error("请选择文件"));
              }
              callback();
            }
          }
        ]
      },
      rules4: {
        title: [{ required: true, trigger: "blur", message: "请输入图文信息标题" }],
        url: [{ required: true, trigger: "blur", message: "请输入图文链接" }],
        src: [
          { required: true, trigger: "change", message: "请选择图片" },
          {
            validator: (rule, value, callback) => {
              if (!value || !value.length) {
                callback(new Error("请选择图片"));
              } else if (!value[0] || !value[0].src) {
                callback(new Error("请选择图片"));
              }
              callback();
            }
          }
        ]
      },
      rules5: {
        title: [{ required: true, trigger: "blur", message: "请输入小程序标题" }],
        appid: [{ required: true, trigger: "blur", message: "请选择小程序" }],
        src: [
          { required: true, trigger: "change", message: "请选择图片" },
          {
            validator: (rule, value, callback) => {
              if (!value || !value.length) {
                callback(new Error("请选择图片"));
              } else if (!value[0] || !value[0].src) {
                callback(new Error("请选择图片"));
              }
              callback();
            }
          }
        ]
      }
    };
  },
  mounted() {
    this.getMiniAppList();
    if (this.isEdit) {
      this.setAppendixData();
    }
    this.getRes();
  },
  methods: {
    debounce(item) {
      _.debounce(
        () => {
          this.realTime(item);
        },
        20,
        {
          trailing: true
        }
      )();
    },
    realTime(item) {
      // state.previews = item
      // 获取实际裁剪框 宽高
      setTimeout(() => {
        let cropper = this.$refs.vue_cropper;
        cropper.cropW = cropper.cropW || 1;
        cropper.cropH = cropper.cropH || 1;
        // this.imgEnlarge = 750 / cropper.cropW;
      }, 10);
      console.log(this.imgEnlarge);
    },
    changeType(row) {
      // this.$refs.form1.resetFields();
      // this.$refs.form2.resetFields();
      // this.$refs.form3.resetFields();
      // this.$refs.form4.resetFields();
      console.log(this.$refs[`form${row}`]);
      this.$refs[`form${row}`].clearValidate();
    },
    setAppendixData() {
      console.log(this.appendixObj);
      let data = this.appendixObj;
      switch (data.msgtype) {
        case "image":
          this.type = 1;
          this.form1 = {
            src: [
              { name: data.image.attachName, src: data.image.imgUrl, fullPath: data.image.imgUrl }
            ]
          };
          break;
        case "video":
          this.type = 2;
          this.form2 = {
            src: [
              { name: data.video.attachName, src: data.video.imgUrl, fullPath: data.video.imgUrl }
            ]
          };
          break;
        case "file":
          this.type = 3;
          this.form3 = {
            src: [{ name: data.file.attachName, src: data.file.imgUrl, fullPath: data.file.imgUrl }]
          };
          break;
        case "link":
          this.type = 4;
          this.form4 = {
            title: data.link.title,
            url: data.link.url,
            desc: data.link.desc,
            src: [{ name: data.link.attachName, src: data.link.imgUrl, fullPath: data.link.imgUrl }]
          };
          if (!data.link.imgUrl) {
            this.form4.src = [];
          }
          break;
        case "miniprogram":
          this.type = 5;
          this.form5 = {
            title: data.miniprogram.title,
            funcId: data.miniprogram.funcId,
            desc: data.miniprogram.desc,
            appid: data.miniprogram.appid,
            src: [
              {
                name: data.miniprogram.attachName,
                src: data.miniprogram.imgUrl,
                fullPath: data.miniprogram.imgUrl
              }
            ],
            navigateType: data.miniprogram.navigateType ? data.miniprogram.navigateType : 2
          };
          this.setSysOption(data.miniprogram.navigateType);
          this.resIDList = [data.miniprogram.funcId];
          this.funcId = data.miniprogram.funcId;
          break;
        default:
          break;
      }
    },
    appletChangeHandle() {},
    getRes() {
      let data = { resIDList: this.resIDList };
      getRes(data).then(res => {
        this.resList = res?.d || [{}];
      });
    },
    typeHandle(CmsType) {
      this.subform.CmsType = CmsType;
      // this.$refs.form.clearValidate("CmsType");
    },
    setSysOption(val) {
      let isThrid = val == 3;
      let { sysOption } = this;
      sysOption.forEach(item => {
        if (item.value == 3) {
          item.show = isThrid;
        }
        if (isThrid && item.value != 3) {
          item.show = false;
        } else if (!isThrid && item.value != 3) {
          item.show = true;
        }
        if (item.value == 0) {
          item.show = false;
        }
      });
      this.sysOption = [...sysOption];
    },
    typeChangeHandle(val) {
      this.form5.appid = "";
      let isThrid = val == 3;
      let { sysOption, hasDefault } = this;
      sysOption.forEach(item => {
        if (item.value == 3) {
          item.show = isThrid;
        }
        if (isThrid && item.value != 3) {
          item.show = false;
        } else if (!isThrid && item.value != 3) {
          item.show = true;
        }
        if (item.value == 0) {
          item.show = false;
        }
      });

      if (isThrid) {
        this.$refs.editSys.manualHandle({
          CmsType: 3,
          Miniprogram: { AppID: "", Path: "", ExtraData: "" }
        });
      } else {
        this.subform.CmsType = hasDefault ? -1 : 1;
        this.$refs.editSys.manualHandle({ CmsType: hasDefault ? -1 : 1 });
      }

      this.sysOption = [...sysOption];
    },
    //获取微信小程序
    getMiniAppList() {
      let { mallId, mallID } = this;
      mallId = mallID ? mallID : mallId;
      let data = { mallId, publish: true };
      getMiniAppList(data).then(res => {
        let { m, d } = res;
        if (m == 1) {
          this.appletoptions = d;
        }
      });
    },
    async getAppendIxData() {
      let data = {};
      this.$refs[`form${this.type}`].validate(async (valid, error) => {
        if (!valid) return;
        switch (this.type) {
          case 1:
            data = {
              msgtype: "image",
              image: {
                imgUrl: this.form1.src[0]?.src,
                attachName: this[`form${this.type}`].src[0]?.name
              }
            };
            break;
          case 2:
            data = {
              msgtype: "video",
              video: {
                videoUrl: this.form2.src[0]?.fullPath,
                attachName: this[`form${this.type}`].src[0]?.name
              }
            };
            break;
          case 3:
            data = {
              msgtype: "file",
              file: {
                fileUrl: this.form3.src[0]?.fullPath,
                attachName: this[`form${this.type}`].src[0]?.name
              }
            };
            break;
          case 4:
            data = {
              msgtype: "link",
              link: {
                title: this.form4.title,
                imgUrl: this.form4.src[0]?.src,
                desc: this.form4.desc,
                url: this.form4.url,
                attachName: this[`form${this.type}`].src[0]?.name
              }
            };
            break;
          case 5:
            let id = await this.submit();
            if (id == -1) return;
            data = {
              msgtype: "miniprogram",
              miniprogram: {
                title: this.form5.title,
                imgUrl: this.form5.src[0]?.src,
                appid: this.form5.appid,
                funcId: id,
                attachName: this[`form${this.type}`].src[0]?.name,
                navigateType: this.form5.navigateType
              }
            };
            break;
          default:
            break;
        }
        this.$emit("getData", data);
      });
    },
    submit() {
      let that = this;
      let id = "";
      return new Promise(reslove => {
        this.$refs.form5.validate((valid, error) => {
          if (!valid) {
            reslove(-1);
            return false;
          }
          this.$refs.editSys.getRefForm().validate(async (svalid, error) => {
            if (!svalid || !valid) {
              reslove(-1);
              return false;
            }
            let data = that.$refs.editSys.getData();
            data = { ...data, MallID: that.mallId };
            let updateList = [data];
            let res = await updateRes({ updateList });
            let [sysFuncId] = res.d || [];
            if (this.subform.CmsType == -1) {
              sysFuncId = -1;
              sysFuncTitle = sysDefaultTitle;
            }

            // that.$emit("getInfo", result);
            reslove(sysFuncId);
          });
        });
      });
    },
    handleClose() {
      this.$emit("close");
    },
    beforeUpload([res, index]) {
      const { type, size, name } = res.file;
      let typeflag = this[`filetypes${this.type}`].some(f => {
        return type.includes(f.toLowerCase()) || name.toLowerCase().indexOf(f) > -1;
      });
      let sizeflag = true;
      if (!typeflag) {
        this.$message.error(`仅支持${this[`filetypes${this.type}`].join("/")}格式!`);
        return false;
      }
      if (index) {
        sizeflag = size <= this.size[index];
      } else {
        sizeflag = true;
      }
      if (!sizeflag) {
        this.$message.error(`超出大小限制!`);
        return false;
      }
      return typeflag && sizeflag;
    },
    async uploadFileHandle(val, index) {
      if (!this.beforeUpload(arguments)) {
        return;
      }
      let file = val.file;
      // this.cropper.img = URL.createObjectURL(new Blob([val.file]));
      // this.cropper.prop = index;
      // this.cropper.fileName = file.name;
      // this.isShowCropper = true;
      const res = await uploadImg({ file: file });
      const { path, prev, fullPath } = res;
      this[index].src = [
        {
          name: file.name,
          src: prev,
          _src: path,
          fullPath
        }
      ];
    },
    uploadRemoveHandle(val, index) {
      this[index].src = [];
    },
    async uploadTextFile(val, index) {
      if (!this.beforeUpload(arguments)) {
        this[index].src = [];
        return;
      }
      let file = val.file;
      const res = await uploadFileQW({ file });
      console.log(res);
      const { fullPath, prev, path } = res;
      this[index].src = [{ name: file.name, src: prev, _src: path, fullPath }];
    },
    confirmCropperHandle() {
      this.$refs["vue_cropper"].getCropBlob(async data => {
        const val = new window.File([data], "1.png", { type: data.type });
        const res = await uploadImg({ file: val });
        const { path, prev, fullPath } = res;
        this[this.cropper.prop].src = [
          {
            name: this.cropper.fileName,
            src: prev,
            _src: path,
            fullPath
          }
        ];
        this.isShowCropper = false;
      });
    }
  }
};
</script>
<style lang="scss" scoped></style>

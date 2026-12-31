<template>
  <div class="lz-pane" v-loading="loading" element-loading-text="正在获取信息。。。">
    <el-form
      ref="formData"
      :model="formData"
      :rules="rules"
      label-position="left"
      style="margin-top: 2%; margin-left:50px;"
      :label-width="100"
    >
      <el-form-item label="内容频道:" prop="channelCode">
        <el-radio-group v-model="formData.channelCode">
          <el-radio label="0">出行常识</el-radio>
          <el-radio label="1">本地资讯</el-radio>
          <el-radio label="2">其他资讯</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item v-if="formData.channelCode == 1" label="覆盖地域:" prop="cityCode">
        <el-select
          v-model="formData.cityCode"
          multiple
          placeholder="请选择覆盖地域(可多选)"
          style="width: 240px"
        >
          <el-option
            v-for="item in cityOptionList"
            :key="item.id"
            :label="item.cityName"
            :value="item.cityCode"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="内容类型:" prop="infoType">
        <el-radio-group v-model="formData.infoType">
          <el-radio label="0">自定义</el-radio>
          <el-radio label="1">外链</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="人群类型:" prop="crowdType">
        <el-select
          v-model="formData.crowdId"
          multiple
          placeholder="请选择人群类型(支持多选)"
          style="width: 240px"
        >
          <el-option
            v-for="item in crowdOptionList"
            :key="item.id"
            :label="item.crowdName"
            :value="item.id"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="内容标题:" prop="infoName">
        <el-input v-clearEmoij v-model.trim="formData.infoName" style="width: 300px" clearable placeholder="请输入标题关键字" maxlength="30" show-word-limit />
      </el-form-item>
      <el-form-item label="内容简介:" prop="infoOverview">
        <el-input v-clearEmoij v-model.trim="formData.infoOverview" style="width: 300px" clearable placeholder="请输入标题关键字" maxlength="100" show-word-limit />
      </el-form-item>
      <el-form-item label="封面主图：" prop="infoCover">
        <pic-select
          :pic-type="1"
          :picWidth='1000'
          :pic-height='1000'
          v-model="formData.infoCover"
          @change="handlePicChange"
          picFormatTip="请上传jpg/png/jpeg格式文件，建议尺寸200*120，大小不超过1MB" />
      </el-form-item>
      <el-form-item label="发布时间:" prop="releaseTime">
        <el-radio-group v-model="formData.sendType">
          <el-radio label="1">立即发布</el-radio>
          <el-radio label="2">定时发布</el-radio>
        </el-radio-group>
        <el-date-picker
          v-if="formData.sendType == 2 "
          style="margin-left: 20px"
          value-format="YYYY-MM-DD HH:mm:ss"
          v-model="formData.releaseTime"
          :disabled-date="disabledDate"
          @change="changeEndTime"
          type="datetime"
          placeholder="选择日期" />
      </el-form-item>
      <el-form-item v-if="formData.infoType == 0" label="内容排版：" prop="infoContent">
        <!-- <Editor
          api-key="1f8973l7k2l1qoihc02d0jqkh67zpjrb0n8jmoycehmb74lt"
          :init="editorInit"
          v-model="formData.infoContent" /> -->
        <QuillEditor v-model="formData.infoContent" />
      </el-form-item>
      <el-form-item v-if="formData.infoType == 1" label="外链地址:" prop="infoLink">
        <div>
          <el-input v-clearEmoij v-model="formData.infoLink" style="width: 300px" clearable placeholder="请输入外链地址" maxlength="100" show-word-limit />
          <div style="font-size: 12px;">
            内部链接示例：/pages/index/index?【参数】
          </div>
          <div style="font-size: 12px; margin-top: -15px">
            外部链接示例：https://www.baidu.com（域名需要小程序开白）
          </div>
        </div>
      </el-form-item>
    </el-form>
    <div style="text-align: center">
      <el-button type="primary" @click="handleDialogFormConfirm">保存</el-button>
      <el-button @click="handleCancel">取消</el-button>
    </div>
  </div>
</template>
<script>
import { addOrUpdate, getCityList, getCrowdList, getFormData } from '@/api/informationManage';
import { closePage } from '@/components/tagNav';
import { ElMessage } from 'element-plus';
import { createStorage, uploadPath } from '@/api/storage';

export default {
  name: 'createInformation',
  data() {
    const validateUrl = (rule, value, callback) => {
      const reg = /^(https|\/pages)/g;
      if (this.formData.infoLink === '') {
        callback(new Error('外链地址不可为空'));
      }
      if (!this.formData.infoLink.match(reg)) {
        callback(new Error('请按示例格式配置外链地址'));
      }
      callback();
    };
    const validateInfoContent = (_rule, value, callback) => {
      const emptyList = [
        '',
        '<p><br></p>',
        '<h1><br></h1>',
        '<h2><br></h2>',
        '<h3><br></h3>',
        '<h4><br></h4>',
        '<h5><br></h5>',
        '<h6><br></h6>',
        '<p class="ql-align-center"><br></p> ',
        '<p class="ql-align-right ql-direction-rtl"><br></p>',
      ];
      if (emptyList.includes(value)) {
        callback(new Error('该内容不可为空'));
      }
      if (value.length >= 20000) {
        callback(new Error('内容过长请重新输入'));
      }
      callback();
    };
    return {
      uploadPath,
      formData: {
        id: '',
        releaseTime: null,
        channelCode: '0',
        cityCode: [],
        crowdId: [],
        infoType: '0',
        infoName: '',
        infoOverview: '',
        infoCover: '',
        infoContent: '',
        infoLink: '',
        sendType: '1',
      },
      loading: false,
      cityOptionList: [],
      crowdOptionList: [],
      editorInit: {
        language: 'zh_CN',
        convert_urls: false,
        height: '400px',
        plugins: ['advlist', 'autolink', 'lists', 'link', 'image', 'charmap', 'preview', 'anchor', 'searchreplace', 'visualblocks', 'code', 'fullscreen', 'insertdatetime', 'media', 'table', 'help', 'wordcount'],
        toolbar: 'undo redo | blocks | bold italic backcolor | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | removeformat | help',
        file_picker_callback: (callback, value, meta) => {
          let filetype = '.pdf, .txt, .zip, .rar, .7z, .doc, .docx, .xls, .xlsx, .ppt, .pptx, .mp3, .mp4';
          let materialType = '';
          switch (meta.filetype) {
            case 'image':
              filetype = '.jpg, .jpeg, .png, .gif';
              materialType = '1';
              break;
            case 'media':
              filetype = '.mp3, .mp4';
              break;
            case 'file':
            default:
          }
          const input = document.createElement('input');
          input.setAttribute('type', 'file');
          input.setAttribute('accept', filetype);
          input.click();
          input.onchange = function () {
            const file = this.files[0];
            if (file.type === 'video/mp4' || file.type.indexOf('video') !== -1) {
              materialType = '3';
            } else if (file.type === 'audio/mpeg' || file.type === 'audio/mp3' || file.type.indexOf('audio') !== -1) {
              materialType = '2';
            }
            if (materialType === '1') {
              // 图片上传
              const fileData = new FormData();
              fileData.append('file', file);
              createStorage(fileData)
                .then((res) => {
                  if (res.data.errno === 0) {
                    // 成功则将返回的url传入callback回调函数中
                    // callback 接受两个参数， url 和 图片名称
                    // 注意图片名称必须要传
                    callback(res.data.data.url, { title: res.data.data.name });
                  }
                });
            } else {
              // 音频、视频上传
              const fileData = new FormData();
              fileData.append('file', file);
              fileData.append('materialType', materialType);
              createStorage(fileData)
                .then((res) => {
                  if (res.data.errno === 0) {
                    callback(res.data.data.url, { title: res.data.data.name });
                  }
                });
            }
          };
        },
        // 复制粘贴图片 需先上传服务器
        images_upload_handler(blobInfo) {
          return new Promise((resolve, reject) => {
            const formData = new FormData();
            if ((blobInfo.blob().size / 1024) > 2048) {
              reject('上传失败，单张图片不可大于2M，请重新上传');
              return;
            }
            formData.append('file', blobInfo.blob(), blobInfo.filename());
            createStorage(formData)
              .then((res) => {
                resolve(res.data.data.url);
              })
              .catch(() => {
                reject('上传失败，请重新上传');
              });
          });
        },
      },
      rules: {
        channelCode: [
          {
            required: true,
            message: '该内容不可为空',
            trigger: 'blur',
          },
        ],
        cityCode: [
          {
            required: true,
            message: '该内容不可为空',
            trigger: ['blur', 'change'],
          },
        ],
        infoType: [
          {
            required: true,
            message: '该内容不可为空',
            trigger: ['blur', 'change'],
          },
        ],
        infoName: [
          {
            required: true,
            message: '内容标题不可为空',
            trigger: ['blur', 'change'],
          },
        ],
        infoOverview: [
          {
            required: true,
            message: '内容简介不可为空',
            trigger: ['blur', 'change'],
          },
        ],
        infoCover: [
          {
            required: true,
            message: '上传图片不可为空',
            trigger: ['change'],
          },
        ],
        infoContent: [
          {
            required: true,
            validator: validateInfoContent,
            trigger: ['blur', 'change'],
          },
        ],
        infoLink: [
          {
            required: true,
            validator: validateUrl,
            trigger: ['blur', 'change'],
          },
        ],
      },
    };
  },

  created() {
    this.getData();
  },

  methods: {
    // 清除表单验证
    handlePicChange() {
      this.$refs.formData.clearValidate('infoCover');
    },
    getData() {
      this.citySelect();
      this.crowdSelect();
      if (this.$route.query.id == null) {
        return;
      }
      this.loading = true;
      const infoId = this.$route.query.id;
      getFormData(infoId)
        .then((res) => {
          this.formData = res.data.data;
          // if (this.formData.releaseTime) {
          //   this.selectReleaseTime = '2';
          // }

          if (!this.formData.sendType) {
            this.formData.sendType = '1';
          }
          this.loading = false;
        })
        .catch(() => {
          console.log('catch');
        });
    },
    disabledDate(time) {
      return time.getTime() < Date.now() - 8.64e7;
    },
    changeEndTime(val) {
      const date = new Date(val).getTime();
      const now = new Date().getTime();
      if (date < new Date().getTime() - 900) {
        ElMessage.error('所选时间不能小于当前时间');
        this.formData.releaseTime = null;
      }
    },
    citySelect() {
      getCityList()
        .then((res) => {
          this.cityOptionList = res.data.data;
        })
        .catch((res) => {
          console.log('catch');
        });
    },
    crowdSelect() {
      getCrowdList()
        .then((res) => {
          this.crowdOptionList = res.data.data;
        })
        .catch((res) => {
          console.log('catch');
        });
    },
    // 时间格式化
    formattedTime(val) {
      const date = new Date(val);
      const year = date.getFullYear();
      const month = (`0${date.getMonth() + 1}`).slice(-2);
      const day = (`0${date.getDate()}`).slice(-2);
      const hour = (`0${date.getHours()}`).slice(-2);
      const minute = (`0${date.getMinutes()}`).slice(-2);
      const second = (`0${date.getSeconds()}`).slice(-2);
      return `${year}-${month}-${day} ${hour}:${minute}:${second}`;
    },
    handleDialogFormConfirm() {
      this.$refs.formData.validate((valid) => {
        if (valid) {
          if (this.formData.infoType === '1') {
            this.formData.infoContent = '';
          }
          if (this.formData.channelCode !== '1') {
            this.formData.cityCode = [];
          }
          if (this.formData.sendType === '2' && (this.formData.releaseTime === '' || this.formData.releaseTime === null)) {
            ElMessage.error({
              title: '提示',
              message: '定时发布时间不能为空!',
            });
            return;
          }
          if (this.formData.sendType !== '2') {
            this.formData.releaseTime = this.formattedTime(new Date());
          } else {
            const dateTime = this.formData.releaseTime;
            this.formData.releaseTime = this.formattedTime(dateTime);
          }
          addOrUpdate(this.formData)
            .then((res) => {
              ElMessage.success({
                title: '成功',
                message: '操作成功',
              });
              this.getData();
              this.handleCancel();
            })
            .catch(() => {
              console.log('catch');
              ElMessage.error({
                title: '成功',
                message: '操作失败',
              });
            });
        }
      });
    },

    handleCancel() {
      // this.$router.push({ path: '/contentCenter/informationManage', query: { _t: Date.now() } });
      closePage(this.$router.push({
        path: '/contentCenter/informationManage',
        query: { _t: Date.now() },
      }));
    },
  },
};

</script>

<style scoped lang="scss">

</style>

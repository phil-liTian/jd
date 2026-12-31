<template>
  <div class="lz-pane" v-loading="loading" element-loading-text="正在获取信息。。。">
    <el-form
      ref="formData"
      :model="formData"
      :rules="rules"
      label-position="left"
      style="margin-top: 2%; margin-left:50px;"
      :label-width="110"
    >
      <el-form-item label="活动标题:" prop="infoName">
        <el-input v-clearEmoij v-model.trim="formData.infoName" style="width: 300px" clearable placeholder="请输入标题" maxlength="20" show-word-limit :disabled="this.$route.query.type === 'view'" />
      </el-form-item>
      <el-form-item label="活动封面：" prop="infoCover">
        <pic-select
          :disabled="this.$route.query.type === 'view'"
          :pic-type="1"
          :picWidth='0'
          :pic-height='0'
          v-model="formData.infoCover"
          @change="handlePicChange"
          :maxFileSize='5'
          picFormatTip="仅支持png/jpg/jpeg格式，建议尺寸为790*350，大小不超过2MB" />
      </el-form-item>
      <el-form-item label="活动时间:" required>
        <el-form-item prop="startTime">
          <el-date-picker
            style="margin-right: 20px"
            value-format="YYYY-MM-DD HH:mm:ss"
            v-model="formData.startTime"
            :disabled-date="disabledDate"
            :disabled="this.$route.query.type === 'view'"
            @change="changeStartTime"
            type="datetime"
            placeholder="开始时间"
          />
        </el-form-item>
        至
        <el-form-item prop="endTime">
          <el-date-picker
            style="margin-left: 20px"
            value-format="YYYY-MM-DD HH:mm:ss"
            v-model="formData.endTime"
            :disabled-date="disabledDate"
            :disabled="this.$route.query.type === 'view' || isLongTerm == 1"
            @change="changeEndTime"
            type="datetime"
            placeholder="结束时间"
          />
        </el-form-item>
        <span
          :value="isLongTerm"
          @click="this.$route.query.type === 'view' ? '' : changeRadio()"
          :class="this.$route.query.type === 'view' ? 'check-btn-disabled' : 'check-btn'"
        >
          <div
            :class="isLongTerm ? this.$route.query.type === 'view' ? 'check-icon-active-disabled' : 'check-icon-active' : 'check-icon'"
          />
          长期有效
        </span>
      </el-form-item>
      <el-form-item label="跳转方式:" prop="jumpType">
        <el-radio-group v-model="formData.jumpType" :disabled="this.$route.query.type === 'view'" @change="changeJumpType">
          <el-radio :label="1">链接</el-radio>
          <el-radio :label="2">小程序</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item v-if="formData.jumpType == '1'" label="跳转路径:" prop="infoLink">
        <div>
          <el-input :disabled="this.$route.query.type === 'view'" v-clearEmoij v-model="formData.infoLink" style="width: 300px" clearable placeholder="请输入外链地址" maxlength="100" show-word-limit />
          <div style="font-size: 12px;">
            内部链接示例：/pages/index/index?【参数】
          </div>
          <div style="font-size: 12px; margin-top: -15px">
            外部链接示例：https://www.baidu.com（域名需要小程序开白）
          </div>
        </div>
      </el-form-item>
      <el-form-item v-if="formData.jumpType == '2'" label="小程序APPID:" prop="appId">
        <div>
          <el-input :disabled="this.$route.query.type === 'view'" v-clearEmoij v-model="formData.appId" style="width: 300px" clearable placeholder="请输入目标小程序的app id" maxlength="100" show-word-limit />
        </div>
      </el-form-item>
      <el-form-item v-if="formData.jumpType == '2'" label="小程序路径:" prop="appPath">
        <div>
          <el-input :disabled="this.$route.query.type === 'view'" v-clearEmoij v-model="formData.appPath" style="width: 300px" clearable placeholder="请输入跳转过去后的路径" maxlength="200" show-word-limit />
        </div>
      </el-form-item>
    </el-form>
    <div style="text-align: center">
      <el-button v-if="this.$route.query.type !== 'view'" type="primary" @click="handleDialogFormConfirm">保存</el-button>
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
  name: 'trafficPutCreateInformation',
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
    const validateEndTime = (rule, value, callback) => {
      if (this.isLongTerm) {
        callback();
      } else if (!this.isLongTerm && !this.formData.endTime) {
        callback(new Error('活动时间不可为空'));
      }
      callback();
    };
    return {
      uploadPath,
      formData: {
        id: '',
        channelCode: '3',
        jumpType: 1,
        infoName: '',
        infoCover: '',
        infoLink: '',
        startTime: '',
        endTime: '',
      },
      isLongTerm: false,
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
        jumpType: [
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
        startTime: [
          {
            required: true,
            message: '活动时间不可为空',
            trigger: ['blur', 'change'],
          },
        ],
        endTime: [
          {
            required: true,
            trigger: ['blur', 'change'],
            validator: validateEndTime,
          },
        ],
        infoCover: [
          {
            required: true,
            message: '上传图片不可为空',
            trigger: ['change'],
          },
        ],
        infoLink: [
          {
            required: true,
            validator: validateUrl,
            trigger: ['blur', 'change'],
          },
        ],
        appId: [
          {
            required: true,
            message: '该内容不可为空',
            trigger: ['blur', 'change'],
          },
        ],
        appPath: [
          {
            required: true,
            message: '该内容不可为空',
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
      if (this.$route.query.id == null) {
        return;
      }
      this.loading = true;
      const infoId = this.$route.query.id;
      getFormData(infoId)
        .then((res) => {
          this.formData = res.data.data;

          if (!res.data.data.endTime) {
            this.isLongTerm = true;
          } else {
            this.isLongTerm = false;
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
    changeStartTime(val) {
      const date = new Date(val).getTime();
      const now = new Date().getTime();
      if (date < new Date().getTime() - 900) {
        ElMessage.error('所选时间不能小于当前时间');
        this.formData.startTime = null;
      }
    },
    changeEndTime(val, type) {
      const date = new Date(val).getTime();
      const now = new Date().getTime();
      if (date < new Date().getTime() - 900) {
        ElMessage.error('所选时间不能小于当前时间');
        this.formData.endTime = null;
      }
    },
    changeJumpType(v) {
      this.formData.infoLink = '';
      this.formData.appId = '';
      this.formData.appPath = '';
    },
    changeRadio() {
      this.isLongTerm = !this.isLongTerm;
      if (this.isLongTerm) {
        this.formData.endTime = '';
        this.$refs.formData.validateField('endTime', (valid) => {});
        // this.$refs.formData.clearValidate('endTime');
      }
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
          addOrUpdate({ ...this.formData, updateTime: '' })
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
        path: '/contentCenter/activityList',
        query: { _t: Date.now() },
      }));
    },
  },
};

</script>

<style scoped lang="scss">
.check-btn {
  margin-left: 10px;
  display: flex;
  align-items: center;
  gap: 10px;
  color: #606266;
  cursor: pointer;
  -webkit-user-select: none; /* 针对WebKit浏览器（如Safari和旧版Chrome） */
  -moz-user-select: none; /* 针对Mozilla Firefox浏览器 */
  -ms-user-select: none; /* 针对微软Internet Explorer和Edge浏览器 */
  user-select: none; /* 标准属性，适用于现代浏览器 */
}
.check-btn-disabled {
  margin-left: 10px;
  display: flex;
  align-items: center;
  gap: 10px;
  color: #a8abb2;
  cursor: not-allowed;
  -webkit-user-select: none; /* 针对WebKit浏览器（如Safari和旧版Chrome） */
  -moz-user-select: none; /* 针对Mozilla Firefox浏览器 */
  -ms-user-select: none; /* 针对微软Internet Explorer和Edge浏览器 */
  user-select: none; /* 标准属性，适用于现代浏览器 */
}
.check-icon-active-disabled {
  width: 12px;
  height: 12px;
  border: 1px solid #e4e7ed;
  border-radius: 50%;
  background-color:#a8abb2;
  box-shadow: inset 0 0 0 4px #f5f7fa;
}
.check-icon {
  width: 14px;
  height: 14px;
  border:1px solid #dcdfe6;
  border-radius: 50%;
}
.check-icon-active {
  width: 4.3px;
  height: 4.3px;
  border: 6px solid #1c50ab;
  border-radius: 50%;
  background-color: transparent;
}
.check-icon:hover {
  border:1px solid #1c50ab;
}
</style>

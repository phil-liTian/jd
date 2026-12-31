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

      <el-form-item label="内容标题:" prop="tittle">
        <el-input v-clearEmoij v-model.trim="formData.tittle" style="width: 300px" clearable placeholder="请输入标题关键字" maxlength="30" show-word-limit />
      </el-form-item>
      <el-form-item label="封面主图：" prop="img">
        <pic-select
          :pic-type="1"
          :picWidth='1000'
          :pic-height='1000'
          v-model="formData.img"
          @change="handlePicChange"
          picFormatTip="请上传jpg/png/jpeg格式文件，建议尺寸200*120，大小不超过1MB" />
      </el-form-item>
      <el-form-item label="发布时间:" prop="releaseTime">
        <el-radio-group v-model="selectReleaseTime">
          <el-radio label="0">立即发布</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="联系方式:" prop="phone">
        <el-input v-clearEmoij v-model.trim="formData.phone" onkeyup="value=value.replace(/[^0-9]/g,'')" style="width: 300px" clearable placeholder="请输入联系方式" maxlength="20" />
      </el-form-item>
      <el-form-item label="内容排版：" prop="content">
        <!-- <Editor
          api-key="1f8973l7k2l1qoihc02d0jqkh67zpjrb0n8jmoycehmb74lt"
          :init="editorInit"
          v-model="formData.content" /> -->
        <QuillEditor v-model="formData.content" />
      </el-form-item>

    </el-form>
    <div style="text-align: center">
      <el-button type="primary" @click="handleDialogFormConfirm">发布</el-button>
      <el-button @click="handleCancel">取消</el-button>
    </div>
  </div>
</template>
<script>
import { addOrUpdate, editList, getCityList, getCrowdList, getFormData, lostFoundAdd } from '@/api/informationManage';
import { closePage } from '@/components/tagNav';
import { ElMessage } from 'element-plus';
import { createStorage, uploadPath } from '@/api/storage';

export default {
  name: 'createInformation',
  data() {
    return {
      uploadPath,
      formData: {
        id: '',
        releaseTime: null,
        channelCode: '0',
        cityCode: [],
        crowdId: [],
        tittle: '',
        phone: '',
        img: '',
        content: '',
      },
      loading: false,
      cityOptionList: [],
      crowdOptionList: [],
      selectReleaseTime: '0',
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
        tittle: [
          {
            required: true,
            message: '内容标题不可为空',
            trigger: ['blur', 'change'],
          },
        ],
        phone: [
          {
            required: true,
            message: '联系方式不可为空',
            trigger: ['blur', 'change'],
          },
        ],
        img: [
          {
            required: true,
            message: '上传图片不可为空',
            trigger: ['change'],
          },
        ],
        content: [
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
    this.formData = JSON.parse(decodeURIComponent(localStorage.getItem('loseItem')));
  },

  methods: {
    // 清除表单验证
    handlePicChange() {
      this.$refs.formData.clearValidate('img');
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
          if (this.formData.releaseTime) {
            this.selectReleaseTime = '1';
          }
          this.loading = false;
        })
        .catch(() => {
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
          if (this.formData.channelCode !== '1') {
            this.formData.cityCode = [];
          }

          if (this.selectReleaseTime !== '1') {
            this.formData.releaseTime = this.formattedTime(new Date());
          } else {
            const dateTime = this.formData.releaseTime;
            this.formData.releaseTime = this.formattedTime(dateTime);
          }

          editList(this.formData)
            .then((res) => {
              ElMessage.success({
                title: '成功',
                message: '操作成功',
              });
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
        path: '/memberCenter/loseManage',
        query: { _t: Date.now() },
      }));
    },
  },
};

</script>

<style scoped lang="scss">

</style>

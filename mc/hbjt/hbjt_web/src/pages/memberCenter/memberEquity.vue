<template>
  <div class="lz-pane">
    <el-form
      ref="formData"
      :model="formData"
      :rules="rules"
      label-position="left"
      style="margin-top: 2%; margin-left:50px;height: 100%"
      :label-width="100"
    >

      <!--      <el-form-item label="内容标题:" prop="title">
        <el-input v-clearEmoij :disabled="ifEdit == false" v-model.trim="formData.title" style="width: 300px" clearable placeholder="请输入内容标题" maxlength="30" show-word-limit />
      </el-form-item>-->

      <el-form-item label="内容排版：" prop="remark">

        <!-- <Editor
          :disabled="ifEdit == false"
          api-key="1f8973l7k2l1qoihc02d0jqkh67zpjrb0n8jmoycehmb74lt"
          :init="editorInit"
          v-model="formData.remark" /> -->
        <div style="width: 100%">
          <QuillEditor v-model="formData.remark" :enable="ifEdit != false" :readOnly="ifEdit == false" height="600px" />
        </div>
      </el-form-item>

    </el-form>
    <div style="text-align: center">

      <el-button type="primary" @click="ifEdit = true" v-if="ifEdit == false">编辑</el-button>

      <el-button type="primary" @click="handleDialogFormConfirm" v-if="ifEdit == true">发布</el-button>
      <el-button @click="handleCancel" v-if="ifEdit == true">取消</el-button>
    </div>
  </div>
</template>
<script>
import { ElMessage } from 'element-plus';
import { createStorage, uploadPath } from '@/api/storage';
import { getMemberLevelConfig, getSelectInfo, updateDict } from '@/api/memberCenterManage';

export default {
  name: 'memberEquity',
  data() {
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
        title: '',
        remark: '',
      },
      editorInit: {
        language: 'zh_CN',
        convert_urls: false,
        height: '500px',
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
        remark: [
          {
            required: true,
            validator: validateInfoContent,
            trigger: ['blur', 'change'],
          },
        ],
        // title: [
        //   {
        //     required: true,
        //     message: '内容标题不可为空',
        //     trigger: ['blur', 'change'],
        //   },
        // ],
      },
      ifEdit: false,
    };
  },

  created() {
    this.getData();
  },

  methods: {

    getData() {
      getMemberLevelConfig({ dictType: 'member_level' })
        .then((res) => {
          if (res.data.errno === 0) {
            this.formData.remark = res.data.data[0].remark;
            this.formData.title = res.data.data[0].dictLable;
          }
        });
    },
    handleDialogFormConfirm() {
      this.$refs.formData.validate((valid) => {
        if (valid) {
          updateDict(this.formData)
            .then((res) => {
              ElMessage.success('保存成功');
              this.getData();
              this.ifEdit = false;
            })
            .catch((response) => {
              ElMessage.error(response.data.errmsg);
            });
        }
      });
    },
    handleCancel() {
      this.ifEdit = false;
    },

  },
};

</script>

<style scoped lang="scss">

</style>

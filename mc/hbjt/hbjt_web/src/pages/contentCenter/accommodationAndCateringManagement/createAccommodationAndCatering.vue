<script setup lang="ts">
import { dayjs, ElMessage, FormInstance, FormRules } from 'element-plus';
import { closeCurTab } from '@/components/tagNav';
import { useRouter } from 'vue-router';
import { createStorage } from '@/api/storage';
import { getCityList, getFormData } from '@/api/informationManage';
import { addOrUpdate } from '@/api/contentCenter';

interface RuleForm {
  infoType: string
  infoName: string
  infoOverview: string
  infoCover: string
  releaseTime: string
  sendType: string
  infoContent: string
  cityCode: string
  infoLink: string
  channelCode: string
}

const router = useRouter();
const route = useRoute();
const { id, type } = route.query;
const loading = ref(false);
const ruleForm = reactive<RuleForm>({
  infoType: '0',
  infoName: '',
  infoOverview: '',
  infoCover: '',
  releaseTime: '',
  sendType: '1',
  infoContent: '',
  cityCode: '',
  infoLink: '',
  channelCode: '8',
});

const ruleFormRef = ref<FormInstance>();
const validateInfoContent = (_rule:any, value:any, callback:any) => {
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
const validateUrl = (rule:any, value:any, callback:any) => {
  const reg = /^(https|\/pages)/g;
  if (ruleForm.infoLink === '') {
    callback(new Error('外链地址不可为空'));
  }
  if (!ruleForm.infoLink.match(reg)) {
    callback(new Error('请按示例格式配置外链地址'));
  }
  callback();
};
const rules = reactive<FormRules<RuleForm>>({
  infoType: [
    { required: true, message: '该内容不可为空', trigger: 'change' },
  ],
  channelCode: [
    { required: true, message: '该内容不可为空', trigger: 'change' },
  ],
  infoName: [
    { required: true, message: '内容标题不可为空', trigger: 'blur' },
  ],
  infoOverview: [
    { required: true, message: '副标题不可为空', trigger: 'blur' },
  ],
  infoCover: [
    { required: true, message: '上传图片不可为空', trigger: 'change' },
  ],
  infoContent: [
    {
      required: true,
      validator: validateInfoContent,
      trigger: ['blur', 'change'],
    },
  ],
  cityCode: [
    { required: true, message: '该内容不可为空', trigger: 'change' },
  ],
  infoLink: [
    {
      required: true,
      validator: validateUrl,
      trigger: ['blur', 'change'],
    },
  ],
});
const cityOptionList = ref([]);
const editorInit = {
  language: 'zh_CN',
  convert_urls: false,
  height: '400px',
  plugins: ['advlist', 'autolink', 'lists', 'link', 'image', 'charmap', 'preview', 'anchor', 'searchreplace', 'visualblocks', 'code', 'fullscreen', 'insertdatetime', 'media', 'table', 'help', 'wordcount'],
  toolbar: 'undo redo | blocks | bold italic backcolor | alignleft aligncenter alignright alignjustify | bullist numlist outdent indent | removeformat | help',
  file_picker_callback: (callback: any, value: any, meta: any) => {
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
    input.onchange = async () => {
      const file = (input as any).files[0];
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
              callback(res.data.data.url, { infoName: res.data.data.name });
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
              callback(res.data.data.url, { infoName: res.data.data.name });
            }
          });
      }
    };
  },
  // 复制粘贴图片 需先上传服务器
  images_upload_handler(blobInfo: any) {
    return new Promise((resolve, reject) => {
      const formData = new FormData();
      if ((blobInfo.blob().size / 1024 / 1024) > 5) {
        reject('上传失败，单张图片不可大于5M，请重新上传');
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
};

const onClose = () => {
  closeCurTab().finally(() => {
    router.push({
      path: '/contentCenter/accommodationAndCateringManagement',
      query: { _t: Date.now() },
    });
  });
};

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return;
  await formEl.validate((valid) => {
    if (valid) {
      if (ruleForm.sendType === '2' && (ruleForm.releaseTime === '' || ruleForm.releaseTime === null)) {
        ElMessage.error('发布时间不能为空!');
        return;
      }
      if (ruleForm.sendType !== '2') {
        ruleForm.releaseTime = dayjs().format('YYYY-MM-DD HH:mm:ss');
      }
      const params:any = {
        ...ruleForm,
        cityCode: ruleForm.cityCode.split(','),
        id: id || '',
      };
      if (ruleForm.infoType === '0') {
        params.infoLink = '';
      }
      if (ruleForm.infoType === '1') {
        params.infoContent = '';
      }
      if (type !== 'edit') {
        delete params.id;
      }
      addOrUpdate(params)
        .then(() => {
          ElMessage.success('操作成功');
          onClose();
        })
        .catch(() => {
          ElMessage.error('操作失败');
        });
    }
  });
};

const resetForm = (formEl: FormInstance | undefined) => {
  if (!formEl) return;
  formEl.resetFields();
  onClose();
};

const handlePicChange = () => {
  ruleFormRef.value?.clearValidate('infoCover');
};

const getCityInfo = () => {
  getCityList()
    .then((res) => {
      cityOptionList.value = res.data.data ?? [];
    });
};
getCityInfo();

const getDataById = () => {
  if ((type === 'edit' || type === 'view') && id != null) {
    loading.value = true;
    getFormData(id)
      .then((res) => {
        ruleForm.channelCode = res.data.data.channelCode || '8';
        ruleForm.infoType = res.data.data.infoType;
        ruleForm.cityCode = res.data.data.cityCode[0] || '';
        ruleForm.infoName = res.data.data.infoName || '';
        ruleForm.infoOverview = res.data.data.infoOverview || '';
        ruleForm.infoCover = res.data.data.infoCover || '';
        ruleForm.sendType = res.data.data.sendType;
        ruleForm.releaseTime = res.data.data.releaseTime || '';
        ruleForm.infoContent = res.data.data.infoContent || '';
        ruleForm.infoLink = res.data.data.infoLink || '';
      })
      .finally(() => {
        loading.value = false;
      });
  }
};
getDataById();

const disabledDate = (time:Date) => time.getTime() < dayjs().startOf('day').valueOf();

const changeEndTime = (val:string) => {
  const now = new Date().getTime() - 900;
  const date = new Date(val).getTime();
  if (date < new Date().getTime() - 900) {
    ElMessage.error('所选时间不能小于当前时间');
    ruleForm.releaseTime = '';
  }
};
</script>

<template>
  <div class="lz-pane" v-loading="loading" element-loading-text="正在获取信息。。。">
    <el-form
      :disabled="type === 'view'"
      ref="ruleFormRef"
      :model="ruleForm"
      :rules="rules"
      label-position="left"
      style="margin-top: 2%; margin-left:50px;"
      :label-width="100"
    >
      <el-form-item label="内容频道:" prop="channelCode">
        <el-radio-group v-model="ruleForm.channelCode" @change="()=>ruleForm.infoOverview = ''">
          <el-radio label="8">住宿推荐</el-radio>
          <el-radio label="9">餐饮推荐</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="内容类型:" prop="infoType">
        <el-radio-group v-model="ruleForm.infoType">
          <el-radio label="0">自定义</el-radio>
          <el-radio label="1">外链</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="所属城市:" prop="cityCode">
        <customize-select
          style="width: 300px"
          v-model="ruleForm.cityCode"
          :data="cityOptionList"
          label-key="cityName"
          value-key="cityCode"
        />
      </el-form-item>
      <el-form-item label="内容标题:" prop="infoName">
        <el-input
          v-clearEmoij
          v-model.trim="ruleForm.infoName"
          style="width: 300px"
          clearable
          placeholder="请输入标题关键字"
          maxlength="30"
          show-word-limit />
      </el-form-item>
      <el-form-item label="副标题:" prop="infoOverview">
        <el-input
          v-clearEmoij
          v-model.trim="ruleForm.infoOverview"
          style="width: 300px"
          clearable
          placeholder="请输入标题关键字"
          :maxlength="ruleForm.channelCode === '8' ? 40 : 10"
          show-word-limit />
      </el-form-item>
      <el-form-item label="封面主图：" prop="infoCover">
        <pic-select
          :pic-type="1"
          :picWidth='0'
          :pic-height='0'
          :max-file-size="5"
          v-model="ruleForm.infoCover"
          @change="handlePicChange"
          :picFormatTip="`请上传jpg/png/jpeg格式文件，建议尺寸${ruleForm.channelCode === '8' ? '680*220' : '330*270'}，大小不超过2MB`" />
      </el-form-item>
      <el-form-item label="发布时间:" prop="releaseTime">
        <el-radio-group v-model="ruleForm.sendType">
          <el-radio label="1">立即发布</el-radio>
          <el-radio label="2">定时发布</el-radio>
        </el-radio-group>
        <el-date-picker
          v-if="ruleForm.sendType == 2 "
          style="margin-left: 20px"
          value-format="YYYY-MM-DD HH:mm:ss"
          v-model="ruleForm.releaseTime"
          :disabled-date="disabledDate"
          @change="changeEndTime"
          type="datetime"
          :show-now="false"
          placeholder="选择日期" />
      </el-form-item>
      <el-form-item v-if="ruleForm.infoType === '0'" label="内容排版：" prop="infoContent">
        <!-- <Editor
          api-key="1f8973l7k2l1qoihc02d0jqkh67zpjrb0n8jmoycehmb74lt"
          :init="editorInit"
          v-model="ruleForm.infoContent"
        /> -->
        <QuillEditor v-model="ruleForm.infoContent" />
      </el-form-item>
      <el-form-item v-if="ruleForm.infoType === '1'" label="外链地址:" prop="infoLink">
        <div>
          <el-input v-clearEmoij v-model="ruleForm.infoLink" style="width: 300px" clearable placeholder="请输入外链地址" maxlength="100" show-word-limit />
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
      <el-button type="primary" @click="submitForm(ruleFormRef)" v-if="type !== 'view'">保存</el-button>
      <el-button @click="resetForm(ruleFormRef)">取消</el-button>
    </div>
  </div>
</template>

export const addFormItems = [
  {
    label: '分类名称',
    prop: 'name',
    required: true,
    rules: [{ required: true, message: '请输入分类名称', trigger: 'blur' }],
    componentProps: {
      showWordLimit: true,
      maxlength: 10,
    },
  },
  { label: '分类权重', prop: 'weight', rules: [{ required: true, message: '请输入分类权重', trigger: 'blur' }], },
]

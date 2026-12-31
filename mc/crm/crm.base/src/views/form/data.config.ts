export const formFields = [
  {
    prop: "name",
    label: "姓名",
    component: "input",
    rules: {
      required: true,
      message: "请输入姓名",
      trigger: "blur",
    },
    componentProps: {
      placeholder: "请输入姓名",
    },
  },
  {
    prop: "age",
    label: "年龄",
    component: "input-number",
    min: 0,
    max: 150,
    placeholder: "请输入年龄",
  },
  {
    prop: "gender",
    label: "性别",
    component: "select",
    placeholder: "请选择性别",
    componentProps: {
      options: [
        { label: "男", value: "male" },
        { label: "女", value: "female" },
      ],
    },
  },
  {
    prop: "email",
    label: "邮箱",
    component: "input",
    rules: [
      { type: "email", message: "请输入正确的邮箱地址", trigger: "blur" },
    ],
    placeholder: "请输入邮箱",
  },
  {
    prop: "phone",
    label: "手机号",
    component: "input",
    rules: [
      {
        pattern: /^1[3-9]\d{9}$/,
        message: "请输入正确的手机号",
        trigger: "blur",
      },
    ],
    placeholder: "请输入手机号",
  },
  {
    prop: "department",
    label: "部门",
    component: "select",
    options: [
      { label: "技术部", value: "tech" },
      { label: "市场部", value: "market" },
      { label: "人事部", value: "hr" },
      { label: "财务部", value: "finance" },
    ],
    placeholder: "请选择部门",
  },
  {
    prop: "position",
    label: "职位",
    component: "input",
    placeholder: "请输入职位",
  },
  {
    prop: "salary",
    label: "薪资",
    component: "input-number",
    min: 0,
    placeholder: "请输入薪资",
  },
  {
    prop: "joinDate",
    label: "入职日期",
    component: "date-picker",
    placeholder: "请选择入职日期",
    componentProps: {
      type: "datetime",
    },
  },
  {
    prop: "status",
    label: "状态",
    component: "radioGroup",
    componentProps: {
      options: [
        { label: "在职", value: "active" },
        { label: "离职", value: "inactive" },
        { label: "休假", value: "leave" },
      ],
    },
  },
  {
    prop: "description",
    label: "描述",
    component: "input",
    placeholder: "请输入描述信息",
    rows: 4,
    componentProps: {
      type: "textarea",
    },
  },
];

export const defaultFormData = {
  name: "",
  age: null,
  gender: "",
  email: "",
  phone: "",
  department: "",
  position: "",
  salary: null,
  joinDate: "",
  status: "active",
  description: "",
};

// 进件渠道
const applyCategoriesEnum = [
  {
    ApplyCategories: 1,
    ApplyCategoriesName: '微信收付通',
    ApplyCategoriesIcon:
      'https://i1.mallcoo.cn/sp_mall/62k8vabc-81a7-4b95-8145-8d568c84bce7.png',
  },
  {
    ApplyCategories: 2,
    ApplyCategoriesName: '聚合支付收款',
    ApplyCategoriesIcon:
      'https://i1.mallcoo.cn/sp_mall/69q8ua6f-da84-4bf9-8d9f-df4c1a497157.png',
  },
  {
    ApplyCategories: 3,
    ApplyCategoriesName: '微信商圈收付通',
    ApplyCategoriesIcon:
      'https://i1.mallcoo.cn/sp_mall/62k8vabc-81a7-4b95-8145-8d568c84bce7.png',
  },
]

// 进件状态
const applyMentStatusEnum = [
  {
    ApplyMentStatus: 10,
    Description: '草稿保存',
  },
  {
    ApplyMentStatus: 20,
    Description: '未进件',
  },
  {
    ApplyMentStatus: 30,
    Description: '已申请进件',
  },
  {
    ApplyMentStatus: 40,
    Description: '进件完成',
  },
]

// 微信收付通商户进件状态
const merchantStateWxEnum = [
  {
    MerchantState: 10,
    Description: '资料校验中',
  },
  {
    MerchantState: 20,
    Description: '待账户验证',
  },
  {
    MerchantState: 30,
    Description: '审核中',
  },
  {
    MerchantState: 40,
    Description: '已驳回',
  },
  {
    MerchantState: 50,
    Description: '待签约',
  },
  {
    MerchantState: 60,
    Description: '完成',
  },
  {
    MerchantState: 70,
    Description: '已冻结',
  },
  {
    MerchantState: 71,
    Description: '已作废',
  },
]

// 聚合支付商户进件状态
const merchantStateJdEnum = [
  {
    MerchantState: 75,
    Description: '已提交',
  },
  {
    MerchantState: 80,
    Description: '未完成',
  },
  {
    MerchantState: 90,
    Description: '未通过',
  },
  {
    MerchantState: 100,
    Description: '未审核',
  },
  {
    MerchantState: 110,
    Description: '通道审核中',
  },
  {
    MerchantState: 120,
    Description: '驳回再提交',
  },
  {
    MerchantState: 130,
    Description: '待商户打款验证',
  },
  {
    MerchantState: 140,
    Description: '实名审核中',
  },
  {
    MerchantState: 150,
    Description: '待商户签约',
  },
  {
    MerchantState: 160,
    Description: '待微信实名认证',
  },
  {
    MerchantState: 190,
    Description: '审核中',
  },
  {
    MerchantState: 200,
    Description: '已通过',
  },
]

// 聚合支付验证状态
const jdAVerifyStateEnum = [
  {
    JdAVerifyState: 10,
    Description: '未申请',
  },
  {
    JdAVerifyState: 11,
    Description: '已提交',
  },
  {
    JdAVerifyState: 12,
    Description: '未完成',
  },
  {
    JdAVerifyState: 15,
    Description: '已申请',
  },
  {
    JdAVerifyState: 16,
    Description: '未通过',
  },
  {
    JdAVerifyState: 17,
    Description: '未审核',
  },
  {
    JdAVerifyState: 18,
    Description: '通道审核中',
  },
  {
    JdAVerifyState: 19,
    Description: '实名审核中',
  },
  {
    JdAVerifyState: 20,
    Description: '待商户打款验证',
  },
  {
    JdAVerifyState: 30,
    Description: '待商户签约',
  },
  {
    JdAVerifyState: 31,
    Description: '待微信实名认证',
  },
  {
    JdAVerifyState: 40,
    Description: '签约失败',
  },
  {
    JdAVerifyState: 49,
    Description: '审核中',
  },
  {
    JdAVerifyState: 50,
    Description: '已通过',
  },
]

// 组织主体类型枚举 (已弃用，走后台配置)
const organizationTypeEnum = [
  {
    OrganizationType: 10,
    Description: '小微商户',
    Detail: '小微商户，指无营业执照的个人商家',
  },
  {
    OrganizationType: 15,
    Description: '个人卖家',
    Detail:
      '个人卖家，指无营业执照，已持续从事电子商务经营活动满6个月，且期间经营收入累计超过20万元的个人商家。',
  },
  {
    OrganizationType: 20,
    Description: '个体工商户',
    Detail:
      '个体工商户，营业执照上的主体类型一般为个体户、个体工商户、个体经营',
  },
  {
    OrganizationType: 30,
    Description: '企业',
    Detail: '企业，营业执照上的主体类型一般为有限公司、有限责任公司。',
  },
  {
    OrganizationType: 35,
    Description: '事业单位',
    Detail: '事业单位，包括国内各类事业单位，如：医疗、教育、学校等单位。',
  },
  {
    OrganizationType: 40,
    Description: '政府机关',
    Detail:
      '政府机关，包括各级、各类政府机关，如机关党委、税务、民政、人社、工商、商务、市监等。',
  },
  {
    OrganizationType: 50,
    Description: '社会组织',
    Detail:
      '社会组织，不属于企业、政府/事业单位的组织机构（如社会团体、民办非企业、基金会），要求机构已办理组织机构代码证。',
  },
]

// 验证期限枚举
const validTimeTypeEnum = [
  {
    ValidTimeType: 1,
    Description: '固定期限',
  },
  {
    ValidTimeType: 2,
    Description: '长期',
  },
]

// 身份类型枚举
const identificationTypeEnum = [
  {
    IdentificationType: 1,
    Description: '中国大陆居民-身份证',
  },
  {
    IdentificationType: 2,
    Description: '其他国家或地区居民-护照',
  },
  {
    IdentificationType: 4,
    Description: '中国香港居民–来往内地通行证',
  },
  {
    IdentificationType: 8,
    Description: '中国澳门居民–来往内地通行证',
  },
  {
    IdentificationType: 16,
    Description: '中国台湾居民–来往大陆通行证',
  },
  {
    IdentificationType: 32,
    Description: '外国人居留证',
  },
  {
    IdentificationType: 64,
    Description: '港澳居民证',
  },
  {
    IdentificationType: 128,
    Description: '台湾居民证',
  },
]

// 账户类型
const bankAccountTypeEnum = [
  {
    BankAccountType: 1,
    Description: '对公账户',
  },
  {
    BankAccountType: 2,
    Description: '对私账户',
  },
]

// 银行类型枚举
const accountBankEnum = [
  {
    Type: 1,
    AccountBank: 1,
    AccountBankName: '工商银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/63o2vee5-a4b0-4216-b293-d87a865dc045.png',
  },
  {
    Type: 1,
    AccountBank: 2,
    AccountBankName: '交通银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/67o6v882-3890-4984-8844-f6cf0f06ef5e.png',
  },
  {
    Type: 1,
    AccountBank: 3,
    AccountBankName: '招商银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/60o0v757-383c-4197-ad9e-38f09ed824ab.png',
  },
  {
    Type: 1,
    AccountBank: 4,
    AccountBankName: '民生银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/61o7v27d-0f72-4c4a-90c0-85794c339858.png',
  },
  {
    Type: 1,
    AccountBank: 5,
    AccountBankName: '中信银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/60ocv2f6-d445-434e-8a74-25f41de4c874.png',
  },
  {
    Type: 1,
    AccountBank: 6,
    AccountBankName: '浦发银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/6eodvb21-da13-4058-8aec-fea167cafcd9.png',
  },
  {
    Type: 1,
    AccountBank: 7,
    AccountBankName: '兴业银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/6cocvfb3-a048-4599-9234-df7cb5901781.png',
  },
  {
    Type: 1,
    AccountBank: 8,
    AccountBankName: '光大银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/69o9v5b5-048c-498e-927b-a07a3bcfa634.png',
  },
  {
    Type: 1,
    AccountBank: 9,
    AccountBankName: '广发银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/62o3va47-c2c9-4b87-9add-81467ce7055e.png',
  },
  {
    Type: 1,
    AccountBank: 10,
    AccountBankName: '平安银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/69obv058-d43f-44bb-b184-5a53ec27395d.png',
  },
  {
    Type: 1,
    AccountBank: 11,
    AccountBankName: '北京银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/6aofv947-a20f-4c85-b4e5-a5d2eb3b0d0d.png',
  },
  {
    Type: 1,
    AccountBank: 12,
    AccountBankName: '华夏银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/6co5vf00-6998-4d6c-9f61-2ac948879cb6.png',
  },
  {
    Type: 1,
    AccountBank: 13,
    AccountBankName: '农业银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/60obv532-f22c-4e2d-9c09-e09088de870c.png',
  },
  {
    Type: 1,
    AccountBank: 14,
    AccountBankName: '建设银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/61ofv81f-819f-44aa-aa23-634e5a323b12.png',
  },
  {
    Type: 1,
    AccountBank: 15,
    AccountBankName: '邮政储蓄银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/6eo4v258-f882-42b4-99eb-735df3e38482.png',
  },
  {
    Type: 1,
    AccountBank: 16,
    AccountBankName: '中国银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/60o2v3a6-d055-4a31-a216-43a5360e0060.png',
  },
  {
    Type: 1,
    AccountBank: 17,
    AccountBankName: '宁波银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/62o5vb65-18e4-4018-96ea-d3705f751f2a.png',
  },
  {
    Type: 1,
    AccountBank: 18,
    AccountBankName: '其他银行',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/6do9vb02-6ca4-4465-a578-09ce7f0d22c6.png',
  },
  {
    Type: 2,
    AccountBank: 33,
    AccountBankName: '微信收付通',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/6bo2wc37-8f91-47b4-8cfe-d840a4f79944.png',
  },
  {
    Type: 2,
    AccountBank: 46,
    AccountBankName: '聚合支付收款',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/69q8ua6f-da84-4bf9-8d9f-df4c1a497157.png',
  },
  {
    Type: 2,
    AccountBank: 47,
    AccountBankName: '微信商圈收付通',
    AccountBankIcon:
      'https://i1.mallcoo.cn/sp_mall/62k8vabc-81a7-4b95-8145-8d568c84bce7.png',
  },
]

// 银行信息类型枚举
const bankInfoTypeEnum = [
  {
    BankInfoType: 1,
    Description: '开户银行联行号',
  },
  {
    BankInfoType: 2,
    Description: '开户银行全称(含支行)',
  },
]

// 超级管理员类型枚举
const contactTypeEnum = [
  {
    ContactType: 1,
    Description: '法人/经营者',
  },
  {
    ContactType: 2,
    Description: '负责人',
  },
]

// 微信、微信收付通字段校验
const fieldTargetEnum = [
  {
    target: 'basicInfo',
    fieldList: [
      {
        Description: '商户简称',
        ParamName: 'merchant_shortname',
        RealParamName: 'ShopShortName',
        RejectReason: '',
      },
      {
        Description: '店铺名称',
        ParamName: 'store_name',
        RealParamName: 'StoreName',
        RejectReason: '',
      },
      {
        Description: '店铺链接',
        ParamName: 'store_url',
        RealParamName: 'StoreUrl',
        RejectReason: '',
      },
    ],
  },
  {
    target: 'enterpriseInfo',
    fieldList: [
      {
        Description: '主体类型',
        ParamName: 'organization_type',
        RealParamName: 'OrganizationType',
        RejectReason: '',
      },
      // {
      //   Description: '证书类型',
      //   ParamName: 'business_cert_type',
      //   RealParamName: 'BusinessCertType',
      //   RejectReason: '',
      // },
      {
        Description: '证件扫描件',
        ParamName: 'business_license_copy',
        RealParamName: 'BusinessLicenseCopy',
        RejectReason: '',
      },
      {
        Description: '证件注册号',
        ParamName: 'business_license_number',
        RealParamName: 'BusinessLicenseNumber',
        RejectReason: '',
      },
      {
        Description: '商户名称',
        ParamName: 'merchant_name',
        RealParamName: 'MerchantName',
        RejectReason: '',
      },
      {
        Description: '经营者/法定代表人姓名',
        ParamName: 'legal_person',
        RealParamName: 'LegalPerson',
        RejectReason: '',
      },
      {
        Description: '注册地址',
        ParamName: 'company_address',
        RealParamName: 'CompanyAddress',
        RejectReason: '',
      },
      {
        Description: '营业期限',
        ParamName: 'business_time',
        RealParamName: 'BusinessTimeType',
        RejectReason: '',
      },
      {
        Description: '营业期限',
        ParamName: 'business_time',
        RealParamName: 'BusinessBeginTime',
        RejectReason: '',
      },
      {
        Description: '营业期限',
        ParamName: 'business_time',
        RealParamName: 'BusinessEndTime',
        RejectReason: '',
      },
      {
        Description: '经营者/法人证件类型',
        ParamName: 'id_doc_type',
        RealParamName: 'IDDocType',
        RejectReason: '',
      },
      {
        Description: '身份证人像面照片',
        ParamName: 'id_card_copy',
        RealParamName: 'IDCardCopy',
        RejectReason: '',
      },
      {
        Description: '身份证国徽面照片',
        ParamName: 'id_card_national',
        RealParamName: 'IDCardNational',
        RejectReason: '',
      },
      {
        Description: '身份证姓名',
        ParamName: 'id_card_name',
        RealParamName: 'IDCardName',
        RejectReason: '',
      },
      {
        Description: '身份证号码',
        ParamName: 'id_card_number',
        RealParamName: 'IDCardNumber',
        RejectReason: '',
      },
      {
        Description: '身份证居住地',
        ParamName: 'id_card_address',
        RealParamName: 'IdCardAddress',
        RejectReason: '',
      },
      {
        Description: '身份证有效期限',
        ParamName: 'id_card_valid_time',
        RealParamName: 'IDCardTimeType',
        RejectReason: '',
      },
      {
        Description: '身份证有效期限',
        ParamName: 'id_card_valid_time',
        RealParamName: 'IDCardBeginTime',
        RejectReason: '',
      },
      {
        Description: '身份证有效期限',
        ParamName: 'id_card_valid_time',
        RealParamName: 'IDCardEndTime',
        RejectReason: '',
      },
      {
        Description: '证件姓名',
        ParamName: 'id_doc_name',
        RealParamName: 'IDDocName',
        RejectReason: '',
      },
      {
        Description: '证件号码',
        ParamName: 'id_doc_number',
        RealParamName: 'IDDocNumber',
        RejectReason: '',
      },
      {
        Description: '证件居住地址',
        ParamName: 'id_doc_address',
        RealParamName: 'IdDocAddress',
        RejectReason: '',
      },
      {
        Description: '证件照片',
        ParamName: 'id_doc_copy',
        RealParamName: 'IDDocCopy',
        RejectReason: '',
      },
      {
        Description: '证件照片',
        ParamName: 'id_doc_copy',
        RealParamName: 'IDDocCopyBack',
        RejectReason: '',
      },
      {
        Description: '证件开始日期',
        ParamName: 'doc_period_end',
        RealParamName: 'DocPeriodBegin',
        RejectReason: '',
      },
      {
        Description: '证件结束日期',
        ParamName: 'doc_period_end',
        RealParamName: 'DocPeriodEnd',
        RejectReason: '',
      },
    ],
  },
  {
    target: 'adminInfo',
    fieldList: [
      {
        Description: '超级管理员类型',
        ParamName: 'contact_type',
        RealParamName: 'ContactType',
        RejectReason: '',
      },
      {
        Description: '超级管理员姓名',
        ParamName: 'contact_name',
        RealParamName: 'ContactName',
        RejectReason: '',
      },
      {
        Description: '超级管理员身份证件号码',
        ParamName: 'contact_id_card_number',
        RealParamName: 'ContactIdCardNumber',
        RejectReason: '',
      },
      {
        Description: '超级管理员手机',
        ParamName: 'mobile_phone',
        RealParamName: 'MobilePhone',
        RejectReason: '',
      },
      {
        Description: '超级管理员邮箱',
        ParamName: 'contact_email',
        RealParamName: 'ContactEmail',
        RejectReason: '',
      },
      {
        Description: '证件类型',
        ParamName: 'contact_id_doc_type',
        RealParamName: 'ContactIdDocType',
        RejectReason: '',
      },
      {
        Description: '证件正面',
        ParamName: 'contact_id_doc_copy',
        RealParamName: 'ContactIdDocCopy',
        RejectReason: '',
      },
      {
        Description: '证件反面',
        ParamName: 'contact_id_doc_copy',
        RealParamName: 'ContactIdDocCopyBack',
        RejectReason: '',
      },
      {
        Description: '证件开始日期',
        ParamName: 'contact_id_doc_period_end',
        RealParamName: 'ContactIdDocPeriodBegin',
        RejectReason: '',
      },
      {
        Description: '证件结束日期',
        ParamName: 'contact_id_doc_period_end',
        RealParamName: 'ContactIdDocPeriodEnd',
        RejectReason: '',
      },
      {
        Description: '授权函照片',
        ParamName: 'contact_auth_letter',
        RealParamName: 'ContactAuthLetter',
        RejectReason: '',
      },
    ],
  },
  {
    target: 'bankInfo',
    fieldList: [
      {
        Description: '账户类型',
        ParamName: 'bank_account_type',
        RealParamName: 'BankAccountType',
        RejectReason: '',
      },
      {
        Description: '开户银行',
        ParamName: 'account_bank',
        RealParamName: 'AccountBank',
        RejectReason: '',
      },
      {
        Description: '开户名称',
        ParamName: 'account_name',
        RealParamName: 'AccountName',
        RejectReason: '',
      },
      {
        Description: '开户银行省市编码',
        ParamName: 'bank_address_code',
        RealParamName: 'BankAddressCode',
        RejectReason: '',
      },
      {
        Description: '开户银行联行号',
        ParamName: 'bank_branch_id',
        RealParamName: 'BankBranchId',
        RejectReason: '',
      },
      {
        Description: '开户银行全称 （含支行)',
        ParamName: 'bank_name',
        RealParamName: 'BankName',
        RejectReason: '',
      },
      {
        Description: '银行账号',
        ParamName: 'account_number',
        RealParamName: 'AccountNumber',
        RejectReason: '',
      },
    ],
  },
  {
    target: 'moreInfo',
    fieldList: [
      {
        Description: '特殊资质',
        ParamName: 'qualifications',
        RealParamName: 'Qualifications',
        RejectReason: '',
      },
      {
        Description: '补充材料',
        ParamName: 'business_addition_pics',
        RealParamName: 'BusinessAdditionPics',
        RejectReason: '',
      },
      {
        Description: '补充说明',
        ParamName: 'business_addition_desc',
        RealParamName: 'BusinessAdditionDesc',
        RejectReason: '',
      },
    ],
  },
]

// 券类型
const couponCenterTypeEnum = [
  {
    couponType: 1,
    Description: '代金券',
  },
  {
    couponType: 2,
    Description: '折扣券',
  },
  {
    couponType: 3,
    Description: '兑换券',
  },
  {
    couponType: 4,
    Description: '优惠券',
  },
  {
    couponType: 5,
    Description: '停车券',
  },
  {
    couponType: 6,
    Description: '团购券',
  },
  {
    couponType: 7,
    Description: '入场券',
  },
]

// 登记证书类型枚举
const businessCertTypeEnum = [
  {
    BusinessCertType: 1,
    Description: '统一社会信用代码证书',
    SuportOrganizationType: [20, 30, 40, 50],
  },
  {
    BusinessCertType: 2,
    Description: '社会团体法人登记证书',
    SuportOrganizationType: [20, 30, 50],
  },
  {
    BusinessCertType: 3,
    Description: '民办非企业单位登记证书',
    SuportOrganizationType: [20, 30, 50],
  },
  {
    BusinessCertType: 4,
    Description: '基金会法人登记证书',
    SuportOrganizationType: [20, 30, 50],
  },
  {
    BusinessCertType: 5,
    Description: '宗教活动场所登记证',
    SuportOrganizationType: [20, 30, 50],
  },
  {
    BusinessCertType: 6,
    Description: '政府部门下发的其他有效证明文件',
    SuportOrganizationType: [20, 30, 50],
  },
  {
    BusinessCertType: 7,
    Description: '执业许可证/执业证',
    SuportOrganizationType: [20, 30, 50],
  },
  {
    BusinessCertType: 8,
    Description: '基层群众性自治组织特别法人统一社会信用代码证',
    SuportOrganizationType: [20, 30, 50],
  },
  {
    BusinessCertType: 9,
    Description: '农村集体经济组织登记证',
    SuportOrganizationType: [20, 30, 50],
  },
  {
    BusinessCertType: 10,
    Description: '事业单位法人证书',
    SuportOrganizationType: [20, 30, 35],
  },
]

export default {
  applyCategoriesEnum,
  applyMentStatusEnum,
  merchantStateWxEnum,
  merchantStateJdEnum,
  jdAVerifyStateEnum,
  organizationTypeEnum,
  validTimeTypeEnum,
  identificationTypeEnum,
  bankAccountTypeEnum,
  accountBankEnum,
  bankInfoTypeEnum,
  contactTypeEnum,
  fieldTargetEnum,
  couponCenterTypeEnum,
  businessCertTypeEnum,
}

import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Mall/MallConfigInit',
    method: 'post',
    response: ({ body }) => {
      const mallID = body.mallID || 10296;

      return {
        m: 1,
        e: '',
        d: {
          mid: parseInt(mallID),
          SiteDomain_MP: 'https://mp-t.mallcoo.cn/',
          SiteDomain_ClientUserMP: 'https://clientuser-mp-t.mallcoo.cn/',
          SiteDomain_PMSN: 'https://pmsn-t.mallcoo.cn/',
          HasMallConfig: true,
          mallConfig: {
            MallID: parseInt(mallID),
            IsUseBlockMap: false,
            IsInternationalMobileNumber: false,
            InternationalMobileIDList: [],
            FaceBaseVendorType: 0,
            IsChangeAccount: false,
            IsGroup: false,
            IsComment: true,
            IsRegVerifiCode: false,
            ProductPackageCode: 'mallcooStandard',
            ProductModuleList: [
              { ModuleCode: 'BaseMap', ModelUrl: '' },
              { ModuleCode: 'BaseNavigate', ModelUrl: '' }
            ],
            CRMSNSTypeList: [],
            AliPaySNSTypeList: [],
            OauthLogin: [],
            HasPasswordForVerify: false,
            PasswordForVerify: ''
          },
          mallCardSetting: {
            ID: 1,
            MallID: parseInt(mallID),
            CRMType: 6,
            IsOpenCard: true,
            IsBingMallCard: true,
            IsChangeMallCard: false,
            IsRegisterOpenCard: false,
            IsWXOpenCard: false,
            IsWXCreatUser: false,
            HaveAppPassword: false,
            BindSearchType: 1,
            IsThirdCRM: false
          },
          productmodulelist: [
            {
              ID: 1,
              ModuleCode: 'Map',
              ModuleName: '地图',
              VersionName: '地图',
              ParentID: null
            },
            {
              ID: 2,
              ModuleCode: 'BaseMap',
              ModuleName: '基础版',
              VersionName: '基础版1.0',
              ParentID: 1
            },
            {
              ID: 3,
              ModuleCode: 'BaseNavigate',
              ModuleName: '带导航版',
              VersionName: '带导航版',
              ParentID: 1
            },
            {
              ID: 4,
              ModuleCode: 'ThirdMap',
              ModuleName: '第三方地图',
              VersionName: '第三方地图',
              ParentID: 1
            },
            {
              ID: 5,
              ModuleCode: 'BaseNavigate2.0',
              ModuleName: '基础版2.0',
              VersionName: '基础版2.0(创互地图)',
              ParentID: 1
            },
            {
              ID: 10,
              ModuleCode: 'DataProduct',
              ModuleName: '数据产品',
              VersionName: '数据产品',
              ParentID: null
            },
            {
              ID: 11,
              ModuleCode: 'Person',
              ModuleName: 'Person',
              VersionName: 'Person',
              ParentID: 10
            },
            {
              ID: 12,
              ModuleCode: 'Shop',
              ModuleName: 'Shop',
              VersionName: 'Shop',
              ParentID: 10
            },
            {
              ID: 13,
              ModuleCode: 'Eyes',
              ModuleName: 'Eyes',
              VersionName: 'Eyes',
              ParentID: 10
            }
          ],
          productPackageList: [
            { ID: 1, Code: 'mallcooStandard', Name: '猫酷标准包' },
            { ID: 2, Code: 'mallcooPro', Name: '猫酷专业包' }
          ],
          faceVendorTypeList: [
            { Key: 1, Value: '商汤' },
            { Key: 2, Value: '旷视' },
            { Key: 3, Value: '云从' },
            { Key: 4, Value: '依图' }
          ],
          // 枚举值
          SNSType_AliPay: 4,
          SNSType_CMB: 32,
          BindSearchType_BindCard: 1,
          BindSearchType_ChangBindCard: 2,
          BindSearchType_ChangAndBindCard: 3,
          // 联名卡状态
          isAliPay: false,
          // 支付宝联名卡子选项
          isCloudMall: false,
          // 第三方授权登录
          isCMBAuth: false,
          // 第三方地图相关
          modelUrl: '',
          liteAppPluginVersion: '',
          liteAppPluginAppID: '',
          liteAppPluginUrl: '',
          baseNavigate2ModelUrl: ''
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/PostMallConfig',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        m: 1,
        e: '',
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/MobileCodeList',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        data: [
          { ID: 1, Code: '86', Name: '中国' },
          { ID: 2, Code: '852', Name: '中国香港' },
          { ID: 3, Code: '853', Name: '中国澳门' },
          { ID: 4, Code: '886', Name: '中国台湾' },
          { ID: 5, Code: '1', Name: '美国' },
          { ID: 6, Code: '44', Name: '英国' },
          { ID: 7, Code: '81', Name: '日本' },
          { ID: 8, Code: '82', Name: '韩国' },
          { ID: 9, Code: '65', Name: '新加坡' },
          { ID: 10, Code: '60', Name: '马来西亚' }
        ],
        selData: ''
      };
    }
  }
] as MockMethod[];
import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Mall/BasicSettingInit',
    method: 'post',
    response: ({ body }) => {
      const mallID = body.mallID || 10296;

      return {
        m: 1,
        e: '',
        d: {
          mall: {
            ID: parseInt(mallID),
            Name: '测试项目',
            ENName: 'Test Mall',
            MallType: 1,
            ProvinceID: 310000,
            Province: '上海市',
            CityID: 310100,
            City: '上海市',
            DistrictID: 310115,
            District: '浦东新区',
            Address: '浦东新区陆家嘴环路1000号',
            Logo: '',
            Photo: '',
            Telphone: '021-12345678',
            Desc: '这是一个测试项目的简介内容',
            Location: {
              longitude: 121.509062,
              latitude: 31.239685
            },
            MapZoom: 15,
            MapTopLeftLoc: {
              longitude: 0,
              latitude: 0
            },
            MapBottomRightLoc: {
              longitude: 0,
              latitude: 0
            }
          },
          mallConfig: {
            MallID: parseInt(mallID),
            IsCheckPhoneForLogin: false,
            IsComment: true,
            IsAllowChangeMobile: true
          },
          mallCardSetting: {
            MallID: parseInt(mallID),
            HaveAppPassword: false,
            RegisterSuccessTip: '恭喜您注册成功',
            OpenSuccsessTip: '您的线上会员卡开通请求已受理，预计10分钟内开卡完成',
            CardUseDesc: '',
            UseRegDesc: '',
            IsDefaultUserAgreementContent: false,
            UserAgreementVersion: 0,
            UserAgreementContent: '',
            UserAgreementDiyDesc: '',
            IsUserAccountLogout: false,
            IsWXCreatUser: false,
            IsWXOpenCard: false,
            CRMType: 0
          },
          provinceList: [
            { ID: 110000, Name: '北京市' },
            { ID: 120000, Name: '天津市' },
            { ID: 130000, Name: '河北省' },
            { ID: 140000, Name: '山西省' },
            { ID: 150000, Name: '内蒙古自治区' },
            { ID: 210000, Name: '辽宁省' },
            { ID: 220000, Name: '吉林省' },
            { ID: 230000, Name: '黑龙江省' },
            { ID: 310000, Name: '上海市' },
            { ID: 320000, Name: '江苏省' },
            { ID: 330000, Name: '浙江省' },
            { ID: 340000, Name: '安徽省' },
            { ID: 350000, Name: '福建省' },
            { ID: 360000, Name: '江西省' },
            { ID: 370000, Name: '山东省' },
            { ID: 410000, Name: '河南省' },
            { ID: 420000, Name: '湖北省' },
            { ID: 430000, Name: '湖南省' },
            { ID: 440000, Name: '广东省' },
            { ID: 450000, Name: '广西壮族自治区' },
            { ID: 460000, Name: '海南省' },
            { ID: 500000, Name: '重庆市' },
            { ID: 510000, Name: '四川省' },
            { ID: 520000, Name: '贵州省' },
            { ID: 530000, Name: '云南省' },
            { ID: 540000, Name: '西藏自治区' },
            { ID: 610000, Name: '陕西省' },
            { ID: 620000, Name: '甘肃省' },
            { ID: 630000, Name: '青海省' },
            { ID: 640000, Name: '宁夏回族自治区' },
            { ID: 650000, Name: '新疆维吾尔自治区' }
          ],
          defaultSrc: '//i0.mallcoo.net/public/cms/mp/img/default.png',
          logoSrc: '//i0.mallcoo.net/public/cms/mp/img/default.png',
          photoSrc: '//i0.mallcoo.net/public/cms/mp/img/default.png',
          SiteDomain_MP: 'https://mp-t.mallcoo.cn/',
          SiteDomain_PMSN: 'https://pmsn-t.mallcoo.cn/',
          SiteDomain_ClientUserMP: 'https://clientuser-t.mallcoo.cn/'
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Mall/BasicSettingEdit',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        err: ''
      };
    }
  },
  {
    url: '/api-mock/mp/Service/GetRegionListByParent',
    method: 'post',
    response: ({ body }) => {
      const parentId = body.parentId;
      // 模拟城市/区县数据
      const cityData: Record<string, Array<{ID: number, Name: string}>> = {
        '310000': [
          { ID: 310100, Name: '上海市' }
        ],
        '110000': [
          { ID: 110100, Name: '北京市' }
        ],
        '310100': [
          { ID: 310101, Name: '黄浦区' },
          { ID: 310104, Name: '徐汇区' },
          { ID: 310105, Name: '长宁区' },
          { ID: 310106, Name: '静安区' },
          { ID: 310107, Name: '普陀区' },
          { ID: 310109, Name: '虹口区' },
          { ID: 310110, Name: '杨浦区' },
          { ID: 310112, Name: '闵行区' },
          { ID: 310113, Name: '宝山区' },
          { ID: 310114, Name: '嘉定区' },
          { ID: 310115, Name: '浦东新区' },
          { ID: 310116, Name: '金山区' },
          { ID: 310117, Name: '松江区' },
          { ID: 310118, Name: '青浦区' }
        ]
      };

      const data = cityData[parentId] || [];
      return {
        count: data.length,
        data: data
      };
    }
  }
] as MockMethod[];
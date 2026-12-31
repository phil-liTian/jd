export interface WxAppConfig {
  templateAppId: string;
  extjson: {
    extEnable: boolean;
    extAppid: string;
    directCommit: boolean;
    ext: {
      [string]: any;
      mallId: number;
      appId: string;
      homePageUrl: string;
      homePageRoute: string;
      authPageRoute: string;
      needLogin: boolean;
      domain: string;
      domain_res: string;
      domain_dynamicImagePath: string;
      appName: string;
      appVersion: string;
      apiurl_hui?: string;
      apiurl_tuan?: string;
      identity: {
        authGetUserInfo: boolean;
      };
      currentVersion: string;
      isGroup: boolean;
      jifen: string;
      goldParadise: boolean;
      notGetWXLocation: boolean;
    };
    plugins?: {
      businessCirclePlugin: {
        version: string;
        provider: string;
      };
    };
    navigateToMiniProgramAppIdList: string[];
  };
}

declare namespace Env {
  interface ImportMeta extends ImportMetaEnv {
    VITE_OTHER_SERVICE_BASE_URL: string;

    readonly VITE_SERVICE_BASE_URL: string;

    readonly VITE_PROXY_LOG: CommonType.YesOrNo;
  }
}

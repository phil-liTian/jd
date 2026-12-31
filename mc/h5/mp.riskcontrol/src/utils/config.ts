/**
 * 全局配置管理模块
 * 用于统一管理项目中的各种配置项，支持从环境变量或全局 API 中获取配置值
 */

// 配置项类型定义
interface Config {
  // 公共配置 (各项目保持统一)
  LOCAL: string;
  UPLOAD: string;
  PIC: string;
  COOKIE: string;
  TRACK: string;
  // 业务类配置 (以下为举例，可按规范根据实际情况自行定义)
  COUPON: string;
  MPRES: string;
  TRANSFER: string;
  USER: string;
  PLUGIN: string;
  LITEAPP: string;
  COOKIE_DOMAIN: string;
  BI_URL: string;
  FEDERATION_URL: string;
  USER_URL: string;
}

// 配置对象定义
const config: Config = {
  // 公共 (各项目保持统一)
  LOCAL: '',
  UPLOAD: '',
  PIC: '',
  COOKIE: '',
  TRACK: '',
  // 业务类 (以下为举例，可按规范根据实际情况自行定义)
  COUPON: '',
  MPRES: '',
  TRANSFER: '',
  USER: '',
  PLUGIN: '',
  LITEAPP: '',
  COOKIE_DOMAIN: '',
  BI_URL: '',
  FEDERATION_URL: '',
};

// 配置值初始化
// 优先从 window.MallcooAPi 获取，如果不存在则从 import.meta.env 获取
for (const key in config) {
  const configKey = key as keyof Config;
  const envKey = `VITE_APP_${key}`;

  if (window?.MallcooAPi && Object.keys(window.MallcooAPi).length > 0) {
    config[configKey] = window.MallcooAPi[envKey] || '';
  } else {
    config[configKey] = import.meta.env[envKey] || '';
  }
}

// 扩展 window 类型声明，支持 MallcooAPi
declare global {
  interface Window {
    MallcooAPi?: {
      [key: string]: string;
    };
  }
}

export default config;

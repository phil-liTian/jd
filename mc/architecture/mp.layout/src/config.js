/**
 * 环境配置模块
 * 所有 mallcoo 域名统一从 Vite 环境变量读取，构建时按 .env / .env.test / .env.prod 注入
 */

export const DOMAIN_MP = import.meta.env.VITE_DOMAIN_MP;
export const DOMAIN_I1 = import.meta.env.VITE_DOMAIN_I1;
export const DOMAIN_I0 = import.meta.env.VITE_DOMAIN_I0;
export const DOMAIN_MPRES = import.meta.env.VITE_DOMAIN_MPRES;
export const DOMAIN_PMSN_MP = import.meta.env.VITE_DOMAIN_PMSN_MP;
export const DOMAIN_PASSPORT_MP = import.meta.env.VITE_DOMAIN_PASSPORT_MP;

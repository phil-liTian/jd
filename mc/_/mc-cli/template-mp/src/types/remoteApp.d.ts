/*
 * @Author: phil
 * @Date: 2026-07-16 14:13:31
 */
// 声明remoteApp中导出的模块

declare module 'remoteApp/JDHttp' {
  export const defHttp: any;
}

declare module 'remoteApp/JDTable' {
  export const JDTable: any;
}

declare module 'remoteApp/JDForm' {
  export const JDForm: any;
}

declare module 'remoteApp/JDButton' {
  export const JDButton: any;
}

declare module 'remoteApp/JDProjectSelector' {
  import { DefineComponent } from 'vue';
  const component: DefineComponent<{
    visible: boolean;
    modelValue?: number;
    modelValueList?: number[];
    selectorType?: 'project' | 'projectGroup' | 'organization';
    selectMode?: 'single' | 'multiple';
    showTypeSelector?: boolean;
    organizationId?: number;
  }>;
  export default component;
}

declare module 'remoteApp/JDRichText' {
  import { DefineComponent } from 'vue';

  const component: DefineComponent<{
    modelValue?: string;
    tools?: string;
    skin?: string;
    height?: number;
    rows?: number;
    placeholder?: string;
    cleanPaste?: number;
    uploadImgUrl?: string;
    uploadVideoUrl?: string;
    upImgExt?: string;
  }> & {
    getHtml: () => string;
    setHtml: (html: string) => void;
    getEditor: () => any;
    destroy: () => void;
  };

  export default component;
}

// crm.base coupon 业务枚举（值与后端码一致，直接作为前端选项值）
declare module 'remoteApp/JDEnums' {
  export enum CouponType {
    None = 0,
    Vouchers = 1,
    DiscountCoupon = 2,
    ExchangeVoucher = 3,
    Coupon = 4,
    ParkingTicket = 5,
    BuyCoupons = 6,
    EntranceVoucher = 7,
  }
  export const CouponTypeLabel: Record<CouponType, string>;
  export const CouponTypeOptions: { label: string; value: CouponType }[];
}

// crm.base 工具方法（含统一导出处理）
declare module 'remoteApp/JDUtils' {
  export interface ExportBizResult {
    bizCode?: number;
    msg?: string | null;
    data?: unknown;
    [key: string]: unknown;
  }
  export interface HandleExportOptions {
    downloadUrl?: string;
    successText?: string;
    failText?: string;
  }
  export function handleExportResult(
    res: ExportBizResult | undefined | null,
    options?: HandleExportOptions
  ): Promise<void>;
  export function copyText(text: string, successMsg?: string, errorMsg?: string): Promise<boolean>;
  export function isNullOrEmpty(value: unknown): boolean;
}

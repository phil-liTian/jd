interface UseDesignReturn {
  prefixCls: string;
  prefixVar: string;
}

export function useDesign(scope: string): UseDesignReturn {
  const prefixCls = "jd";

  return {
    prefixCls: `${prefixCls}-${scope}`,
    prefixVar: prefixCls,
  };
}
